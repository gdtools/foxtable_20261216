using System;
using System.ComponentModel;
using System.Data;
using System.Drawing.Design;

namespace Foxtable
{
	// Token: 0x02000485 RID: 1157
	[O000o00("RibbonCheckBox")]
	[o_00__("1118")]
	internal class RibbonCheckBox : RibbonButton
	{
		// Token: 0x06004EFE RID: 20222 RVA: 0x00238A76 File Offset: 0x00236C76
		public RibbonCheckBox(DataRow A_0) : base(A_0)
		{
			O__OO0__O.oO_OO0.OOoOO.(this, A_0, false);
		}

		// Token: 0x17001109 RID: 4361
		// (get) Token: 0x06004EFF RID: 20223 RVA: 0x00238A87 File Offset: 0x00236C87
		// (set) Token: 0x06004F00 RID: 20224 RVA: 0x00238A8F File Offset: 0x00236C8F
		[DisplayName("选中")]
		[o_oo_oOo__(1.2)]
		[Category("属性")]
		[DefaultValue(false)]
		public bool Checked
		{
			get
			{
				return this.O_0O_oOOo.0_o.;
			}
			set
			{
				this.O_0O_oOOo.0_o. = value;
			}
		}

		// Token: 0x1700110A RID: 4362
		// (get) Token: 0x06004F01 RID: 20225 RVA: 0x00238A98 File Offset: 0x00236C98
		// (set) Token: 0x06004F02 RID: 20226 RVA: 0x00238AA0 File Offset: 0x00236CA0
		[Category("事件")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[o_oo_oOo__(1.1)]
		[Description("选中状态改变后执行。")]
		[O0_O0O(true)]
		public EventString CheckedChanged
		{
			get
			{
				return this.O_0O_oOOo.0_o.;
			}
			set
			{
				this.O_0O_oOOo.0_o. = value;
			}
		}

		// Token: 0x1700110B RID: 4363
		// (get) Token: 0x06004F03 RID: 20227 RVA: 0x00238AA9 File Offset: 0x00236CA9
		// (set) Token: 0x06004F04 RID: 20228 RVA: 0x00238AAC File Offset: 0x00236CAC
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

		// Token: 0x0400204D RID: 8269
		private bool <<EMPTY_NAME>>;

		// Token: 0x0400204E RID: 8270
		private EventString <<EMPTY_NAME>>;
	}
}
