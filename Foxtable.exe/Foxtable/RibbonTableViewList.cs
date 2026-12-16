using System;
using System.ComponentModel;
using System.Data;

namespace Foxtable
{
	// Token: 0x020004A1 RID: 1185
	[O000o00("RibbonTableViewList")]
	internal class RibbonTableViewList : RibbonItem
	{
		// Token: 0x06005019 RID: 20505 RVA: 0x002396A9 File Offset: 0x002378A9
		public RibbonTableViewList(DataRow A_0) : base(A_0)
		{
			O__OO0__O.oO_OO0.OOoOO.(this, A_0, false);
		}

		// Token: 0x1700118A RID: 4490
		// (get) Token: 0x0600501A RID: 20506 RVA: 0x002396BA File Offset: 0x002378BA
		// (set) Token: 0x0600501B RID: 20507 RVA: 0x002396D5 File Offset: 0x002378D5
		[o_oo_oOo__(1.1)]
		[Category("属性")]
		[DisplayName("标题")]
		public string Text
		{
			get
			{
				if (this.Oo.ooo. == null)
				{
					this.Oo.ooo. = "";
				}
				return this.Oo.ooo.;
			}
			set
			{
				this.Oo.ooo. = value;
			}
		}

		// Token: 0x040020B8 RID: 8376
		private string <<EMPTY_NAME>>;
	}
}
