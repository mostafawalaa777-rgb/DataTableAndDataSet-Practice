using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Runtime.Remoting.Messaging;
using System.Text;
using System.Threading.Tasks;

namespace DataSetPractice
{
    internal class Program
    {
        //Creat Employees Data Table
        static void CreatEmployeesColumns(DataTable EmployeesDT, string Name, Type type, bool IsAutoIncrement, bool IsReadOnly,
                 bool IsUnique, int AutoIncrementSpeed = 1, int AutoIncremntStep = 1, string Caption = "Null")
        {

            DataColumn DC = new DataColumn();

            DC.ColumnName = Name;
            DC.DataType = type;
            DC.Unique = IsUnique;
            DC.ReadOnly = IsReadOnly;
            DC.AutoIncrement = IsAutoIncrement;

            if( DC.AutoIncrement)
            {
                DC.AutoIncrementSeed = AutoIncrementSpeed;
                DC.AutoIncrementStep = AutoIncremntStep;
            }
            if (DC.Caption != "null")
            {
                DC.Caption = Caption;
            }
            EmployeesDT.Columns.Add(DC);
        }
        static void SetEmployeesPrimaryKey (DataTable EmployeesDT)
        {

            DataColumn[] PrimaryKeyColumn = new DataColumn[1];
            PrimaryKeyColumn[0] = EmployeesDT.Columns["ID"];
            EmployeesDT.PrimaryKey = PrimaryKeyColumn;
        }
        static void AddEmployees  (DataTable EmployeesDT)
        {
            EmployeesDT.Rows.Add (null, "Walaa Mostafa", "Egypt", 15000, DateTime.Now.ToString());
            EmployeesDT.Rows.Add(null, "Doaa Mostafa", "Egypt", 5000, new DateTime(2015, 12, 22));
            EmployeesDT.Rows.Add(null, "Shimaa Mostafa", "Iraq", 8000, new DateTime(2013, 1, 30));
            EmployeesDT.Rows.Add(null, "Mohamed Mostafa", "Dobai", 11000, new DateTime(2020, 7, 10));
            EmployeesDT.Rows.Add(null, "Amr Mostafa", "Syria", 15000, new DateTime(2011, 8, 13));
        }
        static void PrintEmployees(DataTable EmployeesDT)
        {
            foreach (DataRow row in EmployeesDT.Rows)
            {
                 Console.WriteLine( $"ID : {row["ID"]}\t Name : {row["Name"]} \t Country :{row["Country"]} \t Salary :{row["Salary"]} \t Date  : {((DateTime) row["Date"]).ToShortDateString()}");
            }
                 Console.WriteLine(new string('-', 100));
        }


        //Creat Department Data Table
        static void CreatDepartmentColumns(DataTable DepartmentsDT, string Name, Type type, bool IsAutoIncrement, bool IsReadOnly,
                 bool IsUnique, int AutoIncrementSpeed = 1, int AutoIncremntStep = 1, string Caption = "Null")
        {

            DataColumn DC = new DataColumn();

            DC.ColumnName = Name;
            DC.DataType = type;
            DC.Unique = IsUnique;
            DC.ReadOnly = IsReadOnly;
            DC.AutoIncrement = IsAutoIncrement;

            if (DC.AutoIncrement)
            {
                DC.AutoIncrementSeed = AutoIncrementSpeed;
                DC.AutoIncrementStep = AutoIncremntStep;
            }
            if (DC.Caption != "null")
            {
                DC.Caption = Caption;
            }
            DepartmentsDT.Columns.Add(DC);
        }
        static void SetDepartmentPrimaryKey(DataTable DepartmentsDT)
        {

            DataColumn[] PrimaryKeyColumn = new DataColumn[1];
            PrimaryKeyColumn[0] = DepartmentsDT.Columns["ID"];
            DepartmentsDT.PrimaryKey = PrimaryKeyColumn;
        }
        static void AddDepartments(DataTable DepartmentsDT)
        {
            DepartmentsDT.Rows.Add(null, "Marketing");
            DepartmentsDT.Rows.Add(null, "HR");
            DepartmentsDT.Rows.Add(null, "IT");
        }
        static void PrintDepartments(DataTable DepartmentsDT)
        {
            foreach (DataRow row in DepartmentsDT.Rows)
            {
                Console.WriteLine($"ID : {row["ID"]}\t Name : {row["Name"]}");
            }
            Console.WriteLine(new string('-', 100));
        }



        //Creat Data Set
        static DataSet AddDataTablsToDataSet (DataTable EmployeesDT, DataTable DepartmentsDT)
        {
            DataSet DataSet1 = new DataSet();
            DataSet1.Tables.Add(EmployeesDT);
            DataSet1.Tables.Add(DepartmentsDT);

            Console.WriteLine("\n\nAdd data tablse to dataset\n\n");
            foreach (DataRow row in DataSet1.Tables["EmployeesDT"].Rows)
            {
                Console.WriteLine($"ID : {row["ID"]}\t Name : {row["Name"]} \t Country :{row["Country"]} \t Salary :{row["Salary"]} \t Date  : {((DateTime)row["Date"]).ToShortDateString()}");
            }

            Console.WriteLine(new string('-', 100));

            foreach (DataRow row in DataSet1.Tables["DepartmentDT"].Rows)
            {
                Console.WriteLine($"ID : {row["ID"]}\t Name : {row["Name"]}");

            }

            return DataSet1;
        }
        static void Main ()
        {
            //Employee Data Table
            DataTable EmployeesDT = new DataTable("EmployeesDT");
            CreatEmployeesColumns(EmployeesDT, "ID",typeof(int), true, true, true);
            CreatEmployeesColumns(EmployeesDT, "Name", typeof(string), false, false, false);
            CreatEmployeesColumns(EmployeesDT, "Country", typeof(string), false, false, false);
            CreatEmployeesColumns(EmployeesDT, "Salary", typeof(double), false, false, false);
            CreatEmployeesColumns(EmployeesDT, "Date", typeof(DateTime), false, false, false);
            SetEmployeesPrimaryKey(EmployeesDT);
            AddEmployees(EmployeesDT);
            PrintEmployees(EmployeesDT );


            //Department Data Table
            DataTable DepartmentDT = new DataTable("DepartmentDT");
            CreatDepartmentColumns(DepartmentDT, "ID", typeof(int), true, true, true);
            CreatDepartmentColumns(DepartmentDT, "Name", typeof(string), false, false, false);
            SetDepartmentPrimaryKey(DepartmentDT);
            AddDepartments(DepartmentDT);
            PrintDepartments(DepartmentDT );

            // Data Set
            DataSet dataSet1 =  AddDataTablsToDataSet(EmployeesDT, DepartmentDT);

            Console.ReadKey();

        }


    }
}
