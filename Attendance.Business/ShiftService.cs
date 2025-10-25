// این فایل در زمان 02:45 روز 14-10-2025 - نسخه 13 تولید شده است.
using Attendance.Business.Shared;
using Attendance.Data;
using Attendance.Data.Models;
using System.Collections.Generic;
using System.Linq;

namespace Attendance.Business
{
    public class ShiftService
    {
        private readonly DatabaseRepository _repository;
        public ShiftService(DatabaseRepository repository)
        {
            _repository = repository;
        }

        public IEnumerable<Shift> GetShiftsForDepartment(string departmentName)
        {
            var allShifts = _repository.GetAllShifts();
            switch (departmentName)
            {

                case Constants.Department.Management:
                case Constants.Department.Unassigned:
                    return allShifts.Where(s => s.ShiftName == Constants.Shift.Floating);
                case Constants.Department.Kitchen:
                    return allShifts.Where(s => s.ShiftName.StartsWith(Constants.Shift.KitchenPrefix));
                case Constants.Department.Bar:
                    return allShifts.Where(s => s.ShiftName.StartsWith(Constants.Shift.BarPrefix));
                default:
                    return Enumerable.Empty<Shift>();
            }
        }
    }
}

