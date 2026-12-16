using System;
using C1.Win.C1Command;

namespace Foxtable
{
	// Token: 0x020003A4 RID: 932
	internal class O000O00Oo__oO : C1DockingTabPage, O_00
	{
		// Token: 0x17000CE2 RID: 3298
		// (get) Token: 0x06003D13 RID: 15635 RVA: 0x001BCEC2 File Offset: 0x001BB0C2
		// (set) Token: 0x06003D14 RID: 15636 RVA: 0x001BCECA File Offset: 0x001BB0CA
		public string ImageFile
		{
			get
			{
				return this.o0O__.0__0.;
			}
			set
			{
				this.o0O__.0__0. = value;
				base.Image = OO_00oOO.GetImage(value);
			}
		}

		// Token: 0x06003D15 RID: 15637 RVA: 0x001BCEDF File Offset: 0x001BB0DF
		public int <<EMPTY_NAME>>()
		{
			return this.o0O__.0__0.;
		}

		// Token: 0x06003D16 RID: 15638 RVA: 0x001BCEE7 File Offset: 0x001BB0E7
		public void <<EMPTY_NAME>>(int A_0)
		{
			this.o0O__.0__0. = A_0;
		}

		// Token: 0x06003D17 RID: 15639 RVA: 0x001BCEF0 File Offset: 0x001BB0F0
		public int <<EMPTY_NAME>>()
		{
			return this.O.o0__oO.;
		}

		// Token: 0x06003D18 RID: 15640 RVA: 0x001BCEF8 File Offset: 0x001BB0F8
		public void <<EMPTY_NAME>>(int A_0)
		{
			this.O.o0__oO. = A_0;
		}

		// Token: 0x06003D19 RID: 15641 RVA: 0x001BCF01 File Offset: 0x001BB101
		public void <<EMPTY_NAME>>()
		{
			O_0_OoOoO.o00._o.(this, base.Controls);
		}

		// Token: 0x06003D1A RID: 15642 RVA: 0x001BCF0F File Offset: 0x001BB10F
		public void <<EMPTY_NAME>>()
		{
			O_0_OoOoO.O.O___ooo.(base.Controls);
		}

		// Token: 0x04001914 RID: 6420
		private string <<EMPTY_NAME>>;

		// Token: 0x04001915 RID: 6421
		private int <<EMPTY_NAME>>;

		// Token: 0x04001916 RID: 6422
		private int <<EMPTY_NAME>>;
	}
}
