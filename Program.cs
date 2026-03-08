using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;
using System.Reflection;
using WebApplication1.background;
using WebApplication1.Data;
using WebApplication1.Filters;
using WebApplication1.Services;
using Microsoft.Extensions.Logging; // 新增：引入日志命名空间

var builder = WebApplication.CreateBuilder(args);

// 1. 配置数据库上下文
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
if (string.IsNullOrEmpty(connectionString))
{
    throw new ArgumentNullException("DefaultConnection", "数据库连接字符串未配置");
}
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString)));

// 2. 注册依赖服务（按依赖顺序）
// 2.1 注册日志服务（过滤器依赖此服务）
builder.Services.AddScoped<ILogService, LogService>();

// 2.2 注册全局验证过滤器（依赖ILogService，需在其后注册）
builder.Services.AddScoped<ModelValidationFilter>();

// 3. 配置控制器并启用全局过滤器
builder.Services.AddControllers(options =>
{
    // 关键：用AddServiceFilter注册过滤器，支持依赖注入
    options.Filters.AddService<ModelValidationFilter>();
})
.AddNewtonsoftJson(options =>
{
    options.SerializerSettings.ReferenceLoopHandling = Newtonsoft.Json.ReferenceLoopHandling.Ignore;
    options.SerializerSettings.DateFormatString = "yyyy-MM-dd HH:mm:ss";
})
.ConfigureApiBehaviorOptions(options =>
{
    // 关键配置：禁用ASP.NET Core的默认模型验证过滤器
    options.SuppressModelStateInvalidFilter = true;

    // 可选：禁用客户端错误映射，确保返回统一的错误格式
    options.SuppressMapClientErrors = true;
});

// 4. 配置CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowSpecificOrigins", policy =>
    {
        if (builder.Environment.IsDevelopment())
        {
            policy.AllowAnyOrigin()
                  .AllowAnyMethod()
                  .AllowAnyHeader();
        }
        else
        {
            //policy.WithOrigins("http://localhost:8056")
            //      .AllowAnyMethod()
            //      .AllowAnyHeader()
            //      .AllowCredentials

         policy.AllowAnyOrigin()
                  .AllowAnyMethod()
                  .AllowAnyHeader();
        }
    });
});

// 5. 配置Swagger（仅开发环境）
if (builder.Environment.IsDevelopment())
{
    builder.Services.AddEndpointsApiExplorer();
    builder.Services.AddSwaggerGen(options =>
    {
        options.SwaggerDoc("v1", new OpenApiInfo
        {
            Version = "v1",
            Title = "MES后端接口",
            Description = "制造执行系统后端API接口文档"
        });

        // 启用XML注释（需在项目属性中配置生成XML文件）
        var xmlFile = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
        var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
        if (File.Exists(xmlPath))
        {
            options.IncludeXmlComments(xmlPath, includeControllerXmlComments: true);
        }
    });
}

// 修改：正确注册心跳服务，解决生命周期冲突
builder.Services.AddHostedService<HeartbeatBackgroundService>(sp =>
{
    // 注入作用域工厂（单例）和日志（单例）
    return new HeartbeatBackgroundService(
        sp.GetRequiredService<IServiceScopeFactory>()
    );
});

var app = builder.Build();

// 6. 配置中间件（按官方推荐顺序）
if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.RoutePrefix = "swagger";
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "MES API v1");
    });
}
else
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

// 7. 调试日志：跟踪请求是否到达后端
app.Use(async (context, next) =>
{
    Console.WriteLine($"[请求跟踪] 路径：{context.Request.Path} | 方法：{context.Request.Method}");
    await next();
});

// 8. 基础中间件
app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseCors("AllowSpecificOrigins");
app.UseAuthorization();
app.MapControllers();

app.Run();
