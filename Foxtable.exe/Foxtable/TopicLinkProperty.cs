using System;
using System.ComponentModel;
using System.Drawing.Design;

namespace Foxtable
{
	// Token: 0x02000427 RID: 1063
	[EditorBrowsable(EditorBrowsableState.Never)]
	[TypeConverter(typeof(oOo0OO_oO))]
	public class TopicLinkProperty
	{
		// Token: 0x17001032 RID: 4146
		// (get) Token: 0x06004880 RID: 18560 RVA: 0x001F4B5A File Offset: 0x001F2D5A
		// (set) Token: 0x06004881 RID: 18561 RVA: 0x001F4B62 File Offset: 0x001F2D62
		[o_oo_oOo__(1.0)]
		[DisplayName("名称")]
		[Category("属性")]
		public string Name
		{
			get
			{
				return this.o._0Oo00OOO.;
			}
			set
			{
				this.o._0Oo00OOO. = value;
			}
		}

		// Token: 0x17001033 RID: 4147
		// (get) Token: 0x06004882 RID: 18562 RVA: 0x001F4B6B File Offset: 0x001F2D6B
		// (set) Token: 0x06004883 RID: 18563 RVA: 0x001F4B73 File Offset: 0x001F2D73
		[DisplayName("标题")]
		[o_oo_oOo__(2.0)]
		[Category("属性")]
		public string Text
		{
			get
			{
				return this.o_OOo._O.;
			}
			set
			{
				this.o_OOo._O. = value;
			}
		}

		// Token: 0x17001034 RID: 4148
		// (get) Token: 0x06004884 RID: 18564 RVA: 0x001F4B7C File Offset: 0x001F2D7C
		// (set) Token: 0x06004885 RID: 18565 RVA: 0x001F4B84 File Offset: 0x001F2D84
		[Category("属性")]
		[o_oo_oOo__(3.0)]
		[DisplayName("提示")]
		public string ToolTip
		{
			get
			{
				return this.OO_o00OO.Oo.;
			}
			set
			{
				this.OO_o00OO.Oo. = value;
			}
		}

		// Token: 0x17001035 RID: 4149
		// (get) Token: 0x06004886 RID: 18566 RVA: 0x001F4B8D File Offset: 0x001F2D8D
		// (set) Token: 0x06004887 RID: 18567 RVA: 0x001F4B95 File Offset: 0x001F2D95
		[DisplayName("图标")]
		[Category("属性")]
		[o_oo_oOo__(4.0)]
		[Editor(typeof(O0OOOOoo_O), typeof(UITypeEditor))]
		public string Image
		{
			get
			{
				return this.o__OOoO._00o_.;
			}
			set
			{
				this.o__OOoO._00o_. = value;
			}
		}

		// Token: 0x04001D3C RID: 7484
		private string <<EMPTY_NAME>>;

		// Token: 0x04001D3D RID: 7485
		private string <<EMPTY_NAME>>;

		// Token: 0x04001D3E RID: 7486
		private string <<EMPTY_NAME>>;

		// Token: 0x04001D3F RID: 7487
		private string <<EMPTY_NAME>>;
	}
}
