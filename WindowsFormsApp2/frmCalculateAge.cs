using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp2
{
    public partial class frmCalculateAge : Form
    {
        public frmCalculateAge()
        {
            InitializeComponent();
        }

        private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
        {
            DateTime BirthDate = dateTimePicker1.Value;
            DateTime CurrentDate = DateTime.Now;

            if (BirthDate > CurrentDate) return;

            int years = CurrentDate.Year - BirthDate.Year;
            if (CurrentDate < BirthDate.AddYears(years))
            {
                years--;
            }

           
            DateTime lastYearBirthday = BirthDate.AddYears(years);
            int months = 0;
            while (lastYearBirthday.AddMonths(months + 1) <= CurrentDate)
            {
                months++;
            }

            
            int days = (CurrentDate - lastYearBirthday.AddMonths(months)).Days;

            TimeSpan difference = CurrentDate - BirthDate;

            long totalMonths = (years * 12) + months;       // إجمالي الأشهر
            long totalWeeks = (long)(difference.TotalDays / 7);
            long totalDays = (long)difference.TotalDays;       
            long totalHours = (long)difference.TotalHours;     
            long totalMinutes = (long)difference.TotalMinutes; 
            long totalSeconds = (long)difference.TotalSeconds; 

            label9.Text = years.ToString();        
            label10.Text = totalMonths.ToString(); 
            label11.Text = totalWeeks.ToString();  
            label12.Text = totalDays.ToString();   
            label13.Text = totalHours.ToString();  
            label14.Text = totalMinutes.ToString();
            label15.Text = totalSeconds.ToString();

            label16.Text = $"{years} سنة و {months} شهر و {days} يوم";
        }
    }
}
