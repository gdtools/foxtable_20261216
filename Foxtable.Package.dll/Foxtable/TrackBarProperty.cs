using System;
using System.ComponentModel;
using System.Drawing.Design;
using System.Windows.Forms;

namespace Foxtable
{
	// Token: 0x020002B5 RID: 693
	internal class TrackBarProperty : ControlPropertyBase
	{
		// Token: 0x060024BE RID: 9406 RVA: 0x000FBBF3 File Offset: 0x000F9DF3
		public TrackBarProperty(ControlHolder A_0) : base(A_0)
		{
			this.O00o0oo.OooO_O. = (TrackBar)A_0.ChildControl;
		}

		// Token: 0x17000892 RID: 2194
		// (get) Token: 0x060024BF RID: 9407 RVA: 0x000FBC0D File Offset: 0x000F9E0D
		// (set) Token: 0x060024C0 RID: 9408 RVA: 0x000FBC15 File Offset: 0x000F9E15
		[Editor(typeof(O000OO0__), typeof(UITypeEditor))]
		[o_oo_oOo__(2.1)]
		[Category("基本")]
		[MergableProperty(true)]
		[DisplayName("绑定到")]
		[DefaultValue("")]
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

		// Token: 0x17000893 RID: 2195
		// (get) Token: 0x060024C1 RID: 9409 RVA: 0x000FBC1E File Offset: 0x000F9E1E
		// (set) Token: 0x060024C2 RID: 9410 RVA: 0x000FBC2B File Offset: 0x000F9E2B
		[DisplayName("最大值")]
		[o_oo_oOo__(2.0)]
		[Category("数据")]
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

		// Token: 0x17000894 RID: 2196
		// (get) Token: 0x060024C3 RID: 9411 RVA: 0x000FBC39 File Offset: 0x000F9E39
		// (set) Token: 0x060024C4 RID: 9412 RVA: 0x000FBC46 File Offset: 0x000F9E46
		[o_oo_oOo__(3.0)]
		[MergableProperty(true)]
		[DisplayName("最小值")]
		[Category("数据")]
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

		// Token: 0x17000895 RID: 2197
		// (get) Token: 0x060024C5 RID: 9413 RVA: 0x000FBC48 File Offset: 0x000F9E48
		// (set) Token: 0x060024C6 RID: 9414 RVA: 0x000FBC55 File Offset: 0x000F9E55
		[Category("数据")]
		[MergableProperty(true)]
		[o_oo_oOo__(1.0)]
		[DisplayName("当前值")]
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

		// Token: 0x17000896 RID: 2198
		// (get) Token: 0x060024C7 RID: 9415 RVA: 0x000FBC63 File Offset: 0x000F9E63
		// (set) Token: 0x060024C8 RID: 9416 RVA: 0x000FBC70 File Offset: 0x000F9E70
		[o_oo_oOo__(4.0)]
		[Description("按下PageUp、PageDown时，滑块移动的位置数。")]
		[MergableProperty(true)]
		[DisplayName("步进(大)")]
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

		// Token: 0x17000897 RID: 2199
		// (get) Token: 0x060024C9 RID: 9417 RVA: 0x000FBC7E File Offset: 0x000F9E7E
		// (set) Token: 0x060024CA RID: 9418 RVA: 0x000FBC8B File Offset: 0x000F9E8B
		[Category("数据")]
		[o_oo_oOo__(5.0)]
		[DisplayName("步进(小)")]
		[Description("按下箭头键时，滑块移动的位置数。")]
		[MergableProperty(true)]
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

		// Token: 0x17000898 RID: 2200
		// (get) Token: 0x060024CB RID: 9419 RVA: 0x000FBC99 File Offset: 0x000F9E99
		// (set) Token: 0x060024CC RID: 9420 RVA: 0x000FBCA6 File Offset: 0x000F9EA6
		[o_oo_oOo__(3.1)]
		[MergableProperty(true)]
		[Category("外观")]
		[DisplayName("刻度间隔")]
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

		// Token: 0x17000899 RID: 2201
		// (get) Token: 0x060024CD RID: 9421 RVA: 0x000FBCB4 File Offset: 0x000F9EB4
		// (set) Token: 0x060024CE RID: 9422 RVA: 0x000FBCC1 File Offset: 0x000F9EC1
		[DisplayName("刻度样式")]
		[o_oo_oOo__(3.2)]
		[Category("外观")]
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

		// Token: 0x1700089A RID: 2202
		// (get) Token: 0x060024CF RID: 9423 RVA: 0x000FBCCF File Offset: 0x000F9ECF
		// (set) Token: 0x060024D0 RID: 9424 RVA: 0x000FBCDC File Offset: 0x000F9EDC
		[o_oo_oOo__(3.3)]
		[DisplayName("方向")]
		[MergableProperty(true)]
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

		// Token: 0x1700089B RID: 2203
		// (get) Token: 0x060024D1 RID: 9425 RVA: 0x000FBD61 File Offset: 0x000F9F61
		// (set) Token: 0x060024D2 RID: 9426 RVA: 0x000FBD69 File Offset: 0x000F9F69
		[o_oo_oOo__(0.1)]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[Category("事件")]
		[O0_O0O(true)]
		[Description("移动滑块后执行。")]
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

		// Token: 0x04000F1A RID: 3866
		private TrackBar <<EMPTY_NAME>>;

		// Token: 0x04000F1B RID: 3867
		private string <<EMPTY_NAME>>;

		// Token: 0x04000F1C RID: 3868
		private EventString <<EMPTY_NAME>>;
	}
}
