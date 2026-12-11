using System.Data.Common;
using System.Runtime.CompilerServices;

namespace Tyuiu.VazhnikLN.Sprint7.Task0.V6.Lib
{
    public class DataService 
    {

        public string[,] GetLoadDataFN(string path)
        {
            string[] lines = File.ReadAllLines(path);
            int rows = lines.Length;
            int columns = lines[0].Split(";").Length;
            string[,] matrix = new string[rows, columns];
            for (int i = 0; i < rows; i++)
            {
                string[] parts = lines[i].Split(";");
                for (int j = 0; j < columns; j++)
                {
                    matrix[i, j] = parts[j].Trim();
                }
            }
            return matrix;
        }
        public string[,] GetLoadDataPacients(string path)
        {
            string[] lines = File.ReadAllLines(path);
            int rows = lines.Length;
            int columns = lines[0].Split(";").Length;
            string[,] matrix = new string[rows, columns];
            for (int i = 0; i < rows; i++)
            {
                string[] parts = lines[i].Split(";");
                for (int j = 0; j < columns; j++)
                {
                    matrix[i, j] = parts[j].Trim();
                }
            }
            return matrix;
        }
    }
}
