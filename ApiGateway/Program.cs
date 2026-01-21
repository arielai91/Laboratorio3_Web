using ApiGateway.Models;
using System.Net.Http.Json;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();

builder.Services.AddHttpClient("ApiEmpleado", (sp, client) =>
{
    var configuration = sp.GetRequiredService<IConfiguration>();
    var baseAddress = configuration.GetValue<string>("DownstreamApis:ApiEmpleado") ?? "http://localhost:5001";
    client.BaseAddress = new Uri(baseAddress);
});

builder.WebHost.UseUrls("http://0.0.0.0:5000");

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

var empleados = app.MapGroup("/empleados");

empleados.MapGet("/", (IHttpClientFactory clientFactory, HttpContext context) =>
    ProxyAsync(clientFactory, context, client => client.GetAsync("/empleados")));

empleados.MapGet("/{id:int}", (int id, IHttpClientFactory clientFactory, HttpContext context) =>
    ProxyAsync(clientFactory, context, client => client.GetAsync($"/empleados/{id}")));

empleados.MapPost("/", (EmpleadoRequest request, IHttpClientFactory clientFactory, HttpContext context) =>
    ProxyAsync(clientFactory, context, client => client.PostAsJsonAsync("/empleados", request)));

empleados.MapPut("/{id:int}", (int id, EmpleadoRequest request, IHttpClientFactory clientFactory, HttpContext context) =>
    ProxyAsync(clientFactory, context, client => client.PutAsJsonAsync($"/empleados/{id}", request)));

empleados.MapDelete("/{id:int}", (int id, IHttpClientFactory clientFactory, HttpContext context) =>
    ProxyAsync(clientFactory, context, client => client.DeleteAsync($"/empleados/{id}")));

app.Run();

static async Task<IResult> ProxyAsync(
    IHttpClientFactory clientFactory,
    HttpContext context,
    Func<HttpClient, Task<HttpResponseMessage>> send)
{
    var client = clientFactory.CreateClient("ApiEmpleado");
    var response = await send(client);

    if (response.Headers.Location is Uri location)
    {
        context.Response.Headers.Location = location.ToString();
    }

    if (response.Content is null)
    {
        return Results.StatusCode((int)response.StatusCode);
    }

    var content = await response.Content.ReadAsStringAsync();
    if (string.IsNullOrEmpty(content))
    {
        return Results.StatusCode((int)response.StatusCode);
    }

    var contentType = response.Content.Headers.ContentType?.ToString();
    return Results.Content(content, contentType, statusCode: (int)response.StatusCode);
}
