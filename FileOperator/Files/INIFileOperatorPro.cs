using System;
using System.Collections.Generic;
using System.Text;
using System.Runtime.InteropServices;
using System.IO;

namespace Net.Core.Files
{
    /// <summary>
    /// INI文件操作扩展类
    /// </summary>
    public class INIFileOperatorPro
    {
        public static string inipath = System.Windows.Forms.Application.StartupPath + "\\Config.ini";
        private static List<string> list = null;

        [DllImport("kernel32")]
        private static extern long WritePrivateProfileString(string section, string key, string val, string filePath);
        [DllImport("kernel32")]
        private static extern int GetPrivateProfileString(string section, string key, string def, StringBuilder retVal, int size, string filePath);
        [DllImport("kernel32")]
        private static extern uint GetPrivateProfileString(

            string lpAppName, // points to section name

            string lpKeyName, // points to key name

            string lpDefault, // points to default string

            byte[] lpReturnedString, // points to destination buffer

            uint nSize, // size of destination buffer

            string lpFileName  // points to initialization filename

        );
        private static readonly object locker = new object();
        /// <summary>
        /// 获取List实例
        /// </summary>
        private static void ListInstance()
        {
            if (list == null)
            {
                lock (locker)
                {
                    // 如果类的实例不存在则创建，否则直接返回
                    if (list == null)
                    {
                        list = new List<string>();
                    }
                }
            }
        }

        /// <summary>
        /// 设置文件名称
        /// <para>默认使用Config.ini</para>
        /// <para>默认路径为Winform可执行文件的所在路径</para>
        /// </summary>
        /// <param name="FileName"></param>
        public static void SetInIFileName(string FileName)
        {
            inipath = System.Windows.Forms.Application.StartupPath + "\\" + FileName;
        }

        /// <summary>
        /// 设置文件完整路径及名称
        /// <para>默认使用Config.ini</para>
        /// <para>默认路径为Winform可执行文件的所在路径</para>
        /// </summary>
        /// <param name="FilePath"></param>
        public static void SetFullInIFileName(string FilePath)
        {
            inipath = FilePath;
        }

        /// <summary> 
        /// 写入INI文件(源生)
        /// </summary> 
        /// <param name="Section">项目名称(如 [TypeName] )</param> 
        /// <param name="Key">键</param> 
        /// <param name="Value">值</param> 
        public static void IniWriteValue(string Section, string Key, string Value)
        {
            WritePrivateProfileString(Section, Key, Value, inipath);
        }
        /// <summary>
        /// 写入INI文件
        /// </summary>
        /// <param name="ClassName">节点名</param>
        /// <param name="ClassKeyName">唯一Key，可不设置</param>
        /// <param name="Dic">写入字典</param>
        public static void IniWriteValue(string ClassName,string ClassKeyName,Dictionary<string,string> Dic)
        {
            foreach (KeyValuePair<string, string> Pair in Dic)
            {
                WritePrivateProfileString(ClassName + "|" + ClassKeyName, Pair.Key, Pair.Value, inipath);
            }
        }

