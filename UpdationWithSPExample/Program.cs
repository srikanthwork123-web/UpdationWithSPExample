using System;
using System.Data.SqlClient;
using System.Data;

namespace UpdationWithSPExample
{
    class Program
    {
        static void Main()
        {
            //accept values from keyboard
            Console.Write("Enter Existing EmpID: ");
            int empId = Convert.ToInt32(Console.ReadLine());
            Console.Write("Enter EmpName: ");
            string empName = Console.ReadLine();
            Console.Write("Enter Salary: ");
            decimal sal = Convert.ToDecimal(Console.ReadLine());

            //create reference variables
            SqlConnection cn;
            SqlCommand cmd;
            SqlParameter p1, p2, p3;

            //create objects
            cn = new SqlConnection();
            cmd = new SqlCommand();
            p1 = new SqlParameter();
            p2 = new SqlParameter();
            p3 = new SqlParameter();

            //calling properties
            cn.ConnectionString = "data source=DESKTOP-13B42NJ; integrated security=yes; initial catalog=company";
            cmd.CommandText = "UpdateEmployee";
            cmd.Connection = cn;
            cmd.CommandType = CommandType.StoredProcedure;
            p1.ParameterName = "@empid";
            p2.ParameterName = "@empname";
            p3.ParameterName = "@salary";
            p1.Value = empId;
            p2.Value = empName;
            p3.Value = sal;
            cmd.Parameters.Add(p1);
            cmd.Parameters.Add(p2);
            cmd.Parameters.Add(p3);

            //calling methods
            cn.Open();
            int n = cmd.ExecuteNonQuery();
            cn.Close();

            Console.WriteLine(n + " rows updated");
            Console.ReadKey();
        }
    }
}
/*output:
 * Enter Existing EmpID: 202
Enter EmpName: ellonmask
Enter Salary: 30000
1 rows updated
*/



