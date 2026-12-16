using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Design;
using System.Windows.Forms;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x02000412 RID: 1042
	internal class RadioButtonProperty : ControlPropertyBase
	{
		// Token: 0x060044A5 RID: 17573 RVA: 0x001C3F7A File Offset: 0x001C217A
		public RadioButtonProperty(ControlHolder A_0) : base(A_0)
		{
			this.o__OO._ooO. = (RadioButton)A_0.ChildControl;
		}

		// Token: 0x17000F9A RID: 3994
		// (get) Token: 0x060044A6 RID: 17574 RVA: 0x001C3F94 File Offset: 0x001C2194
		// (set) Token: 0x060044A7 RID: 17575 RVA: 0x001C3F9C File Offset: 0x001C219C
		[o_oo_oOo__(2.2)]
		[Category("基本")]
		[DefaultValue("")]
		[Editor(typeof(O000OO0__), typeof(UITypeEditor))]
		[MergableProperty(false)]
		[DisplayName("绑定到")]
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

		// Token: 0x17000F9B RID: 3995
		// (get) Token: 0x060044A8 RID: 17576 RVA: 0x001C3FA5 File Offset: 0x001C21A5
		// (set) Token: 0x060044A9 RID: 17577 RVA: 0x001C3FAD File Offset: 0x001C21AD
		[Category("基本")]
		[Description("是否禁止用户修改。")]
		[MergableProperty(true)]
		[DefaultValue(0)]
		[o_oo_oOo__(2.3)]
		[DisplayName("只读")]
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

		// Token: 0x17000F9C RID: 3996
		// (get) Token: 0x060044AA RID: 17578 RVA: 0x001C3FB6 File Offset: 0x001C21B6
		// (set) Token: 0x060044AB RID: 17579 RVA: 0x001C3FC3 File Offset: 0x001C21C3
		[MergableProperty(true)]
		[DisplayName("标题")]
		[o_oo_oOo__(2.4)]
		[Category("基本")]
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

		// Token: 0x17000F9D RID: 3997
		// (get) Token: 0x060044AC RID: 17580 RVA: 0x001C3FD1 File Offset: 0x001C21D1
		// (set) Token: 0x060044AD RID: 17581 RVA: 0x001C3FDE File Offset: 0x001C21DE
		[DefaultValue(false)]
		[o_oo_oOo__(2.5)]
		[MergableProperty(true)]
		[Category("基本")]
		[DisplayName("选中")]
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

		// Token: 0x17000F9E RID: 3998
		// (get) Token: 0x060044AE RID: 17582 RVA: 0x001C3FEC File Offset: 0x001C21EC
		// (set) Token: 0x060044AF RID: 17583 RVA: 0x001C3FF9 File Offset: 0x001C21F9
		[Category("外观")]
		[MergableProperty(true)]
		[DefaultValue(0)]
		[DisplayName("外观样式")]
		[o_oo_oOo__(0.01)]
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

		// Token: 0x17000F9F RID: 3999
		// (get) Token: 0x060044B0 RID: 17584 RVA: 0x001C4007 File Offset: 0x001C2207
		// (set) Token: 0x060044B1 RID: 17585 RVA: 0x001C4010 File Offset: 0x001C2210
		[MergableProperty(true)]
		[o_oo_oOo__(0.1)]
		[DisplayName("图标")]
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

		// Token: 0x17000FA0 RID: 4000
		// (get) Token: 0x060044B2 RID: 17586 RVA: 0x001C405F File Offset: 0x001C225F
		// (set) Token: 0x060044B3 RID: 17587 RVA: 0x001C406C File Offset: 0x001C226C
		[o_oo_oOo__(0.2)]
		[DisplayName("文本位置")]
		[Category("外观")]
		[MergableProperty(true)]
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

		// Token: 0x17000FA1 RID: 4001
		// (get) Token: 0x060044B4 RID: 17588 RVA: 0x001C407A File Offset: 0x001C227A
		// (set) Token: 0x060044B5 RID: 17589 RVA: 0x001C4087 File Offset: 0x001C2287
		[o_oo_oOo__(0.3)]
		[Category("外观")]
		[MergableProperty(true)]
		[DefaultValue(16)]
		[DisplayName("单选框位置")]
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

		// Token: 0x17000FA2 RID: 4002
		// (get) Token: 0x060044B6 RID: 17590 RVA: 0x001C4095 File Offset: 0x001C2295
		// (set) Token: 0x060044B7 RID: 17591 RVA: 0x001C40A2 File Offset: 0x001C22A2
		[DefaultValue(32)]
		[o_oo_oOo__(0.4)]
		[DisplayName("图标位置")]
		[Category("外观")]
		[MergableProperty(true)]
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

		// Token: 0x17000FA3 RID: 4003
		// (get) Token: 0x060044B8 RID: 17592 RVA: 0x001C40B0 File Offset: 0x001C22B0
		// (set) Token: 0x060044B9 RID: 17593 RVA: 0x001C40BD File Offset: 0x001C22BD
		[o_oo_oOo__(0.5)]
		[DefaultValue(0)]
		[Category("外观")]
		[DisplayName("相对位置")]
		[MergableProperty(true)]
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

		// Token: 0x17000FA4 RID: 4004
		// (get) Token: 0x060044BA RID: 17594 RVA: 0x001C40CB File Offset: 0x001C22CB
		// (set) Token: 0x060044BB RID: 17595 RVA: 0x001C40D3 File Offset: 0x001C22D3
		[o_00__("0781")]
		[o_oo_oOo__(0.1)]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[Description("选中属性发生变化后执行。")]
		[Category("事件")]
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

		// Token: 0x04001BF6 RID: 7158
		private RadioButton <<EMPTY_NAME>>;

		// Token: 0x04001BF7 RID: 7159
		private string <<EMPTY_NAME>>;

		// Token: 0x04001BF8 RID: 7160
		private BooleanEnum <<EMPTY_NAME>>;

		// Token: 0x04001BF9 RID: 7161
		private string <<EMPTY_NAME>>;

		// Token: 0x04001BFA RID: 7162
		private EventString <<EMPTY_NAME>>;
	}
}
