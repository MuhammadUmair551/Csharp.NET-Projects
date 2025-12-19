using Background_Stock_Checker___Logger.Services;
using Background_Stock_Checker___Logger.Listeners;
using Background_Stock_Checker___Logger.Services;
using System.Diagnostics;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();

builder.Services.AddSingleton<StockService>();
builder.Services.AddHostedService<StockBackgroundWorker>();

builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession();

Trace.Listeners.Add(new FileTraceListener("Logs/app-log.txt"));
BooleanSwitch debugSwitch = new BooleanSwitch("DebugMode", "Enable debug mode logs");
TraceSwitch traceSwitch = new TraceSwitch("TraceLevel", "Controls trace logging");

var app = builder.Build();

app.UseStaticFiles();
app.UseSession();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

debugSwitch.Enabled = true;
traceSwitch.Level = TraceLevel.Verbose; 


app.Run();
