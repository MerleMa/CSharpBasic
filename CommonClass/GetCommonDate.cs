using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace CommonClass
{
    public class GetCommonDate
    {
        public string GetCommonDate()
        {
            return DateTime.Now.ToShortDateString();
        }
    }
}
