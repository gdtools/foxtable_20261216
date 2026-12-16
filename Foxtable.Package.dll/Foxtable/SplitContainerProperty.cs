using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Design;
using System.Windows.Forms;

namespace Foxtable
{
	// Token: 0x02000413 RID: 1043
	internal class SplitContainerProperty : ControlPropertyBase
	{
		// Token: 0x060044BC RID: 17596 RVA: 0x001C40DC File Offset: 0x001C22DC
		public SplitContainerProperty(ControlHolder A_0) : base(A_0)
		{
			this.o._0_O0. = FixedPanel.Panel1;
			this.o._0_O0. = (OOo__0ooOOO)A_0.ChildControl;
		}

		// Token: 0x17000FA5 RID: 4005
		// (get) Token: 0x060044BD RID: 17597 RVA: 0x001C40FD File Offset: 0x001C22FD
		// (set) Token: 0x060044BE RID: 17598 RVA: 0x001C410A File Offset: 0x001C230A
		[o_oo_oOo__(5.1)]
		[Category("位置")]
		[MergableProperty(false)]
		[DefaultValue(0)]
		[DisplayName("停靠")]
		[Description("停靠到容器的指定边框。")]
		public new DockStyle Dock
		{
			get
			{
				return this.o0_oOo_._0O..Dock;
			}
			set
			{
				this.o0_oOo_._0O..Dock = value;
			}
		}

		// Token: 0x17000FA6 RID: 4006
		// (get) Token: 0x060044BF RID: 17599 RVA: 0x001C4118 File Offset: 0x001C2318
		// (set) Token: 0x060044C0 RID: 17600 RVA: 0x001C4125 File Offset: 0x001C2325
		[DisplayName("方向")]
		[MergableProperty(true)]
		[DefaultValue(1)]
		[Description("指示水平分割还是垂直分割")]
		[o_oo_oOo__(3.2)]
		[Category("基本")]
		public Orientation Orientation
		{
			get
			{
				return this.o._0_O0..Orientation;
			}
			set
			{
				this.o._0_O0..Orientation = value;
			}
		}

		// Token: 0x17000FA7 RID: 4007
		// (get) Token: 0x060044C1 RID: 17601 RVA: 0x001C4133 File Offset: 0x001C2333
		// (set) Token: 0x060044C2 RID: 17602 RVA: 0x001C4145 File Offset: 0x001C2345
		[o_oo_oOo__(0.0)]
		[TypeConverter(typeof(oO_O_o))]
		[DisplayName("样式")]
		[Category("外观")]
		[DefaultValue("(none)")]
		public string Theme
		{
			get
			{
				return Main.O0.oOO00..o0_O._oO00_0O.(this.o._0_O0.);
			}
			set
			{
				Main.O0.oOO00..O_00_ooO_o_.O.(value, new object[]
				{
					this.o._0_O0.
				});
			}
		}

		// Token: 0x17000FA8 RID: 4008
		// (get) Token: 0x060044C3 RID: 17603 RVA: 0x001C4161 File Offset: 0x001C2361
		// (set) Token: 0x060044C4 RID: 17604 RVA: 0x001C416E File Offset: 0x001C236E
		[MergableProperty(true)]
		[DisplayName("边框")]
		[Category("外观")]
		[o_oo_oOo__(3.1)]
		[DefaultValue(0)]
		public BorderStyle BorderStyle
		{
			get
			{
				return this.o._0_O0..BorderStyle;
			}
			set
			{
				this.o._0_O0..BorderStyle = value;
				this.o._0_O0..Invalidate();
			}
		}

		// Token: 0x17000FA9 RID: 4009
		// (get) Token: 0x060044C5 RID: 17605 RVA: 0x001C4187 File Offset: 0x001C2387
		// (set) Token: 0x060044C6 RID: 17606 RVA: 0x001C4194 File Offset: 0x001C2394
		[MergableProperty(true)]
		[o_oo_oOo__(3.4)]
		[DisplayName("分割条宽度")]
		[Category("外观")]
		[DefaultValue(4)]
		public int SplitterWidth
		{
			get
			{
				return this.o._0_O0..SplitterWidth;
			}
			set
			{
				this.o._0_O0..SplitterWidth = value;
			}
		}

