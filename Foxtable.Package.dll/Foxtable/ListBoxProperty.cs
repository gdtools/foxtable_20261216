using System;
using System.ComponentModel;
using System.Drawing.Design;
using System.Windows.Forms;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x02000409 RID: 1033
	internal class ListBoxProperty : ControlPropertyBase
	{
		// Token: 0x060043B9 RID: 17337 RVA: 0x001C2FF2 File Offset: 0x001C11F2
		public ListBoxProperty(ControlHolder A_0) : base(A_0)
		{
			this.oOO_o._O. = 3;
			this.O_OoO.O___. = (CustomListBox)A_0.ChildControl;
		}

		// Token: 0x17000F29 RID: 3881
		// (get) Token: 0x060043BA RID: 17338 RVA: 0x001C3013 File Offset: 0x001C1213
		// (set) Token: 0x060043BB RID: 17339 RVA: 0x001C3020 File Offset: 0x001C1220
		[o_oo_oOo__(0.4)]
		[MergableProperty(true)]
		[DisplayName("边框")]
		[Category("外观")]
		[DefaultValue(2)]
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

		// Token: 0x17000F2A RID: 3882
		// (get) Token: 0x060043BC RID: 17340 RVA: 0x001C302E File Offset: 0x001C122E
		// (set) Token: 0x060043BD RID: 17341 RVA: 0x001C3038 File Offset: 0x001C1238
		[Editor(typeof(o_0OO0oo), typeof(UITypeEditor))]
		[MergableProperty(false)]
		[Category("列表项目")]
		[DisplayName("自定义项目")]
		[o_oo_oOo__(1.0)]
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

		// Token: 0x17000F2B RID: 3883
		// (get) Token: 0x060043BE RID: 17342 RVA: 0x001C30AA File Offset: 0x001C12AA
		// (set) Token: 0x060043BF RID: 17343 RVA: 0x001C30B2 File Offset: 0x001C12B2
		[Category("列表项目")]
		[TypeConverter(typeof(Oo00))]
		[o_oo_oOo__(3.0)]
		[DisplayName("显示列")]
		[MergableProperty(false)]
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

		// Token: 0x17000F2C RID: 3884
		// (get) Token: 0x060043C0 RID: 17344 RVA: 0x001C30D5 File Offset: 0x001C12D5
		// (set) Token: 0x060043C1 RID: 17345 RVA: 0x001C30DD File Offset: 0x001C12DD
		[DisplayName("取值列")]
		[Category("列表项目")]
		[MergableProperty(false)]
		[TypeConverter(typeof(Oo00))]
		[o_oo_oOo__(4.0)]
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

		// Token: 0x17000F2D RID: 3885
		// (get) Token: 0x060043C2 RID: 17346 RVA: 0x001C3100 File Offset: 0x001C1300
		// (set) Token: 0x060043C3 RID: 17347 RVA: 0x001C3108 File Offset: 0x001C1308
		[Category("列表项目")]
		[o_oo_oOo__(2.0)]
		[MergableProperty(false)]
		[TypeConverter(typeof(o0_oO__O0__))]
		[Description("候选项目来源表")]
		[DisplayName("数据表")]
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

		// Token: 0x17000F2E RID: 3886
		// (get) Token: 0x060043C4 RID: 17348 RVA: 0x001C31C6 File Offset: 0x001C13C6
		// (set) Token: 0x060043C5 RID: 17349 RVA: 0x001C31CE File Offset: 0x001C13CE
		[MergableProperty(false)]
		[Description("下拉列表来自于数据表时，可用此属性设置过滤条件！")]
		[Editor(typeof(o_0_oOoOOoO_O), typeof(UITypeEditor))]
		[Category("列表项目")]
		[o_oo_oOo__(5.0)]
		[DisplayName("过滤条件")]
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

		// Token: 0x17000F2F RID: 3887
		// (get) Token: 0x060043C6 RID: 17350 RVA: 0x001C31D7 File Offset: 0x001C13D7
		// (set) Token: 0x060043C7 RID: 17351 RVA: 0x001C31E4 File Offset: 0x001C13E4
		[DisplayName("多列显示")]
		[o_oo_oOo__(6.0)]
		[MergableProperty(true)]
		[Description("是否分多列显示项目。")]
		[Category("列表项目")]
		[DefaultValue(false)]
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

		// Token: 0x17000F30 RID: 3888
		// (get) Token: 0x060043C8 RID: 17352 RVA: 0x001C31F2 File Offset: 0x001C13F2
		// (set) Token: 0x060043C9 RID: 17353 RVA: 0x001C31FF File Offset: 0x001C13FF
		[o_oo_oOo__(7.0)]
		[DefaultValue(0)]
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

		// Token: 0x17000F31 RID: 3889
		// (get) Token: 0x060043CA RID: 17354 RVA: 0x001C320D File Offset: 0x001C140D
		// (set) Token: 0x060043CB RID: 17355 RVA: 0x001C321A File Offset: 0x001C141A
		[Category("列表项目")]
		[DisplayName("项目间距")]
		[o_oo_oOo__(7.0)]
		[Description("项目间距，单位为像素。")]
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

		// Token: 0x17000F32 RID: 3890
		// (get) Token: 0x060043CC RID: 17356 RVA: 0x001C3228 File Offset: 0x001C1428
		// (set) Token: 0x060043CD RID: 17357 RVA: 0x001C3230 File Offset: 0x001C1430
		[MergableProperty(false)]
		[o_oo_oOo__(2.1)]
		[DisplayName("绑定到")]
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

		// Token: 0x17000F33 RID: 3891
		// (get) Token: 0x060043CE RID: 17358 RVA: 0x001C3239 File Offset: 0x001C1439
		// (set) Token: 0x060043CF RID: 17359 RVA: 0x001C3241 File Offset: 0x001C1441
		[Description("是否禁止用户修改。")]
		[o_oo_oOo__(2.3)]
		[DisplayName("只读")]
		[Category("基本")]
		[MergableProperty(true)]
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

		// Token: 0x17000F34 RID: 3892
		// (get) Token: 0x060043D0 RID: 17360 RVA: 0x001C324A File Offset: 0x001C144A
		// (set) Token: 0x060043D1 RID: 17361 RVA: 0x001C3252 File Offset: 0x001C1452
		[Category("事件")]
		[o_oo_oOo__(0.1)]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[Description("选择不同项目后执行。")]
		[o_00__("0962")]
		[O0_O0O(true)]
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

		// Token: 0x17000F35 RID: 3893
		// (get) Token: 0x060043D2 RID: 17362 RVA: 0x001C325B File Offset: 0x001C145B
		// (set) Token: 0x060043D3 RID: 17363 RVA: 0x001C3263 File Offset: 0x001C1463
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[Category("事件")]
		[Description("格式化列表项目显示值的时候执行！")]
		[o_oo_oOo__(0.4)]
		[o_00__("0963")]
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

		// Token: 0x04001BAE RID: 7086
		private CustomListBox <<EMPTY_NAME>>;

		// Token: 0x04001BAF RID: 7087
		private BooleanEnum <<EMPTY_NAME>>;

		// Token: 0x04001BB0 RID: 7088
		private string <<EMPTY_NAME>>;

		// Token: 0x04001BB1 RID: 7089
		private string <<EMPTY_NAME>>;

		// Token: 0x04001BB2 RID: 7090
		private string <<EMPTY_NAME>>;

		// Token: 0x04001BB3 RID: 7091
		private string <<EMPTY_NAME>>;

		// Token: 0x04001BB4 RID: 7092
		private string <<EMPTY_NAME>>;

		// Token: 0x04001BB5 RID: 7093
		private string <<EMPTY_NAME>>;

		// Token: 0x04001BB6 RID: 7094
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04001BB7 RID: 7095
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04001BB8 RID: 7096
		private int <<EMPTY_NAME>>;
	}
}
