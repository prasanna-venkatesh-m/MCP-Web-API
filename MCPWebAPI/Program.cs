using MCPWebAPI.Controllers;
using Microsoft.Extensions.AI;
using OpenAI;
using OpenAI.Chat;
using Scalar.AspNetCore;
using System.ClientModel;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

builder.Services.AddSingleton<BookingController>();

builder.Services.AddTransient<IEnumerable<AITool>>(sp =>
{
    var controller = sp.GetRequiredService<BookingController>();

    var toolList = new List<AITool>();
    // This is the correct, explicit way to create the tool
    toolList.Add(AIFunctionFactory.Create(
        method: controller.BookTicket,
        name: "BookComedyShowTicket",
        description: "Books a comedy show ticket for a specific name and date."
    ));
    toolList.Add(AIFunctionFactory.Create(
        method: controller.GetAllTickets,
        name: "GetAllBookedTickets",
        description: "Retrieves ALL booked comedy show tickets."
    ));
    toolList.Add(AIFunctionFactory.Create(
        method: controller.GetTicketById,
        name: "GetComedyShowTicketById",
        description: "Fetches a SINGLE comedy show ticket using the Ticket ID."
    ));
    toolList.Add(AIFunctionFactory.Create(
        method: controller.UpdateTicket,
        name: "UpdateComedyShowTicket",
        description: "Updates an EXISTING comedy show ticket details like name and booking date."
    ));
    toolList.Add(AIFunctionFactory.Create(
        method: controller.DeleteTicket,
        name: "CancelComedyShowTicket",
        description: "CANCELS a booked comedy show ticket permanently. This action cannot be undone."
    ));

    return toolList;
});

builder.Services.AddMcpServer(options =>
{
    //options.Title = "Booking API Agent";
})
.WithHttpTransport()
.WithToolsFromAssembly(typeof(Program).Assembly);

builder.Services.AddChatClient(services =>
{
    var groqApiKey = builder.Configuration["Groq:ApiKey"]!;
    var groqEndpoint = new Uri("https://api.groq.com/openai/v1");
    var openAIClient = new OpenAIClient(
        new ApiKeyCredential(groqApiKey),
        new OpenAIClientOptions { Endpoint = groqEndpoint }
    );

    IChatClient groqChatClient = openAIClient.GetChatClient("llama-3.3-70b-versatile").AsIChatClient();

    return new ChatClientBuilder(groqChatClient)
    .UseFunctionInvocation(configure: options =>
    {
        // This stops the LLM from calling your tool 3 times.
        // It will call once, get the result, and then MUST give the final answer.
        options.MaximumIterationsPerRequest = 1;
    })
    .Build();
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.MapMcp(); // Adds /sse and /messages endpoints

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
