using System;
using System.ComponentModel;
using System.Drawing.Design;
using System.Windows.Forms;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x02000419 RID: 1049
	internal class ListBoxProperty : ControlPropertyBase
	{
		// Token: 0x06004668 RID: 18024 RVA: 0x001F2CDE File Offset: 0x001F0EDE
		public ListBoxProperty(ControlHolder A_0) : base(A_0)
		{
			this.oOO_o._O. = 3;
			this.O_OoO.O___. = (CustomListBox)A_0.ChildControl;
		}

		// Token: 0x17000F2E RID: 3886
		// (get) Token: 0x06004669 RID: 18025 RVA: 0x001F2CFF File Offset: 0x001F0EFF
		// (set) Token: 0x0600466A RID: 18026 RVA: 0x001F2D0C File Offset: 0x001F0F0C
		[DefaultValue(2)]
		[Category("外观")]
		[MergableProperty(true)]
		[DisplayName("边框")]
		[o_oo_oOo__(0.4)]
		public BorderStyle BorderStyle
		{
			get
			{
				return this.O_OoO.O___..BorderStyle;
			}
			set
			{
				this.O_OoO.O___..BorderStyle = value;
			}
		}

		// Token: 0x17000F2F RID: 3887
		// (get) Token: 0x0600466B RID: 18027 RVA: 0x001F2D1A File Offset: 0x001F0F1A
		// (set) Token: 0x0600466C RID: 18028 RVA: 0x001F2D24 File Offset: 0x001F0F24
		[MergableProperty(false)]
		[o_oo_oOo__(1.0)]
		[DisplayName("自定义项目")]
		[Category("列表项目")]
		[Editor(typeof(o_0OO0oo), typeof(UITypeEditor))]
		public string ComboList
		{
			get
			{
				return this.o_o0OO_.o0.;
			}
			set
			{
				this.o_o0OO_.o0. = value;
				this.O_OoO.O___..Items.Clear();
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
						this.O_OoO.O___..Items.Add(array[i]);
					}
				}
			}
		}

		// Token: 0x17000F30 RID: 3888
		// (get) Token: 0x0600466D RID: 18029 RVA: 0x001F2D96 File Offset: 0x001F0F96
		// (set) Token: 0x0600466E RID: 18030 RVA: 0x001F2D9E File Offset: 0x001F0F9E
		[MergableProperty(false)]
		[o_oo_oOo__(3.0)]
		[DisplayName("显示列")]
		[Category("列表项目")]
		[TypeConverter(typeof(Oo00))]
		public string DisplayMember
		{
			get
			{
				return this.o0_o0o0.0.;
			}
			set
			{
				this.o0_o0o0.0. = value;
				if (Operators.CompareString(this.oO00_0O.OO_O., "", true) == 0)
				{
					this.oO00_0O.OO_O. = value;
				}
			}
		}

		// Token: 0x17000F31 RID: 3889
		// (get) Token: 0x0600466F RID: 18031 RVA: 0x001F2DC1 File Offset: 0x001F0FC1
		// (set) Token: 0x06004670 RID: 18032 RVA: 0x001F2DC9 File Offset: 0x001F0FC9
		[Category("列表项目")]
		[TypeConverter(typeof(Oo00))]
		[o_oo_oOo__(4.0)]
		[DisplayName("取值列")]
		[MergableProperty(false)]
		public string ValueMember
		{
			get
			{
				return this.oO00_0O.OO_O.;
			}
			set
			{
				this.oO00_0O.OO_O. = value;
				if (Operators.CompareString(this.o0_o0o0.0., "", true) == 0)
				{
					this.o0_o0o0.0. = value;
				}
			}
		}

		// Token: 0x17000F32 RID: 3890
		// (get) Token: 0x06004671 RID: 18033 RVA: 0x001F2DEC File Offset: 0x001F0FEC
		// (set) Token: 0x06004672 RID: 18034 RVA: 0x001F2DF4 File Offset: 0x001F0FF4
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
				return this.O0o_00.o_.;
			}
			set
			{
				this.O0o_00.o_. = value;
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

		// Token: 0x17000F33 RID: 3891
		// (get) Token: 0x06004673 RID: 18035 RVA: 0x001F2EB2 File Offset: 0x001F10B2
		// (set) Token: 0x06004674 RID: 18036 RVA: 0x001F2EBA File Offset: 0x001F10BA
		[MergableProperty(false)]
		[Category("列表项目")]
		[Description("下拉列表来自于数据表时，可用此属性设置过滤条件！")]
		[o_oo_oOo__(5.0)]
		[DisplayName("过滤条件")]
		[Editor(typeof(o_0_oOoOOoO_O), typeof(UITypeEditor))]
		public string DataFilter
		{
			get
			{
				return this.o.OoO0o0o__0O.;
			}
			set
			{
				this.o.OoO0o0o__0O. = value;
			}
		}

		// Token: 0x17000F34 RID: 3892
		// (get) Token: 0x06004675 RID: 18037 RVA: 0x001F2EC3 File Offset: 0x001F10C3
		// (set) Token: 0x06004676 RID: 18038 RVA: 0x001F2ED0 File Offset: 0x001F10D0
		[MergableProperty(true)]
		[o_oo_oOo__(6.0)]
		[DisplayName("多列显示")]
		[Category("列表项目")]
		[DefaultValue(false)]
		[Description("是否分多列显示项目。")]
		public bool MultiColumn
		{
			get
			{
				return this.O_OoO.O___..MultiColumn;
			}
			set
			{
				this.O_OoO.O___..MultiColumn = value;
			}
		}

		// Token: 0x17000F35 RID: 3893
		// (get) Token: 0x06004677 RID: 18039 RVA: 0x001F2EDE File Offset: 0x001F10DE
		// (set) Token: 0x06004678 RID: 18040 RVA: 0x001F2EEB File Offset: 0x001F10EB
		[DefaultValue(0)]
		[o_oo_oOo__(7.0)]
		[DisplayName("每列列宽")]
		[Category("列表项目")]
		[Description("设置多列显示时，各列的宽度。")]
		[MergableProperty(true)]
		public int ColumnWidth
		{
			get
			{
				return this.O_OoO.O___..ColumnWidth;
			}
			set
			{
				this.O_OoO.O___..ColumnWidth = value;
			}
		}

		// Token: 0x17000F36 RID: 3894
		// (get) Token: 0x06004679 RID: 18041 RVA: 0x001F2EF9 File Offset: 0x001F10F9
		// (set) Token: 0x0600467A RID: 18042 RVA: 0x001F2F06 File Offset: 0x001F1106
		[Description("项目间距，单位为像素。")]
		[o_oo_oOo__(7.0)]
		[DisplayName("项目间距")]
		[Category("列表项目")]
		[MergableProperty(true)]
		[DefaultValue(3)]
		public int ItemSpacing
		{
			get
			{
				return this.O_OoO.O___..ItemSpacing;
			}
			set
			{
				this.O_OoO.O___..ItemSpacing = value;
			}
		}

		// Token: 0x17000F37 RID: 3895
		// (get) Token: 0x0600467B RID: 18043 RVA: 0x001F2F14 File Offset: 0x001F1114
		// (set) Token: 0x0600467C RID: 18044 RVA: 0x001F2F1C File Offset: 0x001F111C
		[DisplayName("绑定到")]
		[MergableProperty(false)]
		[o_oo_oOo__(2.1)]
		[Category("基本")]
		[Editor(typeof(O000OO0__), typeof(UITypeEditor))]
		public string BindingField
		{
			get
			{
				return this.oOO_o._O.;
			}
			set
			{
				this.oOO_o._O. = value;
			}
		}

		// Token: 0x17000F38 RID: 3896
		// (get) Token: 0x0600467D RID: 18045 RVA: 0x001F2F25 File Offset: 0x001F1125
		// (set) Token: 0x0600467E RID: 18046 RVA: 0x001F2F2D File Offset: 0x001F112D
		[DisplayName("只读")]
		[o_oo_oOo__(2.3)]
		[MergableProperty(true)]
		[Description("是否禁止用户修改。")]
		[Category("基本")]
		[DefaultValue(0)]
		public BooleanEnum ReadOnly
		{
			get
			{
				return this.O_OoO.O___.;
			}
			set
			{
				this.O_OoO.O___. = value;
			}
		}

		// Token: 0x17000F39 RID: 3897
		// (get) Token: 0x0600467F RID: 18047 RVA: 0x001F2F36 File Offset: 0x001F1136
		// (set) Token: 0x06004680 RID: 18048 RVA: 0x001F2F3E File Offset: 0x001F113E
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[Description("选择不同项目后执行。")]
		[o_00__("0962")]
		[Category("事件")]
		[O0_O0O(true)]
		[o_oo_oOo__(0.1)]
		public EventString SelectedIndexChanged
		{
			get
			{
				return this.O_OoO.O___.;
			}
			set
			{
				this.O_OoO.O___. = value;
			}
		}

		// Token: 0x17000F3A RID: 3898
		// (get) Token: 0x06004681 RID: 18049 RVA: 0x001F2F47 File Offset: 0x001F1147
		// (set) Token: 0x06004682 RID: 18050 RVA: 0x001F2F4F File Offset: 0x001F114F
		[o_00__("0963")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[o_oo_oOo__(0.4)]
		[Description("格式化列表项目显示值的时候执行！")]
		[Category("事件")]
		[O0_O0O(true)]
		public EventString ListItemFormat
		{
			get
			{
				return this.o_o0OO_.o0.;
			}
			set
			{
				this.o_o0OO_.o0. = value;
			}
		}

		// Token: 0x04001C83 RID: 7299
		private CustomListBox <<EMPTY_NAME>>;

		// Token: 0x04001C84 RID: 7300
		private BooleanEnum <<EMPTY_NAME>>;

		// Token: 0x04001C85 RID: 7301
		private string <<EMPTY_NAME>>;

		// Token: 0x04001C86 RID: 7302
		private string <<EMPTY_NAME>>;

		// Token: 0x04001C87 RID: 7303
		private string <<EMPTY_NAME>>;

		// Token: 0x04001C88 RID: 7304
		private string <<EMPTY_NAME>>;

		// Token: 0x04001C89 RID: 7305
		private string <<EMPTY_NAME>>;

		// Token: 0x04001C8A RID: 7306
		private string <<EMPTY_NAME>>;

		// Token: 0x04001C8B RID: 7307
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04001C8C RID: 7308
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04001C8D RID: 7309
		private int <<EMPTY_NAME>>;
	}
}
