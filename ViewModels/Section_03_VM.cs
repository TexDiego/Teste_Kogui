using CommunityToolkit.Mvvm.ComponentModel;
using System.Diagnostics;
using System.Text;
using Teste_Kogui.Models;

namespace Teste_Kogui.ViewModels
{
    public partial class Section_03_VM : ObservableObject
    {
        [ObservableProperty] private string figure = string.Empty;

        public Section_03_VM()
        {
            Figure = GenerateImage();
        }

        private static string GenerateImage()
        {
            int charsPorLinha = 101;
            StringBuilder resultado = new();

            foreach (char c in Matriz.Value)
            {
                if (char.IsDigit(c))
                {
                    int digito = c - '0';
                    resultado.Append(digito % 2 == 0 ? " " : "#");
                }
                else
                {
                    resultado.Append(c);
                }
            }

            StringBuilder finalText = new();
            string processado = resultado.ToString();

            for (int i = 0; i < processado.Length; i += charsPorLinha)
            {
                int tamanhoLinha = Math.Min(charsPorLinha, processado.Length - i);
                finalText.AppendLine(processado.Substring(i, tamanhoLinha));
            }

            return finalText.ToString();
        }
    }
}
