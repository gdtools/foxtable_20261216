using System;
using System.ComponentModel;
using System.Windows.Forms;

namespace Foxtable
{
	// Token: 0x02000416 RID: 1046
	internal class GroupBoxProperty : ControlPropertyBase
	{
		// Token: 0x06004645 RID: 17989 RVA: 0x001F2ABE File Offset: 0x001F0CBE
		public GroupBoxProperty(ControlHolder A_0) : base(A_0)
		{
			this.O_0__.oo. = (GroupBox)A_0.ChildControl;
		}

		// Token: 0x17000F1E RID: 3870
		// (get) Token: 0x06004646 RID: 17990 RVA: 0x001F2AD8 File Offset: 0x001F0CD8
		// (set) Token: 0x06004647 RID: 17991 RVA: 0x001F2AE5 File Offset: 0x001F0CE5
		[Category("基本")]
		[o_oo_oOo__(2.0)]
		[DisplayName("标题")]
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

		// Token: 0x17000F1F RID: 3871
		// (get) Token: 0x06004648 RID: 17992 RVA: 0x001F2AF3 File Offset: 0x001F0CF3
		// (set) Token: 0x06004649 RID: 17993 RVA: 0x001F2B05 File Offset: 0x001F0D05
		[o_oo_oOo__(0.0)]
		[Category("外观")]
		[DefaultValue("(none)")]
		[TypeConverter(typeof(oO_O_o))]
		[DisplayName("样式")]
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

		// Token: 0x04001C7D RID: 7293
		private GroupBox <<EMPTY_NAME>>;

		// Token: 0x04001C7E RID: 7294
		private string <<EMPTY_NAME>>;
	}
}
