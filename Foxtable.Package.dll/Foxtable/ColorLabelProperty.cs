using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Design;
using System.Windows.Forms;

namespace Foxtable
{
	// Token: 0x020003FE RID: 1022
	internal class ColorLabelProperty : ControlPropertyBase
	{
		// Token: 0x0600423C RID: 16956 RVA: 0x001C1954 File Offset: 0x001BFB54
		public ColorLabelProperty(ControlHolder A_0) : base(A_0)
		{
			this.oOO_.__ooOO0. = (Label)A_0.ChildControl;
		}

		// Token: 0x17000E6F RID: 3695
		// (get) Token: 0x0600423D RID: 16957 RVA: 0x001C196E File Offset: 0x001BFB6E
		// (set) Token: 0x0600423E RID: 16958 RVA: 0x001C1976 File Offset: 0x001BFB76
		[o_oo_oOo__(2.1)]
		[Editor(typeof(O000OO0__), typeof(UITypeEditor))]
		[MergableProperty(true)]
		[DefaultValue("")]
		[Category("基本")]
		[DisplayName("绑定到")]
		public string BindingField
		{
			get
			{
				return this.O._0_0__o_0.;
			}
			set
			{
				this.O._0_0__o_0. = value;
			}
		}

		// Token: 0x17000E70 RID: 3696
		// (get) Token: 0x0600423F RID: 16959 RVA: 0x001C197F File Offset: 0x001BFB7F
		// (set) Token: 0x06004240 RID: 16960 RVA: 0x001C1994 File Offset: 0x001BFB94
		[o_oo_oOo__(2.2)]
		[Category("基本")]
		[DisplayName("当前值")]
		[MergableProperty(true)]
		public override Color BackColor
		{
			get
			{
				return this.o0_oOo_._0O..ChildControl.BackColor;
			}
			set
			{
				if (this.o0_oOo_._0O..ControlType != ControlTypeEnum.Button || !(value == SystemColors.Control) || !(this.o0_oOo_._0O..ChildControl.BackColor == value))
				{
					this.o0_oOo_._0O..ChildControl.BackColor = value;
				}
			}
		}

		// Token: 0x17000E71 RID: 3697
		// (get) Token: 0x06004241 RID: 16961 RVA: 0x001C19E5 File Offset: 0x001BFBE5
		// (set) Token: 0x06004242 RID: 16962 RVA: 0x001C19ED File Offset: 0x001BFBED
		[MergableProperty(true)]
		[o_oo_oOo__(2.3)]
		[DisplayName("只读")]
		[Description("禁止用户修改。")]
		[DefaultValue(false)]
		[Category("基本")]
		public BooleanEnum ReadOnly
		{
			get
			{
				return this.oOO_.__ooOO0.;
			}
			set
			{
				this.oOO_.__ooOO0. = value;
			}
		}

		// Token: 0x17000E72 RID: 3698
		// (get) Token: 0x06004243 RID: 16963 RVA: 0x001C19F6 File Offset: 0x001BFBF6
		// (set) Token: 0x06004244 RID: 16964 RVA: 0x001C1A03 File Offset: 0x001BFC03
		[Category("外观")]
		[DefaultValue(2)]
		[o_oo_oOo__(3.1)]
		[MergableProperty(true)]
		[DisplayName("边框")]
		public BorderStyle BorderStyle
		{
			get
			{
				return this.oOO_.__ooOO0..BorderStyle;
			}
			set
			{
				this.oOO_.__ooOO0..BorderStyle = value;
			}
		}

		// Token: 0x17000E73 RID: 3699
		// (get) Token: 0x06004245 RID: 16965 RVA: 0x001C1A11 File Offset: 0x001BFC11
		// (set) Token: 0x06004246 RID: 16966 RVA: 0x001C1A1E File Offset: 0x001BFC1E
		[DefaultValue(0)]
		[o_oo_oOo__(0.1)]
		[MergableProperty(true)]
		[Category("外观")]
		[DisplayName("文本位置")]
		public ContentAlignment TextAlign
		{
			get
			{
				return this.oOO_.__ooOO0..TextAlign;
			}
			set
			{
				this.oOO_.__ooOO0..TextAlign = value;
			}
		}

		// Token: 0x17000E74 RID: 3700
		// (get) Token: 0x06004247 RID: 16967 RVA: 0x001C1A2C File Offset: 0x001BFC2C
		// (set) Token: 0x06004248 RID: 16968 RVA: 0x001C1A34 File Offset: 0x001BFC34
		[Category("事件")]
		[Description("值改变后执行")]
		[o_oo_oOo__(0.2)]
		[o_00__("0792")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[O0_O0O(true)]
		public EventString ValueChanged
		{
			get
			{
				return this.oOO_.__ooOO0.;
			}
			set
			{
				this.oOO_.__ooOO0. = value;
			}
		}

		// Token: 0x04001B2C RID: 6956
		private Label <<EMPTY_NAME>>;

		// Token: 0x04001B2D RID: 6957
		private BooleanEnum <<EMPTY_NAME>>;

		// Token: 0x04001B2E RID: 6958
		private string <<EMPTY_NAME>>;

		// Token: 0x04001B2F RID: 6959
		private EventString <<EMPTY_NAME>>;
	}
}
