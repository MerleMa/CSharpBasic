using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace CommonClass
{
    public class GetCommonDate
    {
        /// <summary>
        /// add,newest
        /// </summary>
        /// <returns></returns>
        public string GetCommonDate()
        {
            return DateTime.Now.ToShortDateString();
        }
    }
}
