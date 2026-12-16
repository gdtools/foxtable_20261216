using System;
using System.ComponentModel;
using System.Drawing.Design;

namespace Foxtable
{
	// Token: 0x02000417 RID: 1047
	[TypeConverter(typeof(oOo0OO_oO))]
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class TopicLinkProperty
	{
		// Token: 0x1700102D RID: 4141
		// (get) Token: 0x060045D1 RID: 17873 RVA: 0x001C4E6E File Offset: 0x001C306E
		// (set) Token: 0x060045D2 RID: 17874 RVA: 0x001C4E76 File Offset: 0x001C3076
		[Category("属性")]
		[DisplayName("名称")]
		[o_oo_oOo__(1.0)]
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

		// Token: 0x1700102E RID: 4142
		// (get) Token: 0x060045D3 RID: 17875 RVA: 0x001C4E7F File Offset: 0x001C307F
		// (set) Token: 0x060045D4 RID: 17876 RVA: 0x001C4E87 File Offset: 0x001C3087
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

		// Token: 0x1700102F RID: 4143
		// (get) Token: 0x060045D5 RID: 17877 RVA: 0x001C4E90 File Offset: 0x001C3090
		// (set) Token: 0x060045D6 RID: 17878 RVA: 0x001C4E98 File Offset: 0x001C3098
		[o_oo_oOo__(3.0)]
		[Category("属性")]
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

		// Token: 0x17001030 RID: 4144
		// (get) Token: 0x060045D7 RID: 17879 RVA: 0x001C4EA1 File Offset: 0x001C30A1
		// (set) Token: 0x060045D8 RID: 17880 RVA: 0x001C4EA9 File Offset: 0x001C30A9
		[o_oo_oOo__(4.0)]
		[Editor(typeof(O0OOOOoo_O), typeof(UITypeEditor))]
		[DisplayName("图标")]
		[Category("属性")]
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

		// Token: 0x04001C67 RID: 7271
		private string <<EMPTY_NAME>>;

		// Token: 0x04001C68 RID: 7272
		private string <<EMPTY_NAME>>;

		// Token: 0x04001C69 RID: 7273
		private string <<EMPTY_NAME>>;

		// Token: 0x04001C6A RID: 7274
		private string <<EMPTY_NAME>>;
	}
}
