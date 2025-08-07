using System;

namespace EmployeeLayoffCase1
{
    public class Employee
    {
        public event EventHandler<EmployeeLayOffEventArgs> EmployeeLayOff;

        protected virtual void OnEmployeeLayOff(EmployeeLayOffEventArgs e)
        {
            EmployeeLayOff?.Invoke(this, e);
        }

        public int EmployeeID { get; set; }
        public DateTime BirthDate { get; set; }
        public int VacationStock { get; set; }

        public virtual void EndOfYearOperation()
        {
            if (VacationStock < 0)
                OnEmployeeLayOff(new EmployeeLayOffEventArgs { Cause = LayOffCause.VacationStock });

            int age = DateTime.Now.Year - BirthDate.Year;
            if (age > 60)
                OnEmployeeLayOff(new EmployeeLayOffEventArgs { Cause = LayOffCause.Age });
        }
    }
}
