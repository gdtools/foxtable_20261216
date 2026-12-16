using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Design;
using System.Windows.Forms;
using C1.Win.C1Input;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x020003FB RID: 1019
	internal class CheckBoxProperty : ControlPropertyBase
	{
		// Token: 0x060041BD RID: 16829 RVA: 0x001C1092 File Offset: 0x001BF292
		public CheckBoxProperty(ControlHolder A_0) : base(A_0)
		{
			this.O_o.O_. = (C1CheckBox)A_0.ChildControl;
		}

		// Token: 0x17000E31 RID: 3633
		// (get) Token: 0x060041BE RID: 16830 RVA: 0x001C10AC File Offset: 0x001BF2AC
		// (set) Token: 0x060041BF RID: 16831 RVA: 0x001C10B4 File Offset: 0x001BF2B4
		[Editor(typeof(O000OO0__), typeof(UITypeEditor))]
		[MergableProperty(false)]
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

		// Token: 0x17000E32 RID: 3634
		// (get) Token: 0x060041C0 RID: 16832 RVA: 0x001C10BD File Offset: 0x001BF2BD
		// (set) Token: 0x060041C1 RID: 16833 RVA: 0x001C10C5 File Offset: 0x001BF2C5
		[o_oo_oOo__(2.3)]
		[Category("基本")]
		[Description("是否禁止用户修改。")]
		[MergableProperty(true)]
		[DefaultValue(0)]
		[DisplayName("只读")]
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

		// Token: 0x17000E33 RID: 3635
		// (get) Token: 0x060041C2 RID: 16834 RVA: 0x001C10CE File Offset: 0x001BF2CE
		// (set) Token: 0x060041C3 RID: 16835 RVA: 0x001C10DB File Offset: 0x001BF2DB
		[Category("基本")]
		[DisplayName("标题")]
		[o_oo_oOo__(2.4)]
		[MergableProperty(true)]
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

		// Token: 0x17000E34 RID: 3636
		// (get) Token: 0x060041C4 RID: 16836 RVA: 0x001C10E9 File Offset: 0x001BF2E9
		// (set) Token: 0x060041C5 RID: 16837 RVA: 0x001C10F6 File Offset: 0x001BF2F6
		[Category("基本")]
		[DefaultValue(false)]
		[MergableProperty(true)]
		[o_oo_oOo__(2.5)]
		[DisplayName("选中")]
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

		// Token: 0x17000E35 RID: 3637
		// (get) Token: 0x060041C6 RID: 16838 RVA: 0x001C1104 File Offset: 0x001BF304
		// (set) Token: 0x060041C7 RID: 16839 RVA: 0x001C1111 File Offset: 0x001BF311
		[o_oo_oOo__(0.01)]
		[Category("外观")]
		[MergableProperty(true)]
		[DefaultValue(0)]
		[DisplayName("外观")]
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

		// Token: 0x17000E36 RID: 3638
		// (get) Token: 0x060041C8 RID: 16840 RVA: 0x001C111F File Offset: 0x001BF31F
		// (set) Token: 0x060041C9 RID: 16841 RVA: 0x001C112C File Offset: 0x001BF32C
		[DefaultValue(16)]
		[o_oo_oOo__(0.1)]
		[MergableProperty(true)]
		[Category("外观")]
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

		// Token: 0x17000E37 RID: 3639
		// (get) Token: 0x060041CA RID: 16842 RVA: 0x001C113A File Offset: 0x001BF33A
		// (set) Token: 0x060041CB RID: 16843 RVA: 0x001C1147 File Offset: 0x001BF347
		[DisplayName("文本位置")]
		[DefaultValue(16)]
		[o_oo_oOo__(0.2)]
		[Category("外观")]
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

		// Token: 0x17000E38 RID: 3640
		// (get) Token: 0x060041CC RID: 16844 RVA: 0x001C1155 File Offset: 0x001BF355
		// (set) Token: 0x060041CD RID: 16845 RVA: 0x001C1162 File Offset: 0x001BF362
		[Category("外观")]
		[o_oo_oOo__(0.3)]
		[DisplayName("图标位置")]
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

		// Token: 0x17000E39 RID: 3641
		// (get) Token: 0x060041CE RID: 16846 RVA: 0x001C1170 File Offset: 0x001BF370
		// (set) Token: 0x060041CF RID: 16847 RVA: 0x001C117D File Offset: 0x001BF37D
		[o_oo_oOo__(0.4)]
		[Description("设置文本和图标的相对位置。")]
		[MergableProperty(true)]
		[DefaultValue(0)]
		[DisplayName("相对位置")]
		[Category("外观")]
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

		// Token: 0x17000E3A RID: 3642
		// (get) Token: 0x060041D0 RID: 16848 RVA: 0x001C118B File Offset: 0x001BF38B
		// (set) Token: 0x060041D1 RID: 16849 RVA: 0x001C1194 File Offset: 0x001BF394
		[o_oo_oOo__(0.5)]
		[MergableProperty(true)]
		[DisplayName("图标")]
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

		// Token: 0x17000E3B RID: 3643
		// (get) Token: 0x060041D2 RID: 16850 RVA: 0x001C11E3 File Offset: 0x001BF3E3
		// (set) Token: 0x060041D3 RID: 16851 RVA: 0x001C11EB File Offset: 0x001BF3EB
		[o_00__("0781")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[Category("事件")]
		[Description("选中属性发生变化后执行。")]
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

		// Token: 0x17000E3C RID: 3644
		// (get) Token: 0x060041D4 RID: 16852 RVA: 0x001C11F4 File Offset: 0x001BF3F4
		// (set) Token: 0x060041D5 RID: 16853 RVA: 0x001C1202 File Offset: 0x001BF402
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

		// Token: 0x17000E3D RID: 3645
		// (get) Token: 0x060041D6 RID: 16854 RVA: 0x001C1204 File Offset: 0x001BF404
		// (set) Token: 0x060041D7 RID: 16855 RVA: 0x001C1216 File Offset: 0x001BF416
		[o_oo_oOo__(0.0)]
		[DisplayName("样式")]
		[Category("外观")]
		[DefaultValue("(default)")]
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

		// Token: 0x17000E3E RID: 3646
		// (get) Token: 0x060041D8 RID: 16856 RVA: 0x001C1232 File Offset: 0x001BF432
		// (set) Token: 0x060041D9 RID: 16857 RVA: 0x001C123F File Offset: 0x001BF43F
		[DisplayName("背景颜色")]
		[o_oo_oOo__(1.0)]
		[MergableProperty(true)]
		[DefaultValue(-986896)]
		[Category("外观")]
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

		// Token: 0x04001B01 RID: 6913
		private C1CheckBox <<EMPTY_NAME>>;

		// Token: 0x04001B02 RID: 6914
		private string <<EMPTY_NAME>>;

		// Token: 0x04001B03 RID: 6915
		private BooleanEnum <<EMPTY_NAME>>;

		// Token: 0x04001B04 RID: 6916
		private string <<EMPTY_NAME>>;

		// Token: 0x04001B05 RID: 6917
		private EventString <<EMPTY_NAME>>;
	}
}
