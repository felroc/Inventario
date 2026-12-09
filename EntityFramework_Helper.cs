namespace BlazorApp1
{
    public class EntityFramework_Helper
    {
        /*
         
::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::
::
:: NuGet Package Manager
::
::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::

dotnet add package System.Security.Cryptography.Pkcs --version 9.0.21

PM> CD BlazorApp1

dotnet tool install --global dotnet-ef

dotnet add package Microsoft.EntityFrameworkCore.SqlServer

dotnet add package Microsoft.EntityFrameworkCore.Tools

dotnet add package Microsoft.EntityFrameworkCore.Design


::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::
::
:: PM> CREATE MODELS (SCAFFOLDING - DATA BASE FIRST)  
::
::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::::

dotnet ef dbcontext scaffold "Server=localhost\SQLEXPRESS;Database=inventario;User=sa;Password=pruebas123;Trusted_Connection=True;TrustServerCertificate=True" Microsoft.EntityFrameworkCore.SqlServer -o Models --use-database-names --data-annotations --no-pluralize --context AppDbContext
         
         */
    }
}
