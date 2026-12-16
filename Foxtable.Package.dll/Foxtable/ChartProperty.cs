using System;
using System.ComponentModel;
using System.Drawing.Design;

namespace Foxtable
{
	// Token: 0x020003FA RID: 1018
	internal class ChartProperty : ControlPropertyBase
	{
		// Token: 0x060041AE RID: 16814 RVA: 0x001C1001 File Offset: 0x001BF201
		public ChartProperty(ControlHolder A_0) : base(A_0)
		{
			this.ooo._0_0_Ooo. = (O0oo_0Oo_o0)A_0.ChildControl;
		}

		// Token: 0x17000E2A RID: 3626
		// (get) Token: 0x060041AF RID: 16815 RVA: 0x001C101B File Offset: 0x001BF21B
		// (set) Token: 0x060041B0 RID: 16816 RVA: 0x001C1023 File Offset: 0x001BF223
		[o_00__("6014")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[Category("鼠标")]
		[DisplayName("Click")]
		[Description("单击某个图系或数据点后执行")]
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

		// Token: 0x17000E2B RID: 3627
		// (get) Token: 0x060041B1 RID: 16817 RVA: 0x001C102C File Offset: 0x001BF22C
		// (set) Token: 0x060041B2 RID: 16818 RVA: 0x001C1034 File Offset: 0x001BF234
		[o_00__("6014")]
		[Description("双击某个图系或数据点后执行")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[Category("鼠标")]
		[DisplayName("DoubleClick")]
		[O0_O0O(true)]
		[o_oo_oOo__(2.0)]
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

		// Token: 0x17000E2C RID: 3628
		// (get) Token: 0x060041B3 RID: 16819 RVA: 0x001C103D File Offset: 0x001BF23D
		// (set) Token: 0x060041B4 RID: 16820 RVA: 0x001C1045 File Offset: 0x001BF245
		[o_00__("6014")]
		[DisplayName("MouseHover")]
		[Description("鼠标悬停在某个图系或数据点后执行")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[Category("鼠标")]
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

		// Token: 0x17000E2D RID: 3629
		// (get) Token: 0x060041B5 RID: 16821 RVA: 0x001C104E File Offset: 0x001BF24E
		// (set) Token: 0x060041B6 RID: 16822 RVA: 0x001C1056 File Offset: 0x001BF256
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[Description("在某个图系或数据点上按下鼠标后执行")]
		[o_00__("6014")]
		[Category("鼠标")]
		[DisplayName("MouseDown")]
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

		// Token: 0x17000E2E RID: 3630
		// (get) Token: 0x060041B7 RID: 16823 RVA: 0x001C105F File Offset: 0x001BF25F
		// (set) Token: 0x060041B8 RID: 16824 RVA: 0x001C1067 File Offset: 0x001BF267
		[DisplayName("MouseUp")]
		[o_00__("6014")]
		[Description("在某个图系或数据点上松开鼠标后执行")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[Category("鼠标")]
		[O0_O0O(true)]
		[o_oo_oOo__(5.0)]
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

		// Token: 0x17000E2F RID: 3631
		// (get) Token: 0x060041B9 RID: 16825 RVA: 0x001C1070 File Offset: 0x001BF270
		// (set) Token: 0x060041BA RID: 16826 RVA: 0x001C1078 File Offset: 0x001BF278
		[Description("鼠标经过某个图系或数据点时执行")]
		[Category("鼠标")]
		[o_00__("6014")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[DisplayName("MouseMove")]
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

		// Token: 0x17000E30 RID: 3632
		// (get) Token: 0x060041BB RID: 16827 RVA: 0x001C1081 File Offset: 0x001BF281
		// (set) Token: 0x060041BC RID: 16828 RVA: 0x001C1089 File Offset: 0x001BF289
		[o_00__("6014")]
		[DisplayName("ShowTooltip")]
		[Description("显示提示信息时执行")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[Category("提示")]
		[O0_O0O(true)]
		[o_oo_oOo__(6.0)]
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

		// Token: 0x04001AF9 RID: 6905
		private O0oo_0Oo_o0 <<EMPTY_NAME>>;

		// Token: 0x04001AFA RID: 6906
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04001AFB RID: 6907
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04001AFC RID: 6908
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04001AFD RID: 6909
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04001AFE RID: 6910
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04001AFF RID: 6911
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04001B00 RID: 6912
		private EventString <<EMPTY_NAME>>;
	}
}
