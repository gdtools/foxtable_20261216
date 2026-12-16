using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Design;
using System.Windows.Forms;

namespace Foxtable
{
	// Token: 0x0200040E RID: 1038
	internal class ColorLabelProperty : ControlPropertyBase
	{
		// Token: 0x060044EB RID: 17643 RVA: 0x001F1640 File Offset: 0x001EF840
		public ColorLabelProperty(ControlHolder A_0) : base(A_0)
		{
			this.oOO_.__ooOO0. = (Label)A_0.ChildControl;
		}

		// Token: 0x17000E74 RID: 3700
		// (get) Token: 0x060044EC RID: 17644 RVA: 0x001F165A File Offset: 0x001EF85A
		// (set) Token: 0x060044ED RID: 17645 RVA: 0x001F1662 File Offset: 0x001EF862
		[DefaultValue("")]
		[o_oo_oOo__(2.1)]
		[Editor(typeof(O000OO0__), typeof(UITypeEditor))]
		[MergableProperty(true)]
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

		// Token: 0x17000E75 RID: 3701
		// (get) Token: 0x060044EE RID: 17646 RVA: 0x001F166B File Offset: 0x001EF86B
		// (set) Token: 0x060044EF RID: 17647 RVA: 0x001F1680 File Offset: 0x001EF880
		[DisplayName("当前值")]
		[MergableProperty(true)]
		[Category("基本")]
		[o_oo_oOo__(2.2)]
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

		// Token: 0x17000E76 RID: 3702
		// (get) Token: 0x060044F0 RID: 17648 RVA: 0x001F16D1 File Offset: 0x001EF8D1
		// (set) Token: 0x060044F1 RID: 17649 RVA: 0x001F16D9 File Offset: 0x001EF8D9
		[DisplayName("只读")]
		[o_oo_oOo__(2.3)]
		[Category("基本")]
		[Description("禁止用户修改。")]
		[DefaultValue(false)]
		[MergableProperty(true)]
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

		// Token: 0x17000E77 RID: 3703
		// (get) Token: 0x060044F2 RID: 17650 RVA: 0x001F16E2 File Offset: 0x001EF8E2
		// (set) Token: 0x060044F3 RID: 17651 RVA: 0x001F16EF File Offset: 0x001EF8EF
		[Category("外观")]
		[o_oo_oOo__(3.1)]
		[DisplayName("边框")]
		[DefaultValue(2)]
		[MergableProperty(true)]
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

		// Token: 0x17000E78 RID: 3704
		// (get) Token: 0x060044F4 RID: 17652 RVA: 0x001F16FD File Offset: 0x001EF8FD
		// (set) Token: 0x060044F5 RID: 17653 RVA: 0x001F170A File Offset: 0x001EF90A
		[DisplayName("文本位置")]
		[MergableProperty(true)]
		[o_oo_oOo__(0.1)]
		[Category("外观")]
		[DefaultValue(0)]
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

		// Token: 0x17000E79 RID: 3705
		// (get) Token: 0x060044F6 RID: 17654 RVA: 0x001F1718 File Offset: 0x001EF918
		// (set) Token: 0x060044F7 RID: 17655 RVA: 0x001F1720 File Offset: 0x001EF920
		[o_00__("0792")]
		[Category("事件")]
		[Description("值改变后执行")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[O0_O0O(true)]
		[o_oo_oOo__(0.2)]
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

		// Token: 0x04001C01 RID: 7169
		private Label <<EMPTY_NAME>>;

		// Token: 0x04001C02 RID: 7170
		private BooleanEnum <<EMPTY_NAME>>;

		// Token: 0x04001C03 RID: 7171
		private string <<EMPTY_NAME>>;

		// Token: 0x04001C04 RID: 7172
		private EventString <<EMPTY_NAME>>;
	}
}
