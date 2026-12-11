using Tyuiu.VazhnikLN.Sprint7.Task0.V6.Lib;
namespace Tyuiu.VazhnikLN.Sprint7.Task0.V6.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void CheckValidGetLoadDataFN()
        {
            DataService ds = new DataService();
            string path = Path.Combine("C:", "DataSprint7", "FIO+Birth.cvs");
            string[,] res = ds.GetLoadDataFN(path);
            string[,] wait = { { "ФИО: Буданаев Игорь Сергеевич", "Дата рождения: 28.12.2004" } };
            CollectionAssert.AreEqual(wait, res);
        }
        [TestMethod]
        public void CheckValidGetLoadDataPacients()
        {
            DataService ds = new DataService();
            string path = Path.Combine("C:", "DataSprint7", "DataPacients.csv");
            string[,] res = ds.GetLoadDataPacients(path);
            string[,] wait = { { "ФИО: Буданаев Игорь Сергеевич", "Дата рождения: 28.12.2004", "Рост: 186 см", "Вес: 73 кг", "Диагноз: Блокада левой ножки пучка Гиса", "Учет у врача: Отсутсвует" } };
            CollectionAssert.AreEqual(wait, res);
        }
    }
}
