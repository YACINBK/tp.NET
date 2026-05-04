var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();
builder.Services.AddHttpClient("SchoolApi", client =>
{
    var baseUrl = builder.Configuration["SchoolApiBaseUrl"] ?? "https://localhost:7001/";
    client.BaseAddress = new Uri(baseUrl);
});
builder.Services.AddTransient<HttpClient>(provider =>
    provider.GetRequiredService<IHttpClientFactory>().CreateClient("SchoolApi"));

var app = builder.Build();

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=SchoolClient}/{action=GetAllSchools}/{id?}");

app.Run();
