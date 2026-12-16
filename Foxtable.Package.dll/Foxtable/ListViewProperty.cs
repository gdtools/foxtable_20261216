using System;
using System.ComponentModel;
using System.Drawing.Design;

namespace Foxtable
{
	// Token: 0x020001AD RID: 429
	internal class ListViewProperty : ControlPropertyBase
	{
		// Token: 0x06001449 RID: 5193 RVA: 0x00080E1B File Offset: 0x0007F01B
		public ListViewProperty(ControlHolder A_0) : base(A_0)
		{
			this.o_0.0OO_. = (Oo__o)A_0.ChildControl;
		}

		// Token: 0x17000435 RID: 1077
		// (get) Token: 0x0600144A RID: 5194 RVA: 0x00080E35 File Offset: 0x0007F035
		// (set) Token: 0x0600144B RID: 5195 RVA: 0x00080E3D File Offset: 0x0007F03D
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[Description("双击某行或在某行按回车键后触发！")]
		[o_oo_oOo__(0.1)]
		[o_00__("2872")]
		[Category("事件")]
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

		// Token: 0x17000436 RID: 1078
		// (get) Token: 0x0600144C RID: 5196 RVA: 0x00080E46 File Offset: 0x0007F046
		// (set) Token: 0x0600144D RID: 5197 RVA: 0x00080E4E File Offset: 0x0007F04E
		[Description("行的复选框状态即将改变时触发！")]
		[o_00__("2789")]
		[o_oo_oOo__(0.2)]
		[Category("事件")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[O0_O0O(true)]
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

		// Token: 0x17000437 RID: 1079
		// (get) Token: 0x0600144E RID: 5198 RVA: 0x00080E57 File Offset: 0x0007F057
		// (set) Token: 0x0600144F RID: 5199 RVA: 0x00080E5F File Offset: 0x0007F05F
		[Description("行的复选框状态改变后触发！")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[Category("事件")]
		[o_00__("2790")]
		[O0_O0O(true)]
		[o_oo_oOo__(0.3)]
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

		// Token: 0x17000438 RID: 1080
		// (get) Token: 0x06001450 RID: 5200 RVA: 0x00080E68 File Offset: 0x0007F068
		// (set) Token: 0x06001451 RID: 5201 RVA: 0x00080E70 File Offset: 0x0007F070
		[Category("事件")]
		[Description("行的选中状态发生变化后触发！")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[o_oo_oOo__(0.4)]
		[o_00__("2786")]
		[O0_O0O(true)]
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

		// Token: 0x17000439 RID: 1081
		// (get) Token: 0x06001452 RID: 5202 RVA: 0x00080E79 File Offset: 0x0007F079
		// (set) Token: 0x06001453 RID: 5203 RVA: 0x00080E81 File Offset: 0x0007F081
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[Description("编辑标题前触发！")]
		[o_00__("2787")]
		[Category("事件")]
		[O0_O0O(true)]
		[o_oo_oOo__(0.5)]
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

		// Token: 0x1700043A RID: 1082
		// (get) Token: 0x06001454 RID: 5204 RVA: 0x00080E8A File Offset: 0x0007F08A
		// (set) Token: 0x06001455 RID: 5205 RVA: 0x00080E92 File Offset: 0x0007F092
		[o_oo_oOo__(0.6)]
		[Description("编辑标题前触发！")]
		[o_00__("2788")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[Category("事件")]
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

		// Token: 0x1700043B RID: 1083
		// (get) Token: 0x06001456 RID: 5206 RVA: 0x00080E9B File Offset: 0x0007F09B
		// (set) Token: 0x06001457 RID: 5207 RVA: 0x00080EA3 File Offset: 0x0007F0A3
		[o_00__("2783")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[Description("在虚拟模式下生成指定位置的行时触发！")]
		[O0_O0O(true)]
		[o_oo_oOo__(0.7)]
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

		// Token: 0x1700043C RID: 1084
		// (get) Token: 0x06001458 RID: 5208 RVA: 0x00080EAC File Offset: 0x0007F0AC
		// (set) Token: 0x06001459 RID: 5209 RVA: 0x00080EB4 File Offset: 0x0007F0B4
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[Description("开始拖动行前触发！")]
		[o_00__("2784")]
		[o_oo_oOo__(0.71)]
		[Category("事件")]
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

		// Token: 0x1700043D RID: 1085
		// (get) Token: 0x0600145A RID: 5210 RVA: 0x00080EBD File Offset: 0x0007F0BD
		// (set) Token: 0x0600145B RID: 5211 RVA: 0x00080EC5 File Offset: 0x0007F0C5
		[o_00__("2785")]
		[O0_O0O(true)]
		[Category("事件")]
		[Description("接收到拖动过来的行前触发！")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[o_oo_oOo__(0.71)]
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

		// Token: 0x1700043E RID: 1086
		// (get) Token: 0x0600145C RID: 5212 RVA: 0x00080ECE File Offset: 0x0007F0CE
		// (set) Token: 0x0600145D RID: 5213 RVA: 0x00080ED6 File Offset: 0x0007F0D6
		[o_oo_oOo__(0.72)]
		[O0_O0O(true)]
		[Description("绘制单元格的时候触发")]
		[o_00__("2874")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[Category("事件")]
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

		// Token: 0x040007DA RID: 2010
		private Oo__o <<EMPTY_NAME>>;

		// Token: 0x040007DB RID: 2011
		private EventString <<EMPTY_NAME>>;

		// Token: 0x040007DC RID: 2012
		private EventString <<EMPTY_NAME>>;

		// Token: 0x040007DD RID: 2013
		private EventString <<EMPTY_NAME>>;

		// Token: 0x040007DE RID: 2014
		private EventString <<EMPTY_NAME>>;

		// Token: 0x040007DF RID: 2015
		private EventString <<EMPTY_NAME>>;

		// Token: 0x040007E0 RID: 2016
		private EventString <<EMPTY_NAME>>;

		// Token: 0x040007E1 RID: 2017
		private EventString <<EMPTY_NAME>>;

		// Token: 0x040007E2 RID: 2018
		private EventString <<EMPTY_NAME>>;

		// Token: 0x040007E3 RID: 2019
		private EventString <<EMPTY_NAME>>;

		// Token: 0x040007E4 RID: 2020
		private EventString <<EMPTY_NAME>>;
	}
}
