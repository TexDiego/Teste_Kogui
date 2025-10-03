using CommunityToolkit.Mvvm.ComponentModel;
using System.Collections.ObjectModel;
using System.Diagnostics;
using Teste_Kogui.Models;
using Teste_Kogui.Services;

namespace Teste_Kogui.ViewModels
{
    public partial class Section_02_VM(ChaveCorList list) : ObservableObject
    {
        [ObservableProperty] private ObservableCollection<KeyValuePair<string, string>> colorsList = [];
        [ObservableProperty] private string phrase = string.Empty;
        
        private readonly ColorApiService api = new();
        
        private readonly ChaveCorList ChaveCorList = list;
        private readonly List<string> Hex =
            [
                "#0000FF", "#00FF00", "#FFFFFF", "#FF0000", "#FFA500", "#FFFF00", "#000000"
            ];

        public async Task LoadList()
        {
            try
            {
                foreach (var h in Hex)
                {
                    var color = await api.GetColorNameAsync(h);

                    if (color != null)
                    {
                        ColorsList.Add(new KeyValuePair<string, string>(h, color));
                    }
                    else
                    {
                        Debug.WriteLine($"Failed to retrieve color info for hex: {h}");
                    }
                }

                GeneratePhrase();
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Error fetching color data: {ex.Message}");
            }
        }

        private void GeneratePhrase()
        {
            foreach (var color in ColorsList)
            {
                if (ChaveCorList.List.TryGetValue(color.Value.Replace(" ", ""), out var componente))
                {
                    Phrase += componente + " ";
                }
            }
        }
    }
}