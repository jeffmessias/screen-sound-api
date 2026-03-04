using ScreenSound_04.Modelos;
using System.Text.Json;
using ScreenSound_04.Filtros;

using (HttpClient client = new HttpClient())
{
    try
    {
        string resposta = await client.GetStringAsync("https://guilhermeonrails.github.io/api-csharp-songs/songs.json");
        var musicas = JsonSerializer.Deserialize<List<Musica>>(resposta)!;
        
        LinqFilter.FiltrarMusicasEmCSharp(musicas);

        //musicas[1].ExibirDetalhesDaMusica();
        //LinqFilter.FiltrarTodosOsGenerosMusicais(musicas);
        //LinqOrder.ExibirListaDeArtistasOrdenados(musicas);
        //LinqFilter.FiltrarArtistasPorGeneroMusical(musicas, "rock");
        //LinqFilter.FiltrarMusicasDeUmArtista(musicas, "U2");


        //var musicasPreferidasDoJeff = new MusicasPreferidas("Jeff");
        //musicasPreferidasDoJeff.AdicionarMusicasFavoritas(musicas[1]);
        //musicasPreferidasDoJeff.AdicionarMusicasFavoritas(musicas[377]);
        //musicasPreferidasDoJeff.AdicionarMusicasFavoritas(musicas[4]);
        //musicasPreferidasDoJeff.AdicionarMusicasFavoritas(musicas[6]);
        //musicasPreferidasDoJeff.AdicionarMusicasFavoritas(musicas[1467]);

        //var musicasPreferidasEmilly = new MusicasPreferidas("Emy");

        //musicasPreferidasEmilly.AdicionarMusicasFavoritas(musicas[500]);
        //musicasPreferidasEmilly.AdicionarMusicasFavoritas(musicas[637]);
        //musicasPreferidasEmilly.AdicionarMusicasFavoritas(musicas[428]);
        //musicasPreferidasEmilly.AdicionarMusicasFavoritas(musicas[13]);
        //musicasPreferidasEmilly.AdicionarMusicasFavoritas(musicas[71]);

        //musicasPreferidasEmilly.ExibirMusicasFavoritas();

        //musicasPreferidasEmilly.GerarArquivoJson();


    }
    catch (Exception ex)
    {
        Console.WriteLine($"Temos um problema: {ex.Message}");
    }

    // Mantém a janela do console aberta quando o programa terminar
    Console.WriteLine("Pressione ENTER para sair...");
    Console.ReadLine();
}
