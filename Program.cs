using System;
using System.ComponentModel;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;
using System.Text.Json;

namespace ConsoleApp
{
    class Program
    {
        static async Task Main(string[] args)
        {
            using (HttpClient client = new HttpClient())
            {
                try
                {
                    string url = "https://pokeapi.co/api/v2/pokemon";

                    HttpResponseMessage response = await client.GetAsync(url);
                    response.EnsureSuccessStatusCode();

                    string responseBody = await response.Content.ReadAsStringAsync();

                    var data = JsonSerializer.Deserialize<PokemonResponse>(responseBody);

                    foreach (var pokemon in data.results)
                    {
                        Console.WriteLine($"Pokemon: {pokemon.name}");
                    }
                }
                catch (HttpRequestException e)
                {
                    Console.WriteLine($"Request error: {e.Message}");
                }
            }
        }
    }
}

public class PokemonResponse
{
    public List<Pokemon> results { get; set; }
}

public class Pokemon
{
    public string name { get; set; }
    public string url { get; set; }
}