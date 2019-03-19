using System;
using System.Collections.Generic;
using System.Text;
using System.IO;
using System.Reflection;

namespace Net.Core.Files
{
    /// <summary>
    /// PDA INI文件通用操作类
    /// </summary>
    public class INIOperatorForPDA
    {
        /// <summary>
        /// 文件路径
        /// </summary>
        public static string inipath = Path.GetDirectoryName(Assembly.GetExecutingAssembly().GetName().CodeBase.ToString()) + "/ServerConfig.ini";
        
        /// <summary>
        /// 设置文件名称
        /// <para>默认使用Config.ini</para>
        /// <para>默认路径为Winform可执行文件的所在路径</para>
        /// </summary>
        /// <param name="FileName"></param>
        public static void SetInIFileName(string FileName)
        {
            inipath = Path.GetDirectoryName(Assembly.GetExecutingAssembly().GetName().CodeBase.ToString()) + "/" + FileName;
        }
        
        /// <summary>
        /// 写操作
        /// </summary>
        /// <param name="strSection">节</param>
        /// <param name="strKey">键</param>
        /// <param name="strValue">需要写入的值</param>
        public static void IniWriteValue(string strSection, string strKey, string strValue)
        {
            INICommon(false, strSection, strKey, strValue, inipath);
        }

        /// <summary>
        /// 读操作
        /// </summary>
        /// <param name="strSection">节</param>
        /// <param name="strKey">键</param>
        /// <param name="strDefault">如果未找到相应键对应的值则填入此值</param>
        /// <returns>指定键的相应值</returns>
        public static string IniReadValue(string strSection, string strKey, string strDefault)
        {
            return INICommon(true, strSection, strKey, strDefault, inipath);
        }

        private static string[] Split(string input, string pattern)
        {
            string[] arr = System.Text.RegularExpressions.Regex.Split(input, pattern);
            return arr;
        }
        private static void AppendToFile(string strPath, string strContent)
        {
            FileStream fs = new FileStream(strPath, FileMode.Append);
            StreamWriter streamWriter = new StreamWriter(fs, System.Text.Encoding.Default);
            streamWriter.BaseStream.Seek(0, SeekOrigin.End);
            streamWriter.WriteLine(strContent);
            streamWriter.Flush();
            streamWriter.Close();
            fs.Close();
        }
        private static void WriteArray(string strPath, string[] strContent)
        {
            FileStream fs = new FileStream(strPath, FileMode.Truncate);
            StreamWriter streamWriter = new StreamWriter(fs, System.Text.Encoding.Default);
            streamWriter.BaseStream.Seek(0, SeekOrigin.Begin);

            for (int i = 0; i < strContent.Length; i++)
            {
                if (strContent[i].Trim() == "\r\n")
                    continue;
                streamWriter.WriteLine(strContent[i].Trim());
            }

            streamWriter.Flush();
            streamWriter.Close();
            fs.Close();
        }
        /// <summary>
        /// INI文件解析查找
        /// </summary>
        /// <param name="isRead"></param>
        /// <param name="ApplicationName"></param>
        /// <param name="KeyName"></param>
        /// <param name="Default"></param>
        /// <param name="FileName"></param>
        /// <returns></returns>
        private static string INICommon(bool isRead, string ApplicationName, string KeyName, string Default, string FileName)
        {
            string strSection = "[" + ApplicationName + "]";
            string strBuf;
            try
            {
                //a.文件不存在则创建
                if (!File.Exists(FileName))
                {
                    FileStream sr = File.Create(FileName);
                    sr.Close();
                }
                //读取INI文件
                System.IO.StreamReader stream = new System.IO.StreamReader(FileName, System.Text.Encoding.Default);
                strBuf = stream.ReadToEnd();
                stream.Close();
            }
            catch (Exception)
            {
                //MessageBox.Show(e.ToString(), "INI文件读取异常");
                return Default;
            }

            string[] rows = Split(strBuf, "\r\n");
            string oneRow;
            int i = 0;
            for (; i < rows.Length; i++)
            {
                oneRow = rows[i].Trim();

                //空行
                if (0 == oneRow.Length)
                    continue;

                //此行为注释
                if (';' == oneRow[0])
                    continue;

                //没找到
                if (strSection != oneRow)
                    continue;

                //找到了
                break;
            }

            //b.没找到对应的section，创建一节并创建属性
            if (i >= rows.Length)
            {
                AppendToFile(FileName, "\r\n" + strSection + "\r\n" + KeyName + "=" + Default);
                return Default;
            }

            //找到section

            i += 1; //跳过section 

            int bakIdxSection = i;//备份section的下一行

            string[] strLeft;

            //查找属性
            for (; i < rows.Length; i++)
            {
                oneRow = rows[i].Trim();

                //空行
                if (0 == oneRow.Length)
                    continue;

                //此行为注释
                if (';' == oneRow[0])
                    continue;

                //越界
                if ('[' == oneRow[0])
                    break;

                strLeft = Split(oneRow, "=");

                if (strLeft == null || strLeft.Length != 2)
                    continue;

                //找到属性
                if (strLeft[0].Trim() == KeyName)
                {
                    //读
                    if (isRead)
                    {
                        //c.找到属性但没有值
                        if (0 == strLeft[1].Trim().Length)
                        {
                            rows[i] = strLeft[0].Trim() + "=" + Default;
                            WriteArray(FileName, rows);
                            return Default;
                        }
                        else
                        {
                            //找到了                        
                            return strLeft[1].Trim();
                        }
                    }

                    //写
                    else
                    {
                        rows[i] = strLeft[0].Trim() + "=" + Default;
                        WriteArray(FileName, rows);
                        return Default;
                    }
                }
            }

            //d.没找到对应的属性,创建之并赋为默认
            rows[bakIdxSection] = rows[bakIdxSection] + "\r\n" + KeyName + "=" + Default;
            WriteArray(FileName, rows);
            return Default;
        }
    }
}
