using System;
using System.ComponentModel;
using System.Drawing.Design;
using System.Windows.Forms;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x020003FD RID: 1021
	internal class CheckedListBoxProperty : ControlPropertyBase
	{
		// Token: 0x0600421D RID: 16925 RVA: 0x001C16B9 File Offset: 0x001BF8B9
		public CheckedListBoxProperty(ControlHolder A_0) : base(A_0)
		{
			this.o0.OO0o_. = ',';
			this.o0.OO0o_. = (CheckedListBox)A_0.ChildControl;
		}

		// Token: 0x17000E60 RID: 3680
		// (get) Token: 0x0600421E RID: 16926 RVA: 0x001C16DB File Offset: 0x001BF8DB
		// (set) Token: 0x0600421F RID: 16927 RVA: 0x001C16E8 File Offset: 0x001BF8E8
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

		// Token: 0x17000E61 RID: 3681
		// (get) Token: 0x06004220 RID: 16928 RVA: 0x001C16F6 File Offset: 0x001BF8F6
		// (set) Token: 0x06004221 RID: 16929 RVA: 0x001C16FE File Offset: 0x001BF8FE
		[Category("基本")]
		[o_oo_oOo__(2.1)]
		[DisplayName("绑定到")]
		[Editor(typeof(O000OO0__), typeof(UITypeEditor))]
		[MergableProperty(false)]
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

		// Token: 0x17000E62 RID: 3682
		// (get) Token: 0x06004222 RID: 16930 RVA: 0x001C1707 File Offset: 0x001BF907
		// (set) Token: 0x06004223 RID: 16931 RVA: 0x001C170F File Offset: 0x001BF90F
		[DisplayName("只读")]
		[Category("基本")]
		[Description("是否禁止用户修改。")]
		[MergableProperty(true)]
		[o_oo_oOo__(2.3)]
		[DefaultValue(0)]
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

		// Token: 0x17000E63 RID: 3683
		// (get) Token: 0x06004224 RID: 16932 RVA: 0x001C1718 File Offset: 0x001BF918
		// (set) Token: 0x06004225 RID: 16933 RVA: 0x001C1720 File Offset: 0x001BF920
		[MergableProperty(false)]
		[o_oo_oOo__(1.0)]
		[DisplayName("自定义项目")]
		[Category("列表项目")]
		[Editor(typeof(o_0OO0oo), typeof(UITypeEditor))]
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

		// Token: 0x17000E64 RID: 3684
		// (get) Token: 0x06004226 RID: 16934 RVA: 0x001C1792 File Offset: 0x001BF992
		// (set) Token: 0x06004227 RID: 16935 RVA: 0x001C179A File Offset: 0x001BF99A
		[TypeConverter(typeof(Oo00))]
		[DisplayName("显示列")]
		[Category("列表项目")]
		[MergableProperty(false)]
		[o_oo_oOo__(3.0)]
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

		// Token: 0x17000E65 RID: 3685
		// (get) Token: 0x06004228 RID: 16936 RVA: 0x001C17BD File Offset: 0x001BF9BD
		// (set) Token: 0x06004229 RID: 16937 RVA: 0x001C17C5 File Offset: 0x001BF9C5
		[MergableProperty(false)]
		[o_oo_oOo__(4.0)]
		[DisplayName("取值列")]
		[Category("列表项目")]
		[TypeConverter(typeof(Oo00))]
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

		// Token: 0x17000E66 RID: 3686
		// (get) Token: 0x0600422A RID: 16938 RVA: 0x001C17E8 File Offset: 0x001BF9E8
		// (set) Token: 0x0600422B RID: 16939 RVA: 0x001C17F0 File Offset: 0x001BF9F0
		[TypeConverter(typeof(o0_oO__O0__))]
		[o_oo_oOo__(2.0)]
		[DisplayName("数据表")]
		[Category("列表项目")]
		[Description("候选项目来源表")]
		[MergableProperty(false)]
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

		// Token: 0x17000E67 RID: 3687
		// (get) Token: 0x0600422C RID: 16940 RVA: 0x001C18AE File Offset: 0x001BFAAE
		// (set) Token: 0x0600422D RID: 16941 RVA: 0x001C18B6 File Offset: 0x001BFAB6
		[Category("列表项目")]
		[Description("用于分隔值的符号")]
		[o_oo_oOo__(5.0)]
		[DisplayName("分隔符")]
		[MergableProperty(true)]
		[DefaultValue(',')]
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

		// Token: 0x17000E68 RID: 3688
		// (get) Token: 0x0600422E RID: 16942 RVA: 0x001C18BF File Offset: 0x001BFABF
		// (set) Token: 0x0600422F RID: 16943 RVA: 0x001C18C7 File Offset: 0x001BFAC7
		[DisplayName("过滤条件")]
		[Description("下拉列表来自于数据表时，可用此属性设置过滤条件！")]
		[MergableProperty(false)]
		[Editor(typeof(o_0_oOoOOoO_O), typeof(UITypeEditor))]
		[Category("列表项目")]
		[o_oo_oOo__(6.0)]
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

		// Token: 0x17000E69 RID: 3689
		// (get) Token: 0x06004230 RID: 16944 RVA: 0x001C18D0 File Offset: 0x001BFAD0
		// (set) Token: 0x06004231 RID: 16945 RVA: 0x001C18DD File Offset: 0x001BFADD
		[DefaultValue(false)]
		[Description("是否分多列显示项目。")]
		[o_oo_oOo__(7.0)]
		[MergableProperty(true)]
		[DisplayName("多列显示")]
		[Category("列表项目")]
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

		// Token: 0x17000E6A RID: 3690
		// (get) Token: 0x06004232 RID: 16946 RVA: 0x001C18EB File Offset: 0x001BFAEB
		// (set) Token: 0x06004233 RID: 16947 RVA: 0x001C18F8 File Offset: 0x001BFAF8
		[o_oo_oOo__(8.0)]
		[DefaultValue(0)]
		[DisplayName("每列列宽")]
		[MergableProperty(true)]
		[Category("列表项目")]
		[Description("设置多列显示时，各列的宽度。")]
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

		// Token: 0x17000E6B RID: 3691
		// (get) Token: 0x06004234 RID: 16948 RVA: 0x001C1906 File Offset: 0x001BFB06
		// (set) Token: 0x06004235 RID: 16949 RVA: 0x001C1913 File Offset: 0x001BFB13
		[o_oo_oOo__(9.0)]
		[MergableProperty(true)]
		[DisplayName("自动选中")]
		[Category("列表项目")]
		[DefaultValue(true)]
		[Description("复选框是否在首次单击某项时切换。")]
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

		// Token: 0x17000E6C RID: 3692
		// (get) Token: 0x06004236 RID: 16950 RVA: 0x001C1921 File Offset: 0x001BFB21
		// (set) Token: 0x06004237 RID: 16951 RVA: 0x001C1929 File Offset: 0x001BFB29
		[o_00__("0962")]
		[Description("选择不同项目后执行。")]
		[o_oo_oOo__(0.1)]
		[Category("事件")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[O0_O0O(true)]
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

		// Token: 0x17000E6D RID: 3693
		// (get) Token: 0x06004238 RID: 16952 RVA: 0x001C1932 File Offset: 0x001BFB32
		// (set) Token: 0x06004239 RID: 16953 RVA: 0x001C193A File Offset: 0x001BFB3A
		[o_00__("0965")]
		[Category("事件")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[Description("某一项目的选中状态将要改变时执行。")]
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

		// Token: 0x17000E6E RID: 3694
		// (get) Token: 0x0600423A RID: 16954 RVA: 0x001C1943 File Offset: 0x001BFB43
		// (set) Token: 0x0600423B RID: 16955 RVA: 0x001C194B File Offset: 0x001BFB4B
		[o_00__("0963")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[Description("格式化列表项目显示值的时候执行！")]
		[o_oo_oOo__(0.4)]
		[Category("事件")]
		[O0_O0O(true)]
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

		// Token: 0x04001B20 RID: 6944
		private CheckedListBox <<EMPTY_NAME>>;

		// Token: 0x04001B21 RID: 6945
		private BooleanEnum <<EMPTY_NAME>>;

		// Token: 0x04001B22 RID: 6946
		private string <<EMPTY_NAME>>;

		// Token: 0x04001B23 RID: 6947
		private char <<EMPTY_NAME>>;

		// Token: 0x04001B24 RID: 6948
		private string <<EMPTY_NAME>>;

		// Token: 0x04001B25 RID: 6949
		private string <<EMPTY_NAME>>;

		// Token: 0x04001B26 RID: 6950
		private string <<EMPTY_NAME>>;

		// Token: 0x04001B27 RID: 6951
		private string <<EMPTY_NAME>>;

		// Token: 0x04001B28 RID: 6952
		private string <<EMPTY_NAME>>;

		// Token: 0x04001B29 RID: 6953
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04001B2A RID: 6954
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04001B2B RID: 6955
		private EventString <<EMPTY_NAME>>;
	}
}
