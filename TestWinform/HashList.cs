using System;
using System.Linq;
using System.Collections.Generic;
using System.Text;

namespace TestWinform
{
    /// <summary>
    /// 不重复的添加List数据
    /// </summary>
    public class HashList<T>:List<T>
    {
        /// <summary>
        /// 不重复的添加
        /// </summary>
        /// <param name="item"></param>
        public void NAdd(T item)
        {
            if (!base.Contains(item))
                base.Add(item);
        }
        /// <summary>
        /// 向当前集合中添加集合，避免重复数据
        /// </summary>
        /// <param name="list"></param>
        public void AddList(List<T> list)
        {
            foreach (T item in list)
            {
                if (!base.Contains(item))
                base.Add(item);
            }
        }
    }
}
