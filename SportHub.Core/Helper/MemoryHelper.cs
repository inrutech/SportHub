using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

using Zero.Core.Extensions;

namespace SportHub.Core.Helper
{
    public class MemoryHelper
    {
        [DllImport("kernel32.dll")]
        [return: MarshalAs(UnmanagedType.Bool)]
        static extern bool GlobalMemoryStatusEx(ref MEMORYINFO mi);

        //Define the information structure of memory
        [StructLayout(LayoutKind.Sequential)]
        struct MEMORYINFO
        {
            public uint dwLength; //Current structure size
            public uint dwMemoryLoad; //Current memory utilization
            public ulong ullTotalPhys; //Total physical memory size
            public ulong ullAvailPhys; //Available physical memory size
            public ulong ullTotalPageFile; //Total Exchange File Size
            public ulong ullAvailPageFile; //Total Exchange File Size
            public ulong ullTotalVirtual; //Total virtual memory size
            public ulong ullAvailVirtual; //Available virtual memory size
            public ulong ullAvailExtendedVirtual; //Keep this value always zero
        }

        /// <summary>
        /// Get the current memory usage
        /// </summary>
        /// <returns></returns>
        private static MEMORYINFO GetMemoryStatus()
        {
            MEMORYINFO memoryInfo = new MEMORYINFO();
            memoryInfo.dwLength = (uint)System.Runtime.InteropServices.Marshal.SizeOf(memoryInfo);
            GlobalMemoryStatusEx(ref memoryInfo);
            return memoryInfo;
        }

        public static (long total, long used) GetMemoryInfo()
        {
            var info = GetMemoryStatus();
            return (info.ullTotalPhys.ToInt64(0), (info.ullTotalPhys - info.ullAvailPhys).ToInt64(0));
        }
    }
}
