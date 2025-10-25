using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Attendance.Business;
using Attendance.Data.Models;

namespace Attendance.UI
{
    public partial class ManualLogForm : Form
    {
        private readonly string _userId;
        private readonly DateTime _workDate;
        private readonly string _employeeName;

        public ManualLogForm()
        {
            InitializeComponent();

        }

        public ManualLogForm(string userId, DateTime workDate, string employeeName)
        {
            InitializeComponent();

            _userId = userId;
            _workDate = workDate;
            _employeeName = employeeName;
            label1.Text = _userId;
            label2.Text = PersianCalendarHelper.ToPersianDateDateString(_workDate);
            label3.Text = _employeeName;
            //throw new NotImplementedException();
        }

        public AttendanceLog GetNewLog()
        {
            
            return new AttendanceLog
            {
                UserId = this._userId, // از پارامتر سازنده
                
                RecordTime = _workDate.AddTicks(dateTimePicker1.Value.TimeOfDay.Ticks),
                // سایر فیلدها مانند VerifyMode, ProcessingStatus در لایه Repository تنظیم می‌شوند.
            };
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (dateTimePicker1.Value != default)
            {
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            else
            {
                MessageBox.Show("لطفاً یک زمان معتبر انتخاب کنید.", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}
