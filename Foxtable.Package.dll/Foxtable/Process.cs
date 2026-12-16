using System;
using System.Diagnostics;
using System.IO;
using System.Runtime.InteropServices;

namespace Foxtable
{
	// Token: 0x02000318 RID: 792
	[ComVisible(true)]
	[o_00__("0353")]
	public class Process
	{
		// Token: 0x06002B05 RID: 11013 RVA: 0x0012E1BB File Offset: 0x0012C3BB
		public Process()
		{
			this.O0o0.o. = new Process();
		}

		// Token: 0x17000A25 RID: 2597
		// (get) Token: 0x06002B06 RID: 11014 RVA: 0x0012E1CE File Offset: 0x0012C3CE
		// (set) Token: 0x06002B07 RID: 11015 RVA: 0x0012E1E0 File Offset: 0x0012C3E0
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

		// Token: 0x17000A26 RID: 2598
		// (get) Token: 0x06002B08 RID: 11016 RVA: 0x0012E1F3 File Offset: 0x0012C3F3
		// (set) Token: 0x06002B09 RID: 11017 RVA: 0x0012E205 File Offset: 0x0012C405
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

		// Token: 0x17000A27 RID: 2599
		// (get) Token: 0x06002B0A RID: 11018 RVA: 0x0012E218 File Offset: 0x0012C418
		public string[] Verbs
		{
			get
			{
				return this.O0o0.o..StartInfo.Verbs;
			}
		}

		// Token: 0x17000A28 RID: 2600
		// (get) Token: 0x06002B0B RID: 11019 RVA: 0x0012E22A File Offset: 0x0012C42A
		// (set) Token: 0x06002B0C RID: 11020 RVA: 0x0012E23C File Offset: 0x0012C43C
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

		// Token: 0x17000A29 RID: 2601
		// (get) Token: 0x06002B0D RID: 11021 RVA: 0x0012E24F File Offset: 0x0012C44F
		// (set) Token: 0x06002B0E RID: 11022 RVA: 0x0012E257 File Offset: 0x0012C457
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

		// Token: 0x06002B0F RID: 11023 RVA: 0x0012E260 File Offset: 0x0012C460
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

		// Token: 0x17000A2A RID: 2602
		// (get) Token: 0x06002B10 RID: 11024 RVA: 0x0012E2B8 File Offset: 0x0012C4B8
		// (set) Token: 0x06002B11 RID: 11025 RVA: 0x0012E2C5 File Offset: 0x0012C4C5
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

		// Token: 0x06002B12 RID: 11026 RVA: 0x0012E2D3 File Offset: 0x0012C4D3
		public static Process Start(string fileName)
		{
			return Process.Start(fileName);
		}

		// Token: 0x06002B13 RID: 11027 RVA: 0x0012E2DB File Offset: 0x0012C4DB
		public void Close()
		{
			this.O0o0.o..CloseMainWindow();
			this.O0o0.o..Close();
		}

		// Token: 0x06002B14 RID: 11028 RVA: 0x0012E2F4 File Offset: 0x0012C4F4
		public void WaitForExit()
		{
			this.O0o0.o..WaitForExit();
		}

		// Token: 0x17000A2B RID: 2603
		// (get) Token: 0x06002B15 RID: 11029 RVA: 0x0012E301 File Offset: 0x0012C501
		public IntPtr MainWindowHandle
		{
			get
			{
				return this.O0o0.o..MainWindowHandle;
			}
		}

		// Token: 0x17000A2C RID: 2604
		// (get) Token: 0x06002B16 RID: 11030 RVA: 0x0012E30E File Offset: 0x0012C50E
		public bool HasExited
		{
			get
			{
				return this.O0o0.o..HasExited;
			}
		}

		// Token: 0x06002B17 RID: 11031 RVA: 0x0012E31B File Offset: 0x0012C51B
		public bool WaitForInputIdle()
		{
			return this.O0o0.o..WaitForInputIdle();
		}

		// Token: 0x17000A2D RID: 2605
		// (get) Token: 0x06002B18 RID: 11032 RVA: 0x0012E328 File Offset: 0x0012C528
		public StreamReader StandardOutput
		{
			get
			{
				return this.O0o0.o..StandardOutput;
			}
		}

		// Token: 0x17000A2E RID: 2606
		// (get) Token: 0x06002B19 RID: 11033 RVA: 0x0012E335 File Offset: 0x0012C535
		public StreamWriter StandardInput
		{
			get
			{
				return this.O0o0.o..StandardInput;
			}
		}

		// Token: 0x17000A2F RID: 2607
		// (get) Token: 0x06002B1A RID: 11034 RVA: 0x0012E342 File Offset: 0x0012C542
		public StreamReader StandardError
		{
			get
			{
				return this.O0o0.o..StandardError;
			}
		}

		// Token: 0x0400117E RID: 4478
		private Process <<EMPTY_NAME>>;

		// Token: 0x0400117F RID: 4479
		private bool <<EMPTY_NAME>>;
	}
}
