using System.ComponentModel;

namespace MauiAppProjetoEventos.Models;

public class Evento : INotifyPropertyChanged
{
    public List<string> LocaisDisponiveis { get; set; }

    public string Nome { get; set; }
    public DateTime DataInicio { get; set; }
    public DateTime DataTermino { get; set; }
    public string Local { get; set; }

    private int numeroParticipantes;
    public int NumeroParticipantes
    {
        get => numeroParticipantes;
        set
        {
            if (numeroParticipantes != value)
            {
                numeroParticipantes = value;
                PrecoTotal = numeroParticipantes * 59.90;
                OnPropertyChanged(nameof(NumeroParticipantes));
            }
        }
    }

    public string NumeroParticipantesString
    {
        get => numeroParticipantes.ToString();
        set
        {
            if (int.TryParse(value, out int num))
                NumeroParticipantes = num;
        }
    }

    private double precoTotal;
    public double PrecoTotal
    {
        get => precoTotal;
        set
        {
            if (precoTotal != value)
            {
                precoTotal = value;
                OnPropertyChanged(nameof(PrecoTotal));
            }
        }
    }

    // 👉 TimeSpan calculando automaticamente
    public TimeSpan Duracao => DataTermino - DataInicio;

    // 👉 Duração em dias para usar no XAML
    public int DuracaoEmDias => Duracao.Days;

    public event PropertyChangedEventHandler PropertyChanged;
    protected void OnPropertyChanged(string name) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
}
