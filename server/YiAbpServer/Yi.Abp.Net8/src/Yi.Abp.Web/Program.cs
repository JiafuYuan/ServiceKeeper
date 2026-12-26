using Serilog;
using Serilog.Events;
using Yi.Abp.Web;

var baseDirectory = AppContext.BaseDirectory;
var allLogPath = Path.Combine(baseDirectory, "logs", "all", "log-.txt");
var errorLogPath = Path.Combine(baseDirectory, "logs", "error", "errorlog-.txt");

// 创建日志，全部锚定至 AppContext.BaseDirectory（兼容 Windows Service 运行）
Log.Logger = new LoggerConfiguration()
    .MinimumLevel.Debug()
    .MinimumLevel.Override("Microsoft", LogEventLevel.Information)
    .MinimumLevel.Override("Microsoft.AspNetCore.Hosting.Diagnostics", LogEventLevel.Error)
    .MinimumLevel.Override("Quartz", LogEventLevel.Warning)
    .Enrich.FromLogContext()
    .WriteTo.Async(c => c.File(allLogPath, rollingInterval: RollingInterval.Day, restrictedToMinimumLevel: LogEventLevel.Debug))
    .WriteTo.Async(c => c.File(errorLogPath, rollingInterval: RollingInterval.Day, restrictedToMinimumLevel: LogEventLevel.Error))
    .WriteTo.Async(c => c.Console())
    .CreateLogger();

try
{
    AppDomain.CurrentDomain.UnhandledException += UnhandledException;
    ThreadPool.GetMinThreads(out var workerThreads, out var completionPortThreads);
    ThreadPool.SetMinThreads(workerThreads * 2, workerThreads * 2);
    ThreadPool.GetMaxThreads(out workerThreads, out completionPortThreads);
    ThreadPool.SetMaxThreads(workerThreads * 2, completionPortThreads * 2);

    Log.Information("ServiceKeeper 正在启动，基目录：{BaseDirectory}", baseDirectory);

    var builder = WebApplication.CreateBuilder(new WebApplicationOptions
    {
        Args = args,
        ContentRootPath = baseDirectory,
        WebRootPath = Path.Combine(baseDirectory, "wwwroot")
    });

    builder.Host.UseWindowsService();

    Log.Information("当前主机启动环境-【{EnvironmentName}】", builder.Environment.EnvironmentName);

    var configuredUrls = builder.Configuration["urls"];
    var selfUrl = builder.Configuration["App:SelfUrl"];
    if (string.IsNullOrWhiteSpace(configuredUrls) && !string.IsNullOrWhiteSpace(selfUrl))
    {
        Log.Information("当前主机启动地址-【{SelfUrl}】", selfUrl);
        builder.WebHost.UseUrls(selfUrl);
    }
    else
    {
        Log.Information("当前主机启动地址-【{Urls}】", configuredUrls ?? "(default)");
    }

    builder.Host.UseAutofac();
    builder.Host.UseSerilog();
    await builder.Services.AddApplicationAsync<YiAbpWebModule>();
    var app = builder.Build();
    await app.InitializeApplicationAsync();
    await app.RunAsync();
}
catch (Exception ex)
{
    Log.Fatal(ex, "ServiceKeeper 启动或运行发生致命异常！");
}
finally
{
    Log.CloseAndFlush();
}

void UnhandledException(object sender, UnhandledExceptionEventArgs e)
{
    if (e.ExceptionObject is Exception ex)
    {
        Log.Fatal(ex, "AppDomain UnhandledException");
    }
    else
    {
        Log.Fatal("AppDomain UnhandledException: {ExceptionObject}", e.ExceptionObject);
    }
}
