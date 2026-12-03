
using Microsoft.EntityFrameworkCore;
using PieShop.Application.Abstractions;
using PieShop.Application.Services;
using PieShop.Infrastructure.Data;
using PieShop.Infrastructure.Repositories;

namespace PieShop.API
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            //Register DbContext
            builder.Services.AddDbContext<PieShopDbContext>(opts => {
                opts.UseSqlServer(builder.Configuration["ConnectionStrings:PieShopDBConnectionString"]);
            });

            //Register PieRepository
            builder.Services.AddScoped<IPieRepository, PieRepository>();
            builder.Services.AddScoped<IPieService, PieService>();

            //Register AutoMapper
            builder.Services.AddAutoMapper(cfg => { }, AppDomain.CurrentDomain.GetAssemblies());

            //Register Swashbuckle
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

            builder.Services.AddControllers();
            // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
            builder.Services.AddOpenApi();

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.MapOpenApi();
            }

            app.UseHttpsRedirection();

            // als je image links wilt meegeven in de build:
            app.UseStaticFiles();

            app.UseSwagger();
            app.UseSwaggerUI();

            app.UseAuthorization();


            app.MapControllers();

            app.Run();
        }
    }
}
