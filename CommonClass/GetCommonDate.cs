using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace CommonClass
{
    public class GetCommonDate
    {
        /// <summary>
        /// add,new
        /// </summary>
        /// <returns></returns>
        public string GetCommonDate()
        {
            return DateTime.Now.ToShortDateString();
        }
    }
}
