using System;
using System.Data;
using System.Data.Common;
using System.Data.SqlClient;
using System.Globalization;
using static System.Reflection.Metadata.BlobBuilder;

class DataAcces
{
    DbConnection? conn = null;
    SqlDataAdapter? adapter = null;
    DataTable? booksTable = null;
    DataSet? dataSet = null;
    public DataAcces()
    {
        string connectionString = "Data Source=DESKTOP-6E9TGOF\\SQLEXPRESS02;Initial Catalog=Library;Integrated Security=True;Connect Timeout=30;Encrypt=False";
        conn = new SqlConnection(connectionString);
    }

    public void ShowBooks()
    {
        try
        {
            string query = "SELECT * FROM Books";
            adapter = new SqlDataAdapter(query, (SqlConnection)conn);
            booksTable = new DataTable();
            adapter.Fill(booksTable);
            Console.WriteLine("Books: ");

            Console.WriteLine($"{"Id",-5} {"Name",-70} {"Pages",-10} {"YearPress",-10}");
            Console.WriteLine(new string('-', 100));

            foreach (DataRow row in booksTable.Rows)
            {
                Console.WriteLine($"{row["Id"],-5} {row["Name"],-70} {row["Pages"],-10} {row["YearPress"],-10}");
            }

        }
        catch (Exception ex)
        {
            Console.WriteLine("error : " + ex.Message);
        }
    }
    public void SelectBookById()
    {
        Console.Write("Zehmet olmasa secmek istediyiniz kitabin Id-sini daxil edin: ");
        var id = Console.ReadLine();
        if (int.TryParse(id, out var result))
        {

            DataRow selectedRow = booksTable.Rows
                .Cast<DataRow>()
                .FirstOrDefault(r => Convert.ToInt32(r["Id"]) == result);

            if (selectedRow == null)
            {
                Console.WriteLine("Bele Id-li kitab tapilmadi");
            }
            else
            {
                Console.WriteLine("Secilmis kitab:");
                Console.WriteLine($"{selectedRow["Id"],-5} {selectedRow["Name"],-70} {selectedRow["Pages"],-10} {selectedRow["YearPress"],-10}");
                UpdateOrDelete(selectedRow);
            }
        }
        else
        {
            Console.WriteLine("yanlis input");
        }
    }
    public void UpdateOrDelete(DataRow selectedRow)
    {
        dataSet = new DataSet();

        Console.WriteLine("Update etmek isteyirsiniz yoxsa Delete? - U / D");
        string answ = Console.ReadLine().ToUpper();

        if (answ == "U")
        {
            Console.WriteLine($"Hansini deyisdirmek isteyirsiniz\n 1.Name\n 2.Page\n 3.YearPress - (1,2,3)");
            int answer;
            while (true)
            {
                string input = Console.ReadLine();
                if (int.TryParse(input, out answer))
                    break;
                Console.WriteLine("yanlis input");
            }
            if (answer == 1)
            {
                Console.Write("Yeni adi daxil edin: ");
                SqlCommandBuilder builder = new SqlCommandBuilder(adapter);
                string newName = Console.ReadLine();
                selectedRow["Name"] = newName;
                adapter.Update(booksTable);
                Console.WriteLine("ugurla Update edildi.");

            }
            else if (answer == 2)
            {
                Console.Write("Yeni sehife sayini daxil edin: ");
                SqlCommandBuilder builder = new SqlCommandBuilder(adapter);
                int newPage = int.Parse(Console.ReadLine());
                selectedRow["Pages"] = newPage;
                adapter.Update(booksTable);
                Console.WriteLine("ugurla Update edildi.");

            }
            else if (answer == 3)
            {
                Console.Write("Yeni buraxilis ilini daxil edin: ");
                SqlCommandBuilder builder = new SqlCommandBuilder(adapter);
                int newYear = int.Parse(Console.ReadLine());
                selectedRow["YearPress"] = newYear;
                adapter.Update(booksTable);
                Console.WriteLine("ugurla Update edildi.");
            }
            else
            {
                Console.WriteLine("yanlis input");
            }
        }
        else if (answ == "D")
        {
            string queryS_Card = "SELECT * FROM S_Cards";
            SqlDataAdapter dataAdapterS_Cards = new SqlDataAdapter(queryS_Card, (SqlConnection)conn);
            dataAdapterS_Cards.Fill(dataSet, "S_Cards");
            DataTable table = dataSet.Tables["S_Cards"];
            foreach (DataRow item in table.Rows)
            {
                if (Convert.ToInt32(item["Id_Book"]) == Convert.ToInt32(selectedRow["Id"]))
                {
                    item.Delete();
                }
            }
            SqlCommandBuilder builderS_Cards = new SqlCommandBuilder(dataAdapterS_Cards);
            dataAdapterS_Cards.Update(dataSet, "S_Cards");

            string queryT_Cards = "SELECT * FROM T_Cards";
            SqlDataAdapter dataAdapterT_Cards = new SqlDataAdapter(queryT_Cards, (SqlConnection)conn);
            dataAdapterT_Cards.Fill(dataSet, "T_Cards");
            DataTable T_Cards = dataSet.Tables["T_Cards"];
            foreach (DataRow item in T_Cards.Rows)
            {
                if (Convert.ToInt32(item["Id_Book"]) == Convert.ToInt32(selectedRow["Id"]))
                {
                    item.Delete();
                }
            }
            SqlCommandBuilder builderT_Cards = new SqlCommandBuilder(dataAdapterT_Cards);
            dataAdapterT_Cards.Update(dataSet, "T_Cards");

            selectedRow.Delete();
            SqlCommandBuilder builderBooks = new SqlCommandBuilder(adapter);
            adapter.Update(booksTable);

            Console.WriteLine("Ugurla silindi!");
        }
        InsertData();
    }

