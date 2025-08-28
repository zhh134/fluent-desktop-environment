using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Win32;

namespace FDE.ShellApp.Helpers.Desktop
{
    public class WallpaperHelper
    {
        public static string GetCurrentWallpaper()
        {
            // 读取静态壁纸路径
            using (RegistryKey key = Registry.CurrentUser.OpenSubKey(@"Control Panel\Desktop"))
            {
                string wallpaperPath = key?.GetValue("WallPaper") as string;
                if (File.Exists(wallpaperPath))
                    return wallpaperPath;
            }

            // 若静态壁纸不存在，尝试读取动态壁纸缓存（Windows 10+）
            using (RegistryKey key = Registry.CurrentUser.OpenSubKey(@"Control Panel\Desktop"))
            {
                byte[] cachedPath = key?.GetValue("TranscodedImageCache") as byte[];
                if (cachedPath != null)
                {
                    // 缓存数据的前24字节是头部信息，实际路径从偏移量24开始
                    string path = Encoding.Unicode.GetString(cachedPath, 24, cachedPath.Length - 24).TrimEnd('\0');
                    if (File.Exists(path))
                        return path;
                }
            }

            return null;
        }
    }
}
