using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Threading;
using Microsoft.Web.WebView2.Core;
using DTO;

namespace TripBnotMoshe
{
    public partial class MapWindow : Window
    {
        private readonly HttpClient http = new HttpClient();
        private DispatcherTimer timer = new DispatcherTimer(); 

        public MapWindow()
        {
            InitializeComponent();
            Loaded += async (_, __) => await InitAsync();
        }

        private async Task InitAsync()
        {
            await MapView.EnsureCoreWebView2Async();

            MapView.CoreWebView2.NavigateToString(GetMapHtml());

            await Task.Delay(500);

            await LoadLocations();
            StartAutoRefresh();
        }

        private void StartAutoRefresh()
        {
            timer.Interval = TimeSpan.FromSeconds(5);
            timer.Tick += async (s, e) => await LoadLocations();
            timer.Start();
        }

        private async Task LoadLocations()
        {
            try
            {
                var url = "https://localhost:7094/api/Locations/latest";

                var locations = await http.GetFromJsonAsync<List<LocationDTO>>(url);

                if (locations == null || MapView.CoreWebView2 == null)
                    return;

                await MapView.CoreWebView2.ExecuteScriptAsync("clearMap();");

                foreach (var loc in locations)
                {
                    var user = loc.UserId?.Replace("'", "");

                    string js = $"addMarker({loc.Latitude}, {loc.Longitude}, '{user}');";

                    await MapView.CoreWebView2.ExecuteScriptAsync(js);
                }
            }
            catch
            {
                MessageBox.Show("לא ניתן לטעון את המיקומים. אנא בדוק את חיבור האינטרנט שלך או נסה שוב מאוחר יותר.", "שגיאה", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private string GetMapHtml()
        {
            return @"
<!DOCTYPE html>
<html>
<head>
<meta charset='utf-8' />

<link rel='stylesheet' href='https://unpkg.com/leaflet/dist/leaflet.css'/>
<script src='https://unpkg.com/leaflet/dist/leaflet.js'></script>

<style>
    html, body { margin:0; padding:0; height:100%; }
    #map { height:100vh; width:100%; }
</style>

</head>

<body>
<div id='map'></div>

<script>
    var map = L.map('map').setView([32.0853, 34.7818], 10);

    L.tileLayer('https://{s}.basemaps.cartocdn.com/light_all/{z}/{x}/{y}{r}.png', {
        attribution: '© OpenStreetMap contributors © CARTO'
    }).addTo(map);

    function addMarker(lat, lng, text) {
        L.marker([lat, lng])
            .addTo(map)
            .bindPopup(text);
    }

    function clearMap() {
        map.eachLayer(function(layer) {
            if (layer instanceof L.Marker) {
                map.removeLayer(layer);
            }
        });
    }
</script>

</body>
</html>";
        }
    }
}