using Microsoft.VisualBasic;
using System.Drawing.Drawing2D;
using System.IO;
using System.Linq.Expressions;
using System.Text;
using Tyuiu.VazhnikLN.Sprint7.Task0.V6.Lib;
namespace Tyuiu.VazhnikLN.Sprint6.Task0.V6
{
    public partial class FormMain : Form
    {
        public FormMain()
        {
            InitializeComponent();
        }
        DataService ds = new DataService();
        public static string[,] matrixdatapacients;

        // МЕТОД ДЛЯ ПОИСКА ПАЦИЕНТА
        private void SearchPacientButton_Click(object sender, EventArgs e)
        {
            try
            {
                string FIO = "ФИО: " + FIOTextBoxWrite.Text;
                string DateBirth = "Дата рождения: " + DateBirthTextBoxWrite.Text;
                string path = Path.Combine("C:", "DataSprint7", "DataPacients.csv");
                matrixdatapacients = ds.GetLoadDataPacients(path);
                int rows = matrixdatapacients.GetLength(0);
                int columns = matrixdatapacients.GetLength(1);
                dataGridViewTask.Rows.Clear();
                dataGridViewTask.Columns.Clear();
                dataGridViewTask.ColumnCount = columns;
                string[] mass = new string[columns];
                for (int i = 0; i < rows;  i++)
                {
                    if (matrixdatapacients[i, 0] == FIO && matrixdatapacients[i, 1] == DateBirth)
                    {
                        for (int j = 0; j < columns; j++)
                        {
                            mass[j] = matrixdatapacients[i, j];
                        }
                    }
                }      
                for (int i = 0; i < columns; i++)
                {
                    dataGridViewTask.Rows[0].Cells[i].Value = mass[i];
                }
            }
            catch
            {
                MessageBox.Show("Ошибка!", "Пациент с такими данными не найден.", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        // КНОПКА, ДЛЯ ИЗМЕНЕНИЯ ДАННЫХ О ПАЦИЕНТЕ
        private void DataChangesButton_Click(object sender, EventArgs e)
        {
            dataGridViewTask.ReadOnly = false;
            SaveChangesButton.Enabled = true;
        }
        private void SaveChangesButton_Click(Object sender, EventArgs e)
        {
            dataGridViewTask.EndEdit();
            saveFileDialogTask.FileName = "DataPacients.csv";
            saveFileDialogTask.InitialDirectory = Path.Combine("C:", "DataSprint7");
            saveFileDialogTask.ShowDialog();
            FileInfo fileinfo = new FileInfo(saveFileDialogTask.FileName);
            bool fileExit = fileinfo.Exists;
            if (fileExit)
            {
                File.Delete(saveFileDialogTask.FileName);
            }
            int rows = dataGridViewTask.RowCount;
            int columns = dataGridViewTask.ColumnCount;
            for (int i = 0; i < rows;  i++)
            {
                string gridFIO = dataGridViewTask.Rows[i].Cells[0].Value?.ToString() ?? "";
                string gridDateBirth = dataGridViewTask.Rows[i].Cells[1].Value?.ToString() ?? "";
                if (matrixdatapacients[i, 0] == gridFIO && matrixdatapacients[i, 1] == gridDateBirth)
                {
                    for (int j = 0; j < columns; j++)
                    {
                        matrixdatapacients[i, j] = dataGridViewTask.Rows[i].Cells[j].Value?.ToString() ?? "";
                    }
                }
            }
            string str = "";
            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < columns; j++)
                {
                    if (j != columns - 1)
                        str = str + matrixdatapacients[i, j] + ";";
                    else
                        str = str + matrixdatapacients[i, j];
                }
                str += Environment.NewLine;
            }
            File.WriteAllText(saveFileDialogTask.FileName, str, new UTF8Encoding(true));
            SaveChangesButton.Enabled = false;
        }
        private void HelpButton_Click(object sender, EventArgs e)
        {
            ForrmAbout forrmAbout = new ForrmAbout();
            forrmAbout.ShowDialog();
        }
        private void SaveTextButton_Click(object sender, EventArgs e)
        {
            DialogResult dialogResult = MessageBox.Show("Убедитесь, что вы записали данные о пациенте правильно!", "Примечание", MessageBoxButtons.YesNo, MessageBoxIcon.Information);
            if (dialogResult == DialogResult.Yes)
            {
                SaveNewPacientButton.Visible = true;
            }
        }
        private void AddPacientButton_Click(Object sender, EventArgs e)
        {
        dataGridViewTask.ReadOnly = false;
        SaveTextButton.Enabled = true;
        dataGridViewTask.Rows.Clear();
        dataGridViewTask.Columns.Clear();
                int columns = 7;
                dataGridViewTask.ColumnCount = columns;
                for (int i = 0; i < columns; i++)
                {
                    dataGridViewTask.Columns[i].Width = 150;
                }
                dataGridViewTask.Rows.Add();
            try
            {
                string path = Path.Combine("C:", "DataSprint7", "DataPacients.csv");
                matrixdatapacients = ds.GetLoadDataPacients(path);
            }
            catch
            {
                matrixdatapacients = new string[0, 7];
            }
        }
        private void SaveNewPacientButton_Click(object sender, EventArgs e)
        {

            dataGridViewTask.EndEdit();
            int columns = 7;
            string[] massnewpacient = new string[columns];
            DataGridViewRow dataRow = null;
            foreach (DataGridViewRow row in dataGridViewTask.Rows)
            {
                if (!row.IsNewRow)
                {
                    dataRow = row;
                }
            }

            if (dataRow != null)
            {
                for (int j = 0; j < columns; j++)
                {
                    massnewpacient[j] = dataRow.Cells[j].Value?.ToString() ?? "";
                }

                int oldRows = matrixdatapacients.GetLength(0);
                int rows = oldRows + 1;
                string[,] newmatrixdatapacients = new string[rows, columns];
                for (int i = 0; i < rows; i++)
                {
                    for (int j = 0; j < columns; j++)
                    {
                        if (i < oldRows)
                        {
                            newmatrixdatapacients[i, j] = matrixdatapacients[i, j];
                        }
                        else
                        {
                            newmatrixdatapacients[i, j] = massnewpacient[j];
                        }
                    }
                }

                saveFileDialogTask.FileName = "DataPacients.csv";
                saveFileDialogTask.InitialDirectory = Path.Combine("C:", "DataSprint7");

                if (saveFileDialogTask.ShowDialog() == DialogResult.OK)
                {
                    string fileName = saveFileDialogTask.FileName;
                    FileInfo fileinfo = new FileInfo(fileName);
                    if (fileinfo.Exists)
                    {
                        File.Delete(fileName);
                    }

                    StringBuilder str = new StringBuilder();
                    for (int i = 0; i < rows; i++)
                    {
                        for (int j = 0; j < columns; j++)
                        {
                            str.Append(newmatrixdatapacients[i, j]);
                            if (j != columns - 1)
                                str.Append(";");
                        }
                        str.AppendLine();
                    }

                    File.WriteAllText(fileName, str.ToString(), new UTF8Encoding(true));

                    MessageBox.Show("Новый пациент успешно добавлен!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    dataGridViewTask.Rows.Clear();
                    dataGridViewTask.ReadOnly = true;
                    SaveNewPacientButton.Visible = false;
                    SaveTextButton.Enabled = false;
                    matrixdatapacients = newmatrixdatapacients;
                }
            }
            else
            {
                MessageBox.Show("Нет данных для сохранения. Введите данные в строку добавления.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}
