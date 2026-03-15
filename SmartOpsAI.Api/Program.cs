using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using SmartOpsAI.Api.Data;
using SmartOpsAI.Api.Services;
using System.Text;
var builder = WebApplication.CreateBuilder(args);

// Add services to the container.


builder.Services.AddDbContext<AppDbContext>(options => options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));
builder.Services.AddScoped<AuthService>();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
var jwtKey = builder.Configuration["Jwt:Key"] ?? "THIS_IS_SUPER_SECRET_KEY_123!";//Checks for Jwt token in appsetting if null then sets other value
var keyBytes = Encoding.UTF8.GetBytes(jwtKey);


builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;//Sets JWT as the default handler to validate incoming tokens (Bearer) and set HttpContext.User.
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;//: Tells the system to return a 401 Unauthorized response with a Bearer challenge if a user is not authorized. 
})
//configures ASP.NET Core JWT Bearer authentication to validate incoming tokens.
//It specifically validates that the token has not expired (ValidateLifetime)
//and is signed with a valid secret key (ValidateIssuerSigningKey), while skipping
//checks for the token's issuer and audience, which is common in decentralized or simplified API scenarios

//AddJwtBearer-Configures the authentication middleware to look for JSON Web Tokens (JWT)
//in the Authorization header.
.AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = false,
        ValidateAudience = false,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        IssuerSigningKey = new SymmetricSecurityKey(keyBytes)
    };
 });


var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
