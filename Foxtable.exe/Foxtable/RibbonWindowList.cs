using System;
using System.ComponentModel;
using System.Data;

namespace Foxtable
{
	// Token: 0x020004A7 RID: 1191
	[O000o00("RibbonWindowList")]
	internal class RibbonWindowList : RibbonItem
	{
		// Token: 0x06005042 RID: 20546 RVA: 0x00239880 File Offset: 0x00237A80
		public RibbonWindowList(DataRow A_0) : base(A_0)
		{
			O__OO0__O.oO_OO0.OOoOO.(this, A_0, false);
		}

		// Token: 0x1700119C RID: 4508
		// (get) Token: 0x06005043 RID: 20547 RVA: 0x00239891 File Offset: 0x00237A91
		// (set) Token: 0x06005044 RID: 20548 RVA: 0x002398AC File Offset: 0x00237AAC
		[Category("属性")]
		[DisplayName("标题")]
		[o_oo_oOo__(1.1)]
		public string Text
		{
			get
			{
				if (this.OO_O_0o0.O0_0_. == null)
				{
					this.OO_O_0o0.O0_0_. = "";
				}
				return this.OO_O_0o0.O0_0_.;
			}
			set
			{
				this.OO_O_0o0.O0_0_. = value;
			}
		}

		// Token: 0x040020C6 RID: 8390
		private string <<EMPTY_NAME>>;
	}
}
