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
	// Token: 0x02000307 RID: 775
	[o_00__("1375")]
	[ComVisible(true)]
	public class Col
	{
		// Token: 0x0600287A RID: 10362 RVA: 0x0010EDD7 File Offset: 0x0010CFD7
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

		// Token: 0x17000965 RID: 2405
		// (get) Token: 0x0600287B RID: 10363 RVA: 0x0010EE17 File Offset: 0x0010D017
		[o_00__("0568")]
		public string Name
		{
			get
			{
				return this.Ooo.00_o_O_o.;
			}
		}

		// Token: 0x17000966 RID: 2406
		// (get) Token: 0x0600287C RID: 10364 RVA: 0x0010EE20 File Offset: 0x0010D020
		// (set) Token: 0x0600287D RID: 10365 RVA: 0x0010EEB4 File Offset: 0x0010D0B4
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

		// Token: 0x17000967 RID: 2407
		// (get) Token: 0x0600287E RID: 10366 RVA: 0x0010EEC0 File Offset: 0x0010D0C0
		// (set) Token: 0x0600287F RID: 10367 RVA: 0x0010EF19 File Offset: 0x0010D119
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

		// Token: 0x17000968 RID: 2408
		// (get) Token: 0x06002880 RID: 10368 RVA: 0x0010EF40 File Offset: 0x0010D140
		// (set) Token: 0x06002881 RID: 10369 RVA: 0x0010EF6C File Offset: 0x0010D16C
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

		// Token: 0x17000969 RID: 2409
		// (get) Token: 0x06002882 RID: 10370 RVA: 0x0010EF94 File Offset: 0x0010D194
		// (set) Token: 0x06002883 RID: 10371 RVA: 0x0010EFDB File Offset: 0x0010D1DB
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

		// Token: 0x1700096A RID: 2410
		// (get) Token: 0x06002884 RID: 10372 RVA: 0x0010F00D File Offset: 0x0010D20D
		[o_00__("0571")]
		public DataCol DataCol
		{
			get
			{
				return this.Table.DataTable.DataCols[this.Ooo.00_o_O_o.];
			}
		}

		// Token: 0x1700096B RID: 2411
		// (get) Token: 0x06002885 RID: 10373 RVA: 0x0010F02A File Offset: 0x0010D22A
		public DataTable DataTable
		{
			get
			{
				return this.Table.DataTable;
			}
		}

		// Token: 0x1700096C RID: 2412
		// (get) Token: 0x06002886 RID: 10374 RVA: 0x0010F037 File Offset: 0x0010D237
		public Table Table
		{
			get
			{
				return this.Ooo.00_o_O_o.;
			}
		}

		// Token: 0x1700096D RID: 2413
		// (get) Token: 0x06002887 RID: 10375 RVA: 0x0010F040 File Offset: 0x0010D240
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

		// Token: 0x1700096E RID: 2414
		// (get) Token: 0x06002888 RID: 10376 RVA: 0x0010F0A6 File Offset: 0x0010D2A6
		// (set) Token: 0x06002889 RID: 10377 RVA: 0x0010F0C8 File Offset: 0x0010D2C8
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

		// Token: 0x0600288A RID: 10378 RVA: 0x0010F0EB File Offset: 0x0010D2EB
		[o_00__("0587")]
		public void Move(int Position)
		{
			this.Ooo.00_o_O_o..foxGrid.Cols[this.Ooo.00_o_O_o.].Move(Position + this.Ooo.00_o_O_o..foxGrid.Cols.Fixed);
		}

		// Token: 0x1700096F RID: 2415
		// (get) Token: 0x0600288B RID: 10379 RVA: 0x0010F124 File Offset: 0x0010D324
		// (set) Token: 0x0600288C RID: 10380 RVA: 0x0010F157 File Offset: 0x0010D357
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

		// Token: 0x17000970 RID: 2416
		// (get) Token: 0x0600288D RID: 10381 RVA: 0x0010F177 File Offset: 0x0010D377
		// (set) Token: 0x0600288E RID: 10382 RVA: 0x0010F17F File Offset: 0x0010D37F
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

		// Token: 0x17000971 RID: 2417
		// (get) Token: 0x0600288F RID: 10383 RVA: 0x0010F188 File Offset: 0x0010D388
		// (set) Token: 0x06002890 RID: 10384 RVA: 0x0010F190 File Offset: 0x0010D390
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

		// Token: 0x17000972 RID: 2418
		// (get) Token: 0x06002891 RID: 10385 RVA: 0x0010F199 File Offset: 0x0010D399
		// (set) Token: 0x06002892 RID: 10386 RVA: 0x0010F1A1 File Offset: 0x0010D3A1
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

		// Token: 0x17000973 RID: 2419
		// (get) Token: 0x06002893 RID: 10387 RVA: 0x0010F1AA File Offset: 0x0010D3AA
		// (set) Token: 0x06002894 RID: 10388 RVA: 0x0010F1CC File Offset: 0x0010D3CC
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

		// Token: 0x06002895 RID: 10389 RVA: 0x0010F248 File Offset: 0x0010D448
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

		// Token: 0x17000974 RID: 2420
		// (get) Token: 0x06002896 RID: 10390 RVA: 0x0010F2A2 File Offset: 0x0010D4A2
		// (set) Token: 0x06002897 RID: 10391 RVA: 0x0010F2C4 File Offset: 0x0010D4C4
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

		// Token: 0x17000975 RID: 2421
		// (get) Token: 0x06002898 RID: 10392 RVA: 0x0010F3C1 File Offset: 0x0010D5C1
		// (set) Token: 0x06002899 RID: 10393 RVA: 0x0010F3CC File Offset: 0x0010D5CC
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

		// Token: 0x17000976 RID: 2422
		// (get) Token: 0x0600289A RID: 10394 RVA: 0x0010F449 File Offset: 0x0010D649
		// (set) Token: 0x0600289B RID: 10395 RVA: 0x0010F454 File Offset: 0x0010D654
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

		// Token: 0x17000977 RID: 2423
		// (get) Token: 0x0600289C RID: 10396 RVA: 0x0010F4D1 File Offset: 0x0010D6D1
		// (set) Token: 0x0600289D RID: 10397 RVA: 0x0010F4DC File Offset: 0x0010D6DC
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

		// Token: 0x17000978 RID: 2424
		// (get) Token: 0x0600289E RID: 10398 RVA: 0x0010F56D File Offset: 0x0010D76D
		// (set) Token: 0x0600289F RID: 10399 RVA: 0x0010F578 File Offset: 0x0010D778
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

		// Token: 0x17000979 RID: 2425
		// (get) Token: 0x060028A0 RID: 10400 RVA: 0x0010F609 File Offset: 0x0010D809
		// (set) Token: 0x060028A1 RID: 10401 RVA: 0x0010F614 File Offset: 0x0010D814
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

		// Token: 0x1700097A RID: 2426
		// (get) Token: 0x060028A2 RID: 10402 RVA: 0x0010FB90 File Offset: 0x0010DD90
		// (set) Token: 0x060028A3 RID: 10403 RVA: 0x0010FD08 File Offset: 0x0010DF08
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

		// Token: 0x1700097B RID: 2427
		// (get) Token: 0x060028A4 RID: 10404 RVA: 0x00110270 File Offset: 0x0010E470
		// (set) Token: 0x060028A5 RID: 10405 RVA: 0x001102A3 File Offset: 0x0010E4A3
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

		// Token: 0x1700097C RID: 2428
		// (get) Token: 0x060028A6 RID: 10406 RVA: 0x001102B8 File Offset: 0x0010E4B8
		// (set) Token: 0x060028A7 RID: 10407 RVA: 0x001102EB File Offset: 0x0010E4EB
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

		// Token: 0x1700097D RID: 2429
		// (get) Token: 0x060028A8 RID: 10408 RVA: 0x00110300 File Offset: 0x0010E500
		// (set) Token: 0x060028A9 RID: 10409 RVA: 0x00110333 File Offset: 0x0010E533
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

		// Token: 0x060028AA RID: 10410 RVA: 0x00110350 File Offset: 0x0010E550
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

		// Token: 0x060028AB RID: 10411 RVA: 0x00110490 File Offset: 0x0010E690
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

		// Token: 0x060028AC RID: 10412 RVA: 0x00110730 File Offset: 0x0010E930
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

		// Token: 0x060028AD RID: 10413 RVA: 0x0011079B File Offset: 0x0010E99B
		public bool IsDate()
		{
			return this.DataCol.IsDate;
		}

		// Token: 0x060028AE RID: 10414 RVA: 0x001107A8 File Offset: 0x0010E9A8
		public bool IsNumeric()
		{
			return this.DataCol.IsNumeric;
		}

		// Token: 0x060028AF RID: 10415 RVA: 0x001107B5 File Offset: 0x0010E9B5
		public bool IsBoolean()
		{
			return this.DataCol.IsBoolean;
		}

		// Token: 0x060028B0 RID: 10416 RVA: 0x001107C2 File Offset: 0x0010E9C2
		public bool IsString()
		{
			return this.DataCol.IsString;
		}

		// Token: 0x1700097E RID: 2430
		// (get) Token: 0x060028B1 RID: 10417 RVA: 0x001107CF File Offset: 0x0010E9CF
		// (set) Token: 0x060028B2 RID: 10418 RVA: 0x001107F1 File Offset: 0x0010E9F1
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

		// Token: 0x060028B3 RID: 10419 RVA: 0x00110814 File Offset: 0x0010EA14
		internal void <<EMPTY_NAME>>(string A_0)
		{
			this.Ooo.00_o_O_o. = A_0;
		}

		// Token: 0x1700097F RID: 2431
		// (get) Token: 0x060028B4 RID: 10420 RVA: 0x0011081D File Offset: 0x0010EA1D
		internal string DataTableName
		{
			get
			{
				return this.Ooo.00_o_O_o..View.oo_Oo_Oo._oo.().TableName;
			}
		}

		// Token: 0x17000980 RID: 2432
		// (get) Token: 0x060028B5 RID: 10421 RVA: 0x00110834 File Offset: 0x0010EA34
		// (set) Token: 0x060028B6 RID: 10422 RVA: 0x00110856 File Offset: 0x0010EA56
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

		// Token: 0x060028B7 RID: 10423 RVA: 0x0011087C File Offset: 0x0010EA7C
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

		// Token: 0x060028B8 RID: 10424 RVA: 0x00110988 File Offset: 0x0010EB88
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

		// Token: 0x17000981 RID: 2433
		// (set) Token: 0x060028B9 RID: 10425 RVA: 0x00110D3C File Offset: 0x0010EF3C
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

		// Token: 0x060028BA RID: 10426 RVA: 0x00110D98 File Offset: 0x0010EF98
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

		// Token: 0x17000982 RID: 2434
		// (get) Token: 0x060028BB RID: 10427 RVA: 0x001119E0 File Offset: 0x0010FBE0
		// (set) Token: 0x060028BC RID: 10428 RVA: 0x00111A2C File Offset: 0x0010FC2C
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

		// Token: 0x17000983 RID: 2435
		// (get) Token: 0x060028BD RID: 10429 RVA: 0x00111B10 File Offset: 0x0010FD10
		// (set) Token: 0x060028BE RID: 10430 RVA: 0x00111B5C File Offset: 0x0010FD5C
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

		// Token: 0x060028BF RID: 10431 RVA: 0x00111BB8 File Offset: 0x0010FDB8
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

		// Token: 0x17000984 RID: 2436
		// (get) Token: 0x060028C0 RID: 10432 RVA: 0x00111CC4 File Offset: 0x0010FEC4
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

		// Token: 0x17000985 RID: 2437
		// (get) Token: 0x060028C1 RID: 10433 RVA: 0x00111D5D File Offset: 0x0010FF5D
		// (set) Token: 0x060028C2 RID: 10434 RVA: 0x00111D7F File Offset: 0x0010FF7F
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

		// Token: 0x17000986 RID: 2438
		// (get) Token: 0x060028C3 RID: 10435 RVA: 0x00111DA4 File Offset: 0x0010FFA4
		// (set) Token: 0x060028C4 RID: 10436 RVA: 0x00111E22 File Offset: 0x00110022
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

		// Token: 0x060028C5 RID: 10437 RVA: 0x00111E5C File Offset: 0x0011005C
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

		// Token: 0x17000987 RID: 2439
		// (get) Token: 0x060028C6 RID: 10438 RVA: 0x00111FEF File Offset: 0x001101EF
		// (set) Token: 0x060028C7 RID: 10439 RVA: 0x00111FF8 File Offset: 0x001101F8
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

		// Token: 0x060028C8 RID: 10440 RVA: 0x00112128 File Offset: 0x00110328
		public void OpenDropDown()
		{
			Column column = this.Table.foxGrid.Cols[this.Name];
			if (column.Editor != null && column.Editor is C1DropDownControl && column.Editor.Focused)
			{
				((C1DropDownControl)column.Editor).OpenDropDown();
			}
		}

		// Token: 0x060028C9 RID: 10441 RVA: 0x00112184 File Offset: 0x00110384
		public void CloseDropDown()
		{
			Column column = this.Table.foxGrid.Cols[this.Name];
			if (column.Editor != null && column.Editor is C1DropDownControl && this.Table.foxGrid.Editor == column.Editor)
			{
				((C1DropDownControl)column.Editor).CloseDropDown();
			}
		}

		// Token: 0x17000988 RID: 2440
		// (get) Token: 0x060028CA RID: 10442 RVA: 0x001121EC File Offset: 0x001103EC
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

		// Token: 0x17000989 RID: 2441
		// (get) Token: 0x060028CB RID: 10443 RVA: 0x0011223C File Offset: 0x0011043C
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

		// Token: 0x1700098A RID: 2442
		// (get) Token: 0x060028CC RID: 10444 RVA: 0x00112274 File Offset: 0x00110474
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

		// Token: 0x060028CD RID: 10445 RVA: 0x001122AC File Offset: 0x001104AC
		public void Refresh()
		{
			if (this.Table.foxGrid.Cols.Contains(this.Name))
			{
				this.Table.foxGrid.Cols[this.Name].Invalidate();
			}
		}

		// Token: 0x040010C5 RID: 4293
		private string <<EMPTY_NAME>>;

		// Token: 0x040010C6 RID: 4294
		private Table <<EMPTY_NAME>>;

		// Token: 0x040010C7 RID: 4295
		private BooleanEnum <<EMPTY_NAME>>;

		// Token: 0x040010C8 RID: 4296
		private bool <<EMPTY_NAME>>;

		// Token: 0x040010C9 RID: 4297
		private string <<EMPTY_NAME>>;

		// Token: 0x040010CA RID: 4298
		private string <<EMPTY_NAME>>;

		// Token: 0x040010CB RID: 4299
		private int <<EMPTY_NAME>>;

		// Token: 0x040010CC RID: 4300
		internal string <<EMPTY_NAME>>;

		// Token: 0x040010CD RID: 4301
		private string <<EMPTY_NAME>>;

		// Token: 0x040010CE RID: 4302
		private string <<EMPTY_NAME>>;

		// Token: 0x040010CF RID: 4303
		private string <<EMPTY_NAME>>;

		// Token: 0x040010D0 RID: 4304
		private string <<EMPTY_NAME>>;

		// Token: 0x040010D1 RID: 4305
		private string <<EMPTY_NAME>>;

		// Token: 0x040010D2 RID: 4306
		private BooleanEnum <<EMPTY_NAME>>;

		// Token: 0x040010D3 RID: 4307
		private BooleanEnum <<EMPTY_NAME>>;

		// Token: 0x040010D4 RID: 4308
		private BooleanEnum <<EMPTY_NAME>>;

		// Token: 0x040010D5 RID: 4309
		private string <<EMPTY_NAME>>;

		// Token: 0x040010D6 RID: 4310
		private BooleanEnum <<EMPTY_NAME>>;

		// Token: 0x040010D7 RID: 4311
		internal System.Windows.Forms.Control <<EMPTY_NAME>>;

		// Token: 0x040010D8 RID: 4312
		internal Dictionary<string, string> <<EMPTY_NAME>>;
	}
}
