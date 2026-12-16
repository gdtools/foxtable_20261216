using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using C1.Win.C1FlexGrid;
using C1.Win.C1Input;
using Foxtable.My.Resources;
using Foxtable.WinForm;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x02000316 RID: 790
	[ComVisible(true)]
	[o_00__("1375")]
	public class Col
	{
		// Token: 0x06002A99 RID: 10905 RVA: 0x0012E27B File Offset: 0x0012C47B
		internal Col(Table A_0, string A_1)
		{
			this.o0.0O_O_. = BooleanEnum.Default;
			this.Ooo.00_o_O_o. = 1;
			this.Oo.ooO. = BooleanEnum.Default;
			this.o.0ooo_. = BooleanEnum.Default;
			this.o0000_0O.0_. = BooleanEnum.Default;
			this.o0._o. = BooleanEnum.Default;
			this.Ooo.00_o_O_o. = A_0;
			this.Ooo.00_o_O_o. = A_1;
		}

		/// <summary>
		/// 列名
		/// </summary>
		// Token: 0x1700096A RID: 2410
		// (get) Token: 0x06002A9A RID: 10906 RVA: 0x0012E2BB File Offset: 0x0012C4BB
		[o_00__("0568")]
		public string Name
		{
			get
			{
				return this.Ooo.00_o_O_o.;
			}
		}

		/// <summary>
		/// 标题
		/// </summary>
		// Token: 0x1700096B RID: 2411
		// (get) Token: 0x06002A9B RID: 10907 RVA: 0x0012E2C4 File Offset: 0x0012C4C4
		// (set) Token: 0x06002A9C RID: 10908 RVA: 0x0012E358 File Offset: 0x0012C558
		[o_00__("0570")]
		public string Caption
		{
			get
			{
				string result;
				if (Operators.CompareString(this.Oo.ooO., "", true) > 0)
				{
					result = this.Oo.ooO.;
				}
				else if (Operators.CompareString(this.DataCol.Setting.Caption, "", true) > 0)
				{
					result = this.DataCol.Setting.Caption;
				}
				else if (Operators.CompareString(this.DataCol.BaseColumn.Caption, "", true) > 0)
				{
					result = this.DataCol.BaseColumn.Caption;
				}
				else
				{
					result = this.Ooo.00_o_O_o.;
				}
				return result;
			}
			set
			{
				this.Oo.ooO. = value;
			}
		}

		/// <summary>
		/// 在记录窗口显示的缩写标题
		/// </summary>
		// Token: 0x1700096C RID: 2412
		// (get) Token: 0x06002A9D RID: 10909 RVA: 0x0012E364 File Offset: 0x0012C564
		// (set) Token: 0x06002A9E RID: 10910 RVA: 0x0012E3BD File Offset: 0x0012C5BD
		[o_00__("2201")]
		public string ShortCaption
		{
			get
			{
				string result;
				if (Operators.CompareString(this.O.0oo., "", true) > 0)
				{
					result = this.O.0oo.;
				}
				else if (Operators.CompareString(this.DataCol.ShortCaption, "", true) > 0)
				{
					result = this.DataCol.ShortCaption;
				}
				else
				{
					result = this.Caption;
				}
				return result;
			}
			set
			{
				this.O.0oo. = value;
				if (this.Table.RecordGridVisible)
				{
					this.Table.o0OO0_O.oo..oo0.o00_0.();
				}
			}
		}

		/// <summary>
		/// 在记录窗口显示的行高倍数，默认为1
		/// </summary>
		// Token: 0x1700096D RID: 2413
		// (get) Token: 0x06002A9F RID: 10911 RVA: 0x0012E3E4 File Offset: 0x0012C5E4
		// (set) Token: 0x06002AA0 RID: 10912 RVA: 0x0012E410 File Offset: 0x0012C610
		[o_00__("2201")]
		public int RecordRowHeight
		{
			get
			{
				int result;
				if (this.Ooo.00_o_O_o. != 1)
				{
					result = this.Ooo.00_o_O_o.;
				}
				else
				{
					result = this.DataCol.RecordRowHeight;
				}
				return result;
			}
			set
			{
				this.Ooo.00_o_O_o. = value;
				if (this.Table.RecordGridVisible)
				{
					this.Table.o0OO0_O.oo..oo0.o00_0.();
				}
			}
		}

		/// <summary>
		/// 是否在记录窗口显示此列
		/// </summary>
		// Token: 0x1700096E RID: 2414
		// (get) Token: 0x06002AA1 RID: 10913 RVA: 0x0012E438 File Offset: 0x0012C638
		// (set) Token: 0x06002AA2 RID: 10914 RVA: 0x0012E47F File Offset: 0x0012C67F
		[o_00__("2201")]
		public bool ShowInRecordGrid
		{
			get
			{
				bool result;
				if (this.o0._o. == BooleanEnum.Default)
				{
					if (this.DataCol.ShowInRecordGrid == BooleanEnum.Default)
					{
						result = this.Visible;
					}
					else
					{
						result = (this.DataCol.ShowInRecordGrid == BooleanEnum.True);
					}
				}
				else
				{
					result = (this.o0._o. == BooleanEnum.True);
				}
				return result;
			}
			set
			{
				if (value)
				{
					this.o0._o. = BooleanEnum.True;
				}
				else
				{
					this.o0._o. = BooleanEnum.False;
				}
				if (this.Table.RecordGridVisible)
				{
					this.Table.o0OO0_O.oo..oo0.o00_0.();
				}
			}
		}

		/// <summary>
		/// 此Col对应的Datacol
		/// </summary>
		// Token: 0x1700096F RID: 2415
		// (get) Token: 0x06002AA3 RID: 10915 RVA: 0x0012E4B1 File Offset: 0x0012C6B1
		[o_00__("0571")]
		public DataCol DataCol
		{
			get
			{
				return this.Table.DataTable.DataCols[this.Ooo.00_o_O_o.];
			}
		}

		/// <summary>
		/// Table所属的DataTable
		/// </summary>
		// Token: 0x17000970 RID: 2416
		// (get) Token: 0x06002AA4 RID: 10916 RVA: 0x0012E4CE File Offset: 0x0012C6CE
		public DataTable DataTable
		{
			get
			{
				return this.Table.DataTable;
			}
		}

		/// <summary>
		/// 此Col所属的Table
		/// </summary>
		// Token: 0x17000971 RID: 2417
		// (get) Token: 0x06002AA5 RID: 10917 RVA: 0x0012E4DB File Offset: 0x0012C6DB
		public Table Table
		{
			get
			{
				return this.Ooo.00_o_O_o.;
			}
		}

		/// <summary>
		/// 列位置
		/// </summary>
		// Token: 0x17000972 RID: 2418
		// (get) Token: 0x06002AA6 RID: 10918 RVA: 0x0012E4E4 File Offset: 0x0012C6E4
		[o_00__("0569")]
		public int Index
		{
			get
			{
				int result;
				if (this.Ooo.00_o_O_o..foxGrid.Cols.Contains(this.Ooo.00_o_O_o.))
				{
					result = this.Ooo.00_o_O_o..foxGrid.Cols[this.Ooo.00_o_O_o.].Index - this.Ooo.00_o_O_o..foxGrid.Cols.Fixed;
				}
				else
				{
					result = -1;
				}
				return result;
			}
		}

		/// <summary>
		/// 是否可见
		/// </summary>
		// Token: 0x17000973 RID: 2419
		// (get) Token: 0x06002AA7 RID: 10919 RVA: 0x0012E54A File Offset: 0x0012C74A
		// (set) Token: 0x06002AA8 RID: 10920 RVA: 0x0012E56C File Offset: 0x0012C76C
		[o_00__("0572")]
		public bool Visible
		{
			get
			{
				return this.Ooo.00_o_O_o..foxGrid.Cols[this.Ooo.00_o_O_o.].Visible;
			}
			set
			{
				this.Ooo.00_o_O_o..foxGrid.Cols[this.Ooo.00_o_O_o.].Visible = value;
			}
		}

		/// <summary>
		/// 移动列
		/// </summary>
		/// <param name="Position">新的列位置</param>
		// Token: 0x06002AA9 RID: 10921 RVA: 0x0012E58F File Offset: 0x0012C78F
		[o_00__("0587")]
		public void Move(int Position)
		{
			this.Ooo.00_o_O_o..foxGrid.Cols[this.Ooo.00_o_O_o.].Move(Position + this.Ooo.00_o_O_o..foxGrid.Cols.Fixed);
		}

		/// <summary>
		/// 是否允许编辑列
		/// </summary>
		// Token: 0x17000974 RID: 2420
		// (get) Token: 0x06002AAA RID: 10922 RVA: 0x0012E5C8 File Offset: 0x0012C7C8
		// (set) Token: 0x06002AAB RID: 10923 RVA: 0x0012E5FB File Offset: 0x0012C7FB
		[o_00__("0573")]
		public bool AllowEdit
		{
			get
			{
				bool result;
				if (this.o0.0O_O_. == BooleanEnum.Default)
				{
					result = this.DataCol.AllowEdit;
				}
				else
				{
					result = (this.o0.0O_O_. == BooleanEnum.True);
				}
				return result;
			}
			set
			{
				if (value)
				{
					this.o0.0O_O_. = BooleanEnum.True;
				}
				else
				{
					this.o0.0O_O_. = BooleanEnum.False;
				}
				Main.O0.oOO00..o00.oOOo0oOo_. = true;
			}
		}

		/// <summary>
		/// 是否在合计模式下显示此列的合计
		/// </summary>
		// Token: 0x17000975 RID: 2421
		// (get) Token: 0x06002AAC RID: 10924 RVA: 0x0012E61B File Offset: 0x0012C81B
		// (set) Token: 0x06002AAD RID: 10925 RVA: 0x0012E623 File Offset: 0x0012C823
		[o_00__("2750")]
		public bool GrandTotal
		{
			get
			{
				return this.Ooo.00_o_O_o.;
			}
			set
			{
				this.Ooo.00_o_O_o. = value;
			}
		}

		// Token: 0x17000976 RID: 2422
		// (get) Token: 0x06002AAE RID: 10926 RVA: 0x0012E62C File Offset: 0x0012C82C
		// (set) Token: 0x06002AAF RID: 10927 RVA: 0x0012E634 File Offset: 0x0012C834
		[EditorBrowsable(EditorBrowsableState.Never)]
		public Dictionary<string, string> CodeDictonary
		{
			get
			{
				return this.o0.0O_O_.;
			}
			set
			{
				this.o0.0O_O_. = value;
			}
		}

		/// <summary>
		/// 代码项目
		/// </summary>
		// Token: 0x17000977 RID: 2423
		// (get) Token: 0x06002AB0 RID: 10928 RVA: 0x0012E63D File Offset: 0x0012C83D
		// (set) Token: 0x06002AB1 RID: 10929 RVA: 0x0012E645 File Offset: 0x0012C845
		[o_00__("2125")]
		public Dictionary<string, string> CodeDictionary
		{
			get
			{
				return this.o0.0O_O_.;
			}
			set
			{
				this.o0.0O_O_. = value;
			}
		}

		/// <summary>
		/// 数据字典
		/// </summary>
		// Token: 0x17000978 RID: 2424
		// (get) Token: 0x06002AB2 RID: 10930 RVA: 0x0012E64E File Offset: 0x0012C84E
		// (set) Token: 0x06002AB3 RID: 10931 RVA: 0x0012E670 File Offset: 0x0012C870
		[o_00__("1836")]
		public IDictionary DataMap
		{
			get
			{
				return this.Ooo.00_o_O_o..foxGrid.Cols[this.Ooo.00_o_O_o.].DataMap;
			}
			set
			{
				if (value != null)
				{
					this.Ooo.00_o_O_o..foxGrid.Cols[this.Ooo.00_o_O_o.].Editor = null;
				}
				else if (this.ImageMap == null & Operators.CompareString(this.ComboList, "", true) == 0)
				{
					this.OO.O00.();
				}
				this.Ooo.00_o_O_o..foxGrid.Cols[this.Ooo.00_o_O_o.].DataMap = value;
			}
		}

		// Token: 0x06002AB4 RID: 10932 RVA: 0x0012E6EC File Offset: 0x0012C8EC
		public void SetDataMap(object dataMap)
		{
			if (dataMap is MultiDataMap)
			{
				this.DataMap = ((MultiDataMap)dataMap).CreateDataMap();
				return;
			}
			if (dataMap is TableDataMap)
			{
				this.DataMap = ((TableDataMap)dataMap).CreateDataMap();
				return;
			}
			if (dataMap is DataMapJs)
			{
				this.DataMap = ((DataMapJs)dataMap).oo._o.;
			}
		}

		/// <summary>
		/// 图形字典
		/// </summary>
		// Token: 0x17000979 RID: 2425
		// (get) Token: 0x06002AB5 RID: 10933 RVA: 0x0012E746 File Offset: 0x0012C946
		// (set) Token: 0x06002AB6 RID: 10934 RVA: 0x0012E768 File Offset: 0x0012C968
		[o_00__("0583")]
		public IDictionary ImageMap
		{
			get
			{
				return this.Ooo.00_o_O_o..foxGrid.Cols[this.Ooo.00_o_O_o.].ImageMap;
			}
			set
			{
				if (value != null && value is ImageMap)
				{
					this.Ooo.00_o_O_o..foxGrid.Cols[this.Ooo.00_o_O_o.].Editor = null;
					this.Ooo.00_o_O_o..foxGrid.Cols[this.Ooo.00_o_O_o.].ImageMap = ((ImageMap)value).o_O_00O_.oO_.();
					if (Operators.CompareString(this.ComboList, "", true) == 0 & this.DataMap == null)
					{
						this.Ooo.00_o_O_o..foxGrid.Cols[this.Ooo.00_o_O_o.].ComboList = ((ImageMap)value).ImageKeys;
						return;
					}
				}
				else
				{
					this.Ooo.00_o_O_o..foxGrid.Cols[this.Ooo.00_o_O_o.].ImageMap = null;
					if (this.DataMap == null & Operators.CompareString(this.ComboList, "", true) == 0)
					{
						this.OO.O00.();
					}
				}
			}
		}

		// Token: 0x1700097A RID: 2426
		// (get) Token: 0x06002AB7 RID: 10935 RVA: 0x0012E865 File Offset: 0x0012CA65
		// (set) Token: 0x06002AB8 RID: 10936 RVA: 0x0012E870 File Offset: 0x0012CA70
		internal string DisplayMember
		{
			get
			{
				return this.o0OO.O_O.;
			}
			set
			{
				this.o0OO.O_O. = value;
				Column column = this.Ooo.00_o_O_o..foxGrid.Cols[this.Ooo.00_o_O_o.];
				if (column.Editor != null && column.Editor is OoO0OO)
				{
					((OoO0OO)column.Editor).O.o_oO0O_oO.(null);
					return;
				}
				if (column.Editor != null && column.Editor is o_OO__OOoO0O_)
				{
					((o_OO__OOoO0O_)column.Editor).ooo00o.O.(null);
				}
			}
		}

		// Token: 0x1700097B RID: 2427
		// (get) Token: 0x06002AB9 RID: 10937 RVA: 0x0012E8ED File Offset: 0x0012CAED
		// (set) Token: 0x06002ABA RID: 10938 RVA: 0x0012E8F8 File Offset: 0x0012CAF8
		internal string ValueMember
		{
			get
			{
				return this.o__.00_0OooO_0.;
			}
			set
			{
				this.o__.00_0OooO_0. = value;
				Column column = this.Ooo.00_o_O_o..foxGrid.Cols[this.Ooo.00_o_O_o.];
				if (column.Editor != null && column.Editor is OoO0OO)
				{
					((OoO0OO)column.Editor).o._O.(null);
					return;
				}
				if (column.Editor != null && column.Editor is o_OO__OOoO0O_)
				{
					((o_OO__OOoO0O_)column.Editor).OO_.o_0.(null);
				}
			}
		}

		// Token: 0x1700097C RID: 2428
		// (get) Token: 0x06002ABB RID: 10939 RVA: 0x0012E975 File Offset: 0x0012CB75
		// (set) Token: 0x06002ABC RID: 10940 RVA: 0x0012E980 File Offset: 0x0012CB80
		internal string DataFilter
		{
			get
			{
				return this.O___0O_._O.;
			}
			set
			{
				this.O___0O_._O. = value;
				Column column = this.Ooo.00_o_O_o..foxGrid.Cols[this.Ooo.00_o_O_o.];
				if (column.Editor != null && column.Editor is OoO0OO)
				{
					((DataView)((OoO0OO)column.Editor).O.0__O_.()).RowFilter = value;
					return;
				}
				if (column.Editor != null && column.Editor is o_OO__OOoO0O_)
				{
					((DataView)((o_OO__OOoO0O_)column.Editor).oo.o000_00o.()).RowFilter = value;
				}
			}
		}

		// Token: 0x1700097D RID: 2429
		// (get) Token: 0x06002ABD RID: 10941 RVA: 0x0012EA11 File Offset: 0x0012CC11
		// (set) Token: 0x06002ABE RID: 10942 RVA: 0x0012EA1C File Offset: 0x0012CC1C
		internal string DataSort
		{
			get
			{
				return this.o0_._.;
			}
			set
			{
				this.o0_._. = value;
				Column column = this.Ooo.00_o_O_o..foxGrid.Cols[this.Ooo.00_o_O_o.];
				if (column.Editor != null && column.Editor is OoO0OO)
				{
					((DataView)((OoO0OO)column.Editor).O.0__O_.()).Sort = value;
					return;
				}
				if (column.Editor != null && column.Editor is o_OO__OOoO0O_)
				{
					((DataView)((o_OO__OOoO0O_)column.Editor).oo.o000_00o.()).Sort = value;
				}
			}
		}

		// Token: 0x1700097E RID: 2430
		// (get) Token: 0x06002ABF RID: 10943 RVA: 0x0012EAAD File Offset: 0x0012CCAD
		// (set) Token: 0x06002AC0 RID: 10944 RVA: 0x0012EAB8 File Offset: 0x0012CCB8
		internal string DataSource
		{
			get
			{
				return this.o_0__._o0.;
			}
			set
			{
				this.o_0__._o0. = value;
				Column column = this.Ooo.00_o_O_o..foxGrid.Cols[this.Ooo.00_o_O_o.];
				if (Operators.CompareString(value, "", true) == 0)
				{
					if (column.Editor != null && column.Editor is OoO0OO)
					{
						if (((OoO0OO)column.Editor).O.0__O_.() != null)
						{
							column.Editor = O00O0_oo_.O.o0O_0.();
							return;
						}
					}
					else if (column.Editor != null && column.Editor is o_OO__OOoO0O_ && ((o_OO__OOoO0O_)column.Editor).oo.o000_00o.() != null)
					{
						column.Editor = O00O0_oo_.O.o0O_0.();
						return;
					}
				}
				else if (this.DataCol.ExtendColumnType == ExtendColumnTypeEnum.多值字段)
				{
					OoO0OO ooO0OO = new OoO0OO();
					ooO0OO.Oo_.0O.(this.DataCol.Separator);
					if (Operators.CompareString(this.DataSource, "", true) > 0 && O00O0_oo_.o0._OO.().Tables.Contains(this.DataSource))
					{
						DataTable dataTable = O00O0_oo_.o0._OO.().Tables[this.DataSource];
						if (Operators.CompareString(this.ValueMember, "", true) != 0 && dataTable.Columns.Contains(this.ValueMember) && Operators.CompareString(this.DisplayMember, "", true) != 0 && dataTable.Columns.Contains(this.DisplayMember))
						{
							DataView dataView = new DataView(O00O0_oo_.o0._OO.().Tables[this.DataSource], "", "", DataViewRowState.CurrentRows);
							try
							{
								dataView.Sort = this.DataSort;
								dataView.RowFilter = this.DataFilter;
								if (Operators.CompareString(this.DataSort, "", true) == 0)
								{
									dataView.Sort = this.ValueMember;
								}
								ooO0OO.o._O.(this.ValueMember);
								ooO0OO.O.o_oO0O_oO.(this.DisplayMember);
								ooO0OO.o._O.(dataView);
							}
							catch (Exception ex)
							{
								MessageBox.Show(string.Concat(new string[]
								{
									this.Table.Name,
									".",
									this.Name,
									"的列表项目设置出错，原因：",
									ex.Message
								}), "提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
							}
						}
					}
					if (ooO0OO.O.0__O_.() != null)
					{
						ooO0OO.o_o.0OO___oo.(this.AllowDirectType);
						ooO0OO.Oo_.0O.(this.DataCol.MultiColumn);
						ooO0OO.O.0oO0_o_o_.(this.DataCol.ColumnWidth);
						ooO0OO.O_0Oo.0.(this.DataCol.DropDownWidth);
						ooO0OO.O.o_oO0O_oO.(this.DataCol.DropDownHeight);
						ooO0OO.o._O.(this.DataCol.MaxDropDownItems);
						column.Editor = ooO0OO;
						return;
					}
				}
				else
				{
					o_OO__OOoO0O_ o_OO__OOoO0O_ = new o_OO__OOoO0O_();
					if (Operators.CompareString(this.DataSource, "", true) > 0 && O00O0_oo_.o0._OO.().Tables.Contains(this.DataSource))
					{
						DataTable dataTable2 = O00O0_oo_.o0._OO.().Tables[this.DataSource];
						if (Operators.CompareString(this.ValueMember, "", true) == 0 || !dataTable2.Columns.Contains(this.ValueMember) || Operators.CompareString(this.DisplayMember, "", true) == 0 || !dataTable2.Columns.Contains(this.DisplayMember))
						{
							o_OO__OOoO0O_.ooo00o.O.(null);
						}
						else
						{
							DataView dataView2 = new DataView(O00O0_oo_.o0._OO.().Tables[this.DataSource], "", "", DataViewRowState.CurrentRows);
							try
							{
								dataView2.RowFilter = this.DataFilter;
								if (Operators.CompareString(dataView2.RowFilter, "", true) > 0)
								{
									dataView2.RowFilter = dataView2.RowFilter + " And [" + this.ValueMember + "] Is Not Null";
								}
								else
								{
									dataView2.RowFilter = "[" + this.ValueMember + "] Is Not Null";
								}
								if (Operators.CompareString(this.DataSort, "", true) == 0)
								{
									dataView2.Sort = this.ValueMember;
								}
								else
								{
									dataView2.Sort = this.DataSort;
								}
								o_OO__OOoO0O_.OO_.o_0.(this.ValueMember);
								o_OO__OOoO0O_.ooo00o.O.(this.DisplayMember);
								o_OO__OOoO0O_.ooo00o.O.(dataView2);
							}
							catch (Exception ex2)
							{
								MessageBox.Show(string.Concat(new string[]
								{
									this.Table.Name,
									".",
									this.Name,
									"的列表项目设置出错，原因：",
									ex2.Message
								}), "提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
							}
						}
					}
					if (o_OO__OOoO0O_.oo.o000_00o.() != null)
					{
						o_OO__OOoO0O_.ooo00o.O.(this.AllowDirectType);
						o_OO__OOoO0O_.o0o_.oO.(this.DataCol.MultiColumn);
						o_OO__OOoO0O_.ooo00o.O.(this.DataCol.ColumnWidth);
						o_OO__OOoO0O_.OOoo_.o___o.(this.DataCol.DropDownWidth);
						o_OO__OOoO0O_.OO_._oO.(this.DataCol.DropDownHeight);
						o_OO__OOoO0O_.OO.oo0oooO.(this.DataCol.MaxDropDownItems);
						o_OO__OOoO0O_.O_0.0_o_00___.(this.DataCol.ItemSpacing);
						column.Editor = o_OO__OOoO0O_;
						if (this.AllowTypeAssistant && this.AllowDirectType)
						{
							o_OO__OOoO0O_.AutoCompleteSource = AutoCompleteSource.CustomSource;
							o_OO__OOoO0O_.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
							this.ResetAutoCompleteSource();
						}
					}
				}
			}
		}

		/// <summary>
		/// 列表项目
		/// </summary>
		// Token: 0x1700097F RID: 2431
		// (get) Token: 0x06002AC1 RID: 10945 RVA: 0x0012F034 File Offset: 0x0012D234
		// (set) Token: 0x06002AC2 RID: 10946 RVA: 0x0012F1AC File Offset: 0x0012D3AC
		[o_00__("0578")]
		public string ComboList
		{
			get
			{
				Column column = this.Ooo.00_o_O_o..foxGrid.Cols[this.Ooo.00_o_O_o.];
				if (column.Editor is OoO0OO)
				{
					OoO0OO ooO0OO = (OoO0OO)column.Editor;
					if (ooO0OO.O.0__O_.() == null)
					{
						string text = "";
						try
						{
							foreach (object value in ooO0OO.o_o.0OO___oo.())
							{
								string str = Conversions.ToString(value);
								if (Operators.CompareString(text, "", true) > 0)
								{
									text += "|";
								}
								text += str;
							}
						}
						finally
						{
							IEnumerator enumerator;
							if (enumerator is IDisposable)
							{
								(enumerator as IDisposable).Dispose();
							}
						}
						return text;
					}
				}
				else if (column.Editor is o_OO__OOoO0O_)
				{
					o_OO__OOoO0O_ o_OO__OOoO0O_ = (o_OO__OOoO0O_)column.Editor;
					if (o_OO__OOoO0O_.oo.o000_00o.() == null)
					{
						string text2 = "";
						try
						{
							foreach (object value2 in o_OO__OOoO0O_.oO_O_oO.O_0oO.())
							{
								string str2 = Conversions.ToString(value2);
								if (Operators.CompareString(text2, "", true) > 0)
								{
									text2 += "|";
								}
								text2 += str2;
							}
						}
						finally
						{
							IEnumerator enumerator2;
							if (enumerator2 is IDisposable)
							{
								(enumerator2 as IDisposable).Dispose();
							}
						}
						return text2;
					}
				}
				return null;
			}
			set
			{
				int num;
				int num4;
				object obj;
				try
				{
					IL_00:
					ProjectData.ClearProjectError();
					num = 1;
					IL_07:
					int num2 = 2;
					this.o.0_. = value;
					IL_10:
					num2 = 3;
					Column column = this.Ooo.00_o_O_o..foxGrid.Cols[this.Ooo.00_o_O_o.];
					IL_2E:
					num2 = 4;
					if (Operators.CompareString(value, "", true) != 0)
					{
						goto IL_E0;
					}
					IL_41:
					num2 = 5;
					if (column.Editor == null || !(column.Editor is OoO0OO))
					{
						goto IL_79;
					}
					IL_58:
					num2 = 6;
					if (((OoO0OO)column.Editor).O.0__O_.() != null)
					{
						goto IL_79;
					}
					IL_6C:
					num2 = 7;
					column.Editor = O00O0_oo_.O.o0O_0.();
					IL_79:
					num2 = 8;
					if (column.Editor == null || !(column.Editor is o_OO__OOoO0O_))
					{
						goto IL_B3;
					}
					IL_90:
					num2 = 9;
					if (((o_OO__OOoO0O_)column.Editor).oo.o000_00o.() != null)
					{
						goto IL_B3;
					}
					IL_A5:
					num2 = 10;
					column.Editor = O00O0_oo_.O.o0O_0.();
					IL_B3:
					num2 = 11;
					if (Operators.CompareString(column.ComboList, "", true) <= 0)
					{
						goto IL_3E1;
					}
					IL_CD:
					num2 = 12;
					column.ComboList = "";
					goto IL_3E1;
					IL_E0:
					num2 = 15;
					if (Operators.CompareString(value, "...", true) != 0)
					{
						goto IL_10E;
					}
					IL_F1:
					num2 = 16;
					column.Editor = null;
					IL_FB:
					num2 = 17;
					column.ComboList = "...";
					goto IL_3E1;
					IL_10E:
					num2 = 20;
					if (Operators.CompareString(value, "|...", true) != 0)
					{
						goto IL_13C;
					}
					IL_11F:
					num2 = 21;
					column.Editor = null;
					IL_129:
					num2 = 22;
					column.ComboList = "|...";
					goto IL_3E1;
					IL_13C:
					num2 = 24;
					if (this.DataCol.ExtendColumnType != ExtendColumnTypeEnum.多值字段)
					{
						goto IL_257;
					}
					IL_150:
					num2 = 25;
					if (!(column.Editor is OoO0OO))
					{
						goto IL_181;
					}
					IL_160:
					num2 = 26;
					OoO0OO ooO0OO = (OoO0OO)column.Editor;
					IL_170:
					num2 = 27;
					ooO0OO.o_o.0OO___oo.().Clear();
					goto IL_18B;
					IL_181:
					num2 = 29;
					ooO0OO = new OoO0OO();
					IL_18B:
					num2 = 30;
					ooO0OO.Oo_.0O.(this.DataCol.Separator);
					IL_1A0:
					num2 = 31;
					string[] items = value.Split(new char[]
					{
						'\n',
						'\r',
						'|'
					}, StringSplitOptions.RemoveEmptyEntries);
					IL_1BD:
					num2 = 32;
					ooO0OO.o_o.0OO___oo.().AddRange(items);
					IL_1CE:
					num2 = 33;
					ooO0OO.o_o.0OO___oo.(this.AllowDirectType);
					IL_1DE:
					num2 = 34;
					ooO0OO.Oo_.0O.(this.DataCol.MultiColumn);
					IL_1F3:
					num2 = 35;
					ooO0OO.O.0oO0_o_o_.(this.DataCol.ColumnWidth);
					IL_208:
					num2 = 36;
					ooO0OO.O_0Oo.0.(this.DataCol.DropDownWidth);
					IL_21D:
					num2 = 37;
					ooO0OO.O.o_oO0O_oO.(this.DataCol.DropDownHeight);
					IL_232:
					num2 = 38;
					ooO0OO.o._O.(this.DataCol.MaxDropDownItems);
					IL_247:
					num2 = 39;
					column.Editor = ooO0OO;
					goto IL_3E1;
					IL_257:
					num2 = 41;
					if (Operators.CompareString(value, "", true) != 0)
					{
						goto IL_295;
					}
					IL_268:
					num2 = 42;
					if (column.Editor == null || !(column.Editor is o_OO__OOoO0O_))
					{
						goto IL_3E1;
					}
					IL_286:
					num2 = 43;
					column.Editor = null;
					goto IL_3E1;
					IL_295:
					num2 = 45;
					if (!(column.Editor is o_OO__OOoO0O_))
					{
						goto IL_2C6;
					}
					IL_2A5:
					num2 = 46;
					o_OO__OOoO0O_ o_OO__OOoO0O_ = (o_OO__OOoO0O_)column.Editor;
					IL_2B5:
					num2 = 47;
					o_OO__OOoO0O_.oO_O_oO.O_0oO.().Clear();
					goto IL_2D0;
					IL_2C6:
					num2 = 49;
					o_OO__OOoO0O_ = new o_OO__OOoO0O_();
					IL_2D0:
					num2 = 50;
					string[] array = value.Split(new char[]
					{
						'\n',
						'\r',
						'|'
					}, StringSplitOptions.RemoveEmptyEntries);
					IL_2ED:
					num2 = 51;
					o_OO__OOoO0O_.oO_O_oO.O_0oO.().AddRange(array);
					IL_2FE:
					num2 = 52;
					if (!this.AllowTypeAssistant || !this.AllowDirectType)
					{
						goto IL_348;
					}
					IL_311:
					num2 = 53;
					o_OO__OOoO0O_.AutoCompleteSource = AutoCompleteSource.CustomSource;
					IL_31D:
					num2 = 54;
					o_OO__OOoO0O_.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
					IL_328:
					num2 = 55;
					o_OO__OOoO0O_.AutoCompleteCustomSource.Clear();
					IL_337:
					num2 = 56;
					o_OO__OOoO0O_.AutoCompleteCustomSource.AddRange(array);
					IL_348:
					num2 = 57;
					o_OO__OOoO0O_.ooo00o.O.(this.AllowDirectType);
					IL_358:
					num2 = 58;
					o_OO__OOoO0O_.o0o_.oO.(this.DataCol.MultiColumn);
					IL_36D:
					num2 = 59;
					o_OO__OOoO0O_.ooo00o.O.(this.DataCol.ColumnWidth);
					IL_382:
					num2 = 60;
					o_OO__OOoO0O_.OOoo_.o___o.(this.DataCol.DropDownWidth);
					IL_397:
					num2 = 61;
					o_OO__OOoO0O_.OO_._oO.(this.DataCol.DropDownHeight);
					IL_3AC:
					num2 = 62;
					o_OO__OOoO0O_.OO.oo0oooO.(this.DataCol.MaxDropDownItems);
					IL_3C1:
					num2 = 63;
					o_OO__OOoO0O_.O_0.0_o_00___.(this.DataCol.ItemSpacing);
					IL_3D6:
					num2 = 64;
					column.Editor = o_OO__OOoO0O_;
					IL_3E1:
					goto IL_537;
					IL_3E6:
					int num3 = num4 + 1;
					num4 = 0;
					@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num3);
					IL_4F8:
					goto IL_52C;
					IL_4FA:
					num4 = num2;
					@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num);
					IL_50A:;
				}
				catch when (endfilter(obj is Exception & num != 0 & num4 == 0))
				{
					Exception ex = (Exception)obj2;
					goto IL_4FA;
				}
				IL_52C:
				throw ProjectData.CreateProjectError(-2146828237);
				IL_537:
				if (num4 != 0)
				{
					ProjectData.ClearProjectError();
				}
			}
		}

		/// <summary>
		/// 是否允许用户输入非列表项目中的内容
		/// </summary>
		// Token: 0x17000980 RID: 2432
		// (get) Token: 0x06002AC3 RID: 10947 RVA: 0x0012F714 File Offset: 0x0012D914
		// (set) Token: 0x06002AC4 RID: 10948 RVA: 0x0012F747 File Offset: 0x0012D947
		[o_00__("1784")]
		public bool AllowDirectType
		{
			get
			{
				bool result;
				if (this.Oo.ooO. == BooleanEnum.Default)
				{
					result = this.DataCol.AllowEditValue;
				}
				else
				{
					result = (this.Oo.ooO. == BooleanEnum.True);
				}
				return result;
			}
			set
			{
				if (value)
				{
					this.Oo.ooO. = BooleanEnum.True;
					return;
				}
				this.Oo.ooO. = BooleanEnum.False;
			}
		}

		/// <summary>
		/// 是否开启输入助手
		/// </summary>
		// Token: 0x17000981 RID: 2433
		// (get) Token: 0x06002AC5 RID: 10949 RVA: 0x0012F75C File Offset: 0x0012D95C
		// (set) Token: 0x06002AC6 RID: 10950 RVA: 0x0012F78F File Offset: 0x0012D98F
		[o_00__("1785")]
		public bool AllowTypeAssistant
		{
			get
			{
				bool result;
				if (this.o.0ooo_. == BooleanEnum.Default)
				{
					result = this.DataCol.AutoComplete;
				}
				else
				{
					result = (this.o.0ooo_. == BooleanEnum.True);
				}
				return result;
			}
			set
			{
				if (value)
				{
					this.o.0ooo_. = BooleanEnum.True;
					return;
				}
				this.o.0ooo_. = BooleanEnum.False;
			}
		}

		/// <summary>
		/// 是否使用内置输入器
		/// </summary>
		// Token: 0x17000982 RID: 2434
		// (get) Token: 0x06002AC7 RID: 10951 RVA: 0x0012F7A4 File Offset: 0x0012D9A4
		// (set) Token: 0x06002AC8 RID: 10952 RVA: 0x0012F7D7 File Offset: 0x0012D9D7
		[o_00__("1783")]
		public bool UsetBuildInEditor
		{
			get
			{
				bool result;
				if (this.o0000_0O.0_. == BooleanEnum.Default)
				{
					result = this.DataCol.UsetBuildInEditor;
				}
				else
				{
					result = (this.o0000_0O.0_. == BooleanEnum.True);
				}
				return result;
			}
			set
			{
				if (value)
				{
					this.o0000_0O.0_. = BooleanEnum.True;
				}
				else
				{
					this.o0000_0O.0_. = BooleanEnum.False;
				}
				this.OO.O00.();
			}
		}

		// Token: 0x06002AC9 RID: 10953 RVA: 0x0012F7F4 File Offset: 0x0012D9F4
		public void ResetAutoCompleteSource()
		{
			Column column = this.Ooo.00_o_O_o..foxGrid.Cols[this.Ooo.00_o_O_o.];
			if (column.Editor != null && column.Editor is o_OO__OOoO0O_)
			{
				o_OO__OOoO0O_ o_OO__OOoO0O_ = (o_OO__OOoO0O_)column.Editor;
				if (o_OO__OOoO0O_.AutoCompleteMode != AutoCompleteMode.None)
				{
					List<string> list = new List<string>();
					o_OO__OOoO0O_.AutoCompleteCustomSource.Clear();
					if (o_OO__OOoO0O_.oo.o000_00o.() != null)
					{
						DataView dataView = (DataView)o_OO__OOoO0O_.oo.o000_00o.();
						int num = dataView.Count - 1;
						for (int i = 0; i <= num; i++)
						{
							if (!dataView[i].Row.IsNull(o_OO__OOoO0O_.ooo00o.O.()))
							{
								list.Add(dataView[i][o_OO__OOoO0O_.ooo00o.O.()].ToString());
							}
						}
					}
					else
					{
						try
						{
							foreach (object value in o_OO__OOoO0O_.oO_O_oO.O_0oO.())
							{
								string item = Conversions.ToString(value);
								list.Add(item);
							}
						}
						finally
						{
							IEnumerator enumerator;
							if (enumerator is IDisposable)
							{
								(enumerator as IDisposable).Dispose();
							}
						}
					}
					o_OO__OOoO0O_.AutoCompleteCustomSource.AddRange(list.ToArray());
				}
			}
		}

		/// <summary>
		/// 打开列窗口
		/// </summary>
		/// <param name="size">列窗口宽度</param>
		// Token: 0x06002ACA RID: 10954 RVA: 0x0012F934 File Offset: 0x0012DB34
		[o_00__("0585")]
		public void OpenWindow(int size = 0)
		{
			int num;
			int num4;
			object obj;
			try
			{
				IL_00:
				ProjectData.ClearProjectError();
				num = 1;
				IL_07:
				int num2 = 2;
				if (this.Name.StartsWith("~") || this.Name.IndexOf(".") >= 0)
				{
					goto IL_1AC;
				}
				IL_34:
				num2 = 4;
				if (this.Ooo.00_o_O_o. == null)
				{
					goto IL_58;
				}
				IL_3E:
				num2 = 5;
				if (this.Ooo.00_o_O_o..FindForm() != null)
				{
					goto IL_1AC;
				}
				IL_50:
				num2 = 8;
				this.CloseWindow();
				IL_58:
				num2 = 9;
				this.Ooo.00_o_O_o. = this.OO.O00.();
				IL_67:
				num2 = 10;
				if (this.Ooo.00_o_O_o. == null)
				{
					goto IL_1AC;
				}
				IL_75:
				num2 = 12;
				string text = this.Table.Name;
				IL_85:
				num2 = 13;
				if (text.IndexOf(".") <= 0)
				{
					goto IL_B0;
				}
				IL_97:
				num2 = 14;
				text = text.Substring(0, text.IndexOf("."));
				IL_B0:
				num2 = 15;
				O0_0_oO0 o0_0_oO;
				switch (this.DataCol.DockArea)
				{
				case DockAreaEnum.底:
					IL_D7:
					num2 = 17;
					o0_0_oO = ((ooOOoOoOo_O)Main.O0.oOO00..oO00_.O.().TabPages[text]).OOoo_O0__.00O.();
					break;
				case DockAreaEnum.左:
					IL_FD:
					num2 = 19;
					o0_0_oO = ((ooOOoOoOo_O)Main.O0.oOO00..oO00_.O.().TabPages[text]).O.oo.();
					break;
				case DockAreaEnum.上:
					IL_123:
					num2 = 21;
					o0_0_oO = ((ooOOoOoOo_O)Main.O0.oOO00..oO00_.O.().TabPages[text]).O.o0ooo_0_oo_.();
					break;
				default:
					IL_149:
					num2 = 23;
					o0_0_oO = ((ooOOoOoOo_O)Main.O0.oOO00..oO00_.O.().TabPages[text]).O0.0OO0_00o__.();
					break;
				}
				IL_16D:
				num2 = 25;
				if (size <= 0)
				{
					goto IL_17E;
				}
				IL_174:
				num2 = 26;
				o0_0_oO.oo_O0O.0_o_0__.(size);
				IL_17E:
				num2 = 27;
				o0_0_oO.O_.__.(this.Ooo.00_o_O_o., this.Caption, this.DataCol.DockTitle, this.Icon, this.DataCol, true);
				IL_1AC:
				goto IL_26E;
				IL_1B1:
				int num3 = num4 + 1;
				num4 = 0;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num3);
				IL_22F:
				goto IL_263;
				IL_231:
				num4 = num2;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num);
				IL_241:;
			}
			catch when (endfilter(obj is Exception & num != 0 & num4 == 0))
			{
				Exception ex = (Exception)obj2;
				goto IL_231;
			}
			IL_263:
			throw ProjectData.CreateProjectError(-2146828237);
			IL_26E:
			if (num4 != 0)
			{
				ProjectData.ClearProjectError();
			}
		}

		/// <summary>
		/// 关闭列窗口
		/// </summary>
		// Token: 0x06002ACB RID: 10955 RVA: 0x0012FBD4 File Offset: 0x0012DDD4
		[o_00__("0586")]
		public void CloseWindow()
		{
			if (this.Ooo.00_o_O_o. != null)
			{
				System.Windows.Forms.Control parent = this.Ooo.00_o_O_o..Parent;
				this.Ooo.00_o_O_o..DataBindings.Clear();
				while (parent != null && !(parent is FormPanel))
				{
					if (parent is O0_0_oO0)
					{
						((O0_0_oO0)parent).O_Oo____.o__.(this.Ooo.00_o_O_o.);
						break;
					}
					parent = parent.Parent;
				}
				this.Ooo.00_o_O_o..Dispose();
			}
		}

		/// <summary>
		/// 是否是日期时间列
		/// </summary>
		// Token: 0x06002ACC RID: 10956 RVA: 0x0012FC3F File Offset: 0x0012DE3F
		public bool IsDate()
		{
			return this.DataCol.IsDate;
		}

		/// <summary>
		/// 是否是数值列
		/// </summary>
		// Token: 0x06002ACD RID: 10957 RVA: 0x0012FC4C File Offset: 0x0012DE4C
		public bool IsNumeric()
		{
			return this.DataCol.IsNumeric;
		}

		/// <summary>
		/// 是否是逻辑列
		/// </summary>
		// Token: 0x06002ACE RID: 10958 RVA: 0x0012FC59 File Offset: 0x0012DE59
		public bool IsBoolean()
		{
			return this.DataCol.IsBoolean;
		}

		/// <summary>
		/// 是否是字符串列
		/// </summary>
		// Token: 0x06002ACF RID: 10959 RVA: 0x0012FC66 File Offset: 0x0012DE66
		public bool IsString()
		{
			return this.DataCol.IsString;
		}

		/// <summary>
		/// 设置图形字典后，是否同时显示图片和文本
		/// </summary>
		// Token: 0x17000983 RID: 2435
		// (get) Token: 0x06002AD0 RID: 10960 RVA: 0x0012FC73 File Offset: 0x0012DE73
		// (set) Token: 0x06002AD1 RID: 10961 RVA: 0x0012FC95 File Offset: 0x0012DE95
		[o_00__("0584")]
		public bool ImageAndText
		{
			get
			{
				return this.Table.foxGrid.Cols[this.Ooo.00_o_O_o.].ImageAndText;
			}
			set
			{
				this.Table.foxGrid.Cols[this.Ooo.00_o_O_o.].ImageAndText = value;
			}
		}

		// Token: 0x06002AD2 RID: 10962 RVA: 0x0012FCB8 File Offset: 0x0012DEB8
		internal void <<EMPTY_NAME>>(string A_0)
		{
			this.Ooo.00_o_O_o. = A_0;
		}

		// Token: 0x17000984 RID: 2436
		// (get) Token: 0x06002AD3 RID: 10963 RVA: 0x0012FCC1 File Offset: 0x0012DEC1
		internal string DataTableName
		{
			get
			{
				return this.Ooo.00_o_O_o..View.oo_Oo_Oo._oo.().TableName;
			}
		}

		// Token: 0x17000985 RID: 2437
		// (get) Token: 0x06002AD4 RID: 10964 RVA: 0x0012FCD8 File Offset: 0x0012DED8
		// (set) Token: 0x06002AD5 RID: 10965 RVA: 0x0012FCFA File Offset: 0x0012DEFA
		internal bool AllowMerging
		{
			get
			{
				return this.Ooo.00_o_O_o..foxGrid.Cols[this.Ooo.00_o_O_o.].AllowMerging;
			}
			set
			{
				this.Ooo.00_o_O_o..foxGrid.Cols[this.Ooo.00_o_O_o.].AllowMerging = value;
			}
		}

		// Token: 0x06002AD6 RID: 10966 RVA: 0x0012FD20 File Offset: 0x0012DF20
		internal bool <<EMPTY_NAME>>()
		{
			bool result;
			if (this.Table.TableType == TableTypeEnum.Normal && !this.Table.IsCopy)
			{
				if (this.Ooo.00_o_O_o..Cols[this.Ooo.00_o_O_o.].IsString() && this.DataCol.ExtendColumnType == ExtendColumnTypeEnum.无 && (this.Ooo.00_o_O_o..View.oo_Oo_Oo._oo.().Columns[this.Ooo.00_o_O_o.].MaxLength > 255 || this.Ooo.00_o_O_o..View.oo_Oo_Oo._oo.().Columns[this.Ooo.00_o_O_o.].MaxLength == -1))
				{
					result = true;
				}
				else if (this.Ooo.00_o_O_o..Cols[this.Ooo.00_o_O_o.].IsString() && this.DataCol.ExtendColumnType == ExtendColumnTypeEnum.图片)
				{
					result = true;
				}
				else if (this.Ooo.00_o_O_o..Cols[this.Ooo.00_o_O_o.].IsString() && this.DataCol.ExtendColumnType == ExtendColumnTypeEnum.多文件)
				{
					result = true;
				}
			}
			return result;
		}

		// Token: 0x06002AD7 RID: 10967 RVA: 0x0012FE2C File Offset: 0x0012E02C
		internal System.Windows.Forms.Control <<EMPTY_NAME>>()
		{
			int num2;
			System.Windows.Forms.Control result;
			int num4;
			object obj;
			try
			{
				IL_00:
				int num = 1;
				if (this.Ooo.00_o_O_o..TableType != TableTypeEnum.Normal || this.Ooo.00_o_O_o..IsCopy)
				{
					goto IL_2AD;
				}
				IL_22:
				ProjectData.ClearProjectError();
				num2 = 1;
				IL_29:
				num = 3;
				if (!this.IsString() || this.DataCol.ExtendColumnType != ExtendColumnTypeEnum.无 || (this.Ooo.00_o_O_o..View.oo_Oo_Oo._oo.().Columns[this.Ooo.00_o_O_o.].MaxLength <= 255 && this.Ooo.00_o_O_o..View.oo_Oo_Oo._oo.().Columns[this.Ooo.00_o_O_o.].MaxLength != -1))
				{
					goto IL_F6;
				}
				IL_9A:
				num = 4;
				oO_ oO_ = new oO_();
				IL_A3:
				num = 5;
				Font font = this.Table.Grid.Font;
				IL_B7:
				num = 6;
				oO_.Font = new Font("微软雅黑", font.Size + 1f);
				IL_D7:
				num = 7;
				oO_.O0OO0.oo.(this.Table, this.Ooo.00_o_O_o.);
				IL_EC:
				num = 8;
				result = oO_;
				goto IL_2B2;
				IL_F6:
				num = 9;
				if (!this.IsString() || this.DataCol.ExtendColumnType != ExtendColumnTypeEnum.图片)
				{
					goto IL_1D3;
				}
				IL_115:
				num = 10;
				PictureViewer pictureViewer = new PictureViewer();
				IL_11F:
				num = 11;
				pictureViewer.DataBindings.Add("ImageFiles", this.Table.View, this.Ooo.00_o_O_o.);
				IL_145:
				num = 12;
				pictureViewer.DataBindings[0].DataSourceUpdateMode = DataSourceUpdateMode.Never;
				IL_15B:
				num = 13;
				pictureViewer.AutoDownLoad = this.DataCol.AutoDownload;
				IL_170:
				num = 14;
				pictureViewer.AutoUpdate = this.DataCol.AutoUpdate;
				IL_185:
				num = 15;
				if (!this.DataCol.Remote)
				{
					goto IL_1B3;
				}
				IL_195:
				num = 16;
				if (this.DataCol.FTPClient != null)
				{
					goto IL_1B3;
				}
				IL_1A5:
				num = 17;
				this.DataCol.O0_o.0__o0O_.();
				IL_1B3:
				num = 18;
				pictureViewer.FTPclient = this.DataCol.FTPClient;
				IL_1C8:
				num = 19;
				result = pictureViewer;
				goto IL_2B2;
				IL_1D3:
				num = 20;
				if (!this.Ooo.00_o_O_o..Cols[this.Ooo.00_o_O_o.].IsString() || this.DataCol.ExtendColumnType != ExtendColumnTypeEnum.多文件)
				{
					goto IL_2AD;
				}
				IL_207:
				num = 21;
				FileManager fileManager = new FileManager();
				IL_211:
				num = 22;
				fileManager.DataBindings.Add("FileString", this.Table.View, this.Ooo.00_o_O_o.);
				IL_237:
				num = 23;
				fileManager.DataBindings[0].DataSourceUpdateMode = DataSourceUpdateMode.Never;
				IL_24D:
				num = 24;
				if (!this.DataCol.Remote)
				{
					goto IL_27B;
				}
				IL_25D:
				num = 25;
				if (this.DataCol.FTPClient != null)
				{
					goto IL_27B;
				}
				IL_26D:
				num = 26;
				this.DataCol.O0_o.0__o0O_.();
				IL_27B:
				num = 27;
				fileManager.FTPclient = this.DataCol.FTPClient;
				IL_290:
				num = 28;
				fileManager.AutoUpdate = this.DataCol.AutoUpdate;
				IL_2A5:
				num = 29;
				result = fileManager;
				goto IL_2B2;
				IL_2AD:
				num = 30;
				result = null;
				IL_2B2:
				goto IL_380;
				IL_2B7:
				int num3 = num4 + 1;
				num4 = 0;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num3);
				IL_341:
				goto IL_375;
				IL_343:
				num4 = num;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num2);
				IL_353:;
			}
			catch when (endfilter(obj is Exception & num2 != 0 & num4 == 0))
			{
				Exception ex = (Exception)obj2;
				goto IL_343;
			}
			IL_375:
			throw ProjectData.CreateProjectError(-2146828237);
			IL_380:
			if (num4 != 0)
			{
				ProjectData.ClearProjectError();
			}
			return result;
		}

		/// <summary>
		/// 设置下拉目录树
		/// </summary>
		// Token: 0x17000986 RID: 2438
		// (set) Token: 0x06002AD8 RID: 10968 RVA: 0x001301E0 File Offset: 0x0012E3E0
		[o_00__("2031")]
		public BuildInDropTree DropTree
		{
			set
			{
				Column column = this.Ooo.00_o_O_o..foxGrid.Cols[this.Ooo.00_o_O_o.];
				if (value == null)
				{
					if (column.Editor is BuildInDropTree)
					{
						column.Editor = null;
						this.OO.O00.();
						return;
					}
				}
				else
				{
					column.Editor = value;
					value.AllowEditValue = this.AllowDirectType;
				}
			}
		}

		// Token: 0x06002AD9 RID: 10969 RVA: 0x0013023C File Offset: 0x0012E43C
		internal void <<EMPTY_NAME>>()
		{
			int num;
			int num5;
			object obj;
			try
			{
				IL_00:
				ProjectData.ClearProjectError();
				num = 1;
				IL_07:
				int num2 = 2;
				Column column = this.Ooo.00_o_O_o..foxGrid.Cols[this.Ooo.00_o_O_o.];
				IL_25:
				num2 = 3;
				this.o0.0O_O_. = BooleanEnum.Default;
				IL_2E:
				num2 = 4;
				column.DataMap = null;
				IL_37:
				num2 = 5;
				column.ImageMap = null;
				IL_40:
				num2 = 6;
				column.Editor = null;
				IL_49:
				num2 = 7;
				column.EditMask = null;
				IL_52:
				num2 = 8;
				column.Format = null;
				IL_5B:
				num2 = 9;
				column.Editor = null;
				IL_65:
				num2 = 10;
				this.CodeDictonary = this.DataCol.OO._oOO0_OO.;
				IL_79:
				num2 = 11;
				if (this.DataCol.ExtendColumnType != ExtendColumnTypeEnum.时段)
				{
					goto IL_9D;
				}
				IL_8A:
				num2 = 12;
				column.Editor = O00O0_oo_.O.o0O_0.();
				goto IL_4A0;
				IL_9D:
				num2 = 14;
				if (this.DataCol.OO._oOO0_OO. != null)
				{
					goto IL_42E;
				}
				IL_B0:
				num2 = 15;
				this.DisplayMember = this.DataCol.DisplayMember;
				IL_C4:
				num2 = 16;
				this.ValueMember = this.DataCol.ValueMember;
				IL_D8:
				num2 = 17;
				this.DataFilter = this.DataCol.DataFilter;
				IL_EC:
				num2 = 18;
				this.DataSort = this.DataCol.DataSort;
				IL_100:
				num2 = 19;
				this.o_0__._o0. = "";
				IL_10E:
				num2 = 20;
				if (Operators.CompareString(this.DataCol.DataSource, "", true) <= 0)
				{
					goto IL_13E;
				}
				IL_12A:
				num2 = 21;
				this.DataSource = this.DataCol.DataSource;
				IL_13E:
				num2 = 22;
				if (column.Editor != null)
				{
					goto IL_3CF;
				}
				IL_14C:
				num2 = 23;
				BuildInDropTree buildInDropTree = null;
				IL_152:
				num2 = 24;
				if (Operators.CompareString(this.DataCol.TreeFile, "", true) <= 0 || Operators.CompareString(this.DataCol.TreeReceiveCols, "", true) <= 0)
				{
					goto IL_24A;
				}
				IL_18D:
				num2 = 25;
				string text = O0_0_O__.oo_0._0.(this.DataCol.TreeFile);
				IL_1A2:
				num2 = 26;
				if (OO_00oOO.FileSys.FileExists(text))
				{
					goto IL_21F;
				}
				IL_1B3:
				num2 = 27;
				MessageBox.Show(string.Concat(new string[]
				{
					"[",
					this.Table.DataTable.Name,
					"]的[",
					this.Name,
					"]调用的目录树文件\"",
					OO_00oOO.FileSys.GetName(text),
					"\"不存在！"
				}), "提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
				goto IL_2EC;
				IL_21F:
				num2 = 29;
				buildInDropTree = new BuildInDropTree(O0_0_O__.oo_0._0.(this.DataCol.TreeFile), this.DataCol.TreeReceiveCols, true);
				goto IL_2EC;
				IL_24A:
				num2 = 31;
				if (Operators.CompareString(this.DataCol.TreeSourceTable, "", true) <= 0 || Operators.CompareString(this.DataCol.TreeReceiveCols, "", true) <= 0 || Operators.CompareString(this.DataCol.TreeBuildCols, "", true) <= 0)
				{
					goto IL_2EC;
				}
				IL_29B:
				num2 = 32;
				buildInDropTree = new BuildInDropTree(this.DataCol.TreeSourceTable, this.DataCol.TreeBuildCols, this.DataCol.TreeSourceCols, this.DataCol.TreeReceiveCols, this.DataCol.TreePathSeparator, this.DataCol.TreeFilter, "");
				IL_2EC:
				num2 = 33;
				if (buildInDropTree == null)
				{
					goto IL_3CF;
				}
				IL_2F6:
				num2 = 34;
				if (this.DataCol.DropDownWidth <= 0)
				{
					goto IL_321;
				}
				IL_307:
				num2 = 35;
				buildInDropTree.o_o__o_0.0..Width = this.DataCol.DropDownWidth;
				IL_321:
				num2 = 36;
				if (this.DataCol.DropDownHeight <= 0)
				{
					goto IL_34C;
				}
				IL_332:
				num2 = 37;
				buildInDropTree.o_o__o_0.0..Height = this.DataCol.DropDownHeight;
				IL_34C:
				num2 = 38;
				buildInDropTree.o_o__o_0.0..o0ooo.0. = this.DataCol.TreePathSeparator;
				IL_366:
				num2 = 39;
				buildInDropTree.o_o__o_0.0..o_OoOo0.0_o. = this.DataCol.TreeContentSeparator;
				IL_380:
				num2 = 40;
				buildInDropTree.o_o__o_0.0..oOOo.oo0O. = this.DataCol.TreeSeparateContent;
				IL_39A:
				num2 = 41;
				buildInDropTree.AllowEditValue = this.AllowDirectType;
				IL_3AA:
				num2 = 42;
				buildInDropTree.Font = this.Table.Grid.Font;
				IL_3C4:
				num2 = 43;
				column.Editor = buildInDropTree;
				IL_3CF:
				num2 = 44;
				if (column.Editor != null)
				{
					goto IL_40A;
				}
				IL_3DA:
				num2 = 45;
				if (Operators.CompareString(this.DataCol.ComboList, "", true) <= 0)
				{
					goto IL_40A;
				}
				IL_3F6:
				num2 = 46;
				this.ComboList = this.DataCol.ComboList;
				IL_40A:
				num2 = 47;
				if (column.Editor == null)
				{
					goto IL_4A0;
				}
				IL_418:
				num2 = 48;
				this.DataCol.OO._oOO0_OO. = column.Editor;
				goto IL_4A0;
				IL_42E:
				num2 = 50;
				this.o0OO.O_O. = this.DataCol.DisplayMember;
				IL_442:
				num2 = 51;
				this.o__.00_0OooO_0. = this.DataCol.ValueMember;
				IL_456:
				num2 = 52;
				this.O___0O_._O. = this.DataCol.DataFilter;
				IL_46A:
				num2 = 53;
				this.o0_._. = this.DataCol.DataSort;
				IL_47E:
				num2 = 54;
				this.o_0__._o0. = "";
				IL_48C:
				num2 = 55;
				column.Editor = this.DataCol.OO._oOO0_OO.;
				IL_4A0:
				num2 = 56;
				if (!this.Ooo.00_o_O_o..Cols[this.Ooo.00_o_O_o.].IsBoolean())
				{
					goto IL_4D9;
				}
				IL_4C0:
				num2 = 57;
				column.Format = this.DataCol.BooleanFormat;
				goto IL_8D2;
				IL_4D9:
				num2 = 59;
				if (!this.Ooo.00_o_O_o..Cols[this.Ooo.00_o_O_o.].IsDate())
				{
					goto IL_512;
				}
				IL_4F9:
				num2 = 60;
				this.SetDateTimeFormat(this.DataCol.DateTimeFormat);
				goto IL_8D2;
				IL_512:
				num2 = 62;
				if ((this.DataCol.ExtendColumnType != ExtendColumnTypeEnum.图片 && this.DataCol.ExtendColumnType != ExtendColumnTypeEnum.文件 && this.DataCol.ExtendColumnType != ExtendColumnTypeEnum.多文件) || this.Ooo.00_o_O_o..View.oo_Oo_Oo._oo.().Columns[this.Ooo.00_o_O_o.].DataType != typeof(string))
				{
					goto IL_583;
				}
				IL_570:
				num2 = 63;
				column.ComboList = "|...";
				goto IL_8D2;
				IL_583:
				num2 = 65;
				if (this.DataCol.ExtendColumnType != ExtendColumnTypeEnum.色彩 || this.Ooo.00_o_O_o..View.oo_Oo_Oo._oo.().Columns[this.Ooo.00_o_O_o.].DataType != typeof(int))
				{
					goto IL_5D8;
				}
				IL_5C5:
				num2 = 66;
				column.ComboList = "...";
				goto IL_8D2;
				IL_5D8:
				num2 = 68;
				if ((this.DataCol.ExtendColumnType != ExtendColumnTypeEnum.邮件 && this.DataCol.ExtendColumnType != ExtendColumnTypeEnum.网址 && this.DataCol.ExtendColumnType != ExtendColumnTypeEnum.QQ && this.DataCol.ExtendColumnType != ExtendColumnTypeEnum.旺旺) || this.Ooo.00_o_O_o..View.oo_Oo_Oo._oo.().Columns[this.Ooo.00_o_O_o.].DataType != typeof(string))
				{
					goto IL_659;
				}
				IL_646:
				num2 = 69;
				column.ComboList = "|...";
				goto IL_8D2;
				IL_659:
				num2 = 71;
				if (!this.Ooo.00_o_O_o..Cols[this.Ooo.00_o_O_o.].IsNumeric() || this.DataCol.ExtendColumnType == ExtendColumnTypeEnum.时段)
				{
					goto IL_8BE;
				}
				IL_68D:
				num2 = 72;
				string text2 = "";
				IL_697:
				num2 = 73;
				if (!this.DataCol.ShowCurrencySymbol)
				{
					goto IL_6D3;
				}
				IL_6A7:
				num2 = 74;
				text2 = this.DataCol.CurrencySymbol;
				IL_6B7:
				num2 = 75;
				if (Operators.CompareString(text2, "", true) != 0)
				{
					goto IL_6D3;
				}
				IL_6C9:
				num2 = 76;
				text2 = "￥";
				IL_6D3:
				num2 = 77;
				if (!this.DataCol.ThousandSeparator)
				{
					goto IL_72D;
				}
				IL_6E3:
				num2 = 78;
				if (this.DataCol.FixedDigits != 0)
				{
					goto IL_706;
				}
				IL_6F3:
				num2 = 79;
				text2 += "#,0";
				goto IL_76E;
				IL_706:
				num2 = 81;
				text2 = text2 + new string('0', this.DataCol.FixedDigits - 1) + ",0)";
				goto IL_76E;
				IL_72D:
				num2 = 83;
				if (this.DataCol.FixedDigits != 0)
				{
					goto IL_750;
				}
				IL_73D:
				num2 = 84;
				text2 += "#0";
				goto IL_76E;
				IL_750:
				num2 = 86;
				text2 += new string('0', this.DataCol.FixedDigits);
				IL_76E:
				num2 = 87;
				if (!(column.DataType == typeof(float) | column.DataType == typeof(double)) && column.DataType != typeof(decimal))
				{
					goto IL_85F;
				}
				IL_7AD:
				num2 = 88;
				if (this.DataCol.Decimals <= 0)
				{
					goto IL_85F;
				}
				IL_7C1:
				num2 = 89;
				if (!this.DataCol.FixedDecimals)
				{
					goto IL_83C;
				}
				IL_7D1:
				num2 = 90;
				if (!this.DataCol.PercentStyle)
				{
					goto IL_817;
				}
				IL_7E1:
				num2 = 91;
				int num3 = this.DataCol.Decimals - 2;
				IL_7F3:
				num2 = 92;
				if (num3 <= 0)
				{
					goto IL_85F;
				}
				IL_7FB:
				num2 = 93;
				text2 = text2 + "." + new string('0', num3);
				goto IL_85F;
				IL_817:
				num2 = 95;
				text2 = text2 + "." + new string('0', this.DataCol.Decimals);
				goto IL_85F;
				IL_83C:
				num2 = 97;
				text2 = text2 + "." + new string('#', this.DataCol.Decimals);
				IL_85F:
				num2 = 98;
				if (!this.DataCol.PercentStyle)
				{
					goto IL_880;
				}
				IL_86F:
				num2 = 99;
				text2 += "%";
				IL_880:
				num2 = 100;
				if (!this.UsetBuildInEditor)
				{
					goto IL_8B1;
				}
				IL_88B:
				num2 = 101;
				column.Editor = O00O0_oo_.O.o0O_0.();
				IL_899:
				num2 = 102;
				((Oo_o0OO_0O_)column.Editor).CustomFormat = "";
				IL_8B1:
				num2 = 103;
				column.Format = text2;
				goto IL_8D2;
				IL_8BE:
				num2 = 105;
				column.EditMask = this.DataCol.EditMask;
				IL_8D2:
				num2 = 106;
				if (this.DataCol.ExtendColumnType == ExtendColumnTypeEnum.多值字段)
				{
					goto IL_947;
				}
				IL_8E3:
				num2 = 107;
				column.DataMap = this.DataCol.DataDictionary;
				IL_8F7:
				num2 = 108;
				column.ImageMap = this.DataCol.imageDictionary;
				IL_90B:
				num2 = 109;
				if (!(Operators.CompareString(this.DataCol.ComboList, "", true) == 0 & column.ImageMap != null))
				{
					goto IL_947;
				}
				IL_933:
				num2 = 110;
				column.ComboList = this.DataCol.imageValues;
				IL_947:
				num2 = 111;
				this.TextAlign = this.DataCol.TextAlign;
				IL_95B:
				num2 = 112;
				this.TextAlignFixed = this.DataCol.TextAlignFixed;
				IL_96F:
				num2 = 113;
				if (column.Editor != null || Operators.CompareString(column.ComboList, "", true) != 0 || column.DataMap != null || column.ImageMap != null || column.DataType == typeof(bool))
				{
					goto IL_9BD;
				}
				IL_9AF:
				num2 = 114;
				column.Editor = O00O0_oo_.O.o0O_0.();
				IL_9BD:
				num2 = 115;
				if (column.ImageMap == null)
				{
					goto IL_9DE;
				}
				IL_9C8:
				num2 = 116;
				column.ImageAndText = this.DataCol.ImageAndText;
				goto IL_9E8;
				IL_9DE:
				num2 = 118;
				column.ImageAndText = true;
				IL_9E8:
				goto IL_C16;
				IL_9ED:
				int num4 = num5 + 1;
				num5 = 0;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num4);
				IL_BD7:
				goto IL_C0B;
				IL_BD9:
				num5 = num2;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num);
				IL_BE9:;
			}
			catch when (endfilter(obj is Exception & num != 0 & num5 == 0))
			{
				Exception ex = (Exception)obj2;
				goto IL_BD9;
			}
			IL_C0B:
			throw ProjectData.CreateProjectError(-2146828237);
			IL_C16:
			if (num5 != 0)
			{
				ProjectData.ClearProjectError();
			}
		}

		/// <summary>
		/// 设置列中数据对齐方式
		/// </summary>
		// Token: 0x17000987 RID: 2439
		// (get) Token: 0x06002ADA RID: 10970 RVA: 0x00130E84 File Offset: 0x0012F084
		// (set) Token: 0x06002ADB RID: 10971 RVA: 0x00130ED0 File Offset: 0x0012F0D0
		[o_00__("1786")]
		public TextAlignEnum TextAlign
		{
			get
			{
				TextAlignEnum textAlign = this.Ooo.00_o_O_o..foxGrid.Cols[this.Ooo.00_o_O_o.].TextAlign;
				TextAlignEnum result;
				if (textAlign != TextAlignEnum.LeftCenter)
				{
					if (textAlign != TextAlignEnum.CenterCenter)
					{
						if (textAlign != TextAlignEnum.RightCenter)
						{
							result = TextAlignEnum.Default;
						}
						else
						{
							result = TextAlignEnum.Right;
						}
					}
					else
					{
						result = TextAlignEnum.Center;
					}
				}
				else
				{
					result = TextAlignEnum.Left;
				}
				return result;
			}
			set
			{
				if (!this.Table.GridTreeVisible || Operators.CompareString(this.Table.O.__Oo0_0., this.Ooo.00_o_O_o., true) != 0 || value == TextAlignEnum.Left)
				{
					Column column = this.Ooo.00_o_O_o..foxGrid.Cols[this.Ooo.00_o_O_o.];
					switch (value)
					{
					case TextAlignEnum.Default:
						if (column.DataType == typeof(string) || column.DataType == typeof(DateTime) || column.DataType == typeof(bool))
						{
							column.TextAlign = TextAlignEnum.LeftCenter;
							return;
						}
						if (this.DataCol.ExtendColumnType == ExtendColumnTypeEnum.时段)
						{
							column.TextAlign = TextAlignEnum.LeftCenter;
							return;
						}
						column.TextAlign = TextAlignEnum.RightCenter;
						return;
					case TextAlignEnum.Left:
						column.TextAlign = TextAlignEnum.LeftCenter;
						return;
					case TextAlignEnum.Center:
						column.TextAlign = TextAlignEnum.CenterCenter;
						return;
					case TextAlignEnum.Right:
						column.TextAlign = TextAlignEnum.RightCenter;
						break;
					default:
						return;
					}
				}
			}
		}

		/// <summary>
		/// 设置列标题对齐方式
		/// </summary>
		// Token: 0x17000988 RID: 2440
		// (get) Token: 0x06002ADC RID: 10972 RVA: 0x00130FB4 File Offset: 0x0012F1B4
		// (set) Token: 0x06002ADD RID: 10973 RVA: 0x00131000 File Offset: 0x0012F200
		[o_00__("1787")]
		public TextAlignEnum TextAlignFixed
		{
			get
			{
				TextAlignEnum textAlignFixed = this.Ooo.00_o_O_o..foxGrid.Cols[this.Ooo.00_o_O_o.].TextAlignFixed;
				TextAlignEnum result;
				if (textAlignFixed != TextAlignEnum.LeftCenter)
				{
					if (textAlignFixed != TextAlignEnum.CenterCenter)
					{
						if (textAlignFixed != TextAlignEnum.RightCenter)
						{
							result = TextAlignEnum.Default;
						}
						else
						{
							result = TextAlignEnum.Right;
						}
					}
					else
					{
						result = TextAlignEnum.Center;
					}
				}
				else
				{
					result = TextAlignEnum.Left;
				}
				return result;
			}
			set
			{
				Column column = this.Ooo.00_o_O_o..foxGrid.Cols[this.Ooo.00_o_O_o.];
				switch (value)
				{
				case TextAlignEnum.Default:
				case TextAlignEnum.Center:
					column.TextAlignFixed = TextAlignEnum.CenterCenter;
					return;
				case TextAlignEnum.Left:
					column.TextAlignFixed = TextAlignEnum.LeftCenter;
					return;
				case TextAlignEnum.Right:
					column.TextAlignFixed = TextAlignEnum.RightCenter;
					return;
				default:
					return;
				}
			}
		}

		// Token: 0x06002ADE RID: 10974 RVA: 0x0013105C File Offset: 0x0012F25C
		private void <<EMPTY_NAME>>()
		{
			Column column = this.Ooo.00_o_O_o..foxGrid.Cols[this.Ooo.00_o_O_o.];
			if (this.Ooo.00_o_O_o..Cols[this.Ooo.00_o_O_o.].IsDate())
			{
				switch (this.DataCol.DateTimeFormat)
				{
				case DateTimeFormatEnum.Date:
					if (this.UsetBuildInEditor)
					{
						column.Editor = O00O0_oo_.oO_0_O.0OoOo.();
					}
					else
					{
						column.Editor = O00O0_oo_.O.o0O_0.();
					}
					break;
				case DateTimeFormatEnum.Time:
					column.Editor = O00O0_oo_.O.o0O_0.();
					break;
				case DateTimeFormatEnum.LongTime:
					column.Editor = O00O0_oo_.O.o0O_0.();
					break;
				}
			}
			else if (this.Ooo.00_o_O_o..Cols[this.Ooo.00_o_O_o.].IsNumeric() && this.UsetBuildInEditor)
			{
				column.Editor = O00O0_oo_.O.o0O_0.();
			}
			if (column.Editor == null && Operators.CompareString(column.ComboList, "", true) == 0 && column.DataType != typeof(bool))
			{
				column.Editor = O00O0_oo_.O.o0O_0.();
			}
		}

		// Token: 0x17000989 RID: 2441
		// (get) Token: 0x06002ADF RID: 10975 RVA: 0x00131168 File Offset: 0x0012F368
		private Image Icon
		{
			get
			{
				Image image = null;
				if (Operators.CompareString(this.DataCol.CustomImage, "", true) > 0)
				{
					image = OO_00oOO.GetImage(this.DataCol.CustomImage);
				}
				Image result;
				if (image != null)
				{
					result = image;
				}
				else
				{
					if (this.Ooo.00_o_O_o. != null)
					{
						if (this.Ooo.00_o_O_o. is oO_)
						{
							return a.Text.ToBitmap();
						}
						if (this.Ooo.00_o_O_o. is PictureViewer)
						{
							return a.Oo_._0_00__o0.().ToBitmap();
						}
						if (this.Ooo.00_o_O_o. is FileManager)
						{
							return a.oo.OOoO0.().ToBitmap();
						}
					}
					result = null;
				}
				return result;
			}
		}

		/// <summary>
		/// 列宽
		/// </summary>
		// Token: 0x1700098A RID: 2442
		// (get) Token: 0x06002AE0 RID: 10976 RVA: 0x00131201 File Offset: 0x0012F401
		// (set) Token: 0x06002AE1 RID: 10977 RVA: 0x00131223 File Offset: 0x0012F423
		[o_00__("0566")]
		public int Width
		{
			get
			{
				return this.Ooo.00_o_O_o..foxGrid.Cols[this.Ooo.00_o_O_o.].Width;
			}
			set
			{
				this.Ooo.00_o_O_o..foxGrid.Cols[this.Ooo.00_o_O_o.].Width = value;
			}
		}

		/// <summary>
		/// 以毫米为单位的列宽
		/// </summary>
		// Token: 0x1700098B RID: 2443
		// (get) Token: 0x06002AE2 RID: 10978 RVA: 0x00131248 File Offset: 0x0012F448
		// (set) Token: 0x06002AE3 RID: 10979 RVA: 0x001312C6 File Offset: 0x0012F4C6
		[o_00__("0567")]
		public double PrintWidth
		{
			get
			{
				double result;
				if (this.Visible)
				{
					result = (double)((float)this.Ooo.00_o_O_o..foxGrid.Cols[this.Ooo.00_o_O_o.].WidthDisplay / SysInfo.ScreenDpiX) * 25.4;
				}
				else
				{
					result = (double)((float)this.Ooo.00_o_O_o..foxGrid.Cols[this.Ooo.00_o_O_o.].Width / SysInfo.ScreenDpiX) * 25.4;
				}
				return result;
			}
			set
			{
				this.Ooo.00_o_O_o..foxGrid.Cols[this.Ooo.00_o_O_o.].Width = (int)Math.Round((double)SysInfo.ScreenDpiX / 25.4 * value);
			}
		}

		// Token: 0x06002AE4 RID: 10980 RVA: 0x00131300 File Offset: 0x0012F500
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void SetDateTimeFormat(DateTimeFormatEnum format)
		{
			Column column = this.Ooo.00_o_O_o..foxGrid.Cols[this.Ooo.00_o_O_o.];
			switch (format)
			{
			case DateTimeFormatEnum.Date:
				column.Format = "yyyy-MM-dd";
				column.EditMask = "0000-00-00";
				if (Operators.CompareString(column.ComboList, "", true) == 0)
				{
					if (this.UsetBuildInEditor)
					{
						column.Editor = O00O0_oo_.oO_0_O.0OoOo.();
						return;
					}
					column.Editor = O00O0_oo_.O.o0O_0.();
					return;
				}
				break;
			case DateTimeFormatEnum.Time:
				column.Format = "HH:mm";
				column.EditMask = "00:00";
				if (Operators.CompareString(column.ComboList, "", true) == 0)
				{
					column.Editor = O00O0_oo_.O.o0O_0.();
					return;
				}
				break;
			case DateTimeFormatEnum.LongTime:
				column.Format = "HH:mm:ss";
				column.EditMask = "00:00:00";
				if (Operators.CompareString(column.ComboList, "", true) == 0)
				{
					column.Editor = O00O0_oo_.O.o0O_0.();
					return;
				}
				break;
			case DateTimeFormatEnum.DateTime:
				column.Format = "yyyy-MM-dd HH:mm";
				column.EditMask = "0000-00-00 00:00";
				if (Operators.CompareString(column.ComboList, "", true) == 0)
				{
					if (this.UsetBuildInEditor)
					{
						column.Editor = O00O0_oo_.O.o0O_0.();
						return;
					}
					column.Editor = O00O0_oo_.O.o0O_0.();
					return;
				}
				break;
			case DateTimeFormatEnum.DateLongTime:
				column.Format = "yyyy-MM-dd HH:mm:ss";
				column.EditMask = "0000-00-00 00:00:00";
				if (Operators.CompareString(column.ComboList, "", true) == 0)
				{
					if (this.UsetBuildInEditor)
					{
						column.Editor = O00O0_oo_.O.o0O_0.();
						return;
					}
					column.Editor = O00O0_oo_.O.o0O_0.();
				}
				break;
			default:
				return;
			}
		}

		/// <summary>
		/// 下拉窗口
		/// </summary>
		// Token: 0x1700098C RID: 2444
		// (get) Token: 0x06002AE5 RID: 10981 RVA: 0x00131493 File Offset: 0x0012F693
		// (set) Token: 0x06002AE6 RID: 10982 RVA: 0x0013149C File Offset: 0x0012F69C
		[o_00__("2115")]
		public string DropForm
		{
			get
			{
				return this.o_O.o_o_o_.;
			}
			set
			{
				this.o_O.o_o_o_. = value;
				if (Operators.CompareString(value, "", true) == 0)
				{
					Column column = this.Table.foxGrid.Cols[this.Name];
					if (column.Editor != null && column.Editor is OoOO_O__oo)
					{
						((OoOO_O__oo)column.Editor).DropDownForm.Controls.Clear();
						column.Editor = null;
					}
					this.OO.O00.();
					return;
				}
				if (Operators.CompareString(value, "", true) > 0)
				{
					if (Conversions.ToInteger(OO_00oOO.Forms[value].oOOo0OOO_o_.O0.["Type"]) != 233)
					{
						MessageBox.Show(value + "\"不能作为下拉窗口使用！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
						return;
					}
					Column column2 = this.Table.foxGrid.Cols[this.Name];
					OoOO_O__oo ooOO_O__oo = null;
					if (column2.Editor != null && column2.Editor is OoOO_O__oo)
					{
						ooOO_O__oo = (OoOO_O__oo)column2.Editor;
					}
					if (ooOO_O__oo == null)
					{
						ooOO_O__oo = new OoOO_O__oo();
					}
					ooOO_O__oo.O_.0_0OoO0_.(value);
					column2.Editor = ooOO_O__oo;
					ooOO_O__oo.OoOOo0OO.0_oO.(this.AllowDirectType);
				}
			}
		}

		/// <summary>
		/// 打开下拉列表或下拉窗口
		/// </summary>
		// Token: 0x06002AE7 RID: 10983 RVA: 0x001315CC File Offset: 0x0012F7CC
		public void OpenDropDown()
		{
			Column column = this.Table.foxGrid.Cols[this.Name];
			if (column.Editor != null && column.Editor is C1DropDownControl && column.Editor.Focused)
			{
				((C1DropDownControl)column.Editor).OpenDropDown();
			}
		}

		/// <summary>
		/// 关闭下拉列表或下拉窗口
		/// </summary>
		// Token: 0x06002AE8 RID: 10984 RVA: 0x00131628 File Offset: 0x0012F828
		public void CloseDropDown()
		{
			Column column = this.Table.foxGrid.Cols[this.Name];
			if (column.Editor != null && column.Editor is C1DropDownControl && this.Table.foxGrid.Editor == column.Editor)
			{
				((C1DropDownControl)column.Editor).CloseDropDown();
			}
		}

		/// <summary>
		/// 下拉列表或下拉窗口是否已经显示
		/// </summary>
		// Token: 0x1700098D RID: 2445
		// (get) Token: 0x06002AE9 RID: 10985 RVA: 0x00131690 File Offset: 0x0012F890
		public bool DroppedDown
		{
			get
			{
				Column column = this.Table.foxGrid.Cols[this.Name];
				bool droppedDown;
				if (column.Editor != null && column.Editor is C1DropDownControl)
				{
					droppedDown = ((C1DropDownControl)column.Editor).DroppedDown;
				}
				return droppedDown;
			}
		}

		/// <summary>
		/// 返回此列的文件管理器
		/// </summary>
		// Token: 0x1700098E RID: 2446
		// (get) Token: 0x06002AEA RID: 10986 RVA: 0x001316E0 File Offset: 0x0012F8E0
		[o_00__("2469")]
		public FileManager FileManager
		{
			get
			{
				FileManager result;
				if (this.Ooo.00_o_O_o. != null && this.Ooo.00_o_O_o. is FileManager)
				{
					result = new FileManager((FileManager)this.Ooo.00_o_O_o.);
				}
				else
				{
					result = null;
				}
				return result;
			}
		}

		/// <summary>
		/// 返回此列的图片管理器
		/// </summary>
		// Token: 0x1700098F RID: 2447
		// (get) Token: 0x06002AEB RID: 10987 RVA: 0x00131718 File Offset: 0x0012F918
		[o_00__("2470")]
		public PictureViewer PictureViewer
		{
			get
			{
				PictureViewer result;
				if (this.Ooo.00_o_O_o. != null && this.Ooo.00_o_O_o. is PictureViewer)
				{
					result = new PictureViewer((PictureViewer)this.Ooo.00_o_O_o.);
				}
				else
				{
					result = null;
				}
				return result;
			}
		}

		/// <summary>
		/// 重新绘制列
		/// </summary>
		// Token: 0x06002AEC RID: 10988 RVA: 0x00131750 File Offset: 0x0012F950
		public void Refresh()
		{
			if (this.Table.foxGrid.Cols.Contains(this.Name))
			{
				this.Table.foxGrid.Cols[this.Name].Invalidate();
			}
		}

		// Token: 0x04001195 RID: 4501
		private string <<EMPTY_NAME>>;

		// Token: 0x04001196 RID: 4502
		private Table <<EMPTY_NAME>>;

		// Token: 0x04001197 RID: 4503
		private BooleanEnum <<EMPTY_NAME>>;

		// Token: 0x04001198 RID: 4504
		private bool <<EMPTY_NAME>>;

		// Token: 0x04001199 RID: 4505
		private string <<EMPTY_NAME>>;

		// Token: 0x0400119A RID: 4506
		private string <<EMPTY_NAME>>;

		// Token: 0x0400119B RID: 4507
		private int <<EMPTY_NAME>>;

		// Token: 0x0400119C RID: 4508
		internal string <<EMPTY_NAME>>;

		// Token: 0x0400119D RID: 4509
		private string <<EMPTY_NAME>>;

		// Token: 0x0400119E RID: 4510
		private string <<EMPTY_NAME>>;

		// Token: 0x0400119F RID: 4511
		private string <<EMPTY_NAME>>;

		// Token: 0x040011A0 RID: 4512
		private string <<EMPTY_NAME>>;

		// Token: 0x040011A1 RID: 4513
		private string <<EMPTY_NAME>>;

		// Token: 0x040011A2 RID: 4514
		private BooleanEnum <<EMPTY_NAME>>;

		// Token: 0x040011A3 RID: 4515
		private BooleanEnum <<EMPTY_NAME>>;

		// Token: 0x040011A4 RID: 4516
		private BooleanEnum <<EMPTY_NAME>>;

		// Token: 0x040011A5 RID: 4517
		private string <<EMPTY_NAME>>;

		// Token: 0x040011A6 RID: 4518
		private BooleanEnum <<EMPTY_NAME>>;

		// Token: 0x040011A7 RID: 4519
		internal System.Windows.Forms.Control <<EMPTY_NAME>>;

		// Token: 0x040011A8 RID: 4520
		internal Dictionary<string, string> <<EMPTY_NAME>>;
	}
}
