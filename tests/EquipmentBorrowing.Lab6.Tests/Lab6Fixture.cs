using System.Net.Http.Json;
using System.Text.Json;
using EquipmentBorrowing.Infrastructure.Persistence;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Npgsql;
using Xunit.Abstractions;

[assembly: CollectionBehavior(DisableTestParallelization = true)]
namespace EquipmentBorrowing.Lab6.Tests;

public abstract class Lab6Fixture(ITestOutputHelper output) : IAsyncLifetime
{
    protected ITestOutputHelper Output { get; } = output;
    protected const string Root = "/api/v1";
    protected static readonly DateOnly D = new(2026, 11, 10);
    protected HttpClient Client = null!;
    private WebApplicationFactory<Program>? host;
    private string? originalConnection;
    private bool changed;
    protected string Connection = null!;
    protected Dictionary<string,int> S = new(), E = new();
    private sealed class Clock : TimeProvider
    { public override DateTimeOffset GetUtcNow() => new(2026,11,10,4,0,0,TimeSpan.Zero); }
    public async Task InitializeAsync()
    {
        var raw = Environment.GetEnvironmentVariable("EQUIPMENTBORROWING_LAB6_TEST_CONNECTION_STRING");
        if (string.IsNullOrWhiteSpace(raw)) throw new InvalidOperationException("Set dedicated Lab 6 test connection first.");
        var cs = new NpgsqlConnectionStringBuilder(raw);
        if (cs.Host is not ("localhost" or "127.0.0.1" or "::1") || cs.Database != "equipment_borrowing_lab6_test")
            throw new InvalidOperationException("Only local equipment_borrowing_lab6_test is allowed.");
        Connection = cs.ConnectionString;
        originalConnection = Environment.GetEnvironmentVariable("EQUIPMENTBORROWING_CONNECTION_STRING");
        Environment.SetEnvironmentVariable("EQUIPMENTBORROWING_CONNECTION_STRING", Connection);
        changed = true;
        try
        {
            var options = new DbContextOptionsBuilder<EquipmentBorrowingDbContext>().UseNpgsql(Connection).Options;
            await using (var db = new EquipmentBorrowingDbContext(options)) await db.Database.MigrateAsync();
            await Reset();
            host = new WebApplicationFactory<Program>().WithWebHostBuilder(b => b.ConfigureTestServices(s =>
            { s.RemoveAll<TimeProvider>(); s.AddSingleton<TimeProvider>(new Clock()); }));
            Client = host.CreateClient();
            foreach (var x in await GetArray("/students")) S[x.GetProperty("studentNumber").GetString()!] = Id(x);
            foreach (var x in await GetArray("/equipment")) E[x.GetProperty("equipmentCode").GetString()!] = Id(x);
            Assert.Equal(4,S.Count); Assert.Equal(7,E.Count);
            Output.WriteLine("Fixed local D=2026-11-10; fixture reset in dedicated PostgreSQL.");
        }
        catch { await DisposeAsync(); throw; }
    }
    public async Task DisposeAsync()
    {
        Client?.Dispose(); if (host != null) await host.DisposeAsync();
        if (changed) { Environment.SetEnvironmentVariable("EQUIPMENTBORROWING_CONNECTION_STRING", originalConnection); changed=false; }
    }
    protected async Task Sql(string sql)
    { await using var c = new NpgsqlConnection(Connection); await c.OpenAsync(); await using var cmd = new NpgsqlCommand(sql,c); await cmd.ExecuteNonQueryAsync(); }
    protected async Task Reset() => await Sql("""
        DROP TRIGGER IF EXISTS lab6_fail ON "Borrowings";
        DROP FUNCTION IF EXISTS lab6_fail();
        TRUNCATE "Borrowings", "Students", "Equipment" RESTART IDENTITY;
        ALTER SEQUENCE "StudentIdSequence" RESTART WITH 1;
        ALTER SEQUENCE "EquipmentIdSequence" RESTART WITH 1;
        INSERT INTO "Students" ("StudentId","StudentNumber","StudentName","ContactInformation","IsAllowedToBorrow") VALUES
        (nextval('"StudentIdSequence"'),'ST-100','Ada Cruz','ada@example.invalid',true),
        (nextval('"StudentIdSequence"'),'ST-200','Ben Diaz',NULL,false),
        (nextval('"StudentIdSequence"'),'ST-300','Cara Lim',NULL,true),
        (nextval('"StudentIdSequence"'),'ST-400','Dani Ong',NULL,true);
        INSERT INTO "Equipment" ("EquipmentId","EquipmentIdentifier","EquipmentName","Description","IsAvailable") VALUES
        (nextval('"EquipmentIdSequence"'),'EQ-001','Camera','Fixture camera',false),
        (nextval('"EquipmentIdSequence"'),'EQ-002','Laptop',NULL,true),
        (nextval('"EquipmentIdSequence"'),'EQ-003','Projector',NULL,true),
        (nextval('"EquipmentIdSequence"'),'EQ-004','Tablet',NULL,false),
        (nextval('"EquipmentIdSequence"'),'EQ-005','Microphone',NULL,false),
        (nextval('"EquipmentIdSequence"'),'EQ-006','Tripod',NULL,true),
        (nextval('"EquipmentIdSequence"'),'EQ-007','Speaker',NULL,true);
        INSERT INTO "Borrowings" ("StudentId","EquipmentId","BorrowedAt","ExpectedReturnDate","ActualReturnDate","Status")
        SELECT s."StudentId",e."EquipmentId",v.b,v.d,v.r,v.st FROM
        (VALUES ('ST-100','EQ-001',DATE '2026-11-01',DATE '2026-11-09',NULL::date,0),
        ('ST-100','EQ-003',DATE '2026-11-02',DATE '2026-11-12',DATE '2026-11-08',1),
        ('ST-300','EQ-004',DATE '2026-11-03',DATE '2026-11-12',NULL::date,0),
        ('ST-300','EQ-005',DATE '2026-11-03',DATE '2026-11-12',NULL::date,0)) v(sn,en,b,d,r,st)
        JOIN "Students" s ON s."StudentNumber"=v.sn JOIN "Equipment" e ON e."EquipmentIdentifier"=v.en;
        """);
    protected async Task<string> Snapshot()
    {
        await using var c = new NpgsqlConnection(Connection); await c.OpenAsync();
        await using var cmd = new NpgsqlCommand("""
        SELECT json_build_object('students',(SELECT coalesce(json_agg(s ORDER BY "StudentId"),'[]') FROM "Students" s),
        'equipment',(SELECT coalesce(json_agg(e ORDER BY "EquipmentId"),'[]') FROM "Equipment" e),
        'borrowings',(SELECT coalesce(json_agg(b ORDER BY "BorrowingId"),'[]') FROM "Borrowings" b))::text
        """,c);
        var result=(string)(await cmd.ExecuteScalarAsync())!; Output.WriteLine("Fresh PostgreSQL: "+result); return result;
    }
    protected async Task<JsonElement> Send(HttpMethod method,string path,int status,object? body=null)
    {
        using var req=new HttpRequestMessage(method,Root+path); if(body!=null) req.Content=JsonContent.Create(body);
        using var res=await Client.SendAsync(req); var text=await res.Content.ReadAsStringAsync();
        Output.WriteLine($"{method} {path}: {(int)res.StatusCode} {text}"); Assert.Equal(status,(int)res.StatusCode);
        var json=JsonDocument.Parse(text).RootElement.Clone();
        if(status==201 && path!="/checkout-requests") { Assert.NotNull(res.Headers.Location); using var follow=await Client.GetAsync(res.Headers.Location); Assert.Equal(200,(int)follow.StatusCode); var retrieved=JsonDocument.Parse(await follow.Content.ReadAsStringAsync()).RootElement; Assert.Equal(Id(json),Id(retrieved)); }
        if(status>=400) { Assert.False(string.IsNullOrWhiteSpace(Str(json,"code"))); Assert.False(string.IsNullOrWhiteSpace(Str(json,"message"))); }
        return json;
    }
    protected async Task<JsonElement[]> GetArray(string path) => (await Send(HttpMethod.Get,path,200)).EnumerateArray().ToArray();
    protected static int Id(JsonElement j)=>j.GetProperty("id").GetInt32();
    protected static string? Str(JsonElement j,string key)=>j.GetProperty(key).GetString();
    protected static int Num(JsonElement j,string key)=>j.GetProperty(key).GetInt32();
    protected static bool Flag(JsonElement j,string key)=>j.GetProperty(key).GetBoolean();
    protected int Student(int n)=>S[$"ST-{n*100}"];
    protected int Equipment(int n)=>E[$"EQ-{n:000}"];
    protected object Borrow(int s,int e)=>new {studentId=Student(s),equipmentId=Equipment(e),expectedReturnDate=D.AddDays(2)};
    protected object Checkout(int s,params int[] e)=>new {studentId=Student(s),equipmentIds=e.Select(Equipment).ToArray(),expectedReturnDate=D.AddDays(2)};
    protected async Task<JsonElement> State() => JsonDocument.Parse(await Snapshot()).RootElement.Clone();
    protected static JsonElement Row(JsonElement state,string table,string key,int id)=>Assert.Single(state.GetProperty(table).EnumerateArray(), x=>Num(x,key)==id);
    protected void AssertLoan(JsonElement j,int s,int e,string status="Active") { Assert.Equal(Student(s),Num(j,"studentId")); Assert.Equal(Equipment(e),Num(j,"equipmentId")); Assert.Equal(status,Str(j,"status")); Assert.True(Id(j)>0); }
    protected void AssertPersisted(JsonElement state,JsonElement j,bool available) { var b=Row(state,"borrowings","BorrowingId",Id(j)); Assert.Equal(Num(j,"studentId"),Num(b,"StudentId")); Assert.Equal(Num(j,"equipmentId"),Num(b,"EquipmentId")); Assert.Equal(Str(j,"borrowedDate"),Str(b,"BorrowedAt")); Assert.Equal(Str(j,"expectedReturnDate"),Str(b,"ExpectedReturnDate")); Assert.Equal(Str(j,"returnedDate"),Str(b,"ActualReturnDate")); Assert.Equal(Str(j,"status")=="Active"?0:1,Num(b,"Status")); Assert.Equal(available,Flag(Row(state,"equipment","EquipmentId",Num(j,"equipmentId")),"IsAvailable")); }
}
