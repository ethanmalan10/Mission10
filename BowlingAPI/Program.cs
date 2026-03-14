using MySql.Data.MySqlClient;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
        policy.WithOrigins("http://localhost:3000").AllowAnyHeader().AllowAnyMethod());
});

var app = builder.Build();

app.UseCors();

var connectionString = builder.Configuration.GetConnectionString("BowlingDB");

app.MapGet("/api/bowlers", () =>
{
    var bowlers = new List<Bowler>();

    using var conn = new MySqlConnection(connectionString);
    conn.Open();

    var sql = @"
        SELECT b.BowlerFirstName, b.BowlerMiddleInit, b.BowlerLastName,
               t.TeamName, b.BowlerAddress, b.BowlerCity, b.BowlerState,
               b.BowlerZip, b.BowlerPhoneNumber
        FROM Bowlers b
        JOIN Teams t ON b.TeamID = t.TeamID
        WHERE t.TeamName IN ('Marlins', 'Sharks')";

    using var cmd = new MySqlCommand(sql, conn);
    using var reader = cmd.ExecuteReader();

    while (reader.Read())
    {
        bowlers.Add(new Bowler(
            reader.GetString(0),
            reader.IsDBNull(1) ? "" : reader.GetString(1),
            reader.GetString(2),
            reader.GetString(3),
            reader.GetString(4),
            reader.GetString(5),
            reader.GetString(6),
            reader.GetString(7),
            reader.GetString(8)
        ));
    }

    return bowlers;
});

app.Run();

record Bowler(
    string FirstName, string MiddleInit, string LastName,
    string TeamName, string Address, string City,
    string State, string Zip, string Phone);
