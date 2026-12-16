using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Design;
using System.Windows.Forms;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x02000422 RID: 1058
	internal class RadioButtonProperty : ControlPropertyBase
	{
		// Token: 0x06004754 RID: 18260 RVA: 0x001F3C66 File Offset: 0x001F1E66
		public RadioButtonProperty(ControlHolder A_0) : base(A_0)
		{
			this.o__OO._ooO. = (RadioButton)A_0.ChildControl;
		}

		// Token: 0x17000F9F RID: 3999
		// (get) Token: 0x06004755 RID: 18261 RVA: 0x001F3C80 File Offset: 0x001F1E80
		// (set) Token: 0x06004756 RID: 18262 RVA: 0x001F3C88 File Offset: 0x001F1E88
		[MergableProperty(false)]
		[DisplayName("绑定到")]
		[Category("基本")]
		[o_oo_oOo__(2.2)]
		[DefaultValue("")]
		[Editor(typeof(O000OO0__), typeof(UITypeEditor))]
		public string BindingField
		{
			get
			{
				return this.O__0O.o0.;
			}
			set
			{
				this.O__0O.o0. = value;
			}
		}

		// Token: 0x17000FA0 RID: 4000
		// (get) Token: 0x06004757 RID: 18263 RVA: 0x001F3C91 File Offset: 0x001F1E91
		// (set) Token: 0x06004758 RID: 18264 RVA: 0x001F3C99 File Offset: 0x001F1E99
		[Category("基本")]
		[Description("是否禁止用户修改。")]
		[DefaultValue(0)]
		[o_oo_oOo__(2.3)]
		[DisplayName("只读")]
		[MergableProperty(true)]
		public BooleanEnum ReadOnly
		{
			get
			{
				return this.o__OO._ooO.;
			}
			set
			{
				this.o__OO._ooO. = value;
			}
		}

		// Token: 0x17000FA1 RID: 4001
		// (get) Token: 0x06004759 RID: 18265 RVA: 0x001F3CA2 File Offset: 0x001F1EA2
		// (set) Token: 0x0600475A RID: 18266 RVA: 0x001F3CAF File Offset: 0x001F1EAF
		[DisplayName("标题")]
		[Category("基本")]
		[MergableProperty(true)]
		[o_oo_oOo__(2.4)]
		public virtual string Text
		{
			get
			{
				return this.o__OO._ooO..Text;
			}
			set
			{
				this.o__OO._ooO..Text = value;
			}
		}

		// Token: 0x17000FA2 RID: 4002
		// (get) Token: 0x0600475B RID: 18267 RVA: 0x001F3CBD File Offset: 0x001F1EBD
		// (set) Token: 0x0600475C RID: 18268 RVA: 0x001F3CCA File Offset: 0x001F1ECA
		[Category("基本")]
		[DisplayName("选中")]
		[o_oo_oOo__(2.5)]
		[DefaultValue(false)]
		[MergableProperty(true)]
		public bool Checked
		{
			get
			{
				return this.o__OO._ooO..Checked;
			}
			set
			{
				this.o__OO._ooO..Checked = value;
			}
		}

		// Token: 0x17000FA3 RID: 4003
		// (get) Token: 0x0600475D RID: 18269 RVA: 0x001F3CD8 File Offset: 0x001F1ED8
		// (set) Token: 0x0600475E RID: 18270 RVA: 0x001F3CE5 File Offset: 0x001F1EE5
		[o_oo_oOo__(0.01)]
		[DefaultValue(0)]
		[DisplayName("外观样式")]
		[Category("外观")]
		[MergableProperty(true)]
		public Appearance Appearance
		{
			get
			{
				return this.o__OO._ooO..Appearance;
			}
			set
			{
				this.o__OO._ooO..Appearance = value;
			}
		}

		// Token: 0x17000FA4 RID: 4004
		// (get) Token: 0x0600475F RID: 18271 RVA: 0x001F3CF3 File Offset: 0x001F1EF3
		// (set) Token: 0x06004760 RID: 18272 RVA: 0x001F3CFC File Offset: 0x001F1EFC
		[DisplayName("图标")]
		[MergableProperty(true)]
		[o_oo_oOo__(0.1)]
		[Category("外观")]
		[Editor(typeof(O0OOOOoo_O), typeof(UITypeEditor))]
		public string ImageFile
		{
			get
			{
				return this.o__OO._ooO.;
			}
			set
			{
				bool flag = Operators.CompareString(this.o__OO._ooO., "", true) == 0 & Operators.CompareString(value, "", true) > 0;
				this.o__OO._ooO. = value;
				this.o__OO._ooO..Image = OO_00oOO.GetImage(this.o__OO._ooO.);
			}
		}

		// Token: 0x17000FA5 RID: 4005
		// (get) Token: 0x06004761 RID: 18273 RVA: 0x001F3D4B File Offset: 0x001F1F4B
		// (set) Token: 0x06004762 RID: 18274 RVA: 0x001F3D58 File Offset: 0x001F1F58
		[MergableProperty(true)]
		[Category("外观")]
		[o_oo_oOo__(0.2)]
		[DisplayName("文本位置")]
		[DefaultValue(16)]
		public ContentAlignment TextAlign
		{
			get
			{
				return this.o__OO._ooO..TextAlign;
			}
			set
			{
				this.o__OO._ooO..TextAlign = value;
			}
		}

		// Token: 0x17000FA6 RID: 4006
		// (get) Token: 0x06004763 RID: 18275 RVA: 0x001F3D66 File Offset: 0x001F1F66
		// (set) Token: 0x06004764 RID: 18276 RVA: 0x001F3D73 File Offset: 0x001F1F73
		[Category("外观")]
		[DisplayName("单选框位置")]
		[MergableProperty(true)]
		[DefaultValue(16)]
		[o_oo_oOo__(0.3)]
		public ContentAlignment CheckAlign
		{
			get
			{
				return this.o__OO._ooO..CheckAlign;
			}
			set
			{
				this.o__OO._ooO..CheckAlign = value;
			}
		}

		// Token: 0x17000FA7 RID: 4007
		// (get) Token: 0x06004765 RID: 18277 RVA: 0x001F3D81 File Offset: 0x001F1F81
		// (set) Token: 0x06004766 RID: 18278 RVA: 0x001F3D8E File Offset: 0x001F1F8E
		[Category("外观")]
		[DisplayName("图标位置")]
		[MergableProperty(true)]
		[o_oo_oOo__(0.4)]
		[DefaultValue(32)]
		public ContentAlignment ImageAlign
		{
			get
			{
				return this.o__OO._ooO..ImageAlign;
			}
			set
			{
				this.o__OO._ooO..ImageAlign = value;
			}
		}

		// Token: 0x17000FA8 RID: 4008
		// (get) Token: 0x06004767 RID: 18279 RVA: 0x001F3D9C File Offset: 0x001F1F9C
		// (set) Token: 0x06004768 RID: 18280 RVA: 0x001F3DA9 File Offset: 0x001F1FA9
		[DefaultValue(0)]
		[Category("外观")]
		[DisplayName("相对位置")]
		[MergableProperty(true)]
		[o_oo_oOo__(0.5)]
		[Description("设置文本和图标的相对位置。")]
		public TextImageRelation TextImageRelation
		{
			get
			{
				return this.o__OO._ooO..TextImageRelation;
			}
			set
			{
				this.o__OO._ooO..TextImageRelation = value;
			}
		}

		// Token: 0x17000FA9 RID: 4009
		// (get) Token: 0x06004769 RID: 18281 RVA: 0x001F3DB7 File Offset: 0x001F1FB7
		// (set) Token: 0x0600476A RID: 18282 RVA: 0x001F3DBF File Offset: 0x001F1FBF
		[Description("选中属性发生变化后执行。")]
		[o_oo_oOo__(0.1)]
		[Category("事件")]
		[o_00__("0781")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[O0_O0O(true)]
		public EventString CheckedChanged
		{
			get
			{
				return this.o__OO._ooO.;
			}
			set
			{
				this.o__OO._ooO. = value;
			}
		}

		// Token: 0x04001CCB RID: 7371
		private RadioButton <<EMPTY_NAME>>;

		// Token: 0x04001CCC RID: 7372
		private string <<EMPTY_NAME>>;

		// Token: 0x04001CCD RID: 7373
		private BooleanEnum <<EMPTY_NAME>>;

		// Token: 0x04001CCE RID: 7374
		private string <<EMPTY_NAME>>;

		// Token: 0x04001CCF RID: 7375
		private EventString <<EMPTY_NAME>>;
	}
}
