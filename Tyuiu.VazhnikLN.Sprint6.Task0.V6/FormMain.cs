using System.Drawing.Drawing2D;
using System.IO;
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
                    else
                    {
                        continue;
                    }
                }
                for (int i = 0; i < columns; i++)
                {
                    DataOutput.AppendText(mass[i] + Environment.NewLine);
                }
                DataOutput.Update();
                
                
            }
            catch
            {
                MessageBox.Show("Ошибка!", "Пациент с такими данными не найден.", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void DataChangesButton_Click(object sender, EventArgs e)
        {
            DataOutput.ReadOnly = false;
            SaveChangesButton.Enabled = true;
        }
        private void SaveChangesButton_Click(Object sender, EventArgs e)
        {

            string[] mass = DataOutput.Lines;
            saveFileDialogTask.FileName = "DataPacients.csv";
            saveFileDialogTask.InitialDirectory = Path.Combine("C:", "DataSprint7");
            saveFileDialogTask.ShowDialog();
            FileInfo fileinfo = new FileInfo(saveFileDialogTask.FileName);
            bool fileExit = fileinfo.Exists;
            if (fileExit)
            {
                File.Delete(saveFileDialogTask.FileName);
            }
            int rows = matrixdatapacients.GetLength(0);
            int columns = matrixdatapacients.GetLength(1);
            for (int i = 0; i < rows;  i++)
            {
                if (matrixdatapacients[i, 0] == mass[0] && matrixdatapacients[i, 1] == mass[1])
                {
                    for (int j = 0; j < columns; j++)
                    {
                        matrixdatapacients[i, j] = mass[j];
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
            DataOutput.ReadOnly = false;
            SaveTextButton.Enabled = true;
        }
        private void SaveNewPacientButton_Click(object sender, EventArgs e)
        {
            string path = Path.Combine("C:", "DataSprint7", "DataPacients.csv");
            matrixdatapacients = ds.GetLoadDataPacients(path);
            DataOutput.ReadOnly = false;
            string[] massnewpacient = DataOutput.Lines;
            int rows = matrixdatapacients.GetLength(0) + 1;
            int columns = matrixdatapacients.GetLength(1);
            string[,] newmatrixdatapacients = new string[rows, columns];
            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < columns; j++)
                {
                    if (i <= rows - 2)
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
            saveFileDialogTask.ShowDialog();
            FileInfo fileinfo = new FileInfo(saveFileDialogTask.FileName);
            bool fileExit = fileinfo.Exists;
            if (fileExit)
            {
                File.Delete(saveFileDialogTask.FileName);
            }
            string str = "";
            for (int i = 0; i < rows + 0; i++)
            {
                for (int j = 0; j < columns; j++)
                {
                    if (j != columns - 1)
                        str = str + newmatrixdatapacients[i, j] + ";";
                    else
                        str = str + newmatrixdatapacients[i, j];
                }
                str += Environment.NewLine;
            }
            File.WriteAllText(saveFileDialogTask.FileName, str, new UTF8Encoding(true));
            DataOutput.Clear();
            DataOutput.ReadOnly = true;
            SaveNewPacientButton.Visible = false;
        }
    }
}
