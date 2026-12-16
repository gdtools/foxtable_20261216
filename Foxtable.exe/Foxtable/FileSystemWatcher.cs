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
	// Token: 0x020002B1 RID: 689
	[ComVisible(true)]
	[EditorBrowsable(EditorBrowsableState.Never)]
	[o_00__("1963")]
	public class FileSystemWatcher
	{
		// Token: 0x1700083A RID: 2106
		// (get) Token: 0x060024F2 RID: 9458 RVA: 0x0010F386 File Offset: 0x0010D586
		// (set) Token: 0x060024F3 RID: 9459 RVA: 0x0010F390 File Offset: 0x0010D590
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

		// Token: 0x1700083B RID: 2107
		// (get) Token: 0x060024F4 RID: 9460 RVA: 0x0010F409 File Offset: 0x0010D609
		// (set) Token: 0x060024F5 RID: 9461 RVA: 0x0010F414 File Offset: 0x0010D614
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

		// Token: 0x060024F6 RID: 9462 RVA: 0x0010F458 File Offset: 0x0010D658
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

		/// <summary>
		/// 是否启用文件监视器
		/// </summary>
		// Token: 0x1700083C RID: 2108
		// (get) Token: 0x060024F7 RID: 9463 RVA: 0x0010F4D1 File Offset: 0x0010D6D1
		// (set) Token: 0x060024F8 RID: 9464 RVA: 0x0010F4DE File Offset: 0x0010D6DE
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

		/// <summary>
		/// 监视目录的路径
		/// </summary>
		// Token: 0x1700083D RID: 2109
		// (get) Token: 0x060024F9 RID: 9465 RVA: 0x0010F507 File Offset: 0x0010D707
		// (set) Token: 0x060024FA RID: 9466 RVA: 0x0010F514 File Offset: 0x0010D714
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

		/// <summary>
		/// 监控的文件类型，例如要监控文本文件，可以设置为"*.txt"；
		/// </summary>
		// Token: 0x1700083E RID: 2110
		// (get) Token: 0x060024FB RID: 9467 RVA: 0x0010F57E File Offset: 0x0010D77E
		// (set) Token: 0x060024FC RID: 9468 RVA: 0x0010F58B File Offset: 0x0010D78B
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

		/// <summary>
		/// 设置事件延迟触发时间，默认为500毫秒
		/// </summary>
		// Token: 0x1700083F RID: 2111
		// (get) Token: 0x060024FD RID: 9469 RVA: 0x0010F599 File Offset: 0x0010D799
		// (set) Token: 0x060024FE RID: 9470 RVA: 0x0010F5A6 File Offset: 0x0010D7A6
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

		// Token: 0x060024FF RID: 9471 RVA: 0x0010F5C4 File Offset: 0x0010D7C4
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

		// Token: 0x06002500 RID: 9472 RVA: 0x0010F63C File Offset: 0x0010D83C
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

		// Token: 0x06002501 RID: 9473 RVA: 0x0010F69C File Offset: 0x0010D89C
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

		// Token: 0x06002502 RID: 9474 RVA: 0x0010F6FC File Offset: 0x0010D8FC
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

		// Token: 0x06002503 RID: 9475 RVA: 0x0010F794 File Offset: 0x0010D994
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

		// Token: 0x04000F3F RID: 3903
		[AccessedThroughProperty("fw")]
		[CompilerGenerated]
		private FileSystemWatcher <<EMPTY_NAME>>;

		// Token: 0x04000F40 RID: 3904
		private Dictionary<string, FileSystemEventArgs> <<EMPTY_NAME>>;

		// Token: 0x04000F41 RID: 3905
		[CompilerGenerated]
		[AccessedThroughProperty("Timer1")]
		private Timer <<EMPTY_NAME>>;
	}
}
