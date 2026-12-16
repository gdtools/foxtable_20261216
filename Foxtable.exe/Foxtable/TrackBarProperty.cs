using System;
using System.ComponentModel;
using System.Drawing.Design;
using System.Windows.Forms;

namespace Foxtable
{
	// Token: 0x020002C5 RID: 709
	internal class TrackBarProperty : ControlPropertyBase
	{
		// Token: 0x060026E2 RID: 9954 RVA: 0x0011B783 File Offset: 0x00119983
		public TrackBarProperty(ControlHolder A_0) : base(A_0)
		{
			this.O00o0oo.OooO_O. = (TrackBar)A_0.ChildControl;
		}

		// Token: 0x17000897 RID: 2199
		// (get) Token: 0x060026E3 RID: 9955 RVA: 0x0011B79D File Offset: 0x0011999D
		// (set) Token: 0x060026E4 RID: 9956 RVA: 0x0011B7A5 File Offset: 0x001199A5
		[DefaultValue("")]
		[o_oo_oOo__(2.1)]
		[DisplayName("绑定到")]
		[Category("基本")]
		[Editor(typeof(O000OO0__), typeof(UITypeEditor))]
		[MergableProperty(true)]
		public string BindingField
		{
			get
			{
				return this.O00o0oo.OooO_O.;
			}
			set
			{
				this.O00o0oo.OooO_O. = value;
			}
		}

		// Token: 0x17000898 RID: 2200
		// (get) Token: 0x060026E5 RID: 9957 RVA: 0x0011B7AE File Offset: 0x001199AE
		// (set) Token: 0x060026E6 RID: 9958 RVA: 0x0011B7BB File Offset: 0x001199BB
		[Category("数据")]
		[o_oo_oOo__(2.0)]
		[DisplayName("最大值")]
		[MergableProperty(true)]
		public int Maximum
		{
			get
			{
				return this.O00o0oo.OooO_O..Maximum;
			}
			set
			{
				this.O00o0oo.OooO_O..Maximum = value;
			}
		}

		// Token: 0x17000899 RID: 2201
		// (get) Token: 0x060026E7 RID: 9959 RVA: 0x0011B7C9 File Offset: 0x001199C9
		// (set) Token: 0x060026E8 RID: 9960 RVA: 0x0011B7D6 File Offset: 0x001199D6
		[o_oo_oOo__(3.0)]
		[MergableProperty(true)]
		[Category("数据")]
		[DisplayName("最小值")]
		public int Minimum
		{
			get
			{
				return this.O00o0oo.OooO_O..Minimum;
			}
			set
			{
			}
		}

		// Token: 0x1700089A RID: 2202
		// (get) Token: 0x060026E9 RID: 9961 RVA: 0x0011B7D8 File Offset: 0x001199D8
		// (set) Token: 0x060026EA RID: 9962 RVA: 0x0011B7E5 File Offset: 0x001199E5
		[DisplayName("当前值")]
		[o_oo_oOo__(1.0)]
		[Category("数据")]
		[MergableProperty(true)]
		public int Value
		{
			get
			{
				return this.O00o0oo.OooO_O..Value;
			}
			set
			{
				this.O00o0oo.OooO_O..Value = value;
			}
		}

		// Token: 0x1700089B RID: 2203
		// (get) Token: 0x060026EB RID: 9963 RVA: 0x0011B7F3 File Offset: 0x001199F3
		// (set) Token: 0x060026EC RID: 9964 RVA: 0x0011B800 File Offset: 0x00119A00
		[DisplayName("步进(大)")]
		[o_oo_oOo__(4.0)]
		[Description("按下PageUp、PageDown时，滑块移动的位置数。")]
		[MergableProperty(true)]
		[Category("数据")]
		public int LargeChange
		{
			get
			{
				return this.O00o0oo.OooO_O..LargeChange;
			}
			set
			{
				this.O00o0oo.OooO_O..LargeChange = value;
			}
		}

