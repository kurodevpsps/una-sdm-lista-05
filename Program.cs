using static System.Console;
using System.Net.Http.Headers;

WriteLine("Digite o ID para consulta de usuário: ");
int idUsuario = int.Parse(ReadLine());

string url = $"https://api.github.com/user/{idUsuario}";

WriteLine($"Consultando o ID: {idUsuario} + {url}");

try
{
    using var client = new HttpClient();

    client.DefaultRequestHeaders.Add("User-Agent", "Abraao");

    var response = await client.GetAsync(url);
    response.EnsureSuccessStatusCode();

    var content = await response.Content.ReadAsStringAsync();
    var dados = System.Text.Json.JsonSerializer.Deserialize<GitPesquisa.Models.Dados>(content);
    if(dados != null)
    {
        WriteLine($"Nome: {dados.Nome}");
        WriteLine($"Empresa: {dados.Empresa}");
        WriteLine($"Localização: {dados.Localização}");
        WriteLine($"Login: {dados.Login}");
    }
    else
    {
        WriteLine("ID não encontrado");
    }
}
catch (Exception ex)
{
    WriteLine($"Erro ao consultar o ID: {ex.Message}");
}