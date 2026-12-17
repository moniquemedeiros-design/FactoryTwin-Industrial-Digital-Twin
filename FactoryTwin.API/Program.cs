
using FactoryTwin.API.Data;
using FactoryTwin.API.Interfaces;
using FactoryTwin.API.Repositories;
using FactoryTwin.API.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// ==========================================
// CONFIGURAÇÃO DO BANCO DE DADOS MYSQL
// ==========================================

var connectionString = builder.Configuration
    .GetConnectionString("DefaultConnection");

if (string.IsNullOrWhiteSpace(connectionString))
{
    throw new InvalidOperationException(
        "A conexão DefaultConnection não foi configurada."
    );
}

builder.Services.AddDbContext<FactoryTwinContext>(options =>
    options.UseMySQL(connectionString)
);

// ==========================================
// CONFIGURAÇÃO DE CORS
// ==========================================

builder.Services.AddCors(options =>
{
    options.AddPolicy("AngularApp", policy =>
    {
        policy
            .WithOrigins(
                "http://localhost:4200",
                "https://localhost:4200",
                "https://factory-twin-industrial-digital-twi.vercel.app"
            )
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});

// ==========================================
// CONFIGURAÇÃO JWT
// ==========================================

var jwtKey = builder.Configuration["Jwt:Key"];
var jwtIssuer = builder.Configuration["Jwt:Issuer"];
var jwtAudience = builder.Configuration["Jwt:Audience"];

if (string.IsNullOrWhiteSpace(jwtKey) ||
    string.IsNullOrWhiteSpace(jwtIssuer) ||
    string.IsNullOrWhiteSpace(jwtAudience))
{
    throw new InvalidOperationException(
        "As configurações JWT estão incompletas no appsettings.json."
    );
}

var chaveSeguranca = Encoding.UTF8.GetBytes(jwtKey);

builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters =
            new TokenValidationParameters
            {
                ValidateIssuer = true,
                ValidIssuer = jwtIssuer,

                ValidateAudience = true,
                ValidAudience = jwtAudience,

                ValidateIssuerSigningKey = true,
                IssuerSigningKey = new SymmetricSecurityKey(
                    chaveSeguranca
                ),

                ValidateLifetime = true,
                ClockSkew = TimeSpan.Zero
            };
    });

builder.Services.AddAuthorization();

// ==========================================
// REGISTRO DOS REPOSITORIES
// ==========================================

builder.Services.AddScoped<UsuarioRepository>();
builder.Services.AddScoped<LinhaProducaoRepository>();
builder.Services.AddScoped<EstacaoRepository>();
builder.Services.AddScoped<MaquinaRepository>();
builder.Services.AddScoped<ParametrosProducaoRepository>();
builder.Services.AddScoped<SimulacaoRepository>();
builder.Services.AddScoped<ResultadoRepository>();
builder.Services.AddScoped<HistoricoProducaoRepository>();

// ==========================================
// REGISTRO DOS SERVICES
// ==========================================

builder.Services.AddScoped<IAutenticacaoService, AutenticacaoService>();
builder.Services.AddScoped<JwtService>();
builder.Services.AddScoped<LinhaProducaoService>();
builder.Services.AddScoped<EstacaoService>();
builder.Services.AddScoped<MaquinaService>();
builder.Services.AddScoped<ParametrosProducaoService>();
builder.Services.AddScoped<SimulacaoService>();
builder.Services.AddScoped<ResultadoService>();
builder.Services.AddScoped<HistoricoProducaoService>();

// ==========================================
// SERVIÇOS DA API E SWAGGER COM JWT
// ==========================================

builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.ReferenceHandler =
            System.Text.Json.Serialization.ReferenceHandler.IgnoreCycles;
    });
builder.Services.AddEndpointsApiExplorer();

builder.Services.AddSwaggerGen(options =>
{
    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Informe o token JWT recebido no login."
    });

    options.AddSecurityRequirement(document =>
        new OpenApiSecurityRequirement
        {
            [new OpenApiSecuritySchemeReference("Bearer", document)] = []
        });
});

// ==========================================
// CONSTRUÇÃO DA APLICAÇÃO
// ==========================================

var app = builder.Build();

// ==========================================
// SWAGGER
// ==========================================

app.UseSwagger();
app.UseSwaggerUI();

// ==========================================
// MIDDLEWARES
// ==========================================

app.UseHttpsRedirection();

app.UseCors("AngularApp");

app.UseAuthentication();

app.UseAuthorization();

// ==========================================
// ROTAS
// ==========================================

app.MapControllers();

app.Run();
