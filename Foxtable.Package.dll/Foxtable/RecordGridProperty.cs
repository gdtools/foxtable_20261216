using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Design;
using System.Windows.Forms;

namespace Foxtable
{
	// Token: 0x020002B1 RID: 689
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class RecordGridProperty : PropertyBase
	{
		// Token: 0x0600247A RID: 9338 RVA: 0x000FB73B File Offset: 0x000F993B
		internal RecordGridProperty(ControlHolder A_0) : base(A_0)
		{
			this.Oo00_0Oo.O0_o. = true;
			this.O_o_oO__.O. = true;
			this.O.OoO. = false;
			this.Oo00_0Oo.O0_o. = (O_O_o)A_0.ChildControl;
		}

		// Token: 0x17000871 RID: 2161
		// (get) Token: 0x0600247B RID: 9339 RVA: 0x000FB76A File Offset: 0x000F996A
		// (set) Token: 0x0600247C RID: 9340 RVA: 0x000FB772 File Offset: 0x000F9972
		[TypeConverter(typeof(o_0_o0))]
		[o_oo_oOo__(2.0)]
		[DisplayName("绑定表")]
		[Category("基本")]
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

		// Token: 0x17000872 RID: 2162
		// (get) Token: 0x0600247D RID: 9341 RVA: 0x000FB787 File Offset: 0x000F9987
		// (set) Token: 0x0600247E RID: 9342 RVA: 0x000FB78F File Offset: 0x000F998F
		[o_oo_oOo__(2.01)]
		[DisplayName("显示列")]
		[Category("基本")]
		[Editor(typeof(O_0Ooo), typeof(UITypeEditor))]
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

		// Token: 0x17000873 RID: 2163
		// (get) Token: 0x0600247F RID: 9343 RVA: 0x000FB798 File Offset: 0x000F9998
		// (set) Token: 0x06002480 RID: 9344 RVA: 0x000FB7A0 File Offset: 0x000F99A0
		[Category("输出")]
		[o_oo_oOo__(10.0)]
		[DisplayName("允许打印")]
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

		// Token: 0x17000874 RID: 2164
		// (get) Token: 0x06002481 RID: 9345 RVA: 0x000FB7A9 File Offset: 0x000F99A9
		// (set) Token: 0x06002482 RID: 9346 RVA: 0x000FB7B1 File Offset: 0x000F99B1
		[DisplayName("另起一页")]
		[MergableProperty(true)]
		[Description("打印时是否从此控件开始另起一页。")]
		[o_oo_oOo__(10.1)]
		[DefaultValue(false)]
		[Category("输出")]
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

		// Token: 0x17000875 RID: 2165
		// (get) Token: 0x06002483 RID: 9347 RVA: 0x000FB7BA File Offset: 0x000F99BA
		// (set) Token: 0x06002484 RID: 9348 RVA: 0x000FB7C2 File Offset: 0x000F99C2
		[Category("杂项")]
		[o_oo_oOo__(2.0)]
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

		// Token: 0x17000876 RID: 2166
		// (get) Token: 0x06002485 RID: 9349 RVA: 0x000FB7CB File Offset: 0x000F99CB
		// (set) Token: 0x06002486 RID: 9350 RVA: 0x000FB7D8 File Offset: 0x000F99D8
		[DisplayName("Tab键顺序")]
		[MergableProperty(false)]
		[o_oo_oOo__(3.0)]
		[Description("确定用户按Tab键时，该控件获得焦点的顺序。")]
		[Category("杂项")]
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

		// Token: 0x17000877 RID: 2167
		// (get) Token: 0x06002487 RID: 9351 RVA: 0x000FB7E6 File Offset: 0x000F99E6
		// (set) Token: 0x06002488 RID: 9352 RVA: 0x000FB7F8 File Offset: 0x000F99F8
		[MergableProperty(true)]
		[o_oo_oOo__(3.0)]
		[DisplayName("字体")]
		[Category("外观")]
		[DefaultValue("宋体,9")]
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

		// Token: 0x17000878 RID: 2168
		// (get) Token: 0x06002489 RID: 9353 RVA: 0x000FB815 File Offset: 0x000F9A15
		// (set) Token: 0x0600248A RID: 9354 RVA: 0x000FB822 File Offset: 0x000F9A22
		[Category("位置")]
		[o_oo_oOo__(1.0)]
		[MergableProperty(true)]
		[DisplayName("左")]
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

		// Token: 0x17000879 RID: 2169
		// (get) Token: 0x0600248B RID: 9355 RVA: 0x000FB830 File Offset: 0x000F9A30
		// (set) Token: 0x0600248C RID: 9356 RVA: 0x000FB83D File Offset: 0x000F9A3D
		[MergableProperty(true)]
		[o_oo_oOo__(2.0)]
		[DisplayName("上")]
		[Category("位置")]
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

		// Token: 0x1700087A RID: 2170
		// (get) Token: 0x0600248D RID: 9357 RVA: 0x000FB84B File Offset: 0x000F9A4B
		// (set) Token: 0x0600248E RID: 9358 RVA: 0x000FB858 File Offset: 0x000F9A58
		[DisplayName("宽")]
		[o_oo_oOo__(3.0)]
		[MergableProperty(true)]
		[Category("位置")]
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

		// Token: 0x1700087B RID: 2171
		// (get) Token: 0x0600248F RID: 9359 RVA: 0x000FB873 File Offset: 0x000F9A73
		// (set) Token: 0x06002490 RID: 9360 RVA: 0x000FB880 File Offset: 0x000F9A80
		[o_oo_oOo__(4.0)]
		[MergableProperty(true)]
		[DisplayName("高")]
		[Category("位置")]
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

		// Token: 0x1700087C RID: 2172
		// (get) Token: 0x06002491 RID: 9361 RVA: 0x000FB89B File Offset: 0x000F9A9B
		// (set) Token: 0x06002492 RID: 9362 RVA: 0x000FB8A8 File Offset: 0x000F9AA8
		[Category("位置")]
		[o_oo_oOo__(5.0)]
		[DisplayName("锚定")]
		[MergableProperty(true)]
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

		// Token: 0x1700087D RID: 2173
		// (get) Token: 0x06002493 RID: 9363 RVA: 0x000FB8B6 File Offset: 0x000F9AB6
		// (set) Token: 0x06002494 RID: 9364 RVA: 0x000FB8C3 File Offset: 0x000F9AC3
		[o_oo_oOo__(5.1)]
		[Category("位置")]
		[DisplayName("停靠")]
		[Description("停靠到容器的指定边框。")]
		[MergableProperty(false)]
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

		// Token: 0x04000F0B RID: 3851
		private O_O_o <<EMPTY_NAME>>;

		// Token: 0x04000F0C RID: 3852
		private string <<EMPTY_NAME>>;

		// Token: 0x04000F0D RID: 3853
		private string <<EMPTY_NAME>>;

		// Token: 0x04000F0E RID: 3854
		private bool <<EMPTY_NAME>>;

		// Token: 0x04000F0F RID: 3855
		private bool <<EMPTY_NAME>>;

		// Token: 0x04000F10 RID: 3856
		private bool <<EMPTY_NAME>>;
	}
}
