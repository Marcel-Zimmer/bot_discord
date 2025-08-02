using Discord;
using Discord.Interactions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using YoutubeExplode;
using YoutubeExplode.Search;

public class MusicAutocompleteHandler : AutocompleteHandler
{
    private readonly YoutubeClient _youtubeClient = new YoutubeClient();
    public override async Task<AutocompletionResult> GenerateSuggestionsAsync(
        IInteractionContext context,
        IAutocompleteInteraction autocompleteInteraction,
        IParameterInfo parameter,
        IServiceProvider services)
    {
        string? userInput = (autocompleteInteraction.Data.Current.Value as string)?.Trim();

        if (string.IsNullOrWhiteSpace(userInput))
        {
            return AutocompletionResult.FromSuccess();
        }
        var searchResults = _youtubeClient.Search.GetVideosAsync(userInput);
        List<VideoSearchResult> limitedResults = await searchResults.Take(5).ToListAsync();

        var suggestions = new List<AutocompleteResult>();

        foreach (var video in limitedResults)
        {
            string suggestionName = video.Title.Length > 51 ? video.Title.Substring(0, 50) + "..." : video.Title;
            string sug =suggestionName + $" - Duração: {video.Duration:mm\\:ss}";
            suggestions.Add(new AutocompleteResult(sug, video.Id.Value));
        }

        return AutocompletionResult.FromSuccess(suggestions);
    }
}