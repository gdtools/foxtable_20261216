using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Design;
using System.Windows.Forms;
using C1.Win.C1Input;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x02000409 RID: 1033
	internal class ButtonProperty : ControlPropertyBase
	{
		// Token: 0x0600443E RID: 17470 RVA: 0x001F0A91 File Offset: 0x001EEC91
		public ButtonProperty(ControlHolder A_0) : base(A_0)
		{
			this.O_.__. = (C1Button)A_0.ChildControl;
		}

		// Token: 0x17000E20 RID: 3616
		// (get) Token: 0x0600443F RID: 17471 RVA: 0x001F0AAB File Offset: 0x001EECAB
		// (set) Token: 0x06004440 RID: 17472 RVA: 0x001F0AC0 File Offset: 0x001EECC0
		[TypeConverter(typeof(oO_O_o))]
		[Category("外观")]
		[o_oo_oOo__(0.0)]
		[DefaultValue("(default)")]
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

		// Token: 0x17000E21 RID: 3617
		// (get) Token: 0x06004441 RID: 17473 RVA: 0x001F0B24 File Offset: 0x001EED24
		// (set) Token: 0x06004442 RID: 17474 RVA: 0x001F0B31 File Offset: 0x001EED31
		[o_oo_oOo__(2.0)]
		[Category("基本")]
		[MergableProperty(true)]
		[DisplayName("标题")]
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

		// Token: 0x17000E22 RID: 3618
		// (get) Token: 0x06004443 RID: 17475 RVA: 0x001F0B3F File Offset: 0x001EED3F
		// (set) Token: 0x06004444 RID: 17476 RVA: 0x001F0B47 File Offset: 0x001EED47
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

		// Token: 0x17000E23 RID: 3619
		// (get) Token: 0x06004445 RID: 17477 RVA: 0x001F0B50 File Offset: 0x001EED50
		// (set) Token: 0x06004446 RID: 17478 RVA: 0x001F0B58 File Offset: 0x001EED58
		[DisplayName("图标")]
		[o_oo_oOo__(3.2)]
		[Category("外观")]
		[Editor(typeof(O0OOOOoo_O), typeof(UITypeEditor))]
		[MergableProperty(true)]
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

		// Token: 0x17000E24 RID: 3620
		// (get) Token: 0x06004447 RID: 17479 RVA: 0x001F0BB0 File Offset: 0x001EEDB0
		// (set) Token: 0x06004448 RID: 17480 RVA: 0x001F0BBD File Offset: 0x001EEDBD
		[o_oo_oOo__(3.21)]
		[Category("外观")]
		[MergableProperty(true)]
		[DefaultValue(32)]
		[DisplayName("文本位置")]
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

		// Token: 0x17000E25 RID: 3621
		// (get) Token: 0x06004449 RID: 17481 RVA: 0x001F0BCB File Offset: 0x001EEDCB
		// (set) Token: 0x0600444A RID: 17482 RVA: 0x001F0BD8 File Offset: 0x001EEDD8
		[Category("外观")]
		[o_oo_oOo__(3.3)]
		[DefaultValue(16)]
		[MergableProperty(true)]
		[DisplayName("图标位置")]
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

		// Token: 0x17000E26 RID: 3622
		// (get) Token: 0x0600444B RID: 17483 RVA: 0x001F0BE6 File Offset: 0x001EEDE6
		// (set) Token: 0x0600444C RID: 17484 RVA: 0x001F0BF3 File Offset: 0x001EEDF3
		[Description("设置文本和图标的相对位置。")]
		[MergableProperty(true)]
		[DefaultValue(0)]
		[Category("外观")]
		[o_oo_oOo__(3.4)]
		[DisplayName("相对位置")]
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

		// Token: 0x17000E27 RID: 3623
		// (get) Token: 0x0600444D RID: 17485 RVA: 0x001F0C04 File Offset: 0x001EEE04
		// (set) Token: 0x0600444E RID: 17486 RVA: 0x001F0C12 File Offset: 0x001EEE12
		[Browsable(false)]
		[ooOO_0o__oO(false)]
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

		// Token: 0x17000E28 RID: 3624
		// (get) Token: 0x0600444F RID: 17487 RVA: 0x001F0C14 File Offset: 0x001EEE14
		// (set) Token: 0x06004450 RID: 17488 RVA: 0x001F0C21 File Offset: 0x001EEE21
		[ooOO_0o__oO(true)]
		[Browsable(false)]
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

		// Token: 0x17000E29 RID: 3625
		// (get) Token: 0x06004451 RID: 17489 RVA: 0x001F0C23 File Offset: 0x001EEE23
		// (set) Token: 0x06004452 RID: 17490 RVA: 0x001F0C30 File Offset: 0x001EEE30
		[Category("外观")]
		[DisplayName("背景颜色")]
		[o_oo_oOo__(1.0)]
		[MergableProperty(true)]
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

		// Token: 0x17000E2A RID: 3626
		// (get) Token: 0x06004453 RID: 17491 RVA: 0x001F0C3E File Offset: 0x001EEE3E
		// (set) Token: 0x06004454 RID: 17492 RVA: 0x001F0C4B File Offset: 0x001EEE4B
		[o_oo_oOo__(2.1)]
		[DisplayName("字体颜色")]
		[Category("外观")]
		[MergableProperty(true)]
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

		// Token: 0x17000E2B RID: 3627
		// (get) Token: 0x06004455 RID: 17493 RVA: 0x001F0C59 File Offset: 0x001EEE59
		// (set) Token: 0x06004456 RID: 17494 RVA: 0x001F0C6B File Offset: 0x001EEE6B
		[DefaultValue(0)]
		[Category("外观")]
		[DisplayName("边框颜色")]
		[MergableProperty(true)]
		[o_oo_oOo__(0.2)]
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

		// Token: 0x17000E2C RID: 3628
		// (get) Token: 0x06004457 RID: 17495 RVA: 0x001F0C7E File Offset: 0x001EEE7E
		// (set) Token: 0x06004458 RID: 17496 RVA: 0x001F0C90 File Offset: 0x001EEE90
		[DisplayName("边框厚度")]
		[o_oo_oOo__(0.3)]
		[Category("外观")]
		[MergableProperty(true)]
		[DefaultValue(1)]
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

		// Token: 0x17000E2D RID: 3629
		// (get) Token: 0x06004459 RID: 17497 RVA: 0x001F0CA3 File Offset: 0x001EEEA3
		// (set) Token: 0x0600445A RID: 17498 RVA: 0x001F0CB5 File Offset: 0x001EEEB5
		[Category("外观")]
		[MergableProperty(true)]
		[DefaultValue(0)]
		[DisplayName("鼠标按下时的背景颜色")]
		[o_oo_oOo__(0.4)]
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

		// Token: 0x17000E2E RID: 3630
		// (get) Token: 0x0600445B RID: 17499 RVA: 0x001F0CC8 File Offset: 0x001EEEC8
		// (set) Token: 0x0600445C RID: 17500 RVA: 0x001F0CDA File Offset: 0x001EEEDA
		[o_oo_oOo__(0.5)]
		[DisplayName("鼠标经过时的背景颜色")]
		[MergableProperty(true)]
		[Category("外观")]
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

		// Token: 0x04001BCC RID: 7116
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x04001BCD RID: 7117
		private string <<EMPTY_NAME>>;
	}
}
