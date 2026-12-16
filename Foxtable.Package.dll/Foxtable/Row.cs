using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using C1.Win.C1FlexGrid;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x0200030A RID: 778
	[ComVisible(true)]
	[o_00__("0593")]
	public class Row
	{
		// Token: 0x060028E3 RID: 10467 RVA: 0x001127B0 File Offset: 0x001109B0
		internal Row(Table A_0, int A_1)
		{
			this.Oo_0Ooo.___oo. = -1;
			this.Table = A_0;
			this.Oo_0Ooo.___oo. = A_1;
			oO0__0Oo0 oO0__0Oo = A_0.foxGrid;
			if (oO0__0Oo.Rows[oO0__0Oo.Rows.Fixed + A_1].DataIndex > -1)
			{
				this.Oo_0Ooo.___oo. = A_0.View.O_.o_oOo_O.(oO0__0Oo.Rows[oO0__0Oo.Rows.Fixed + A_1].DataIndex);
				this.Oo_0Ooo.___oo. = this.Oo_0Ooo.___oo..Row;
			}
		}

		// Token: 0x060028E4 RID: 10468 RVA: 0x00112840 File Offset: 0x00110A40
		internal Row(Table A_0, DataRowView A_1)
		{
			this.Oo_0Ooo.___oo. = -1;
			this.Table = A_0;
			this.Oo_0Ooo.___oo. = A_1;
			if (this.Oo_0Ooo.___oo. != null)
			{
				this.Oo_0Ooo.___oo. = this.Oo_0Ooo.___oo..Row;
			}
		}

		// Token: 0x060028E5 RID: 10469 RVA: 0x00112876 File Offset: 0x00110A76
		internal Row(Table A_0, DataRow A_1)
		{
			this.Oo_0Ooo.___oo. = -1;
			this.Table = A_0;
			this.Oo_0Ooo.___oo. = A_1;
		}

		// Token: 0x17000990 RID: 2448
		// (get) Token: 0x060028E6 RID: 10470 RVA: 0x00112893 File Offset: 0x00110A93
		// (set) Token: 0x060028E7 RID: 10471 RVA: 0x0011289B File Offset: 0x00110A9B
		[o_00__("1585")]
		public Table Table
		{
			get
			{
				return this.Oo_0Ooo.___oo.;
			}
			private set
			{
				this.Oo_0Ooo.___oo. = value;
			}
		}

		// Token: 0x17000991 RID: 2449
		// (get) Token: 0x060028E8 RID: 10472 RVA: 0x001128A4 File Offset: 0x00110AA4
		[o_00__("0594")]
		public DataRow DataRow
		{
			get
			{
				DataRow result;
				if (this.Oo_0Ooo.___oo. == null)
				{
					result = null;
				}
				else
				{
					result = new DataRow(this.Oo_0Ooo.___oo.);
				}
				return result;
			}
		}

		// Token: 0x17000992 RID: 2450
		// (get) Token: 0x060028E9 RID: 10473 RVA: 0x001128CA File Offset: 0x00110ACA
		internal DataRow BaseDataRow
		{
			get
			{
				return this.Oo_0Ooo.___oo.;
			}
		}

		// Token: 0x17000993 RID: 2451
		[EditorBrowsable(EditorBrowsableState.Never)]
		public object this[string ColumnName]
		{
			get
			{
				object result;
				if (this.Oo_0Ooo.___oo. == null)
				{
					int row = this.Table.foxGrid.Rows.Fixed + this.Oo_0Ooo.___oo.;
					object objectValue = RuntimeHelpers.GetObjectValue(this.Table.foxGrid[row, ColumnName]);
					if (objectValue == DBNull.Value)
					{
						result = null;
					}
					else
					{
						result = objectValue;
					}
				}
				else if (this.Oo_0Ooo.___oo..IsNull(ColumnName))
				{
					Type dataType = this.Oo_0Ooo.___oo..Table.Columns[ColumnName].DataType;
					if (dataType == typeof(string))
					{
						result = "";
					}
					else if (dataType == typeof(bool))
					{
						result = false;
					}
					else if (dataType == typeof(DateTime))
					{
						result = default(DateTime);
					}
					else
					{
						result = 0;
					}
				}
				else
				{
					if (this.Oo_0Ooo.___oo..Table.Columns[ColumnName].DataType == typeof(DateTime))
					{
						DateTime dateTime = Conversions.ToDate(this.Oo_0Ooo.___oo.[ColumnName]);
						switch (OO_00oOO.DataTables[this.Oo_0Ooo.___oo..Table.TableName].DataCols[ColumnName].DateTimeFormat)
						{
						case DateTimeFormatEnum.Date:
							return dateTime.Date;
						case DateTimeFormatEnum.Time:
							dateTime = new DateTime(dateTime.Ticks - dateTime.Date.Ticks);
							return dateTime.AddSeconds((double)(-(double)dateTime.Second));
						case DateTimeFormatEnum.LongTime:
							return new DateTime(dateTime.Ticks - dateTime.Date.Ticks);
						case DateTimeFormatEnum.DateTime:
							return dateTime.AddSeconds((double)(-(double)dateTime.Second));
						case DateTimeFormatEnum.DateLongTime:
							return dateTime;
						}
					}
					result = this.Oo_0Ooo.___oo.[ColumnName];
				}
				return result;
			}
			set
			{
				if (value != null && value.GetType() == typeof(DateTime) && DateTime.Compare(Conversions.ToDate(value), DateTime.MinValue) == 0)
				{
					value = null;
				}
				if (!O__OO0__O.oO0.o0O..Contains(ColumnName))
				{
					if (this.Oo_0Ooo.___oo. == null)
					{
						this.Table.foxGrid.SetData(this.Oo_0Ooo.___oo. + this.Table.foxGrid.Rows.Fixed, ColumnName, RuntimeHelpers.GetObjectValue(value), false);
						return;
					}
					if (value == null)
					{
						value = DBNull.Value;
					}
					if (this.Oo_0Ooo.___oo..Table.DataSet != O00O0_oo_.o0._OO.() || Operators.CompareString(ColumnName, OO_00oOO.DataTables[this.Oo_0Ooo.___oo..Table.TableName].o_0._., true) != 0)
					{
						if (this.Oo_0Ooo.___oo..HasVersion(DataRowVersion.Proposed))
						{
							this.Oo_0Ooo.___oo..EndEdit();
							if (this.Oo_0Ooo.___oo..HasVersion(DataRowVersion.Proposed))
							{
								return;
							}
						}
						if (string.Compare(this.Oo_0Ooo.___oo.[ColumnName].ToString(), value.ToString(), false) != 0)
						{
							this.Oo_0Ooo.___oo.[ColumnName] = RuntimeHelpers.GetObjectValue(value);
						}
					}
				}
			}
		}

		// Token: 0x17000994 RID: 2452
		[EditorBrowsable(EditorBrowsableState.Never)]
		public object this[Col Column]
		{
			get
			{
				return this[Column.Name];
			}
			set
			{
				this[Column.Name] = RuntimeHelpers.GetObjectValue(value);
			}
		}

		// Token: 0x17000995 RID: 2453
		[EditorBrowsable(EditorBrowsableState.Never)]
		public object this[int Col]
		{
			get
			{
				oO0__0Oo0 oO0__0Oo = this.Table.foxGrid;
				return this[oO0__0Oo.Cols[Col + oO0__0Oo.Cols.Fixed].Name];
			}
			set
			{
				oO0__0Oo0 oO0__0Oo = this.Table.foxGrid;
				this[oO0__0Oo.Cols[Col + oO0__0Oo.Cols.Fixed].Name] = RuntimeHelpers.GetObjectValue(value);
			}
		}

		// Token: 0x17000996 RID: 2454
		// (get) Token: 0x060028F0 RID: 10480 RVA: 0x00112CB8 File Offset: 0x00110EB8
		[o_00__("0595")]
		public bool IsNull
		{
			get
			{
				bool result;
				if (this.Oo_0Ooo.___oo. == null)
				{
					object objectValue = RuntimeHelpers.GetObjectValue(this.Table.foxGrid[this.Table.foxGrid.Rows.Fixed + this.Oo_0Ooo.___oo., ColumnName]);
					result = (objectValue == DBNull.Value || objectValue == null);
				}
				else
				{
					result = this.Oo_0Ooo.___oo..IsNull(ColumnName);
				}
				return result;
			}
		}

		// Token: 0x17000997 RID: 2455
		// (get) Token: 0x060028F1 RID: 10481 RVA: 0x00112D20 File Offset: 0x00110F20
		[o_00__("0595")]
		public bool IsNull
		{
			get
			{
				oO0__0Oo0 oO0__0Oo = this.Table.foxGrid;
				return this.get_IsNull(oO0__0Oo.Cols[Col + oO0__0Oo.Cols.Fixed].Name);
			}
		}

		// Token: 0x17000998 RID: 2456
		// (get) Token: 0x060028F2 RID: 10482 RVA: 0x00112D5C File Offset: 0x00110F5C
		[o_00__("0595")]
		public bool IsNull
		{
			get
			{
				return this.get_IsNull(Col.Name);
			}
		}

		// Token: 0x17000999 RID: 2457
		// (get) Token: 0x060028F3 RID: 10483 RVA: 0x00112D6A File Offset: 0x00110F6A
		[o_00__("0596")]
		public bool IsGroup
		{
			get
			{
				return this.Oo_0Ooo.___oo. == null;
			}
		}

		// Token: 0x1700099A RID: 2458
		// (get) Token: 0x060028F4 RID: 10484 RVA: 0x00112D78 File Offset: 0x00110F78
		[o_00__("0598")]
		public int Level
		{
			get
			{
				int result;
				if (this.Oo_0Ooo.___oo. != null)
				{
					result = int.MinValue;
				}
				else
				{
					int index = this.Table.foxGrid.Rows.Fixed + this.Oo_0Ooo.___oo.;
					if (this.Table.foxGrid.Rows[index].Node != null)
					{
						result = this.Table.foxGrid.Rows[index].Node.Level;
					}
					else
					{
						result = int.MinValue;
					}
				}
				return result;
			}
		}

		// Token: 0x1700099B RID: 2459
		// (get) Token: 0x060028F5 RID: 10485 RVA: 0x00112DFC File Offset: 0x00110FFC
		[o_00__("3386")]
		public int Hierarchy
		{
			get
			{
				int result;
				if (!this.Table.GridTreeVisible)
				{
					result = -1;
				}
				else if (this.Table.DataTable.BaseTable.Columns.Contains("sys_Hierarchy_Level"))
				{
					if (!this.Oo_0Ooo.___oo..IsNull("sys_Hierarchy_Level"))
					{
						result = Conversions.ToInteger(this.Oo_0Ooo.___oo.["sys_Hierarchy_Level"]);
					}
					else
					{
						result = -1;
					}
				}
				return result;
			}
		}

		// Token: 0x1700099C RID: 2460
		// (get) Token: 0x060028F6 RID: 10486 RVA: 0x00112E68 File Offset: 0x00111068
		// (set) Token: 0x060028F7 RID: 10487 RVA: 0x00112EC0 File Offset: 0x001110C0
		[o_00__("3386")]
		public bool Collapsed
		{
			get
			{
				int row = this.Table.foxGrid.Rows.Fixed + this.Index;
				return this.Table.Grid.GetUserData(row, this.Table.Grid.Cols.Fixed - 1) != null;
			}
			set
			{
				int num = this.Table.foxGrid.Rows.Fixed + this.Index;
				bool flag = this.Table.Grid.GetUserData(num, this.Table.Grid.Cols.Fixed - 1) == null;
				if (value != !flag)
				{
					this.Table.foxGrid.OOO0.OO.(num, false, false);
				}
			}
		}

		// Token: 0x1700099D RID: 2461
		// (get) Token: 0x060028F8 RID: 10488 RVA: 0x00112F30 File Offset: 0x00111130
		[o_00__("3386")]
		public bool HasChild
		{
			get
			{
				if (this.Table.HierarchyData && this.Index < this.Table.View.Count - 1)
				{
					Row row = this.Table.Rows[this.Index + 1];
					if (Conversions.ToInteger(this["sys_Hierarchy_Level"]) < Conversions.ToInteger(row["sys_Hierarchy_Level"]))
					{
						return true;
					}
				}
				return false;
			}
		}

		// Token: 0x060028F9 RID: 10489 RVA: 0x00112FA8 File Offset: 0x001111A8
		[o_00__("3386")]
		public List<Row> GetChildren(bool IncludeSub = false)
		{
			int num = this.Index + 1;
			int num2 = this.Table.Rows.Count - 1;
			List<Row> list = new List<Row>();
			int num3 = this.Hierarchy + 1;
			if (this.Table.HierarchyData)
			{
				int num4 = num;
				int num5 = num2;
				for (int i = num4; i <= num5; i++)
				{
					int hierarchy = this.Table.Rows[i].Hierarchy;
					if (hierarchy == num3 || (IncludeSub && hierarchy > num3))
					{
						list.Add(this.Table.Rows[i]);
					}
					else if (hierarchy < num3)
					{
						break;
					}
				}
			}
			return list;
		}

		// Token: 0x1700099E RID: 2462
		// (get) Token: 0x060028FA RID: 10490 RVA: 0x00113048 File Offset: 0x00111248
		[o_00__("3386")]
		public Row Parent
		{
			get
			{
				int num = this.Index - 1;
				int num2 = this.Hierarchy - 1;
				for (int i = num; i >= 0; i += -1)
				{
					if (this.Table.Rows[i].Hierarchy == num2)
					{
						return this.Table.Rows[i];
					}
				}
				return null;
			}
		}

		// Token: 0x1700099F RID: 2463
		// (get) Token: 0x060028FB RID: 10491 RVA: 0x001130A4 File Offset: 0x001112A4
		[o_00__("3386")]
		public Row PrevSlibing
		{
			get
			{
				int index = this.Index;
				int hierarchy = this.Hierarchy;
				for (int i = index - 1; i >= 0; i += -1)
				{
					int hierarchy2 = this.Table.Rows[i].Hierarchy;
					if (hierarchy2 == this.Hierarchy)
					{
						return this.Table.Rows[i];
					}
					if (hierarchy2 < this.Hierarchy)
					{
						break;
					}
				}
				return null;
			}
		}

		// Token: 0x170009A0 RID: 2464
		// (get) Token: 0x060028FC RID: 10492 RVA: 0x0011310C File Offset: 0x0011130C
		[o_00__("3386")]
		public Row NextSlibing
		{
			get
			{
				int index = this.Index;
				int hierarchy = this.Hierarchy;
				int num = index + 1;
				int num2 = this.Table.Rows.Count - 1;
				for (int i = num; i <= num2; i++)
				{
					int hierarchy2 = this.Table.Rows[i].Hierarchy;
					if (hierarchy2 == this.Hierarchy)
					{
						return this.Table.Rows[i];
					}
					if (hierarchy2 < this.Hierarchy)
					{
						break;
					}
				}
				return null;
			}
		}

		// Token: 0x170009A1 RID: 2465
		// (get) Token: 0x060028FD RID: 10493 RVA: 0x00113188 File Offset: 0x00111388
		[o_00__("3386")]
		public bool Visible
		{
			get
			{
				bool result;
				if (!this.Table.GridTreeVisible)
				{
					result = true;
				}
				else
				{
					int num = 1;
					if (this.Oo_0Ooo.___oo. >= 0)
					{
						num = this.Table.foxGrid.Rows.Fixed + this.Oo_0Ooo.___oo.;
					}
					else if (this.Oo_0Ooo.___oo. != null)
					{
						num = this.Table.foxGrid.Rows.Fixed + ((IList)this.Oo_0Ooo.___oo..DataView).IndexOf(this.Oo_0Ooo.___oo.);
					}
					if (num >= 0)
					{
						result = this.Table.foxGrid.Rows[num].Visible;
					}
				}
				return result;
			}
		}

		// Token: 0x170009A2 RID: 2466
		// (get) Token: 0x060028FE RID: 10494 RVA: 0x00113228 File Offset: 0x00111428
		// (set) Token: 0x060028FF RID: 10495 RVA: 0x0011326B File Offset: 0x0011146B
		[o_00__("0597")]
		public bool Locked
		{
			get
			{
				bool result;
				if (this.Oo_0Ooo.___oo. == null)
				{
					result = false;
				}
				else
				{
					DataRow oo_0Ooo.___oo. = this.Oo_0Ooo.___oo.;
					result = (!oo_0Ooo.___oo..IsNull("_Locked") && Conversions.ToBoolean(oo_0Ooo.___oo.["_Locked"]));
				}
				return result;
			}
			set
			{
				if (this.Oo_0Ooo.___oo. != null)
				{
					new DataRow(this.Oo_0Ooo.___oo.).Locked = value;
					Main.O0.oOO00..o00.oOOo0oOo_. = true;
				}
			}
		}

		// Token: 0x06002900 RID: 10496 RVA: 0x00113294 File Offset: 0x00111494
		[o_00__("0599")]
		public bool Delete()
		{
			return this.Oo_0Ooo.___oo. != null && this.DataRow.Delete();
		}

		// Token: 0x06002901 RID: 10497 RVA: 0x001132BA File Offset: 0x001114BA
		[o_00__("2736")]
		public void Remove()
		{
			if (this.DataRow != null)
			{
				this.DataRow.Remove();
			}
		}

		// Token: 0x06002902 RID: 10498 RVA: 0x001132D0 File Offset: 0x001114D0
		[o_00__("0600")]
		public Row Clone()
		{
			Row result;
			if (this.Oo_0Ooo.___oo. == null)
			{
				result = null;
			}
			else
			{
				DataRow dataRow = this.Table.DataTable.NewRow();
				if (dataRow != null)
				{
					try
					{
						foreach (object obj in this.Oo_0Ooo.___oo..Table.Columns)
						{
							DataColumn dataColumn = (DataColumn)obj;
							if (!O__OO0__O.oO0.o0O..Contains(dataColumn.ColumnName) && dataRow.get_IsNull(dataColumn.ColumnName))
							{
								dataRow[dataColumn.ColumnName] = RuntimeHelpers.GetObjectValue(this.Oo_0Ooo.___oo.[dataColumn]);
							}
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
					this.Oo_0Ooo.___oo..Table.Rows.Add(dataRow.BaseRow);
					if (this.Table.IsCopy)
					{
						int num = this.Table.View.oo_Oo_Oo._oo.(dataRow.BaseRow);
						if (num >= 0)
						{
							this.Table.View.Position = num;
						}
					}
					else
					{
						this.Table.View.Position = this.Table.View.Count - 1;
					}
					result = new Row(this.Table, dataRow.BaseRow);
				}
				else
				{
					result = null;
				}
			}
			return result;
		}

		// Token: 0x06002903 RID: 10499 RVA: 0x00113424 File Offset: 0x00111624
		public bool Equals(Row r1)
		{
			bool result;
			if (r1 == null)
			{
				result = false;
			}
			else if (this.Oo_0Ooo.___oo. != null)
			{
				result = (this.Oo_0Ooo.___oo. == r1.Oo_0Ooo.___oo.);
			}
			else
			{
				result = (r1.Oo_0Ooo.___oo. == null && this.Table == r1.Table && this.Oo_0Ooo.___oo. == r1.Oo_0Ooo.___oo.);
			}
			return result;
		}

		// Token: 0x170009A3 RID: 2467
		// (get) Token: 0x06002904 RID: 10500 RVA: 0x00113480 File Offset: 0x00111680
		[o_00__("1539")]
		public int Index
		{
			get
			{
				int result;
				if (this.Oo_0Ooo.___oo. != null)
				{
					result = ((IList)this.Oo_0Ooo.___oo..DataView).IndexOf(this.Oo_0Ooo.___oo.);
				}
				else if (this.Oo_0Ooo.___oo. >= 0)
				{
					result = this.Oo_0Ooo.___oo.;
				}
				else if (this.Oo_0Ooo.___oo. != null)
				{
					result = this.Table.View.oo_Oo_Oo._oo.(this.Oo_0Ooo.___oo.);
				}
				else
				{
					result = -1;
				}
				return result;
			}
		}

		// Token: 0x170009A4 RID: 2468
		// (get) Token: 0x06002905 RID: 10501 RVA: 0x001134E4 File Offset: 0x001116E4
		private int GetPosition
		{
			get
			{
				int index = this.Index;
				C1FlexGrid c1FlexGrid = this.Table.foxGrid;
				int @fixed = c1FlexGrid.Rows.Fixed;
				int num = c1FlexGrid.Rows.Count - 1;
				for (int i = @fixed; i <= num; i++)
				{
					if (c1FlexGrid.Rows[i].DataIndex == index)
					{
						return i;
					}
				}
				return -1;
			}
		}

		// Token: 0x170009A5 RID: 2469
		// (get) Token: 0x06002906 RID: 10502 RVA: 0x0011354C File Offset: 0x0011174C
		// (set) Token: 0x06002907 RID: 10503 RVA: 0x00113594 File Offset: 0x00111794
		[o_00__("1638")]
		public bool Checked
		{
			get
			{
				int num = this.GetPosition;
				return num >= this.Table.foxGrid.Rows.Fixed && this.Table.foxGrid.GetCellCheck(num, 0) == CheckEnum.Checked;
			}
			set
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
					if (this.Checked == value)
					{
						goto IL_25A;
					}
					IL_15:
					num2 = 4;
					RowColEventArgs rowColEventArgs = new RowColEventArgs(this.Table, this, null, null);
					IL_26:
					num2 = 5;
					if (this.Oo_0Ooo.___oo. == null)
					{
						goto IL_25A;
					}
					IL_33:
					num2 = 7;
					string a_ = "BeforeCheckRow";
					IL_3C:
					num2 = 8;
					if (this.Table.o_O0OO0_o.o0. != null)
					{
						goto IL_84;
					}
					IL_4B:
					num2 = 9;
					O00O0_oo_.OOoo0_00.O0o_O.(this.Table.DataTable.O.O00_O., a_, new object[]
					{
						rowColEventArgs
					}, false, this.Table.DataTable.Name, false);
					goto IL_B6;
					IL_84:
					num2 = 11;
					O00O0_oo_.OOoo0_00.O0o_O.(this.Table.o_O0OO0_o.o0., a_, new object[]
					{
						rowColEventArgs
					}, false, this.Table.DataTable.Name, false);
					IL_B6:
					num2 = 12;
					if (rowColEventArgs.Cancel || this.Table.foxGrid.FindForm() == null || !this.Table.DataTable.GlobalHandler.BeforeCheckRow)
					{
						goto IL_10B;
					}
					IL_EA:
					num2 = 13;
					O00O0_oo_.OOoo0_00.O0o_O.(O00O0_oo_.O___.O_0OoO., a_, new object[]
					{
						rowColEventArgs
					}, false, "全局表事件", false);
					IL_10B:
					num2 = 14;
					if (rowColEventArgs.Cancel)
					{
						goto IL_25A;
					}
					IL_119:
					num2 = 16;
					int num3 = this.GetPosition;
					IL_124:
					num2 = 17;
					if (num3 < this.Table.foxGrid.Rows.Fixed)
					{
						goto IL_176;
					}
					IL_140:
					num2 = 18;
					if (!value)
					{
						goto IL_15F;
					}
					IL_146:
					num2 = 19;
					this.Table.foxGrid.SetCellCheck(num3, 0, CheckEnum.Checked);
					goto IL_176;
					IL_15F:
					num2 = 21;
					this.Table.foxGrid.SetCellCheck(num3, 0, CheckEnum.Unchecked);
					IL_176:
					num2 = 22;
					rowColEventArgs = new RowColEventArgs(this.Table, this, null, null);
					IL_188:
					num2 = 23;
					a_ = "AfterCheckRow";
					IL_192:
					num2 = 24;
					if (this.Table.o_O0OO0_o.o0. != null)
					{
						goto IL_1DB;
					}
					IL_1A2:
					num2 = 25;
					O00O0_oo_.OOoo0_00.O0o_O.(this.Table.DataTable.O.O00_O., a_, new object[]
					{
						rowColEventArgs
					}, false, this.Table.DataTable.Name, false);
					goto IL_20D;
					IL_1DB:
					num2 = 27;
					O00O0_oo_.OOoo0_00.O0o_O.(this.Table.o_O0OO0_o.o0., a_, new object[]
					{
						rowColEventArgs
					}, false, this.Table.DataTable.Name, false);
					IL_20D:
					num2 = 28;
					if (this.Table.foxGrid.FindForm() == null || !this.Table.DataTable.GlobalHandler.AfterCheckRow)
					{
						goto IL_25A;
					}
					IL_239:
					num2 = 29;
					O00O0_oo_.OOoo0_00.O0o_O.(O00O0_oo_.O___.O_0OoO., a_, new object[]
					{
						rowColEventArgs
					}, false, "全局表事件", false);
					IL_25A:
					goto IL_324;
					IL_25F:
					int num4 = num5 + 1;
					num5 = 0;
					@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num4);
					IL_2E5:
					goto IL_319;
					IL_2E7:
					num5 = num2;
					@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num);
					IL_2F7:;
				}
				catch when (endfilter(obj is Exception & num != 0 & num5 == 0))
				{
					Exception ex = (Exception)obj2;
					goto IL_2E7;
				}
				IL_319:
				throw ProjectData.CreateProjectError(-2146828237);
				IL_324:
				if (num5 != 0)
				{
					ProjectData.ClearProjectError();
				}
			}
		}

		// Token: 0x06002908 RID: 10504 RVA: 0x001138EC File Offset: 0x00111AEC
		[o_00__("1846")]
		public bool Move(int Position)
		{
			int num;
			bool result;
			int num7;
			object obj;
			try
			{
				IL_00:
				ProjectData.ClearProjectError();
				num = 1;
				IL_07:
				int num2 = 2;
				int index = this.Index;
				IL_11:
				num2 = 3;
				if (this.Table.DataTable.BaseTable.Columns.Contains("_SortKey"))
				{
					goto IL_52;
				}
				IL_34:
				num2 = 4;
				MessageBox.Show("此表不支持移动行！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
				IL_49:
				num2 = 5;
				result = false;
				goto IL_4C0;
				IL_52:
				num2 = 6;
				if (Operators.CompareString(this.Table.Sort, "", true) <= 0)
				{
					goto IL_8B;
				}
				IL_6D:
				num2 = 7;
				MessageBox.Show("不能在排序状态下移动行！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
				IL_82:
				num2 = 8;
				result = false;
				goto IL_4C0;
				IL_8B:
				num2 = 9;
				if (Position >= 0 && Position <= this.Table.o0.00o.(false) - 1 && Position != this.Index)
				{
					goto IL_B6;
				}
				IL_AC:
				num2 = 10;
				result = false;
				goto IL_4C0;
				IL_B6:
				num2 = 11;
				MoveRowEventArgs moveRowEventArgs = new MoveRowEventArgs(this.Table, index, Position);
				IL_C9:
				num2 = 12;
				O00O0_oo_.OOoo0_00.O0o_O.(this.Table.DataTable.O.O00_O., "BeforeMoveRow", new object[]
				{
					moveRowEventArgs
				}, false, this.Table.DataTable.Name, false);
				IL_104:
				num2 = 13;
				if (!moveRowEventArgs.Cancel)
				{
					goto IL_11A;
				}
				IL_110:
				num2 = 14;
				result = false;
				goto IL_4C0;
				IL_11A:
				num2 = 15;
				if (this.Table.foxGrid.FindForm() == null || !this.Table.DataTable.GlobalHandler.BeforeMoveRow)
				{
					goto IL_16B;
				}
				IL_146:
				num2 = 16;
				O00O0_oo_.OOoo0_00.O0o_O.(O00O0_oo_.O___.O_0OoO., "BeforeMoveRow", new object[]
				{
					moveRowEventArgs
				}, false, "全局表事件", false);
				IL_16B:
				num2 = 17;
				if (!moveRowEventArgs.Cancel)
				{
					goto IL_181;
				}
				IL_177:
				num2 = 18;
				result = false;
				goto IL_4C0;
				IL_181:
				num2 = 19;
				if (Position != 0)
				{
					goto IL_1ED;
				}
				IL_187:
				num2 = 20;
				if (this.Table.o0.00o.(false) <= 0)
				{
					goto IL_1DE;
				}
				IL_199:
				num2 = 21;
				DataRow row = this.Table.View.O_.o_oOo_O.(0).Row;
				IL_1B4:
				num2 = 22;
				decimal num3 = decimal.Subtract(Convert.ToDecimal(RuntimeHelpers.GetObjectValue(row["_SortKey"])), 1m);
				goto IL_339;
				IL_1DE:
				num2 = 24;
				num3 = 1m;
				goto IL_339;
				IL_1ED:
				num2 = 26;
				if (Position != this.Table.o0.00o.(false) - 1)
				{
					goto IL_257;
				}
				IL_201:
				num2 = 27;
				DataRow row2 = this.Table.View.O_.o_oOo_O.(this.Table.View.Count - 1).Row;
				IL_22D:
				num2 = 28;
				num3 = decimal.Add(Convert.ToDecimal(RuntimeHelpers.GetObjectValue(row2["_SortKey"])), 1m);
				goto IL_339;
				IL_257:
				num2 = 30;
				if (Position <= this.Index)
				{
					goto IL_29D;
				}
				IL_263:
				num2 = 31;
				DataRow row3 = this.Table.View.O_.o_oOo_O.(Position).Row;
				IL_27E:
				num2 = 32;
				DataRow row4 = this.Table.View.O_.o_oOo_O.(Position + 1).Row;
				goto IL_2D5;
				IL_29D:
				num2 = 34;
				row3 = this.Table.View.O_.o_oOo_O.(Position - 1).Row;
				IL_2BA:
				num2 = 35;
				row4 = this.Table.View.O_.o_oOo_O.(Position).Row;
				IL_2D5:
				num2 = 36;
				decimal num4 = Convert.ToDecimal(RuntimeHelpers.GetObjectValue(row3["_SortKey"]));
				IL_2F0:
				num2 = 37;
				decimal num5 = Convert.ToDecimal(RuntimeHelpers.GetObjectValue(row4["_SortKey"]));
				IL_30B:
				num2 = 38;
				num3 = this.Table.O00_0OO.O0.(this.Oo_0Ooo.___oo., new decimal[]
				{
					num4,
					num5
				});
				IL_339:
				num2 = 39;
				IEnumerator<Table> enumerator = OO_00oOO.Tables.GetEnumerator();
				while (enumerator.MoveNext())
				{
					Table table = enumerator.Current;
					IL_353:
					num2 = 40;
					if (table.DataTable.BaseTable == this.Oo_0Ooo.___oo..Table)
					{
						IL_36F:
						num2 = 41;
						table.View.SuspendBinding();
					}
					IL_37E:
					num2 = 42;
				}
				IL_38A:
				num2 = 43;
				if (enumerator != null)
				{
					enumerator.Dispose();
				}
				IL_398:
				num2 = 44;
				this.Oo_0Ooo.___oo.["_SortKey"] = num3;
				IL_3B2:
				num2 = 45;
				IEnumerator<Table> enumerator2 = OO_00oOO.Tables.GetEnumerator();
				while (enumerator2.MoveNext())
				{
					Table table2 = enumerator2.Current;
					IL_3CC:
					num2 = 46;
					if (table2.DataTable.BaseTable == this.Oo_0Ooo.___oo..Table)
					{
						IL_3E8:
						num2 = 47;
						table2.View.ResumeBinding();
						IL_3F7:
						num2 = 48;
						table2.ResetCurrentItem();
					}
					IL_401:
					num2 = 49;
				}
				IL_40D:
				num2 = 50;
				if (enumerator2 != null)
				{
					enumerator2.Dispose();
				}
				IL_41B:
				num2 = 51;
				this.Table.View.Position = Position;
				IL_42F:
				num2 = 52;
				O00O0_oo_.OOoo0_00.O0o_O.(this.Table.DataTable.O.O00_O., "AfterMoveRow", new object[]
				{
					moveRowEventArgs
				}, false, this.Table.DataTable.Name, false);
				IL_46A:
				num2 = 53;
				if (this.Table.foxGrid.FindForm() == null || !this.Table.DataTable.GlobalHandler.AfterMoveRow)
				{
					goto IL_4BB;
				}
				IL_496:
				num2 = 54;
				O00O0_oo_.OOoo0_00.O0o_O.(O00O0_oo_.O___.O_0OoO., "AfterMoveRow", new object[]
				{
					moveRowEventArgs
				}, false, "全局表事件", false);
				IL_4BB:
				num2 = 55;
				result = true;
				IL_4C0:
				goto IL_5F2;
				IL_4C5:
				int num6 = num7 + 1;
				num7 = 0;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num6);
				IL_5B3:
				goto IL_5E7;
				IL_5B5:
				num7 = num2;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num);
				IL_5C5:;
			}
			catch when (endfilter(obj is Exception & num != 0 & num7 == 0))
			{
				Exception ex = (Exception)obj2;
				goto IL_5B5;
			}
			IL_5E7:
			throw ProjectData.CreateProjectError(-2146828237);
			IL_5F2:
			if (num7 != 0)
			{
				ProjectData.ClearProjectError();
			}
			return result;
		}

		// Token: 0x06002909 RID: 10505 RVA: 0x00113F10 File Offset: 0x00112110
		public void Save()
		{
			if (this.DataRow != null)
			{
				this.DataRow.Save();
			}
		}

		// Token: 0x0600290A RID: 10506 RVA: 0x00113F25 File Offset: 0x00112125
		[o_00__("2643")]
		public void Reject()
		{
			if (this.DataRow != null)
			{
				this.DataRow.RejectChanges();
			}
		}

		// Token: 0x0600290B RID: 10507 RVA: 0x00113F3A File Offset: 0x0011213A
		public void Accept()
		{
			if (this.DataRow != null)
			{
				this.DataRow.Accept();
			}
		}

		// Token: 0x0600290C RID: 10508 RVA: 0x00113F4F File Offset: 0x0011214F
		[o_00__("2895")]
		public void Load(bool blnSave = true)
		{
			if (this.DataRow != null)
			{
				this.DataRow.Load(blnSave);
			}
		}

		// Token: 0x0600290D RID: 10509 RVA: 0x00113F68 File Offset: 0x00112168
		public void Refresh()
		{
			int index = this.Index + this.Table.foxGrid.Rows.Fixed;
			this.Table.foxGrid.Rows[index].Invalidate();
		}

		// Token: 0x0600290E RID: 10510 RVA: 0x00113FB0 File Offset: 0x001121B0
		public void Refresh(string ColName)
		{
			int row = this.Index + this.Table.foxGrid.Rows.Fixed;
			if (this.Table.foxGrid.Cols.Contains(ColName))
			{
				int index = this.Table.foxGrid.Cols[ColName].Index;
				this.Table.foxGrid.Invalidate(row, index);
			}
		}

		// Token: 0x0600290F RID: 10511 RVA: 0x00114020 File Offset: 0x00112220
		public void EndEdit()
		{
			if (this.DataRow != null)
			{
				this.DataRow.BaseRow.EndEdit();
			}
		}

		// Token: 0x06002910 RID: 10512 RVA: 0x0011403C File Offset: 0x0011223C
		[o_00__("3386")]
		public object GetValue(string colName)
		{
			DataRow oo_0Ooo.___oo. = this.Oo_0Ooo.___oo.;
			object result;
			if (oo_0Ooo.___oo. == null)
			{
				result = null;
			}
			else if (this.Table.GridTreeVisible && this.Table.OO.oOOO0o..Contains(colName))
			{
				if (this.Table.OO.oOOO0o..ContainsKey(oo_0Ooo.___oo.))
				{
					result = this.Table.OO.oOOO0o.[oo_0Ooo.___oo.][colName];
				}
				else
				{
					result = oo_0Ooo.___oo.[colName];
				}
			}
			else
			{
				result = oo_0Ooo.___oo.[colName];
			}
			return result;
		}

		// Token: 0x040010DE RID: 4318
		private Table <<EMPTY_NAME>>;

		// Token: 0x040010DF RID: 4319
		private DataRowView <<EMPTY_NAME>>;

		// Token: 0x040010E0 RID: 4320
		private DataRow <<EMPTY_NAME>>;

		// Token: 0x040010E1 RID: 4321
		private int <<EMPTY_NAME>>;
	}
}