    public void InsertData()
    {
        Console.WriteLine("Books tablesine data insert etmek isteyirsiniz? Yes(Y) / No(N)");
        string answer = Console.ReadLine().ToUpper();
        if (answer == "Y")
        {
            int nextId = booksTable.AsEnumerable().Max(r => r.Field<int>("Id")) + 1;
            Console.WriteLine("Kitabin adini daxil edin");
            string name = Console.ReadLine();

            int page;
            while (true)
            {
                Console.WriteLine("Kitabin sehife sayini daxil edin");
                string input = Console.ReadLine();
                if (int.TryParse(input, out page))
                    break;
                Console.WriteLine("Xəta: Zəhmət olmasa düzgün ədəd daxil edin!");
            }

            int yearPress;
            while (true)
            {
                Console.WriteLine("Kitabin nesr olunma tarixini daxil edin");
                string input = Console.ReadLine();
                if (int.TryParse(input, out yearPress))
                    break;
                Console.WriteLine("Xəta: Zəhmət olmasa düzgün il daxil edin!");
            }

            Console.WriteLine("Kitabin temasini secin ve Idsini daxil edin");
            string queryThemes = "SELECT * FROM Themes";
            SqlDataAdapter dataAdapterForThemes = new SqlDataAdapter(queryThemes, (SqlConnection)conn);

            dataAdapterForThemes.Fill(dataSet, "Themes");


            Console.WriteLine($@" {"Id",-5} {"Name"}");
            foreach (DataRow row in dataSet.Tables["Themes"].Rows)
            {
                Console.WriteLine($" {row["Id"],-5} {row["Name"]}");
            }
            int id_Theme;
            while (true)
            {
                Console.WriteLine("\n-> ");
                string input = Console.ReadLine();
                if (int.TryParse(input, out id_Theme))
                    if (dataSet.Tables["Themes"].AsEnumerable().Any(r => r.Field<int>("Id") == id_Theme))
                        break;
                Console.WriteLine("Xeta: zehmet olmasa duzgun id daxil edin");
            }

            Console.WriteLine("Kitabin categoriyasini secin ve Idsini daxil edin");
            string queryCategories = "SELECT * FROM Categories";
            SqlDataAdapter dataAdapterForCategories = new SqlDataAdapter(queryCategories, (SqlConnection)conn);

            dataAdapterForCategories.Fill(dataSet, "Categories");


            Console.WriteLine($@" {"Id",-5} {"Name"}");
            foreach (DataRow row in dataSet.Tables["Categories"].Rows)
            {
                Console.WriteLine($" {row["Id"],-5} {row["Name"]}");
            }

            int id_Category;
            while (true)
            {
                Console.WriteLine("\n-> ");
                string input = Console.ReadLine();
                if (int.TryParse(input, out id_Category))
                    if (dataSet.Tables["Categories"].AsEnumerable().Any(r => r.Field<int>("Id") == id_Category))
                        break;
                Console.WriteLine("Xeta: zehmet olmasa duzgun id daxil edin");
            }


            Console.WriteLine("Kitabin muellifini secin ve Idsini daxil edin");
            string queryAuthors = "SELECT * FROM Authors";
            SqlDataAdapter dataAdapterforAuthors = new SqlDataAdapter(queryAuthors, (SqlConnection)conn);

            dataAdapterforAuthors.Fill(dataSet, "Authors");


            Console.WriteLine($@" {"Id",-5} {"Name",-15} {"LastName"}");
            foreach (DataRow row in dataSet.Tables["Authors"].Rows)
            {
                Console.WriteLine($" {row["Id"],-5} {row["FirstName"],-15} {row["LastName"]}");
            }
            int id_Authors;
            while (true)
            {
                Console.WriteLine("\n-> ");
                string input = Console.ReadLine();
                if (int.TryParse(input, out id_Authors))
                    if (dataSet.Tables["Authors"].AsEnumerable().Any(r => r.Field<int>("Id") == id_Authors))
                        break;
                Console.WriteLine("Xeta: zehmet olmasa duzgun id daxil edin");
            }

            Console.WriteLine("Kitabin nesriyyatini secin ve Idsini daxil edin");
            string queryPress = "SELECT * FROM Press";
            SqlDataAdapter dataAdapterForPress = new SqlDataAdapter(queryPress, (SqlConnection)conn);

            dataAdapterForPress.Fill(dataSet, "Press");


            Console.WriteLine($@" {"Id",-5} {"Name"}");
            foreach (DataRow row in dataSet.Tables["Press"].Rows)
            {
                Console.WriteLine($" {row["Id"],-5} {row["Name"]}");
            }
            int id_Press;
            while (true)
            {
                Console.WriteLine("\n-> ");
                string input = Console.ReadLine();
                if (int.TryParse(input, out id_Press))
                    if (dataSet.Tables["Press"].AsEnumerable().Any(r => r.Field<int>("Id") == id_Press))
                        break;
                Console.WriteLine("Xeta: zehmet olmasa duzgun id daxil edin");
            }

            Console.Write("kommenti daxil edin: ");
            string comment = Console.ReadLine();

            Console.Write("kitabin sayini daxil edin ");
            int quantity;
            while (true)
            {
                Console.WriteLine("\n-> ");
                string input = Console.ReadLine();
                if (int.TryParse(input, out quantity))
                    break;
                Console.WriteLine("Xeta: yanlis input");
            }

            DataRow newRow = booksTable.NewRow();
            newRow["Id"] = nextId;
            newRow["Name"] = name;
            newRow["Pages"] = page;
            newRow["YearPress"] = yearPress;
            newRow["Id_Author"] = id_Authors;
            newRow["Id_Themes"] = id_Theme;
            newRow["Id_Category"] = id_Category;
            newRow["Id_Press"] = id_Press;
            newRow["Comment"] = comment;
            newRow["Quantity"] = quantity;

            booksTable.Rows.Add(newRow);

            SqlCommandBuilder builder = new SqlCommandBuilder(adapter);
            adapter.Update(booksTable);

            Console.WriteLine("Kitab ugurla elave edildi!");


        }
        else
        {
            Console.WriteLine("Bye!");
        }
    }
}
class Program
{
    static void Main(string[] args)
    {
        DataAcces dataAcces = new DataAcces();
        dataAcces.ShowBooks();
        dataAcces.SelectBookById();
    }
}