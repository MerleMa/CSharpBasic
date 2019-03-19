using System;
using System.Collections.Generic;
using System.Text;
using Net.Core.Files;
using System.IO;
using System.Windows.Forms;

namespace Net.Core.Logs
{
    /// <summary>
    /// Html日志
    /// </summary>
    public class LoggerHtm
    {
        private static string WorkPath = System.Windows.Forms.Application.StartupPath + "\\Logs\\WorkLog\\";
        private static bool WorkPathCreateOrNot = false;
        private static string WorkFileWholePath = null;
        /// <summary>
        /// 设置工作日志的目录
        /// </summary>
        public static string workpath
        {
            get { return LoggerHtm.WorkPath; }
            set { LoggerHtm.WorkPath = value; }
        }
        private static string WarningPath = System.Windows.Forms.Application.StartupPath + "\\Logs\\WarningLog\\";
        private static bool WarningPathCreateOrNot = false;
        private static string WarningFileWholePath = null;
                /// <summary>
        /// 设置报错日志的目录
        /// </summary>
        public static string errorpath
        {
            get { return LoggerHtm.ErrorPath; }
            set { LoggerHtm.ErrorPath = value; }
        }
        /// <summary>
        /// 设置报日志的目录
        /// </summary>
        public static string warningpath
        {
            get { return LoggerHtm.WarningPath; }
            set { LoggerHtm.WarningPath = value; }
        }
        private static string ErrorPath = System.Windows.Forms.Application.StartupPath + "\\Logs\\ErrorLog\\";
        private static bool ErrorPathCreateOrNot = false;
        private static string ErrorFileWholePath = null;
        /// <summary>
        /// 工作日志
        /// </summary>
        /// <param name="LogTxt">日志文本</param>
        public static void WorkLog(string LogTxt)
        {
            try
            {
                if (!WorkPathCreateOrNot)
                    if (!Directory.Exists(WorkPath))
                    {
                        Directory.CreateDirectory(WorkPath);
                        WorkPathCreateOrNot = true;
                    }
                WorkFileWholePath = NewFileOrNot(WorkPath + DateTime.Now.ToString("yyyyMMdd") + "_Work.htm");
                Files.FileOperation.WriteFile(WorkFileWholePath, "项目：" + System.IO.Path.GetFileName(Application.ExecutablePath) + "<BR>");
                Files.FileOperation.WriteFile(WorkFileWholePath, "信息：" + LogTxt + "<BR>");
                Files.FileOperation.WriteFile(WorkFileWholePath, "时间：" + DateTime.Now.ToString() + "<BR>");
                Files.FileOperation.WriteFile(WorkFileWholePath, "<HR style=\"FILTER: alpha(opacity=100,finishopacity=0,style=3)\" width=\"100%\" color=	#0000FF SIZE=3>" + "<BR>");
            }
            catch (Exception)
            {
                
                throw;
            }
        }
        /// <summary>
        /// 报警日志
        /// </summary>
        /// <param name="LogTxt">日志文本</param>
        public static void WarningLog(string LogTxt)
        {
            try
            {
                if (!WarningPathCreateOrNot)
                    if (!Directory.Exists(WarningPath))
                    {
                        Directory.CreateDirectory(WarningPath);
                        WarningPathCreateOrNot = true;
                    }
                WarningFileWholePath = NewFileOrNot(WarningPath + DateTime.Now.ToString("yyyyMMdd") + "_Warning.htm");
                Files.FileOperation.WriteFile(WarningFileWholePath, "项目：" + System.IO.Path.GetFileName(Application.ExecutablePath) + "<BR>");
                Files.FileOperation.WriteFile(WarningFileWholePath, "信息：" + LogTxt + "<BR>");
                Files.FileOperation.WriteFile(WarningFileWholePath, "时间：" + DateTime.Now.ToString() + "<BR>");
                Files.FileOperation.WriteFile(WarningFileWholePath, "<HR style=\"FILTER: alpha(opacity=100,finishopacity=0,style=3)\" width=\"100%\" color=#FFD700 SIZE=3>" + "<BR>");
            }
            catch (Exception)
            {
                
                throw;
            }
        }
        /// <summary>
        /// 错误日志
        /// </summary>
        /// <param name="LogTxt">日志文本</param>
        public static void ErrorLog(string LogTxt)
        {
            try
            {
                if (!ErrorPathCreateOrNot)
                    if (!Directory.Exists(ErrorPath))
                    {
                        Directory.CreateDirectory(ErrorPath);
                        ErrorPathCreateOrNot = true;
                    }
                ErrorFileWholePath = NewFileOrNot(ErrorPath + DateTime.Now.ToString("yyyyMMdd") + "_Error.htm");
                Files.FileOperation.WriteFile(ErrorFileWholePath, "项目：" + System.IO.Path.GetFileName(Application.ExecutablePath) + "<BR>");
                Files.FileOperation.WriteFile(ErrorFileWholePath, "信息：" + LogTxt + "<BR>");
                Files.FileOperation.WriteFile(ErrorFileWholePath, "时间：" + DateTime.Now.ToString() + "<BR>");
                Files.FileOperation.WriteFile(ErrorFileWholePath, "<HR style=\"FILTER: alpha(opacity=100,finishopacity=0,style=3)\" width=\"100%\" color=#DC143C SIZE=3>" + "<BR>");
            }
            catch (Exception)
            {
                
                throw;
            }
        }

        /// <summary>
        /// html错误消息格式处理
        /// </summary>
        /// <param name="ErrMsg"></param>
        /// <returns></returns>
        public static string ErrorFormat(string ErrMsg)
        {
            return ErrMsg.Replace("在", "<BR>在");
        }
        /// <summary>
        /// 1M以内不需要新建
        /// </summary>
        /// <param name="FileName"></param>
        /// <returns></returns>
        private static string NewFileOrNot(string FileName)
        {
            try
            {
                if (!File.Exists(FileName))
                    File.Create(FileName).Dispose();
                FileInfo info = new FileInfo(FileName);
                FileName = GetFileWithOutExt(FileName);
                if ((info.Length / (1024 * 1024)) == 0)
                    return FileName + ".htm";
                if (FileName.Contains("_"))
                {
                    FileName = FileName.Split('#')[0] + "#" + (Convert.ToInt32(FileName.Split('#')[1]) + 1) + ".htm";
                    if (!File.Exists(FileName))
                        File.Create(FileName).Dispose();
                    return FileName;
                }
                else
                {
                    FileName = FileName + "#1.htm";
                    if (!File.Exists(FileName))
                        File.Create(FileName).Dispose();
                    return FileName;
                }
            }
            catch (Exception ex)
            {
                
                throw;
            }
        }
        /// <summary>
        /// 获取不包含扩展名的文件名
        /// </summary>
        /// <param name="FileName"></param>
        /// <returns></returns>
        private static string GetFileWithOutExt(string FileName)
        {
            try
            {
                if (FileName.Contains("."))
                    return FileName.Split('.')[0];
                else
                    return FileName;
            }
            catch (Exception)
            {
                
                throw;
            }
        }

    }
}