		// Token: 0x17000FAA RID: 4010
		// (get) Token: 0x060044C7 RID: 17607 RVA: 0x001C41A2 File Offset: 0x001C23A2
		// (set) Token: 0x060044C8 RID: 17608 RVA: 0x001C41AA File Offset: 0x001C23AA
		[o_oo_oOo__(3.5)]
		[DefaultValue(false)]
		[DisplayName("固定分割条")]
		[MergableProperty(true)]
		[Description("是否禁止移动分割条。")]
		[Category("外观")]
		public bool IsSplitterFixed
		{
			get
			{
				return this.o._0_O0.;
			}
			set
			{
				this.o._0_O0. = value;
			}
		}

		// Token: 0x17000FAB RID: 4011
		// (get) Token: 0x060044C9 RID: 17609 RVA: 0x001C41B3 File Offset: 0x001C23B3
		// (set) Token: 0x060044CA RID: 17610 RVA: 0x001C41C0 File Offset: 0x001C23C0
		[ooOO_0o__oO(true)]
		[Description("固定其中一个分区的大小，使得其大小不随分区面板大小的调整而调整。")]
		[MergableProperty(true)]
		[DefaultValue(1)]
		[Category("外观")]
		[DisplayName("固定分区")]
		[o_oo_oOo__(3.6)]
		public FixedPanel FixedPanel
		{
			get
			{
				return this.o._0_O0..FixedPanel;
			}
			set
			{
				this.o._0_O0..FixedPanel = value;
			}
		}

		// Token: 0x17000FAC RID: 4012
		// (get) Token: 0x060044CB RID: 17611 RVA: 0x001C41CE File Offset: 0x001C23CE
		// (set) Token: 0x060044CC RID: 17612 RVA: 0x001C41E0 File Offset: 0x001C23E0
		[o_oo_oOo__(1.0)]
		[MergableProperty(true)]
		[DisplayName("背景颜色")]
		[Category("外观(Panel1)")]
		public Color BackColorOfPanel1
		{
			get
			{
				return this.o._0_O0..O_00oOOOo.oO0.().BackColor;
			}
			set
			{
				this.o._0_O0..O_00oOOOo.oO0.().BackColor = value;
			}
		}

		// Token: 0x17000FAD RID: 4013
		// (get) Token: 0x060044CD RID: 17613 RVA: 0x001C41F3 File Offset: 0x001C23F3
		// (set) Token: 0x060044CE RID: 17614 RVA: 0x001C4205 File Offset: 0x001C2405
		[DefaultValue(false)]
		[Category("外观(Panel1)")]
		[MergableProperty(false)]
		[o_oo_oOo__(4.0)]
		[DisplayName("自动滚动")]
		public bool Panel1IsAutoScroll
		{
			get
			{
				return this.o._0_O0..O_00oOOOo.oO0.().AutoScroll;
			}
			set
			{
				this.o._0_O0..O_00oOOOo.oO0.().AutoScroll = value;
			}
		}

		// Token: 0x17000FAE RID: 4014
		// (get) Token: 0x060044CF RID: 17615 RVA: 0x001C4218 File Offset: 0x001C2418
		// (set) Token: 0x060044D0 RID: 17616 RVA: 0x001C4220 File Offset: 0x001C2420
		[MergableProperty(false)]
		[o_oo_oOo__(5.0)]
		[DisplayName("默认隐藏")]
		[Category("外观(Panel1)")]
		[DefaultValue(false)]
		public bool Panel1Collapsed
		{
			get
			{
				return this.o_0oo._O_.;
			}
			set
			{
				this.o_0oo._O_. = value;
			}
		}

		// Token: 0x17000FAF RID: 4015
		// (get) Token: 0x060044D1 RID: 17617 RVA: 0x001C4229 File Offset: 0x001C2429
		// (set) Token: 0x060044D2 RID: 17618 RVA: 0x001C423B File Offset: 0x001C243B
		[MergableProperty(true)]
		[o_oo_oOo__(1.0)]
		[DisplayName("背景颜色")]
		[Category("外观(Panel2)")]
		public Color BackColorOfPanel2
		{
			get
			{
				return this.o._0_O0..O.0_O0_.().BackColor;
			}
			set
			{
				this.o._0_O0..O.0_O0_.().BackColor = value;
			}
		}

