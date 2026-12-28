// Windows/COM plumbing only. Editor operations use Visual Studio's DTE from PowerShell.
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.ComTypes;
using System.Text.RegularExpressions;

namespace Kifuwarabe.Lessons
{
    public sealed class RunningVisualStudio
    {
        public int ProcessId;
        public string Moniker;
        public object Automation;
    }

    public static class VisualStudioAutomation
    {
        [DllImport("ole32.dll")]
        private static extern int CreateBindCtx(uint reserved, out IBindCtx context);
        [DllImport("user32.dll")]
        public static extern IntPtr GetForegroundWindow();
        [DllImport("user32.dll")]
        private static extern uint GetWindowThreadProcessId(IntPtr window, out uint processId);
        [DllImport("user32.dll")]
        public static extern bool IsWindowVisible(IntPtr window);
        [DllImport("user32.dll")]
        public static extern bool SetForegroundWindow(IntPtr window);
        [DllImport("user32.dll")]
        public static extern bool IsIconic(IntPtr window);
        [DllImport("user32.dll")]
        public static extern bool ShowWindowAsync(IntPtr window, int command);
        private delegate bool EnumWindowCallback(IntPtr window, IntPtr parameter);
        [DllImport("user32.dll")]
        private static extern bool EnumWindows(EnumWindowCallback callback, IntPtr parameter);

        public static int Owner(IntPtr window)
        {
            uint id;
            GetWindowThreadProcessId(window, out id);
            return (int)id;
        }

        public static int[] VisibleProcessOrder()
        {
            var ids = new List<int>();
            EnumWindowCallback callback = delegate(IntPtr window, IntPtr parameter)
            {
                int id = Owner(window);
                if (IsWindowVisible(window) && !ids.Contains(id)) ids.Add(id);
                return true;
            };
            EnumWindows(callback, IntPtr.Zero);
            GC.KeepAlive(callback);
            return ids.ToArray();
        }

        public static RunningVisualStudio[] GetInstances()
        {
            var result = new List<RunningVisualStudio>();
            IBindCtx context = null;
            IRunningObjectTable table = null;
            IEnumMoniker enumerator = null;
            try
            {
                Marshal.ThrowExceptionForHR(CreateBindCtx(0, out context));
                context.GetRunningObjectTable(out table);
                table.EnumRunning(out enumerator);
                var monikers = new IMoniker[1];
                while (enumerator.Next(1, monikers, IntPtr.Zero) == 0)
                {
                    try
                    {
                        string name;
                        monikers[0].GetDisplayName(context, null, out name);
                        var match = Regex.Match(name, @"^!?VisualStudio\.DTE\.\d+\.\d+:(\d+)$");
                        if (!match.Success) continue;
                        object automation;
                        table.GetObject(monikers[0], out automation);
                        if (automation != null)
                            result.Add(new RunningVisualStudio { ProcessId = int.Parse(match.Groups[1].Value), Moniker = name, Automation = automation });
                    }
                    catch (UnauthorizedAccessException) { /* Another process can have a higher integrity level. */ }
                    catch (COMException) { /* A process can close during enumeration. */ }
                    finally { Marshal.ReleaseComObject(monikers[0]); }
                }
            }
            finally
            {
                if (enumerator != null) Marshal.ReleaseComObject(enumerator);
                if (table != null) Marshal.ReleaseComObject(table);
                if (context != null) Marshal.ReleaseComObject(context);
            }
            return result.ToArray();
        }

        // Search the live editor buffer. Literal search avoids dependence on IDE search settings.
        public static int FindUniqueLine(string content, string text)
        {
            if (string.IsNullOrEmpty(text)) throw new ArgumentException("Search text is required.");
            int index = content.IndexOf(text, StringComparison.Ordinal);
            if (index < 0) throw new InvalidOperationException("The search text was not found in the editor buffer.");
            if (content.IndexOf(text, index + 1, StringComparison.Ordinal) >= 0)
                throw new InvalidOperationException("The search text occurs more than once; navigation is ambiguous.");
            int line = 1;
            for (int i = 0; i < index; i++)
            {
                if (content[i] == '\n') line++;
                else if (content[i] == '\r' && (i + 1 == content.Length || content[i + 1] != '\n')) line++;
            }
            return line;
        }
    }
}
