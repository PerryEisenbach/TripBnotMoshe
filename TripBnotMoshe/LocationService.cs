using System.Net.Http;
using System.Net.Http.Json;
using DTO;

namespace TripBnotMoshe
{
    public class LocationService
    {
        private readonly HttpClient client;

        public LocationService()
        {
            client = new HttpClient
            {
                BaseAddress = new Uri("https://localhost:7094/api/")
            };
        }

        public async Task<List<LocationDTO>> GetLocations()
        {
            return await client.GetFromJsonAsync<List<LocationDTO>>("Locations/latest");
        }
    }
}