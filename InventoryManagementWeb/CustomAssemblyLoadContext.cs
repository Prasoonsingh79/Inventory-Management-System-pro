using System;
using System.IO;
using System.Reflection;
using System.Runtime.Loader;

namespace InventoryManagementWeb
{
    // Custom assembly load context to load unmanaged libraries
    public class CustomAssemblyLoadContext : AssemblyLoadContext
    {
        public IntPtr LoadUnmanagedLibrary(string absolutePath)
        {
            return LoadUnmanagedDll(absolutePath);
        }

        protected override IntPtr LoadUnmanagedDll(string unmanagedDllName)
        {
            // If absolute path is provided, load the library directly
            if (File.Exists(unmanagedDllName))
            {
                return LoadUnmanagedDllFromPath(unmanagedDllName);
            }

            // Otherwise, try to load from the runtime folder
            var runtimeFolder = Path.GetDirectoryName(unmanagedDllName);
            var fileName = Path.GetFileName(unmanagedDllName);
            
            // Try to load from the runtime folder
            var runtimePath = Path.Combine(Directory.GetCurrentDirectory(), "runtimes", "win-x64", "native", fileName);
            if (File.Exists(runtimePath))
            {
                return LoadUnmanagedDllFromPath(runtimePath);
            }

            // Try to load from the application folder as a fallback
            var appPath = Path.Combine(Directory.GetCurrentDirectory(), fileName);
            if (File.Exists(appPath))
            {
                return LoadUnmanagedDllFromPath(appPath);
            }

            // If we get here, try to load using the default mechanism
            return base.LoadUnmanagedDll(unmanagedDllName);
        }
    }
}
