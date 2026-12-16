using System;
using C1.Win.C1Command;

namespace Foxtable
{
	// Token: 0x02000397 RID: 919
	internal class oo_0oooo0o : C1NavBarPanel, O_00
	{
		// Token: 0x17000CDE RID: 3294
		// (get) Token: 0x06003ABC RID: 15036 RVA: 0x00197706 File Offset: 0x00195906
		// (set) Token: 0x06003ABD RID: 15037 RVA: 0x0019770E File Offset: 0x0019590E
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

		// Token: 0x06003ABE RID: 15038 RVA: 0x00197728 File Offset: 0x00195928
		public string <<EMPTY_NAME>>()
		{
			return this.O0__._Ooo.;
		}

		// Token: 0x06003ABF RID: 15039 RVA: 0x00197730 File Offset: 0x00195930
		public void <<EMPTY_NAME>>(string A_0)
		{
			this.O0__._Ooo. = A_0;
			base.Button.SmallImage = OO_00oOO.GetImage(A_0);
		}

		// Token: 0x06003AC0 RID: 15040 RVA: 0x0019774A File Offset: 0x0019594A
		public int <<EMPTY_NAME>>()
		{
			return this.o.00__.;
		}

		// Token: 0x06003AC1 RID: 15041 RVA: 0x00197752 File Offset: 0x00195952
		public void <<EMPTY_NAME>>(int A_0)
		{
			this.o.00__. = A_0;
		}

		// Token: 0x06003AC2 RID: 15042 RVA: 0x0019775B File Offset: 0x0019595B
		public int <<EMPTY_NAME>>()
		{
			return this.O0__._Ooo.;
		}

		// Token: 0x06003AC3 RID: 15043 RVA: 0x00197763 File Offset: 0x00195963
		public void <<EMPTY_NAME>>(int A_0)
		{
			this.O0__._Ooo. = A_0;
		}

		// Token: 0x06003AC4 RID: 15044 RVA: 0x0019776C File Offset: 0x0019596C
		public void <<EMPTY_NAME>>()
		{
			O_0_OoOoO.o00._o.(this, base.Controls);
		}

		// Token: 0x06003AC5 RID: 15045 RVA: 0x0019777A File Offset: 0x0019597A
		public void <<EMPTY_NAME>>()
		{
			O_0_OoOoO.O.O___ooo.(base.Controls);
		}

		// Token: 0x04001840 RID: 6208
		private string <<EMPTY_NAME>>;

		// Token: 0x04001841 RID: 6209
		private string <<EMPTY_NAME>>;

		// Token: 0x04001842 RID: 6210
		private int <<EMPTY_NAME>>;

		// Token: 0x04001843 RID: 6211
		private int <<EMPTY_NAME>>;
	}
}
