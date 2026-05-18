using System;
using System.Windows.Forms;
using TextGeneratorLib;

namespace sem_2_7._1
{
    public partial class Form1 : Form
    {
        public Form1() => InitializeComponent();

      
        private async void btnGenerate_Click(object sender, EventArgs e)
        {
            btnGenerate.Enabled = false;
            try
            {
                if (int.TryParse(txtLinesCount.Text, out int count) && count > 0)
                {
                    string text = await Generator.GenerateText(count);
                    txtProgram.AppendText(text);
                }
                else
                {
                    MessageBox.Show("Введите корректное количество строк!", "Ошибка",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            finally
            {
                btnGenerate.Enabled = true;
            }
        }

     
        private void btnClearProgram_Click(object sender, EventArgs e) => txtProgram.Clear();

      
        private void btnCopyToFile_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(txtProgram.Text))
                txtFile.AppendText(txtProgram.Text);
        }

     
        private async void btnLoadFile_Click(object sender, EventArgs e)
        {
            using var open = new OpenFileDialog
            {
                Filter = "Текстовые файлы|*.txt|Все файлы|*.*"
            };

            if (open.ShowDialog() == DialogResult.OK)
            {
                btnLoadFile.Enabled = false;
                try
                {
                    string text = await Generator.LoadFileAsync(open.FileName);
                    txtFile.AppendText(text);
                }
                finally
                {
                    btnLoadFile.Enabled = true;
                }
            }
        }

   
        private async void btnSaveFile_Click(object sender, EventArgs e)
        {
            using var save = new SaveFileDialog
            {
                Filter = "Текстовые файлы|*.txt|Все файлы|*.*"
            };

            if (save.ShowDialog() == DialogResult.OK)
            {
                btnSaveFile.Enabled = false;
                try
                {
                    await Generator.SaveFileAsync(save.FileName, txtFile.Text);
                    MessageBox.Show("Сохранено!", "Готово",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                finally
                {
                    btnSaveFile.Enabled = true;
                }
            }
        }

        private void btnClearFile_Click(object sender, EventArgs e) => txtFile.Clear();

        private void btnCopyToProgram_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(txtFile.Text))
                txtProgram.AppendText(txtFile.Text);
        }
    }
}