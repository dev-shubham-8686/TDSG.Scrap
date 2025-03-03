using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using TDSGScrapManagement.BusinessLogic.IService;
using TDSGScrapManagement.BusinessLogic.Service;
using TDSGScrapManagement.Data.IRepositories;
using TDSGScrapManagement.Data.Repositories;
using TDSGScrapManagement.Model;


var builder = WebApplication.CreateBuilder(args);

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll",
        builder => builder.AllowAnyOrigin()
                          .AllowAnyHeader()
                          .AllowAnyMethod());
});

builder.Services.AddScoped<IRoleRepository, RoleRepository>();
builder.Services.AddScoped<IRoleService, RoleService>();

builder.Services.AddScoped<IAuthRepository, AuthRepository>();
builder.Services.AddScoped<IAuthService, AuthService>();

builder.Services.AddScoped<IAppMasterService, AppMasterService>();
builder.Services.AddScoped<IAppMasterRepository, AppMasterRepository>();

builder.Services.AddScoped<IScrapMasterRepository, ScrapMasterRepository>();
builder.Services.AddScoped<IScrapMasterService, ScrapMasterService>();

builder.Services.AddScoped<IExceptionService, ExceptionService>();
builder.Services.AddScoped<IExceptionRepository, ExceptionRepository>();

builder.Services.AddScoped<INotificationHelperService, NotificationHelperService>();
builder.Services.AddScoped<INotificationHelperRepository, NotificationHelperRepository>();


builder.Services.AddDbContext<TDSGScrapManagementDbContext>(options => options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddTransient(_ => new TDSGScrapManagementDbContext(connectionString));

builder.Services.AddDbContext<TDSGMasterDbContext>(options => options.UseSqlServer(builder.Configuration.GetConnectionString("MasterConnection")));
var masterConnectionString = builder.Configuration.GetConnectionString("MasterConnection");
builder.Services.AddTransient(_ => new TDSGMasterDbContext(masterConnectionString));

builder.Services.AddAuthentication(option =>
{
    option.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    option.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(jwtOption =>
{
    var key = builder.Configuration.GetValue<string>("JwtConfig:Key");
    var keyBytes = Encoding.ASCII.GetBytes(key);
    jwtOption.SaveToken = true;
    jwtOption.TokenValidationParameters = new TokenValidationParameters
    {
        IssuerSigningKey = new SymmetricSecurityKey(keyBytes),
        ValidateLifetime = true,
        ValidateAudience = false,
        ValidateIssuer = false,
    };
});
builder.Services.AddAuthorization();


// Add services to the container.
builder.Services.AddControllers()
     .AddJsonOptions(options =>
     {
         options.JsonSerializerOptions.PropertyNamingPolicy = null; // Optional: CamelCase property names    
     });

// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors("AllowAll");
app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