        //private void WriteFile
        /// <summary>
        /// 写入INI文件
        /// </summary>
        /// <param name="ClassName">节点名</param>
        /// <param name="ClassKeyName">唯一Key，可不设置</param>
        /// <param name="Dic">写入字典</param>
        public static void IniWriteValue(string ClassName, string ClassKeyName, string Key,string Value)
        {
            WritePrivateProfileString(ClassName + "|" + ClassKeyName, Key, Value, inipath);
        }
        ///// <summary>
        ///// 写入INI文件
        ///// </summary>
        ///// <param name="ClassName">节点名</param>
        ///// <param name="Dic">写入字典</param>
        //public static void IniWriteValue(string ClassName, Dictionary<string, string> Dic)
        //{
        //    FileOperation.WriteFile(inipath, "[" + ClassName + "|]");
        //    foreach (KeyValuePair<string, string> Pair in Dic)
        //    {
        //        FileOperation.WriteFile(inipath, Pair.Key + "=" + Pair.Value);
        //    }
        //}
        /// <summary>
        /// 是否找到相关节点
        /// </summary>
        private static bool HasFindClass = false;
        /// <summary>
        /// 是否找到Key
        /// </summary>
        private static bool HasFindKey = false;
        /// <summary>
        /// 读INI文件,找到指定节点下的指定Key
        /// </summary>
        /// <param name="ClassName">节点名</param>
        /// <param name="ClassKeyName">节点唯一Key</param>
        /// <param name="Key">字段名</param>
        /// <returns>字段值</returns>
        public static string IniGetValue(string ClassName, string ClassKeyName,string Key)
        {
            try
            {
                string ReadTxt = null;
                if (!File.Exists(inipath))
                    return "File not exist";
                else
                {
                    lock (locker)
                    {
                        using (StreamReader f1 = new StreamReader(inipath, System.Text.Encoding.GetEncoding("UTF-8")))
                        {
                            while ((ReadTxt = f1.ReadLine()) != null)
                            {
                                if (!HasFindClass)//尚未找到节点
                                {
                                    //寻找节点
                                    if (ReadTxt.StartsWith("[") && ReadTxt.EndsWith("]") && ReadTxt.Contains("|") && ReadTxt.Split('|')[0].Replace("[", "") == ClassName && ReadTxt.Split('|')[1].Replace("]", "") == ClassKeyName)
                                        HasFindClass = true;
                                }
                                else//找到节点
                                {
                                    //找到下一节点立马结束
                                    if (ReadTxt.StartsWith("[") && ReadTxt.EndsWith("]"))
                                    {
                                        HasFindKey = false;
                                        break;
                                    }
                                    else
                                    {
                                        if (ReadTxt.Contains("=") && ReadTxt.Split('=')[0] == Key)
                                        {
                                            HasFindKey = true;
                                            ReadTxt = ReadTxt.Split('=')[1];
                                            break;
                                        }
                                    }
                                }
                            }
                        }
                        if (!HasFindClass)
                            return string.Empty;
                        else if (HasFindClass && !HasFindKey)
                        {
                            HasFindClass = false;
                            return string.Empty;
                        }
                        else
                        {
                            HasFindClass = false;
                            HasFindKey = false;
                            return ReadTxt;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                return "Error" + ex.Message;
            }
        }
        /// <summary>
        /// 删除指定节点下的指定Key
        /// </summary>
        /// <param name="ClassName">节点名</param>
        /// <param name="ClassKeyName">唯一节点标识</param>
        /// <param name="Key">指定Key</param>
        public static bool INIDeleteValue(string ClassName, string ClassKeyName, string Key)
        {
            try
            {
                string ReadTxt = null;
                if (!File.Exists(inipath))
                    return false;
                else
                {
                    lock (locker)
                    {
                        ListInstance();
                        list.Clear();
                        using (StreamReader f2 = new StreamReader(inipath, System.Text.Encoding.GetEncoding("UTF-8")))
                        {
                            string f3 = f2.ReadToEnd();
                        }
                        using (StreamReader f2 = new StreamReader(inipath, System.Text.Encoding.GetEncoding("UTF-8")))
                        {

                            while ((ReadTxt = f2.ReadLine()) != null)
                            {
                                if (!HasFindClass)//尚未找到节点
                                {
                                    //寻找节点
                                    if (ReadTxt.StartsWith("[") && ReadTxt.EndsWith("]") && ReadTxt.Contains("|") && ReadTxt.Split('|')[0].Replace("[", "") == ClassName && ReadTxt.Split('|')[1].Replace("]", "") == ClassKeyName)
                                        HasFindClass = true;
                                    list.Add(ReadTxt);
                                }
                                else//找到节点
                                {
                                    //找到下一节点
                                    if (ReadTxt.StartsWith("[") && ReadTxt.EndsWith("]"))
                                    {
                                        HasFindKey = false;
                                        list.Add(ReadTxt);
                                    }
                                    else
                                    {
                                        if (ReadTxt.Contains("=") && ReadTxt.Split('=')[0] == Key)
                                            HasFindKey = true;
                                        else
                                            list.Add(ReadTxt);
                                    }
                                }
                            }
                        }
                        HasFindKey = false;
                        HasFindClass = false;
                        ReWriteFile();
                        return true;
                    }
                }
            }
            catch (Exception)
            {
                return false;
            }
        }
        /// <summary>
        /// 删除指定唯一节点
        /// </summary>
        /// <param name="ClassName">节点名</param>
        /// <param name="ClassKeyName">唯一节点标识</param>
        public static bool INIDeleteValue(string ClassName, string ClassKeyName)
        {
            try
            {
                string ReadTxt = null;
                if (!File.Exists(inipath))
                    return false;
                else
                {
                    lock (locker)
                    {
                        ListInstance();
                        list.Clear();
                        using (StreamReader f2 = new StreamReader(inipath, System.Text.Encoding.GetEncoding("UTF-8")))
                        {
                            string f3 = f2.ReadToEnd();
                        }
                        using (StreamReader f3 = new StreamReader(inipath, System.Text.Encoding.GetEncoding("UTF-8")))
                        {
                            string Test = f3.ReadToEnd();
                            while ((ReadTxt = f3.ReadLine()) != null)
                            {
                                if (!HasFindClass)//尚未找到节点
                                {
                                    //寻找节点
                                    if (ReadTxt.StartsWith("[") && ReadTxt.EndsWith("]") && ReadTxt.Contains("|") && ReadTxt.Split('|')[0].Replace("[", "") == ClassName && ReadTxt.Split('|')[1].Replace("]", "") == ClassKeyName)
                                        HasFindClass = true;
                                    else
                                        list.Add(ReadTxt);
                                }
                                else//找到节点
                                {
                                    //找到下一节点
                                    if (ReadTxt.StartsWith("[") && ReadTxt.EndsWith("]"))
                                    {
                                        HasFindClass = false;
                                        list.Add(ReadTxt);
                                    }
                                }
                            }
                        }
                        HasFindClass = false;
                        ReWriteFile();
                        return true;
                    }
                }
            }
            catch (Exception)
            {
                return false;
            }
        }
        /// <summary>
        /// 删除节点名相同的所有节点
        /// </summary>
        /// <param name="ClassName">节点名称</param>
        public static bool INIDeleteValue(string ClassName)
        {
            try
            {
                string ReadTxt = null;
                if (!File.Exists(inipath))
                    return false;
                else
                {
                    lock (locker)
                    {
                        ListInstance();
                        list.Clear();
                        using (StreamReader f4 = new StreamReader(inipath, System.Text.Encoding.GetEncoding("UTF-8")))
                        {
                            while ((ReadTxt = f4.ReadLine()) != null)
                            {
                                if (!HasFindClass)//尚未找到节点
                                {
                                    //寻找节点
                                    if (ReadTxt.StartsWith("[") && ReadTxt.EndsWith("]") && ReadTxt.Contains("|") && ReadTxt.Split('|')[0].Replace("[", "") == ClassName)
                                        HasFindClass = true;
                                    else
                                        list.Add(ReadTxt);
                                }
                                else//找到节点
                                {
                                    //找到下一节点
                                    if (ReadTxt.StartsWith("[") && ReadTxt.EndsWith("]"))
                                    {
                                        if (!(ReadTxt.StartsWith("[") && ReadTxt.Contains("|") && ReadTxt.Split('|')[0].Replace("[", "") == ClassName))
                                        {
                                            HasFindClass = false;
                                            list.Add(ReadTxt);
                                        }
                                    }
                                }
                            }
                        }
                        HasFindClass = false;
                        ReWriteFile();
                        return true;
                    }
                }
            }
            catch (Exception)
            {
                return false;
            }
        }
        /// <summary>
        /// 重写文件
        /// </summary>
        private static void ReWriteFile()
        {
            try
            {
                File.Delete(inipath);
                foreach (string item in list)
                {
                    if (!string.IsNullOrEmpty(item.Trim()))
                    {
                        FileOperation.WriteFile(inipath, item);
                    }
                }
            }
            catch (Exception)
            {
            }
        }
    }
}
