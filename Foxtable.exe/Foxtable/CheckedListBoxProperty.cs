using System;
using System.ComponentModel;
using System.Drawing.Design;
using System.Windows.Forms;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x0200040D RID: 1037
	internal class CheckedListBoxProperty : ControlPropertyBase
	{
		// Token: 0x060044CC RID: 17612 RVA: 0x001F13A5 File Offset: 0x001EF5A5
		public CheckedListBoxProperty(ControlHolder A_0) : base(A_0)
		{
			this.o0.OO0o_. = ',';
			this.o0.OO0o_. = (CheckedListBox)A_0.ChildControl;
		}

		// Token: 0x17000E65 RID: 3685
		// (get) Token: 0x060044CD RID: 17613 RVA: 0x001F13C7 File Offset: 0x001EF5C7
		// (set) Token: 0x060044CE RID: 17614 RVA: 0x001F13D4 File Offset: 0x001EF5D4
		[DefaultValue(2)]
		[o_oo_oOo__(0.4)]
		[DisplayName("边框")]
		[Category("外观")]
		[MergableProperty(true)]
		public BorderStyle BorderStyle
		{
			get
			{
				return this.o0.OO0o_..BorderStyle;
			}
			set
			{
				this.o0.OO0o_..BorderStyle = value;
			}
		}

		// Token: 0x17000E66 RID: 3686
		// (get) Token: 0x060044CF RID: 17615 RVA: 0x001F13E2 File Offset: 0x001EF5E2
		// (set) Token: 0x060044D0 RID: 17616 RVA: 0x001F13EA File Offset: 0x001EF5EA
		[Editor(typeof(O000OO0__), typeof(UITypeEditor))]
		[o_oo_oOo__(2.1)]
		[Category("基本")]
		[MergableProperty(false)]
		[DisplayName("绑定到")]
		public string BindingField
		{
			get
			{
				return this.OO.00O0.;
			}
			set
			{
				this.OO.00O0. = value;
			}
		}

		// Token: 0x17000E67 RID: 3687
		// (get) Token: 0x060044D1 RID: 17617 RVA: 0x001F13F3 File Offset: 0x001EF5F3
		// (set) Token: 0x060044D2 RID: 17618 RVA: 0x001F13FB File Offset: 0x001EF5FB
		[DisplayName("只读")]
		[DefaultValue(0)]
		[o_oo_oOo__(2.3)]
		[Description("是否禁止用户修改。")]
		[Category("基本")]
		[MergableProperty(true)]
		public BooleanEnum ReadOnly
		{
			get
			{
				return this.o0.OO0o_.;
			}
			set
			{
				this.o0.OO0o_. = value;
			}
		}

		// Token: 0x17000E68 RID: 3688
		// (get) Token: 0x060044D3 RID: 17619 RVA: 0x001F1404 File Offset: 0x001EF604
		// (set) Token: 0x060044D4 RID: 17620 RVA: 0x001F140C File Offset: 0x001EF60C
		[DisplayName("自定义项目")]
		[o_oo_oOo__(1.0)]
		[Category("列表项目")]
		[Editor(typeof(o_0OO0oo), typeof(UITypeEditor))]
		[MergableProperty(false)]
		public string ComboList
		{
			get
			{
				return this.oOO0oOo.__.;
			}
			set
			{
				this.oOO0oOo.__. = value;
				this.o0.OO0o_..Items.Clear();
				if (Operators.CompareString(value, "", true) > 0)
				{
					string[] array = value.Split(new char[]
					{
						'\r',
						'\n',
						'|'
					}, StringSplitOptions.RemoveEmptyEntries);
					int num = array.Length - 1;
					for (int i = 0; i <= num; i++)
					{
						this.o0.OO0o_..Items.Add(array[i]);
					}
				}
			}
		}

		// Token: 0x17000E69 RID: 3689
		// (get) Token: 0x060044D5 RID: 17621 RVA: 0x001F147E File Offset: 0x001EF67E
		// (set) Token: 0x060044D6 RID: 17622 RVA: 0x001F1486 File Offset: 0x001EF686
		[MergableProperty(false)]
		[o_oo_oOo__(3.0)]
		[DisplayName("显示列")]
		[Category("列表项目")]
		[TypeConverter(typeof(Oo00))]
		public string DisplayMember
		{
			get
			{
				return this.o.O_0.;
			}
			set
			{
				this.o.O_0. = value;
				if (Operators.CompareString(this.ooO_Oo0.ooOo., "", true) == 0)
				{
					this.ooO_Oo0.ooOo. = value;
				}
			}
		}

		// Token: 0x17000E6A RID: 3690
		// (get) Token: 0x060044D7 RID: 17623 RVA: 0x001F14A9 File Offset: 0x001EF6A9
		// (set) Token: 0x060044D8 RID: 17624 RVA: 0x001F14B1 File Offset: 0x001EF6B1
		[Category("列表项目")]
		[TypeConverter(typeof(Oo00))]
		[o_oo_oOo__(4.0)]
		[DisplayName("取值列")]
		[MergableProperty(false)]
		public string ValueMember
		{
			get
			{
				return this.ooO_Oo0.ooOo.;
			}
			set
			{
				this.ooO_Oo0.ooOo. = value;
				if (Operators.CompareString(this.o.O_0., "", true) == 0)
				{
					this.o.O_0. = value;
				}
			}
		}

		// Token: 0x17000E6B RID: 3691
		// (get) Token: 0x060044D9 RID: 17625 RVA: 0x001F14D4 File Offset: 0x001EF6D4
		// (set) Token: 0x060044DA RID: 17626 RVA: 0x001F14DC File Offset: 0x001EF6DC
		[DisplayName("数据表")]
		[Description("候选项目来源表")]
		[o_oo_oOo__(2.0)]
		[Category("列表项目")]
		[MergableProperty(false)]
		[TypeConverter(typeof(o0_oO__O0__))]
		public string DataSource
		{
			get
			{
				return this.oO.oo_0O_o_.;
			}
			set
			{
				this.oO.oo_0O_o_. = value;
				if (Operators.CompareString(value, "", true) == 0)
				{
					this.ValueMember = "";
					this.DisplayMember = "";
					return;
				}
				if (OO_00oOO.DataTables.Contains(value))
				{
					if (Operators.CompareString(this.DisplayMember, "", true) > 0 && !OO_00oOO.DataTables[value].DataCols.Contains(this.DisplayMember))
					{
						this.DisplayMember = "";
					}
					if (Operators.CompareString(this.ValueMember, "", true) > 0 && !OO_00oOO.DataTables[value].DataCols.Contains(this.ValueMember))
					{
						this.ValueMember = "";
					}
				}
			}
		}

		// Token: 0x17000E6C RID: 3692
		// (get) Token: 0x060044DB RID: 17627 RVA: 0x001F159A File Offset: 0x001EF79A
		// (set) Token: 0x060044DC RID: 17628 RVA: 0x001F15A2 File Offset: 0x001EF7A2
		[Category("列表项目")]
		[MergableProperty(true)]
		[DefaultValue(',')]
		[o_oo_oOo__(5.0)]
		[DisplayName("分隔符")]
		[Description("用于分隔值的符号")]
		public char Separator
		{
			get
			{
				return this.o0.OO0o_.;
			}
			set
			{
				this.o0.OO0o_. = value;
			}
		}

		// Token: 0x17000E6D RID: 3693
		// (get) Token: 0x060044DD RID: 17629 RVA: 0x001F15AB File Offset: 0x001EF7AB
		// (set) Token: 0x060044DE RID: 17630 RVA: 0x001F15B3 File Offset: 0x001EF7B3
		[Editor(typeof(o_0_oOoOOoO_O), typeof(UITypeEditor))]
		[DisplayName("过滤条件")]
		[o_oo_oOo__(6.0)]
		[Description("下拉列表来自于数据表时，可用此属性设置过滤条件！")]
		[MergableProperty(false)]
		[Category("列表项目")]
		public string DataFilter
		{
			get
			{
				return this.O_ooo0.ooo_O.;
			}
			set
			{
				this.O_ooo0.ooo_O. = value;
			}
		}

		// Token: 0x17000E6E RID: 3694
		// (get) Token: 0x060044DF RID: 17631 RVA: 0x001F15BC File Offset: 0x001EF7BC
		// (set) Token: 0x060044E0 RID: 17632 RVA: 0x001F15C9 File Offset: 0x001EF7C9
		[DisplayName("多列显示")]
		[o_oo_oOo__(7.0)]
		[Category("列表项目")]
		[Description("是否分多列显示项目。")]
		[DefaultValue(false)]
		[MergableProperty(true)]
		public bool MultiColumn
		{
			get
			{
				return this.o0.OO0o_..MultiColumn;
			}
			set
			{
				this.o0.OO0o_..MultiColumn = value;
			}
		}

		// Token: 0x17000E6F RID: 3695
		// (get) Token: 0x060044E1 RID: 17633 RVA: 0x001F15D7 File Offset: 0x001EF7D7
		// (set) Token: 0x060044E2 RID: 17634 RVA: 0x001F15E4 File Offset: 0x001EF7E4
		[o_oo_oOo__(8.0)]
		[Category("列表项目")]
		[Description("设置多列显示时，各列的宽度。")]
		[MergableProperty(true)]
		[DefaultValue(0)]
		[DisplayName("每列列宽")]
		public int ColumnWidth
		{
			get
			{
				return this.o0.OO0o_..ColumnWidth;
			}
			set
			{
				this.o0.OO0o_..ColumnWidth = value;
			}
		}

		// Token: 0x17000E70 RID: 3696
		// (get) Token: 0x060044E3 RID: 17635 RVA: 0x001F15F2 File Offset: 0x001EF7F2
		// (set) Token: 0x060044E4 RID: 17636 RVA: 0x001F15FF File Offset: 0x001EF7FF
		[MergableProperty(true)]
		[Description("复选框是否在首次单击某项时切换。")]
		[o_oo_oOo__(9.0)]
		[DefaultValue(true)]
		[DisplayName("自动选中")]
		[Category("列表项目")]
		public bool CheckOnClick
		{
			get
			{
				return this.o0.OO0o_..CheckOnClick;
			}
			set
			{
				this.o0.OO0o_..CheckOnClick = value;
			}
		}

		// Token: 0x17000E71 RID: 3697
		// (get) Token: 0x060044E5 RID: 17637 RVA: 0x001F160D File Offset: 0x001EF80D
		// (set) Token: 0x060044E6 RID: 17638 RVA: 0x001F1615 File Offset: 0x001EF815
		[o_00__("0962")]
		[Description("选择不同项目后执行。")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[Category("事件")]
		[O0_O0O(true)]
		[o_oo_oOo__(0.1)]
		public EventString SelectedIndexChanged
		{
			get
			{
				return this.o0.OO0o_.;
			}
			set
			{
				this.o0.OO0o_. = value;
			}
		}

		// Token: 0x17000E72 RID: 3698
		// (get) Token: 0x060044E7 RID: 17639 RVA: 0x001F161E File Offset: 0x001EF81E
		// (set) Token: 0x060044E8 RID: 17640 RVA: 0x001F1626 File Offset: 0x001EF826
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[Category("事件")]
		[Description("某一项目的选中状态将要改变时执行。")]
		[o_00__("0965")]
		[O0_O0O(true)]
		[o_oo_oOo__(0.0)]
		public EventString ItemCheck
		{
			get
			{
				return this.oO.oo_0O_o_.;
			}
			set
			{
				this.oO.oo_0O_o_. = value;
			}
		}

		// Token: 0x17000E73 RID: 3699
		// (get) Token: 0x060044E9 RID: 17641 RVA: 0x001F162F File Offset: 0x001EF82F
		// (set) Token: 0x060044EA RID: 17642 RVA: 0x001F1637 File Offset: 0x001EF837
		[Description("格式化列表项目显示值的时候执行！")]
		[o_00__("0963")]
		[Category("事件")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[O0_O0O(true)]
		[o_oo_oOo__(0.4)]
		public EventString ListItemFormat
		{
			get
			{
				return this.oOO0oOo.__.;
			}
			set
			{
				this.oOO0oOo.__. = value;
			}
		}

		// Token: 0x04001BF5 RID: 7157
		private CheckedListBox <<EMPTY_NAME>>;

		// Token: 0x04001BF6 RID: 7158
		private BooleanEnum <<EMPTY_NAME>>;

		// Token: 0x04001BF7 RID: 7159
		private string <<EMPTY_NAME>>;

		// Token: 0x04001BF8 RID: 7160
		private char <<EMPTY_NAME>>;

		// Token: 0x04001BF9 RID: 7161
		private string <<EMPTY_NAME>>;

		// Token: 0x04001BFA RID: 7162
		private string <<EMPTY_NAME>>;

		// Token: 0x04001BFB RID: 7163
		private string <<EMPTY_NAME>>;

		// Token: 0x04001BFC RID: 7164
		private string <<EMPTY_NAME>>;

		// Token: 0x04001BFD RID: 7165
		private string <<EMPTY_NAME>>;

		// Token: 0x04001BFE RID: 7166
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04001BFF RID: 7167
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04001C00 RID: 7168
		private EventString <<EMPTY_NAME>>;
	}
}
