// See https://aka.ms/new-console-template for more information
using ConsoleApp17;
using Microsoft.Data.SqlClient;
using System.Data;

Console.WriteLine("Hello, World!");
string connectionString = @"
    Data Source=DESKTOP-V6LBTLL\SQLEXPRESS02;
    Initial Catalog=AdoNetDb;
    Integrated Security=True;
    Pooling=False;
    MultipleActiveResultSets=False;
    Encrypt=False;
    TrustServerCertificate=True;
    Application Name=MyApp;
    Connect Timeout=30;";


using SqlConnection conn = new(connectionString);
conn.Open();
DbContext dbContext = new DbContext();
//var result = dbContext.GetAll("Students");
//foreach(DataRow row in result.Rows)
//{
//    foreach (var item in row.ItemArray)
//    {
//        Console.Write(item + "\t");
//    }
//    Console.WriteLine();
//}


//var insertValues = new Dictionary<string, object>
//{
//    {"Name", "Ali"},
//    {"Age", 22},
//};
//int insertResult = dbContext.Insert("Students", insertValues);
//Console.WriteLine(insertResult);


//var deleteColumns = new Dictionary<string, string>
//{
//    {"Name", "Ali"},
//    {"Age", "22"},
//};
//int deleteResult = dbContext.Delete("Students", deleteColumns);
//Console.WriteLine(deleteResult);
//var  newValues = new Dictionary<string, object>
//{
//    { "Name", "Alice" },
//    { "Age", 21 }
//};

//int rowsAffected = dbContext.Update("Students", 1, newValues);
//Console.WriteLine(rowsAffected);

//var student = dbContext.GetById("Students", 2);
//foreach(DataRow row in student.Rows)
//{
//    foreach(var item in row.ItemArray)
//    {
//        Console.Write(item + "\t");
//    }
//    Console.WriteLine();
//}

//var createtable= new Dictionary<string,string>
//{
//    {"Id","INT PRIMARY KEY IDENTITY(1,1)"},
//    {"Name","NVARCHAR(100) NOT NULL"},
//    {"Age","INT NOT NULL"}
//};
//int createResult = dbContext.Create("Teachers", createtable);
//Console.WriteLine(createResult);


var searchColumns = new Dictionary<string, object>
{
    {"Age", 20}
};
var searchResult = dbContext.Search("Students", searchColumns);
foreach (DataRow row in searchResult.Rows)
{
    foreach (var item in row.ItemArray)
    {
        Console.Write(item + "\t");
    }
    Console.WriteLine();
}
