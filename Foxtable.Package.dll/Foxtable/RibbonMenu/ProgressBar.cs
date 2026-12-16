using System;
using System.Runtime.InteropServices;
using C1.Win.C1Ribbon;

namespace Foxtable.RibbonMenu
{
	// Token: 0x0200000F RID: 15
	[ComVisible(true)]
	public class ProgressBar : RibbonItem
	{
		// Token: 0x06000066 RID: 102 RVA: 0x00002ADC File Offset: 0x00000CDC
		internal ProgressBar(RibbonProgressBar A_0) : base(A_0)
		{
			this.ooO0O0o.O. = A_0;
		}

		// Token: 0x06000067 RID: 103 RVA: 0x00002AEC File Offset: 0x00000CEC
		public ProgressBar(string A_0)
		{
			this.ooO0O0o.O. = new RibbonProgressBar();
			this.o_0O.O_ooo_O0. = this.ooO0O0o.O.;
			this.ooO0O0o.O..ID = A_0;
		}

		// Token: 0x1700002D RID: 45
		// (get) Token: 0x06000068 RID: 104 RVA: 0x00002B17 File Offset: 0x00000D17
		// (set) Token: 0x06000069 RID: 105 RVA: 0x00002B24 File Offset: 0x00000D24
		public int Minimum
		{
			get
			{
				return this.ooO0O0o.O..Minimum;
			}
			set
			{
				this.ooO0O0o.O..Minimum = value;
			}
		}

		// Token: 0x1700002E RID: 46
		// (get) Token: 0x0600006A RID: 106 RVA: 0x00002B32 File Offset: 0x00000D32
		// (set) Token: 0x0600006B RID: 107 RVA: 0x00002B3F File Offset: 0x00000D3F
		public int Maximum
		{
			get
			{
				return this.ooO0O0o.O..Maximum;
			}
			set
			{
				this.ooO0O0o.O..Maximum = value;
			}
		}

		// Token: 0x1700002F RID: 47
		// (get) Token: 0x0600006C RID: 108 RVA: 0x00002B4D File Offset: 0x00000D4D
		// (set) Token: 0x0600006D RID: 109 RVA: 0x00002B5A File Offset: 0x00000D5A
		public int value
		{
			get
			{
				return this.ooO0O0o.O..Value;
			}
			set
			{
				this.ooO0O0o.O..Value = value;
			}
		}

		// Token: 0x17000030 RID: 48
		// (get) Token: 0x0600006E RID: 110 RVA: 0x00002B68 File Offset: 0x00000D68
		// (set) Token: 0x0600006F RID: 111 RVA: 0x00002B75 File Offset: 0x00000D75
		public int Width
		{
			get
			{
				return this.ooO0O0o.O..Width;
			}
			set
			{
				this.ooO0O0o.O..Width = value;
			}
		}

		// Token: 0x17000031 RID: 49
		// (get) Token: 0x06000070 RID: 112 RVA: 0x00002B83 File Offset: 0x00000D83
		// (set) Token: 0x06000071 RID: 113 RVA: 0x00002B90 File Offset: 0x00000D90
		public int Height
		{
			get
			{
				return this.ooO0O0o.O..Height;
			}
			set
			{
				this.ooO0O0o.O..Height = value;
			}
		}

		// Token: 0x04000014 RID: 20
		internal RibbonProgressBar <<EMPTY_NAME>>;
	}
}
