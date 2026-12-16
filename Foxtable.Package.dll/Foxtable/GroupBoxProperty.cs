using System;
using System.ComponentModel;
using System.Windows.Forms;

namespace Foxtable
{
	// Token: 0x02000406 RID: 1030
	internal class GroupBoxProperty : ControlPropertyBase
	{
		// Token: 0x06004396 RID: 17302 RVA: 0x001C2DD2 File Offset: 0x001C0FD2
		public GroupBoxProperty(ControlHolder A_0) : base(A_0)
		{
			this.O_0__.oo. = (GroupBox)A_0.ChildControl;
		}

		// Token: 0x17000F19 RID: 3865
		// (get) Token: 0x06004397 RID: 17303 RVA: 0x001C2DEC File Offset: 0x001C0FEC
		// (set) Token: 0x06004398 RID: 17304 RVA: 0x001C2DF9 File Offset: 0x001C0FF9
		[DisplayName("标题")]
		[o_oo_oOo__(2.0)]
		[Category("基本")]
		[MergableProperty(true)]
		public virtual string Text
		{
			get
			{
				return this.O_0__.oo..Text;
			}
			set
			{
				this.O_0__.oo..Text = value;
			}
		}

		// Token: 0x17000F1A RID: 3866
		// (get) Token: 0x06004399 RID: 17305 RVA: 0x001C2E07 File Offset: 0x001C1007
		// (set) Token: 0x0600439A RID: 17306 RVA: 0x001C2E19 File Offset: 0x001C1019
		[DefaultValue("(none)")]
		[o_oo_oOo__(0.0)]
		[Category("外观")]
		[DisplayName("样式")]
		[TypeConverter(typeof(oO_O_o))]
		public string Theme
		{
			get
			{
				return Main.O0.oOO00..o0_O._oO00_0O.(this.O_0__.oo.);
			}
			set
			{
				Main.O0.oOO00..O_00_ooO_o_.O.(value, new object[]
				{
					this.O_0__.oo.
				});
			}
		}

		// Token: 0x04001BA8 RID: 7080
		private GroupBox <<EMPTY_NAME>>;

		// Token: 0x04001BA9 RID: 7081
		private string <<EMPTY_NAME>>;
	}
}
