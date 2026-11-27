using ConsumoCombustible.ViewModels;

namespace ConsumoCombustible.Views
{
	public partial class RendimientoPage : ContentPage
	{
		public RendimientoPage()
		{
			InitializeComponent();
			BindingContext = new RendimientoViewModel();
		}
	}
}