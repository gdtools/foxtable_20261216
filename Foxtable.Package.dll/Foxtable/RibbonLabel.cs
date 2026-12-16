using System;
using System.ComponentModel;
using System.Data;

namespace Foxtable
{
	// Token: 0x02000487 RID: 1159
	[o_00__("1116")]
	[O000o00("RibbonLabel")]
	internal class RibbonLabel : RibbonItem
	{
		// Token: 0x06004D29 RID: 19753 RVA: 0x0020247B File Offset: 0x0020067B
		public RibbonLabel(DataRow A_0) : base(A_0)
		{
			O__OO0__O.oO_OO0.OOoOO.(this, A_0, false);
		}

		// Token: 0x1700116D RID: 4461
		// (get) Token: 0x06004D2A RID: 19754 RVA: 0x0020248C File Offset: 0x0020068C
		// (set) Token: 0x06004D2B RID: 19755 RVA: 0x002024A7 File Offset: 0x002006A7
		[Category("属性")]
		[o_oo_oOo__(1.1)]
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

		// Token: 0x1700116E RID: 4462
		// (get) Token: 0x06004D2C RID: 19756 RVA: 0x002024B0 File Offset: 0x002006B0
		// (set) Token: 0x06004D2D RID: 19757 RVA: 0x002024B3 File Offset: 0x002006B3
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

		// Token: 0x04001FB7 RID: 8119
		private string <<EMPTY_NAME>>;
	}
}
