using System;
using C1.Win.C1Command;

namespace Foxtable
{
	// Token: 0x02000394 RID: 916
	internal class O000O00Oo__oO : C1DockingTabPage, O_00
	{
		// Token: 0x17000CDD RID: 3293
		// (get) Token: 0x06003AA5 RID: 15013 RVA: 0x001974EE File Offset: 0x001956EE
		// (set) Token: 0x06003AA6 RID: 15014 RVA: 0x001974F6 File Offset: 0x001956F6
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

		// Token: 0x06003AA7 RID: 15015 RVA: 0x0019750B File Offset: 0x0019570B
		public int <<EMPTY_NAME>>()
		{
			return this.o0O__.0__0.;
		}

		// Token: 0x06003AA8 RID: 15016 RVA: 0x00197513 File Offset: 0x00195713
		public void <<EMPTY_NAME>>(int A_0)
		{
			this.o0O__.0__0. = A_0;
		}

		// Token: 0x06003AA9 RID: 15017 RVA: 0x0019751C File Offset: 0x0019571C
		public int <<EMPTY_NAME>>()
		{
			return this.O.o0__oO.;
		}

		// Token: 0x06003AAA RID: 15018 RVA: 0x00197524 File Offset: 0x00195724
		public void <<EMPTY_NAME>>(int A_0)
		{
			this.O.o0__oO. = A_0;
		}

		// Token: 0x06003AAB RID: 15019 RVA: 0x0019752D File Offset: 0x0019572D
		public void <<EMPTY_NAME>>()
		{
			O_0_OoOoO.o00._o.(this, base.Controls);
		}

		// Token: 0x06003AAC RID: 15020 RVA: 0x0019753B File Offset: 0x0019573B
		public void <<EMPTY_NAME>>()
		{
			O_0_OoOoO.O.O___ooo.(base.Controls);
		}

		// Token: 0x0400183A RID: 6202
		private string <<EMPTY_NAME>>;

		// Token: 0x0400183B RID: 6203
		private int <<EMPTY_NAME>>;

		// Token: 0x0400183C RID: 6204
		private int <<EMPTY_NAME>>;
	}
}
