using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Azure.AI.OpenAI;
using System.ClientModel;
using Fall2025_Project3_lhle1.Models;
using Microsoft.Extensions.Options;
using VaderSharp2;
using OpenAI.Chat;

namespace Fall2025_Project3_lhle1.Services
{
    public class AiSentimentService : IAiSentimentService
    {
        private readonly ChatClient _chatClient;
        private readonly SentimentIntensityAnalyzer _analyzer = new();

        public AiSentimentService(IOptions<AzureOpenAIOptions> options)
        {
            var cfg = options.Value;

            // Azure AI Foundry endpoint + key from your config/secrets
            var azureClient = new AzureOpenAIClient(
                new Uri(cfg.Endpoint),
                new ApiKeyCredential(cfg.ApiKey));

            // Deployment name, e.g. "gpt-4.1-nano"
            _chatClient = azureClient.GetChatClient(cfg.DeploymentName);
        }

        // ------- MOVIE REVIEWS (10) -------

        public async Task<List<ReviewSentiment>> GetMovieReviewsAsync(
            Movie movie,
            IEnumerable<Actor> actors)
        {
            string title = movie.Title ?? "this movie";
            string yearText = movie.Year != 0 ? $"({movie.Year})" : string.Empty;
            string actorList = string.Join(", ", actors.Select(a => a.Name));

            string prompt =
                $"Write exactly 10 short, one-sentence reviews for the movie \"{title}\" {yearText}. " +
                $"You may mention these actors: {actorList}. " +
                "Return them numbered 1-10, one per line, with no extra commentary.";

            string text = await CallChatAsync(prompt);
            var lines = ParseNumberedLines(text, 10);

            return Analyze(lines);
        }

        // ------- ACTOR TWEETS (20) -------

        public async Task<List<ReviewSentiment>> GetActorTweetsAsync(
            Actor actor,
            IEnumerable<Movie> movies)
        {
            string actorName = actor.Name ?? "this actor";
            string movieList = string.Join(", ", movies.Select(m => m.Title));

            string prompt =
                $"Write exactly 20 short fake tweets about actor {actorName}. " +
                $"You can reference these movies: {movieList}. " +
                "Return them numbered 1-20, one per line, with no extra commentary.";

            string text = await CallChatAsync(prompt);
            var lines = ParseNumberedLines(text, 20);

            return Analyze(lines);
        }

        // ------- INTERNAL HELPERS -------

        private async Task<string> CallChatAsync(string prompt)
        {
            List<ChatMessage> messages =
            [
                new SystemChatMessage(
                    "You output only numbered lines, one per review/tweet, no explanations."),
                new UserChatMessage(prompt)
            ];

            ChatCompletion completion = await _chatClient.CompleteChatAsync(messages);
            return completion.Content[0].Text;
        }

        private static IEnumerable<string> ParseNumberedLines(string text, int maxCount)
        {
            return text
                .Split('\n')
                .Select(line => line.Trim())
                .Where(line => !string.IsNullOrWhiteSpace(line))
                .Select(line =>
                {
                    int dot = line.IndexOf('.');
                    if (dot > 0 && dot < line.Length - 1)
                    {
                        return line[(dot + 1)..].Trim();
                    }
                    return line;
                })
                .Take(maxCount);
        }

        // This is where your VaderSharp2 logic lives
        private List<ReviewSentiment> Analyze(IEnumerable<string> texts)
        {
            var list = new List<ReviewSentiment>();

            foreach (var text in texts)
            {
                // Your snippet, but reusing the existing _analyzer field
                var result = _analyzer.PolarityScores(text);

                // result.Compound is what we call Score
                var label = result.Compound > 0.05 ? "Positive"
                           : result.Compound < -0.05 ? "Negative"
                           : "Neutral";

                list.Add(new ReviewSentiment
                {
                    Text = text,
                    Label = label,
                    Score = result.Compound
                });
            }

            return list;
        }
    }
}
