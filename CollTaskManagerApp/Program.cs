using Microsoft.AspNetCore.Mvc;
using CollTaskManagerApp.Services;
using CollTaskManagerApp.implementation;
var builder = WebApplication.CreateBuilder(args);
builder.Services.AddRazorPages(options =>
{
    options.Conventions.ConfigureFilter(new IgnoreAntiforgeryTokenAttribute());
});
builder.Services.AddSingleton<UsersCatalog>();
builder.Services.AddSingleton<ITaskService, InMemoryTaskService>();

var app = builder.Build();
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.MapRazorPages();
app.Run();
