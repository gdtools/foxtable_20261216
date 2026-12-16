using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.OleDb;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using C1.Win.C1FlexGrid;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable.Syscmd
{
	// Token: 0x0200052D RID: 1325
	[StandardModule]
	public sealed class Column
	{
		// Token: 0x06005754 RID: 22356 RVA: 0x002258A0 File Offset: 0x00223AA0
		private static bool <<EMPTY_NAME>>(bool A_0)
		{
			bool result;
			if (OO_00oOO.CurrentTable == null)
			{
				result = false;
			}
			else
			{
				DataTable dataTable = OO_00oOO.DataTables[OO_00oOO.CurrentTable.DataTable.Name];
				if ((dataTable.frd_Connection != null && O__OO0__O.OO_.0oo00Oo0O_.(dataTable.frd_Connection)) & !A_0)
				{
					MessageBox.Show("不能修改来自Oracle的数据表的结构！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
					result = false;
				}
				else if (((dataTable.frd_IsOuterQuery || dataTable.frd_IsInnerQuery) & !A_0 & !dataTable.AddByCode) || dataTable.AddByCode)
				{
					MessageBox.Show("对于查询表以及通过代码生成的临时表，不能直接通过菜单修改其结构。", "提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
					result = false;
				}
				else if ((Operators.CompareString(dataTable.ConnectionName, "", true) > 0 && O00O0_oo_.oo___O0OO.0.().ContainsKey(dataTable.ConnectionName)) & !A_0)
				{
					MessageBox.Show("不能修改来自Web数据源的表的结构!", "提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
					result = false;
				}
				else if (Operators.CompareString(dataTable.o_oO._., "", true) > 0 && dataTable.o_oO._..IndexOf("].[") > 0 && !A_0)
				{
					MessageBox.Show("不能修改非默认架构表的结构", "提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
					result = false;
				}
				else
				{
					result = true;
				}
			}
			return result;
		}

		// Token: 0x06005755 RID: 22357 RVA: 0x002259DB File Offset: 0x00223BDB
		public static void InsertDataColumn()
		{
		}

		// Token: 0x06005756 RID: 22358 RVA: 0x002259DD File Offset: 0x00223BDD
		[o_00__("0026")]
		public static void AddDataColumn()
		{
		}

		// Token: 0x06005757 RID: 22359 RVA: 0x002259DF File Offset: 0x00223BDF
		[o_00__("0025")]
		public static void InsertExpressionColumn()
		{
		}

		// Token: 0x06005758 RID: 22360 RVA: 0x002259E1 File Offset: 0x00223BE1
		[o_00__("0025")]
		public static void AddExpressionColumn()
		{
		}

		// Token: 0x06005759 RID: 22361 RVA: 0x002259E3 File Offset: 0x00223BE3
		[EditorBrowsable(EditorBrowsableState.Never)]
		public static void EditGetValueCode()
		{
		}

		// Token: 0x0600575A RID: 22362 RVA: 0x002259E8 File Offset: 0x00223BE8
		[o_00__("0031")]
		public static void EditExpression()
		{
			if (O0_0_O__.o_0O_0oo.oo0.() && Column.OoO.ooo0Oo_00.(true) && OO_00oOO.CurrentTable.DataTable.oO_.oo_o0.())
			{
				string a_ = "";
				oO0__0Oo0 oO0__0Oo = OO_00oOO.CurrentTable.foxGrid;
				if (oO0__0Oo.Cols[oO0__0Oo.Col].DataIndex != -1)
				{
					DataColumn dataColumn = OO_00oOO.CurrentTable.View.oo_Oo_Oo._oo.().Columns[oO0__0Oo.Cols[oO0__0Oo.Col].Name];
					DataRow dataRow = O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.Oo.oOO_0_O0.()].Rows.Find(new object[]
					{
						dataColumn.Table.TableName,
						dataColumn.ColumnName
					});
					if (dataRow != null)
					{
						a_ = Conversions.ToString(dataRow["Expression"]);
					}
					if (OO_00oOO.DataTables[dataColumn.Table.TableName].DataCols[dataColumn.ColumnName].IsTemporary)
					{
						if (new O\u3000o\u3000o\u3000\u3000(O00O0_oo_.o0._OO.().Tables[dataColumn.Table.TableName], dataColumn, a_, true).ShowDialog() == DialogResult.OK)
						{
							if (dataRow != null)
							{
								dataRow["Expression"] = dataColumn.Expression;
								OooOOoOOo.OoO_0_OoO_._.(O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.Oo.oOO_0_O0.()], true);
							}
							OO_00oOO.CurrentTable.foxGrid.Invalidate();
						}
					}
					else if (MessageBox.Show("只有表达式列才能设置表达式，是否现在增加一个表达式列？", "提示", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1) == DialogResult.Yes)
					{
						Column.AddExpressionColumn();
					}
				}
			}
		}

		// Token: 0x0600575B RID: 22363 RVA: 0x00225B7D File Offset: 0x00223D7D
		[o_00__("0030")]
		public static void Delete()
		{
		}

		// Token: 0x0600575C RID: 22364 RVA: 0x00225B7F File Offset: 0x00223D7F
		[o_00__("0036")]
		private static void <<EMPTY_NAME>>()
		{
		}

		// Token: 0x0600575D RID: 22365 RVA: 0x00225B81 File Offset: 0x00223D81
		[EditorBrowsable(EditorBrowsableState.Never)]
		public static void ChangeType()
		{
			Column.OoO.ooo0Oo_00.();
		}

		// Token: 0x0600575E RID: 22366 RVA: 0x00225B88 File Offset: 0x00223D88
		private static void <<EMPTY_NAME>>(DataTable A_0, DataCol A_1, ColumnDataTypeEnum A_2, ColumnDataTypeEnum A_3, int A_4, int A_5)
		{
			string text = "";
			string name = A_1.Name;
			bool flag;
			if (A_1.IsTemporary)
			{
				flag = true;
				text = A_1.Expression;
			}
			else
			{
				A_0.Save();
			}
			if (flag)
			{
				if (Operators.CompareString(text, "", true) > 0)
				{
					try
					{
						A_0.BaseTable.Columns.Add("_SysTemporaryColumnForTest", OooOOoOOo.oooOoo.Oo.(A_3), text);
					}
					catch (Exception ex)
					{
						bool flag2 = true;
						return;
					}
					finally
					{
						if (A_0.BaseTable.Columns.Contains("_SysTemporaryColumnForTest"))
						{
							A_0.BaseTable.Columns.Remove("_SysTemporaryColumnForTest");
						}
						try
						{
							foreach (Table table in OO_00oOO.Tables)
							{
								if (table.foxGrid.Cols.Contains("_SysTemporaryColumnForTest"))
								{
									table.foxGrid.Cols.Remove("_SysTemporaryColumnForTest");
								}
								table.o.____O_.(true, false);
							}
						}
						finally
						{
							IEnumerator<Table> enumerator;
							if (enumerator != null)
							{
								enumerator.Dispose();
							}
						}
						bool flag2;
						if (flag2)
						{
							MessageBox.Show("更改类类型失败，原因：新的数据类型和原计算公式不匹配！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
						}
					}
				}
				DataTable dataTable = O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.Oo.oOO_0_O0.()];
				try
				{
					DataRow dataRow = dataTable.Rows.Find(new object[]
					{
						A_0.Name,
						A_1.Name
					});
					if (dataRow != null)
					{
						dataRow["DataType"] = A_3;
						if (A_3 == ColumnDataTypeEnum.String)
						{
							dataRow["MaxLength"] = A_5;
						}
						OooOOoOOo.OoO_0_OoO_._.(O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.Oo.oOO_0_O0.()], true);
					}
					if (A_3 == ColumnDataTypeEnum.String && A_2 == ColumnDataTypeEnum.String && A_1.BaseColumn.MaxLength <= 255)
					{
						A_1.BaseColumn.MaxLength = A_5;
						return;
					}
				}
				catch (Exception a_)
				{
					O0_0_O__.o0OOo__._o.(a_, "");
					return;
				}
			}
			else if (A_2 != A_3 || A_4 != A_5)
			{
				try
				{
					OleDbConnection oleDbConnection = A_0.frd_Connection;
					OOoOO__0_O_0O oooOO__0_O_0O = new OOoOO__0_O_0O(oleDbConnection, O__OO0__O.oO_OO0.OOoOO.(oleDbConnection), oleDbConnection == O00O0_oo_.O_._0o_Oo0.());
					string a_2;
					if (oleDbConnection == O00O0_oo_.O_._0o_Oo0.())
					{
						a_2 = A_0.Name;
					}
					else
					{
						a_2 = A_0.o_oO._.;
					}
					oooOO__0_O_0O.O0._OO_0.().o.o00o_.(a_2).O0.00oOO0o.().O.oo0_0o__.(A_1.Name).oO_O0O.oO00_0.(A_3);
					if (A_3 == ColumnDataTypeEnum.String)
					{
						oooOO__0_O_0O.O0._OO_0.().o.o00o_.(a_2).O0.00oOO0o.().O.oo0_0o__.(A_1.Name).oO_O0O.oO00_0.(A_5);
					}
					if (oooOO__0_O_0O.O_.oO0_0oOOOOO.(true, false) == 0)
					{
						return;
					}
					if (A_3 == ColumnDataTypeEnum.String && A_2 == ColumnDataTypeEnum.String && A_1.BaseColumn.MaxLength <= 255)
					{
						A_1.BaseColumn.MaxLength = A_5;
						try
						{
							foreach (Table table2 in OO_00oOO.Tables)
							{
								if (table2.DataTable == A_0 && table2.Cols.Contains(A_1.Name))
								{
									table2.Cols[A_1.Name].o0._.();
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
						return;
					}
					A_0.oO0._o.();
				}
				catch (Exception a_3)
				{
					O0_0_O__.o0OOo__._o.(a_3, "");
					return;
				}
			}
			Dictionary<DataColumn, string> dictionary = new Dictionary<DataColumn, string>();
			try
			{
				foreach (object obj in O00O0_oo_.o0._OO.().Tables)
				{
					DataTable dataTable2 = (DataTable)obj;
					try
					{
						foreach (object obj2 in dataTable2.Columns)
						{
							DataColumn dataColumn = (DataColumn)obj2;
							if (Operators.CompareString(dataColumn.Expression, "", true) > 0 && dataColumn != A_1.BaseColumn)
							{
								dictionary.Add(dataColumn, dataColumn.Expression);
								dataColumn.Expression = "";
							}
						}
					}
					finally
					{
						IEnumerator enumerator4;
						if (enumerator4 is IDisposable)
						{
							(enumerator4 as IDisposable).Dispose();
						}
					}
				}
			}
			finally
			{
				IEnumerator enumerator3;
				if (enumerator3 is IDisposable)
				{
					(enumerator3 as IDisposable).Dispose();
				}
			}
			try
			{
				Type type = OooOOoOOo.oooOoo.Oo.(A_3);
				A_1.BaseColumn.Unique = false;
				string randString = ShareLibriay.GetRandString(8);
				A_0.oO.Oo_. = randString;
				if (flag)
				{
					A_0.BaseTable.Columns.Add(randString, type);
					if (A_3 == ColumnDataTypeEnum.String)
					{
						A_0.BaseTable.Columns[randString].MaxLength = A_5;
					}
					else if (A_3 == ColumnDataTypeEnum.Text)
					{
						A_0.BaseTable.Columns[randString].MaxLength = -1;
					}
					if (Operators.CompareString(text, "", true) > 0)
					{
						A_0.BaseTable.Columns[randString].Expression = text;
					}
					A_0.BaseTable.Columns.Remove(name);
					A_0.BaseTable.Columns[randString].ColumnName = name;
				}
				else
				{
					A_0.BaseTable.Columns.Add(randString, type);
					if (A_3 == ColumnDataTypeEnum.String)
					{
						A_0.BaseTable.Columns[randString].MaxLength = A_5;
					}
					List<oooo_> list = new List<oooo_>();
					try
					{
						foreach (Table table3 in OO_00oOO.Tables)
						{
							if (table3.View.oo_Oo_Oo._oo.() == A_0.BaseTable)
							{
								list.Add(new oooo_(table3));
							}
						}
					}
					finally
					{
						IEnumerator<Table> enumerator5;
						if (enumerator5 != null)
						{
							enumerator5.Dispose();
						}
					}
					if (type == typeof(DateTime) && A_0.DataCols[name].IsNumeric)
					{
						try
						{
							foreach (object obj3 in A_0.BaseTable.Rows)
							{
								DataRow dataRow2 = (DataRow)obj3;
								if (!dataRow2.IsNull(name))
								{
									dataRow2[randString] = new DateTime(599264352000000000L).AddDays(Conversions.ToDouble(dataRow2[name]));
								}
							}
							goto IL_9BC;
						}
						finally
						{
							IEnumerator enumerator6;
							if (enumerator6 is IDisposable)
							{
								(enumerator6 as IDisposable).Dispose();
							}
						}
					}
					if (A_0.DataCols[name].IsDate & type != typeof(string))
					{
						try
						{
							foreach (object obj4 in A_0.BaseTable.Rows)
							{
								DataRow dataRow3 = (DataRow)obj4;
								if (!dataRow3.IsNull(name))
								{
									dataRow3[randString] = (Conversions.ToDate(dataRow3[name]) - new DateTime(599264352000000000L)).TotalDays;
								}
							}
							goto IL_9BC;
						}
						finally
						{
							IEnumerator enumerator7;
							if (enumerator7 is IDisposable)
							{
								(enumerator7 as IDisposable).Dispose();
							}
						}
					}
					if (A_0.BaseTable.Columns[randString].DataType == typeof(bool))
					{
						try
						{
							foreach (object obj5 in A_0.BaseTable.Rows)
							{
								DataRow dataRow4 = (DataRow)obj5;
								if (dataRow4.IsNull(name))
								{
									dataRow4[randString] = false;
								}
								else
								{
									dataRow4[randString] = Conversions.ToBoolean(dataRow4[name]);
								}
							}
							goto IL_9BC;
						}
						finally
						{
							IEnumerator enumerator8;
							if (enumerator8 is IDisposable)
							{
								(enumerator8 as IDisposable).Dispose();
							}
						}
					}
					if (A_0.BaseTable.Columns[name].DataType == typeof(DateTime))
					{
						try
						{
							foreach (object obj6 in A_0.BaseTable.Rows)
							{
								DataRow dataRow5 = (DataRow)obj6;
								if (!dataRow5.IsNull(name))
								{
									DateTime dateTime = Conversions.ToDate(dataRow5[name]);
									switch (A_0.DataCols[name].DateTimeFormat)
									{
									case DateTimeFormatEnum.Date:
										dataRow5[randString] = Strings.Format(dateTime, "yyyy-MM-dd");
										break;
									case DateTimeFormatEnum.Time:
										dataRow5[randString] = Strings.Format(dateTime, "HH:mm");
										break;
									case DateTimeFormatEnum.DateTime:
										dataRow5[randString] = Strings.Format(dateTime, "yyyy-MM-dd HH:mm");
										break;
									case DateTimeFormatEnum.DateLongTime:
										dataRow5[randString] = Strings.Format(dateTime, "yyyy-MM-dd HH:mm:ss");
										break;
									}
								}
							}
							goto IL_9BC;
						}
						finally
						{
							IEnumerator enumerator9;
							if (enumerator9 is IDisposable)
							{
								(enumerator9 as IDisposable).Dispose();
							}
						}
					}
					if (O__OO0__O.O_0.Oooo.(type))
					{
						try
						{
							foreach (object obj7 in A_0.BaseTable.Rows)
							{
								DataRow dataRow6 = (DataRow)obj7;
								if (!dataRow6.IsNull(name) && Operators.CompareString(Conversions.ToString(RuntimeHelpers.GetObjectValue(dataRow6[name])).Trim(), "", true) != 0 && !dataRow6.IsNull(name))
								{
									dataRow6[randString] = Conversions.ToDecimal(dataRow6[name]);
								}
							}
							goto IL_9BC;
						}
						finally
						{
							IEnumerator enumerator10;
							if (enumerator10 is IDisposable)
							{
								(enumerator10 as IDisposable).Dispose();
							}
						}
					}
					try
					{
						foreach (object obj8 in A_0.BaseTable.Rows)
						{
							DataRow dataRow7 = (DataRow)obj8;
							dataRow7[randString] = RuntimeHelpers.GetObjectValue(dataRow7[name]);
						}
					}
					finally
					{
						IEnumerator enumerator11;
						if (enumerator11 is IDisposable)
						{
							(enumerator11 as IDisposable).Dispose();
						}
					}
					IL_9BC:
					A_0.BaseTable.AcceptChanges();
					A_0.BaseTable.Columns.Remove(name);
					A_0.BaseTable.Columns[randString].ColumnName = name;
					try
					{
						foreach (oooo_ oooo_ in list)
						{
							oooo_.Oo_0_o__.o_oo_.(null);
						}
					}
					finally
					{
						List<oooo_>.Enumerator enumerator12;
						((IDisposable)enumerator12).Dispose();
					}
				}
				A_0.DataCols.OO._oOO0_OO.(name);
				A_1 = A_0.DataCols[name];
				if (flag)
				{
					A_1.IsTemporary = true;
				}
				try
				{
					foreach (DataColumn dataColumn2 in dictionary.Keys)
					{
						dataColumn2.Expression = dictionary[dataColumn2];
					}
				}
				finally
				{
					Dictionary<DataColumn, string>.KeyCollection.Enumerator enumerator13;
					((IDisposable)enumerator13).Dispose();
				}
				A_1.O0_o.0__o0O_.();
				try
				{
					foreach (Table table4 in OO_00oOO.Tables)
					{
						if (table4.foxGrid.FindForm() != null)
						{
							table4.o.____O_.(true, false);
						}
					}
				}
				finally
				{
					IEnumerator<Table> enumerator14;
					if (enumerator14 != null)
					{
						enumerator14.Dispose();
					}
				}
			}
			catch (Exception a_4)
			{
				O0_0_O__.o0OOo__._o.(a_4, "");
			}
			finally
			{
				OO_00oOO.MainTable.foxGrid.Refresh();
				if (A_1 != null)
				{
					A_1.o0.0O. = true;
				}
			}
		}

		// Token: 0x0600575F RID: 22367 RVA: 0x00226884 File Offset: 0x00224A84
		[EditorBrowsable(EditorBrowsableState.Never)]
		public static void Modify()
		{
			Column.OoO.ooo0Oo_00.();
		}

		// Token: 0x06005760 RID: 22368 RVA: 0x0022688B File Offset: 0x00224A8B
		[EditorBrowsable(EditorBrowsableState.Never)]
		public static void Rename()
		{
			Column.Modify();
		}

		// Token: 0x06005761 RID: 22369 RVA: 0x00226894 File Offset: 0x00224A94
		private static void <<EMPTY_NAME>>(DataTable A_0, DataCol A_1, string A_2, string A_3, string A_4, string A_5)
		{
			bool flag;
			if (A_1.IsTemporary)
			{
				flag = true;
			}
			if (Operators.CompareString(A_5, A_4, true) != 0)
			{
				A_1.Setting.Caption = A_5;
				A_1.ooO.O.(true);
				if (Operators.CompareString(A_3, A_2, true) == 0)
				{
					try
					{
						foreach (Table table in OO_00oOO.Tables)
						{
							if (!table.o.____O_.(true, false) && table.DataTable == A_0)
							{
								table.oO_0o_O_00Oo.O.(true);
							}
						}
						return;
					}
					finally
					{
						IEnumerator<Table> enumerator;
						if (enumerator != null)
						{
							enumerator.Dispose();
						}
					}
				}
			}
			if (Operators.CompareString(A_3, A_2, true) != 0 && A_0.DataCols.ooo0ooOOOo_.O.(A_2, A_3))
			{
				if (flag)
				{
					DataRow dataRow = O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.Oo.oOO_0_O0.()].Rows.Find(new object[]
					{
						A_0.Name,
						A_2
					});
					if (dataRow != null)
					{
						dataRow["Column"] = A_3;
						OooOOoOOo.OoO_0_OoO_._.(O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.Oo.oOO_0_O0.()], true);
					}
				}
				else
				{
					OleDbConnection oleDbConnection = A_0.frd_Connection;
					if (O__OO0__O.oO_OO0.OOoOO.(oleDbConnection))
					{
						OleDbCommand oleDbCommand = new OleDbCommand(string.Concat(new string[]
						{
							"exec sp_rename '",
							A_0.o_oO._.,
							".",
							A_2,
							"','",
							A_3,
							"','column'"
						}), oleDbConnection);
						try
						{
							oleDbConnection.Open();
							oleDbCommand.ExecuteScalar();
							goto IL_1E0;
						}
						catch (Exception a_)
						{
							O0_0_O__.o0OOo__._o.(a_, "");
							return;
						}
						finally
						{
							oleDbConnection.Close();
						}
					}
					OOoOO__0_O_0O oooOO__0_O_0O = new OOoOO__0_O_0O(oleDbConnection, false, oleDbConnection == O00O0_oo_.O_._0o_Oo0.());
					string a_2;
					if (oleDbConnection == O00O0_oo_.O_._0o_Oo0.())
					{
						a_2 = A_0.Name;
					}
					else
					{
						a_2 = A_0.o_oO._.;
					}
					oooOO__0_O_0O.O0._OO_0.().o.o00o_.(a_2).O0.00oOO0o.().O.oo0_0o__.(A_2).Name = A_3;
					if (oooOO__0_O_0O.O_.oO0_0oOOOOO.(false, false) == 0)
					{
						return;
					}
					IL_1E0:
					A_0.oO0._o.();
				}
				try
				{
					foreach (Table table2 in OO_00oOO.Tables)
					{
						if (table2.DataTable == A_0)
						{
							table2.Cols.RenameColumn(A_2, A_3);
							table2.o.____O_.(A_2, A_3);
							table2._frdTableLayout.O0oO_.o___0_o.(A_2, A_3);
						}
						table2.o.____O_.(true, false);
						table2.foxGrid.Refresh();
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
				try
				{
					foreach (object obj in O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.O.__o__oOo.()].Rows)
					{
						DataRow dataRow2 = (DataRow)obj;
						if (Operators.CompareString(Conversions.ToString(dataRow2["Table"]), A_0.Name, true) == 0 && !dataRow2.IsNull("Column") && Operators.CompareString(Conversions.ToString(dataRow2["Column"]), A_2, true) == 0)
						{
							dataRow2["Column"] = A_3;
							break;
						}
					}
				}
				finally
				{
					IEnumerator enumerator3;
					if (enumerator3 is IDisposable)
					{
						(enumerator3 as IDisposable).Dispose();
					}
				}
				OooOOoOOo.OoO_0_OoO_._.(O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.O.__o__oOo.()], true);
				try
				{
					foreach (object obj2 in O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.oO.00o00O.()].Rows)
					{
						DataRow dataRow3 = (DataRow)obj2;
						if (Operators.CompareString(Conversions.ToString(dataRow3["ParentTable"]), A_0.Name, true) == 0)
						{
							string text = "\t" + Conversions.ToString(dataRow3["ParentCols"]) + "\t";
							text = text.Replace("\t" + A_2 + "\t", "\t" + A_3 + "\t");
							text = text.Trim("\t".ToCharArray());
							if (Operators.CompareString(text, Conversions.ToString(dataRow3["ParentCols"]), true) != 0)
							{
								dataRow3["ParentCols"] = text;
							}
						}
						else if (Operators.CompareString(Conversions.ToString(dataRow3["ChildTable"]), A_0.Name, true) == 0)
						{
							string text2 = "\t" + Conversions.ToString(dataRow3["ChildCols"]) + "\t";
							text2 = text2.Replace("\t" + A_2 + "\t", "\t" + A_3 + "\t");
							text2 = text2.Trim("\t".ToCharArray());
							if (Operators.CompareString(text2, Conversions.ToString(dataRow3["ChildCols"]), true) != 0)
							{
								dataRow3["ChildCols"] = text2;
							}
						}
					}
				}
				finally
				{
					IEnumerator enumerator4;
					if (enumerator4 is IDisposable)
					{
						(enumerator4 as IDisposable).Dispose();
					}
				}
				OooOOoOOo.OoO_0_OoO_._.(O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.oO.00o00O.()], true);
				try
				{
					foreach (object obj3 in O00O0_oo_.o0._OO.().Tables[A_0.Name].Columns)
					{
						DataColumn dataColumn = (DataColumn)obj3;
						if (Operators.CompareString(dataColumn.Expression, "", true) > 0 && dataColumn.Expression.IndexOf(A_2, StringComparison.CurrentCultureIgnoreCase) >= 0)
						{
							try
							{
								string text3 = ShareLibriay.ReplaceFiledIgnoreCase(dataColumn.Expression, A_2, A_3);
								if (Operators.CompareString(dataColumn.Expression, text3, true) != 0)
								{
									dataColumn.Expression = text3;
									DataRow dataRow4 = O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.Oo.oOO_0_O0.()].Rows.Find(new object[]
									{
										A_0.Name,
										dataColumn.ColumnName
									});
									if (dataRow4 != null)
									{
										dataRow4["Expression"] = dataColumn.Expression;
									}
								}
							}
							catch (Exception a_3)
							{
								O0_0_O__.o0OOo__._o.(a_3, "");
							}
						}
					}
				}
				finally
				{
					IEnumerator enumerator5;
					if (enumerator5 is IDisposable)
					{
						(enumerator5 as IDisposable).Dispose();
					}
				}
				try
				{
					foreach (object obj4 in O00O0_oo_.o0._OO.().Relations)
					{
						DataRelation dataRelation = (DataRelation)obj4;
						if (Operators.CompareString(dataRelation.ChildTable.TableName, A_0.Name, true) == 0)
						{
							string text4 = "Child(" + dataRelation.RelationName + ")." + A_2;
							string text5 = string.Concat(new string[]
							{
								"Child([",
								dataRelation.RelationName,
								"]).[",
								A_2,
								"]"
							});
							string text6 = "Child." + A_2;
							string text7 = "Child([" + dataRelation.RelationName + "])." + A_2;
							string text8 = string.Concat(new string[]
							{
								"Child(",
								dataRelation.RelationName,
								").[",
								A_2,
								"]"
							});
							string newValue = "Child(" + dataRelation.RelationName + ")." + A_3;
							string newValue2 = string.Concat(new string[]
							{
								"Child([",
								dataRelation.RelationName,
								"]).[",
								A_3,
								"]"
							});
							string newValue3 = "Child." + A_3;
							string newValue4 = "Child([" + dataRelation.RelationName + "])." + A_3;
							string newValue5 = string.Concat(new string[]
							{
								"Child(",
								dataRelation.RelationName,
								").[",
								A_3,
								"]"
							});
							try
							{
								foreach (object obj5 in dataRelation.ParentTable.Columns)
								{
									DataColumn dataColumn2 = (DataColumn)obj5;
									if (Operators.CompareString(dataColumn2.Expression, "", true) > 0)
									{
										string text9 = dataColumn2.Expression;
										if (text9.IndexOf(text4, StringComparison.CurrentCultureIgnoreCase) > 0 || text9.IndexOf(text5, StringComparison.CurrentCultureIgnoreCase) > 0 || text9.IndexOf(text6, StringComparison.CurrentCultureIgnoreCase) > 0 || text9.IndexOf(text7, StringComparison.CurrentCultureIgnoreCase) >= 0 || text9.IndexOf(text8, StringComparison.CurrentCultureIgnoreCase) >= 0)
										{
											text9 = ShareLibriay.ReplaceFiledIgnoreCase(text9, text4, newValue);
											text9 = ShareLibriay.ReplaceFiledIgnoreCase(text9, text5, newValue2);
											text9 = ShareLibriay.ReplaceFiledIgnoreCase(text9, text6, newValue3);
											text9 = ShareLibriay.ReplaceFiledIgnoreCase(text9, text7, newValue4);
											text9 = ShareLibriay.ReplaceFiledIgnoreCase(text9, text8, newValue5);
											try
											{
												dataColumn2.Expression = text9;
												DataRow dataRow5 = O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.Oo.oOO_0_O0.()].Rows.Find(new object[]
												{
													dataRelation.ParentTable.TableName,
													dataColumn2.ColumnName
												});
												if (dataRow5 != null)
												{
													dataRow5["Expression"] = text9;
												}
											}
											catch (Exception ex)
											{
											}
										}
									}
								}
								continue;
							}
							finally
							{
								IEnumerator enumerator7;
								if (enumerator7 is IDisposable)
								{
									(enumerator7 as IDisposable).Dispose();
								}
							}
						}
						if (Operators.CompareString(dataRelation.ParentTable.TableName, A_0.Name, true) == 0)
						{
							string text4 = "Parent(" + dataRelation.RelationName + ")." + A_2;
							string text5 = string.Concat(new string[]
							{
								"Parent([",
								dataRelation.RelationName,
								"]).[",
								A_2,
								"]"
							});
							string text6 = "Parent." + A_2;
							string text7 = "Parent([" + dataRelation.RelationName + "])." + A_2;
							string text8 = string.Concat(new string[]
							{
								"Parent(",
								dataRelation.RelationName,
								").[",
								A_2,
								"]"
							});
							string newValue = "Parent(" + dataRelation.RelationName + ")." + A_3;
							string newValue2 = string.Concat(new string[]
							{
								"Parent([",
								dataRelation.RelationName,
								"]).[",
								A_3,
								"]"
							});
							string newValue3 = "Parent." + A_3;
							string newValue4 = "Parent([" + dataRelation.RelationName + "])." + A_3;
							string newValue5 = string.Concat(new string[]
							{
								"Parent(",
								dataRelation.RelationName,
								").[",
								A_3,
								"]"
							});
							try
							{
								foreach (object obj6 in dataRelation.ChildTable.Columns)
								{
									DataColumn dataColumn3 = (DataColumn)obj6;
									if (Operators.CompareString(dataColumn3.Expression, "", true) > 0)
									{
										string text10 = dataColumn3.Expression;
										if (text10.IndexOf(text4, StringComparison.CurrentCultureIgnoreCase) >= 0 || text10.IndexOf(text5, StringComparison.CurrentCultureIgnoreCase) >= 0 || text10.IndexOf(text6, StringComparison.CurrentCultureIgnoreCase) >= 0 || text10.IndexOf(text7, StringComparison.CurrentCultureIgnoreCase) >= 0 || text10.IndexOf(text8, StringComparison.CurrentCultureIgnoreCase) >= 0)
										{
											text10 = ShareLibriay.ReplaceFiledIgnoreCase(text10, text4, newValue);
											text10 = ShareLibriay.ReplaceFiledIgnoreCase(text10, text5, newValue2);
											text10 = ShareLibriay.ReplaceFiledIgnoreCase(text10, text6, newValue3);
											text10 = ShareLibriay.ReplaceFiledIgnoreCase(text10, text7, newValue4);
											text10 = ShareLibriay.ReplaceFiledIgnoreCase(text10, text8, newValue5);
											try
											{
												dataColumn3.Expression = text10;
												DataRow dataRow6 = O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.Oo.oOO_0_O0.()].Rows.Find(new object[]
												{
													dataRelation.ChildTable.TableName,
													dataColumn3.ColumnName
												});
												if (dataRow6 != null)
												{
													dataRow6["Expression"] = text10;
												}
											}
											catch (Exception ex2)
											{
											}
										}
									}
								}
							}
							finally
							{
								IEnumerator enumerator8;
								if (enumerator8 is IDisposable)
								{
									(enumerator8 as IDisposable).Dispose();
								}
							}
						}
					}
				}
				finally
				{
					IEnumerator enumerator6;
					if (enumerator6 is IDisposable)
					{
						(enumerator6 as IDisposable).Dispose();
					}
				}
				OooOOoOOo.OoO_0_OoO_._.(O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.Oo.oOO_0_O0.()], true);
			}
		}

		// Token: 0x06005762 RID: 22370 RVA: 0x002275CC File Offset: 0x002257CC
		[o_00__("0039")]
		public static void Lock()
		{
			Table table = OO_00oOO.CurrentTable;
			if (table != null)
			{
				oOo_o0O0 oOo_o0O = new oOo_o0O0();
				if (table.foxGrid.Col >= table.foxGrid.Cols.Fixed)
				{
					DataTable dataTable = OO_00oOO.CurrentTable.DataTable;
					int leftCol = OO_00oOO.CurrentTable.foxGrid.Selection.LeftCol;
					int rightCol = OO_00oOO.CurrentTable.foxGrid.Selection.RightCol;
					for (int i = leftCol; i <= rightCol; i++)
					{
						string name = table.foxGrid.Cols[i].Name;
						if (!dataTable.DataCols[name].AllowEdit)
						{
							return;
						}
						oOo_o0O.O_O_0_.o_.(dataTable.DataCols[name]);
						dataTable.DataCols[name].AllowEdit = false;
						table.foxGrid.Rows[table.foxGrid.Rows.Fixed - 1].Invalidate();
					}
				}
				if (oOo_o0O.O_O_0_.o_.() > 0)
				{
					OO_00oOO.CurrentTable.O00O00oO.Oo0..oOoo0oOOo_._Oo.(oOo_o0O);
				}
			}
		}

		// Token: 0x06005763 RID: 22371 RVA: 0x002276F0 File Offset: 0x002258F0
		[o_00__("0039")]
		public static void UnLock()
		{
			Table table = OO_00oOO.CurrentTable;
			if (table != null)
			{
				oOo_o0O0 oOo_o0O = new oOo_o0O0();
				if (table.foxGrid.Col >= table.foxGrid.Cols.Fixed)
				{
					DataTable dataTable = OO_00oOO.CurrentTable.DataTable;
					int leftCol = OO_00oOO.CurrentTable.foxGrid.Selection.LeftCol;
					int rightCol = OO_00oOO.CurrentTable.foxGrid.Selection.RightCol;
					for (int i = leftCol; i <= rightCol; i++)
					{
						string name = table.foxGrid.Cols[i].Name;
						if (dataTable.DataCols[name].AllowEdit)
						{
							return;
						}
						oOo_o0O.O_O_0_.o_.(dataTable.DataCols[name]);
						dataTable.DataCols[name].AllowEdit = true;
						table.foxGrid.Rows[table.foxGrid.Rows.Fixed - 1].Invalidate();
					}
				}
				if (oOo_o0O.O_O_0_.o_.() > 0)
				{
					OO_00oOO.CurrentTable.O00O00oO.Oo0..oOoo0oOOo_._Oo.(oOo_o0O);
				}
			}
		}

		// Token: 0x06005764 RID: 22372 RVA: 0x00227814 File Offset: 0x00225A14
		[o_00__("0032")]
		public static void MoveLeft()
		{
			if (OO_00oOO.CurrentTable != null)
			{
				CellRange cellRange = OO_00oOO.CurrentTable.foxGrid.Selection;
				OO_00oOO.CurrentTable.o.____O_.(cellRange.c1, cellRange.c2, cellRange.c1 - 1, true);
				OO_00oOO.CurrentTable.NeedSaveSetting = true;
				cellRange = default(CellRange);
			}
		}

		// Token: 0x06005765 RID: 22373 RVA: 0x00227870 File Offset: 0x00225A70
		[o_00__("0032")]
		public static void MoveRight()
		{
			if (OO_00oOO.CurrentTable != null)
			{
				CellRange cellRange = OO_00oOO.CurrentTable.foxGrid.Selection;
				OO_00oOO.CurrentTable.o.____O_.(cellRange.c1, cellRange.c2, cellRange.c2 + 1, true);
				OO_00oOO.CurrentTable.NeedSaveSetting = true;
				cellRange = default(CellRange);
			}
		}

		// Token: 0x06005766 RID: 22374 RVA: 0x002278CC File Offset: 0x00225ACC
		[o_00__("0037")]
		public static void Hide()
		{
			Table table = OO_00oOO.CurrentTable;
			if (table != null)
			{
				table.O00O00oO.Oo0..oOoo0oOOo_._Oo.(new O_O0O_(table));
				OO_00oOO.CurrentTable.NeedSaveSetting = true;
				int leftCol = table.foxGrid.Selection.LeftCol;
				int rightCol = table.foxGrid.Selection.RightCol;
				for (int i = leftCol; i <= rightCol; i++)
				{
					table.foxGrid.Cols[i].Visible = false;
				}
				int num = table.foxGrid.Selection.RightCol + 1;
				int num2 = table.foxGrid.Cols.Count - 1;
				for (int j = num; j <= num2; j++)
				{
					if (table.foxGrid.Cols[j].Visible)
					{
						table.foxGrid.Col = j;
						return;
					}
				}
				int num3 = table.foxGrid.Selection.LeftCol - 1;
				int @fixed = table.foxGrid.Cols.Fixed;
				for (int k = num3; k >= @fixed; k += -1)
				{
					if (table.foxGrid.Cols[k].Visible)
					{
						table.foxGrid.Col = k;
						return;
					}
				}
			}
		}

		// Token: 0x06005767 RID: 22375 RVA: 0x00227A08 File Offset: 0x00225C08
		[o_00__("0037")]
		public static void UnHide()
		{
			Table a_;
			if (OO_00oOO.CurrentTable != null)
			{
				a_ = OO_00oOO.CurrentTable;
			}
			else
			{
				if (OO_00oOO.CurrentTable == null)
				{
					return;
				}
				a_ = OO_00oOO.CurrentTable;
			}
			TableEventArgs tableEventArgs = new TableEventArgs(OO_00oOO.CurrentTable);
			O00O0_oo_.OOoo0_00.O0o_O.(OO_00oOO.CurrentTable.DataTable.O.O00_O., "BeforeUnhideColumn", new object[]
			{
				tableEventArgs
			}, true, OO_00oOO.CurrentTable.DataTable.Name, false);
			new OO\u3002o(a_).ShowDialog();
		}

		// Token: 0x06005768 RID: 22376 RVA: 0x00227A80 File Offset: 0x00225C80
		[o_00__("0038")]
		public static void Freeze()
		{
			Table table;
			if (OO_00oOO.CurrentTable != null)
			{
				table = OO_00oOO.CurrentTable;
			}
			else
			{
				if (OO_00oOO.CurrentTable == null)
				{
					return;
				}
				table = OO_00oOO.CurrentTable;
			}
			o\u3002\u3000\u3002\u3002\u3000o\u3000\u3000\u3002\u3000\u3002\u3000 o_u3002_u3000_u3002_u3002_u3000o_u3000_u3000_u3002_u3000_u3002_u = new o\u3002\u3000\u3002\u3002\u3000o\u3000\u3000\u3002\u3000\u3002\u3000("冻结列", "冻结列数量:", 2, 0, table.foxGrid.Cols.Count - table.foxGrid.Cols.Fixed, "冻结列数超出范围");
			if (o_u3002_u3000_u3002_u3002_u3000o_u3000_u3000_u3002_u3000_u3002_u.ShowDialog() == DialogResult.OK)
			{
				table.foxGrid.Cols.Frozen = o_u3002_u3000_u3002_u3002_u3000o_u3000_u3000_u3002_u3000_u3002_u.Value;
				table.NeedSaveSetting = true;
			}
		}

		// Token: 0x06005769 RID: 22377 RVA: 0x00227B08 File Offset: 0x00225D08
		[o_00__("0038")]
		public static void UnFreeze()
		{
			Table table;
			if (OO_00oOO.CurrentTable != null)
			{
				table = OO_00oOO.CurrentTable;
			}
			else
			{
				if (OO_00oOO.CurrentTable == null)
				{
					return;
				}
				table = OO_00oOO.CurrentTable;
			}
			table.foxGrid.Cols.Frozen = 0;
		}

		// Token: 0x0600576A RID: 22378 RVA: 0x00227B42 File Offset: 0x00225D42
		public static void ModifyProperty()
		{
		}

		// Token: 0x0600576B RID: 22379 RVA: 0x00227B44 File Offset: 0x00225D44
		[o_00__("A0042")]
		public static void Width()
		{
			if (OO_00oOO.CurrentTable != null)
			{
				new O\u3000\u3002\u3002\u3000\u3000(OO_00oOO.CurrentTable).ShowDialog();
			}
		}

		// Token: 0x0600576C RID: 22380 RVA: 0x00227B60 File Offset: 0x00225D60
		public static void ChangeTextAlign(TextAlignEnum Align)
		{
			if (OO_00oOO.CurrentTable != null && OO_00oOO.CurrentTable.foxGrid.Col >= OO_00oOO.CurrentTable.foxGrid.Cols.Fixed)
			{
				oOoOo0__OO0O oOoOo0__OO0O = new oOoOo0__OO0O(OO_00oOO.CurrentTable);
				int leftCol = OO_00oOO.CurrentTable.foxGrid.Selection.LeftCol;
				int rightCol = OO_00oOO.CurrentTable.foxGrid.Selection.RightCol;
				for (int i = leftCol; i <= rightCol; i++)
				{
					DataCol dataCol = OO_00oOO.CurrentTable.DataTable.DataCols[OO_00oOO.CurrentTable.foxGrid.Cols[i].Name];
					dataCol.TextAlign = Align;
					dataCol.ooO.O.(false);
					oOoOo0__OO0O.Oo_Oo0O.O.(dataCol.Name);
					try
					{
						foreach (Table table in OO_00oOO.Tables)
						{
							if (table.DataTable == OO_00oOO.CurrentTable.DataTable && table.Cols.Contains(dataCol.Name))
							{
								table.Cols[dataCol.Name].TextAlign = Align;
							}
						}
					}
					finally
					{
						IEnumerator<Table> enumerator;
						if (enumerator != null)
						{
							enumerator.Dispose();
						}
					}
				}
				if (oOoOo0__OO0O.Oo_Oo0O.O.() > 0)
				{
					OO_00oOO.CurrentTable.O00O00oO.Oo0..oOoo0oOOo_._Oo.(oOoOo0__OO0O);
				}
			}
		}

		// Token: 0x0600576D RID: 22381 RVA: 0x00227CD0 File Offset: 0x00225ED0
		[EditorBrowsable(EditorBrowsableState.Never)]
		public static void GetAllValue()
		{
		}

		// Token: 0x0600576E RID: 22382 RVA: 0x00227CD4 File Offset: 0x00225ED4
		private static bool <<EMPTY_NAME>>(DataCol A_0)
		{
			bool result;
			if (!O0_0_O__.o_0O_0oo.oo0.())
			{
				result = false;
			}
			else if (A_0.DataTable.frd_IsInnerQuery || A_0.DataTable.frd_IsOuterQuery || A_0.DataTable.frd_IsTemporary || A_0.DataTable.AddByCode)
			{
				MessageBox.Show("查询表或临时表不能转换列！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
				result = false;
			}
			else if (O__OO0__O.OO_.0oo00Oo0O_.(A_0.DataTable.frd_Connection))
			{
				MessageBox.Show("来自Oracle的表不能转换列！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
				result = false;
			}
			else
			{
				result = true;
			}
			return result;
		}

		// Token: 0x0600576F RID: 22383 RVA: 0x00227D64 File Offset: 0x00225F64
		[o_00__("2494")]
		public static void DataToExp()
		{
			OO_00oOO.CurrentTable.DataTable.Name;
			if (OO_00oOO.CurrentTable.foxGrid.Col > 0)
			{
				DataCol dataCol = OO_00oOO.CurrentTable.DataTable.DataCols[OO_00oOO.CurrentTable.foxGrid.Cols[OO_00oOO.CurrentTable.foxGrid.Col].Name];
				if (Column.O__00Oo__.__.(dataCol))
				{
					if (dataCol.O._Oo_oO000__.())
					{
						MessageBox.Show("不能将关联列转换为表达式列！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
						return;
					}
					if (dataCol.IsTemporary)
					{
						MessageBox.Show("[" + dataCol.Name + "]已经是表达式列！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
						return;
					}
					O\u3002\u3000\u3002\u3000\u3000\u3000\u3000 o_u3002_u3000_u3002_u3000_u3000_u3000_u = new O\u3002\u3000\u3002\u3000\u3000\u3000\u3000();
					o_u3002_u3000_u3002_u3000_u3000_u3000_u.O__0.0_O00___0. = true;
					o_u3002_u3000_u3002_u3000_u3000_u3000_u.O__0.0_O00___0. = dataCol;
					o_u3002_u3000_u3002_u3000_u3000_u3000_u.OO__00O.oOO.().Text = "确定要将[" + dataCol.Name + "]转为表达式列吗？";
					o_u3002_u3000_u3002_u3000_u3000_u3000_u.ShowDialog();
				}
			}
		}

		// Token: 0x06005770 RID: 22384 RVA: 0x00227E60 File Offset: 0x00226060
		[o_00__("2494")]
		public static void ExpToData()
		{
			OO_00oOO.CurrentTable.DataTable.Name;
			if (OO_00oOO.CurrentTable.foxGrid.Col > 0)
			{
				DataCol dataCol = OO_00oOO.CurrentTable.DataTable.DataCols[OO_00oOO.CurrentTable.foxGrid.Cols[OO_00oOO.CurrentTable.foxGrid.Col].Name];
				if (Column.O__00Oo__.__.(dataCol))
				{
					if (!dataCol.IsTemporary)
					{
						MessageBox.Show("[" + dataCol.Name + "]已经是数据列！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
						return;
					}
					O\u3002\u3000\u3002\u3000\u3000\u3000\u3000 o_u3002_u3000_u3002_u3000_u3000_u3000_u = new O\u3002\u3000\u3002\u3000\u3000\u3000\u3000();
					o_u3002_u3000_u3002_u3000_u3000_u3000_u.Oo0oOOo._o0. = true;
					o_u3002_u3000_u3002_u3000_u3000_u3000_u.O__0.0_O00___0. = dataCol;
					o_u3002_u3000_u3002_u3000_u3000_u3000_u.OO__00O.oOO.().Text = "确定要将[" + dataCol.Name + "]转为数据列吗？";
					o_u3002_u3000_u3002_u3000_u3000_u3000_u.ShowDialog();
				}
			}
		}
	}
}
