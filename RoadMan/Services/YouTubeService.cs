namespace RoadMan.Services
{
    using System.Net.Http;
    using System.Threading.Tasks;
    using System.Collections.Generic;
    using Newtonsoft.Json;
    using System.Linq;
    using RoadMan.Models;
    using RoadMan.Models.Tracks;

    public class YouTubeService
    {
      
        private readonly HttpClient _httpClient;
        private readonly string _apiKey;

        public YouTubeService(IConfiguration configuration)
        {
            _httpClient = new HttpClient();
            _apiKey = configuration["YouTubeAPI"]
                      ?? throw new Exception("YouTube API Key not found.");
        }

        public async Task<List<TrackResource>> GetVideosForTrack(string query)
        {
            string url = $"https://www.googleapis.com/youtube/v3/search?part=snippet&q={query}&type=video&maxResults=5&key={_apiKey}";
            var response = await _httpClient.GetAsync(url);
            if (!response.IsSuccessStatusCode) throw new Exception("Failed to fetch YouTube videos.");

            var content = await response.Content.ReadAsStringAsync();
            dynamic result = JsonConvert.DeserializeObject(content);

            var videos = new List<TrackResource>();
            foreach (var item in result.items)
            {
                videos.Add(new TrackResource
                {
                    Title = item.snippet.title.ToString(),
                    VideoUrl = $"https://www.youtube.com/watch?v={item.id.videoId}"
                });
            }

            return videos;
        }
    }

}