		// Token: 0x1700089C RID: 2204
		// (get) Token: 0x060026ED RID: 9965 RVA: 0x0011B80E File Offset: 0x00119A0E
		// (set) Token: 0x060026EE RID: 9966 RVA: 0x0011B81B File Offset: 0x00119A1B
		[MergableProperty(true)]
		[o_oo_oOo__(5.0)]
		[Description("按下箭头键时，滑块移动的位置数。")]
		[DisplayName("步进(小)")]
		[Category("数据")]
		public int SmallChange
		{
			get
			{
				return this.O00o0oo.OooO_O..SmallChange;
			}
			set
			{
				this.O00o0oo.OooO_O..SmallChange = value;
			}
		}

		// Token: 0x1700089D RID: 2205
		// (get) Token: 0x060026EF RID: 9967 RVA: 0x0011B829 File Offset: 0x00119A29
		// (set) Token: 0x060026F0 RID: 9968 RVA: 0x0011B836 File Offset: 0x00119A36
		[Category("外观")]
		[DisplayName("刻度间隔")]
		[o_oo_oOo__(3.1)]
		[MergableProperty(true)]
		public int TickFrequency
		{
			get
			{
				return this.O00o0oo.OooO_O..TickFrequency;
			}
			set
			{
				this.O00o0oo.OooO_O..TickFrequency = value;
			}
		}

		// Token: 0x1700089E RID: 2206
		// (get) Token: 0x060026F1 RID: 9969 RVA: 0x0011B844 File Offset: 0x00119A44
		// (set) Token: 0x060026F2 RID: 9970 RVA: 0x0011B851 File Offset: 0x00119A51
		[DisplayName("刻度样式")]
		[Category("外观")]
		[o_oo_oOo__(3.2)]
		[MergableProperty(true)]
		public TickStyle TickStyle
		{
			get
			{
				return this.O00o0oo.OooO_O..TickStyle;
			}
			set
			{
				this.O00o0oo.OooO_O..TickStyle = value;
			}
		}

		// Token: 0x1700089F RID: 2207
		// (get) Token: 0x060026F3 RID: 9971 RVA: 0x0011B85F File Offset: 0x00119A5F
		// (set) Token: 0x060026F4 RID: 9972 RVA: 0x0011B86C File Offset: 0x00119A6C
		[MergableProperty(true)]
		[o_oo_oOo__(3.3)]
		[DisplayName("方向")]
		[Category("外观")]
		public Orientation Orientation
		{
			get
			{
				return this.O00o0oo.OooO_O..Orientation;
			}
			set
			{
				if (this.O00o0oo.OooO_O..Orientation != value)
				{
					if (this.O00o0oo.OooO_O..Orientation == Orientation.Horizontal)
					{
						int width = this.O00o0oo.OooO_O..Parent.Width;
						this.O00o0oo.OooO_O..Orientation = Orientation.Vertical;
						this.O00o0oo.OooO_O..Parent.Height = width;
						return;
					}
					int height = this.O00o0oo.OooO_O..Parent.Height;
					this.O00o0oo.OooO_O..Orientation = Orientation.Horizontal;
					this.O00o0oo.OooO_O..Parent.Width = height;
				}
			}
		}

		// Token: 0x170008A0 RID: 2208
		// (get) Token: 0x060026F5 RID: 9973 RVA: 0x0011B8F1 File Offset: 0x00119AF1
		// (set) Token: 0x060026F6 RID: 9974 RVA: 0x0011B8F9 File Offset: 0x00119AF9
		[Category("事件")]
		[Description("移动滑块后执行。")]
		[O0_O0O(true)]
		[o_oo_oOo__(0.1)]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		public EventString Scroll
		{
			get
			{
				return this.O00o0oo.OooO_O.;
			}
			set
			{
				this.O00o0oo.OooO_O. = value;
			}
		}

		// Token: 0x04000FFF RID: 4095
		private TrackBar <<EMPTY_NAME>>;

		// Token: 0x04001000 RID: 4096
		private string <<EMPTY_NAME>>;

		// Token: 0x04001001 RID: 4097
		private EventString <<EMPTY_NAME>>;
	}
}
