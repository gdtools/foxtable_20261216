using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x0200030B RID: 779
	[ComVisible(true)]
	[o_00__("1438")]
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class RowCollection : IEnumerable<Row>
	{
		// Token: 0x06002911 RID: 10513 RVA: 0x001140BC File Offset: 0x001122BC
		internal RowCollection(Table A_0)
		{
			this.o0oO__.0. = A_0;
		}

		// Token: 0x170009A6 RID: 2470
		// (get) Token: 0x06002912 RID: 10514 RVA: 0x001140CB File Offset: 0x001122CB
		internal OOOoO__0_o0 View
		{
			get
			{
				return this.o0oO__.0..View;
			}
		}

		// Token: 0x170009A7 RID: 2471
		[EditorBrowsable(EditorBrowsableState.Never)]
		public Row this[int Index]
		{
			get
			{
				return new Row(this.o0oO__.0., this.View.O_.o_oOo_O.(Index));
			}
		}

		// Token: 0x170009A8 RID: 2472
		[EditorBrowsable(EditorBrowsableState.Never)]
		public Row this[int Index, bool IncludeGroup]
		{
			get
			{
				Row result;
				if (IncludeGroup)
				{
					result = new Row(this.o0oO__.0., Index);
				}
				else
				{
					result = new Row(this.o0oO__.0., this.View.O_.o_oOo_O.(Index));
				}
				return result;
			}
		}

		// Token: 0x170009A9 RID: 2473
		// (get) Token: 0x06002915 RID: 10517 RVA: 0x0011412C File Offset: 0x0011232C
		public int Count
		{
			get
			{
				return this.o0oO__.0..o0.00o.(false);
			}
		}

		// Token: 0x170009AA RID: 2474
		// (get) Token: 0x06002916 RID: 10518 RVA: 0x0011413A File Offset: 0x0011233A
		public int Count
		{
			get
			{
				return this.o0oO__.0..o0.00o.(IncludeGroup);
			}
		}

		// Token: 0x06002917 RID: 10519 RVA: 0x00114148 File Offset: 0x00112348
		[EditorBrowsable(EditorBrowsableState.Never)]
		public IEnumerator<Row> GetEnumerator()
		{
			return new oOO(this.o0oO__.0.);
		}

		// Token: 0x06002918 RID: 10520 RVA: 0x00114155 File Offset: 0x00112355
		[EditorBrowsable(EditorBrowsableState.Never)]
		public IEnumerator GetEnumerator1()
		{
			return new oOO(this.o0oO__.0.);
		}

		// Token: 0x06002919 RID: 10521 RVA: 0x00114162 File Offset: 0x00112362
		public bool Delete(int Index)
		{
			return this[Index].Delete();
		}

		// Token: 0x0600291A RID: 10522 RVA: 0x00114170 File Offset: 0x00112370
		public Row InsertNew()
		{
			int topRow = this.o0oO__.0..foxGrid.TopRow;
			if (this.o0oO__.0..foxGrid.Editor != null)
			{
				this.o0oO__.0..foxGrid.FinishEditing();
			}
			Row result;
			if (this.o0oO__.0..foxGrid.Editor != null)
			{
				result = null;
			}
			else if (!this.o0oO__.0..oOo0.O0_0o0_o.())
			{
				result = null;
			}
			else if (!this.o0oO__.0.())
			{
				result = null;
			}
			else if (!this.o0oO__.0..View.oo_Oo_Oo._oo.().Columns.Contains("_SortKey"))
			{
				MessageBox.Show("此表不支持插入行功能！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
				result = null;
			}
			else if (Operators.CompareString(this.o0oO__.0..View.o_O0_O._OOO.(), "", true) > 0)
			{
				MessageBox.Show("不能在排序状态下插入行！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
				result = null;
			}
			else
			{
				this.o0oO__.0..StopRedraw();
				decimal num;
				if (this.o0oO__.0..Position < 0)
				{
					num = 1m;
				}
				else if (this.o0oO__.0..Position == 0)
				{
					num = decimal.Subtract(Convert.ToDecimal(RuntimeHelpers.GetObjectValue(this.View.O_.o_oOo_O.(0)["_SortKey"])), 1m);
				}
				else
				{
					int num2;
					for (int i = this.View.Position; i < this.View.Count; i++)
					{
						num2 = i;
						if (this.View.O_.o_oOo_O.(i).Row.RowState != DataRowState.Added)
						{
							break;
						}
					}
					int num3;
					for (int i = this.View.Position - 1; i >= 0; i--)
					{
						num3 = i;
						if (this.View.O_.o_oOo_O.(i).Row.RowState != DataRowState.Added)
						{
							break;
						}
					}
					if (num3 == num2)
					{
						num = decimal.Subtract(Convert.ToDecimal(RuntimeHelpers.GetObjectValue(this.View.oo_Oo_Oo._oo.()["_SortKey"])), 1m);
					}
					else
					{
						if (this.View.O_.o_oOo_O.(num3).Row.RowState == DataRowState.Added && this.View.O_.o_oOo_O.(num2).Row.RowState == DataRowState.Added)
						{
							decimal num4 = decimal.Subtract(Convert.ToDecimal(RuntimeHelpers.GetObjectValue(this.View.O_.o_oOo_O.(num2)["_SortKey"])), 1m);
							if (this.View.Position == num2)
							{
								num = num4;
								num4 = decimal.Subtract(num4, 1m);
							}
							Dictionary<DataRow, decimal> dictionary = new Dictionary<DataRow, decimal>();
							int num5 = num2 - 1;
							int num6 = num3;
							for (int j = num5; j >= num6; j += -1)
							{
								dictionary.Add(this.View.O_.o_oOo_O.(j).Row, num4);
								if (j == this.View.Position)
								{
									num = decimal.Subtract(num4, 1m);
									num4 = decimal.Subtract(num4, 2m);
								}
								else
								{
									num4 = decimal.Subtract(num4, 1m);
								}
							}
							try
							{
								foreach (DataRow dataRow in dictionary.Keys)
								{
									dataRow["_SortKey"] = dictionary[dataRow];
								}
								goto IL_65C;
							}
							finally
							{
								Dictionary<DataRow, decimal>.KeyCollection.Enumerator enumerator;
								((IDisposable)enumerator).Dispose();
							}
						}
						if (this.View.O_.o_oOo_O.(num3).Row.RowState == DataRowState.Added)
						{
							decimal num7 = decimal.Subtract(Convert.ToDecimal(RuntimeHelpers.GetObjectValue(this.View.O_.o_oOo_O.(num2)["_SortKey"])), 1m);
							if (this.View.Position == num2)
							{
								num = num7;
								num7 = decimal.Subtract(num7, 1m);
							}
							int num8 = num2 - 1;
							int num9 = num3;
							for (int k = num8; k >= num9; k += -1)
							{
								if (k == this.View.Position)
								{
									num = num7;
									this.View.O_.o_oOo_O.(k)["_SortKey"] = decimal.Subtract(num7, 1m);
									num7 = decimal.Subtract(num7, 2m);
								}
								else
								{
									this.View.O_.o_oOo_O.(k)["_SortKey"] = num7;
									num7 = decimal.Subtract(num7, 1m);
								}
							}
						}
						else if (this.View.O_.o_oOo_O.(num2).Row.RowState == DataRowState.Added)
						{
							decimal num10 = decimal.Add(Convert.ToDecimal(RuntimeHelpers.GetObjectValue(this.View.O_.o_oOo_O.(num3)["_SortKey"])), 1m);
							int num11 = num3 + 1;
							int num12 = num2;
							for (int l = num11; l <= num12; l++)
							{
								if (l == this.View.Position)
								{
									num = num10;
									this.View.O_.o_oOo_O.(l)["_SortKey"] = decimal.Add(num10, 1m);
									num10 = decimal.Add(num10, 2m);
								}
								else
								{
									this.View.O_.o_oOo_O.(l)["_SortKey"] = num10;
									num10 = decimal.Add(num10, 1m);
								}
							}
						}
						else
						{
							decimal num13 = Convert.ToDecimal(RuntimeHelpers.GetObjectValue(this.View.O_.o_oOo_O.(num3)["_SortKey"]));
							decimal d = Convert.ToDecimal(RuntimeHelpers.GetObjectValue(this.View.O_.o_oOo_O.(num2)["_SortKey"]));
							int num14 = num2 - num3 + 1;
							decimal num15 = Math.Round(decimal.Divide(decimal.Subtract(d, num13), new decimal(num14)), 14);
							decimal num16 = decimal.Add(num13, num15);
							if (num14 == 2)
							{
								num = num16;
							}
							else
							{
								if (this.View.Position == num2)
								{
									num = decimal.Add(num13, decimal.Multiply(num15, new decimal(num14 - 1)));
								}
								int num17 = num3 + 1;
								int num18 = num2 - 1;
								for (int m = num17; m <= num18; m++)
								{
									if (m == this.View.Position)
									{
										num = num16;
										this.View.O_.o_oOo_O.(m)["_SortKey"] = decimal.Add(num16, num15);
										num16 = decimal.Add(decimal.Add(num16, num15), num15);
									}
									else
									{
										this.View.O_.o_oOo_O.(m)["_SortKey"] = num16;
										num16 = decimal.Add(num16, num15);
									}
								}
							}
						}
					}
				}
				IL_65C:
				DataRow dataRow2 = this.o0oO__.0..DataTable.BaseTable.NewRow();
				if (this.o0oO__.0..IsChild)
				{
					DataRelation dataRelation = this.o0oO__.0..View.O_.o_oOo_O.();
					int num19 = dataRelation.ChildColumns.Length - 1;
					for (int n = 0; n <= num19; n++)
					{
						dataRow2[dataRelation.ChildColumns[n].ColumnName] = RuntimeHelpers.GetObjectValue(this.View.O_.o_oOo_O.().oo_Oo_Oo._oo.().Row[dataRelation.ParentColumns[n].ColumnName]);
					}
				}
				try
				{
					foreach (Table table in OO_00oOO.Tables)
					{
						if (table.DataTable.BaseTable == this.o0oO__.0..DataTable.BaseTable)
						{
							table.View.SuspendBinding();
						}
					}
				}
				finally
				{
					IEnumerator<Table> enumerator2;
					if (enumerator2 != null)
					{
						enumerator2.Dispose();
					}
				}
				dataRow2["_SortKey"] = num;
				this.o0oO__.0..DataTable.BaseTable.Rows.Add(dataRow2);
				try
				{
					foreach (Table table2 in OO_00oOO.Tables)
					{
						if (table2.DataTable.BaseTable == this.o0oO__.0..DataTable.BaseTable)
						{
							table2.View.ResumeBinding();
							table2.ResetCurrentItem();
						}
					}
				}
				finally
				{
					IEnumerator<Table> enumerator3;
					if (enumerator3 != null)
					{
						enumerator3.Dispose();
					}
				}
				this.o0oO__.0..Position = this.o0oO__.0..FindRow(new DataRow(dataRow2));
				this.o0oO__.0..foxGrid.TopRow = topRow;
				this.o0oO__.0..ResumeRedraw();
				result = this.o0oO__.0..Current;
			}
			return result;
		}

		// Token: 0x0600291B RID: 10523 RVA: 0x001149C0 File Offset: 0x00112BC0
		public Row AddNew(int count = 1)
		{
			if (this.o0oO__.0..foxGrid.Editor != null)
			{
				this.o0oO__.0..foxGrid.FinishEditing();
			}
			Row result;
			if (this.o0oO__.0..foxGrid.Editor != null)
			{
				result = null;
			}
			else if (!this.o0oO__.0..oOo0.O0_0o0_o.())
			{
				result = null;
			}
			else if (!this.o0oO__.0.())
			{
				result = null;
			}
			else
			{
				string tableName = this.o0oO__.0..View.oo_Oo_Oo._oo.().TableName;
				DataRow dataRow = null;
				try
				{
					if (count > 5)
					{
						this.o0oO__.0..foxGrid.BeginUpdate();
					}
					for (int i = 1; i <= count; i++)
					{
						DataRow dataRow2 = this.o0oO__.0.();
						if (dataRow2 == null)
						{
							return null;
						}
						if (i == 1)
						{
							dataRow = dataRow2;
						}
						if (dataRow2.RowState == DataRowState.Detached)
						{
							break;
						}
						dataRow2.EndEdit();
					}
					if (dataRow.RowState != DataRowState.Detached)
					{
						this.View.Position = this.View.Count - count;
						if (this.View.oo_Oo_Oo._oo.() != null && this.View.oo_Oo_Oo._oo.().Row != dataRow)
						{
							this.View.Position = this.View.oo_Oo_Oo._oo.(dataRow);
						}
					}
					if (this.o0oO__.0..foxGrid.Row <= this.o0oO__.0..foxGrid.Rows.Fixed && this.View.oo_Oo_Oo._oo.() != null)
					{
						this.o0oO__.0..foxGrid.Row = this.o0oO__.0..foxGrid.Rows.Fixed;
						this.o0oO__.0..View.o_._OO0_o__.();
						this.o0oO__.0..View.oo0O.oo_O0__O.();
					}
					if (this.View.oo_Oo_Oo._oo.() != null && this.View.oo_Oo_Oo._oo.().Row == dataRow)
					{
						int position = this.View.Position;
						if (this.o0oO__.0..GrandTotal && this.View.Count == 1 && this.o0oO__.0..Grid.Row == this.o0oO__.0..Grid.Rows.Count - 1)
						{
							this.o0oO__.0..Grid.Row = this.o0oO__.0..Grid.Rows.Fixed;
						}
						return new Row(this.o0oO__.0., this.View.oo_Oo_Oo._oo.());
					}
					if (dataRow != null)
					{
						return new Row(this.o0oO__.0., dataRow);
					}
				}
				catch (Exception a_)
				{
					O0_0_O__.o0OOo__._o.(a_, "");
				}
				finally
				{
					if (count > 5)
					{
						this.o0oO__.0..foxGrid.EndUpdate();
					}
				}
				result = null;
			}
			return result;
		}

		// Token: 0x0600291C RID: 10524 RVA: 0x00114C94 File Offset: 0x00112E94
		private bool <<EMPTY_NAME>>()
		{
			DataRowEventArgs dataRowEventArgs = new DataRowEventArgs(OO_00oOO.DataTables[this.View.oo_Oo_Oo._oo.().TableName], null);
			string a_ = "BeforeAddDataRow";
			O00O0_oo_.OOoo0_00.O0o_O.(OO_00oOO.DataTables[this.View.oo_Oo_Oo._oo.().TableName].O.O00_O., a_, new object[]
			{
				dataRowEventArgs
			}, false, this.o0oO__.0..DataTable.Name, false);
			if (!dataRowEventArgs.Cancel && this.o0oO__.0..DataTable.GlobalHandler.BeforeAddDataRow)
			{
				O00O0_oo_.OOoo0_00.O0o_O.(O00O0_oo_.O___.O_0OoO., a_, new object[]
				{
					dataRowEventArgs
				}, false, "全局表事件", false);
			}
			return !dataRowEventArgs.Cancel;
		}

		// Token: 0x0600291D RID: 10525 RVA: 0x00114D50 File Offset: 0x00112F50
		private DataRow <<EMPTY_NAME>>()
		{
			string tableName = this.o0oO__.0..View.oo_Oo_Oo._oo.().TableName;
			DataRow result;
			try
			{
				if (OO_00oOO.DataTables[tableName].BaseTable.PrimaryKey.Length > 0 && !OO_00oOO.DataTables[tableName].frd_AutoIncrement)
				{
					DataRowView dataRowView = (DataRowView)this.o0oO__.0..View.AddNew();
					if (dataRowView.IsEdit && dataRowView.Row.Table.PrimaryKey.Length == 1 && !dataRowView.Row.IsNull(dataRowView.Row.Table.PrimaryKey[0]))
					{
						dataRowView.EndEdit();
					}
					result = dataRowView.Row;
				}
				else
				{
					DataRow dataRow = this.o0oO__.0..View.oo_Oo_Oo._oo.().NewRow();
					if (this.o0oO__.0..IsChild)
					{
						DataRelation dataRelation = this.o0oO__.0..View.O_.o_oOo_O.();
						int num = dataRelation.ChildColumns.Length - 1;
						for (int i = 0; i <= num; i++)
						{
							dataRow[dataRelation.ChildColumns[i].ColumnName] = RuntimeHelpers.GetObjectValue(this.View.O_.o_oOo_O.().oo_Oo_Oo._oo.().Row[dataRelation.ParentColumns[i].ColumnName]);
						}
					}
					this.o0oO__.0..View.oo_Oo_Oo._oo.().Rows.Add(dataRow);
					result = dataRow;
				}
			}
			catch (Exception a_)
			{
				O0_0_O__.o0OOo__._o.(a_, "");
				result = null;
			}
			return result;
		}

		// Token: 0x0600291E RID: 10526 RVA: 0x00114EF4 File Offset: 0x001130F4
		public void Remove(int Index)
		{
			this[Index].Remove();
		}

		// Token: 0x040010E2 RID: 4322
		private Table <<EMPTY_NAME>>;
	}
}
