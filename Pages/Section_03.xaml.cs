using Teste_Kogui.ViewModels;

namespace Teste_Kogui.Pages;

public partial class Section_03 : ContentPage
{
	private readonly Section_03_VM vm;
	public Section_03()
	{
		InitializeComponent();
		vm = new();
		BindingContext = vm;
    }
}