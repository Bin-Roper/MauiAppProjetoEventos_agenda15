using MauiAppProjetoEventos.Models;

namespace MauiAppProjetoEventos.Views;

public partial class ResumoEventoPage : ContentPage
{
    public ResumoEventoPage(Evento evento)
    {
        InitializeComponent();

        BindingContext = evento;
    }
}
