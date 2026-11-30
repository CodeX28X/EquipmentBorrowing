using System.Net;
using System.Text;
using System.Text.Json;
using EquipmentBorrowing.Application;
using EquipmentBorrowing.Desktop.Services;
using Npgsql;
using Xunit.Abstractions;

namespace EquipmentBorrowing.Lab6.Tests;

public sealed class EdgeCaseTests(ITestOutputHelper output) : Lab6Fixture(output)
{
    private async Task Reject(HttpMethod method,string path,int status,object? body=null)
    {
        var before=await Snapshot();
        Safe(await Send(method,path,status,body));
        Assert.Equal(before,await Snapshot());
    }
    private static void Safe(JsonElement j)
    {
        Assert.False(string.IsNullOrWhiteSpace(Str(j,"code")));
        Assert.False(string.IsNullOrWhiteSpace(Str(j,"message")));
        var text=j.GetRawText().ToLowerInvariant();
        foreach(var secret in new[]{"password=","stacktrace","npgsql.","connectionstring","lab6 controlled fault"}) Assert.DoesNotContain(secret,text);
    }
    private async Task DbReject(string sql,string state)
    {
        var before=await Snapshot();
        var ex=await Assert.ThrowsAsync<PostgresException>(()=>Sql(sql));
        Assert.Equal(state,ex.SqlState);
        output.WriteLine($"PostgreSQL rejected bypass: {ex.SqlState}; {ex.ConstraintName}");
        Assert.Equal(before,await Snapshot());
    }
    [Fact] public async Task TC6_E01_NormalizedUniqueness()
    {
        foreach(var n in new[]{"st-100"," ST-100 "}) {
            await Reject(HttpMethod.Post,"/students",409,new{studentNumber=n,fullName="Duplicate"});
            await Reject(HttpMethod.Put,$"/students/{Student(4)}",409,new{studentNumber=n,fullName="Dani Ong",contact=(string?)null});
        }
        foreach(var n in new[]{"eq-001"," EQ-001 "}) {
            await Reject(HttpMethod.Post,"/equipment",409,new{equipmentCode=n,name="Duplicate"});
            await Reject(HttpMethod.Put,$"/equipment/{Equipment(7)}",409,new{equipmentCode=n,name="Speaker",description=(string?)null});
        }
        await DbReject("INSERT INTO \"Students\" (\"StudentId\",\"StudentNumber\",\"StudentName\") VALUES (nextval('\"StudentIdSequence\"'),' st-100 ','Duplicate')","23505");
        await DbReject("INSERT INTO \"Equipment\" (\"EquipmentId\",\"EquipmentIdentifier\",\"EquipmentName\") VALUES (nextval('\"EquipmentIdSequence\"'),' eq-001 ','Duplicate')","23505");
        await DbReject($"UPDATE \"Students\" SET \"StudentNumber\"=' st-100 ' WHERE \"StudentId\"={Student(4)}","23505");
        await DbReject($"UPDATE \"Equipment\" SET \"EquipmentIdentifier\"=' eq-001 ' WHERE \"EquipmentId\"={Equipment(7)}","23505");
    }
    private static JsonElement[] Rows(JsonElement state,string table)=>state.GetProperty(table).EnumerateArray().ToArray();
    private static void SameOther(JsonElement before,JsonElement after,string table,string key,params int[] changed)
    {
        Assert.Equal(Rows(before,table).Where(x=>!changed.Contains(Num(x,key))).Select(x=>x.GetRawText()).ToArray(),Rows(after,table).Where(x=>!changed.Contains(Num(x,key))).Select(x=>x.GetRawText()).ToArray());
    }
    [Theory] [InlineData(3,false)] [InlineData(1,true)] [InlineData(3,true)]
    public async Task TC6_E02_LimitBoundaries(int s,bool multi)
    {
        var before=await State();
        if(s==3 && multi) { await Reject(HttpMethod.Post,"/checkout-requests",409,Checkout(s,2,6)); return; }
        var j=await Send(HttpMethod.Post,multi?"/checkout-requests":"/borrowings",201,multi?Checkout(s,2,6):Borrow(s,2));
        var loans=multi?j.GetProperty("borrowings").EnumerateArray().ToArray():new[]{j};
        var after=await State();
        Assert.Equal(multi?2:1,loans.Length);
        Assert.Equal(3,Rows(after,"borrowings").Count(x=>Num(x,"StudentId")==Student(s)&&Num(x,"Status")==0));
        foreach(int e in multi?new[]{2,6}:new[]{2}) { var loan=Assert.Single(loans,x=>Num(x,"equipmentId")==Equipment(e)); AssertLoan(loan,s,e); AssertPersisted(after,loan,false); }
        SameOther(before,after,"borrowings","BorrowingId",loans.Select(Id).ToArray());
        SameOther(before,after,"equipment","EquipmentId",loans.Select(x=>Num(x,"equipmentId")).ToArray());
        SameOther(before,after,"students","StudentId");
    }
    [Fact] public async Task TC6_E03_ProtocolErrors()
    {
        var before=await Snapshot();
        using(var req=new HttpRequestMessage(HttpMethod.Post,Root+"/students")) {
            req.Content=new StringContent("{",Encoding.UTF8,"application/json");
            using var res=await Client.SendAsync(req); var text=await res.Content.ReadAsStringAsync(); output.WriteLine($"Malformed JSON: {(int)res.StatusCode} {text}"); Assert.Equal(400,(int)res.StatusCode); Safe(JsonDocument.Parse(text).RootElement);
        }
        Assert.Equal(before,await Snapshot());
        await Reject(HttpMethod.Post,"/students",400,new{studentNumber="",fullName="Invalid"});
        await Reject(HttpMethod.Post,"/equipment",400,new{equipmentCode="EQ-009",name=""});
        await Reject(HttpMethod.Post,"/borrowings",400,new{studentId=Student(4),equipmentId=Equipment(2),expectedReturnDate="bad"});
        await Reject(HttpMethod.Post,"/borrowings",400,new{studentId=Student(4),equipmentId=Equipment(2),expectedReturnDate=D});
        await Reject(HttpMethod.Post,"/borrowings",400,new{studentId=Student(4),equipmentId=Equipment(2)});
        await Reject(HttpMethod.Post,"/borrowings",404,new{studentId=int.MaxValue,equipmentId=Equipment(2),expectedReturnDate=D.AddDays(2)});
        await Reject(HttpMethod.Post,"/borrowings",404,new{studentId=Student(4),equipmentId=int.MaxValue,expectedReturnDate=D.AddDays(2)});
        await Reject(HttpMethod.Post,"/borrowings",409,Borrow(2,2));
        await Reject(HttpMethod.Post,"/borrowings",409,Borrow(4,1));
        await Reject(HttpMethod.Post,"/checkout-requests",400,Checkout(4,2,2));
        await Reject(HttpMethod.Post,"/checkout-requests",400,Checkout(4,2));
        await Reject(HttpMethod.Post,"/checkout-requests",409,Checkout(4,1,2));
        await Reject(HttpMethod.Post,"/checkout-requests",409,Checkout(2,2,6));
        await Reject(HttpMethod.Post,"/checkout-requests",404,new{studentId=Student(4),equipmentIds=new[]{Equipment(2),int.MaxValue},expectedReturnDate=D.AddDays(2)});
        await Reject(HttpMethod.Post,"/checkout-requests",400,new{studentId=Student(4),equipmentIds=new[]{Equipment(2),Equipment(6)},expectedReturnDate=D});
        await Reject(HttpMethod.Get,"/borrowings?status=bogus",400);
        await Reject(HttpMethod.Get,"/borrowings?sort=bogus",400);
        await Reject(HttpMethod.Get,"/borrowings?direction=bogus",400);
        await Reject(HttpMethod.Get,"/equipment?available=bogus",400);
        foreach(var path in new[]{"/students/2147483647","/equipment/2147483647","/borrowings/2147483647","/not-a-route"}) await Reject(HttpMethod.Get,path,404);
        await Reject(HttpMethod.Delete,"/equipment",405);
    }
    private async Task InstallFault()
    {
        await Sql($$"""
            DROP TRIGGER IF EXISTS lab6_fail ON "Borrowings";
            DROP FUNCTION IF EXISTS lab6_fail();
            DROP SEQUENCE IF EXISTS lab6_fault_marker;
            CREATE SEQUENCE lab6_fault_marker;
            CREATE FUNCTION lab6_fail() RETURNS trigger LANGUAGE plpgsql AS $fault$
            BEGIN
              IF NEW."StudentId" = {{Student(4)}} AND (SELECT count(*) FROM "Borrowings" WHERE "StudentId"=NEW."StudentId") >= 2 THEN
                PERFORM nextval('lab6_fault_marker');
                RAISE EXCEPTION 'Lab6 controlled fault after second INSERT' USING ERRCODE='P0001';
              END IF;
              RETURN NEW;
            END;
            $fault$;
            CREATE TRIGGER lab6_fail AFTER INSERT ON "Borrowings" FOR EACH ROW EXECUTE FUNCTION lab6_fail();
            """);
    }
    private async Task AssertFaultReached()
    {
        await using var c=new NpgsqlConnection(Connection); await c.OpenAsync();
        await using var cmd=new NpgsqlCommand("SELECT is_called FROM lab6_fault_marker",c);
        Assert.Equal(true, (bool)(await cmd.ExecuteScalarAsync())!);
        output.WriteLine("Fault marker reached: AFTER second INSERT; sequence increment survives rollback.");
    }
    private Task DropFault()=>Sql("DROP TRIGGER IF EXISTS lab6_fail ON \"Borrowings\"; DROP FUNCTION IF EXISTS lab6_fail(); DROP SEQUENCE IF EXISTS lab6_fault_marker;");
    [Fact] public async Task TC6_E04_PostgreSqlRollback()
    {
        var before=await Snapshot(); await InstallFault();
        try { var j=await Send(HttpMethod.Post,"/checkout-requests",500,Checkout(4,2,6)); Safe(j); Assert.Equal("server_error",Str(j,"code")); await AssertFaultReached(); Assert.Equal(before,await Snapshot()); }
        finally { await DropFault(); }
    }
    [Fact] public async Task TC6_E05_StaleAndConflictingState()
    {
        Assert.True(Flag(Assert.Single(await GetArray("/equipment?available=true"),x=>Id(x)==Equipment(2)),"isAvailable"));
        var j=await Send(HttpMethod.Post,"/borrowings",201,Borrow(1,2)); AssertPersisted(await State(),j,false);
        await Reject(HttpMethod.Post,"/borrowings",409,Borrow(4,2));
        await Reject(HttpMethod.Post,"/checkout-requests",409,Checkout(4,2,6));
        await DbReject($"INSERT INTO \"Borrowings\" (\"StudentId\",\"EquipmentId\",\"BorrowedAt\",\"ExpectedReturnDate\",\"Status\") VALUES ({Student(4)},{Equipment(2)},DATE '2026-11-10',DATE '2026-11-12',0)","23505");
        await DbReject($"INSERT INTO \"Borrowings\" (\"StudentId\",\"EquipmentId\",\"BorrowedAt\",\"ExpectedReturnDate\",\"Status\") VALUES (2147483647,{Equipment(6)},DATE '2026-11-10',DATE '2026-11-12',0)","23503");
        await DbReject($"INSERT INTO \"Borrowings\" (\"StudentId\",\"EquipmentId\",\"BorrowedAt\",\"ExpectedReturnDate\",\"Status\") VALUES ({Student(4)},2147483647,DATE '2026-11-10',DATE '2026-11-12',0)","23503");
        var state=await State(); Assert.Single(Rows(state,"borrowings"),x=>Num(x,"EquipmentId")==Equipment(2)&&Num(x,"Status")==0); Assert.True(Flag(Row(state,"equipment","EquipmentId",Equipment(6)),"IsAvailable"));
    }
    [Fact] public async Task TC6_E06_OptionalAndProtectedFields()
    {
        var before=await State(); string sp=$"/students/{Student(1)}",ep=$"/equipment/{Equipment(1)}";
        Assert.Null(Str(await Send(HttpMethod.Put,sp,200,new{studentNumber="ST-100",fullName="Ada Cruz",contact=(string?)null}),"contact"));
        Assert.Null(Str(await Send(HttpMethod.Put,ep,200,new{equipmentCode="EQ-001",name="Camera",description=(string?)null}),"description"));
        var after=await State(); Assert.Null(Str(Row(after,"students","StudentId",Student(1)),"ContactInformation")); Assert.Null(Str(Row(after,"equipment","EquipmentId",Equipment(1)),"Description")); Assert.False(Flag(Row(after,"equipment","EquipmentId",Equipment(1)),"IsAvailable"));
        SameOther(before,after,"students","StudentId",Student(1)); SameOther(before,after,"equipment","EquipmentId",Equipment(1)); SameOther(before,after,"borrowings","BorrowingId");
        await Reject(HttpMethod.Put,sp,400,new{studentNumber="ST-100",fullName=" "}); await Reject(HttpMethod.Put,sp,400,new{studentNumber=" ",fullName="Ada Cruz"});
        await Reject(HttpMethod.Put,ep,400,new{equipmentCode="EQ-001",name=" "}); await Reject(HttpMethod.Put,ep,400,new{equipmentCode=" ",name="Camera"});
        await Reject(HttpMethod.Put,sp,409,new{studentNumber="ST-200",fullName="Ada Cruz"}); await Reject(HttpMethod.Put,ep,409,new{equipmentCode="EQ-002",name="Camera"});
        await Reject(HttpMethod.Put,ep,400,new{equipmentCode="EQ-001",name="Camera",isAvailable=true});
    }
    private sealed class Transport(Func<HttpRequestMessage,CancellationToken,Task<HttpResponseMessage>> action):HttpMessageHandler
    {
        public int Calls {get;private set;} public int? Status {get;private set;}
        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request,CancellationToken ct) { Calls++; var r=await action(request,ct); Status=(int)r.StatusCode; return r; }
    }
    private async Task<HttpResponseMessage> Forward(HttpRequestMessage request,CancellationToken ct)
    {
        using var clone=new HttpRequestMessage(request.Method,request.RequestUri!.PathAndQuery);
        if(request.Content!=null) { clone.Content=new StringContent(await request.Content.ReadAsStringAsync(ct),Encoding.UTF8,"application/json"); }
        return await Client.SendAsync(clone,ct);
    }
    private static HttpClient DesktopHttp(Transport handler)=>new(handler){BaseAddress=new Uri("http://localhost/api/v1/")};
    [Fact] public async Task TC6_E07a_Unreachable()
    {
        var before=await Snapshot(); var handler=new Transport((_,_)=>Task.FromException<HttpResponseMessage>(new HttpRequestException("simulated unreachable")));
        using var http=DesktopHttp(handler); var client=new HttpEquipmentBorrowingClient(http); var result=await client.CheckoutAsync(Student(4),new[]{Equipment(2)},D,D.AddDays(2));
        output.WriteLine($"Transport calls={handler.Calls}; HTTP response={handler.Status?.ToString()??"none"}; {result.Message}"); Assert.False(result.IsSuccess); Assert.Null(handler.Status); Assert.Equal(1,handler.Calls); Assert.Contains("No HTTP response",result.Message); Assert.Equal(before,await Snapshot());
    }
    [Fact] public async Task TC6_E07b_ReachableFailure()
    {
        var before=await Snapshot(); await InstallFault();
        try {
            var handler=new Transport(async (req,ct)=>{var r=await Forward(req,ct); var text=await r.Content.ReadAsStringAsync(ct); output.WriteLine($"Received {(int)r.StatusCode}: {text}"); Safe(JsonDocument.Parse(text).RootElement); return r;});
            using var http=DesktopHttp(handler); var client=new HttpEquipmentBorrowingClient(http); var result=await client.CheckoutAsync(Student(4),new[]{Equipment(2),Equipment(6)},D,D.AddDays(2));
            Assert.Equal(500,handler.Status); Assert.Equal(1,handler.Calls); Assert.Equal(OperationErrorKind.ServerError,result.ErrorKind); Assert.Contains("HTTP 500",result.Message); output.WriteLine(result.Message); await AssertFaultReached(); Assert.Equal(before,await Snapshot());
        } finally { await DropFault(); }
    }
    [Fact] public async Task TC6_E07c_LostAcknowledgement()
    {
        var before=await State(); int? serverStatus=null;
        var handler=new Transport(async (req,ct)=>{using var r=await Forward(req,ct); serverStatus=(int)r.StatusCode; throw new HttpRequestException("simulated lost acknowledgement after API response");});
        using var http=DesktopHttp(handler); var client=new HttpEquipmentBorrowingClient(http); var result=await client.CheckoutAsync(Student(4),new[]{Equipment(2),Equipment(6)},D,D.AddDays(2));
        Assert.Equal(201,serverStatus); Assert.Null(handler.Status); Assert.Equal(1,handler.Calls); Assert.Equal(OperationErrorKind.OutcomeUnknown,result.ErrorKind); Assert.Contains("unknown",result.Message,StringComparison.OrdinalIgnoreCase); Assert.Contains("refresh",result.Message,StringComparison.OrdinalIgnoreCase); output.WriteLine($"Server={serverStatus}, client received no response, calls={handler.Calls}: {result.Message}");
        var after=await State(); var loans=Rows(after,"borrowings").Where(x=>Num(x,"StudentId")==Student(4)).ToArray(); Assert.Equal(2,loans.Length);
        Assert.Equal(new[]{Equipment(2),Equipment(6)}.Order().ToArray(),loans.Select(x=>Num(x,"EquipmentId")).Order().ToArray()); Assert.All(loans,x=>Assert.Equal(0,Num(x,"Status")));
        foreach(int e in new[]{2,6}) Assert.False(Flag(Row(after,"equipment","EquipmentId",Equipment(e)),"IsAvailable")); SameOther(before,after,"borrowings","BorrowingId",loans.Select(x=>Num(x,"BorrowingId")).ToArray()); SameOther(before,after,"equipment","EquipmentId",Equipment(2),Equipment(6)); SameOther(before,after,"students","StudentId"); Assert.Equal(1,handler.Calls);
    }
    [Fact] public async Task TC6_E08_FreshConnections()
    {
        var before=await State(); var s=await Send(HttpMethod.Post,"/students",201,new{studentNumber="ST-500",fullName="Persistent Student",contact="persist@example.invalid"}); var e=await Send(HttpMethod.Post,"/equipment",201,new{equipmentCode="EQ-008",name="Persistent Item",description="Persistence fixture"});
        var j=await Send(HttpMethod.Post,"/borrowings",201,new{studentId=Id(s),equipmentId=Id(e),expectedReturnDate=D.AddDays(2)});
        var active=await State(); var sr=Row(active,"students","StudentId",Id(s)); var er=Row(active,"equipment","EquipmentId",Id(e)); Assert.Equal("ST-500",Str(sr,"StudentNumber")); Assert.Equal("Persistent Student",Str(sr,"StudentName")); Assert.Equal("persist@example.invalid",Str(sr,"ContactInformation")); Assert.True(Flag(sr,"IsAllowedToBorrow")); Assert.Equal("EQ-008",Str(er,"EquipmentIdentifier")); Assert.Equal("Persistent Item",Str(er,"EquipmentName")); Assert.Equal("Persistence fixture",Str(er,"Description")); Assert.Equal(Id(s),Num(j,"studentId")); Assert.Equal(Id(e),Num(j,"equipmentId")); Assert.Equal("Active",Str(j,"status")); Assert.Equal("2026-11-10",Str(j,"borrowedDate")); Assert.Equal("2026-11-12",Str(j,"expectedReturnDate")); AssertPersisted(active,j,false);
        Assert.Equal(Id(s),Id(await Send(HttpMethod.Get,$"/students/{Id(s)}",200))); Assert.Equal(Id(e),Id(await Send(HttpMethod.Get,$"/equipment/{Id(e)}",200))); Assert.Equal(Id(j),Id(await Send(HttpMethod.Get,$"/borrowings/{Id(j)}",200)));
        var returned=await Send(HttpMethod.Post,$"/borrowings/{Id(j)}/return",200,new{}); Assert.Equal(Id(j),Id(returned)); Assert.Equal("Returned",Str(returned,"status")); Assert.Equal("2026-11-10",Str(returned,"returnedDate")); var final=await State(); AssertPersisted(final,returned,true); Assert.Equal(Id(s),Num(returned,"studentId")); Assert.Equal(Id(e),Num(returned,"equipmentId")); Assert.Equal(Id(j),Id(await Send(HttpMethod.Get,$"/borrowings/{Id(j)}",200))); SameOther(before,final,"students","StudentId",Id(s)); SameOther(before,final,"equipment","EquipmentId",Id(e)); SameOther(before,final,"borrowings","BorrowingId",Id(j));
    }
}
