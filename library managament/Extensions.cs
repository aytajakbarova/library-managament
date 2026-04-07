using System;
using System.Collections.Generic;
using System.Text;

namespace library_managament
{
    public static class Extensions
    {
        public static bool IsNew(this DateTime date)
        {
            return (DateTime.Now - date).TotalDays <=7;
        }
    }
}
