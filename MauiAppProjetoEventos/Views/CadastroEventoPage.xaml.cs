using MauiAppProjetoEventos.Models;
using System.ComponentModel;

namespace MauiAppProjetoEventos.Views;

public partial class CadastroEventoPage : ContentPage
{
    public Evento Evento { get; set; }

    public CadastroEventoPage()
    {
        InitializeComponent();

        Evento = new Evento
        {
            DataInicio = DateTime.Today,
            DataTermino = DateTime.Today
        };
        // Locais disponíveis
        Evento.LocaisDisponiveis = new List<string>
    {
        "Salão Royal Garden",
        "Espaço Harmonia",
        "Chácara Recanto Feliz",
        "Auditório Central",
        "Villa Premier"
    };

        // Inicializa as propriedades auxiliares de binding
        Evento.NumeroParticipantesString = "0";

        BindingContext = Evento;
    }

    private async void OnCadastrarClicked(object sender, EventArgs e)
    {
        // Atualiza o número de participantes e calcula o preço total
        if (int.TryParse(Evento.NumeroParticipantesString, out int participantes))
            Evento.NumeroParticipantes = participantes;

        await Navigation.PushAsync(new ResumoEventoPage(Evento));
    }
}
