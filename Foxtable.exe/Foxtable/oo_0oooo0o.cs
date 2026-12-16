using System;
using C1.Win.C1Command;

namespace Foxtable
{
	// Token: 0x020003A7 RID: 935
	internal class oo_0oooo0o : C1NavBarPanel, O_00
	{
		// Token: 0x17000CE3 RID: 3299
		// (get) Token: 0x06003D2A RID: 15658 RVA: 0x001BD0DA File Offset: 0x001BB2DA
		// (set) Token: 0x06003D2B RID: 15659 RVA: 0x001BD0E2 File Offset: 0x001BB2E2
		public string ImageFile
		{
			get
			{
				return this.o.00__.;
			}
			set
			{
				this.o.00__. = value;
				base.Button.Image = OO_00oOO.GetImage(value);
			}
		}

		// Token: 0x06003D2C RID: 15660 RVA: 0x001BD0FC File Offset: 0x001BB2FC
		public string <<EMPTY_NAME>>()
		{
			return this.O0__._Ooo.;
		}

		// Token: 0x06003D2D RID: 15661 RVA: 0x001BD104 File Offset: 0x001BB304
		public void <<EMPTY_NAME>>(string A_0)
		{
			this.O0__._Ooo. = A_0;
			base.Button.SmallImage = OO_00oOO.GetImage(A_0);
		}

		// Token: 0x06003D2E RID: 15662 RVA: 0x001BD11E File Offset: 0x001BB31E
		public int <<EMPTY_NAME>>()
		{
			return this.o.00__.;
		}

		// Token: 0x06003D2F RID: 15663 RVA: 0x001BD126 File Offset: 0x001BB326
		public void <<EMPTY_NAME>>(int A_0)
		{
			this.o.00__. = A_0;
		}

		// Token: 0x06003D30 RID: 15664 RVA: 0x001BD12F File Offset: 0x001BB32F
		public int <<EMPTY_NAME>>()
		{
			return this.O0__._Ooo.;
		}

		// Token: 0x06003D31 RID: 15665 RVA: 0x001BD137 File Offset: 0x001BB337
		public void <<EMPTY_NAME>>(int A_0)
		{
			this.O0__._Ooo. = A_0;
		}

		// Token: 0x06003D32 RID: 15666 RVA: 0x001BD140 File Offset: 0x001BB340
		public void <<EMPTY_NAME>>()
		{
			O_0_OoOoO.o00._o.(this, base.Controls);
		}

		// Token: 0x06003D33 RID: 15667 RVA: 0x001BD14E File Offset: 0x001BB34E
		public void <<EMPTY_NAME>>()
		{
			O_0_OoOoO.O.O___ooo.(base.Controls);
		}

		// Token: 0x0400191A RID: 6426
		private string <<EMPTY_NAME>>;

		// Token: 0x0400191B RID: 6427
		private string <<EMPTY_NAME>>;

		// Token: 0x0400191C RID: 6428
		private int <<EMPTY_NAME>>;

		// Token: 0x0400191D RID: 6429
		private int <<EMPTY_NAME>>;
	}
}
