using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Design;
using System.Windows.Forms;
using C1.Win.C1Input;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x020003F9 RID: 1017
	internal class ButtonProperty : ControlPropertyBase
	{
		// Token: 0x0600418F RID: 16783 RVA: 0x001C0DA5 File Offset: 0x001BEFA5
		public ButtonProperty(ControlHolder A_0) : base(A_0)
		{
			this.O_.__. = (C1Button)A_0.ChildControl;
		}

		// Token: 0x17000E1B RID: 3611
		// (get) Token: 0x06004190 RID: 16784 RVA: 0x001C0DBF File Offset: 0x001BEFBF
		// (set) Token: 0x06004191 RID: 16785 RVA: 0x001C0DD4 File Offset: 0x001BEFD4
		[o_oo_oOo__(0.0)]
		[Category("外观")]
		[DefaultValue("(default)")]
		[TypeConverter(typeof(oO_O_o))]
		[DisplayName("样式")]
		public string Theme
		{
			get
			{
				return Main.O0.oOO00..o0_O._oO00_0O.(this.O_.__.);
			}
			set
			{
				Main.O0.oOO00..O_00_ooO_o_.O.(value, new object[]
				{
					this.O_.__.
				});
				if (Operators.CompareString(value, "(none)", true) == 0)
				{
					if (this.O_.__..FlatStyle != FlatStyle.Flat)
					{
						this.O_.__..FlatStyle = FlatStyle.Flat;
						return;
					}
				}
				else if (this.FlatStyle != FlatStyle.Standard)
				{
					this.O_.__..FlatStyle = FlatStyle.Standard;
				}
			}
		}

		// Token: 0x17000E1C RID: 3612
		// (get) Token: 0x06004192 RID: 16786 RVA: 0x001C0E38 File Offset: 0x001BF038
		// (set) Token: 0x06004193 RID: 16787 RVA: 0x001C0E45 File Offset: 0x001BF045
		[Category("基本")]
		[DisplayName("标题")]
		[o_oo_oOo__(2.0)]
		[MergableProperty(true)]
		public virtual string Text
		{
			get
			{
				return this.O_.__..Text;
			}
			set
			{
				this.O_.__..Text = value;
			}
		}

		// Token: 0x17000E1D RID: 3613
		// (get) Token: 0x06004194 RID: 16788 RVA: 0x001C0E53 File Offset: 0x001BF053
		// (set) Token: 0x06004195 RID: 16789 RVA: 0x001C0E5B File Offset: 0x001BF05B
		[Browsable(false)]
		public new EventString DoubleClick
		{
			get
			{
				return base.DoubleClick;
			}
			set
			{
				base.DoubleClick = value;
			}
		}

		// Token: 0x17000E1E RID: 3614
		// (get) Token: 0x06004196 RID: 16790 RVA: 0x001C0E64 File Offset: 0x001BF064
		// (set) Token: 0x06004197 RID: 16791 RVA: 0x001C0E6C File Offset: 0x001BF06C
		[Editor(typeof(O0OOOOoo_O), typeof(UITypeEditor))]
		[MergableProperty(true)]
		[Category("外观")]
		[o_oo_oOo__(3.2)]
		[DisplayName("图标")]
		public string ImageFile
		{
			get
			{
				return this.O_.__.;
			}
			set
			{
				if (Operators.CompareString(this.O_.__., "", true) == 0 & Operators.CompareString(value, "", true) > 0)
				{
					this.ImageAlign = ContentAlignment.MiddleLeft;
				}
				this.O_.__. = value;
				this.O_.__..Image = OO_00oOO.GetImage(this.O_.__.);
			}
		}

		// Token: 0x17000E1F RID: 3615
		// (get) Token: 0x06004198 RID: 16792 RVA: 0x001C0EC4 File Offset: 0x001BF0C4
		// (set) Token: 0x06004199 RID: 16793 RVA: 0x001C0ED1 File Offset: 0x001BF0D1
		[Category("外观")]
		[o_oo_oOo__(3.21)]
		[DisplayName("文本位置")]
		[MergableProperty(true)]
		[DefaultValue(32)]
		public ContentAlignment TextAlign
		{
			get
			{
				return this.O_.__..TextAlign;
			}
			set
			{
				this.O_.__..TextAlign = value;
			}
		}

		// Token: 0x17000E20 RID: 3616
		// (get) Token: 0x0600419A RID: 16794 RVA: 0x001C0EDF File Offset: 0x001BF0DF
		// (set) Token: 0x0600419B RID: 16795 RVA: 0x001C0EEC File Offset: 0x001BF0EC
		[DefaultValue(16)]
		[o_oo_oOo__(3.3)]
		[DisplayName("图标位置")]
		[Category("外观")]
		[MergableProperty(true)]
		public ContentAlignment ImageAlign
		{
			get
			{
				return this.O_.__..ImageAlign;
			}
			set
			{
				this.O_.__..ImageAlign = value;
			}
		}

		// Token: 0x17000E21 RID: 3617
		// (get) Token: 0x0600419C RID: 16796 RVA: 0x001C0EFA File Offset: 0x001BF0FA
		// (set) Token: 0x0600419D RID: 16797 RVA: 0x001C0F07 File Offset: 0x001BF107
		[Description("设置文本和图标的相对位置。")]
		[Category("外观")]
		[o_oo_oOo__(3.4)]
		[DisplayName("相对位置")]
		[MergableProperty(true)]
		[DefaultValue(0)]
		public TextImageRelation TextImageRelation
		{
			get
			{
				return this.O_.__..TextImageRelation;
			}
			set
			{
				this.O_.__..TextImageRelation = value;
			}
		}

		// Token: 0x17000E22 RID: 3618
		// (get) Token: 0x0600419E RID: 16798 RVA: 0x001C0F18 File Offset: 0x001BF118
		// (set) Token: 0x0600419F RID: 16799 RVA: 0x001C0F26 File Offset: 0x001BF126
		[ooOO_0o__oO(false)]
		[Browsable(false)]
		public VisualStyle VisualStyle
		{
			get
			{
				VisualStyle result;
				return result;
			}
			set
			{
			}
		}

		// Token: 0x17000E23 RID: 3619
		// (get) Token: 0x060041A0 RID: 16800 RVA: 0x001C0F28 File Offset: 0x001BF128
		// (set) Token: 0x060041A1 RID: 16801 RVA: 0x001C0F35 File Offset: 0x001BF135
		[Browsable(false)]
		[ooOO_0o__oO(true)]
		public FlatStyle FlatStyle
		{
			get
			{
				return this.O_.__..FlatStyle;
			}
			set
			{
			}
		}

		// Token: 0x17000E24 RID: 3620
		// (get) Token: 0x060041A2 RID: 16802 RVA: 0x001C0F37 File Offset: 0x001BF137
		// (set) Token: 0x060041A3 RID: 16803 RVA: 0x001C0F44 File Offset: 0x001BF144
		[o_oo_oOo__(1.0)]
		[Category("外观")]
		[MergableProperty(true)]
		[DisplayName("背景颜色")]
		public override Color BackColor
		{
			get
			{
				return this.O_.__..BackColor;
			}
			set
			{
				this.O_.__..BackColor = value;
			}
		}

		// Token: 0x17000E25 RID: 3621
		// (get) Token: 0x060041A4 RID: 16804 RVA: 0x001C0F52 File Offset: 0x001BF152
		// (set) Token: 0x060041A5 RID: 16805 RVA: 0x001C0F5F File Offset: 0x001BF15F
		[Category("外观")]
		[MergableProperty(true)]
		[DisplayName("字体颜色")]
		[o_oo_oOo__(2.1)]
		public override Color ForeColor
		{
			get
			{
				return this.O_.__..ForeColor;
			}
			set
			{
				this.O_.__..ForeColor = value;
			}
		}

		// Token: 0x17000E26 RID: 3622
		// (get) Token: 0x060041A6 RID: 16806 RVA: 0x001C0F6D File Offset: 0x001BF16D
		// (set) Token: 0x060041A7 RID: 16807 RVA: 0x001C0F7F File Offset: 0x001BF17F
		[DisplayName("边框颜色")]
		[Category("外观")]
		[DefaultValue(0)]
		[o_oo_oOo__(0.2)]
		[MergableProperty(true)]
		public Color BorderColor
		{
			get
			{
				return this.O_.__..FlatAppearance.BorderColor;
			}
			set
			{
				this.O_.__..FlatAppearance.BorderColor = value;
			}
		}

		// Token: 0x17000E27 RID: 3623
		// (get) Token: 0x060041A8 RID: 16808 RVA: 0x001C0F92 File Offset: 0x001BF192
		// (set) Token: 0x060041A9 RID: 16809 RVA: 0x001C0FA4 File Offset: 0x001BF1A4
		[o_oo_oOo__(0.3)]
		[Category("外观")]
		[MergableProperty(true)]
		[DefaultValue(1)]
		[DisplayName("边框厚度")]
		public int BorderSize
		{
			get
			{
				return this.O_.__..FlatAppearance.BorderSize;
			}
			set
			{
				this.O_.__..FlatAppearance.BorderSize = value;
			}
		}

		// Token: 0x17000E28 RID: 3624
		// (get) Token: 0x060041AA RID: 16810 RVA: 0x001C0FB7 File Offset: 0x001BF1B7
		// (set) Token: 0x060041AB RID: 16811 RVA: 0x001C0FC9 File Offset: 0x001BF1C9
		[Category("外观")]
		[o_oo_oOo__(0.4)]
		[DisplayName("鼠标按下时的背景颜色")]
		[DefaultValue(0)]
		[MergableProperty(true)]
		public Color MouseDownBackColor
		{
			get
			{
				return this.O_.__..FlatAppearance.MouseDownBackColor;
			}
			set
			{
				this.O_.__..FlatAppearance.MouseDownBackColor = value;
			}
		}

		// Token: 0x17000E29 RID: 3625
		// (get) Token: 0x060041AC RID: 16812 RVA: 0x001C0FDC File Offset: 0x001BF1DC
		// (set) Token: 0x060041AD RID: 16813 RVA: 0x001C0FEE File Offset: 0x001BF1EE
		[o_oo_oOo__(0.5)]
		[DisplayName("鼠标经过时的背景颜色")]
		[Category("外观")]
		[MergableProperty(true)]
		[DefaultValue(0)]
		public Color MouseOverBackColor
		{
			get
			{
				return this.O_.__..FlatAppearance.MouseOverBackColor;
			}
			set
			{
				this.O_.__..FlatAppearance.MouseOverBackColor = value;
			}
		}

		// Token: 0x04001AF7 RID: 6903
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x04001AF8 RID: 6904
		private string <<EMPTY_NAME>>;
	}
}
