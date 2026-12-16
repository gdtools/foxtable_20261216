using System;
using System.ComponentModel;
using System.Data;
using System.Drawing.Design;

namespace Foxtable
{
	// Token: 0x02000496 RID: 1174
	[o_00__("1124")]
	[O000o00("RibbonFontComboBox")]
	internal class RibbonFontComboBox : RibbonTextBox
	{
		// Token: 0x06004FC0 RID: 20416 RVA: 0x002392DD File Offset: 0x002374DD
		public RibbonFontComboBox(DataRow A_0) : base(A_0)
		{
			this.Oo_0.0oO. = 8;
			O__OO0__O.oO_OO0.OOoOO.(this, A_0, false);
		}

		// Token: 0x17001162 RID: 4450
		// (get) Token: 0x06004FC1 RID: 20417 RVA: 0x002392F5 File Offset: 0x002374F5
		// (set) Token: 0x06004FC2 RID: 20418 RVA: 0x002392FD File Offset: 0x002374FD
		[o_oo_oOo__(6.0)]
		[DisplayName("最大下拉项目数")]
		[DefaultValue(8)]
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

		// Token: 0x17001163 RID: 4451
		// (get) Token: 0x06004FC3 RID: 20419 RVA: 0x00239306 File Offset: 0x00237506
		// (set) Token: 0x06004FC4 RID: 20420 RVA: 0x0023930E File Offset: 0x0023750E
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[Category("事件")]
		[o_oo_oOo__(10.0)]
		[Description("显示下拉列表后执行。")]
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

		// Token: 0x17001164 RID: 4452
		// (get) Token: 0x06004FC5 RID: 20421 RVA: 0x00239317 File Offset: 0x00237517
		// (set) Token: 0x06004FC6 RID: 20422 RVA: 0x0023931F File Offset: 0x0023751F
		[Category("事件")]
		[Description("关闭下拉列表后执行。")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[o_oo_oOo__(11.0)]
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

		// Token: 0x17001165 RID: 4453
		// (get) Token: 0x06004FC7 RID: 20423 RVA: 0x00239328 File Offset: 0x00237528
		// (set) Token: 0x06004FC8 RID: 20424 RVA: 0x00239330 File Offset: 0x00237530
		[Description("选择不同项目后执行。")]
		[o_oo_oOo__(11.0)]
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

		// Token: 0x17001166 RID: 4454
		// (get) Token: 0x06004FC9 RID: 20425 RVA: 0x0023933C File Offset: 0x0023753C
		[Browsable(false)]
		public new int MaxLength
		{
			get
			{
				int result;
				return result;
			}
		}

		// Token: 0x04002099 RID: 8345
		private EventString <<EMPTY_NAME>>;

		// Token: 0x0400209A RID: 8346
		private EventString <<EMPTY_NAME>>;

		// Token: 0x0400209B RID: 8347
		private EventString <<EMPTY_NAME>>;

		// Token: 0x0400209C RID: 8348
		private int <<EMPTY_NAME>>;
	}
}
