using NAudio.CoreAudioApi;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace NitroStudio2X.Core
{
    public static class ConfigurationDefaults
    {
        public static string GetDefaultWaveDevice()
        {
            string deviceId = "";
            if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows)) { 
                deviceId = new MMDeviceEnumerator().GetDefaultAudioEndpoint(DataFlow.Render, Role.Console).ID;
            }
            if (RuntimeInformation.IsOSPlatform(OSPlatform.Linux))
            {
                deviceId = "default";
            }
            return deviceId;
        }
    }
}
