using Teste_Kogui.Models;
using Teste_Kogui.ViewModels;

namespace Teste_Kogui.Pages;

public partial class Section_02 : ContentPage
{
	private readonly Section_02_VM vm;
    public Section_02(ChaveCorList list)
	{
		InitializeComponent();
		vm = new Section_02_VM(list);
        BindingContext = vm;
    }

	protected override async void OnAppearing()
	{
		base.OnAppearing();

		if (String.IsNullOrEmpty(vm.Phrase))
			await vm.LoadList();
    }
}