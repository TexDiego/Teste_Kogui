using Teste_Kogui.Models;
using Teste_Kogui.ViewModels;

namespace Teste_Kogui.Pages;

public partial class Section_01 : ContentPage
{
	private readonly Section_01_VM vm;

    public Section_01(ChaveCorList list)
	{
		InitializeComponent();
		vm = new Section_01_VM(list);
        BindingContext = vm;
    }
}