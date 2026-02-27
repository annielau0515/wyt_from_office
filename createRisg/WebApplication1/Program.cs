using AdoNetCore.AseClient;
using createRisg.Data;
using Microsoft.AspNetCore.Authentication.Negotiate;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using MySqlConnector;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
builder.Services.AddHttpClient();

builder.Services.AddAuthentication(NegotiateDefaults.AuthenticationScheme).AddNegotiate();

builder.Services.AddAuthorization(options =>
{
    //options.FallbackPolicy = options.DefaultPolicy;
    var allowedUsers = builder.Configuration.GetSection("AllowedUsers").Get<string[]>();

    options.AddPolicy("AllowedUserPolicy", policy =>
    {
        policy.RequireAssertion(context =>
            context.User.Identity != null &&
            context.User.Identity.IsAuthenticated &&
            allowedUsers.Contains(context.User.Identity.Name, StringComparer.OrdinalIgnoreCase)
        );
    });
});

//var allowedUsers = builder.Configuration.GetSection("AllowedUsers").Get<string[]>();

//builder.Services.AddAuthorization(options =>
//{
//    options.AddPolicy("AllowedUserPolicy", policy =>
//    {
//        policy.RequireAssertion(context =>
//            context.User.Identity != null &&
//            context.User.Identity.IsAuthenticated &&
//            allowedUsers.Contains(context.User.Identity.Name, StringComparer.OrdinalIgnoreCase)
//        );
//    });
//});

builder.Services.AddHttpContextAccessor();
builder.Services.AddSingleton<IConfiguration>(builder.Configuration);

// add repo
builder.Services.AddScoped<IMemberRepo, MemberRepo>();
builder.Services.AddScoped<ITokenRepo, TokenRepo>();
builder.Services.AddScoped<IContactRepo, ContactRepo>();

builder.Services.AddLogging();

builder.Services.AddTransient<MySqlConnection>(_ => new MySqlConnection(builder.Configuration.GetConnectionString("MySQL")));

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowVueApp", policy =>
    {
        policy.WithOrigins(
                "http://localhost:8080",    // Vue dev server
                "http://localhost:8088",    // Your Vue app port
                "https://localhost:8080",   // HTTPS variants
                "https://localhost:8088"
            )
            .AllowAnyHeader()
            .AllowAnyMethod()
            .AllowCredentials(); // ¡ö THIS IS CRUCIAL for Windows Authentication
    });
});

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll",
        builder => builder.AllowAnyOrigin()
            .AllowAnyHeader()
            .AllowAnyMethod()
        );
    //options.AddDefaultPolicy(policy =>
    //{
    //    policy.AllowAnyHeader()
    //        .AllowAnyMethod()
    //        .AllowAnyOrigin();
    //});
});

builder.Services.AddDistributedMemoryCache();
//builder.Services.AddScoped<AseConnection>(_ =>
//                new AseConnection(connectionString:("Sybase")));

// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

app.UseCors("AllowVueApp");

app.UseCors(builder =>
{
    builder
    .AllowAnyOrigin()
    .AllowAnyMethod()
    .AllowAnyHeader();
});

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
    //app.UseHttpsRedirection(); // use only in dev
}

//app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
