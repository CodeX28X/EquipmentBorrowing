using System.Text.Json;
using Xunit.Abstractions;
namespace EquipmentBorrowing.Lab6.Tests;

public sealed class FunctionalTests(ITestOutputHelper output) : Lab6Fixture(output)
{
    private static int[] Ids(IEnumerable<JsonElement> rows)=>rows.Select(Id).Order().ToArray();
    private async Task<JsonElement> Loan(int e)=>Assert.Single((await GetArray("/borrowings")).Where(b=>Num(b,"equipmentId")==Equipment(e)));
    [Fact] public async Task TC6_U01_Catalog()
    {
        var before=await Snapshot(); var list=await GetArray("/equipment"); Assert.Equal(E.Values.Order().ToArray(),Ids(list));
        string[] names=["Camera","Laptop","Projector","Tablet","Microphone","Tripod","Speaker"];
        for(int i=1;i<=7;i++) { var r=Assert.Single(list.Where(x=>Id(x)==Equipment(i))); Assert.Equal(names[i-1],Str(r,"name")); Assert.Equal($"EQ-{i:000}",Str(r,"equipmentCode")); Assert.Equal(i is 2 or 3 or 6 or 7,Flag(r,"isAvailable")); }
        Assert.Equal(before,await Snapshot()); await Sql("TRUNCATE \"Borrowings\",\"Equipment\""); before=await Snapshot(); Assert.Empty(await GetArray("/equipment")); Assert.Equal(before,await Snapshot());
    }
    [Fact] public async Task TC6_U02_Available()
    {
        var before=await Snapshot(); Assert.Equal(new[]{2,3,6,7}.Select(Equipment).Order().ToArray(),Ids(await GetArray("/equipment?available=true"))); Assert.Equal(before,await Snapshot());
        await Sql("UPDATE \"Equipment\" SET \"IsAvailable\"=false"); before=await Snapshot(); Assert.Empty(await GetArray("/equipment?available=true")); Assert.Equal(before,await Snapshot());
    }
    [Fact] public async Task TC6_U03_SingleBorrowing()
    {
        var before=await State(); var j=await Send(HttpMethod.Post,"/borrowings",201,Borrow(4,2)); AssertLoan(j,4,2); Assert.Equal("2026-11-10",Str(j,"borrowedDate")); Assert.Equal("2026-11-12",Str(j,"expectedReturnDate")); Assert.Null(Str(j,"returnedDate"));
        var after=await State(); AssertPersisted(after,j,false); AssertMutation(before,after,[Equipment(2)],[Id(j)]);
    }
    [Fact] public async Task TC6_U04_ActiveBorrowings()
    {
        var before=await Snapshot(); var all=await GetArray("/borrowings"); var active=await GetArray("/borrowings?status=Active"); Assert.Equal(Ids(all.Where(x=>Str(x,"status")=="Active")),Ids(active)); Assert.Equal(3,active.Length);
        foreach(var (s,e) in new[]{(1,1),(3,4),(3,5)}) { var j=Assert.Single(active.Where(x=>Num(x,"equipmentId")==Equipment(e))); AssertLoan(j,s,e); Assert.Equal(s==1?"Ada Cruz":"Cara Lim",Str(j,"studentName")); Assert.Equal(e==1?"Camera":e==4?"Tablet":"Microphone",Str(j,"equipmentName")); }
        Assert.DoesNotContain(active,x=>Num(x,"equipmentId")==Equipment(3)); Assert.Equal(before,await Snapshot());
    }
    [Fact] public async Task TC6_U05_ReturnHistory()
    {
        var original=await Loan(1); var before=await State(); var j=await Send(HttpMethod.Post,$"/borrowings/{Id(original)}/return",200,new{}); AssertLoan(j,1,1,"Returned"); Assert.Equal(Id(original),Id(j)); Assert.Equal("2026-11-10",Str(j,"returnedDate")); Assert.Equal(Str(original,"borrowedDate"),Str(j,"borrowedDate")); Assert.Equal(Str(original,"expectedReturnDate"),Str(j,"expectedReturnDate"));
        var read=await Send(HttpMethod.Get,$"/borrowings/{Id(j)}",200); Assert.Equal(j.GetRawText(),read.GetRawText()); var after=await State(); AssertPersisted(after,j,true); AssertMutation(before,after,[Equipment(1)],[Id(j)]); Assert.Equal(before.GetProperty("borrowings").GetArrayLength(),after.GetProperty("borrowings").GetArrayLength()); var snapshot=await Snapshot(); await Send(HttpMethod.Post,$"/borrowings/{Id(j)}/return",409,new{}); Assert.Equal(snapshot,await Snapshot());
    }
    [Fact] public async Task TC6_U06_AtomicCheckout()
    {
        var before=await State(); var list=(await Send(HttpMethod.Post,"/checkout-requests",201,Checkout(4,2,6))).GetProperty("borrowings").EnumerateArray().ToArray(); Assert.Equal(2,list.Length); Assert.Equal(2,Ids(list).Distinct().Count()); var after=await State();
        foreach(int e in new[]{2,6}) { var j=Assert.Single(list.Where(x=>Num(x,"equipmentId")==Equipment(e))); AssertLoan(j,4,e); Assert.Equal("2026-11-10",Str(j,"borrowedDate")); Assert.Equal("2026-11-12",Str(j,"expectedReturnDate")); Assert.Null(Str(j,"returnedDate")); AssertPersisted(after,j,false); } AssertMutation(before,after,[Equipment(2),Equipment(6)],Ids(list));
    }
    [Fact] public async Task TC6_U07_StudentHistory()
    {
        var before=await Snapshot(); var rows=await GetArray($"/students/{Student(1)}/borrowings"); Assert.Equal(2,rows.Length); var a=Assert.Single(rows.Where(x=>Num(x,"equipmentId")==Equipment(1))); var r=Assert.Single(rows.Where(x=>Num(x,"equipmentId")==Equipment(3))); AssertLoan(a,1,1); AssertLoan(r,1,3,"Returned"); Assert.Equal("2026-11-01",Str(a,"borrowedDate")); Assert.Equal("2026-11-09",Str(a,"expectedReturnDate")); Assert.Null(Str(a,"returnedDate")); Assert.Equal("2026-11-02",Str(r,"borrowedDate")); Assert.Equal("2026-11-12",Str(r,"expectedReturnDate")); Assert.Equal("2026-11-08",Str(r,"returnedDate")); Assert.Equal("Camera",Str(a,"equipmentName")); Assert.Equal("Projector",Str(r,"equipmentName")); Assert.Empty(await GetArray($"/students/{Student(4)}/borrowings")); await Send(HttpMethod.Get,"/students/2147483647/borrowings",404); Assert.Equal(before,await Snapshot());
    }
    [Fact] public async Task TC6_U08_EquipmentHistory()
    {
        var before=await Snapshot(); foreach(int e in new[]{1,3}) { var j=Assert.Single(await GetArray($"/equipment/{Equipment(e)}/borrowings")); AssertLoan(j,1,e,e==1?"Active":"Returned"); Assert.Equal("Ada Cruz",Str(j,"studentName")); Assert.Equal(e==1?"2026-11-01":"2026-11-02",Str(j,"borrowedDate")); Assert.Equal(e==1?"2026-11-09":"2026-11-12",Str(j,"expectedReturnDate")); Assert.Equal(e==1?null:"2026-11-08",Str(j,"returnedDate")); } Assert.Empty(await GetArray($"/equipment/{Equipment(2)}/borrowings")); await Send(HttpMethod.Get,"/equipment/2147483647/borrowings",404); Assert.Equal(before,await Snapshot());
    }
    [Fact] public async Task TC6_U09_SearchAndOrdering()
    {
        var before=await Snapshot(); var a=await Loan(1); var b=await Loan(3); var c=await Loan(4); var d=await Loan(5); JsonElement[] rows=[a,b,c,d];
        foreach(var (term,expected) in new (string,int[])[]{("%20aDA%20",Ids([a,b])),("t-300",Ids([c,d])),("pRoJeC",Ids([b])),("no-match",[])}) Assert.Equal(expected,Ids(await GetArray($"/borrowings?search={term}")));
        Assert.Equal(Ids([a,c,d]),Ids(await GetArray("/borrowings?status=Active"))); Assert.Equal(Ids([b]),Ids(await GetArray("/borrowings?status=Returned"))); Assert.Equal(Ids(rows),Ids(await GetArray("/borrowings?status=All")));
        foreach(string field in new[]{"borrowedDate","expectedReturnDate"}) foreach(string dir in new[]{"asc","desc"}) { var ordered=dir=="asc"?rows.OrderBy(x=>Str(x,field)):rows.OrderByDescending(x=>Str(x,field)); Assert.Equal(ordered.ThenBy(Id).Select(Id).ToArray(),(await GetArray($"/borrowings?sort={field}&direction={dir}")).Select(Id).ToArray()); }
        Assert.Equal(new[]{Id(b)},(await GetArray("/borrowings?search=ada&status=Returned&sort=expectedReturnDate&direction=desc")).Select(Id).ToArray()); Assert.Equal(rows.OrderBy(x=>Str(x,"borrowedDate")).ThenBy(Id).Select(Id).ToArray(),(await GetArray("/borrowings")).Select(Id).ToArray()); Assert.Equal(before,await Snapshot());
    }
    [Fact] public async Task TC6_U12_RegisterStudent()
    {
        var before=await State(); var j=await Send(HttpMethod.Post,"/students",201,new{studentNumber="ST-500",fullName="Test Student",contact="test@example.invalid"}); Assert.True(Id(j)>0); Assert.Equal("ST-500",Str(j,"studentNumber")); Assert.Equal("Test Student",Str(j,"fullName")); Assert.Equal("test@example.invalid",Str(j,"contact")); Assert.True(Flag(j,"isEligible")); var after=await State(); var r=Row(after,"students","StudentId",Id(j)); Assert.Equal("ST-500",Str(r,"StudentNumber")); Assert.Equal("Test Student",Str(r,"StudentName")); Assert.Equal("test@example.invalid",Str(r,"ContactInformation")); Assert.True(Flag(r,"IsAllowedToBorrow")); AssertUnchangedExcept(before,after,"students","StudentId",[Id(j)]); Assert.Equal(5,after.GetProperty("students").GetArrayLength());
    }
    [Fact] public async Task TC6_U13_UpdateStudent()
    {
        var before=await State(); int id=Student(1); Assert.Equal(id,Id(Assert.Single(await GetArray("/students?search=ST-100")))); Assert.Empty(await GetArray("/students?search=NO-MATCH")); Assert.Equal(id,Id(await Send(HttpMethod.Get,$"/students/{id}",200))); var j=await Send(HttpMethod.Put,$"/students/{id}",200,new{studentNumber="ST-100",fullName="Ada Updated",contact="new@example.invalid"}); Assert.Equal(id,Id(j)); Assert.Equal("Ada Updated",Str(j,"fullName")); Assert.Equal("new@example.invalid",Str(j,"contact")); var hist=await GetArray($"/students/{id}/borrowings"); Assert.Equal(2,hist.Length); AssertLoan(Assert.Single(hist.Where(x=>Str(x,"status")=="Active")),1,1); AssertLoan(Assert.Single(hist.Where(x=>Str(x,"status")=="Returned")),1,3,"Returned"); var after=await State(); var r=Row(after,"students","StudentId",id); Assert.Equal("Ada Updated",Str(r,"StudentName")); Assert.Equal("new@example.invalid",Str(r,"ContactInformation")); AssertUnchangedExcept(before,after,"students","StudentId",[id]); Assert.Equal(4,after.GetProperty("students").GetArrayLength());
    }
    [Fact] public async Task TC6_U14_Eligibility()
    {
        var before=await State(); int id=Student(1); var original=await Loan(1); string path=$"/students/{id}/eligibility"; var j=await Send(HttpMethod.Patch,path,200,new{isEligible=false}); Assert.False(Flag(j,"isEligible")); var restricted=await State(); Assert.False(Flag(Row(restricted,"students","StudentId",id),"IsAllowedToBorrow")); AssertUnchangedExcept(before,restricted,"students","StudentId",[id]); var snapshot=await Snapshot(); await Send(HttpMethod.Patch,path,200,new{isEligible=false}); Assert.Equal(snapshot,await Snapshot()); await Send(HttpMethod.Post,"/borrowings",409,Borrow(1,2)); Assert.Equal(snapshot,await Snapshot()); var ret=await Send(HttpMethod.Post,$"/borrowings/{Id(original)}/return",200,new{}); AssertLoan(ret,1,1,"Returned"); AssertPersisted(await State(),ret,true); j=await Send(HttpMethod.Patch,path,200,new{isEligible=true}); Assert.True(Flag(j,"isEligible")); Assert.True(Flag(Row(await State(),"students","StudentId",id),"IsAllowedToBorrow")); var issued=await Send(HttpMethod.Post,"/borrowings",201,Borrow(1,2)); AssertLoan(issued,1,2); var final=await State(); AssertPersisted(final,issued,false); AssertPersisted(final,ret,true); Assert.Equal(5,final.GetProperty("borrowings").GetArrayLength());
    }
    [Fact] public async Task TC6_U15_RegisterEquipment()
    {
        var before=await State(); var j=await Send(HttpMethod.Post,"/equipment",201,new{equipmentCode="EQ-008",name="New Item",description="Test"}); Assert.True(Id(j)>0); Assert.True(Flag(j,"isAvailable")); Assert.Equal("EQ-008",Str(j,"equipmentCode")); Assert.Equal("New Item",Str(j,"name")); Assert.Equal("Test",Str(j,"description")); var after=await State(); var r=Row(after,"equipment","EquipmentId",Id(j)); Assert.True(Flag(r,"IsAvailable")); Assert.Equal("EQ-008",Str(r,"EquipmentIdentifier")); Assert.Equal("New Item",Str(r,"EquipmentName")); Assert.Equal("Test",Str(r,"Description")); AssertUnchangedExcept(before,after,"equipment","EquipmentId",[Id(j)]); Assert.Equal(8,after.GetProperty("equipment").GetArrayLength()); var snapshot=await Snapshot(); await Send(HttpMethod.Post,"/equipment",409,new{equipmentCode="EQ-001",name="Duplicate"}); Assert.Equal(snapshot,await Snapshot());
    }
    [Fact] public async Task TC6_U16_UpdateEquipment()
    {
        var before=await State(); int id=Equipment(1); var original=await Loan(1); Assert.Equal(id,Id(await Send(HttpMethod.Get,$"/equipment/{id}",200))); var j=await Send(HttpMethod.Put,$"/equipment/{id}",200,new{equipmentCode="EQ-001",name="Camera",description="Updated description"}); Assert.Equal(id,Id(j)); Assert.Equal("Updated description",Str(j,"description")); Assert.False(Flag(j,"isAvailable")); var h=Assert.Single(await GetArray($"/equipment/{id}/borrowings")); AssertLoan(h,1,1); Assert.Equal(Id(original),Id(h)); var after=await State(); var r=Row(after,"equipment","EquipmentId",id); Assert.Equal("Updated description",Str(r,"Description")); Assert.False(Flag(r,"IsAvailable")); AssertUnchangedExcept(before,after,"equipment","EquipmentId",[id]); Assert.Equal(7,after.GetProperty("equipment").GetArrayLength());
    }
    private static string[] Other(JsonElement state,string table,string key,int[] ids)=>state.GetProperty(table).EnumerateArray().Where(x=>!ids.Contains(Num(x,key))).Select(x=>x.GetRawText()).ToArray();
    private static void AssertUnchangedExcept(JsonElement before,JsonElement after,string table,string key,int[] ids)
    { foreach(string t in new[]{"students","equipment","borrowings"}) if(t==table) Assert.Equal(Other(before,t,key,ids),Other(after,t,key,ids)); else Assert.Equal(before.GetProperty(t).GetRawText(),after.GetProperty(t).GetRawText()); }
    private static void AssertMutation(JsonElement before,JsonElement after,int[] equipment,int[] loans)
    { Assert.Equal(before.GetProperty("students").GetRawText(),after.GetProperty("students").GetRawText()); Assert.Equal(Other(before,"equipment","EquipmentId",equipment),Other(after,"equipment","EquipmentId",equipment)); Assert.Equal(Other(before,"borrowings","BorrowingId",loans),Other(after,"borrowings","BorrowingId",loans)); Assert.Equal(before.GetProperty("equipment").GetArrayLength(),after.GetProperty("equipment").GetArrayLength()); }
}
