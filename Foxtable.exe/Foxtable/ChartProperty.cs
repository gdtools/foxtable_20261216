using System;
using System.ComponentModel;
using System.Drawing.Design;

namespace Foxtable
{
	// Token: 0x0200040A RID: 1034
	internal class ChartProperty : ControlPropertyBase
	{
		// Token: 0x0600445D RID: 17501 RVA: 0x001F0CED File Offset: 0x001EEEED
		public ChartProperty(ControlHolder A_0) : base(A_0)
		{
			this.ooo._0_0_Ooo. = (O0oo_0Oo_o0)A_0.ChildControl;
		}

		// Token: 0x17000E2F RID: 3631
		// (get) Token: 0x0600445E RID: 17502 RVA: 0x001F0D07 File Offset: 0x001EEF07
		// (set) Token: 0x0600445F RID: 17503 RVA: 0x001F0D0F File Offset: 0x001EEF0F
		[o_00__("6014")]
		[DisplayName("Click")]
		[Description("单击某个图系或数据点后执行")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[Category("鼠标")]
		[O0_O0O(true)]
		[o_oo_oOo__(1.0)]
		public EventString ChartClick
		{
			get
			{
				return this.oo.oOOOOO.;
			}
			set
			{
				this.oo.oOOOOO. = value;
			}
		}

		// Token: 0x17000E30 RID: 3632
		// (get) Token: 0x06004460 RID: 17504 RVA: 0x001F0D18 File Offset: 0x001EEF18
		// (set) Token: 0x06004461 RID: 17505 RVA: 0x001F0D20 File Offset: 0x001EEF20
		[DisplayName("DoubleClick")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[Description("双击某个图系或数据点后执行")]
		[o_oo_oOo__(2.0)]
		[Category("鼠标")]
		[o_00__("6014")]
		[O0_O0O(true)]
		public EventString ChartDoubleClick
		{
			get
			{
				return this.O.o_0.;
			}
			set
			{
				this.O.o_0. = value;
			}
		}

		// Token: 0x17000E31 RID: 3633
		// (get) Token: 0x06004462 RID: 17506 RVA: 0x001F0D29 File Offset: 0x001EEF29
		// (set) Token: 0x06004463 RID: 17507 RVA: 0x001F0D31 File Offset: 0x001EEF31
		[Description("鼠标悬停在某个图系或数据点后执行")]
		[o_00__("6014")]
		[DisplayName("MouseHover")]
		[Category("鼠标")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[O0_O0O(true)]
		[o_oo_oOo__(3.0)]
		public EventString ChartMouseHover
		{
			get
			{
				return this.Oo_._.;
			}
			set
			{
				this.Oo_._. = value;
			}
		}

		// Token: 0x17000E32 RID: 3634
		// (get) Token: 0x06004464 RID: 17508 RVA: 0x001F0D3A File Offset: 0x001EEF3A
		// (set) Token: 0x06004465 RID: 17509 RVA: 0x001F0D42 File Offset: 0x001EEF42
		[o_00__("6014")]
		[DisplayName("MouseDown")]
		[Description("在某个图系或数据点上按下鼠标后执行")]
		[Category("鼠标")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[O0_O0O(true)]
		[o_oo_oOo__(4.0)]
		public EventString ChartMouseDown
		{
			get
			{
				return this.O0__.o.;
			}
			set
			{
				this.O0__.o. = value;
			}
		}

		// Token: 0x17000E33 RID: 3635
		// (get) Token: 0x06004466 RID: 17510 RVA: 0x001F0D4B File Offset: 0x001EEF4B
		// (set) Token: 0x06004467 RID: 17511 RVA: 0x001F0D53 File Offset: 0x001EEF53
		[o_00__("6014")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[Category("鼠标")]
		[Description("在某个图系或数据点上松开鼠标后执行")]
		[o_oo_oOo__(5.0)]
		[DisplayName("MouseUp")]
		[O0_O0O(true)]
		public EventString ChartMouseUp
		{
			get
			{
				return this.Oo_.OOO.;
			}
			set
			{
				this.Oo_.OOO. = value;
			}
		}

		// Token: 0x17000E34 RID: 3636
		// (get) Token: 0x06004468 RID: 17512 RVA: 0x001F0D5C File Offset: 0x001EEF5C
		// (set) Token: 0x06004469 RID: 17513 RVA: 0x001F0D64 File Offset: 0x001EEF64
		[o_00__("6014")]
		[Category("鼠标")]
		[DisplayName("MouseMove")]
		[Description("鼠标经过某个图系或数据点时执行")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[O0_O0O(true)]
		[o_oo_oOo__(6.0)]
		public EventString ChartMouseMove
		{
			get
			{
				return this.O_oOo.oOo.;
			}
			set
			{
				this.O_oOo.oOo. = value;
			}
		}

		// Token: 0x17000E35 RID: 3637
		// (get) Token: 0x0600446A RID: 17514 RVA: 0x001F0D6D File Offset: 0x001EEF6D
		// (set) Token: 0x0600446B RID: 17515 RVA: 0x001F0D75 File Offset: 0x001EEF75
		[o_00__("6014")]
		[Description("显示提示信息时执行")]
		[o_oo_oOo__(6.0)]
		[DisplayName("ShowTooltip")]
		[Category("提示")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[O0_O0O(true)]
		public EventString ChartShowTooltip
		{
			get
			{
				return this.O_0.0o00oo.;
			}
			set
			{
				this.O_0.0o00oo. = value;
			}
		}

		// Token: 0x04001BCE RID: 7118
		private O0oo_0Oo_o0 <<EMPTY_NAME>>;

		// Token: 0x04001BCF RID: 7119
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04001BD0 RID: 7120
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04001BD1 RID: 7121
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04001BD2 RID: 7122
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04001BD3 RID: 7123
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04001BD4 RID: 7124
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04001BD5 RID: 7125
		private EventString <<EMPTY_NAME>>;
	}
}
