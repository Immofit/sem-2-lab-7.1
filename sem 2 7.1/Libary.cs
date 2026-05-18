using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TextGeneratorLib
{
    public static class Generator
    {

        public static async Task<string> GenerateText(int stringsCount)
        {
            string saveText = string.Empty;
            for (int i = 0; i < stringsCount; i++)
            {
                await Task.Delay(1);
                saveText += "[" + i + "] Тестовая строка\n";
            }
            return saveText;
        }

        public static async Task<string> LoadFileAsync(string path) => await File.ReadAllTextAsync(path);
        public static async Task SaveFileAsync(string path, string text) => await File.WriteAllTextAsync(path, text);
    }
}
