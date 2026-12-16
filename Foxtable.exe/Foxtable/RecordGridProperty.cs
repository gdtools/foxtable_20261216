using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Design;
using System.Windows.Forms;

namespace Foxtable
{
	// Token: 0x020002C1 RID: 705
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class RecordGridProperty : PropertyBase
	{
		// Token: 0x0600269E RID: 9886 RVA: 0x0011B2CB File Offset: 0x001194CB
		internal RecordGridProperty(ControlHolder A_0) : base(A_0)
		{
			this.Oo00_0Oo.O0_o. = true;
			this.O_o_oO__.O. = true;
			this.O.OoO. = false;
			this.Oo00_0Oo.O0_o. = (O_O_o)A_0.ChildControl;
		}

		// Token: 0x17000876 RID: 2166
		// (get) Token: 0x0600269F RID: 9887 RVA: 0x0011B2FA File Offset: 0x001194FA
		// (set) Token: 0x060026A0 RID: 9888 RVA: 0x0011B302 File Offset: 0x00119502
		[Category("基本")]
		[DisplayName("绑定表")]
		[o_oo_oOo__(2.0)]
		[TypeConverter(typeof(o_0_o0))]
		public string TableName
		{
			get
			{
				return this.Oo00_0Oo.O0_o.;
			}
			set
			{
				this.Oo00_0Oo.O0_o. = value;
				this.Oo00_0Oo.O0_o..o0.0o000o.(value);
			}
		}

		// Token: 0x17000877 RID: 2167
		// (get) Token: 0x060026A1 RID: 9889 RVA: 0x0011B317 File Offset: 0x00119517
		// (set) Token: 0x060026A2 RID: 9890 RVA: 0x0011B31F File Offset: 0x0011951F
		[Category("基本")]
		[Editor(typeof(O_0Ooo), typeof(UITypeEditor))]
		[o_oo_oOo__(2.01)]
		[DisplayName("显示列")]
		public string Columns
		{
			get
			{
				return this.O_o_oO__.O.;
			}
			set
			{
				this.O_o_oO__.O. = value;
			}
		}

		// Token: 0x17000878 RID: 2168
		// (get) Token: 0x060026A3 RID: 9891 RVA: 0x0011B328 File Offset: 0x00119528
		// (set) Token: 0x060026A4 RID: 9892 RVA: 0x0011B330 File Offset: 0x00119530
		[DisplayName("允许打印")]
		[Category("输出")]
		[o_oo_oOo__(10.0)]
		[DefaultValue(true)]
		[MergableProperty(true)]
		[Description("打印窗口时是否打印此控件。")]
		public bool Printable
		{
			get
			{
				return this.O_o_oO__.O.;
			}
			set
			{
				this.O_o_oO__.O. = value;
			}
		}

		// Token: 0x17000879 RID: 2169
		// (get) Token: 0x060026A5 RID: 9893 RVA: 0x0011B339 File Offset: 0x00119539
		// (set) Token: 0x060026A6 RID: 9894 RVA: 0x0011B341 File Offset: 0x00119541
		[MergableProperty(true)]
		[Category("输出")]
		[Description("打印时是否从此控件开始另起一页。")]
		[o_oo_oOo__(10.1)]
		[DisplayName("另起一页")]
		[DefaultValue(false)]
		public bool NewPage
		{
			get
			{
				return this.O.OoO.;
			}
			set
			{
				this.O.OoO. = value;
			}
		}

		// Token: 0x1700087A RID: 2170
		// (get) Token: 0x060026A7 RID: 9895 RVA: 0x0011B34A File Offset: 0x0011954A
		// (set) Token: 0x060026A8 RID: 9896 RVA: 0x0011B352 File Offset: 0x00119552
		[o_oo_oOo__(2.0)]
		[Category("杂项")]
		[DisplayName("可见")]
		[DefaultValue(true)]
		[MergableProperty(true)]
		public bool Visible
		{
			get
			{
				return this.Oo00_0Oo.O0_o.;
			}
			set
			{
				this.Oo00_0Oo.O0_o. = value;
			}
		}

		// Token: 0x1700087B RID: 2171
		// (get) Token: 0x060026A9 RID: 9897 RVA: 0x0011B35B File Offset: 0x0011955B
		// (set) Token: 0x060026AA RID: 9898 RVA: 0x0011B368 File Offset: 0x00119568
		[o_oo_oOo__(3.0)]
		[Category("杂项")]
		[DisplayName("Tab键顺序")]
		[MergableProperty(false)]
		[Description("确定用户按Tab键时，该控件获得焦点的顺序。")]
		public int TabIndex
		{
			get
			{
				return this.o0_oOo_._0O..TabIndex;
			}
			set
			{
				this.o0_oOo_._0O..TabIndex = value;
			}
		}

		// Token: 0x1700087C RID: 2172
		// (get) Token: 0x060026AB RID: 9899 RVA: 0x0011B376 File Offset: 0x00119576
		// (set) Token: 0x060026AC RID: 9900 RVA: 0x0011B388 File Offset: 0x00119588
		[MergableProperty(true)]
		[DefaultValue("宋体,9")]
		[DisplayName("字体")]
		[o_oo_oOo__(3.0)]
		[Category("外观")]
		public virtual Font Font
		{
			get
			{
				return this.o0_oOo_._0O..ChildControl.Font;
			}
			set
			{
				this.o0_oOo_._0O..ChildControl.Font = (Font)value.Clone();
			}
		}

		// Token: 0x1700087D RID: 2173
		// (get) Token: 0x060026AD RID: 9901 RVA: 0x0011B3A5 File Offset: 0x001195A5
		// (set) Token: 0x060026AE RID: 9902 RVA: 0x0011B3B2 File Offset: 0x001195B2
		[o_oo_oOo__(1.0)]
		[DisplayName("左")]
		[Category("位置")]
		[MergableProperty(true)]
		public int Left
		{
			get
			{
				return this.o0_oOo_._0O..Left;
			}
			set
			{
				this.o0_oOo_._0O..Left = value;
			}
		}

		// Token: 0x1700087E RID: 2174
		// (get) Token: 0x060026AF RID: 9903 RVA: 0x0011B3C0 File Offset: 0x001195C0
		// (set) Token: 0x060026B0 RID: 9904 RVA: 0x0011B3CD File Offset: 0x001195CD
		[Category("位置")]
		[o_oo_oOo__(2.0)]
		[DisplayName("上")]
		[MergableProperty(true)]
		public int Top
		{
			get
			{
				return this.o0_oOo_._0O..Top;
			}
			set
			{
				this.o0_oOo_._0O..Top = value;
			}
		}

		// Token: 0x1700087F RID: 2175
		// (get) Token: 0x060026B1 RID: 9905 RVA: 0x0011B3DB File Offset: 0x001195DB
		// (set) Token: 0x060026B2 RID: 9906 RVA: 0x0011B3E8 File Offset: 0x001195E8
		[o_oo_oOo__(3.0)]
		[MergableProperty(true)]
		[Category("位置")]
		[DisplayName("宽")]
		public int Width
		{
			get
			{
				return this.o0_oOo_._0O..Width;
			}
			set
			{
				if (!this.o0_oOo_._0O..IsFixedWidth)
				{
					this.o0_oOo_._0O..Width = value;
				}
			}
		}

		// Token: 0x17000880 RID: 2176
		// (get) Token: 0x060026B3 RID: 9907 RVA: 0x0011B403 File Offset: 0x00119603
		// (set) Token: 0x060026B4 RID: 9908 RVA: 0x0011B410 File Offset: 0x00119610
		[o_oo_oOo__(4.0)]
		[DisplayName("高")]
		[Category("位置")]
		[MergableProperty(true)]
		public int Height
		{
			get
			{
				return this.o0_oOo_._0O..Height;
			}
			set
			{
				if (!this.o0_oOo_._0O..IsFixedHeight)
				{
					this.o0_oOo_._0O..Height = value;
				}
			}
		}

		// Token: 0x17000881 RID: 2177
		// (get) Token: 0x060026B5 RID: 9909 RVA: 0x0011B42B File Offset: 0x0011962B
		// (set) Token: 0x060026B6 RID: 9910 RVA: 0x0011B438 File Offset: 0x00119638
		[o_oo_oOo__(5.0)]
		[Category("位置")]
		[MergableProperty(true)]
		[DisplayName("锚定")]
		[Description("在调整容器大小时，使控件的指定边缘和容器边缘的距离保持不变。")]
		public AnchorStyles Anchor
		{
			get
			{
				return this.o0_oOo_._0O..Anchor;
			}
			set
			{
				this.o0_oOo_._0O..Anchor = value;
			}
		}

		// Token: 0x17000882 RID: 2178
		// (get) Token: 0x060026B7 RID: 9911 RVA: 0x0011B446 File Offset: 0x00119646
		// (set) Token: 0x060026B8 RID: 9912 RVA: 0x0011B453 File Offset: 0x00119653
		[MergableProperty(false)]
		[DisplayName("停靠")]
		[Category("位置")]
		[Description("停靠到容器的指定边框。")]
		[o_oo_oOo__(5.1)]
		public DockStyle Dock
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

		// Token: 0x04000FF0 RID: 4080
		private O_O_o <<EMPTY_NAME>>;

		// Token: 0x04000FF1 RID: 4081
		private string <<EMPTY_NAME>>;

		// Token: 0x04000FF2 RID: 4082
		private string <<EMPTY_NAME>>;

		// Token: 0x04000FF3 RID: 4083
		private bool <<EMPTY_NAME>>;

		// Token: 0x04000FF4 RID: 4084
		private bool <<EMPTY_NAME>>;

		// Token: 0x04000FF5 RID: 4085
		private bool <<EMPTY_NAME>>;
	}
}
