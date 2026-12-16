using System;
using System.Runtime.InteropServices;
using C1.Win.C1Ribbon;

namespace Foxtable.RibbonMenu
{
	// Token: 0x02000010 RID: 16
	[ComVisible(true)]
	public class TrackBar : RibbonItem
	{
		// Token: 0x06000072 RID: 114 RVA: 0x00002B9E File Offset: 0x00000D9E
		internal TrackBar(RibbonTrackBar A_0) : base(A_0)
		{
			this.O0.0O_0o_o_O_. = A_0;
		}

		// Token: 0x06000073 RID: 115 RVA: 0x00002BAE File Offset: 0x00000DAE
		public TrackBar(string A_0)
		{
			this.O0.0O_0o_o_O_. = new RibbonTrackBar();
			this.o_0O.O_ooo_O0. = this.O0.0O_0o_o_O_.;
			this.O0.0O_0o_o_O_..ID = A_0;
		}

		// Token: 0x17000032 RID: 50
		// (get) Token: 0x06000074 RID: 116 RVA: 0x00002BD9 File Offset: 0x00000DD9
		// (set) Token: 0x06000075 RID: 117 RVA: 0x00002BE6 File Offset: 0x00000DE6
		public int Minimum
		{
			get
			{
				return this.O0.0O_0o_o_O_..Minimum;
			}
			set
			{
				this.O0.0O_0o_o_O_..Minimum = value;
			}
		}

		// Token: 0x17000033 RID: 51
		// (get) Token: 0x06000076 RID: 118 RVA: 0x00002BF4 File Offset: 0x00000DF4
		// (set) Token: 0x06000077 RID: 119 RVA: 0x00002C01 File Offset: 0x00000E01
		public int Maximum
		{
			get
			{
				return this.O0.0O_0o_o_O_..Maximum;
			}
			set
			{
				this.O0.0O_0o_o_O_..Maximum = value;
			}
		}

		// Token: 0x17000034 RID: 52
		// (get) Token: 0x06000078 RID: 120 RVA: 0x00002C0F File Offset: 0x00000E0F
		// (set) Token: 0x06000079 RID: 121 RVA: 0x00002C1C File Offset: 0x00000E1C
		public int value
		{
			get
			{
				return this.O0.0O_0o_o_O_..Value;
			}
			set
			{
				this.O0.0O_0o_o_O_..Value = value;
			}
		}

		// Token: 0x17000035 RID: 53
		// (get) Token: 0x0600007A RID: 122 RVA: 0x00002C2A File Offset: 0x00000E2A
		// (set) Token: 0x0600007B RID: 123 RVA: 0x00002C37 File Offset: 0x00000E37
		public int Width
		{
			get
			{
				return this.O0.0O_0o_o_O_..Width;
			}
			set
			{
				this.O0.0O_0o_o_O_..Width = value;
			}
		}

		// Token: 0x17000036 RID: 54
		// (get) Token: 0x0600007C RID: 124 RVA: 0x00002C45 File Offset: 0x00000E45
		// (set) Token: 0x0600007D RID: 125 RVA: 0x00002C52 File Offset: 0x00000E52
		public int StepFrequency
		{
			get
			{
				return this.O0.0O_0o_o_O_..StepFrequency;
			}
			set
			{
				this.O0.0O_0o_o_O_..StepFrequency = value;
			}
		}

		// Token: 0x17000037 RID: 55
		// (get) Token: 0x0600007E RID: 126 RVA: 0x00002C60 File Offset: 0x00000E60
		// (set) Token: 0x0600007F RID: 127 RVA: 0x00002C6D File Offset: 0x00000E6D
		public int TickFrequency
		{
			get
			{
				return this.O0.0O_0o_o_O_..TickFrequency;
			}
			set
			{
				this.O0.0O_0o_o_O_..TickFrequency = value;
			}
		}

		// Token: 0x04000015 RID: 21
		internal RibbonTrackBar <<EMPTY_NAME>>;
	}
}
