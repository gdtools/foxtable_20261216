using System;
using System.ComponentModel;
using System.Data;
using System.Drawing.Design;

namespace Foxtable
{
	// Token: 0x02000484 RID: 1156
	[O000o00("RibbonFontComboBox")]
	[o_00__("1124")]
	internal class RibbonFontComboBox : RibbonTextBox
	{
		// Token: 0x06004D07 RID: 19719 RVA: 0x00202305 File Offset: 0x00200505
		public RibbonFontComboBox(DataRow A_0) : base(A_0)
		{
			this.Oo_0.0oO. = 8;
			O__OO0__O.oO_OO0.OOoOO.(this, A_0, false);
		}

		// Token: 0x1700115D RID: 4445
		// (get) Token: 0x06004D08 RID: 19720 RVA: 0x0020231D File Offset: 0x0020051D
		// (set) Token: 0x06004D09 RID: 19721 RVA: 0x00202325 File Offset: 0x00200525
		[DisplayName("最大下拉项目数")]
		[DefaultValue(8)]
		[o_oo_oOo__(6.0)]
		[Category("属性")]
		public int MaxDropDownItems
		{
			get
			{
				return this.Oo_0.0oO.;
			}
			set
			{
				this.Oo_0.0oO. = value;
			}
		}

		// Token: 0x1700115E RID: 4446
		// (get) Token: 0x06004D0A RID: 19722 RVA: 0x0020232E File Offset: 0x0020052E
		// (set) Token: 0x06004D0B RID: 19723 RVA: 0x00202336 File Offset: 0x00200536
		[o_oo_oOo__(10.0)]
		[Category("事件")]
		[Description("显示下拉列表后执行。")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[O0_O0O(true)]
		public EventString DropDown
		{
			get
			{
				return this.Oo_0.0oO.;
			}
			set
			{
				this.Oo_0.0oO. = value;
			}
		}

		// Token: 0x1700115F RID: 4447
		// (get) Token: 0x06004D0C RID: 19724 RVA: 0x0020233F File Offset: 0x0020053F
		// (set) Token: 0x06004D0D RID: 19725 RVA: 0x00202347 File Offset: 0x00200547
		[Category("事件")]
		[o_oo_oOo__(11.0)]
		[Description("关闭下拉列表后执行。")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[O0_O0O(true)]
		public EventString DropDownClosed
		{
			get
			{
				return this.o0oo_o._0.;
			}
			set
			{
				this.o0oo_o._0. = value;
			}
		}

		// Token: 0x17001160 RID: 4448
		// (get) Token: 0x06004D0E RID: 19726 RVA: 0x00202350 File Offset: 0x00200550
		// (set) Token: 0x06004D0F RID: 19727 RVA: 0x00202358 File Offset: 0x00200558
		[o_oo_oOo__(11.0)]
		[Description("选择不同项目后执行。")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[Category("事件")]
		[O0_O0O(true)]
		public EventString SelectedIndexChanged
		{
			get
			{
				return this.oo_._o0O.;
			}
			set
			{
				this.oo_._o0O. = value;
			}
		}

		// Token: 0x17001161 RID: 4449
		// (get) Token: 0x06004D10 RID: 19728 RVA: 0x00202364 File Offset: 0x00200564
		[Browsable(false)]
		public new int MaxLength
		{
			get
			{
				int result;
				return result;
			}
		}

		// Token: 0x04001FA9 RID: 8105
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04001FAA RID: 8106
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04001FAB RID: 8107
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04001FAC RID: 8108
		private int <<EMPTY_NAME>>;
	}
}
