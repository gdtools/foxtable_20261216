using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Timers;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x020002A1 RID: 673
	[EditorBrowsable(EditorBrowsableState.Never)]
	[o_00__("1963")]
	[ComVisible(true)]
	public class FileSystemWatcher
	{
		// Token: 0x17000835 RID: 2101
		// (get) Token: 0x060022CE RID: 8910 RVA: 0x000EF7F6 File Offset: 0x000ED9F6
		// (set) Token: 0x060022CF RID: 8911 RVA: 0x000EF800 File Offset: 0x000EDA00
		private virtual FileSystemWatcher fw
		{
			[CompilerGenerated]
			get
			{
				return this.OO._o0o.;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				FileSystemEventHandler value2 = new FileSystemEventHandler(this.oO.0__oOo.);
				FileSystemEventHandler value3 = new FileSystemEventHandler(this.OoO0O___OO00.O.);
				FileSystemEventHandler value4 = new FileSystemEventHandler(this.o00o_o._Oo.);
				FileSystemWatcher oo._o0o. = this.OO._o0o.;
				if (oo._o0o. != null)
				{
					oo._o0o..Changed -= value2;
					oo._o0o..Created -= value3;
					oo._o0o..Deleted -= value4;
				}
				this.OO._o0o. = value;
				oo._o0o. = this.OO._o0o.;
				if (oo._o0o. != null)
				{
					oo._o0o..Changed += value2;
					oo._o0o..Created += value3;
					oo._o0o..Deleted += value4;
				}
			}
		}

		// Token: 0x17000836 RID: 2102
		// (get) Token: 0x060022D0 RID: 8912 RVA: 0x000EF879 File Offset: 0x000EDA79
		// (set) Token: 0x060022D1 RID: 8913 RVA: 0x000EF884 File Offset: 0x000EDA84
		private virtual Timer Timer1
		{
			[CompilerGenerated]
			get
			{
				return this.OO._o0o.;
			}
			[CompilerGenerated]
			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				ElapsedEventHandler value2 = new ElapsedEventHandler(this.o00o_o._Oo.);
				Timer oo._o0o. = this.OO._o0o.;
				if (oo._o0o. != null)
				{
					oo._o0o..Elapsed -= value2;
				}
				this.OO._o0o. = value;
				oo._o0o. = this.OO._o0o.;
				if (oo._o0o. != null)
				{
					oo._o0o..Elapsed += value2;
				}
			}
		}

		// Token: 0x060022D2 RID: 8914 RVA: 0x000EF8C8 File Offset: 0x000EDAC8
		public FileSystemWatcher()
		{
			this.fw = new FileSystemWatcher();
			this.OO._o0o. = new Dictionary<string, FileSystemEventArgs>();
			this.Timer1 = new Timer();
			this.fw.NotifyFilter = (NotifyFilters.FileName | NotifyFilters.LastWrite | NotifyFilters.CreationTime);
			this.fw.IncludeSubdirectories = true;
			this.fw.EnableRaisingEvents = false;
			this.Timer1.Interval = 1000.0;
			this.Timer1.Enabled = false;
		}

		// Token: 0x17000837 RID: 2103
		// (get) Token: 0x060022D3 RID: 8915 RVA: 0x000EF941 File Offset: 0x000EDB41
		// (set) Token: 0x060022D4 RID: 8916 RVA: 0x000EF94E File Offset: 0x000EDB4E
		public bool Enabled
		{
			get
			{
				return this.fw.EnableRaisingEvents;
			}
			set
			{
				if (Operators.CompareString(this.fw.Path, "", true) == 0)
				{
					value = false;
				}
				this.fw.EnableRaisingEvents = value;
			}
		}

		// Token: 0x17000838 RID: 2104
		// (get) Token: 0x060022D5 RID: 8917 RVA: 0x000EF977 File Offset: 0x000EDB77
		// (set) Token: 0x060022D6 RID: 8918 RVA: 0x000EF984 File Offset: 0x000EDB84
		public string Path
		{
			get
			{
				return this.fw.Path;
			}
			set
			{
				if (Operators.CompareString(value, "", true) > 0 && System.IO.Path.GetFullPath(value).EndsWith(":\\"))
				{
					value = "";
				}
				if (Operators.CompareString(value, "", true) > 0 && (OO_00oOO.FileSys.FileExists(value) || OO_00oOO.FileSys.DirectoryExists(value)))
				{
					this.fw.Path = value;
				}
			}
		}

		// Token: 0x17000839 RID: 2105
		// (get) Token: 0x060022D7 RID: 8919 RVA: 0x000EF9EE File Offset: 0x000EDBEE
		// (set) Token: 0x060022D8 RID: 8920 RVA: 0x000EF9FB File Offset: 0x000EDBFB
		public string Filter
		{
			get
			{
				return this.fw.Filter;
			}
			set
			{
				this.fw.Filter = value;
			}
		}

		// Token: 0x1700083A RID: 2106
		// (get) Token: 0x060022D9 RID: 8921 RVA: 0x000EFA09 File Offset: 0x000EDC09
		// (set) Token: 0x060022DA RID: 8922 RVA: 0x000EFA16 File Offset: 0x000EDC16
		public double Delay
		{
			get
			{
				return this.Timer1.Interval;
			}
			set
			{
				this.Timer1.Interval = Math.Max(100.0, value);
			}
		}

		// Token: 0x060022DB RID: 8923 RVA: 0x000EFA34 File Offset: 0x000EDC34
		private void <<EMPTY_NAME>>(object A_0, FileSystemEventArgs A_1)
		{
			if (this.OO._o0o..ContainsKey(A_1.FullPath))
			{
				if (this.OO._o0o.[A_1.FullPath].ChangeType == WatcherChangeTypes.Created)
				{
					return;
				}
				this.OO._o0o..Remove(A_1.FullPath);
			}
			this.OO._o0o..Add(A_1.FullPath, A_1);
			if (!this.Timer1.Enabled)
			{
				this.Timer1.Enabled = true;
			}
		}

		// Token: 0x060022DC RID: 8924 RVA: 0x000EFAAC File Offset: 0x000EDCAC
		private void <<EMPTY_NAME>>(object A_0, FileSystemEventArgs A_1)
		{
			if (this.OO._o0o..ContainsKey(A_1.FullPath))
			{
				this.OO._o0o..Remove(A_1.FullPath);
			}
			this.OO._o0o..Add(A_1.FullPath, A_1);
			if (!this.Timer1.Enabled)
			{
				this.Timer1.Enabled = true;
			}
		}

		// Token: 0x060022DD RID: 8925 RVA: 0x000EFB0C File Offset: 0x000EDD0C
		private void <<EMPTY_NAME>>(object A_0, FileSystemEventArgs A_1)
		{
			if (this.OO._o0o..ContainsKey(A_1.FullPath))
			{
				this.OO._o0o..Remove(A_1.FullPath);
			}
			this.OO._o0o..Add(A_1.FullPath, A_1);
			if (!this.Timer1.Enabled)
			{
				this.Timer1.Enabled = true;
			}
		}

		// Token: 0x060022DE RID: 8926 RVA: 0x000EFB6C File Offset: 0x000EDD6C
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void initialize()
		{
			this.Timer1.SynchronizingObject = Main.O0.oOO00.;
			ProjectProperty o__o00o0.Ooo. = O00O0_oo_.O__o00o0.Ooo.;
			this.Enabled = false;
			this.Delay = (double)o__o00o0.Ooo..FWDelay;
			if (Operators.CompareString(o__o00o0.Ooo..FWPath, "", true) > 0 && (OO_00oOO.FileSys.FileExists(o__o00o0.Ooo..FWPath) || OO_00oOO.FileSys.DirectoryExists(o__o00o0.Ooo..FWPath)))
			{
				this.Path = o__o00o0.Ooo..FWPath;
				this.Enabled = o__o00o0.Ooo..FWEnabled;
			}
			this.Filter = o__o00o0.Ooo..FWFilter;
		}

		// Token: 0x060022DF RID: 8927 RVA: 0x000EFC04 File Offset: 0x000EDE04
		private void <<EMPTY_NAME>>(object A_0, ElapsedEventArgs A_1)
		{
			this.Timer1.Enabled = false;
			string text = "";
			try
			{
				Dictionary<string, FileSystemEventArgs>.KeyCollection.Enumerator enumerator = this.OO._o0o..Keys.GetEnumerator();
				if (enumerator.MoveNext())
				{
					text = enumerator.Current;
				}
			}
			finally
			{
				Dictionary<string, FileSystemEventArgs>.KeyCollection.Enumerator enumerator;
				((IDisposable)enumerator).Dispose();
			}
			if (Operators.CompareString(text, "", true) > 0)
			{
				FileSystemEventArgs fileSystemEventArgs = this.OO._o0o.[text];
				FileWatchEventArgs fileWatchEventArgs = new FileWatchEventArgs(fileSystemEventArgs);
				switch (fileSystemEventArgs.ChangeType)
				{
				case WatcherChangeTypes.Created:
					O00O0_oo_.OOoo0_00.O0o_O.(O00O0_oo_.O___.O_0OoO., "FileCreated", new object[]
					{
						fileWatchEventArgs
					}, false, "文件监视器", false);
					break;
				case WatcherChangeTypes.Deleted:
					O00O0_oo_.OOoo0_00.O0o_O.(O00O0_oo_.O___.O_0OoO., "FileDeleted", new object[]
					{
						fileWatchEventArgs
					}, false, "文件监视器", false);
					break;
				case WatcherChangeTypes.Changed:
					O00O0_oo_.OOoo0_00.O0o_O.(O00O0_oo_.O___.O_0OoO., "FileChanged", new object[]
					{
						fileWatchEventArgs
					}, false, "文件监视器", false);
					break;
				}
				this.OO._o0o..Remove(text);
				this.Timer1.Enabled = (this.OO._o0o..Count > 0);
			}
		}

		// Token: 0x04000E5A RID: 3674
		[AccessedThroughProperty("fw")]
		[CompilerGenerated]
		private FileSystemWatcher <<EMPTY_NAME>>;

		// Token: 0x04000E5B RID: 3675
		private Dictionary<string, FileSystemEventArgs> <<EMPTY_NAME>>;

		// Token: 0x04000E5C RID: 3676
		[AccessedThroughProperty("Timer1")]
		[CompilerGenerated]
		private Timer <<EMPTY_NAME>>;
	}
}
