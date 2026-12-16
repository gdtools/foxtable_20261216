using System;
using System.ComponentModel;
using System.Drawing.Design;

namespace Foxtable
{
	// Token: 0x020001BA RID: 442
	internal class ListViewProperty : ControlPropertyBase
	{
		// Token: 0x06001598 RID: 5528 RVA: 0x00099243 File Offset: 0x00097443
		public ListViewProperty(ControlHolder A_0) : base(A_0)
		{
			this.o_0.0OO_. = (Oo__o)A_0.ChildControl;
		}

		// Token: 0x17000436 RID: 1078
		// (get) Token: 0x06001599 RID: 5529 RVA: 0x0009925D File Offset: 0x0009745D
		// (set) Token: 0x0600159A RID: 5530 RVA: 0x00099265 File Offset: 0x00097465
		[Category("事件")]
		[o_oo_oOo__(0.1)]
		[Description("双击某行或在某行按回车键后触发！")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[o_00__("2872")]
		[O0_O0O(true)]
		public EventString RowActivate
		{
			get
			{
				return this.o_0.0OO_.;
			}
			set
			{
				this.o_0.0OO_. = value;
			}
		}

		// Token: 0x17000437 RID: 1079
		// (get) Token: 0x0600159B RID: 5531 RVA: 0x0009926E File Offset: 0x0009746E
		// (set) Token: 0x0600159C RID: 5532 RVA: 0x00099276 File Offset: 0x00097476
		[o_00__("2789")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[O0_O0O(true)]
		[Category("事件")]
		[o_oo_oOo__(0.2)]
		[Description("行的复选框状态即将改变时触发！")]
		public EventString RowChecking
		{
			get
			{
				return this.o_0oo0.0O0O.;
			}
			set
			{
				this.o_0oo0.0O0O. = value;
			}
		}

		// Token: 0x17000438 RID: 1080
		// (get) Token: 0x0600159D RID: 5533 RVA: 0x0009927F File Offset: 0x0009747F
		// (set) Token: 0x0600159E RID: 5534 RVA: 0x00099287 File Offset: 0x00097487
		[Category("事件")]
		[o_00__("2790")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[o_oo_oOo__(0.3)]
		[Description("行的复选框状态改变后触发！")]
		[O0_O0O(true)]
		public EventString RowChecked
		{
			get
			{
				return this.O0Oo0_.O0__.;
			}
			set
			{
				this.O0Oo0_.O0__. = value;
			}
		}

		// Token: 0x17000439 RID: 1081
		// (get) Token: 0x0600159F RID: 5535 RVA: 0x00099290 File Offset: 0x00097490
		// (set) Token: 0x060015A0 RID: 5536 RVA: 0x00099298 File Offset: 0x00097498
		[o_00__("2786")]
		[Description("行的选中状态发生变化后触发！")]
		[O0_O0O(true)]
		[Category("事件")]
		[o_oo_oOo__(0.4)]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		public EventString RowSelectionChanged
		{
			get
			{
				return this.o_o.O_O__o.;
			}
			set
			{
				this.o_o.O_O__o. = value;
			}
		}

		// Token: 0x1700043A RID: 1082
		// (get) Token: 0x060015A1 RID: 5537 RVA: 0x000992A1 File Offset: 0x000974A1
		// (set) Token: 0x060015A2 RID: 5538 RVA: 0x000992A9 File Offset: 0x000974A9
		[Description("编辑标题前触发！")]
		[o_00__("2787")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[O0_O0O(true)]
		[o_oo_oOo__(0.5)]
		[Category("事件")]
		public EventString BeforeEdit
		{
			get
			{
				return this.O._OOo_0O.;
			}
			set
			{
				this.O._OOo_0O. = value;
			}
		}

		// Token: 0x1700043B RID: 1083
		// (get) Token: 0x060015A3 RID: 5539 RVA: 0x000992B2 File Offset: 0x000974B2
		// (set) Token: 0x060015A4 RID: 5540 RVA: 0x000992BA File Offset: 0x000974BA
		[o_00__("2788")]
		[Description("编辑标题前触发！")]
		[o_oo_oOo__(0.6)]
		[Category("事件")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[O0_O0O(true)]
		public EventString AfterEdit
		{
			get
			{
				return this.o_._oOo_0.;
			}
			set
			{
				this.o_._oOo_0. = value;
			}
		}

		// Token: 0x1700043C RID: 1084
		// (get) Token: 0x060015A5 RID: 5541 RVA: 0x000992C3 File Offset: 0x000974C3
		// (set) Token: 0x060015A6 RID: 5542 RVA: 0x000992CB File Offset: 0x000974CB
		[o_00__("2783")]
		[o_oo_oOo__(0.7)]
		[Description("在虚拟模式下生成指定位置的行时触发！")]
		[O0_O0O(true)]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[Category("事件")]
		public EventString RetrieveVirtualRow
		{
			get
			{
				return this.O__.oo_OO0_.;
			}
			set
			{
				this.O__.oo_OO0_. = value;
			}
		}

		// Token: 0x1700043D RID: 1085
		// (get) Token: 0x060015A7 RID: 5543 RVA: 0x000992D4 File Offset: 0x000974D4
		// (set) Token: 0x060015A8 RID: 5544 RVA: 0x000992DC File Offset: 0x000974DC
		[Category("事件")]
		[o_oo_oOo__(0.71)]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[Description("开始拖动行前触发！")]
		[o_00__("2784")]
		[O0_O0O(true)]
		public EventString BeforeDragRow
		{
			get
			{
				return this.O00o00.oo.;
			}
			set
			{
				this.O00o00.oo. = value;
			}
		}

		// Token: 0x1700043E RID: 1086
		// (get) Token: 0x060015A9 RID: 5545 RVA: 0x000992E5 File Offset: 0x000974E5
		// (set) Token: 0x060015AA RID: 5546 RVA: 0x000992ED File Offset: 0x000974ED
		[O0_O0O(true)]
		[o_00__("2785")]
		[Description("接收到拖动过来的行前触发！")]
		[o_oo_oOo__(0.71)]
		[Category("事件")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		public EventString BeforeDropRow
		{
			get
			{
				return this.Oo_o0_O0Oo0.00.;
			}
			set
			{
				this.Oo_o0_O0Oo0.00. = value;
			}
		}

		// Token: 0x1700043F RID: 1087
		// (get) Token: 0x060015AB RID: 5547 RVA: 0x000992F6 File Offset: 0x000974F6
		// (set) Token: 0x060015AC RID: 5548 RVA: 0x000992FE File Offset: 0x000974FE
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[o_00__("2874")]
		[o_oo_oOo__(0.72)]
		[O0_O0O(true)]
		[Category("事件")]
		[Description("绘制单元格的时候触发")]
		public EventString DrawViewCell
		{
			get
			{
				return this.oOOoo.OO_O0oo.;
			}
			set
			{
				this.oOOoo.OO_O0oo. = value;
			}
		}

		// Token: 0x04000867 RID: 2151
		private Oo__o <<EMPTY_NAME>>;

		// Token: 0x04000868 RID: 2152
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04000869 RID: 2153
		private EventString <<EMPTY_NAME>>;

		// Token: 0x0400086A RID: 2154
		private EventString <<EMPTY_NAME>>;

		// Token: 0x0400086B RID: 2155
		private EventString <<EMPTY_NAME>>;

		// Token: 0x0400086C RID: 2156
		private EventString <<EMPTY_NAME>>;

		// Token: 0x0400086D RID: 2157
		private EventString <<EMPTY_NAME>>;

		// Token: 0x0400086E RID: 2158
		private EventString <<EMPTY_NAME>>;

		// Token: 0x0400086F RID: 2159
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04000870 RID: 2160
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04000871 RID: 2161
		private EventString <<EMPTY_NAME>>;
	}
}
