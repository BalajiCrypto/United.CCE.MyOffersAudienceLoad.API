using Amazon.S3;
using Microsoft.EntityFrameworkCore;
using United.CCE.MyOffersAudienceLoad.Provider;
using United.CCE.MyOffersAudienceLoad.Provider.DbContexts;
using United.CCE.MyOffersAudienceLoad.Provider.Helpers;
using United.CCE.MyOffersAudienceLoad.Provider.Repositary;
using United.CCE.MyOffersAudienceLoad.Provider.Service;
using static Org.BouncyCastle.Math.EC.ECCurve;

namespace United.CCE.MyOffersAudienceLoad
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            var services = builder.Services;
            var MyAllowSpecificOrigins = "mylocalhostOrigins";

            services.Configure<AppSettings>(builder.Configuration);
            var config = builder.Configuration;
            string corsOriginEndpoint = config.GetValue<string>("CORSOriginEndPoint");
            builder.Services.AddCors(options =>
            {
                options.AddPolicy(MyAllowSpecificOrigins, policy =>
                {
                    policy.WithOrigins(corsOriginEndpoint).AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod();
                });
            });

            services.AddControllers();
            services.AddDefaultAWSOptions(builder.Configuration.GetAWSOptions());
            services.AddAWSService<IAmazonS3>();
            services.AddScoped<IMyOffersAudienceFileUploadDataRepositary, MyOffersAudienceFileUploadDataRepositary>();
            services.AddScoped<IFileService, FileService>();
            services.AddScoped<IAWSS3BucketHelper, AWSS3BucketHelper>();
            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            services.AddEndpointsApiExplorer();
            //builder.Services.AddSwaggerGen();
            services.AddScoped(provider =>
            {
                var optionsBuilder = new DbContextOptionsBuilder<PersonalizationContext>();
                optionsBuilder.UseMySQL(config.GetValue<string>("PersonalizationDatabase:ConnectionString"));

                return new PersonalizationContext(optionsBuilder.Options);
            });
            services.Configure<Microsoft.AspNetCore.Http.Features.FormOptions>(x =>
            {
                x.MultipartBodyLengthLimit = 2097152000;
            });
            var app = builder.Build();
            app.UseCors(MyAllowSpecificOrigins);

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                //app.UseSwagger();
                //app.UseSwaggerUI();
            }

            app.UseHttpsRedirection();

            app.UseAuthorization();
            app.UseCors();


            app.MapControllers();

            app.Run();
        }
    }
}