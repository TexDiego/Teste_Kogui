using Teste_Kogui.Models;

namespace Teste_Kogui.ViewModels
{
    public class Section_01_VM
    {
        private readonly ChaveCorList ChaveCorList;
        public List<ChaveCor> List { get; private set; }

        public Section_01_VM(ChaveCorList list)
        {
            ChaveCorList = list;
            List =
            [
                new ChaveCor { Cor = "MagentaFuchsia", Componente = "(vazio)"},
                new ChaveCor { Cor = "White", Componente = "para"},
                new ChaveCor { Cor = "Blue", Componente = "Pares"},
                new ChaveCor { Cor = "Green", Componente = "alterar"},
                new ChaveCor { Cor = "Black", Componente = "#"},
                new ChaveCor { Cor = "WebOrange", Componente = "e"},
                new ChaveCor { Cor = "Yellow", Componente = "impares"},
                new ChaveCor { Cor = "Red", Componente = "\" \""},
                new ChaveCor { Cor = "Coconut", Componente = "Busca"},
                new ChaveCor { Cor = "CyanAqua", Componente = "primos" }
            ];

            foreach (var item in List)
            {
                ChaveCorList.List[item.Cor] = item.Componente;
            }
        }
    }
}