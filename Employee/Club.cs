using System;
using System.Collections.Generic;

namespace EmployeeLayoffCase1
{
    public class Club
    {
        public int ClubID { get; set; }
        public string ClubName { get; set; }

        private List<Employee> Members = new List<Employee>();

        public void AddMember(Employee e)
        {
            Members.Add(e);
            e.EmployeeLayOff += RemoveMember;
        }

        public void RemoveMember(object sender, EmployeeLayOffEventArgs e)
        {
            Employee emp = sender as Employee;

            if (emp != null && e.Cause == LayOffCause.VacationStock)
            {
                Members.Remove(emp);
                Console.WriteLine($"Removed from Club: {emp.EmployeeID} due to {e.Cause}");
            }
        }
    }
}
