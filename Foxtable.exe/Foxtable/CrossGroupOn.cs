using System;
using System.ComponentModel;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x0200028F RID: 655
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class CrossGroupOn
	{
		// Token: 0x060020B9 RID: 8377 RVA: 0x000E36C1 File Offset: 0x000E18C1
		internal CrossGroupOn()
		{
			this.o.OO_. = "";
			this.o._O_0. = DateGroupEnum.Month;
		}

		// Token: 0x060020BA RID: 8378 RVA: 0x000E36DB File Offset: 0x000E18DB
		public CrossGroupOn(string A_0)
		{
			this.o.OO_. = "";
			this.o._O_0. = DateGroupEnum.Month;
			this.o._O_0. = A_0;
		}

		// Token: 0x060020BB RID: 8379 RVA: 0x000E36FC File Offset: 0x000E18FC
		public CrossGroupOn(string A_0, string A_1)
		{
			this.o.OO_. = "";
			this.o._O_0. = DateGroupEnum.Month;
			this.o._O_0. = A_0;
			this.oo.o. = A_1;
		}

		// Token: 0x060020BC RID: 8380 RVA: 0x000E3724 File Offset: 0x000E1924
		public CrossGroupOn(string A_0, DateGroupEnum A_1)
		{
			this.o.OO_. = "";
			this.o._O_0. = DateGroupEnum.Month;
			this.o._O_0. = A_0;
			this.o._O_0. = A_1;
		}

		// Token: 0x060020BD RID: 8381 RVA: 0x000E374C File Offset: 0x000E194C
		public CrossGroupOn(string A_0, DateGroupEnum A_1, string A_2)
		{
			this.o.OO_. = "";
			this.o._O_0. = DateGroupEnum.Month;
			this.o._O_0. = A_0;
			this.o._O_0. = A_1;
			this.oo.o. = A_2;
		}

		// Token: 0x170006D4 RID: 1748
		// (get) Token: 0x060020BE RID: 8382 RVA: 0x000E377B File Offset: 0x000E197B
		// (set) Token: 0x060020BF RID: 8383 RVA: 0x000E3783 File Offset: 0x000E1983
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

		// Token: 0x170006D5 RID: 1749
		// (get) Token: 0x060020C0 RID: 8384 RVA: 0x000E378C File Offset: 0x000E198C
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

		// Token: 0x170006D6 RID: 1750
		// (get) Token: 0x060020C1 RID: 8385 RVA: 0x000E37BD File Offset: 0x000E19BD
		// (set) Token: 0x060020C2 RID: 8386 RVA: 0x000E37C5 File Offset: 0x000E19C5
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

		// Token: 0x170006D7 RID: 1751
		// (get) Token: 0x060020C3 RID: 8387 RVA: 0x000E37CE File Offset: 0x000E19CE
		// (set) Token: 0x060020C4 RID: 8388 RVA: 0x000E37D6 File Offset: 0x000E19D6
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

		// Token: 0x04000DB4 RID: 3508
		private string <<EMPTY_NAME>>;

		// Token: 0x04000DB5 RID: 3509
		private string <<EMPTY_NAME>>;

		// Token: 0x04000DB6 RID: 3510
		private DateGroupEnum <<EMPTY_NAME>>;

		// Token: 0x04000DB7 RID: 3511
		private string <<EMPTY_NAME>>;
	}
}
