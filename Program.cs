// Importa as bibliotecas que vamos usar
using System;
using System.Reflection;
using System.Threading.Tasks;
using Discord.Interactions;
using Discord;
using Discord.Commands;
using Discord.WebSocket;
using Microsoft.Extensions.DependencyInjection; // Usado para injeção de dependência

public class Program
{
    private readonly DiscordSocketClient _client;
    private readonly InteractionService _interactionService;
    private readonly IServiceProvider _services;
    public Program()
    {
        _services = new ServiceCollection()
            .AddSingleton<DiscordSocketClient>()
            .AddSingleton(x => new InteractionService(x.GetRequiredService<DiscordSocketClient>()))
            .AddSingleton<MusicAutocompleteHandler>() 
            .BuildServiceProvider();

        _client = _services.GetRequiredService<DiscordSocketClient>();
        _interactionService = _services.GetRequiredService<InteractionService>();
    }    

    public static void Main(string[] args)
        => new Program().MainAsync().GetAwaiter().GetResult();

    public async Task MainAsync()
    {
        _client.Log += Log;
        _interactionService.Log += Log;
        _client.Ready += ClientReady;

        var token = "";
        await _client.LoginAsync(TokenType.Bot, token);
        await _client.StartAsync();

        await Task.Delay(-1);
    }
    public async Task ClientReady()
    {
        await _interactionService.AddModulesAsync(Assembly.GetEntryAssembly(), _services);
        ulong guildId = 335467445902901250;
        await _interactionService.RegisterCommandsToGuildAsync(guildId, true);
        Console.WriteLine("Comandos registrados com sucesso!");
        _client.InteractionCreated += HandleInteractionAsync;
    }
    private async Task HandleInteractionAsync(SocketInteraction interaction)
    {
        try
        {
            var context = new SocketInteractionContext(_client, interaction);
            await _interactionService.ExecuteCommandAsync(context, _services);
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex);
            if (interaction.HasResponded)
                await interaction.FollowupAsync("Ocorreu um erro ao executar o comando!", ephemeral: true);
            else
                await interaction.RespondAsync("Ocorreu um erro ao executar o comando!", ephemeral: true);
        }
    }

    private Task Log(LogMessage msg)
    {
        Console.WriteLine(msg.ToString());
        return Task.CompletedTask;
    }    

}