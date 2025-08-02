using Discord;
using Discord.Interactions;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using YoutubeExplode;
using YoutubeExplode.Common;
using YoutubeExplode.Search;

public class InteractionModule : InteractionModuleBase<SocketInteractionContext>
{
    private readonly YoutubeClient _youtubeClient = new();
    [SlashCommand("ping", "Recebe uma resposta de teste do bot.")]
    public async Task PingAsync()
    {
        await ReplyAsync("Pong!");
    }

    [SlashCommand("tocar_uma", "Busca uma música no YouTube e mostra opções para tocar.")]
    public async Task TocaUmaAsync(
        [Autocomplete(typeof(MusicAutocompleteHandler))]
        [Summary("busca", "O nome ou URL da música que você quer ouvir.")] string musica)
    {

        await DeferAsync();
        var video = await _youtubeClient.Videos.GetAsync(musica);
            var embed = new EmbedBuilder()
                .WithTitle(video.Title)
                .WithImageUrl(video.Thumbnails.GetWithHighestResolution().Url)
                .WithDescription($"Duração: {video.Duration:mm\\:ss}\nAutor: {video.Author.ChannelTitle}")
                .WithUrl(video.Url)
                .WithColor(Color.Red)
                .Build();
 
            await FollowupAsync($"Você selecionou: `{video.Title}`. Preparando para tocar!", embed: embed);
    }
}



