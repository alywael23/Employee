using System;
using System.Collections.Generic;

namespace EmployeeLayoffCase1
{
    public class Department
    {
        public int DeptID { get; set; }
        public string DeptName { get; set; }

        private List<Employee> Staff = new List<Employee>();

        public void AddStaff(Employee e)
        {
            Staff.Add(e);
            e.EmployeeLayOff += RemoveStaff;
        }

        public void RemoveStaff(object sender, EmployeeLayOffEventArgs e)
        {
            Employee emp = sender as Employee;
            if (emp != null)
            {
                Staff.Remove(emp);
                Console.WriteLine($"Removed from Department: {emp.EmployeeID} due to {e.Cause}");
            }
        }
    }
}
