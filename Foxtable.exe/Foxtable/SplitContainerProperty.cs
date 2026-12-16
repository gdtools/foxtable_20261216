using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Design;
using System.Windows.Forms;

namespace Foxtable
{
	// Token: 0x02000423 RID: 1059
	internal class SplitContainerProperty : ControlPropertyBase
	{
		// Token: 0x0600476B RID: 18283 RVA: 0x001F3DC8 File Offset: 0x001F1FC8
		public SplitContainerProperty(ControlHolder A_0) : base(A_0)
		{
			this.o._0_O0. = FixedPanel.Panel1;
			this.o._0_O0. = (OOo__0ooOOO)A_0.ChildControl;
		}

		// Token: 0x17000FAA RID: 4010
		// (get) Token: 0x0600476C RID: 18284 RVA: 0x001F3DE9 File Offset: 0x001F1FE9
		// (set) Token: 0x0600476D RID: 18285 RVA: 0x001F3DF6 File Offset: 0x001F1FF6
		[MergableProperty(false)]
		[o_oo_oOo__(5.1)]
		[DisplayName("停靠")]
		[Category("位置")]
		[Description("停靠到容器的指定边框。")]
		[DefaultValue(0)]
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

		// Token: 0x17000FAB RID: 4011
		// (get) Token: 0x0600476E RID: 18286 RVA: 0x001F3E04 File Offset: 0x001F2004
		// (set) Token: 0x0600476F RID: 18287 RVA: 0x001F3E11 File Offset: 0x001F2011
		[Description("指示水平分割还是垂直分割")]
		[o_oo_oOo__(3.2)]
		[Category("基本")]
		[DefaultValue(1)]
		[DisplayName("方向")]
		[MergableProperty(true)]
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

		// Token: 0x17000FAC RID: 4012
		// (get) Token: 0x06004770 RID: 18288 RVA: 0x001F3E1F File Offset: 0x001F201F
		// (set) Token: 0x06004771 RID: 18289 RVA: 0x001F3E31 File Offset: 0x001F2031
		[TypeConverter(typeof(oO_O_o))]
		[o_oo_oOo__(0.0)]
		[Category("外观")]
		[DefaultValue("(none)")]
		[DisplayName("样式")]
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

		// Token: 0x17000FAD RID: 4013
		// (get) Token: 0x06004772 RID: 18290 RVA: 0x001F3E4D File Offset: 0x001F204D
		// (set) Token: 0x06004773 RID: 18291 RVA: 0x001F3E5A File Offset: 0x001F205A
		[DisplayName("边框")]
		[Category("外观")]
		[DefaultValue(0)]
		[o_oo_oOo__(3.1)]
		[MergableProperty(true)]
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

		// Token: 0x17000FAE RID: 4014
		// (get) Token: 0x06004774 RID: 18292 RVA: 0x001F3E73 File Offset: 0x001F2073
		// (set) Token: 0x06004775 RID: 18293 RVA: 0x001F3E80 File Offset: 0x001F2080
		[DefaultValue(4)]
		[DisplayName("分割条宽度")]
		[Category("外观")]
		[o_oo_oOo__(3.4)]
		[MergableProperty(true)]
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

		// Token: 0x17000FAF RID: 4015
		// (get) Token: 0x06004776 RID: 18294 RVA: 0x001F3E8E File Offset: 0x001F208E
		// (set) Token: 0x06004777 RID: 18295 RVA: 0x001F3E96 File Offset: 0x001F2096
		[DefaultValue(false)]
		[o_oo_oOo__(3.5)]
		[DisplayName("固定分割条")]
		[Description("是否禁止移动分割条。")]
		[Category("外观")]
		[MergableProperty(true)]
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

		// Token: 0x17000FB0 RID: 4016
		// (get) Token: 0x06004778 RID: 18296 RVA: 0x001F3E9F File Offset: 0x001F209F
		// (set) Token: 0x06004779 RID: 18297 RVA: 0x001F3EAC File Offset: 0x001F20AC
		[DisplayName("固定分区")]
		[Description("固定其中一个分区的大小，使得其大小不随分区面板大小的调整而调整。")]
		[Category("外观")]
		[o_oo_oOo__(3.6)]
		[DefaultValue(1)]
		[MergableProperty(true)]
		[ooOO_0o__oO(true)]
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

		// Token: 0x17000FB1 RID: 4017
		// (get) Token: 0x0600477A RID: 18298 RVA: 0x001F3EBA File Offset: 0x001F20BA
		// (set) Token: 0x0600477B RID: 18299 RVA: 0x001F3ECC File Offset: 0x001F20CC
		[MergableProperty(true)]
		[o_oo_oOo__(1.0)]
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

