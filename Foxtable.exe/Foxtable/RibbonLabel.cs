using System;
using System.ComponentModel;
using System.Data;

namespace Foxtable
{
	// Token: 0x02000499 RID: 1177
	[o_00__("1116")]
	[O000o00("RibbonLabel")]
	internal class RibbonLabel : RibbonItem
	{
		// Token: 0x06004FE2 RID: 20450 RVA: 0x00239453 File Offset: 0x00237653
		public RibbonLabel(DataRow A_0) : base(A_0)
		{
			O__OO0__O.oO_OO0.OOoOO.(this, A_0, false);
		}

		// Token: 0x17001172 RID: 4466
		// (get) Token: 0x06004FE3 RID: 20451 RVA: 0x00239464 File Offset: 0x00237664
		// (set) Token: 0x06004FE4 RID: 20452 RVA: 0x0023947F File Offset: 0x0023767F
		[o_oo_oOo__(1.1)]
		[Category("属性")]
		[DisplayName("标题")]
		public string Text
		{
			get
			{
				if (this.o_._0o0O__0000. == null)
				{
					this.o_._0o0O__0000. = "";
				}
				return this.o_._0o0O__0000.;
			}
			set
			{
				this.o_._0o0O__0000. = value;
			}
		}

		// Token: 0x17001173 RID: 4467
		// (get) Token: 0x06004FE5 RID: 20453 RVA: 0x00239488 File Offset: 0x00237688
		// (set) Token: 0x06004FE6 RID: 20454 RVA: 0x0023948B File Offset: 0x0023768B
		[Browsable(false)]
		public new string LargeImage
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		// Token: 0x040020A7 RID: 8359
		private string <<EMPTY_NAME>>;
	}
}
