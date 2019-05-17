using System;
using System.Collections.Generic;
using System.Net;
using System.Text;

namespace Phoenix.ServerSample1
{
    class Global
    {
        public static SampleService Service;

        public static bool InitializeService(IPEndPoint endPoint)
        {
            Global.Service = new SampleService();
            Global.Service.Create(endPoint);
            return true;
        }
    }
}