		// Token: 0x17000FB2 RID: 4018
		// (get) Token: 0x0600477C RID: 18300 RVA: 0x001F3EDF File Offset: 0x001F20DF
		// (set) Token: 0x0600477D RID: 18301 RVA: 0x001F3EF1 File Offset: 0x001F20F1
		[o_oo_oOo__(4.0)]
		[DisplayName("自动滚动")]
		[DefaultValue(false)]
		[Category("外观(Panel1)")]
		[MergableProperty(false)]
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

		// Token: 0x17000FB3 RID: 4019
		// (get) Token: 0x0600477E RID: 18302 RVA: 0x001F3F04 File Offset: 0x001F2104
		// (set) Token: 0x0600477F RID: 18303 RVA: 0x001F3F0C File Offset: 0x001F210C
		[DefaultValue(false)]
		[DisplayName("默认隐藏")]
		[o_oo_oOo__(5.0)]
		[Category("外观(Panel1)")]
		[MergableProperty(false)]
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

		// Token: 0x17000FB4 RID: 4020
		// (get) Token: 0x06004780 RID: 18304 RVA: 0x001F3F15 File Offset: 0x001F2115
		// (set) Token: 0x06004781 RID: 18305 RVA: 0x001F3F27 File Offset: 0x001F2127
		[MergableProperty(true)]
		[DisplayName("背景颜色")]
		[Category("外观(Panel2)")]
		[o_oo_oOo__(1.0)]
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

		// Token: 0x17000FB5 RID: 4021
		// (get) Token: 0x06004782 RID: 18306 RVA: 0x001F3F3A File Offset: 0x001F213A
		// (set) Token: 0x06004783 RID: 18307 RVA: 0x001F3F4C File Offset: 0x001F214C
		[DefaultValue(false)]
		[o_oo_oOo__(4.0)]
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

		// Token: 0x17000FB6 RID: 4022
		// (get) Token: 0x06004784 RID: 18308 RVA: 0x001F3F5F File Offset: 0x001F215F
		// (set) Token: 0x06004785 RID: 18309 RVA: 0x001F3F67 File Offset: 0x001F2167
		[Category("外观(Panel2)")]
		[MergableProperty(false)]
		[DefaultValue(false)]
		[o_oo_oOo__(5.0)]
		[DisplayName("默认隐藏")]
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

		// Token: 0x17000FB7 RID: 4023
		// (get) Token: 0x06004786 RID: 18310 RVA: 0x001F3F70 File Offset: 0x001F2170
		// (set) Token: 0x06004787 RID: 18311 RVA: 0x001F3F7D File Offset: 0x001F217D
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

		// Token: 0x17000FB8 RID: 4024
		// (get) Token: 0x06004788 RID: 18312 RVA: 0x001F3F86 File Offset: 0x001F2186
		// (set) Token: 0x06004789 RID: 18313 RVA: 0x001F3F93 File Offset: 0x001F2193
		[o_oo_oOo__(400.0)]
		[Browsable(false)]
		[DefaultValue(1)]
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

		// Token: 0x17000FB9 RID: 4025
		// (get) Token: 0x0600478A RID: 18314 RVA: 0x001F3F9C File Offset: 0x001F219C
		// (set) Token: 0x0600478B RID: 18315 RVA: 0x001F3FA4 File Offset: 0x001F21A4
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[o_00__("0829")]
		[Description("移动分割条之后执行")]
		[o_oo_oOo__(0.1)]
		[Category("事件")]
		[O0_O0O(true)]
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

		// Token: 0x04001CD0 RID: 7376
		private OOo__0ooOOO <<EMPTY_NAME>>;

		// Token: 0x04001CD1 RID: 7377
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04001CD2 RID: 7378
		private bool <<EMPTY_NAME>>;

		// Token: 0x04001CD3 RID: 7379
		private bool <<EMPTY_NAME>>;

		// Token: 0x04001CD4 RID: 7380
		private bool <<EMPTY_NAME>>;

		// Token: 0x04001CD5 RID: 7381
		internal int <<EMPTY_NAME>>;

		// Token: 0x04001CD6 RID: 7382
		internal FixedPanel <<EMPTY_NAME>>;

		// Token: 0x04001CD7 RID: 7383
		private string <<EMPTY_NAME>>;

		// Token: 0x04001CD8 RID: 7384
		private string <<EMPTY_NAME>>;
	}
}
