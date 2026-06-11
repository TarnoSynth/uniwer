using System;
using System.Net.Http;
using System.Threading.Tasks;

class Program
{
    static async Task Main(string[] args)
    {
        Console.WriteLine("API Example Application - Version 1");
        Console.WriteLine("Application started.");
        Console.WriteLine("Sending HTTP request to GitHub API...");
        Console.WriteLine();

        string response = await SendHttpRequest();

        Console.WriteLine("Response from API:");
        Console.WriteLine(response);
    }

    static async Task<string> SendHttpRequest()
    {
        using HttpClient client = new HttpClient();

        client.DefaultRequestHeaders.Add("User-Agent", "ApiExampleApp");

        string url = "https://api.github.com";

        HttpResponseMessage response = await client.GetAsync(url);

        response.EnsureSuccessStatusCode();

        string responseBody = await response.Content.ReadAsStringAsync();

        return responseBody;
    }
}
