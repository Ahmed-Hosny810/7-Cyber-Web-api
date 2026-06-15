
using ECommerce.Application.Dtos;
using ECommerce.Application.Interfaces.Service;
using ECommerce.Application.Services;
using ECommerce.Application.UnitOfWork;
using ECommerce.Infrastructure.Data;
using ECommerce.Infrastructure.UnitOfWork;
using ECommerce_CleanArch.MiddleWares;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Cors.Infrastructure;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.FileProviders;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System.Text;

namespace ECommerce_CleanArch
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            var jwtOptions = builder.Configuration.GetSection("Jwt").Get<JwtOptions>();
            builder.Services.AddSingleton(jwtOptions);

            builder.Services.Configure<FileUploadSettings>(
                builder.Configuration.GetSection("FileUpload"));

            //db registration
            builder.Services.AddDbContext<ApplicationDbContext>(options => {
                options.UseSqlServer(builder.Configuration.GetConnectionString("Cs"));
            });
            //UnitOfWork Resgisteration
            builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
            //Services Resgisteration
            builder.Services.AddScoped<ICategoryServiceAsync, CategoryServiceAsync>();
            builder.Services.AddScoped<IProductServiceAsync, ProductServiceAsync>();
            builder.Services.AddScoped<ICartServiceAsync, CartServiceAsync>();
            builder.Services.AddScoped<ICartItemServiceAsync, CartItemServiceAsync>();
            builder.Services.AddScoped<IOrderServiceAsync, OrderServiceAsync>();
            builder.Services.AddScoped<IOrderItemServiceAsync, OrderItemServiceAsync>();
            //Auto mapper Resgisteration
            builder.Services.AddAutoMapper(AppDomain.CurrentDomain.GetAssemblies());
            // Auth registreation
            builder.Services.AddAuthentication(options =>
            {
                options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultScheme = JwtBearerDefaults.AuthenticationScheme;
            }).AddJwtBearer(JwtBearerDefaults.AuthenticationScheme, options =>
            {
                options.SaveToken = true;
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidIssuer = jwtOptions.Issuer,
                    ValidateAudience = true,
                    ValidAudience = jwtOptions.Audience,
                    ValidateLifetime=true,
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtOptions.Secretkey)),


                };
                options.Events = new JwtBearerEvents
                {
                    OnMessageReceived = context =>
                    {
                        if (string.IsNullOrEmpty(context.Token) &&
                            context.Request.Cookies.ContainsKey("authToken"))
                        {
                            context.Token = context.Request.Cookies["authToken"];
                        }
                        return Task.CompletedTask;
                    }
                };
            });
            //Cors service registeration
            builder.Services.AddCors(corsOptions =>
            {
                corsOptions.AddPolicy("myPolicy", corspolicybuilder => {
                    corspolicybuilder.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader();
                });
            });
            builder.Logging.ClearProviders();
            builder.Logging.AddConsole();
            builder.Logging.AddDebug();

            builder.Services.AddControllers();
            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

            var app = builder.Build();
            var fileUploadSettings = app.Services.GetRequiredService<IOptions<FileUploadSettings>>().Value;
            string productImagesPath=Path.Combine(Directory.GetCurrentDirectory(),fileUploadSettings.ProductImagesPath);
            if (!Directory.Exists(productImagesPath))
            {
                Directory.CreateDirectory(productImagesPath);
            }

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }
            app.UseCors("myPolicy");
            app.UseHttpsRedirection();
            //app.UseMiddleware<JwtMiddleware>();
            app.UseAuthentication();
            app.UseAuthorization();
            var relativePath = fileUploadSettings.ProductImagesPath
                 .Replace("wwwroot", "")
                    .Replace("\\", "/");
            app.UseStaticFiles(new StaticFileOptions
            {
                FileProvider = new PhysicalFileProvider(productImagesPath),
                RequestPath = relativePath
            });

            app.MapControllers();

            app.Run();
        }
    }
}
