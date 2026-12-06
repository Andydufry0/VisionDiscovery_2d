using System;
using System.Collections.Generic;
using System.IO;

namespace Vision_Discovery.Camera
{
    /// <summary>
    /// 海康 MVS 原生运行时的路径兜底。
    /// <para>
    /// <c>MvCameraControl.Net.dll</c> 最终会 P/Invoke 原生 <c>MvCameraControl.dll</c>。
    /// 正常情况 MVS 客户端安装程序已经把运行时目录写进系统 PATH，这里再补几个常见位置，
    /// 避免 PATH 没配好时出现「加载库失败 (MV_E_LOAD_LIBRARY)」。
    /// </para>
    /// </summary>
    internal static class HikCameraEnvironment
    {
        private static bool _initialized;
        private static readonly object _lock = new object();

        /// <summary>确保原生库目录已加入搜索路径（进程内只做一次）。</summary>
        public static void EnsureInitialized()
        {
            if (_initialized) return;
            lock (_lock)
            {
                if (_initialized) return;
                _initialized = true;
                try { AppendRuntimePaths(); } catch { /* 环境变量改不了也不影响后续报错提示 */ }
            }
        }

        private static void AppendRuntimePaths()
        {
            var candidates = new List<string>();

            // 1) MVS 安装时写入的环境变量：<MVCAM_COMMON_RUNENV>\Bin\win64
            string runEnv = Environment.GetEnvironmentVariable("MVCAM_COMMON_RUNENV");
            if (!string.IsNullOrEmpty(runEnv))
                candidates.Add(Path.Combine(runEnv, "Bin", "win64"));

            // 2) MVS 客户端自带的公共运行时目录（安装时一般已进 PATH）
            string pf86 = Environment.GetFolderPath(Environment.SpecialFolder.ProgramFilesX86);
            if (!string.IsNullOrEmpty(pf86))
                candidates.Add(Path.Combine(pf86, "Common Files", "MVS", "Runtime", "Win64_x64"));

            string current = Environment.GetEnvironmentVariable("PATH") ?? string.Empty;
            string[] parts = current.Split(new[] { ';' }, StringSplitOptions.RemoveEmptyEntries);

            var toAdd = new List<string>();
            foreach (string dir in candidates)
            {
                if (string.IsNullOrEmpty(dir) || !Directory.Exists(dir)) continue;

                bool exists = false;
                foreach (string p in parts)
                {
                    if (string.Equals(p.Trim(), dir, StringComparison.OrdinalIgnoreCase)) { exists = true; break; }
                }
                if (!exists) toAdd.Add(dir);
            }

            if (toAdd.Count == 0) return;
            Environment.SetEnvironmentVariable("PATH", current + ";" + string.Join(";", toAdd));
        }
    }
}
