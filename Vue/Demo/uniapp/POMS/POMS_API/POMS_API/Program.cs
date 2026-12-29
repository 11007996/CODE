
using log4net.Config;
using Microsoft.Extensions.FileProviders;
using Microsoft.OpenApi.Models;
using System.Reflection;

namespace POMS_API
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.

            builder.Services.AddControllers();
            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            builder.Services.AddEndpointsApiExplorer();
            //builder.Services.AddSwaggerGen();
            builder.Services.AddSwaggerGen(c =>
            {
                c.SwaggerDoc("v1", new OpenApiInfo
                {
                    Title = "POMS API",
                    Version = "v1",
                    Description = "API接口文档"
                });

                // 添加XML注释文件
                var xmlFile = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
                var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
                c.IncludeXmlComments(xmlPath);
            });


            // 配置log4net
            XmlConfigurator.Configure(new FileInfo("log4net.config"));
            // 添加log4net作为日志提供程序
            builder.Logging.AddLog4Net();


            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseAuthorization();

            /*
            app.UseCors(options =>
            {
                options.AllowAnyOrigin()  // 或者指定前端地址
                       .AllowAnyMethod()
                       .AllowAnyHeader();

                //options.WithOrigins("http://localhost:5173")  // 或者指定前端地址
                //       .AllowAnyMethod()
                //       .AllowAnyHeader();
            });
            */

            app.UseStaticFiles();
            string externalUploadPath = builder.Configuration["FileStorage:UploadPath"];
            app.UseStaticFiles(new StaticFileOptions
            {
                // 指定外部物理目录的 FileProvider
                FileProvider = new PhysicalFileProvider(externalUploadPath),

                // 指定前端访问时的虚拟 URL 路径（必须与 Controller 返回的 URL 前缀一致）
                RequestPath = "/task-files"
            });

            app.MapControllers();

            app.Run();
        }
    }
}
