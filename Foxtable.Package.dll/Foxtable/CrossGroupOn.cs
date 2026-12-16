using System;
using System.ComponentModel;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x0200027F RID: 639
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class CrossGroupOn
	{
		// Token: 0x06001E94 RID: 7828 RVA: 0x000C3B25 File Offset: 0x000C1D25
		internal CrossGroupOn()
		{
			this.o.OO_. = "";
			this.o._O_0. = DateGroupEnum.Month;
		}

		// Token: 0x06001E95 RID: 7829 RVA: 0x000C3B3F File Offset: 0x000C1D3F
		public CrossGroupOn(string A_0)
		{
			this.o.OO_. = "";
			this.o._O_0. = DateGroupEnum.Month;
			this.o._O_0. = A_0;
		}

		// Token: 0x06001E96 RID: 7830 RVA: 0x000C3B60 File Offset: 0x000C1D60
		public CrossGroupOn(string A_0, string A_1)
		{
			this.o.OO_. = "";
			this.o._O_0. = DateGroupEnum.Month;
			this.o._O_0. = A_0;
			this.oo.o. = A_1;
		}

		// Token: 0x06001E97 RID: 7831 RVA: 0x000C3B88 File Offset: 0x000C1D88
		public CrossGroupOn(string A_0, DateGroupEnum A_1)
		{
			this.o.OO_. = "";
			this.o._O_0. = DateGroupEnum.Month;
			this.o._O_0. = A_0;
			this.o._O_0. = A_1;
		}

		// Token: 0x06001E98 RID: 7832 RVA: 0x000C3BB0 File Offset: 0x000C1DB0
		public CrossGroupOn(string A_0, DateGroupEnum A_1, string A_2)
		{
			this.o.OO_. = "";
			this.o._O_0. = DateGroupEnum.Month;
			this.o._O_0. = A_0;
			this.o._O_0. = A_1;
			this.oo.o. = A_2;
		}

		// Token: 0x170006CF RID: 1743
		// (get) Token: 0x06001E99 RID: 7833 RVA: 0x000C3BDF File Offset: 0x000C1DDF
		// (set) Token: 0x06001E9A RID: 7834 RVA: 0x000C3BE7 File Offset: 0x000C1DE7
		public string Name
		{
			get
			{
				return this.o._O_0.;
			}
			set
			{
				this.o._O_0. = value;
			}
		}

		// Token: 0x170006D0 RID: 1744
		// (get) Token: 0x06001E9B RID: 7835 RVA: 0x000C3BF0 File Offset: 0x000C1DF0
		public string NewName
		{
			get
			{
				if (Operators.CompareString(this.o.OO_., "", true) == 0)
				{
					this.o.OO_. = "A" + o00O_O.oo0.0o0_0.(6);
				}
				return this.o.OO_.;
			}
		}

		// Token: 0x170006D1 RID: 1745
		// (get) Token: 0x06001E9C RID: 7836 RVA: 0x000C3C21 File Offset: 0x000C1E21
		// (set) Token: 0x06001E9D RID: 7837 RVA: 0x000C3C29 File Offset: 0x000C1E29
		public DateGroupEnum DateGroup
		{
			get
			{
				return this.o._O_0.;
			}
			set
			{
				this.o._O_0. = value;
			}
		}

		// Token: 0x170006D2 RID: 1746
		// (get) Token: 0x06001E9E RID: 7838 RVA: 0x000C3C32 File Offset: 0x000C1E32
		// (set) Token: 0x06001E9F RID: 7839 RVA: 0x000C3C3A File Offset: 0x000C1E3A
		public string Pattern
		{
			get
			{
				return this.oo.o.;
			}
			set
			{
				this.oo.o. = value;
			}
		}

		// Token: 0x04000CCE RID: 3278
		private string <<EMPTY_NAME>>;

		// Token: 0x04000CCF RID: 3279
		private string <<EMPTY_NAME>>;

		// Token: 0x04000CD0 RID: 3280
		private DateGroupEnum <<EMPTY_NAME>>;

		// Token: 0x04000CD1 RID: 3281
		private string <<EMPTY_NAME>>;
	}
}
