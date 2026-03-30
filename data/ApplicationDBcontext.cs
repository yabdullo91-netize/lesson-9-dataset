using System;
using Npgsql;

namespace lesson_9_Dopper.data;

public class ApplicationDBcontext
{
    private readonly string conetionString = "Host=localhost;Port=5432;Database=lesson9sqlcrm;Username=postgres;Password=4004jj01";
    
    public NpgsqlConnection Connect()=>new NpgsqlConnection(conetionString);
    
}
