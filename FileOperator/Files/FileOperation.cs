using System;
using System.Collections.Generic;
using System.Text;
using System.IO;

namespace Net.Core.Files
{
    /// <summary>
    /// 通用文件操作类,新版
    /// </summary>
    public class FileOperation
    {
        /// <summary>
        /// 取得文件后缀名
        /// </summary>
        /// <param name="FileName"></param>
        /// <returns></returns>
        public static string GetFileSuffix(string FileName)
        {
            try
            {
                return FileName.Substring(FileName.LastIndexOf(".")+1, FileName.Length - FileName.LastIndexOf(".")-1);
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }
        /// <summary>
        /// 写入文件,返回异常文本
        /// <para>Path-->文件完整路径</para>
        /// <para>WriteText-->写入文本</para>
        /// <para>不存在则自动创建</para>
        /// </summary>
        /// <param name="Path"></param>
        /// <param name="WriteText"></param>
        public static string WriteFile(string Path, string WriteText)
        {
            try
            {
                if (!System.IO.File.Exists(Path))
                {
                    using (System.IO.FileStream f = System.IO.File.Create(Path)) { };
                }
                using (System.IO.StreamWriter f2 = new System.IO.StreamWriter(Path, true, System.Text.Encoding.UTF8))
                {
                    f2.WriteLine(WriteText);
                }
                return null;
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }
        /// <summary>
        /// 读文件
        /// </summary>
        /// <param name="Path"></param>
        /// <returns></returns>
        public static string ReadFile(string Path)
        {
            try
            {
                string FileText = null;
                if (!File.Exists(Path))
                    return "文件不存在";
                else
                {
                    using (StreamReader f2 = new StreamReader(Path, System.Text.Encoding.GetEncoding("UTF-8")))
                    {
                        FileText = f2.ReadToEnd();
                    }
                    return FileText;
                }
            }
            catch (Exception ex)
            {
                return "Error"+ex.Message;
            }
        }

        /// <summary>
        /// 删除文件夹目录及文件
        /// <para>true-->删除成功</para>
        /// <para>false-->发生异常</para>
        /// </summary>
        /// <param name="dir"></param> 
        /// <returns></returns>
        public static bool DeleteFolder(string dir)
        {
            try
            {
                if (Directory.Exists(dir))
                {
                    foreach (string FileOrDir in Directory.GetFileSystemEntries(dir))
                    {
                        if (File.Exists(FileOrDir))
                            File.Delete(FileOrDir);
                        else
                            DeleteFolder(FileOrDir);
                    }
                    Directory.Delete(dir, true);
                }
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }
    }
}
