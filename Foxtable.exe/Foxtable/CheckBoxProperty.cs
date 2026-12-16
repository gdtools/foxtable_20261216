using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Design;
using System.Windows.Forms;
using C1.Win.C1Input;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x0200040B RID: 1035
	internal class CheckBoxProperty : ControlPropertyBase
	{
		// Token: 0x0600446C RID: 17516 RVA: 0x001F0D7E File Offset: 0x001EEF7E
		public CheckBoxProperty(ControlHolder A_0) : base(A_0)
		{
			this.O_o.O_. = (C1CheckBox)A_0.ChildControl;
		}

		// Token: 0x17000E36 RID: 3638
		// (get) Token: 0x0600446D RID: 17517 RVA: 0x001F0D98 File Offset: 0x001EEF98
		// (set) Token: 0x0600446E RID: 17518 RVA: 0x001F0DA0 File Offset: 0x001EEFA0
		[MergableProperty(false)]
		[Editor(typeof(O000OO0__), typeof(UITypeEditor))]
		[o_oo_oOo__(2.2)]
		[DisplayName("绑定到")]
		[Category("基本")]
		public string BindingField
		{
			get
			{
				return this.o0_.0Oo.;
			}
			set
			{
				this.o0_.0Oo. = value;
			}
		}

		// Token: 0x17000E37 RID: 3639
		// (get) Token: 0x0600446F RID: 17519 RVA: 0x001F0DA9 File Offset: 0x001EEFA9
		// (set) Token: 0x06004470 RID: 17520 RVA: 0x001F0DB1 File Offset: 0x001EEFB1
		[DefaultValue(0)]
		[MergableProperty(true)]
		[o_oo_oOo__(2.3)]
		[DisplayName("只读")]
		[Category("基本")]
		[Description("是否禁止用户修改。")]
		public BooleanEnum ReadOnly
		{
			get
			{
				return this.O_o.O_.;
			}
			set
			{
				this.O_o.O_. = value;
			}
		}

		// Token: 0x17000E38 RID: 3640
		// (get) Token: 0x06004471 RID: 17521 RVA: 0x001F0DBA File Offset: 0x001EEFBA
		// (set) Token: 0x06004472 RID: 17522 RVA: 0x001F0DC7 File Offset: 0x001EEFC7
		[MergableProperty(true)]
		[o_oo_oOo__(2.4)]
		[DisplayName("标题")]
		[Category("基本")]
		public virtual string Text
		{
			get
			{
				return this.O_o.O_..Text;
			}
			set
			{
				this.O_o.O_..Text = value;
			}
		}

		// Token: 0x17000E39 RID: 3641
		// (get) Token: 0x06004473 RID: 17523 RVA: 0x001F0DD5 File Offset: 0x001EEFD5
		// (set) Token: 0x06004474 RID: 17524 RVA: 0x001F0DE2 File Offset: 0x001EEFE2
		[o_oo_oOo__(2.5)]
		[Category("基本")]
		[DefaultValue(false)]
		[DisplayName("选中")]
		[MergableProperty(true)]
		public bool Checked
		{
			get
			{
				return this.O_o.O_..Checked;
			}
			set
			{
				this.O_o.O_..Checked = value;
			}
		}

		// Token: 0x17000E3A RID: 3642
		// (get) Token: 0x06004475 RID: 17525 RVA: 0x001F0DF0 File Offset: 0x001EEFF0
		// (set) Token: 0x06004476 RID: 17526 RVA: 0x001F0DFD File Offset: 0x001EEFFD
		[MergableProperty(true)]
		[o_oo_oOo__(0.01)]
		[DefaultValue(0)]
		[DisplayName("外观")]
		[Category("外观")]
		public Appearance Appearance
		{
			get
			{
				return this.O_o.O_..Appearance;
			}
			set
			{
				this.O_o.O_..Appearance = value;
			}
		}

		// Token: 0x17000E3B RID: 3643
		// (get) Token: 0x06004477 RID: 17527 RVA: 0x001F0E0B File Offset: 0x001EF00B
		// (set) Token: 0x06004478 RID: 17528 RVA: 0x001F0E18 File Offset: 0x001EF018
		[DefaultValue(16)]
		[Category("外观")]
		[o_oo_oOo__(0.1)]
		[MergableProperty(true)]
		[DisplayName("复选框位置")]
		public ContentAlignment CheckAlign
		{
			get
			{
				return this.O_o.O_..CheckAlign;
			}
			set
			{
				this.O_o.O_..CheckAlign = value;
			}
		}

		// Token: 0x17000E3C RID: 3644
		// (get) Token: 0x06004479 RID: 17529 RVA: 0x001F0E26 File Offset: 0x001EF026
		// (set) Token: 0x0600447A RID: 17530 RVA: 0x001F0E33 File Offset: 0x001EF033
		[Category("外观")]
		[o_oo_oOo__(0.2)]
		[DefaultValue(16)]
		[DisplayName("文本位置")]
		[MergableProperty(true)]
		public ContentAlignment TextAlign
		{
			get
			{
				return this.O_o.O_..TextAlign;
			}
			set
			{
				this.O_o.O_..TextAlign = value;
			}
		}

		// Token: 0x17000E3D RID: 3645
		// (get) Token: 0x0600447B RID: 17531 RVA: 0x001F0E41 File Offset: 0x001EF041
		// (set) Token: 0x0600447C RID: 17532 RVA: 0x001F0E4E File Offset: 0x001EF04E
		[o_oo_oOo__(0.3)]
		[DisplayName("图标位置")]
		[Category("外观")]
		[MergableProperty(true)]
		[DefaultValue(32)]
		public ContentAlignment ImageAlign
		{
			get
			{
				return this.O_o.O_..ImageAlign;
			}
			set
			{
				this.O_o.O_..ImageAlign = value;
			}
		}

		// Token: 0x17000E3E RID: 3646
		// (get) Token: 0x0600447D RID: 17533 RVA: 0x001F0E5C File Offset: 0x001EF05C
		// (set) Token: 0x0600447E RID: 17534 RVA: 0x001F0E69 File Offset: 0x001EF069
		[o_oo_oOo__(0.4)]
		[DisplayName("相对位置")]
		[Category("外观")]
		[Description("设置文本和图标的相对位置。")]
		[MergableProperty(true)]
		[DefaultValue(0)]
		public TextImageRelation TextImageRelation
		{
			get
			{
				return this.O_o.O_..TextImageRelation;
			}
			set
			{
				this.O_o.O_..TextImageRelation = value;
			}
		}

		// Token: 0x17000E3F RID: 3647
		// (get) Token: 0x0600447F RID: 17535 RVA: 0x001F0E77 File Offset: 0x001EF077
		// (set) Token: 0x06004480 RID: 17536 RVA: 0x001F0E80 File Offset: 0x001EF080
		[MergableProperty(true)]
		[DisplayName("图标")]
		[o_oo_oOo__(0.5)]
		[Category("外观")]
		[Editor(typeof(O0OOOOoo_O), typeof(UITypeEditor))]
		public string ImageFile
		{
			get
			{
				return this.O_o.O_.;
			}
			set
			{
				bool flag = Operators.CompareString(this.O_o.O_., "", true) == 0 & Operators.CompareString(value, "", true) > 0;
				this.O_o.O_. = value;
				this.O_o.O_..Image = OO_00oOO.GetImage(this.O_o.O_.);
			}
		}

		// Token: 0x17000E40 RID: 3648
		// (get) Token: 0x06004481 RID: 17537 RVA: 0x001F0ECF File Offset: 0x001EF0CF
		// (set) Token: 0x06004482 RID: 17538 RVA: 0x001F0ED7 File Offset: 0x001EF0D7
		[Category("事件")]
		[o_00__("0781")]
		[Description("选中属性发生变化后执行。")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[O0_O0O(true)]
		[o_oo_oOo__(0.1)]
		public EventString CheckedChanged
		{
			get
			{
				return this.O_o.O_.;
			}
			set
			{
				this.O_o.O_. = value;
			}
		}

		// Token: 0x17000E41 RID: 3649
		// (get) Token: 0x06004483 RID: 17539 RVA: 0x001F0EE0 File Offset: 0x001EF0E0
		// (set) Token: 0x06004484 RID: 17540 RVA: 0x001F0EEE File Offset: 0x001EF0EE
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

		// Token: 0x17000E42 RID: 3650
		// (get) Token: 0x06004485 RID: 17541 RVA: 0x001F0EF0 File Offset: 0x001EF0F0
		// (set) Token: 0x06004486 RID: 17542 RVA: 0x001F0F02 File Offset: 0x001EF102
		[DefaultValue("(default)")]
		[o_oo_oOo__(0.0)]
		[DisplayName("样式")]
		[Category("外观")]
		[TypeConverter(typeof(oO_O_o))]
		public string Theme
		{
			get
			{
				return Main.O0.oOO00..o0_O._oO00_0O.(this.O_o.O_.);
			}
			set
			{
				Main.O0.oOO00..O_00_ooO_o_.O.(value, new object[]
				{
					this.O_o.O_.
				});
			}
		}

		// Token: 0x17000E43 RID: 3651
		// (get) Token: 0x06004487 RID: 17543 RVA: 0x001F0F1E File Offset: 0x001EF11E
		// (set) Token: 0x06004488 RID: 17544 RVA: 0x001F0F2B File Offset: 0x001EF12B
		[o_oo_oOo__(1.0)]
		[Category("外观")]
		[MergableProperty(true)]
		[DefaultValue(-986896)]
		[DisplayName("背景颜色")]
		public virtual Color BackColor
		{
			get
			{
				return this.O_o.O_..BackColor;
			}
			set
			{
				this.O_o.O_..BackColor = value;
			}
		}

		// Token: 0x04001BD6 RID: 7126
		private C1CheckBox <<EMPTY_NAME>>;

		// Token: 0x04001BD7 RID: 7127
		private string <<EMPTY_NAME>>;

		// Token: 0x04001BD8 RID: 7128
		private BooleanEnum <<EMPTY_NAME>>;

		// Token: 0x04001BD9 RID: 7129
		private string <<EMPTY_NAME>>;

		// Token: 0x04001BDA RID: 7130
		private EventString <<EMPTY_NAME>>;
	}
}
