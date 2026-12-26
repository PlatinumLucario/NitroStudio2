using System;
using System.Diagnostics;
using System.Reflection;
using System.Runtime.InteropServices;

namespace NitroStudio2X.Core;

public static class Utils
{
    public static string GetRootFolder()
    {
        if(System.OperatingSystem.IsLinux())
        {
            Assembly a = Assembly.GetCallingAssembly();
            return a.Location.Replace(a.FullName.Split(",").First() + ".dll", "");
        } else
        {
            return Environment.CurrentDirectory;
        }
    }
}
