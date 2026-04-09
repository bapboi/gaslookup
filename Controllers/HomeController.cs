using System.Diagnostics;
using gastrackerapp.Data;
using gastrackerapp.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;

namespace gastrackerapp.Controllers;

public class HomeController : Controller
{
    private readonly IConfiguration _config;
    private readonly AppDbContext _context;

    public HomeController(IConfiguration config, AppDbContext context)
    {
        _config = config;
        _context = context;
    }

    public IActionResult Index()
    {
        return View();
    }

    [HttpGet]
    public async Task<IActionResult> ScrapeAndMap(string zipcode)
    {
        if (string.IsNullOrEmpty(zipcode))
            return BadRequest("Zipcode is required");
        zipcode = zipcode.Trim();

        var cached = await _context.CachedSearches.FirstOrDefaultAsync(x => x.ZipCode == zipcode);

        if (cached != null && (DateTime.Now - cached.LastUpdated).TotalHours < 6)
        {
            var cachedStations = JsonConvert.DeserializeObject<List<GasStation>>(
                cached.RawJsonData
            );
            return Json(cachedStations);
        }

        string cwd = Directory.GetCurrentDirectory();
        string path = "gaspricelookup/gasbuddy-mcp-price-tracker/gas_tool.py";
        string venvPythonPath = "gaspricelookup/gasbuddy-mcp-price-tracker/venv/bin/python";
        path = Path.Combine(cwd, path);
        venvPythonPath = Path.Combine(cwd, venvPythonPath);
        Console.WriteLine($"checking for py: {venvPythonPath}");
        Console.WriteLine($"checking for valid path: {path}");

        var startInfo = new ProcessStartInfo
        {
            FileName = venvPythonPath,
            Arguments = $"\"{path}\" \"{zipcode}\"",
            RedirectStandardOutput = true,
            UseShellExecute = false,
            CreateNoWindow = true,
        };

        string output = "";
        using (var process = Process.Start(startInfo))
        {
            using (var reader = process.StandardOutput)
            {
                output = await reader.ReadToEndAsync();
            }
        }

        var stations =
            JsonConvert.DeserializeObject<List<GasStation>>(output) ?? new List<GasStation>();
        if (stations == null || stations.Count == 0)
        {
            return Ok(new List<GasStation>());
        }
        var topStations = stations.OrderBy(s => s.Price).Take(5).ToList();
        string googleKey = _config["GoogleSettings:ApiKey"];
        using var client = new HttpClient();
        foreach (var s in topStations)
        {
            if (s.Address == "Unknown Address")
                continue;

            var geocodeUrl =
                $"https://maps.googleapis.com/maps/api/geocode/json?address={Uri.EscapeDataString(s.Address + "," + zipcode)}&key={googleKey}";
            var geoResponse = await client.GetStringAsync(geocodeUrl);
            dynamic geoData = JsonConvert.DeserializeObject(geoResponse);

            if (geoData.status == "OK")
            {
                s.Latitude = geoData.results[0].geometry.location.lat;
                s.Longitude = geoData.results[0].geometry.location.lng;
            }
        }

        var jsonToSave = JsonConvert.SerializeObject(topStations);
        if (cached == null)
        {
            _context.CachedSearches.Add(
                new CachedSearch
                {
                    ZipCode = zipcode,
                    LastUpdated = DateTime.Now,
                    RawJsonData = jsonToSave,
                }
            );
        }
        else
        {
            cached.LastUpdated = DateTime.Now;
            cached.RawJsonData = jsonToSave;
        }

        await _context.SaveChangesAsync();

        return Json(topStations);
    }

    /* public async Task<IActionResult> ScrapeAndMap(string zipcode)
     {
         string cwd = Directory.GetCurrentDirectory();
         string path = Path.Combine(
             cwd,
             "gasbuddypricetracker",
             "gasbuddy-mcp-price-tracker",
             "gas_tool.py"
         );
 
         string venvPythonPath = Path.Combine(
             cwd,
             "gasbuddypricetracker",
             "gasbuddy-mcp-price-tracker",
             "venv", // or .venv
             "bin",
             "python"
         );
         var startInfo = new ProcessStartInfo
         {
             FileName = venvPythonPath,
             Arguments = $"\"{path}\" \"{zipcode}\"",
             RedirectStandardOutput = true,
             UseShellExecute = false,
             CreateNoWindow = true,
         };
         string output = "";
         using (var process = Process.Start(startInfo))
         {
             using (var reader = process.StandardOutput)
             {
                 output = await reader.ReadToEndAsync();
             }
         }
         var stations =
             JsonConvert.DeserializeObject<List<GasStation>>(output) ?? new List<GasStation>();
         string googleKey = _config["GoogleSettings:ApiKey"];
         using var client = new HttpClient();
         foreach (var s in stations)
         {
             if (s.Address == "Unknown Address")
                 continue;
             var geocodeUrl =
                 $"https://maps.googleapis.com/maps/api/geocode/json?address={Uri.EscapeDataString(s.Address + "," + zipcode)}&key={googleKey}";
             var geoResponse = await client.GetStringAsync(geocodeUrl);
             dynamic geoData = JsonConvert.DeserializeObject(geoResponse);
             if (geoData.status == "OK")
             {
                 s.Latitude = geoData.results[0].geometry.location.lat;
                 s.Longitude = geoData.results[0].geometry.location.lng;
             }
         }
         return Json(stations);
     }*/

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(
            new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier }
        );
    }
}
