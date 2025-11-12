using Microsoft.Office.Interop.Word;
using System;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    internal class wordExporter
    {
        public void WordExport(DataGridView dataGridView1)
        {
            if (dataGridView1 == null || dataGridView1.Rows.Count <= 0)
            {
                MessageBox.Show("Данные для экспорта не обнаружены.", "Уведомление", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            var wordApp = new Microsoft.Office.Interop.Word.Application();
            wordApp.Visible = true;
            var wordDoc = wordApp.Documents.Add();

            try
            {
                InsertDataWord(wordDoc, dataGridView1);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Произошла ошибка при экспорте: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            finally
            {
                Marshal.ReleaseComObject(wordDoc);
                Marshal.ReleaseComObject(wordApp);
            }
        }
        private void InsertDataWord(Document doc, DataGridView dataGridView1)
        {
            var table = doc.Tables.Add(doc.Range(), dataGridView1.Rows.Count + 1, dataGridView1.Columns.Count);

            for (int j = 0; j < dataGridView1.Columns.Count; j++)
            {
                table.Rows[1].Cells[j + 1].Range.Text = dataGridView1.Columns[j].HeaderText;
            }

            for (int i = 0; i < dataGridView1.Rows.Count; i++)
            {
                for (int j = 0; j < dataGridView1.Columns.Count; j++)
                {
                    if (dataGridView1[j, i].Value != null)
                    {
                        table.Rows[i + 2].Cells[j + 1].Range.Text = dataGridView1[j, i].Value.ToString();
                    }
                }
            }

            table.Rows[1].Range.Font.Bold = 1;
            table.Rows[1].Range.ParagraphFormat.Alignment = WdParagraphAlignment.wdAlignParagraphCenter;
            table.Range.ParagraphFormat.SpaceAfter = 6;
            table.Borders.Enable = 1;
        }
    }
}
