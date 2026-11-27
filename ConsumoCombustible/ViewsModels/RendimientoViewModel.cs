using System.ComponentModel;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using ConsumoCombustible.Models;

namespace ConsumoCombustible.ViewModels
{
	public class RendimientoViewModel : INotifyPropertyChanged
	{
		private string _km = "";
		private string _litros = "";
		private string _rendimientoTexto = "";
		private string _nivel = "";
		private string _mensaje = "";

		public string Km { get => _km; set { _km = value; OnPropertyChanged(); } }
		public string Litros { get => _litros; set { _litros = value; OnPropertyChanged(); } }

		public string RendimientoTexto { get => _rendimientoTexto; set { _rendimientoTexto = value; OnPropertyChanged(); } }
		public string Nivel { get => _nivel; set { _nivel = value; OnPropertyChanged(); } }
		public string Mensaje { get => _mensaje; set { _mensaje = value; OnPropertyChanged(); } }

		public ICommand CalcularCommand { get; }

		public RendimientoViewModel()
		{
			CalcularCommand = new Command(Calcular);
		}

		private void Calcular()
		{
			RendimientoTexto = "";
			Nivel = "";
			Mensaje = "";

			if (!TryLeer(Km, out double km) || !TryLeer(Litros, out double litros))
			{
				Mensaje = "Captura kilómetros y litros con números válidos.";
				return;
			}

			if (km <= 0 || litros <= 0)
			{
				Mensaje = "Los kilómetros y los litros deben ser mayores que cero.";
				return;
			}

			var modelo = new Rendimiento { Kilometros = km, Litros = litros };
			double rendimiento = modelo.Calcular();

			Nivel = ObtenerNivel(rendimiento);
			RendimientoTexto = rendimiento.ToString("F2", CultureInfo.InvariantCulture) + " km/L";
		}

		private static string ObtenerNivel(double rendimiento)
		{
			if (rendimiento < 10) return "Bajo";
			if (rendimiento < 15) return "Medio";
			return "Alto";
		}

		private static bool TryLeer(string texto, out double valor)
		{
			valor = 0;
			if (string.IsNullOrWhiteSpace(texto)) return false;
			texto = texto.Trim().Replace(',', '.');
			return double.TryParse(texto, NumberStyles.Float, CultureInfo.InvariantCulture, out valor)
				   && double.IsFinite(valor);
		}

		public event PropertyChangedEventHandler? PropertyChanged;
		private void OnPropertyChanged([CallerMemberName] string? nombre = null)
		{
			PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nombre));
		}
	}
}