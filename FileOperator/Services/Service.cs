using System;
using System.Collections.Generic;
using System.Text;

namespace Net.Core.Services
{
    using System.ServiceProcess;
    public class Service
    {
        /// <summary>
        /// 停止指定服务，返回成功/失败信息
        /// </summary>
        /// <param name="ServiceName">服务名称</param>
        /// <returns>返回值</returns>
        public static string StopWinService(string ServiceName)
        {
            ServiceController[] Services = ServiceController.GetServices();
            foreach (ServiceController service in Services)
            {
                if (service.DisplayName.Equals(ServiceName))
                {
                    //停止服务
                    try
                    {
                        if (service.CanStop)
                        {
                            service.Stop();
                            return "";
                        }
                        
                    }
                    catch (Exception)
                    {
                        return "";
                        throw;
                    }
                }
            }
            return "";
        }
        /// <summary>
        /// 开启指定服务，返回成功/失败信息
        /// </summary>
        /// <param name="ServiceName">服务名称</param>
        /// <returns>返回值</returns>
        public static bool StartWinService(string ServiceName)
        {
            return false;
        }
    }
}
