using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Windows.Forms;
using System.Security.Principal;

namespace GhostLoaderUI
{
    public partial class Form1 : Form
    {
        // 定义进程信息类
        public class ProcessItem
        {
            public string Title { get; set; }
            public int Pid { get; set; }
            public override string ToString() => $"{Title} (PID: {Pid})";
        }

        private List<ProcessItem> allProcesses = new List<ProcessItem>();

        public Form1()
        {
            InitializeComponent();

            // 权限验证
            if (!new WindowsPrincipal(WindowsIdentity.GetCurrent()).IsInRole(WindowsBuiltInRole.Administrator))
            {
                MessageBox.Show("请右键“以管理员身份运行”打开程序，否则可能无法获取或注入进程！", "权限不足", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

            // 初始化加载列表
            btnRefresh_Click(this, EventArgs.Empty);
        }

        // --- 逻辑 A: 刷新进程列表 ---
        private void btnRefresh_Click(object sender, EventArgs e)
        {
            try
            {
                allProcesses.Clear();
                foreach (var p in Process.GetProcesses())
                {
                    if (!string.IsNullOrEmpty(p.MainWindowTitle))
                    {
                        allProcesses.Add(new ProcessItem { Title = p.MainWindowTitle, Pid = p.Id });
                    }
                }
                UpdateDisplay();
            }
            catch (Exception ex) { MessageBox.Show("刷新失败: " + ex.Message); }
        }

        // --- 逻辑 B: 搜索过滤 ---
        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            UpdateDisplay();
        }

        private void UpdateDisplay()
        {
            lstProcesses.Items.Clear();
            var filtered = allProcesses
                .Where(p => p.Title.ToLower().Contains(txtSearch.Text.ToLower()))
                .ToList();
            foreach (var p in filtered) lstProcesses.Items.Add(p);
        }

        // --- 逻辑 C: 核心隐身注入 ---
        [DllImport("kernel32.dll")]
        static extern IntPtr OpenProcess(uint dwDesiredAccess, bool bInheritHandle, int dwProcessId);
        [DllImport("kernel32.dll")]
        static extern IntPtr VirtualAllocEx(IntPtr hProcess, IntPtr lpAddress, uint dwSize, uint flAllocationType, uint flProtect);
        [DllImport("kernel32.dll")]
        static extern bool WriteProcessMemory(IntPtr hProcess, IntPtr lpBaseAddress, byte[] lpBuffer, uint nSize, out IntPtr lpNumberOfBytesWritten);
        [DllImport("kernel32.dll")]
        static extern IntPtr CreateRemoteThread(IntPtr hProcess, IntPtr lpThreadAttributes, uint dwStackSize, IntPtr lpStartAddress, IntPtr lpParameter, uint dwCreationFlags, IntPtr lpThreadId);
        [DllImport("kernel32.dll")]
        static extern IntPtr GetModuleHandle(string lpModuleName);
        [DllImport("kernel32.dll")]
        static extern IntPtr GetProcAddress(IntPtr hModule, string procName);
        [DllImport("kernel32.dll")]
        static extern IntPtr CreateToolhelp32Snapshot(uint dwFlags, uint th32ProcessID);
        [DllImport("kernel32.dll", CharSet = CharSet.Auto)]
        static extern bool Module32First(IntPtr hSnapshot, ref MODULEENTRY32 lpme);
        [DllImport("kernel32.dll", CharSet = CharSet.Auto)]
        static extern bool Module32Next(IntPtr hSnapshot, ref MODULEENTRY32 lpme);
        [DllImport("kernel32.dll")]
        static extern bool CloseHandle(IntPtr hObject);
        [DllImport("kernel32.dll")]
        static extern uint WaitForSingleObject(IntPtr hHandle, uint dwMilliseconds);

        [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Auto)]
        public struct MODULEENTRY32
        {
            public uint dwSize;
            public uint th32ModuleID;
            public uint th32ProcessID;
            public uint GlblcntUsage;
            public uint ProccntUsage;
            public IntPtr modBaseAddr;
            public uint modBaseSize;
            public IntPtr hModule;
            [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 256)]
            public string szModule;
            [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 260)]
            public string szExePath;
        }

        private IntPtr GetModuleBaseAddress(int processId, string moduleName)
        {
            // TH32CS_SNAPMODULE | TH32CS_SNAPMODULE32
            IntPtr hSnapshot = CreateToolhelp32Snapshot(0x00000008 | 0x00000010, (uint)processId);
            if (hSnapshot == IntPtr.Zero || hSnapshot.ToInt64() == -1) return IntPtr.Zero;

            MODULEENTRY32 moduleEntry = new MODULEENTRY32();
            moduleEntry.dwSize = (uint)Marshal.SizeOf(typeof(MODULEENTRY32));

            if (Module32First(hSnapshot, ref moduleEntry))
            {
                do
                {
                    if (moduleEntry.szModule.Equals(moduleName, StringComparison.OrdinalIgnoreCase))
                    {
                        CloseHandle(hSnapshot);
                        return moduleEntry.modBaseAddr;
                    }
                } while (Module32Next(hSnapshot, ref moduleEntry));
            }
            CloseHandle(hSnapshot);
            return IntPtr.Zero;
        }

        private void btnInject_Click(object sender, EventArgs e)
        {
            if (lstProcesses.SelectedItem == null) return;
            ProcessItem selected = (ProcessItem)lstProcesses.SelectedItem;

            try
            {
                // 1. 从资源中释放 DLL，针对每个进程使用不同DLL名称，避免被占用冲突
                string dllName = $"GhostCore_{selected.Pid}.dll";
                string tempDll = Path.Combine(Path.GetTempPath(), dllName);
                try 
                {
                    File.WriteAllBytes(tempDll, Properties.Resources.GhostCore); 
                }
                catch (IOException) 
                {
                    // 若目标进程已加载该DLL并占用，则忽略覆盖写入的错误
                }

                // 2. 注入逻辑
                IntPtr hProcess = OpenProcess(0x1F0FFF, false, selected.Pid);
                if (hProcess == IntPtr.Zero) throw new Exception("无法打开进程，请尝试管理员身份运行！");

                uint size = (uint)((tempDll.Length + 1) * Marshal.SizeOf(typeof(char)));
                IntPtr pAlloc = VirtualAllocEx(hProcess, IntPtr.Zero, size, 0x1000 | 0x2000, 0x40);

                IntPtr outSize;
                WriteProcessMemory(hProcess, pAlloc, Encoding.Default.GetBytes(tempDll), size, out outSize);

                IntPtr pLoadLibrary = GetProcAddress(GetModuleHandle("kernel32.dll"), "LoadLibraryA");
                CreateRemoteThread(hProcess, IntPtr.Zero, 0, pLoadLibrary, pAlloc, 0, IntPtr.Zero);

                MessageBox.Show($"【{selected.Title}】隐身成功");
            }
            catch (Exception ex) { MessageBox.Show("操作失败: " + ex.Message); }
        }

        private void btnRestore_Click(object sender, EventArgs e)
        {
            if (lstProcesses.SelectedItem == null) return;
            ProcessItem selected = (ProcessItem)lstProcesses.SelectedItem;

            try
            {
                IntPtr hProcess = OpenProcess(0x1F0FFF, false, selected.Pid);
                if (hProcess == IntPtr.Zero) throw new Exception("无法打开进程，请尝试管理员身份运行！");

                // 1. 先尝试卸载由于开启隐身注入的 DLL
                string dllName = $"GhostCore_{selected.Pid}.dll";
                IntPtr hModule = GetModuleBaseAddress(selected.Pid, dllName);

                if (hModule != IntPtr.Zero)
                {
                    IntPtr pFreeLibrary = GetProcAddress(GetModuleHandle("kernel32.dll"), "FreeLibrary");
                    IntPtr hThread = CreateRemoteThread(hProcess, IntPtr.Zero, 0, pFreeLibrary, hModule, 0, IntPtr.Zero);
                    if (hThread != IntPtr.Zero)
                    {
                        WaitForSingleObject(hThread, 2000); // 等待卸载完成
                        CloseHandle(hThread);
                    }
                }

                // 2. DLL 卸载不一定会恢复窗口属性，所以强制注入 Shellcode 调用 SetWindowDisplayAffinity(hWnd, WDA_NONE)
                Process targetProc = Process.GetProcessById(selected.Pid);
                IntPtr hWnd = targetProc.MainWindowHandle;

                if (hWnd != IntPtr.Zero)
                {
                    IntPtr pSetWindowDisplayAffinity = GetProcAddress(GetModuleHandle("user32.dll"), "SetWindowDisplayAffinity");
                    if (pSetWindowDisplayAffinity != IntPtr.Zero)
                    {
                        // 适用于 x64 进程的 Shellcode
                        byte[] shellcode = new byte[] {
                            0x48, 0x31, 0xD2,                         // xor rdx, rdx         (Affinity = 0)
                            0x48, 0xB8                                // mov rax, ...
                        };
                        byte[] addrBytes = BitConverter.GetBytes(pSetWindowDisplayAffinity.ToInt64());
                        byte[] endShellcode = new byte[] {
                            0x48, 0x83, 0xEC, 0x28,                   // sub rsp, 28h
                            0xFF, 0xD0,                               // call rax
                            0x48, 0x83, 0xC4, 0x28,                   // add rsp, 28h
                            0xC3                                      // ret
                        };

                        byte[] finalCode = new byte[shellcode.Length + 8 + endShellcode.Length];
                        Buffer.BlockCopy(shellcode, 0, finalCode, 0, shellcode.Length);
                        Buffer.BlockCopy(addrBytes, 0, finalCode, shellcode.Length, 8);
                        Buffer.BlockCopy(endShellcode, 0, finalCode, shellcode.Length + 8, endShellcode.Length);

                        IntPtr pAlloc = VirtualAllocEx(hProcess, IntPtr.Zero, (uint)finalCode.Length, 0x1000 | 0x2000, 0x40);
                        WriteProcessMemory(hProcess, pAlloc, finalCode, (uint)finalCode.Length, out _);

                        // 创建远程线程，RCX (传参) = hWnd
                        IntPtr hShellThread = CreateRemoteThread(hProcess, IntPtr.Zero, 0, pAlloc, hWnd, 0, IntPtr.Zero);
                        if (hShellThread != IntPtr.Zero)
                        {
                            WaitForSingleObject(hShellThread, 2000);
                            CloseHandle(hShellThread);
                        }
                    }
                }

                MessageBox.Show($"【{selected.Title}】已成功关闭隐身");
            }
            catch (Exception ex) { MessageBox.Show("操作失败: " + ex.Message); }
        }
    }
}