		// Token: 0x17000FB0 RID: 4016
		// (get) Token: 0x060044D3 RID: 17619 RVA: 0x001C424E File Offset: 0x001C244E
		// (set) Token: 0x060044D4 RID: 17620 RVA: 0x001C4260 File Offset: 0x001C2460
		[o_oo_oOo__(4.0)]
		[DefaultValue(false)]
		[DisplayName("自动滚动")]
		[Category("外观(Panel2)")]
		[MergableProperty(false)]
		public bool Panel2IsAutoScroll
		{
			get
			{
				return this.o._0_O0..O.0_O0_.().AutoScroll;
			}
			set
			{
				this.o._0_O0..O.0_O0_.().AutoScroll = value;
			}
		}

		// Token: 0x17000FB1 RID: 4017
		// (get) Token: 0x060044D5 RID: 17621 RVA: 0x001C4273 File Offset: 0x001C2473
		// (set) Token: 0x060044D6 RID: 17622 RVA: 0x001C427B File Offset: 0x001C247B
		[DisplayName("默认隐藏")]
		[Category("外观(Panel2)")]
		[o_oo_oOo__(5.0)]
		[MergableProperty(false)]
		[DefaultValue(false)]
		public bool Panel2Collapsed
		{
			get
			{
				return this.oO_O._.;
			}
			set
			{
				this.oO_O._. = value;
			}
		}

		// Token: 0x17000FB2 RID: 4018
		// (get) Token: 0x060044D7 RID: 17623 RVA: 0x001C4284 File Offset: 0x001C2484
		// (set) Token: 0x060044D8 RID: 17624 RVA: 0x001C4291 File Offset: 0x001C2491
		[Browsable(false)]
		[o_oo_oOo__(400.0)]
		public int SplitterDistance2
		{
			get
			{
				return this.o._0_O0..SplitterDistance;
			}
			set
			{
				this.o._0_O0. = value;
			}
		}

		// Token: 0x17000FB3 RID: 4019
		// (get) Token: 0x060044D9 RID: 17625 RVA: 0x001C429A File Offset: 0x001C249A
		// (set) Token: 0x060044DA RID: 17626 RVA: 0x001C42A7 File Offset: 0x001C24A7
		[DefaultValue(1)]
		[Browsable(false)]
		[o_oo_oOo__(400.0)]
		public FixedPanel FixedPanel2
		{
			get
			{
				return this.o._0_O0..FixedPanel;
			}
			set
			{
				this.o._0_O0. = value;
			}
		}

		// Token: 0x17000FB4 RID: 4020
		// (get) Token: 0x060044DB RID: 17627 RVA: 0x001C42B0 File Offset: 0x001C24B0
		// (set) Token: 0x060044DC RID: 17628 RVA: 0x001C42B8 File Offset: 0x001C24B8
		[Description("移动分割条之后执行")]
		[o_00__("0829")]
		[Category("事件")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[O0_O0O(true)]
		[o_oo_oOo__(0.1)]
		public EventString SplitterMoved
		{
			get
			{
				return this.o._0_O0.;
			}
			set
			{
				this.o._0_O0. = value;
			}
		}

		// Token: 0x04001BFB RID: 7163
		private OOo__0ooOOO <<EMPTY_NAME>>;

		// Token: 0x04001BFC RID: 7164
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04001BFD RID: 7165
		private bool <<EMPTY_NAME>>;

		// Token: 0x04001BFE RID: 7166
		private bool <<EMPTY_NAME>>;

		// Token: 0x04001BFF RID: 7167
		private bool <<EMPTY_NAME>>;

		// Token: 0x04001C00 RID: 7168
		internal int <<EMPTY_NAME>>;

		// Token: 0x04001C01 RID: 7169
		internal FixedPanel <<EMPTY_NAME>>;

		// Token: 0x04001C02 RID: 7170
		private string <<EMPTY_NAME>>;

		// Token: 0x04001C03 RID: 7171
		private string <<EMPTY_NAME>>;
	}
}
