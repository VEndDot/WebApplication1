using System.Text.Json;
using WebApplication1.Models;

var builder = WebApplication.CreateBuilder(args);

var app = builder.Build();

app.UseRouting();

app.UseEndpoints(endpoints =>
{
    endpoints.MapGet("/", async (HttpContext context) =>
    {
        await context.Response.WriteAsync("Welcome to the home page.");
    });

    endpoints.MapGet("/employees", async (HttpContext context) =>
    {
        context.Response.ContentType = "text/html";
        await context.Response.WriteAsync("<h2>Employees</h2>");
        await context.Response.WriteAsync("<ul>");
        foreach (var emp in EmployeesRepository.GetEmployees())
        {
            await context.Response.WriteAsync($"<li><b>{emp.Name}</b>: {emp.Position} {emp.Salary}</li>");
        }
        await context.Response.WriteAsync("</ul>");
    });

    endpoints.MapGet("/employees/{id:int}", async (HttpContext context) =>
    {
        var id = context.Request.RouteValues["id"];

        var employeeId = int.Parse(id.ToString());

        var employee = EmployeesRepository.GetEmployeeById(employeeId);

        context.Response.ContentType = "text/html";
        await context.Response.WriteAsync("<h2>Employee</h2>");
        if (employee is not null)
        {
            await context.Response.WriteAsync($"Name: {employee.Name}<br/>" +
                                              $"Position: {employee.Position}<br/>" +
                                              $"Salary: {employee.Salary}");
        }
        else
        {
            context.Response.StatusCode = 404;
            await context.Response.WriteAsync("Employee is not found!");
        }
    });

    endpoints.MapPost("/employees", async(HttpContext context) =>
    {
        using var reader = new StreamReader(context.Request.Body);
        var body = await reader.ReadToEndAsync();
        try
        {
            var emp = JsonSerializer.Deserialize<Employee>(body);

            if (emp is null || emp.Id <= 0)
            {
                context.Response.StatusCode = 400;
                return;
            }

            EmployeesRepository.AddEmployee(emp);

            context.Response.StatusCode = 201;
            await context.Response.WriteAsync("Employee added successfully.");
        }
        catch (Exception ex)
        {
            context.Response.StatusCode = 400;
            await context.Response.WriteAsync(ex.ToString());
            return;
        }
    });

    endpoints.MapPut("/employees", async (HttpContext context) =>
    {
        using var reader = new StreamReader(context.Request.Body);
        var body = await reader.ReadToEndAsync();
        var emp = JsonSerializer.Deserialize<Employee>(body);

        var result = EmployeesRepository.UpdateEmployee(emp);
        if (result)
        {
            context.Response.StatusCode = 204;
            await context.Response.WriteAsync("Employee is update!");
            return;
        }
        else
        {
            await context.Response.WriteAsync("Employee is not found!");
        }
    });

    endpoints.MapDelete("/employees/{id:int}", async (HttpContext context) =>
    {
        var id = context.Request.RouteValues["id"];
        var employeeId = int.Parse(id.ToString());
        if (context.Request.Headers["Authorization"] == "frank")
        {
            var result = EmployeesRepository.DeleteEmployee(employeeId);

            if (result)
            {
                await context.Response.WriteAsync("Employee is delete!");
            }
            else
            {
                context.Response.StatusCode = 404;
                await context.Response.WriteAsync("Employee is not found!");
            }
        }
        else
        {
            context.Response.StatusCode = 401;
            await context.Response.WriteAsync("You are not access!");
        }
    });
});

app.Run();