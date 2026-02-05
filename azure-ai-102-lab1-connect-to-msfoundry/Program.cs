using System.ClientModel.Primitives;
using Azure;
using Azure.AI.OpenAI;
using Azure.AI.Projects;
using Azure.Identity;
using Microsoft.Extensions.Configuration;
using OpenAI.Chat;

var env = Environment.GetEnvironmentVariable("DOTNET_ENVIRONMENT");

Console.WriteLine(env);

var configuration = new ConfigurationBuilder()
    .SetBasePath(Directory.GetCurrentDirectory())
    .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
    .AddJsonFile($"appsettings.{env}.json", optional: false, reloadOnChange: true)
    .AddEnvironmentVariables()
    .Build();

var endpoint = configuration.GetSection("AIPojectClient:Endpoint").Value!;
var apiKey = configuration.GetSection("AIPojectClient:ApiKey").Value!;

var azureOpenAIClient = new AzureOpenAIClient(
    endpoint: new Uri(endpoint),
    new AzureKeyCredential(apiKey));

var chatClient = azureOpenAIClient.GetChatClient("gpt-4o");

var result = chatClient.CompleteChat("List all the rainbow colors");
Console.WriteLine(result.Value.Content[0].Text);