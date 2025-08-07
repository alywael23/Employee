using System;
using System.Collections.Generic;

namespace EmployeeLayoffCase1
{
    //case 1: Employee Layoff based on Vacation Stock and Age
    class Program
    {
        static void Main(string[] args)
        {
            // Create employee with VacationStock < 0 and Age > 60
            Employee emp1 = new Employee
            {
                EmployeeID = 1,
                BirthDate = new DateTime(1950, 1, 1),
                VacationStock = -5
            };

            // Create department and club
            Department dept = new Department { DeptID = 100, DeptName = "IT Department" };
            Club club = new Club { ClubID = 200, ClubName = "Sports Club" };

            // Register employee
            dept.AddStaff(emp1);
            club.AddMember(emp1);

            // Run operation to check layoff
            emp1.EndOfYearOperation();
        }
    }
}
