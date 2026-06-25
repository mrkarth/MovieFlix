using MovieFlix.Models;
using Newtonsoft.Json;

namespace MovieFlix.Services
{
    public class MovieService
    {
        private readonly HttpClient _httpClient;

        private string apiKey = "Replace with your API KEY";

        public MovieService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<List<Movie>> SearchMovies(string movieName)
        {
            string url =
                $"https://www.omdbapi.com/?apikey={apiKey}&s={movieName}";

            var response =
                await _httpClient.GetStringAsync(url);

            var result =
                JsonConvert.DeserializeObject<MovieResponse>(response);

            return result?.Search ?? new List<Movie>();
        }
    }
}