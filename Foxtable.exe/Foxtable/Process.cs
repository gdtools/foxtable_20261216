using System;
using System.Diagnostics;
using System.IO;
using System.Runtime.InteropServices;

namespace Foxtable
{
	/// <summary>
	/// 用于执行外部程序
	/// </summary>
	// Token: 0x02000327 RID: 807
	[o_00__("0353")]
	[ComVisible(true)]
	public class Process
	{
		// Token: 0x06002D24 RID: 11556 RVA: 0x0014D72B File Offset: 0x0014B92B
		public Process()
		{
			this.O0o0.o. = new Process();
		}

		/// <summary>
		/// 指定要执行的文件
		/// </summary>
		// Token: 0x17000A2A RID: 2602
		// (get) Token: 0x06002D25 RID: 11557 RVA: 0x0014D73E File Offset: 0x0014B93E
		// (set) Token: 0x06002D26 RID: 11558 RVA: 0x0014D750 File Offset: 0x0014B950
		public string File
		{
			get
			{
				return this.O0o0.o..StartInfo.FileName;
			}
			set
			{
				this.O0o0.o..StartInfo.FileName = value;
			}
		}

		/// <summary>
		/// 指定要执行的动作
		/// </summary>
		// Token: 0x17000A2B RID: 2603
		// (get) Token: 0x06002D27 RID: 11559 RVA: 0x0014D763 File Offset: 0x0014B963
		// (set) Token: 0x06002D28 RID: 11560 RVA: 0x0014D775 File Offset: 0x0014B975
		public string Verb
		{
			get
			{
				return this.O0o0.o..StartInfo.Verb;
			}
			set
			{
				this.O0o0.o..StartInfo.Verb = value;
			}
		}

		/// <summary>
		/// 返回一个字符数组，包括即将执行的文件支持哪些动作。
		/// </summary>
		// Token: 0x17000A2C RID: 2604
		// (get) Token: 0x06002D29 RID: 11561 RVA: 0x0014D788 File Offset: 0x0014B988
		public string[] Verbs
		{
			get
			{
				return this.O0o0.o..StartInfo.Verbs;
			}
		}

		/// <summary>
		/// 命令行参数
		/// </summary>
		// Token: 0x17000A2D RID: 2605
		// (get) Token: 0x06002D2A RID: 11562 RVA: 0x0014D79A File Offset: 0x0014B99A
		// (set) Token: 0x06002D2B RID: 11563 RVA: 0x0014D7AC File Offset: 0x0014B9AC
		public string Arguments
		{
			get
			{
				return this.O0o0.o..StartInfo.Arguments;
			}
			set
			{
				this.O0o0.o..StartInfo.Arguments = value;
			}
		}

		/// <summary>
		/// 如果设为True，直到关闭外部程序，才会执行接下来的代码
		/// </summary>
		// Token: 0x17000A2E RID: 2606
		// (get) Token: 0x06002D2C RID: 11564 RVA: 0x0014D7BF File Offset: 0x0014B9BF
		// (set) Token: 0x06002D2D RID: 11565 RVA: 0x0014D7C7 File Offset: 0x0014B9C7
		public bool WaitForClose
		{
			get
			{
				return this.O0o0.o.;
			}
			set
			{
				this.O0o0.o. = value;
			}
		}

		/// <summary>
		/// 开始执行
		/// </summary>
		// Token: 0x06002D2E RID: 11566 RVA: 0x0014D7D0 File Offset: 0x0014B9D0
		public void Start()
		{
			try
			{
				this.O0o0.o..Start();
				if (this.WaitForClose)
				{
					this.O0o0.o..WaitForExit();
				}
			}
			catch (Exception a_)
			{
				O0_0_O__.o0OOo__._o.(a_, "");
			}
		}

		// Token: 0x17000A2F RID: 2607
		// (get) Token: 0x06002D2F RID: 11567 RVA: 0x0014D828 File Offset: 0x0014BA28
		// (set) Token: 0x06002D30 RID: 11568 RVA: 0x0014D835 File Offset: 0x0014BA35
		public ProcessStartInfo StartInfo
		{
			get
			{
				return this.O0o0.o..StartInfo;
			}
			set
			{
				this.O0o0.o..StartInfo = value;
			}
		}

		// Token: 0x06002D31 RID: 11569 RVA: 0x0014D843 File Offset: 0x0014BA43
		public static Process Start(string fileName)
		{
			return Process.Start(fileName);
		}

		/// <summary>
		/// 关闭
		/// </summary>
		// Token: 0x06002D32 RID: 11570 RVA: 0x0014D84B File Offset: 0x0014BA4B
		public void Close()
		{
			this.O0o0.o..CloseMainWindow();
			this.O0o0.o..Close();
		}

		// Token: 0x06002D33 RID: 11571 RVA: 0x0014D864 File Offset: 0x0014BA64
		public void WaitForExit()
		{
			this.O0o0.o..WaitForExit();
		}

		// Token: 0x17000A30 RID: 2608
		// (get) Token: 0x06002D34 RID: 11572 RVA: 0x0014D871 File Offset: 0x0014BA71
		public IntPtr MainWindowHandle
		{
			get
			{
				return this.O0o0.o..MainWindowHandle;
			}
		}

		// Token: 0x17000A31 RID: 2609
		// (get) Token: 0x06002D35 RID: 11573 RVA: 0x0014D87E File Offset: 0x0014BA7E
		public bool HasExited
		{
			get
			{
				return this.O0o0.o..HasExited;
			}
		}

		// Token: 0x06002D36 RID: 11574 RVA: 0x0014D88B File Offset: 0x0014BA8B
		public bool WaitForInputIdle()
		{
			return this.O0o0.o..WaitForInputIdle();
		}

		// Token: 0x17000A32 RID: 2610
		// (get) Token: 0x06002D37 RID: 11575 RVA: 0x0014D898 File Offset: 0x0014BA98
		public StreamReader StandardOutput
		{
			get
			{
				return this.O0o0.o..StandardOutput;
			}
		}

		// Token: 0x17000A33 RID: 2611
		// (get) Token: 0x06002D38 RID: 11576 RVA: 0x0014D8A5 File Offset: 0x0014BAA5
		public StreamWriter StandardInput
		{
			get
			{
				return this.O0o0.o..StandardInput;
			}
		}

		// Token: 0x17000A34 RID: 2612
		// (get) Token: 0x06002D39 RID: 11577 RVA: 0x0014D8B2 File Offset: 0x0014BAB2
		public StreamReader StandardError
		{
			get
			{
				return this.O0o0.o..StandardError;
			}
		}

		// Token: 0x0400124E RID: 4686
		private Process <<EMPTY_NAME>>;

		// Token: 0x0400124F RID: 4687
		private bool <<EMPTY_NAME>>;
	}
}
