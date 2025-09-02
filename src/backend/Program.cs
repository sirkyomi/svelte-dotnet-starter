var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();

if (builder.Environment.IsDevelopment()) {
    builder.Services.AddCors(c => {
        c.AddPolicy("AllowDev", policy => {
            policy.AllowAnyOrigin()
                .AllowAnyMethod()
                .AllowAnyHeader();
        });
    });
}

var app = builder.Build();
app.MapOpenApi();

app.UseDefaultFiles();
app.UseStaticFiles();
app.MapFallbackToFile("index.html");

if (app.Environment.IsDevelopment()) {
    app.UseCors("AllowDev");
}

var todos = new List<Todo> {
    new Todo { Id = 1, Title = "Learn Svelte", Done = false },
    new Todo { Id = 2, Title = "Build API", Done = true }
};


var api = app.MapGroup("/api");
api.MapGet("/todos", () => todos);
api.MapGet("/todos/{id}", (int id) => {
    var todo = todos.FirstOrDefault(t => t.Id == id);
    return todo is not null ? Results.Ok(todo) : Results.NotFound();
});
api.MapPost("/todos", (Todo todo) => {
    todo.Id = todos.Max(t => t.Id) + 1;
    todos.Add(todo);
    return Results.Created($"/todos/{todo.Id}", todo);
});

app.Run();

record Todo {
    public int Id { get; set; }
    public string Title { get; set; } = default!;
    public bool Done { get; set; }
}