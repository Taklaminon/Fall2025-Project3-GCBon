using Azure.AI.OpenAI;
using Fall2025_Project3_GCBon.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System.ClientModel;

var builder = WebApplication.CreateBuilder(args);

// Read password from secrets
var dbPassword = builder.Configuration["DbPassword"];

// Replace placeholder in connection string
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")!;
connectionString += $";Password={dbPassword}";

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(connectionString));

// Add services to the container.
builder.Services.AddDatabaseDeveloperPageExceptionFilter();

builder.Services.AddDefaultIdentity<IdentityUser>(options => options.SignIn.RequireConfirmedAccount = true)
    .AddEntityFrameworkStores<ApplicationDbContext>();
builder.Services.AddControllersWithViews();

var openAiKey = builder.Configuration["OpenAiApiKey"];

builder.Services.AddSingleton(sp =>
{
    var endpoint = new Uri("https://fall2025-aif-eastus2.cognitiveservices.azure.com/");
    var key = new ApiKeyCredential(openAiKey);
    var client = new AzureOpenAIClient(endpoint, key);
    return client.GetChatClient("gpt-4.1-nano");
});


var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseMigrationsEndPoint();
}
else
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.MapRazorPages()
   .WithStaticAssets();

app.Run();
