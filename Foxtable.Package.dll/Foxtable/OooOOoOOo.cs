using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.OleDb;
using System.Diagnostics;
using System.IO;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Windows.Forms;
using ADODB;
using ADOX;
using C1.Win.C1FlexGrid;
using Foxtable.RibbonMenu;
using Foxtable.Syscmd;
using Foxtable.WinForm;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Microsoft.VisualBasic.FileIO;
using MSScriptControl;

namespace Foxtable
{
	// Token: 0x02000435 RID: 1077
	[StandardModule]
	internal sealed class OooOOoOOo
	{
		// Token: 0x060046F0 RID: 18160 RVA: 0x001CEE74 File Offset: 0x001CD074
		public static void <<EMPTY_NAME>>()
		{
			try
			{
				new ScriptControlClass();
			}
			catch (Exception ex)
			{
				new Process
				{
					File = O00O0_oo_.Ooo_Oo.O0ooO.() + "\\regscript.bat",
					WaitForClose = true
				}.Start();
				new ScriptControlClass();
			}
		}

		// Token: 0x060046F1 RID: 18161 RVA: 0x001CEED4 File Offset: 0x001CD0D4
		internal static bool <<EMPTY_NAME>>(string A_0)
		{
			bool result;
			if (O00O0_oo_.o0._OO.().Tables.Contains(A_0))
			{
				MessageBox.Show("已经存在同名表！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
				result = false;
			}
			else
			{
				result = O__OO0__O.O0O0.o_.(A_0);
			}
			return result;
		}

		// Token: 0x060046F2 RID: 18162 RVA: 0x001CEF14 File Offset: 0x001CD114
		internal static void <<EMPTY_NAME>>(DataTable A_0, bool A_1 = true)
		{
			if (A_0.ExtendedProperties.ContainsKey("DataAdapter"))
			{
				((OleDbDataAdapter)A_0.ExtendedProperties["DataAdapter"]).Update(A_0);
				if (Operators.CompareString(OO_00oOO.ProjectFile, O00O0_oo_.O00O0O_0.0_oo., true) == 0 && A_1 && Main.O0.oOO00. != null)
				{
					Main.O0.oOO00..o.0_OO0OO. = true;
					return;
				}
			}
			else if (A_0.ExtendedProperties.ContainsKey("WebUpdater"))
			{
				DataTable a_ = (DataTable)A_0.ExtendedProperties["WebUpdater"];
				DataRow[] array = A_0.Select("", "", DataViewRowState.ModifiedCurrent);
				if (array.Length > 0)
				{
					o0__O_O_.O0_0.0o__.(a_, array);
				}
				array = A_0.Select("", "", DataViewRowState.Added);
				if (array.Length > 0)
				{
					o0__O_O_.OOO_oo0oOO._O_.(a_, array);
				}
				array = A_0.Select("", "", DataViewRowState.Deleted);
				if (array.Length > 0)
				{
					o0__O_O_.Oo.o00.(a_, array);
				}
			}
		}

		// Token: 0x060046F3 RID: 18163 RVA: 0x001CF009 File Offset: 0x001CD209
		internal static void <<EMPTY_NAME>>(DataRow A_0)
		{
			((OleDbDataAdapter)A_0.Table.ExtendedProperties["DataAdapter"]).Update(new DataRow[]
			{
				A_0
			});
		}

		// Token: 0x060046F4 RID: 18164 RVA: 0x001CF035 File Offset: 0x001CD235
		internal static string <<EMPTY_NAME>>(string A_0)
		{
			return "Provider=Microsoft.Jet.OLEDB.4.0;Data Source=" + A_0 + ";Jet OLEDB:Database Password=" + O00O0_oo_.o0_0.0.;
		}

		// Token: 0x060046F5 RID: 18165 RVA: 0x001CF04C File Offset: 0x001CD24C
		internal static string <<EMPTY_NAME>>(string A_0)
		{
			return "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + A_0 + ";Jet OLEDB:Database Password=" + O00O0_oo_.o0_0.0.;
		}

		// Token: 0x060046F6 RID: 18166 RVA: 0x001CF064 File Offset: 0x001CD264
		internal static string <<EMPTY_NAME>>(string A_0)
		{
			string result;
			if (A_0.ToLower().EndsWith("accdb"))
			{
				result = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + A_0 + ";Jet OLEDB:Database Password=" + O00O0_oo_.o0_0.0.;
			}
			else
			{
				result = "Provider=Microsoft.Jet.OLEDB.4.0;Data Source=" + A_0 + ";Jet OLEDB:Database Password=" + O00O0_oo_.o0_0.0.;
			}
			return result;
		}

		// Token: 0x060046F7 RID: 18167 RVA: 0x001CF0B4 File Offset: 0x001CD2B4
		internal static bool <<EMPTY_NAME>>(OOoOO__0_O_0O A_0, DataTable A_1, string A_2, string A_3)
		{
			bool result;
			if (A_0.O0._OO_0.().o.Ooo0_.(A_2))
			{
				MessageBox.Show(A_2 + "已经存在！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
				result = false;
			}
			else
			{
				A_0.O0._OO_0.().oo0.o0o.(A_2);
				A_0.O0._OO_0.().o.o00o_.(A_2).oo0.o0o.(A_3);
				foreach (DataRow dataRow in A_1.Select("", "ID", DataViewRowState.CurrentRows))
				{
					if (!dataRow.IsNull("列名"))
					{
						string a_ = Conversions.ToString(dataRow["列名"]);
						ColumnDataTypeEnum columnDataTypeEnum = (ColumnDataTypeEnum)Conversions.ToInteger(dataRow["类型"]);
						int a_2;
						if (!dataRow.IsNull("长度"))
						{
							a_2 = Conversions.ToInteger(dataRow["长度"]);
						}
						A_0.O0._OO_0.().o.o00o_.(A_2).O0.00oOO0o.().oO_O0O.oO00_0.(a_, columnDataTypeEnum, int.MinValue);
						if (columnDataTypeEnum == ColumnDataTypeEnum.String)
						{
							A_0.O0._OO_0.().o.o00o_.(A_2).O0.00oOO0o.().O.oo0_0o__.(a_).oO_O0O.oO00_0.(a_2);
						}
						if (!dataRow.IsNull("标题"))
						{
							A_0.O0._OO_0.().o.o00o_.(A_2).O0.00oOO0o.().O.oo0_0o__.(a_).O.oO0o0O__oO.(Conversions.ToString(dataRow["标题"]));
						}
					}
				}
				result = true;
			}
			return result;
		}

		// Token: 0x060046F8 RID: 18168 RVA: 0x001CF214 File Offset: 0x001CD414
		internal static void <<EMPTY_NAME>>(O\u3000\u3000\u3000\u3002\u3000\u3002 A_0, ValidateInputTextEventArgs A_1)
		{
			if (Operators.CompareString(A_1.Value, "", true) == 0)
			{
				MessageBox.Show("请输入关联名称！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
				A_1.Cancel = true;
				return;
			}
			if (Operators.CompareString(A_1.Value, A_1.OriginalValue, true) != 0)
			{
				if (!O__OO0__O.O.__.(A_1.Value, "关联名称", 64, false))
				{
					A_1.Cancel = true;
				}
				if (O__OO0__O.Oo_.o_00oo.(O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.oO.00o00O.()].Columns["Name"], A_1.Value))
				{
					MessageBox.Show("已经存在同名关联，请输入其它名称！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
					A_1.Cancel = true;
				}
			}
		}

		// Token: 0x060046F9 RID: 18169 RVA: 0x001CF2CC File Offset: 0x001CD4CC
		internal static bool <<EMPTY_NAME>>(string A_0, DataTable A_1, DataTable A_2)
		{
			string text = "关联名称不能和现有列的列名相同！";
			try
			{
				IEnumerator enumerator = A_1.Columns.GetEnumerator();
				while (enumerator.MoveNext())
				{
					if (Operators.CompareString(((DataColumn)enumerator.Current).ColumnName, A_0, true) == 0)
					{
						MessageBox.Show(text, "提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
						return false;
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
			try
			{
				IEnumerator enumerator2 = A_2.Columns.GetEnumerator();
				while (enumerator2.MoveNext())
				{
					if (Operators.CompareString(((DataColumn)enumerator2.Current).ColumnName, A_0, true) == 0)
					{
						MessageBox.Show(text, "提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
						return false;
					}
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
			return true;
		}

		// Token: 0x060046FA RID: 18170 RVA: 0x001CF3B0 File Offset: 0x001CD5B0
		internal static bool <<EMPTY_NAME>>(string A_0, string A_1)
		{
			try
			{
				foreach (object obj in O00O0_oo_.o0._OO.().Relations)
				{
					DataRelation dataRelation = (DataRelation)obj;
					if ((dataRelation.ParentTable == O00O0_oo_.o0._OO.().Tables[A_0] || dataRelation.ChildTable == O00O0_oo_.o0._OO.().Tables[A_0]) && Operators.CompareString(dataRelation.RelationName, A_1, true) == 0)
					{
						MessageBox.Show("列名不能和关联名相同！", "提示", MessageBoxButtons.OK);
						return false;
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
			return true;
		}

		// Token: 0x060046FB RID: 18171 RVA: 0x001CF460 File Offset: 0x001CD660
		internal static void <<EMPTY_NAME>>(O\u3000\u3000\u3000\u3002\u3000\u3002 A_0, ValidateInputTextEventArgs A_1)
		{
			if (string.IsNullOrWhiteSpace(A_1.Value))
			{
				MessageBox.Show("请输入窗口名称！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
				A_1.Cancel = true;
				return;
			}
			if (Operators.CompareString(A_1.Value, A_1.OriginalValue, true) != 0)
			{
				OleDbCommand oleDbCommand = new OleDbCommand(string.Concat(new string[]
				{
					"select Count(*) From [",
					o0oO0O0_0__.oO_o_0oo_.O.(),
					"] Where ([Type] = ",
					Conversions.ToString(229),
					" Or [Type] = ",
					Conversions.ToString(233),
					") and [Name] = '",
					A_1.Value,
					"'"
				}), O00O0_oo_.O_._0o_Oo0.());
				O00O0_oo_.O_._0o_Oo0.().Open();
				if (Conversions.ToInteger(RuntimeHelpers.GetObjectValue(oleDbCommand.ExecuteScalar())) > 0)
				{
					MessageBox.Show("已经存在同名窗口，请输入其它名称！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
					A_1.Cancel = true;
				}
				O00O0_oo_.O_._0o_Oo0.().Close();
			}
		}

		// Token: 0x060046FC RID: 18172 RVA: 0x001CF558 File Offset: 0x001CD758
		internal static void <<EMPTY_NAME>>(O\u3000\u3000\u3000\u3002\u3000\u3002 A_0, ValidateInputTextEventArgs A_1)
		{
			if (string.IsNullOrWhiteSpace(A_1.Value))
			{
				MessageBox.Show("请输入函数名称！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
				A_1.Cancel = true;
				return;
			}
			checked
			{
				if (Operators.CompareString(A_1.Value, A_1.OriginalValue, true) != 0)
				{
					DataRow[] array = O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.o0oooO.Oo.()].Select("[Type] = " + Conversions.ToString(9));
					for (int i = 0; i < array.Length; i++)
					{
						string text = array[i]["Name"].ToString();
						if (text.StartsWith("![") && text.EndsWith("]!"))
						{
							text = text.Trim(new char[]
							{
								'!'
							}).TrimStart(new char[]
							{
								'['
							}).TrimEnd(new char[]
							{
								']'
							});
						}
						if (Operators.CompareString(text, A_1.Value, true) == 0)
						{
							MessageBox.Show("已经存在同名函数，请输入其它名称！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
							A_1.Cancel = true;
							return;
						}
					}
				}
			}
		}

		// Token: 0x060046FD RID: 18173 RVA: 0x001CF66C File Offset: 0x001CD86C
		internal static void <<EMPTY_NAME>>(O\u3000\u3000\u3000\u3002\u3000\u3002 A_0, ValidateInputTextEventArgs A_1)
		{
			if (string.IsNullOrWhiteSpace(A_1.Value))
			{
				MessageBox.Show("请输入目录名称！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
				A_1.Cancel = true;
				return;
			}
			if (Operators.CompareString(A_1.Value, A_1.OriginalValue, true) != 0)
			{
				foreach (DataRow dataRow in O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.o0oooO.Oo.()].Select("[Type] = " + Conversions.ToString(43)))
				{
					string left = dataRow["Name"].ToString();
					string right = "";
					if (A_1.parentNode != null)
					{
						right = A_1.parentNode.FullPath;
					}
					if (Operators.CompareString(left, A_1.Value, true) == 0 && Operators.CompareString(dataRow["Path"].ToString(), right, true) == 0)
					{
						MessageBox.Show("已经存在同名目录，请输入其它名称！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
						A_1.Cancel = true;
						return;
					}
				}
			}
		}

		// Token: 0x060046FE RID: 18174 RVA: 0x001CF764 File Offset: 0x001CD964
		internal static bool <<EMPTY_NAME>>(string A_0, string A_1, DataSet A_2 = null)
		{
			if (A_2 == null)
			{
				A_2 = O00O0_oo_.o0._OO.();
			}
			try
			{
				foreach (object obj in A_2.Relations)
				{
					DataRelation dataRelation = (DataRelation)obj;
					if (Operators.CompareString(dataRelation.ParentTable.TableName, A_0, true) == 0 && Operators.CompareString(dataRelation.ChildTable.TableName, A_1, true) == 0)
					{
						return true;
					}
					if (Operators.CompareString(dataRelation.ChildTable.TableName, A_0, true) == 0 && Operators.CompareString(dataRelation.ParentTable.TableName, A_1, true) == 0)
					{
						return true;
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
			return false;
		}

		// Token: 0x060046FF RID: 18175 RVA: 0x001CF820 File Offset: 0x001CDA20
		internal static bool <<EMPTY_NAME>>(string A_0, string A_1, DataRow A_2)
		{
			bool result;
			if (OooOOoOOo.o0oo.0O00_o.(A_2["ParentTable"].ToString(), A_2["ChildTable"].ToString(), null) && A_2.RowState == DataRowState.Detached)
			{
				result = true;
			}
			else
			{
				try
				{
					foreach (object obj in O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.oO.00o00O.()].Rows)
					{
						DataRow dataRow = (DataRow)obj;
						if (dataRow != A_2)
						{
							if (Operators.CompareString(dataRow["ParentTable"].ToString(), A_0, true) == 0 && Operators.CompareString(dataRow["ChildTable"].ToString(), A_1, true) == 0)
							{
								return true;
							}
							if (Operators.CompareString(dataRow["ParentTable"].ToString(), A_1, true) == 0 && Operators.CompareString(dataRow["ChildTable"].ToString(), A_0, true) == 0)
							{
								return true;
							}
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
				result = false;
			}
			return result;
		}

		// Token: 0x06004700 RID: 18176 RVA: 0x001CF938 File Offset: 0x001CDB38
		internal static void <<EMPTY_NAME>>(string A_0)
		{
			DataRelation dataRelation = O00O0_oo_.o0._OO.().Relations[A_0];
			DataTable parentTable = dataRelation.ParentTable;
			DataTable childTable = dataRelation.ChildTable;
			try
			{
				foreach (Foxtable.Table table in OO_00oOO.Tables)
				{
					if (table.DataTable.BaseTable == parentTable || table.DataTable.BaseTable == childTable)
					{
						table._frdTableLayout.O0oO_.o___0_o.();
					}
				}
			}
			finally
			{
				IEnumerator<Foxtable.Table> enumerator;
				if (enumerator != null)
				{
					enumerator.Dispose();
				}
			}
			string value = string.Concat(new string[]
			{
				".",
				dataRelation.ParentTable.TableName,
				".",
				dataRelation.ChildTable.TableName,
				"."
			});
			string value2 = string.Concat(new string[]
			{
				".",
				dataRelation.ChildTable.TableName,
				".",
				dataRelation.ParentTable.TableName,
				"."
			});
			for (int i = OO_00oOO.Tables.Count - 1; i >= 0; i += -1)
			{
				Foxtable.Table table2 = OO_00oOO.Tables[i];
				if (table2.View.O_.o_oOo_O.() != null)
				{
					string text = "." + table2.View.oo0O.oo_O0__O.() + ".";
					if (text.IndexOf(value) >= 0 || text.IndexOf(value2) >= 0)
					{
						bool a_ = OO_00oOO.SystemReady;
						OO_00oOO.SystemReady = false;
						table2.Filter = "";
						OO_00oOO.SystemReady = a_;
						O00O0_oo_.o.0_o0.().Remove(table2.View.oo0O.oo_O0__O.());
						OO_00oOO.Tables.o0Oo._0o.(table2.Name);
						oO0__0Oo0 oO0__0Oo = table2.foxGrid;
						int @fixed = oO0__0Oo.Cols.Fixed;
						int num = oO0__0Oo.Cols.Count - 1;
						for (int j = @fixed; j <= num; j++)
						{
							oO0__0Oo.Cols[j].Editor = null;
						}
						OOOoO__0_o0 ooooO__0_o = oO0__0Oo.o.OoO00OOo0O0o..View;
						table2.foxGrid = null;
						oO0__0Oo.o.OoO00OOo0O0o. = null;
						if (oO0__0Oo.FindForm() != null)
						{
							System.Windows.Forms.Control parent = oO0__0Oo.Parent;
							while (!(parent is O0_0_oO0))
							{
								parent = parent.Parent;
							}
							((O0_0_oO0)parent).O_Oo____.o__.(oO0__0Oo);
						}
						oO0__0Oo.SetDataBinding(null, null);
						ooooO__0_o.Dispose();
						oO0__0Oo.O0_o_0__o.0O.();
						oO0__0Oo.Dispose();
					}
				}
			}
			DataTable dataTable = O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.O.__o__oOo.()];
			for (int k = dataTable.Rows.Count - 1; k >= 0; k += -1)
			{
				string text2 = "." + dataTable.Rows[k]["Table"].ToString() + ".";
				if (text2.IndexOf(value2) >= 0 || text2.IndexOf(value2) > 0)
				{
					dataTable.Rows[k].Delete();
				}
			}
			OooOOoOOo.OoO_0_OoO_._.(O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.O.__o__oOo.()], true);
			O00O0_oo_.o0._OO.().Relations.Remove(A_0);
			List<Foxtable.Table> list = new List<Foxtable.Table>();
			try
			{
				foreach (Foxtable.Table table3 in OO_00oOO.Tables)
				{
					if (table3.foxGrid.FindForm() != null && table3.o.____O_.(false, false))
					{
						list.Add(table3);
					}
				}
			}
			finally
			{
				IEnumerator<Foxtable.Table> enumerator2;
				if (enumerator2 != null)
				{
					enumerator2.Dispose();
				}
			}
			try
			{
				foreach (Foxtable.Table table4 in OO_00oOO.Tables)
				{
					if (table4.DataTable.BaseTable == parentTable || table4.DataTable.BaseTable == childTable)
					{
						table4._frdTableLayout.ooO._O.();
					}
				}
			}
			finally
			{
				IEnumerator<Foxtable.Table> enumerator3;
				if (enumerator3 != null)
				{
					enumerator3.Dispose();
				}
			}
			try
			{
				foreach (Foxtable.Table table5 in list)
				{
					TableEventArgs tableEventArgs = new TableEventArgs(table5);
					O00O0_oo_.OOoo0_00.O0o_O.(table5.DataTable.O.O00_O., "AfterLoadTableSetting", new object[]
					{
						tableEventArgs
					}, true, table5.DataTable.Name, false);
				}
			}
			finally
			{
				List<Foxtable.Table>.Enumerator enumerator4;
				((IDisposable)enumerator4).Dispose();
			}
			Main.O0.oOO00..Refresh();
		}

		// Token: 0x06004701 RID: 18177 RVA: 0x001CFDC0 File Offset: 0x001CDFC0
		internal static void <<EMPTY_NAME>>(string A_0, bool A_1, bool A_2 = true)
		{
			List<OOOoO__0_o0> list = new List<OOOoO__0_o0>();
			List<OOOoO__0_o0> list2 = new List<OOOoO__0_o0>();
			if (O00O0_oo_.o0._OO.().Relations.Contains(A_0))
			{
				Oo0_0_OOO oo0_0_OOO = (Oo0_0_OOO)O00O0_oo_.o0._OO.().Relations[A_0];
				if (oo0_0_OOO.O0o___0O.O.() != RelationPathEnum.None)
				{
					if (oo0_0_OOO.ParentTable == oo0_0_OOO.ChildTable)
					{
						list.Add(OO_00oOO.Tables[oo0_0_OOO.ParentTable.TableName].View);
					}
					else
					{
						try
						{
							foreach (OOOoO__0_o0 ooooO__0_o in O00O0_oo_.o.0_o0.().Values)
							{
								if ((ooooO__0_o.O_.o_oOo_O.() == null || ooooO__0_o.O_.o_oOo_O.().ParentTable != ooooO__0_o.O_.o_oOo_O.().ChildTable) && !ooooO__0_o.O_O_OoO.0O.())
								{
									if (ooooO__0_o.oo_Oo_Oo._oo.() == oo0_0_OOO.ParentTable)
									{
										list.Add(ooooO__0_o);
									}
									else if (ooooO__0_o.oo_Oo_Oo._oo.() == oo0_0_OOO.ChildTable && oo0_0_OOO.O0o___0O.O.() == RelationPathEnum.Both)
									{
										list2.Add(ooooO__0_o);
									}
								}
							}
						}
						finally
						{
							Dictionary<string, OOOoO__0_o0>.ValueCollection.Enumerator enumerator;
							((IDisposable)enumerator).Dispose();
						}
					}
					try
					{
						foreach (OOOoO__0_o0 ooooO__0_o2 in list)
						{
							if (ooooO__0_o2.OO__oO.Oo0Oo_.())
							{
								OooOOo.O0Ooo_.0O_oo0.(O00O0_oo_.o.0_o0.(), ooooO__0_o2, O00O0_oo_.o0._OO.(), oo0_0_OOO, false);
							}
							else
							{
								OooOOo.O0Ooo_.0O_oo0.(O00O0_oo_.o.0_o0.(), ooooO__0_o2, O00O0_oo_.o0._OO.(), oo0_0_OOO, true);
							}
						}
					}
					finally
					{
						List<OOOoO__0_o0>.Enumerator enumerator2;
						((IDisposable)enumerator2).Dispose();
					}
					try
					{
						foreach (OOOoO__0_o0 ooooO__0_o3 in list2)
						{
							if (ooooO__0_o3.OO__oO.Oo0Oo_.())
							{
								OooOOo.Oo00o_.0.(O00O0_oo_.o.0_o0.(), ooooO__0_o3, O00O0_oo_.o0._OO.(), oo0_0_OOO, false);
							}
							else
							{
								OooOOo.Oo00o_.0.(O00O0_oo_.o.0_o0.(), ooooO__0_o3, O00O0_oo_.o0._OO.(), oo0_0_OOO, true);
							}
						}
					}
					finally
					{
						List<OOOoO__0_o0>.Enumerator enumerator3;
						((IDisposable)enumerator3).Dispose();
					}
				}
				if (A_2)
				{
					List<Foxtable.Table> list3 = new List<Foxtable.Table>();
					try
					{
						foreach (Foxtable.Table table in OO_00oOO.Tables)
						{
							if (table.foxGrid.FindForm() != null && table.o.____O_.(false, false))
							{
								list3.Add(table);
							}
						}
					}
					finally
					{
						IEnumerator<Foxtable.Table> enumerator4;
						if (enumerator4 != null)
						{
							enumerator4.Dispose();
						}
					}
					OO_00oOO.Tables.o0Oo._0o.();
					Main.O0.oOO00..o0_O._oO00_0O.(oo0_0_OOO, A_1);
					OO_00oOO.Tables[oo0_0_OOO.ParentTable.TableName].View.o_._OO0_o__.();
					OO_00oOO.Tables[oo0_0_OOO.ChildTable.TableName].View.o_._OO0_o__.();
					try
					{
						foreach (Foxtable.Table table2 in list3)
						{
							TableEventArgs tableEventArgs = new TableEventArgs(table2);
							O00O0_oo_.OOoo0_00.O0o_O.(table2.DataTable.O.O00_O., "AfterLoadTableSetting", new object[]
							{
								tableEventArgs
							}, true, table2.DataTable.Name, false);
						}
					}
					finally
					{
						List<Foxtable.Table>.Enumerator enumerator5;
						((IDisposable)enumerator5).Dispose();
					}
				}
			}
		}

		// Token: 0x06004702 RID: 18178 RVA: 0x001D00F0 File Offset: 0x001CE2F0
		internal static MultiColumnDictionary <<EMPTY_NAME>>(string A_0, string A_1, string A_2, string A_3, string A_4, string A_5)
		{
			int num;
			MultiColumnDictionary result;
			int num5;
			object obj2;
			try
			{
				IL_00:
				ProjectData.ClearProjectError();
				num = 1;
				IL_07:
				int num2 = 2;
				if (!O00O0_oo_.o0._OO.().Tables.Contains(A_0))
				{
					goto IL_204;
				}
				IL_1E:
				num2 = 3;
				if (!O00O0_oo_.o0._OO.().Tables[A_0].Columns.Contains(A_2))
				{
					goto IL_204;
				}
				IL_40:
				num2 = 4;
				if (!O00O0_oo_.o0._OO.().Tables[A_0].Columns.Contains(A_3))
				{
					goto IL_204;
				}
				IL_62:
				num2 = 5;
				DataView dataView = new DataView(O00O0_oo_.o0._OO.().Tables[A_0]);
				IL_7B:
				num2 = 6;
				if (Operators.CompareString(A_4, "", true) <= 0)
				{
					goto IL_A5;
				}
				IL_8D:
				num2 = 7;
				A_4 = A_4 + " And " + A_2 + " Is Not Null";
				goto IL_B5;
				IL_A5:
				num2 = 9;
				A_4 = A_2 + " Is Not Null";
				IL_B5:
				num2 = 10;
				dataView.RowFilter = A_4;
				IL_C1:
				num2 = 11;
				dataView.Sort = A_5;
				IL_CD:
				num2 = 12;
				if (Operators.CompareString(A_1, "", true) <= 0)
				{
					goto IL_163;
				}
				IL_E2:
				num2 = 13;
				List<string> list = new List<string>();
				IL_EC:
				num2 = 14;
				list.AddRange(A_1.Split(new char[]
				{
					','
				}));
				IL_107:
				num2 = 15;
				int num3 = list.Count - 1;
				for (int i = 0; i <= num3; i++)
				{
					IL_11A:
					num2 = 16;
					list[i] = list[i].Trim();
					IL_134:
					num2 = 17;
				}
				IL_143:
				num2 = 18;
				result = new MultiColumnDictionary(dataView, A_2, list.ToArray(), list.IndexOf(A_3));
				goto IL_209;
				IL_163:
				num2 = 20;
				List<string> list2 = new List<string>();
				IL_16D:
				num2 = 21;
				IEnumerator enumerator = O00O0_oo_.o0._OO.().Tables[A_0].Columns.GetEnumerator();
				while (enumerator.MoveNext())
				{
					object obj = enumerator.Current;
					DataColumn dataColumn = (DataColumn)obj;
					IL_19C:
					num2 = 22;
					if (!O__OO0__O.oO0.o0O..Contains(dataColumn.ColumnName))
					{
						IL_1B2:
						num2 = 23;
						list2.Add(dataColumn.ColumnName);
					}
					IL_1C3:
					num2 = 24;
				}
				IL_1CF:
				num2 = 25;
				if (enumerator is IDisposable)
				{
					(enumerator as IDisposable).Dispose();
				}
				IL_1E7:
				num2 = 26;
				result = new MultiColumnDictionary(dataView, A_2, list2.ToArray(), list2.IndexOf(A_3));
				goto IL_209;
				IL_204:
				num2 = 27;
				result = null;
				IL_209:
				goto IL_2CB;
				IL_20E:
				int num4 = num5 + 1;
				num5 = 0;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num4);
				IL_28C:
				goto IL_2C0;
				IL_28E:
				num5 = num2;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num);
				IL_29E:;
			}
			catch when (endfilter(obj2 is Exception & num != 0 & num5 == 0))
			{
				Exception ex = (Exception)obj3;
				goto IL_28E;
			}
			IL_2C0:
			throw ProjectData.CreateProjectError(-2146828237);
			IL_2CB:
			if (num5 != 0)
			{
				ProjectData.ClearProjectError();
			}
			return result;
		}

		// Token: 0x06004703 RID: 18179 RVA: 0x001D03F0 File Offset: 0x001CE5F0
		internal static void <<EMPTY_NAME>>(DataTable A_0)
		{
			string text = "一二三四五六七八九十";
			int num = 0;
			do
			{
				DataRow dataRow = A_0.NewRow();
				dataRow["列名"] = "第" + Conversions.ToString(text[num]) + "列";
				dataRow["类型"] = ColumnDataTypeEnum.String;
				dataRow["标题"] = "";
				dataRow["长度"] = "16";
				A_0.Rows.Add(dataRow);
				num++;
			}
			while (num <= 9);
		}

		// Token: 0x06004704 RID: 18180 RVA: 0x001D047C File Offset: 0x001CE67C
		internal static void <<EMPTY_NAME>>(DataRow A_0)
		{
			if (A_0.HasVersion(DataRowVersion.Original) && A_0.Table.DataSet != null)
			{
				try
				{
					foreach (object obj in A_0.Table.Columns)
					{
						DataColumn dataColumn = (DataColumn)obj;
						if ((!O__OO0__O.oO0.o0O..Contains(dataColumn.ColumnName) || Operators.CompareString(dataColumn.ColumnName, "_SortKey", true) == 0 || (Operators.CompareString(dataColumn.ColumnName, "_Locked", true) == 0 && OO_00oOO.DataTables[A_0.Table.TableName].oOoOO.oO0O.)) && string.Compare(A_0[dataColumn, DataRowVersion.Current].ToString(), A_0[dataColumn, DataRowVersion.Original].ToString(), StringComparison.Ordinal) != 0)
						{
							return;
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
				A_0.AcceptChanges();
			}
		}

		// Token: 0x06004705 RID: 18181 RVA: 0x001D0584 File Offset: 0x001CE784
		internal static bool <<EMPTY_NAME>>(C1FlexGrid A_0, string A_1)
		{
			string text = "_Identify";
			List<string> list = new List<string>();
			string text2 = "";
			bool result;
			if (A_0.Cols.Count - A_0.Cols.Fixed > 253)
			{
				MessageBox.Show("列数超过253,无法导入！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
				result = false;
			}
			else if (A_0.Cols.Fixed == A_0.Cols.Count)
			{
				MessageBox.Show("没有数据可导入！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
				result = false;
			}
			else
			{
				o\u3000\u3002\u3002\u3002\u3000\u3000\u3000\u3000\u3002\u3002\u3000\u3002 o_u3000_u3002_u3002_u3002_u3000_u3000_u3000_u3000_u3002_u3002_u3000_u = new o\u3000\u3002\u3002\u3002\u3000\u3000\u3000\u3000\u3002\u3002\u3000\u3002(A_1, "");
				o_u3000_u3002_u3002_u3002_u3000_u3000_u3000_u3000_u3002_u3002_u3000_u.oo0OO000OO._.(true);
				if (o_u3000_u3002_u3002_u3002_u3000_u3000_u3000_u3000_u3002_u3002_u3000_u.ShowDialog() == DialogResult.OK)
				{
					string text3 = o_u3000_u3002_u3002_u3002_u3000_u3000_u3000_u3000_u3002_u3002_u3000_u.o__O_.0.();
					string text4 = o_u3000_u3002_u3002_u3002_u3000_u3000_u3000_u3000_u3002_u3002_u3000_u.OOO_.o.();
					Foxtable.RibbonMenu.StatusBar.Message1 = "导入进程:";
					Foxtable.RibbonMenu.StatusBar.ProgressBar.Visible = true;
					Foxtable.RibbonMenu.StatusBar.ProgressBar.Value = 0;
					Foxtable.RibbonMenu.StatusBar.Message2 = "0%";
					Application.DoEvents();
					OOoOO__0_O_0O oooOO__0_O_0O = new OOoOO__0_O_0O(O00O0_oo_.O_._0o_Oo0.(), false, true);
					try
					{
						oooOO__0_O_0O.O0._OO_0.().Open("", "", "", -1);
						oooOO__0_O_0O.O0._OO_0.().ActiveConnection = oooOO__0_O_0O.O0._OO_0.();
						ADOX.Table table = new TableClass();
						Index index = new IndexClass();
						table.Name = "~TMPCLP" + text3;
						table.Columns.Append("_Identify", ADOX.DataTypeEnum.adInteger, 0);
						table.Columns.Append("_Locked", ADOX.DataTypeEnum.adBoolean, 0);
						index.Name = "PrimaryKey";
						index.Columns.Append("_Identify", ADOX.DataTypeEnum.adVarWChar, 0);
						index.PrimaryKey = true;
						index.Unique = true;
						table.Indexes.Append(index, RuntimeHelpers.GetObjectValue(Missing.Value));
						int @fixed = A_0.Cols.Fixed;
						int num = A_0.Cols.Count - 1;
						for (int i = @fixed; i <= num; i++)
						{
							string item = A_0[0, i].ToString();
							int num2 = 16;
							if (!O__OO0__O.oO0.o0O..Contains(item))
							{
								int fixed2 = A_0.Rows.Fixed;
								int num3 = A_0.Rows.Count - 1;
								for (int j = fixed2; j <= num3; j++)
								{
									if (A_0[j, i] != null)
									{
										num2 = Math.Max(num2, A_0[j, i].ToString().Length);
									}
								}
								if (num2 <= 255)
								{
									table.Columns.Append(A_0[0, i].ToString(), ADOX.DataTypeEnum.adVarWChar, num2);
								}
								else
								{
									table.Columns.Append(A_0[0, i].ToString(), ADOX.DataTypeEnum.adLongVarWChar, 0);
								}
								table.Columns[A_0[0, i].ToString()].Attributes = ColumnAttributesEnum.adColNullable;
								text += ",";
								text = text + "[" + A_0[0, i].ToString() + "]";
								list.Add(A_0[0, i].ToString());
							}
						}
						text = "(" + text + ")";
						oooOO__0_O_0O.O0._OO_0.().Tables.Append(table);
						Foxtable.RibbonMenu.StatusBar.ProgressBar.Value = 5;
						Foxtable.RibbonMenu.StatusBar.Message2 = "50%";
						Application.DoEvents();
						int fixed3 = A_0.Rows.Fixed;
						int num4 = A_0.Rows.Count - 1;
						object objectValue;
						for (int k = fixed3; k <= num4; k++)
						{
							text2 = (k - A_0.Rows.Fixed + 1).ToString();
							try
							{
								foreach (string colName in list)
								{
									text2 += ",";
									if (A_0[k, colName] == null || A_0[k, colName] == DBNull.Value)
									{
										text2 += "Null";
									}
									else
									{
										text2 = text2 + "'" + A_0[k, colName].ToString() + "'";
									}
								}
							}
							finally
							{
								List<string>.Enumerator enumerator;
								((IDisposable)enumerator).Dispose();
							}
							if (k % 100 == 0)
							{
								Foxtable.RibbonMenu.StatusBar.ProgressBar.Value = (int)Math.Round((double)(k - A_0.Rows.Fixed) / (double)(A_0.Rows.Count - A_0.Rows.Fixed) / 2.0 * 100.0) + 50;
								Foxtable.RibbonMenu.StatusBar.Message2 = Foxtable.RibbonMenu.StatusBar.ProgressBar.Value.ToString() + "%";
								Application.DoEvents();
							}
							_Connection connection = oooOO__0_O_0O.O0._OO_0.();
							string commandText = string.Concat(new string[]
							{
								"Insert into [~TMPCLP",
								text3,
								"] ",
								text,
								" values (",
								text2,
								")"
							});
							objectValue = RuntimeHelpers.GetObjectValue(Missing.Value);
							connection.Execute(commandText, out objectValue, -1);
						}
						_Connection connection2 = oooOO__0_O_0O.O0._OO_0.();
						string commandText2 = string.Concat(new string[]
						{
							"Delete * From [",
							o0oO0O0_0__.Oo_.O.(),
							"] Where [Table]  = '",
							table.Name,
							"'"
						});
						objectValue = RuntimeHelpers.GetObjectValue(Missing.Value);
						connection2.Execute(commandText2, out objectValue, -1);
						_Connection connection3 = oooOO__0_O_0O.O0._OO_0.();
						string commandText3 = string.Concat(new string[]
						{
							"Insert into [",
							o0oO0O0_0__.Oo_.O.(),
							"] ([Table],[Identify]) values ('",
							table.Name,
							"',",
							Conversions.ToString(A_0.Rows.Count - A_0.Rows.Fixed + 1),
							")"
						});
						objectValue = RuntimeHelpers.GetObjectValue(Missing.Value);
						connection3.Execute(commandText3, out objectValue, -1);
					}
					catch (Exception a_)
					{
						O0_0_O__.o0OOo__._o.(a_, "");
					}
					finally
					{
						if (oooOO__0_O_0O.O0._OO_0.().State == 1)
						{
							oooOO__0_O_0O.O0._OO_0.().Close();
						}
						oooOO__0_O_0O.O_.0O0ooo_o.();
					}
					if (oooOO__0_O_0O.O0._OO_0.().o.Ooo0_.(text3))
					{
						O00O0_oo_.O_._0o_Oo0.().Open();
						OooOOo.o_o_.O_.(O00O0_oo_.O_._0o_Oo0.(), OO_00oOO.DataTables, O00O0_oo_.o0._OO.(), "~TMPCLP" + text3, true, OO_00oOO.User, O00O0_oo_.O___.O_0OoO., O00O0_oo_.O_._0o_Oo0.(), false);
						OO_00oOO.DataTables[text3].Caption = text4;
						OO_00oOO.DataTables[text3].Oo0O._.();
						O00O0_oo_.O_._0o_Oo0.().Close();
						OO_00oOO.Tables.o0Oo._0o.(O00O0_oo_.o.0_o0.()[text3]);
						Main.O0.oOO00..O.0o_Oo0__.(text3, true, false);
						Main.O0.oOO00..oO00_.O.().SelectedIndex = Main.O0.oOO00..oO00_.O.().TabPages.Count - 1;
						MessageBox.Show("导入成功，新表中每一列的数据类型均默认为字符型，请重新设置为正确的类型。", "提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
						if (Operators.CompareString(text4, "", true) > 0)
						{
							OO_00oOO.DataTables[text3].o0O_oO0._.(false);
						}
						O00O0_oo_.O__o00o0.Ooo..o0.O_Ooo_O_.(true, false);
					}
					Foxtable.RibbonMenu.StatusBar.Message1 = "";
					Foxtable.RibbonMenu.StatusBar.ProgressBar.Visible = false;
					Foxtable.RibbonMenu.StatusBar.Message2 = "";
					result = true;
				}
				else
				{
					result = false;
				}
			}
			return result;
		}

		// Token: 0x06004706 RID: 18182 RVA: 0x001D0CD8 File Offset: 0x001CEED8
		internal static bool <<EMPTY_NAME>>(C1FlexGrid A_0, string A_1, TableMergeTypeEnum A_2)
		{
			DataTable dataTable = OO_00oOO.MainTable.DataTable.BaseTable;
			bool flag = true;
			checked
			{
				if (OO_00oOO.MainTable.DataTable.frd_IsInnerTable)
				{
					if (!A_0.Cols.Contains("_Identify"))
					{
						flag = false;
					}
				}
				else
				{
					DataColumn[] primaryKey = dataTable.PrimaryKey;
					int i = 0;
					while (i < primaryKey.Length)
					{
						DataColumn dataColumn = primaryKey[i];
						if (!A_0.Cols.Contains(dataColumn.ColumnName))
						{
							flag = false;
							if (dataTable.PrimaryKey.Length != 1 || !dataTable.PrimaryKey[0].AutoIncrement)
							{
								MessageBox.Show("对于非兼容外部表，如果主键列不是自动增量型，则所有主键列必须在要合并的表中，有同名、同类型的对应列，否则无法合并。", "提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
								return false;
							}
							break;
						}
						else
						{
							i++;
						}
					}
				}
				Foxtable.RibbonMenu.StatusBar.Message1 = "正在合并...";
				Application.DoEvents();
			}
			try
			{
				OO_00oOO.MainTable.StopRedraw();
				Application.DoEvents();
				int @fixed = A_0.Rows.Fixed;
				int num = A_0.Rows.Count - 1;
				for (int j = @fixed; j <= num; j++)
				{
					DataRow dataRow = null;
					if (flag & A_2 != TableMergeTypeEnum.IgnorePrimaryKey)
					{
						object[] array = new object[dataTable.PrimaryKey.Length - 1 + 1];
						int num2 = dataTable.PrimaryKey.Length - 1;
						for (int k = 0; k <= num2; k++)
						{
							array[k] = RuntimeHelpers.GetObjectValue(A_0[j, dataTable.PrimaryKey[k].ColumnName]);
						}
						dataRow = dataTable.Rows.Find(array);
					}
					if (A_2 == TableMergeTypeEnum.UpdateExistRow || dataRow == null)
					{
						if (dataRow == null)
						{
							dataRow = dataTable.NewRow();
						}
						try
						{
							foreach (object obj in dataTable.Columns)
							{
								DataColumn dataColumn2 = (DataColumn)obj;
								if (A_0.Cols.Contains(dataColumn2.ColumnName) && A_0[j, dataColumn2.ColumnName] != null)
								{
									dataRow[dataColumn2] = RuntimeHelpers.GetObjectValue(A_0[j, dataColumn2.ColumnName]);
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
						if (dataRow.RowState == DataRowState.Detached)
						{
							dataTable.Rows.Add(dataRow);
						}
						int num3;
						num3++;
						if (num3 % 100 == 0)
						{
							Foxtable.RibbonMenu.StatusBar.Message1 = "正在合并，已经合并" + Conversions.ToString(num3) + "条记录";
							Application.DoEvents();
						}
					}
				}
			}
			catch (Exception a_)
			{
				O0_0_O__.o0OOo__._o.(a_, "");
				return false;
			}
			finally
			{
				OO_00oOO.MainTable.ResumeRedraw();
				Foxtable.RibbonMenu.StatusBar.Message1 = "";
			}
			return true;
		}

		// Token: 0x06004707 RID: 18183 RVA: 0x001D0FA0 File Offset: 0x001CF1A0
		internal static Type <<EMPTY_NAME>>(ColumnDataTypeEnum A_0)
		{
			if (A_0 <= ColumnDataTypeEnum.Byte)
			{
				switch (A_0)
				{
				case ColumnDataTypeEnum.Short:
					return typeof(short);
				case ColumnDataTypeEnum.Integer:
					return typeof(int);
				case ColumnDataTypeEnum.Single:
					return typeof(float);
				case ColumnDataTypeEnum.Double:
					return typeof(double);
				case (ColumnDataTypeEnum)6:
				case (ColumnDataTypeEnum)8:
				case (ColumnDataTypeEnum)9:
				case (ColumnDataTypeEnum)10:
					break;
				case ColumnDataTypeEnum.DateTime:
					return typeof(DateTime);
				case ColumnDataTypeEnum.Boolean:
					return typeof(bool);
				default:
					if (A_0 == ColumnDataTypeEnum.Byte)
					{
						return typeof(byte);
					}
					break;
				}
			}
			else
			{
				if (A_0 == ColumnDataTypeEnum.Long)
				{
					return typeof(long);
				}
				if (A_0 == ColumnDataTypeEnum.Decimal)
				{
					return typeof(decimal);
				}
				if (A_0 - ColumnDataTypeEnum.String <= 1)
				{
					return typeof(string);
				}
			}
			return typeof(object);
		}

		// Token: 0x06004708 RID: 18184 RVA: 0x001D109C File Offset: 0x001CF29C
		internal static ColumnDataTypeEnum <<EMPTY_NAME>>(Type A_0, DataCol A_1)
		{
			ColumnDataTypeEnum result;
			if (A_0 == typeof(bool))
			{
				result = ColumnDataTypeEnum.Boolean;
			}
			else if (A_0 == typeof(byte))
			{
				result = ColumnDataTypeEnum.Byte;
			}
			else if (A_0 == typeof(DateTime))
			{
				result = ColumnDataTypeEnum.DateTime;
			}
			else if (A_0 == typeof(decimal))
			{
				result = ColumnDataTypeEnum.Decimal;
			}
			else if (A_0 == typeof(double))
			{
				result = ColumnDataTypeEnum.Double;
			}
			else if (A_0 == typeof(int))
			{
				result = ColumnDataTypeEnum.Integer;
			}
			else if (A_0 == typeof(long))
			{
				result = ColumnDataTypeEnum.Long;
			}
			else if (A_0 == typeof(short))
			{
				result = ColumnDataTypeEnum.Short;
			}
			else if (A_0 == typeof(float))
			{
				result = ColumnDataTypeEnum.Single;
			}
			else if (A_0 == typeof(string))
			{
				if (A_1.BaseColumn.MaxLength >= 1 && A_1.BaseColumn.MaxLength <= 255)
				{
					result = ColumnDataTypeEnum.String;
				}
				else
				{
					result = ColumnDataTypeEnum.Text;
				}
			}
			return result;
		}

		// Token: 0x06004709 RID: 18185 RVA: 0x001D1194 File Offset: 0x001CF394
		internal static ADOXType <<EMPTY_NAME>>(Type A_0, DataCol A_1)
		{
			ADOXType result;
			if (A_0 == typeof(bool))
			{
				result = ADOXType.Boolean;
			}
			else if (A_0 == typeof(byte))
			{
				result = ADOXType.Byte;
			}
			else if (A_0 == typeof(DateTime))
			{
				result = ADOXType.DateTime;
			}
			else if (A_0 == typeof(decimal))
			{
				result = ADOXType.Decimal;
			}
			else if (A_0 == typeof(double))
			{
				result = ADOXType.Double;
			}
			else if (A_0 == typeof(int))
			{
				result = ADOXType.Integer;
			}
			else if (A_0 == typeof(long))
			{
				result = ADOXType.Long;
			}
			else if (A_0 == typeof(short))
			{
				result = ADOXType.Short;
			}
			else if (A_0 == typeof(float))
			{
				result = ADOXType.Single;
			}
			else if (A_0 == typeof(string))
			{
				if (A_1.BaseColumn.MaxLength >= 1 && A_1.BaseColumn.MaxLength <= 255)
				{
					result = ADOXType.String;
				}
				else
				{
					result = ADOXType.Text;
				}
			}
			return result;
		}

		// Token: 0x0600470A RID: 18186 RVA: 0x001D127C File Offset: 0x001CF47C
		internal static bool <<EMPTY_NAME>>()
		{
			bool result;
			int num3;
			int num5;
			object obj;
			try
			{
				IL_00:
				int num = 1;
				if (!O00O0_oo_.Oo.__O.)
				{
					goto IL_27;
				}
				IL_09:
				num = 2;
				MessageBox.Show("正在加载数据的过程中，暂不能关闭项目!", "提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
				IL_1E:
				num = 3;
				result = false;
				goto IL_7C0;
				IL_27:
				num = 4;
				if (OO_00oOO.CurrentTable == null)
				{
					goto IL_C8;
				}
				IL_33:
				num = 5;
				if (OO_00oOO.CurrentTable.foxGrid.Editor == null)
				{
					goto IL_74;
				}
				IL_46:
				num = 6;
				OO_00oOO.CurrentTable.foxGrid.FinishEditing();
				IL_58:
				num = 7;
				if (OO_00oOO.CurrentTable.foxGrid.Editor == null)
				{
					goto IL_74;
				}
				IL_6B:
				num = 8;
				result = false;
				goto IL_7C0;
				IL_74:
				num = 9;
				if (OO_00oOO.CurrentTable.o0OO0_O.oo. == null)
				{
					goto IL_C8;
				}
				IL_83:
				num = 10;
				if (OO_00oOO.CurrentTable.o0OO0_O.oo..Editor == null)
				{
					goto IL_C8;
				}
				IL_97:
				num = 11;
				OO_00oOO.CurrentTable.o0OO0_O.oo..FinishEditing();
				IL_AA:
				num = 12;
				if (OO_00oOO.CurrentTable.o0OO0_O.oo..Editor == null)
				{
					goto IL_C8;
				}
				IL_BE:
				num = 13;
				result = false;
				goto IL_7C0;
				IL_C8:
				num = 14;
				bool flag;
				switch (O00O0_oo_.O__o00o0.Ooo..BackPeriod)
				{
				case PeriodEnum.天:
					IL_F9:
					num = 16;
					if (DateTime.Compare(DateTime.Today.AddDays(-1.0), O00O0_oo_.O__o00o0.Ooo..LastBackUpdate) < 0)
					{
						break;
					}
					IL_128:
					num = 17;
					flag = true;
					break;
				case PeriodEnum.周:
					IL_165:
					num = 22;
					if (DateTime.Compare(DateTime.Today.AddDays(-7.0), O00O0_oo_.O__o00o0.Ooo..LastBackUpdate) < 0)
					{
						break;
					}
					IL_191:
					num = 23;
					flag = true;
					break;
				case PeriodEnum.月:
					IL_133:
					num = 19;
					if (DateTime.Compare(DateTime.Today.AddMonths(-1), O00O0_oo_.O__o00o0.Ooo..LastBackUpdate) < 0)
					{
						break;
					}
					IL_15A:
					num = 20;
					flag = true;
					break;
				case PeriodEnum.季:
					IL_199:
					num = 25;
					if (DateTime.Compare(DateTime.Today.AddMonths(-3), O00O0_oo_.O__o00o0.Ooo..LastBackUpdate) < 0)
					{
						break;
					}
					IL_1BE:
					num = 26;
					flag = true;
					break;
				case PeriodEnum.年:
					IL_1C6:
					num = 28;
					if (DateTime.Compare(DateTime.Today.AddYears(-1), O00O0_oo_.O__o00o0.Ooo..LastBackUpdate) < 0)
					{
						break;
					}
					IL_1EA:
					num = 29;
					flag = true;
					break;
				}
				IL_1F0:
				num = 31;
				if (!flag)
				{
					goto IL_205;
				}
				IL_1F7:
				num = 32;
				Project.Backup("", true);
				IL_205:
				num = 33;
				BeforeCloseProjectEventArgs beforeCloseProjectEventArgs = new BeforeCloseProjectEventArgs();
				IL_20F:
				num = 34;
				O00O0_oo_.OOoo0_00.O0o_O.(O00O0_oo_.O___.O_0OoO., "BeforeCloseProject", new object[]
				{
					beforeCloseProjectEventArgs
				}, false, "项目", false);
				IL_234:
				num = 35;
				if (!beforeCloseProjectEventArgs.Cancel)
				{
					goto IL_24A;
				}
				IL_240:
				num = 36;
				result = false;
				goto IL_7C0;
				IL_24A:
				num = 37;
				if (!OO_00oOO.FileSys.DirectoryExists(OO_00oOO.ProjectPath + "Bin\\TempFiles"))
				{
					goto IL_2BF;
				}
				IL_268:
				num = 38;
				IEnumerator<string> enumerator = OO_00oOO.FileSys.GetFiles(OO_00oOO.ProjectPath + "Bin\\TempFiles").GetEnumerator();
				while (enumerator.MoveNext())
				{
					string file = enumerator.Current;
					IL_296:
					num = 39;
					OO_00oOO.FileSys.DeleteFile(file);
					IL_2A5:
					num = 40;
				}
				IL_2B1:
				num = 41;
				if (enumerator != null)
				{
					enumerator.Dispose();
				}
				IL_2BF:
				num = 42;
				if (!OO_00oOO.FileSys.DirectoryExists(O00O0_oo_.Ooo_Oo.O0ooO.() + "Bin\\TempFiles"))
				{
					goto IL_334;
				}
				IL_2DD:
				num = 43;
				IEnumerator<string> enumerator2 = OO_00oOO.FileSys.GetFiles(O00O0_oo_.Ooo_Oo.O0ooO.() + "Bin\\TempFiles").GetEnumerator();
				while (enumerator2.MoveNext())
				{
					string file2 = enumerator2.Current;
					IL_30B:
					num = 44;
					OO_00oOO.FileSys.DeleteFile(file2);
					IL_31A:
					num = 45;
				}
				IL_326:
				num = 46;
				if (enumerator2 != null)
				{
					enumerator2.Dispose();
				}
				IL_334:
				num = 47;
				if (!OO_00oOO.FileSys.DirectoryExists(OO_00oOO.ProjectPath + "HttpTempFiles\\"))
				{
					goto IL_3A9;
				}
				IL_352:
				num = 48;
				IEnumerator<string> enumerator3 = OO_00oOO.FileSys.GetFiles(OO_00oOO.ProjectPath + "HttpTempFiles\\").GetEnumerator();
				while (enumerator3.MoveNext())
				{
					string file3 = enumerator3.Current;
					IL_380:
					num = 49;
					OO_00oOO.FileSys.DeleteFile(file3);
					IL_38F:
					num = 50;
				}
				IL_39B:
				num = 51;
				if (enumerator3 != null)
				{
					enumerator3.Dispose();
				}
				IL_3A9:
				num = 52;
				Dictionary<string, IMServer>.ValueCollection.Enumerator enumerator4 = OO_00oOO.IMServers.Values.GetEnumerator();
				while (enumerator4.MoveNext())
				{
					IMServer imserver = enumerator4.Current;
					IL_3C8:
					num = 53;
					if (!imserver.o0.o0_O.)
					{
						IL_3D4:
						num = 54;
						imserver.Stop();
					}
					IL_3DE:
					num = 55;
				}
				IL_3EA:
				num = 56;
				((IDisposable)enumerator4).Dispose();
				IL_3FA:
				num = 57;
				OO_00oOO.IMServers.Clear();
				IL_407:
				num = 58;
				Dictionary<string, IMClient>.ValueCollection.Enumerator enumerator5 = OO_00oOO.IMClients.Values.GetEnumerator();
				while (enumerator5.MoveNext())
				{
					IMClient imclient = enumerator5.Current;
					IL_426:
					num = 59;
					if (!imclient.O0o0_0oO._.)
					{
						IL_432:
						num = 60;
						imclient.Stop();
					}
					IL_43C:
					num = 61;
				}
				IL_448:
				num = 62;
				((IDisposable)enumerator5).Dispose();
				IL_458:
				num = 63;
				OO_00oOO.IMClients.Clear();
				IL_465:
				num = 64;
				Dictionary<string, UDPClient>.ValueCollection.Enumerator enumerator6 = OO_00oOO.UDPClients.Values.GetEnumerator();
				while (enumerator6.MoveNext())
				{
					UDPClient udpclient = enumerator6.Current;
					IL_484:
					num = 65;
					if (!udpclient.O.ooo_O.)
					{
						IL_490:
						num = 66;
						udpclient.Stop();
					}
					IL_49A:
					num = 67;
				}
				IL_4A6:
				num = 68;
				((IDisposable)enumerator6).Dispose();
				IL_4B6:
				num = 69;
				OO_00oOO.UDPClients.Clear();
				IL_4C3:
				num = 70;
				if (!OO_00oOO.HttpServer.IsRunning)
				{
					goto IL_4DF;
				}
				IL_4D2:
				num = 71;
				OO_00oOO.HttpServer.Close();
				IL_4DF:
				num = 72;
				IEnumerator<DataTable> enumerator7 = OO_00oOO.DataTables.GetEnumerator();
				while (enumerator7.MoveNext())
				{
					DataTable dataTable = enumerator7.Current;
					IL_4F9:
					num = 73;
					if (dataTable.frd_IsTemporary || dataTable.frd_IsOuterQuery || dataTable.frd_IsInnerQuery)
					{
						IL_517:
						num = 74;
						dataTable.BaseTable.AcceptChanges();
					}
					IL_526:
					num = 75;
				}
				IL_532:
				num = 76;
				if (enumerator7 != null)
				{
					enumerator7.Dispose();
				}
				IL_540:
				num = 77;
				if (beforeCloseProjectEventArgs.SkipSave || Operators.CompareString(OO_00oOO.ProjectFile, "", true) <= 0 || (!O00O0_oo_.O_._0o_Oo0.().HasChanges() && !O00O0_oo_.o0._OO.().HasChanges() && !Main.O0.oOO00..o.0_OO0OO. && !OooOOoOOo.o__o0__O_0O.0_.()))
				{
					goto IL_5DC;
				}
				IL_58D:
				num = 78;
				DialogResult dialogResult = MessageBox.Show("保存修改吗？", "提示", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question);
				IL_5A4:
				num = 79;
				if (dialogResult != DialogResult.Cancel)
				{
					if (dialogResult != DialogResult.Yes)
					{
						goto IL_5DC;
					}
					IL_5B1:
					num = 81;
					Project.Save();
					IL_5B9:
					num = 82;
					if (!O00O0_oo_.o0._OO.().HasChanges())
					{
						goto IL_5DC;
					}
					IL_5C8:
					num = 83;
					result = false;
					goto IL_7C0;
				}
				IL_5D2:
				num = 85;
				result = false;
				goto IL_7C0;
				IL_5DC:
				num = 87;
				if (!OooOOoOOo.o._00.)
				{
					goto IL_6FB;
				}
				IL_5E9:
				num = 88;
				DataRow dataRow = O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.O_Ooo_0.OOooO.()].Rows.Find(new object[]
				{
					"PublishConfigString",
					oooOo.oO_OOo._O0o.
				});
				IL_624:
				num = 89;
				if (dataRow != null)
				{
					goto IL_6A3;
				}
				IL_62B:
				num = 90;
				DataTable dataTable2 = O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.O_Ooo_0.OOooO.()];
				IL_644:
				num = 91;
				dataRow = dataTable2.NewRow();
				IL_650:
				num = 92;
				dataRow["Name"] = "PublishConfigString";
				IL_664:
				num = 93;
				dataRow["Type"] = oooOo.oO_OOo._O0o.;
				IL_67A:
				num = 94;
				dataRow["Config"] = 0;
				IL_68F:
				num = 95;
				dataTable2.Rows.Add(dataRow);
				IL_6A0:
				dataTable2 = null;
				IL_6A3:
				num = 97;
				string s = dataRow["Config"].ToString();
				IL_6B9:
				num = 98;
				int num2;
				int.TryParse(s, out num2);
				IL_6C6:
				num = 99;
				num2 += OooOOoOOo.O.OO__OO_. / 2;
				IL_6D5:
				num = 100;
				dataRow["Config"] = num2;
				IL_6EB:
				num = 101;
				OooOOoOOo.OoO_0_OoO_._.(dataRow.Table, true);
				IL_6FB:
				num = 102;
				IEnumerator<Foxtable.WinForm.Form> enumerator8 = OO_00oOO.Forms.GetEnumerator();
				while (enumerator8.MoveNext())
				{
					Foxtable.WinForm.Form form = enumerator8.Current;
					IL_715:
					num = 103;
					form.Close();
					IL_71F:
					num = 104;
					if (form.Opened)
					{
						IL_72B:
						num = 105;
						result = false;
						goto IL_7C0;
					}
					IL_735:
					num = 106;
				}
				IL_741:
				num = 107;
				if (enumerator8 != null)
				{
					enumerator8.Dispose();
				}
				IL_74F:
				num = 108;
				IEnumerator<Foxtable.Table> enumerator9 = OO_00oOO.Tables.GetEnumerator();
				while (enumerator9.MoveNext())
				{
					Foxtable.Table table = enumerator9.Current;
					IL_769:
					num = 109;
					table.CloseRecordGrid();
					IL_773:
					num = 110;
				}
				IL_77F:
				num = 111;
				if (enumerator9 != null)
				{
					enumerator9.Dispose();
				}
				IL_78D:
				ProjectData.ClearProjectError();
				num3 = 1;
				IL_794:
				num = 113;
				if (!OO_00oOO.FileSys.DirectoryExists(O00O0_oo_.oo___O0OO.0.()))
				{
					goto IL_7BB;
				}
				IL_7A8:
				num = 114;
				OO_00oOO.FileSys.DeleteDirectory(O00O0_oo_.oo___O0OO.0.(), DeleteDirectoryOption.DeleteAllContents);
				IL_7BB:
				num = 115;
				result = true;
				IL_7C0:
				goto IL_9E2;
				IL_7C5:
				int num4 = num5 + 1;
				num5 = 0;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num4);
				IL_9A3:
				goto IL_9D7;
				IL_9A5:
				num5 = num;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num3);
				IL_9B5:;
			}
			catch when (endfilter(obj is Exception & num3 != 0 & num5 == 0))
			{
				Exception ex = (Exception)obj2;
				goto IL_9A5;
			}
			IL_9D7:
			throw ProjectData.CreateProjectError(-2146828237);
			IL_9E2:
			if (num5 != 0)
			{
				ProjectData.ClearProjectError();
			}
			return result;
		}

		// Token: 0x0600470B RID: 18187 RVA: 0x001D1C90 File Offset: 0x001CFE90
		internal static void <<EMPTY_NAME>>()
		{
			if (!O00O0_oo_.O__o00o0.Ooo..HasUsers)
			{
				DataTable dataTable = O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.O0o.oOooOO___O.()];
				DataRow[] array = dataTable.Select("[Type] = " + Conversions.ToString(0));
				if (array == null || array.Length == 0)
				{
					DataRow dataRow = dataTable.NewRow();
					UserProperty userProperty = new UserProperty();
					userProperty.PassWord = o__Oo__OOO0_.MD5Encrypt(o__Oo__OOO0_.o__0__.o0o0O_.("888", O00O0_oo_.O.oO__o.().Substring(0, 8), O00O0_oo_.O.oO__o.().Substring(O00O0_oo_.O.oO__o.().Length - 8)));
					userProperty.Type = UserTypeEnum.Developer;
					dataRow["Name"] = "开发者";
					dataRow["Type"] = UserTypeEnum.Developer;
					dataRow["Config"] = O__OO0__O.O.__.(userProperty, false, '\v', false);
					dataTable.Rows.Add(dataRow);
				}
				array = dataTable.Select("[Type] = " + Conversions.ToString(1));
				if (array == null || array.Length == 0)
				{
					DataRow dataRow2 = dataTable.NewRow();
					UserProperty userProperty2 = new UserProperty();
					userProperty2.Type = UserTypeEnum.Administrator;
					userProperty2.PassWord = o__Oo__OOO0_.MD5Encrypt(o__Oo__OOO0_.o__0__.o0o0O_.("888", O00O0_oo_.O.oO__o.().Substring(0, 8), O00O0_oo_.O.oO__o.().Substring(O00O0_oo_.O.oO__o.().Length - 8)));
					dataRow2["Name"] = "管理员";
					dataRow2["Type"] = UserTypeEnum.Administrator;
					dataRow2["Config"] = O__OO0__O.O.__.(userProperty2, false, '\v', false);
					dataTable.Rows.Add(dataRow2);
				}
				OooOOoOOo.OoO_0_OoO_._.(dataTable, true);
			}
		}

		// Token: 0x0600470C RID: 18188 RVA: 0x001D1E30 File Offset: 0x001D0030
		internal static string <<EMPTY_NAME>>(Foxtable.Table A_0, bool A_1)
		{
			string text = "";
			if (Operators.CompareString(A_0.View.get_Filter(), "", true) > 0 && !A_1)
			{
				text = A_0.Filter;
			}
			if (A_0.IsChild)
			{
				DataRow row = A_0.View.O_.o_oOo_O.().oo_Oo_Oo._oo.().Row;
				try
				{
					foreach (object obj in O00O0_oo_.o0._OO.().Relations)
					{
						DataRelation dataRelation = (DataRelation)obj;
						if (dataRelation.ParentTable == row.Table && dataRelation.ChildTable == A_0.View.oo_Oo_Oo._oo.())
						{
							int num = dataRelation.ParentColumns.Length - 1;
							for (int i = 0; i <= num; i++)
							{
								if (Operators.CompareString(text, "", true) > 0)
								{
									text += " And ";
								}
								if (dataRelation.ParentColumns[i].DataType == typeof(string))
								{
									text = string.Concat(new string[]
									{
										text,
										"[",
										dataRelation.ChildColumns[i].ColumnName,
										"] = '",
										row[dataRelation.ParentColumns[i]].ToString(),
										"'"
									});
								}
								else if (dataRelation.ParentColumns[i].DataType == typeof(DateTime))
								{
									text = string.Concat(new string[]
									{
										text,
										"[",
										dataRelation.ChildColumns[i].ColumnName,
										"] = #",
										row[dataRelation.ParentColumns[i]].ToString(),
										"#"
									});
								}
								else
								{
									text = string.Concat(new string[]
									{
										text,
										"[",
										dataRelation.ChildColumns[i].ColumnName,
										"] = ",
										row[dataRelation.ParentColumns[i]].ToString()
									});
								}
							}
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
			}
			return text;
		}

		// Token: 0x0600470D RID: 18189 RVA: 0x001D2070 File Offset: 0x001D0270
		internal static bool <<EMPTY_NAME>>(string A_0)
		{
			string[] array = A_0.Split(new char[]
			{
				'.'
			});
			string key = array[array.Length - 2];
			string a_ = array[array.Length - 1];
			return OO_00oOO.DataTables[O00O0_oo_.o.0_o0.()[key].oo_Oo_Oo._oo.().TableName].DataCols[a_].IsNumeric;
		}

		// Token: 0x0600470E RID: 18190 RVA: 0x001D20CC File Offset: 0x001D02CC
		internal static bool <<EMPTY_NAME>>(string A_0)
		{
			string[] array = A_0.Split(new char[]
			{
				'.'
			});
			string key = array[array.Length - 2];
			string a_ = array[array.Length - 1];
			return OO_00oOO.DataTables[O00O0_oo_.o.0_o0.()[key].oo_Oo_Oo._oo.().TableName].DataCols[a_].IsDate;
		}

		// Token: 0x0600470F RID: 18191 RVA: 0x001D2128 File Offset: 0x001D0328
		internal static void <<EMPTY_NAME>>()
		{
			string[] array = new string[]
			{
				"Table",
				"ParentTable",
				"ChildTable"
			};
			List<DataRow> list = new List<DataRow>();
			List<string> dataTableNames = OO_00oOO.DataTables.GetDataTableNames();
			try
			{
				foreach (object obj in O00O0_oo_.O_._0o_Oo0.().Tables)
				{
					DataTable dataTable = (DataTable)obj;
					if (Operators.CompareString(dataTable.TableName, o0oO0O0_0__.oO_o_0oo_.O.(), true) != 0)
					{
						foreach (string text in array)
						{
							if (dataTable.Columns.Contains(text))
							{
								try
								{
									foreach (object obj2 in dataTable.Rows)
									{
										DataRow dataRow = (DataRow)obj2;
										if (dataRow.RowState != DataRowState.Deleted && dataRow.RowState != DataRowState.Detached)
										{
											foreach (string text2 in dataRow[text].ToString().Split(new char[]
											{
												'.'
											}))
											{
												text2 = text2.Trim(new char[]
												{
													'{',
													'}',
													'[',
													']'
												});
												bool flag = false;
												try
												{
													List<string>.Enumerator enumerator3 = dataTableNames.GetEnumerator();
													while (enumerator3.MoveNext())
													{
														if (Operators.CompareString(enumerator3.Current, text2, true) == 0)
														{
															flag = true;
														}
													}
												}
												finally
												{
													List<string>.Enumerator enumerator3;
													((IDisposable)enumerator3).Dispose();
												}
												if (Operators.CompareString(text2, "", true) > 0 && !flag && Operators.CompareString(text2, "(ProjectIdentify)", true) != 0)
												{
													list.Add(dataRow);
													break;
												}
											}
										}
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
							}
						}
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
			try
			{
				foreach (DataRow dataRow2 in list)
				{
					dataRow2.Delete();
				}
			}
			finally
			{
				List<DataRow>.Enumerator enumerator4;
				((IDisposable)enumerator4).Dispose();
			}
			if (O00O0_oo_.O_._0o_Oo0.().HasChanges())
			{
				try
				{
					foreach (object obj3 in O00O0_oo_.O_._0o_Oo0.().Tables)
					{
						OooOOoOOo.OoO_0_OoO_._.((DataTable)obj3, true);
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
			}
		}

		// Token: 0x06004710 RID: 18192 RVA: 0x001D2414 File Offset: 0x001D0614
		internal static Binding <<EMPTY_NAME>>(string A_0, string A_1)
		{
			int num = A_1.LastIndexOf('.');
			if (num > 0 && num < A_1.Length - 1)
			{
				string text = A_1.Substring(0, num);
				OOOoO__0_o0 ooooO__0_o = null;
				if (O00O0_oo_.o.0_o0.().ContainsKey(text))
				{
					ooooO__0_o = O00O0_oo_.o.0_o0.()[text];
				}
				else
				{
					try
					{
						foreach (string text2 in O00O0_oo_.o.0_o0.().Keys)
						{
							if (Operators.CompareString(text2, text, true) == 0)
							{
								ooooO__0_o = O00O0_oo_.o.0_o0.()[text2];
							}
						}
					}
					finally
					{
						Dictionary<string, OOOoO__0_o0>.KeyCollection.Enumerator enumerator;
						((IDisposable)enumerator).Dispose();
					}
				}
				if (ooooO__0_o != null)
				{
					string text3 = A_1.Substring(num + 1);
					if (OO_00oOO.Tables[ooooO__0_o.oo0O.oo_O0__O.()].DataTable.DataCols.Contains(text3))
					{
						return new Binding(A_0, ooooO__0_o, text3);
					}
				}
			}
			return null;
		}

		// Token: 0x06004711 RID: 18193 RVA: 0x001D2504 File Offset: 0x001D0704
		internal static string <<EMPTY_NAME>>(DataRow A_0, string A_1)
		{
			string text = "";
			string text2 = "";
			try
			{
				foreach (object obj in A_0.Table.DataSet.Relations)
				{
					DataRelation dataRelation = (DataRelation)obj;
					if (Operators.CompareString(dataRelation.ParentTable.TableName, A_0.Table.TableName, true) == 0 && Operators.CompareString(dataRelation.ChildTable.TableName, A_1, true) == 0)
					{
						int num = dataRelation.ParentColumns.Length - 1;
						for (int i = 0; i <= num; i++)
						{
							if (A_0.IsNull(dataRelation.ParentColumns[i]))
							{
								text = "False";
								break;
							}
							if (Operators.CompareString(text, "", true) > 0)
							{
								text += " And ";
							}
							if (dataRelation.ParentColumns[i].DataType == typeof(string))
							{
								text2 = "'";
							}
							else if (dataRelation.ParentColumns[i].DataType == typeof(DateTime))
							{
								text2 = "#";
							}
							text = string.Concat(new string[]
							{
								text,
								"[",
								dataRelation.ChildColumns[i].ColumnName,
								"] = ",
								text2,
								A_0[dataRelation.ParentColumns[i]].ToString(),
								text2
							});
						}
						break;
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
			return text;
		}

		// Token: 0x06004712 RID: 18194 RVA: 0x001D26A8 File Offset: 0x001D08A8
		internal static void <<EMPTY_NAME>>(DataRow A_0, Foxtable.Table A_1)
		{
			string text = A_1.Name;
			int num = -1;
			bool flag = OO_00oOO.MainTable == A_1;
			List<DataRow> list = new List<DataRow>();
			int num2 = Main.O0.oOO00..oO00_.O.().TabPages.Count - 1;
			for (int i = 0; i <= num2; i++)
			{
				if (Operators.CompareString(Main.O0.oOO00..oO00_.O.().TabPages[i].Name, text, true) == 0)
				{
					num = i;
				}
			}
			ShareLibriay.LockWindowUpdate(Main.O0.oOO00..Handle);
			DataTable dataTable = O00O0_oo_.o0._OO.().Tables[text];
			for (int j = dataTable.DataSet.Relations.Count - 1; j >= 0; j += -1)
			{
				Oo0_0_OOO oo0_0_OOO = (Oo0_0_OOO)dataTable.DataSet.Relations[j];
				if (Operators.CompareString(oo0_0_OOO.ParentTable.TableName, text, true) == 0 || Operators.CompareString(oo0_0_OOO.ChildTable.TableName, text, true) == 0)
				{
					OooOOoOOo.OoO___._O0.(oo0_0_OOO.RelationName);
					if (oo0_0_OOO.Oo_O0O0_._.() != null)
					{
						list.Add(oo0_0_OOO.Oo_O0O0_._.());
					}
				}
			}
			if (num > -1)
			{
				Main.O0.oOO00..oO00_.O.().TabPages.RemoveAt(num);
				OO_00oOO.Tables.o0Oo._0o.(text);
				OO_00oOO.DataTables.o_o0O_00_O.o0.(text);
				O00O0_oo_.o.0_o0.().Remove(text);
				O00O0_oo_.o0._OO.().Tables.Remove(text);
			}
			OooOOo.O0o_ooo.o.(A_0, O00O0_oo_.O.o0o_.(), O00O0_oo_.oo___O0OO.0.(), O00O0_oo_.Oooo.0_o_O.(), O00O0_oo_.O_._0o_Oo0.(), O00O0_oo_.o0._OO.(), OO_00oOO.DataTables, OO_00oOO.User, O00O0_oo_.O___.O_0OoO., O00O0_oo_.O_._0o_Oo0.(), true, false, null);
			try
			{
				foreach (DataRow a_ in list)
				{
					OooOOo.o_o_.O_.(a_, O00O0_oo_.o0._OO.());
				}
			}
			finally
			{
				List<DataRow>.Enumerator enumerator;
				((IDisposable)enumerator).Dispose();
			}
			OooOOoOOo.O_.OOOo.(OO_00oOO.DataTables[text].BaseTable);
			OO_00oOO.DataTables[text].oO0O0._.();
			OO_00oOO.Tables.o0Oo._0o.(O00O0_oo_.o.0_o0.()[text]);
			Main.O0.oOO00..O.0o_Oo0__.(Conversions.ToString(A_0["Name"]), true, true);
			try
			{
				foreach (DataRow dataRow in list)
				{
					OooOOoOOo.Oo._oOo0Oo__oo.(dataRow["Name"].ToString(), true, true);
				}
			}
			finally
			{
				List<DataRow>.Enumerator enumerator2;
				((IDisposable)enumerator2).Dispose();
			}
			if (num > -1)
			{
				O_O_o_o_O_o o_O_o_o_O_o = Main.O0.oOO00..oO00_.O.();
				o_O_o_o_O_o.TabPages.Insert(num, o_O_o_o_O_o.TabPages[o_O_o_o_O_o.TabPages.Count - 1]);
			}
			ShareLibriay.LockWindowUpdate(IntPtr.Zero);
			if (flag)
			{
				OO_00oOO.MainTable = OO_00oOO.Tables[text];
				OO_00oOO.CurrentTable = OO_00oOO.MainTable;
			}
		}

		// Token: 0x06004713 RID: 18195 RVA: 0x001D2994 File Offset: 0x001D0B94
		private static void <<EMPTY_NAME>>(DataTable A_0)
		{
			Dictionary<DataColumn, string> dictionary = new Dictionary<DataColumn, string>();
			try
			{
				foreach (object obj in O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.Oo.oOO_0_O0.()].Rows)
				{
					DataRow dataRow = (DataRow)obj;
					if (Operators.CompareString(A_0.TableName, Conversions.ToString(dataRow["Table"]), true) == 0)
					{
						string text = Conversions.ToString(dataRow["Column"]);
						string value = Conversions.ToString(dataRow["Expression"]);
						ColumnDataTypeEnum columnDataTypeEnum = (ColumnDataTypeEnum)Conversions.ToInteger(dataRow["DataType"]);
						int maxLength;
						if (columnDataTypeEnum == ColumnDataTypeEnum.String && !dataRow.IsNull("Maxlength"))
						{
							maxLength = Conversions.ToInteger(dataRow["Maxlength"]);
						}
						else
						{
							maxLength = -1;
						}
						if (A_0.Columns.Contains(text))
						{
							dataRow.Delete();
						}
						else
						{
							Type type = OooOOoOOo.oooOoo.Oo.(columnDataTypeEnum);
							DataColumn dataColumn = A_0.Columns.Add(text, type);
							if (columnDataTypeEnum == ColumnDataTypeEnum.String)
							{
								dataColumn.MaxLength = maxLength;
							}
							dictionary.Add(dataColumn, value);
						}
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
			try
			{
				foreach (DataColumn dataColumn2 in dictionary.Keys)
				{
					try
					{
						dataColumn2.Expression = dictionary[dataColumn2];
					}
					catch (Exception a_)
					{
						MessageBox.Show(string.Concat(new string[]
						{
							"无法[",
							dataColumn2.ColumnName,
							"]列的表达式设置为:\r\n",
							dictionary[dataColumn2],
							"\r\n如果确定表达式无语法错误，且参与运算的各列的名称准确无误，那么请检查各列的数据类型是否正确，例如只有数值列才能参与加、减、乘、除等数学运算！"
						}), "提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk, MessageBoxDefaultButton.Button1);
						O0_0_O__.o0OOo__._o.(a_, "");
					}
				}
			}
			finally
			{
				Dictionary<DataColumn, string>.KeyCollection.Enumerator enumerator2;
				((IDisposable)enumerator2).Dispose();
			}
		}

		// Token: 0x06004714 RID: 18196 RVA: 0x001D2BC4 File Offset: 0x001D0DC4
		internal static string <<EMPTY_NAME>>(OleDbConnection A_0, string A_1, bool A_2 = false)
		{
			if (O__OO0__O.OO_.0oo00Oo0O_.(A_0))
			{
				A_1 = A_1.Replace("{", "").Replace("}", "");
			}
			else
			{
				if (A_0 == O00O0_oo_.O_._0o_Oo0.() || A_2)
				{
					A_1 = ShareLibriay.ReplaceIgnoreCase(A_1, "{", "[~TMPCLP");
				}
				else
				{
					A_1 = A_1.Replace("{", "[");
				}
				A_1 = ShareLibriay.ReplaceIgnoreCase(A_1, "}", "]");
			}
			A_1 = ShareLibriay.ReplaceIgnoreCase(A_1, "\r\nWhere ", "\r\n Where ");
			A_1 = ShareLibriay.ReplaceIgnoreCase(A_1, "\r\nOrder By ", "\r\n Order By ");
			return A_1;
		}

		// Token: 0x06004715 RID: 18197 RVA: 0x001D2C64 File Offset: 0x001D0E64
		internal static string <<EMPTY_NAME>>(DataServerTypeEnum A_0, string A_1, bool A_2 = false)
		{
			if (A_0 == DataServerTypeEnum.Oracle)
			{
				A_1 = A_1.Replace("{", "").Replace("}", "");
			}
			else
			{
				if (A_0 == DataServerTypeEnum.Buildin || A_2)
				{
					A_1 = ShareLibriay.ReplaceIgnoreCase(A_1, "{", "[~TMPCLP");
				}
				else
				{
					A_1 = A_1.Replace("{", "[");
				}
				A_1 = ShareLibriay.ReplaceIgnoreCase(A_1, "}", "]");
			}
			A_1 = ShareLibriay.ReplaceIgnoreCase(A_1, "\r\nWhere ", "\r\n Where ");
			A_1 = ShareLibriay.ReplaceIgnoreCase(A_1, "\r\nOrder By ", "\r\n Order By ");
			return A_1;
		}

		// Token: 0x06004716 RID: 18198 RVA: 0x001D2CFC File Offset: 0x001D0EFC
		internal static string <<EMPTY_NAME>>(OleDbDataAdapter A_0)
		{
			string commandText = A_0.UpdateCommand.CommandText;
			int num;
			int num2;
			if (O__OO0__O.OO_.0oo00Oo0O_.(A_0.SelectCommand.Connection))
			{
				num = commandText.IndexOf("\"");
				num2 = commandText.IndexOf("\"", num + 1);
			}
			else
			{
				num = commandText.IndexOf("[");
				num2 = commandText.IndexOf("]");
			}
			return commandText.Substring(num + 1, num2 - num - 1);
		}

		// Token: 0x06004717 RID: 18199 RVA: 0x001D2D6C File Offset: 0x001D0F6C
		internal static string <<EMPTY_NAME>>()
		{
			return O_0_O_00_.OO00o0O.O0.();
		}

		// Token: 0x06004718 RID: 18200 RVA: 0x001D2D73 File Offset: 0x001D0F73
		internal static string <<EMPTY_NAME>>()
		{
			return O_0_O_00_.oO0o._oo0oO.();
		}

		// Token: 0x06004719 RID: 18201 RVA: 0x001D2D7C File Offset: 0x001D0F7C
		internal static void <<EMPTY_NAME>>(string A_0, ref string A_1, ref string A_2, ref string A_3, ref string A_4, ref string A_5)
		{
			A_0 = A_0.Trim();
			if (A_0.StartsWith("select ", StringComparison.CurrentCultureIgnoreCase))
			{
				string[] array = Regex.Split(A_0, "[\\s]+");
				int num;
				if (Operators.CompareString(array[1].ToLower(), "top", true) == 0)
				{
					num = 1;
				}
				else if (Operators.CompareString(array[2].ToLower(), "top", true) == 0)
				{
					num = 2;
				}
				if (num > 0)
				{
					A_2 = array[num + 1];
					if (Operators.CompareString(array[num + 2].ToLower(), "percent", true) == 0)
					{
						A_2 = A_2 + " " + array[num + 2];
					}
				}
				int num2 = -1;
				Match match = new Regex("[\\s]+from[\\s]+", RegexOptions.IgnoreCase).Match(A_0);
				if (match.Success)
				{
					A_0 = A_0.Substring(match.Index + match.Length);
				}
				if (A_0.StartsWith("("))
				{
					int num3 = 1;
					int num4 = A_0.Length - 1;
					for (int i = 1; i <= num4; i++)
					{
						if (Operators.CompareString(Conversions.ToString(A_0[i]), "(", true) == 0)
						{
							num3++;
						}
						if (Operators.CompareString(Conversions.ToString(A_0[i]), ")", true) == 0)
						{
							num3--;
						}
						if (num3 == 0)
						{
							num2 = i + 1;
							break;
						}
					}
				}
				if (num2 == -1)
				{
					match = new Regex("[\\s]*[\\S]+[\\s]*", RegexOptions.IgnoreCase).Match(A_0);
					if (match.Success)
					{
						num2 = match.Index + match.Length;
					}
				}
				if (num2 > -1)
				{
					A_0 = A_0.Substring(num2);
				}
				array = Regex.Split(A_0, "[\\s]+");
				int num5 = array.Length - 1;
				for (int j = array.Length - 1; j >= 0; j += -1)
				{
					if (Operators.CompareString(array[j].ToLower(), "by", true) == 0)
					{
						if (Operators.CompareString(array[j - 1], "order", true) == 0)
						{
							int num6 = j + 1;
							int num7 = num5;
							for (int k = num6; k <= num7; k++)
							{
								A_5 = A_5 + array[k] + " ";
							}
							A_5 = A_5.Trim();
							num5 = j - 2;
						}
						if (Operators.CompareString(array[j - 1].ToLower(), "group", true) == 0)
						{
							int num8 = j + 1;
							int num9 = num5;
							for (int l = num8; l <= num9; l++)
							{
								A_3 = A_3 + array[l] + " ";
							}
							A_3 = A_3.Trim();
							num5 = j - 2;
						}
					}
					else if (Operators.CompareString(array[j].ToLower(), "having", true) == 0)
					{
						int num10 = j + 1;
						int num11 = num5;
						for (int m = num10; m <= num11; m++)
						{
							A_4 = A_4 + array[m] + " ";
						}
						A_4 = A_4.Trim();
						num5 = j - 1;
					}
					else if (Operators.CompareString(array[j].ToLower(), "where", true) == 0)
					{
						int num12 = j + 1;
						int num13 = num5;
						for (int n = num12; n <= num13; n++)
						{
							A_1 = A_1 + array[n] + " ";
						}
						A_1 = A_1.Trim();
						num5 = j - 1;
					}
				}
			}
		}

		// Token: 0x0600471A RID: 18202 RVA: 0x001D3088 File Offset: 0x001D1288
		internal static string <<EMPTY_NAME>>(string A_0)
		{
			string[] array = Regex.Split(A_0, "[\\s]+");
			A_0 = "";
			int num = array.Length - 1;
			for (int i = 0; i <= num; i++)
			{
				if (Operators.CompareString(array[i], "From", true) == 0)
				{
					return array[i + 1].TrimStart(new char[]
					{
						'('
					}).TrimEnd(new char[]
					{
						')'
					});
				}
			}
			return "";
		}

		// Token: 0x0600471B RID: 18203 RVA: 0x001D30FC File Offset: 0x001D12FC
		internal static int <<EMPTY_NAME>>(string A_0)
		{
			int num = 0;
			Match match = new Regex("[\\s]+from[\\s]+", RegexOptions.IgnoreCase).Match(A_0, num);
			if (match.Success)
			{
				num = match.Index + match.Length;
			}
			if (A_0[num] == '(')
			{
				int num2 = 1;
				int num3 = num + 1;
				int num4 = A_0.Length - 1;
				for (int i = num3; i <= num4; i++)
				{
					if (Operators.CompareString(Conversions.ToString(A_0[i]), "(", true) == 0)
					{
						num2++;
					}
					if (Operators.CompareString(Conversions.ToString(A_0[i]), ")", true) == 0)
					{
						num2--;
					}
					if (num2 == 0)
					{
						return i + 1;
					}
				}
			}
			return num;
		}

		// Token: 0x0600471C RID: 18204 RVA: 0x001D31A8 File Offset: 0x001D13A8
		internal static string <<EMPTY_NAME>>(string A_0)
		{
			int startat = 0;
			Match match = new Regex("[\\s]+from[\\s]+", RegexOptions.IgnoreCase).Match(A_0, startat);
			if (match.Success)
			{
				A_0 = A_0.Substring(match.Index + match.Length);
			}
			startat = 0;
			if (A_0.StartsWith("("))
			{
				int num = 1;
				int num2 = A_0.Length - 1;
				for (int i = 1; i <= num2; i++)
				{
					if (Operators.CompareString(Conversions.ToString(A_0[i]), "(", true) == 0)
					{
						num++;
					}
					if (Operators.CompareString(Conversions.ToString(A_0[i]), ")", true) == 0)
					{
						num--;
					}
					if (num == 0)
					{
						startat = i;
						break;
					}
				}
			}
			match = new Regex("[\\s]+where[\\s]+", RegexOptions.IgnoreCase).Match(A_0, startat);
			if (match.Success)
			{
				A_0 = A_0.Substring(0, match.Index);
			}
			match = new Regex("[\\s]+order[\\s]+by[\\s]+", RegexOptions.IgnoreCase).Match(A_0, startat);
			string result;
			if (match.Success)
			{
				result = A_0.Substring(0, match.Index);
			}
			else
			{
				result = A_0;
			}
			return result;
		}

		// Token: 0x0600471D RID: 18205 RVA: 0x001D32B0 File Offset: 0x001D14B0
		internal static string <<EMPTY_NAME>>(string A_0)
		{
			string text = OooOOoOOo.o._0_0o_.(A_0).Trim();
			string result;
			if (text.StartsWith("(") && text.EndsWith(")"))
			{
				result = text;
			}
			else
			{
				string[] array = Regex.Split(text, "[\\s]+");
				if (array.Length >= 3 && Operators.CompareString(array[array.Length - 2], "as", true) == 0)
				{
					result = array[array.Length - 1];
				}
				else if (array.Length >= 2)
				{
					result = array[array.Length - 1];
				}
				else
				{
					result = text;
				}
			}
			return result;
		}

		// Token: 0x0600471E RID: 18206 RVA: 0x001D332C File Offset: 0x001D152C
		internal static string <<EMPTY_NAME>>(string A_0)
		{
			Regex regex = new Regex("[\\s]+from[\\s]+", RegexOptions.IgnoreCase);
			Match match = regex.Match(A_0);
			if (match.Success)
			{
				A_0 = A_0.Substring(match.Index + match.Length);
			}
			if (A_0.StartsWith("("))
			{
				int num = 1;
				int num2 = A_0.Length - 1;
				int i = 1;
				while (i <= num2)
				{
					if (Operators.CompareString(Conversions.ToString(A_0[i]), "(", true) == 0)
					{
						num++;
					}
					if (Operators.CompareString(Conversions.ToString(A_0[i]), ")", true) == 0)
					{
						num--;
					}
					if (num == 0)
					{
						match = regex.Match(A_0);
						if (match.Success)
						{
							A_0 = A_0.Substring(1, i - 1);
							return OooOOoOOo.o_.0_ooo0OO0.(A_0);
						}
						return A_0;
					}
					else
					{
						i++;
					}
				}
			}
			return Regex.Split(A_0, "[\\s]+")[0];
		}

		// Token: 0x0600471F RID: 18207 RVA: 0x001D3410 File Offset: 0x001D1610
		internal static string <<EMPTY_NAME>>(string A_0)
		{
			int startat = 0;
			Match match = new Regex("[\\s]+from[\\s]+", RegexOptions.IgnoreCase).Match(A_0, startat);
			if (match.Success)
			{
				A_0 = A_0.Substring(match.Index + match.Length);
			}
			if (A_0.StartsWith("("))
			{
				int num = 1;
				int num2 = A_0.Length - 1;
				for (int i = 1; i <= num2; i++)
				{
					if (Operators.CompareString(Conversions.ToString(A_0[i]), "(", true) == 0)
					{
						num++;
					}
					if (Operators.CompareString(Conversions.ToString(A_0[i]), ")", true) == 0)
					{
						num--;
					}
					if (num == 0)
					{
						string text = A_0.Substring(0, i + 1);
						if (A_0.Length > i + 1)
						{
							A_0 = A_0.Substring(i + 1).Trim();
							string[] array = Regex.Split(A_0, "[\\s]+");
							if (array.Length > 1 && Operators.CompareString(array[0].ToLower(), "as", true) == 0)
							{
								return OooOOoOOo.o_.OOOo.(string.Concat(new string[]
								{
									text,
									" ",
									array[0],
									" ",
									array[1]
								}));
							}
							if (array.Length > 0)
							{
								string left = array[0].ToLower();
								if (Operators.CompareString(left, "where", true) != 0 && Operators.CompareString(left, "group", true) != 0 && Operators.CompareString(left, "order", true) != 0 && Operators.CompareString(left, "having", true) != 0 && Operators.CompareString(left, "inner", true) != 0 && Operators.CompareString(left, "left", true) != 0 && Operators.CompareString(left, "right", true) != 0 && Operators.CompareString(left, "full", true) != 0 && Operators.CompareString(left, "join", true) != 0)
								{
									return OooOOoOOo.o_.OOOo.(text + " " + array[0]);
								}
							}
						}
						return OooOOoOOo.o_.OOOo.(text.Trim());
					}
				}
			}
			if (A_0.StartsWith("["))
			{
				int num3 = 1;
				int num4 = A_0.Length - 1;
				for (int j = 1; j <= num4; j++)
				{
					if (Operators.CompareString(Conversions.ToString(A_0[j]), "[", true) == 0)
					{
						num3++;
					}
					if (Operators.CompareString(Conversions.ToString(A_0[j]), "]", true) == 0)
					{
						num3--;
					}
					if (num3 == 0)
					{
						return A_0.Substring(0, j + 1);
					}
				}
			}
			else
			{
				string[] array = Regex.Split(A_0, "[\\s]+");
				if (array.Length >= 3 && Operators.CompareString(array[1], "as", true) == 0)
				{
					return string.Concat(new string[]
					{
						array[0],
						" ",
						array[1],
						" ",
						array[2]
					});
				}
				if (array.Length >= 2)
				{
					string left2 = array[1];
					if (Operators.CompareString(left2, "where", true) == 0 || Operators.CompareString(left2, "group", true) == 0 || Operators.CompareString(left2, "order", true) == 0 || Operators.CompareString(left2, "having", true) == 0)
					{
						return array[0];
					}
					if (Operators.CompareString(left2, "inner", true) == 0 || Operators.CompareString(left2, "left", true) == 0 || Operators.CompareString(left2, "right", true) == 0 || Operators.CompareString(left2, "full", true) == 0 || Operators.CompareString(left2, "join", true) == 0)
					{
						return array[0];
					}
					return array[0] + " " + array[1];
				}
			}
			match = new Regex("[\\s]+join[\\s]+", RegexOptions.IgnoreCase).Match(A_0);
			if (match.Success)
			{
				match = new Regex("[\\s]+on[\\s]+", RegexOptions.IgnoreCase).Match(A_0, match.Index + 1);
				if (match.Success)
				{
					startat = match.Index;
				}
			}
			MatchCollection matchCollection = new Regex("[\\s]+where[\\s]+", RegexOptions.IgnoreCase).Matches(A_0, startat);
			if (matchCollection.Count > 0)
			{
				if (A_0.IndexOf("FoxTempaX", StringComparison.Ordinal) > matchCollection[matchCollection.Count - 1].Index)
				{
					A_0 = A_0.Substring(0, matchCollection[0].Index);
				}
				else
				{
					A_0 = A_0.Substring(0, matchCollection[matchCollection.Count - 1].Index);
				}
			}
			match = new Regex("[\\s]+group[\\s]+by[\\s]+", RegexOptions.IgnoreCase).Match(A_0, startat);
			if (match.Success)
			{
				A_0 = A_0.Substring(0, match.Index);
			}
			match = new Regex("[\\s]+order[\\s]+by[\\s]+", RegexOptions.IgnoreCase).Match(A_0, startat);
			if (match.Success)
			{
				A_0 = A_0.Substring(0, match.Index);
			}
			return A_0;
		}

		// Token: 0x06004720 RID: 18208 RVA: 0x001D38CC File Offset: 0x001D1ACC
		internal static string <<EMPTY_NAME>>(string A_0)
		{
			int startat = 0;
			Match match = new Regex("[\\s]+from[\\s]+", RegexOptions.IgnoreCase).Match(A_0, startat);
			if (match.Success)
			{
				A_0 = A_0.Substring(match.Index + match.Length);
			}
			string[] array;
			if (A_0.StartsWith("("))
			{
				int num = 1;
				int num2 = A_0.Length - 1;
				for (int i = 1; i <= num2; i++)
				{
					if (Operators.CompareString(Conversions.ToString(A_0[i]), "(", true) == 0)
					{
						num++;
					}
					if (Operators.CompareString(Conversions.ToString(A_0[i]), ")", true) == 0)
					{
						num--;
					}
					if (num == 0)
					{
						string text = A_0.Substring(0, i + 1);
						if (A_0.Length > i + 1)
						{
							A_0 = A_0.Substring(i + 1).Trim();
							array = Regex.Split(A_0, "[\\s]+");
							if (array.Length > 1 && Operators.CompareString(array[0].ToLower(), "as", true) == 0)
							{
								return OooOOoOOo.o_.OOOo.(string.Concat(new string[]
								{
									text,
									" ",
									array[0],
									" ",
									array[1]
								}));
							}
							if (array.Length > 0)
							{
								string left = array[0].ToLower();
								if (Operators.CompareString(left, "where", true) != 0 && Operators.CompareString(left, "group", true) != 0 && Operators.CompareString(left, "order", true) != 0 && Operators.CompareString(left, "having", true) != 0 && Operators.CompareString(left, "inner", true) != 0 && Operators.CompareString(left, "left", true) != 0 && Operators.CompareString(left, "right", true) != 0 && Operators.CompareString(left, "full", true) != 0 && Operators.CompareString(left, "join", true) != 0)
								{
									return OooOOoOOo.o_.OOOo.(text + " " + array[0]);
								}
							}
						}
						return OooOOoOOo.o_.OOOo.(text.Trim());
					}
				}
			}
			array = Regex.Split(A_0, "[\\s]+");
			string result;
			if (array.Length >= 3 && Operators.CompareString(array[1], "as", true) == 0)
			{
				result = string.Concat(new string[]
				{
					array[0],
					" ",
					array[1],
					" ",
					array[2]
				});
			}
			else
			{
				if (array.Length >= 2)
				{
					string left2 = array[1];
					if (Operators.CompareString(left2, "where", true) == 0 || Operators.CompareString(left2, "group", true) == 0 || Operators.CompareString(left2, "order", true) == 0 || Operators.CompareString(left2, "having", true) == 0)
					{
						return array[0];
					}
				}
				match = new Regex("[\\s]+join[\\s]+", RegexOptions.IgnoreCase).Match(A_0);
				if (match.Success)
				{
					match = new Regex("[\\s]+on[\\s]+", RegexOptions.IgnoreCase).Match(A_0, match.Index + 1);
					if (match.Success)
					{
						startat = match.Index;
					}
				}
				MatchCollection matchCollection = new Regex("[\\s]+where[\\s]+", RegexOptions.IgnoreCase).Matches(A_0, startat);
				if (matchCollection.Count > 0)
				{
					if (A_0.IndexOf("FoxTempaX", StringComparison.Ordinal) > matchCollection[matchCollection.Count - 1].Index)
					{
						A_0 = A_0.Substring(0, matchCollection[0].Index);
					}
					else
					{
						A_0 = A_0.Substring(0, matchCollection[matchCollection.Count - 1].Index);
					}
				}
				match = new Regex("[\\s]+group[\\s]+by[\\s]+", RegexOptions.IgnoreCase).Match(A_0, startat);
				if (match.Success)
				{
					A_0 = A_0.Substring(0, match.Index);
				}
				match = new Regex("[\\s]+order[\\s]+by[\\s]+", RegexOptions.IgnoreCase).Match(A_0, startat);
				if (match.Success)
				{
					A_0 = A_0.Substring(0, match.Index);
				}
				result = A_0;
			}
			return result;
		}

		// Token: 0x06004721 RID: 18209 RVA: 0x001D3C94 File Offset: 0x001D1E94
		internal static string <<EMPTY_NAME>>(string A_0)
		{
			if (A_0.StartsWith("("))
			{
				string[] array = Regex.Split(A_0, "[\\s]+");
				string text = "";
				if (Operators.CompareString(array[0], "(select", true) == 0 || (array.Length > 1 && Operators.CompareString(array[1], "select", true) == 0))
				{
					string[] array2 = array;
					int i = 0;
					while (i < array2.Length)
					{
						if (Operators.CompareString(array2[i], "Row_Number()", true) == 0)
						{
							MatchCollection matchCollection = new Regex("[\\s]+where[\\s]+", RegexOptions.IgnoreCase).Matches(A_0);
							if (matchCollection.Count <= 0)
							{
								break;
							}
							text = A_0.Substring(0, matchCollection[matchCollection.Count - 1].Index);
							int num = A_0.LastIndexOf(")");
							if (num > 0)
							{
								text += A_0.Substring(num);
								break;
							}
							text = "";
							break;
						}
						else
						{
							checked
							{
								i++;
							}
						}
					}
					if (Operators.CompareString(text, "", true) > 0)
					{
						A_0 = text;
					}
				}
			}
			return A_0;
		}

		// Token: 0x06004722 RID: 18210 RVA: 0x001D3D88 File Offset: 0x001D1F88
		internal static string <<EMPTY_NAME>>(string A_0)
		{
			int num = OooOOoOOo.oOooo_.OO_0o0.(A_0);
			Match match = new Regex("[\\s]+where[\\s]+", RegexOptions.IgnoreCase).Match(A_0, num);
			if (match.Success)
			{
				A_0 = A_0.Substring(0, match.Index);
			}
			match = new Regex("\\s+top\\s\\d+\\s+(percent\\s+)*", RegexOptions.IgnoreCase).Match(A_0);
			if (match.Index < num)
			{
				A_0 = A_0.Substring(0, match.Index) + " " + A_0.Substring(match.Index + match.Length);
			}
			return A_0;
		}

		// Token: 0x06004723 RID: 18211 RVA: 0x001D3E10 File Offset: 0x001D2010
		internal static string <<EMPTY_NAME>>(string A_0)
		{
			Match match = new Regex("[\\s]+from[\\s]+", RegexOptions.IgnoreCase).Match(A_0);
			string result;
			if (match.Success)
			{
				int num = match.Index;
				match = new Regex("[\\s]+top[\\s]+", RegexOptions.IgnoreCase).Match(A_0);
				if (match.Success && match.Index < num)
				{
					result = A_0;
				}
				else
				{
					num = OooOOoOOo.oOooo_.OO_0o0.(A_0);
					match = new Regex("[\\s]+order[\\s]+by[\\s]+", RegexOptions.IgnoreCase).Match(A_0, num);
					if (match.Success)
					{
						A_0 = A_0.Substring(0, match.Index) + A_0.Substring(match.Index);
					}
					result = A_0;
				}
			}
			else
			{
				result = A_0;
			}
			return result;
		}

		// Token: 0x06004724 RID: 18212 RVA: 0x001D3EB0 File Offset: 0x001D20B0
		internal static string <<EMPTY_NAME>>(string A_0, Foxtable.Table A_1)
		{
			return OooOOoOOo.O0Oo.o_0.(A_0, A_1.DataTable);
		}

		// Token: 0x06004725 RID: 18213 RVA: 0x001D3EC0 File Offset: 0x001D20C0
		internal static string <<EMPTY_NAME>>(string A_0, DataTable A_1)
		{
			string text = OooOOoOOo.O.o__.(A_0, A_1);
			bool flag;
			if (Operators.CompareString(A_1.DataServer, "", true) > 0)
			{
				flag = (A_1.DataServerType == DataServerTypeEnum.Oracle);
			}
			else
			{
				flag = O__OO0__O.OO_.0oo00Oo0O_.(A_1.frd_Connection);
			}
			if (flag)
			{
				text = text.Replace("[", "\"").Replace("]", "\"");
			}
			string result;
			if (OooOOoOOo.oO__.o_0oo_O.(text.TrimStart(new char[]
			{
				'['
			}).TrimEnd(new char[]
			{
				']'
			})))
			{
				result = "(" + text + ")";
			}
			else if (text.StartsWith("[") && text.EndsWith("]"))
			{
				result = text;
			}
			else if (flag)
			{
				result = "\"" + text + "\"";
			}
			else if (text.IndexOf(".") >= 0)
			{
				result = text;
			}
			else
			{
				result = "[" + text + "]";
			}
			return result;
		}

		// Token: 0x06004726 RID: 18214 RVA: 0x001D3FB8 File Offset: 0x001D21B8
		internal static bool <<EMPTY_NAME>>(string A_0)
		{
			foreach (string value in new string[]
			{
				"[",
				"]",
				"(",
				")",
				"+",
				"-",
				"*",
				"/",
				"%",
				"^",
				"&",
				"|",
				"=",
				"\"",
				"'"
			})
			{
				if (A_0.IndexOf(value) >= 0)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06004727 RID: 18215 RVA: 0x001D406E File Offset: 0x001D226E
		internal static string <<EMPTY_NAME>>(string A_0, Foxtable.Table A_1)
		{
			return OooOOoOOo.O.o__.(A_0, A_1.DataTable);
		}

		// Token: 0x06004728 RID: 18216 RVA: 0x001D407C File Offset: 0x001D227C
		internal static string <<EMPTY_NAME>>(string A_0, DataTable A_1)
		{
			bool flag;
			if (Operators.CompareString(A_1.DataServer, "", true) > 0)
			{
				flag = (A_1.DataServerType == DataServerTypeEnum.Oracle);
			}
			else
			{
				flag = O__OO0__O.OO_.0oo00Oo0O_.(A_1.frd_Connection);
			}
			string result;
			if (A_1.DataCols.Contains(A_0) && Operators.CompareString(A_1.DataCols[A_0].Expression, "", true) > 0)
			{
				string text;
				Match match = Regex.Match(text = A_1.DataCols[A_0].Expression, "[[0-9a-zA-Z\\u4e00-\\u9fa5_]+]");
				while (Operators.CompareString(match.ToString(), "", true) != 0)
				{
					string text2 = match.ToString();
					string text3 = OooOOoOOo.O.o__.(text2.Trim(new char[]
					{
						'['
					}).Trim(new char[]
					{
						']'
					}), A_1);
					if (!OooOOoOOo.oO__.o_0oo_O.(text3))
					{
						text3 = "[" + text3 + "]";
					}
					else
					{
						text3 = "(" + text3 + ")";
					}
					text = text.Replace(text2, text3);
					match = match.NextMatch();
				}
				text = OooOOoOOo.O.o__.(A_1, text);
				result = text;
			}
			else if (A_1.frd_IsInnerTable)
			{
				result = A_0;
			}
			else
			{
				string text4;
				if (Operators.CompareString(A_1.DataServer, "", true) > 0)
				{
					text4 = A_1.HttpSelect;
				}
				else
				{
					text4 = A_1.frd_SelectCommandString;
				}
				Match match2 = new Regex("[\\s]+from[\\s\\[\\{]+", RegexOptions.IgnoreCase).Match(text4);
				if (match2.Success)
				{
					text4 = text4.Substring(0, match2.Index);
				}
				List<string> list = new List<string>();
				list.AddRange(Regex.Split(text4, "[\\s]+"));
				list.RemoveAt(0);
				if (Operators.CompareString(list[0], "All", true) == 0 || Operators.CompareString(list[0], "DISTINCT", true) == 0 || Operators.CompareString(list[0], "DISTINCTROW", true) == 0)
				{
					list.RemoveAt(0);
				}
				if (Operators.CompareString(list[0], "Top", true) == 0)
				{
					list.RemoveAt(0);
					list.RemoveAt(0);
					if (Operators.CompareString(list[0], "PERCENT", true) == 0)
					{
						list.RemoveAt(0);
					}
				}
				text4 = string.Join(" ", list.ToArray());
				string[] array = text4.Split(new char[]
				{
					','
				});
				int num = array.Length - 1;
				for (int i = 0; i <= num; i++)
				{
					string text5 = array[i].Trim(new char[]
					{
						' '
					});
					if (text5.IndexOf(" as ", StringComparison.CurrentCultureIgnoreCase) >= 0)
					{
						string text6 = text5.Substring(0, text5.IndexOf(" as ", StringComparison.CurrentCultureIgnoreCase)).Trim();
						string text7 = text5.Substring(text5.IndexOf(" as ", StringComparison.CurrentCultureIgnoreCase) + 4).Trim();
						bool flag2;
						if (Operators.CompareString(text7.Trim(), A_0, true) == 0)
						{
							flag2 = true;
						}
						else if (flag)
						{
							if (text7.EndsWith("\"" + A_0 + "\"", StringComparison.CurrentCultureIgnoreCase))
							{
								flag2 = true;
							}
						}
						else if (text7.EndsWith("[" + A_0 + "]", StringComparison.CurrentCultureIgnoreCase))
						{
							flag2 = true;
						}
						if (flag2)
						{
							string text8 = text6;
							int num2 = A_1.BaseTable.Columns.IndexOf(A_0);
							if (num2 > 0)
							{
								string columnName = A_1.BaseTable.Columns[num2 - 1].ColumnName;
								flag2 = false;
								for (int j = i - 1; j >= 0; j += -1)
								{
									text7 = array[j].Trim();
									if (Operators.CompareString(text7, columnName, true) == 0 || Operators.CompareString(text7, "*", true) == 0 || text7.EndsWith(".*"))
									{
										flag2 = true;
									}
									else if (text7.IndexOf(" as ", StringComparison.CurrentCultureIgnoreCase) >= 0)
									{
										flag2 = true;
									}
									else if (Operators.CompareString(text7.Trim(), columnName, true) == 0)
									{
										flag2 = true;
									}
									else if (flag)
									{
										if (text7.EndsWith("\"" + columnName + "\"", StringComparison.CurrentCultureIgnoreCase))
										{
											flag2 = true;
										}
									}
									else if (text7.EndsWith("[" + columnName + "]", StringComparison.CurrentCultureIgnoreCase))
									{
										flag2 = true;
									}
									if (flag2)
									{
										break;
									}
									text8 = array[j] + "," + text8;
								}
							}
							return text8;
						}
					}
					else
					{
						if (Operators.CompareString(text5, A_0, true) == 0)
						{
							return A_0;
						}
						if (text5.EndsWith("." + A_0))
						{
							return text5;
						}
						if (flag)
						{
							if (text5.EndsWith(".\"" + A_0 + "\"", StringComparison.CurrentCultureIgnoreCase))
							{
								return text5;
							}
							if (text5.EndsWith("\"" + A_0 + "\"", StringComparison.CurrentCultureIgnoreCase))
							{
								return text5;
							}
						}
						else
						{
							if (text5.EndsWith(".[" + A_0 + "]", StringComparison.CurrentCultureIgnoreCase))
							{
								return text5;
							}
							if (text5.EndsWith("[" + A_0 + "]", StringComparison.CurrentCultureIgnoreCase))
							{
								return text5;
							}
						}
					}
				}
				result = A_0;
			}
			return result;
		}

		// Token: 0x06004729 RID: 18217 RVA: 0x001D4588 File Offset: 0x001D2788
		internal static Dictionary<DataColumn, string> <<EMPTY_NAME>>(DataTable A_0)
		{
			Dictionary<DataColumn, string> dictionary = new Dictionary<DataColumn, string>();
			try
			{
				foreach (object obj in O00O0_oo_.o0._OO.().Relations)
				{
					DataRelation dataRelation = (DataRelation)obj;
					if (dataRelation.ParentTable == A_0)
					{
						try
						{
							foreach (object obj2 in dataRelation.ChildTable.Columns)
							{
								DataColumn dataColumn = (DataColumn)obj2;
								if (Operators.CompareString(dataColumn.Expression, "", true) > 0 && dataColumn.Expression.IndexOf("parent", StringComparison.CurrentCultureIgnoreCase) >= 0)
								{
									dictionary.Add(dataColumn, dataColumn.Expression);
									dataColumn.Expression = null;
								}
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
			return dictionary;
		}

		// Token: 0x0600472A RID: 18218 RVA: 0x001D4684 File Offset: 0x001D2884
		internal static void <<EMPTY_NAME>>(Dictionary<DataColumn, string> A_0)
		{
			try
			{
				foreach (DataColumn dataColumn in A_0.Keys)
				{
					dataColumn.Expression = A_0[dataColumn];
				}
			}
			finally
			{
				Dictionary<DataColumn, string>.KeyCollection.Enumerator enumerator;
				((IDisposable)enumerator).Dispose();
			}
		}

		// Token: 0x0600472B RID: 18219 RVA: 0x001D46E0 File Offset: 0x001D28E0
		internal static List<string> <<EMPTY_NAME>>(DataTable A_0, string A_1, string A_2, string A_3)
		{
			return new List<string>(OooOOoOOo.o0oo.0O00_o.(A_0, A_1, A_2, A_3));
		}

		// Token: 0x0600472C RID: 18220 RVA: 0x001D46F0 File Offset: 0x001D28F0
		internal static HashSet<string> <<EMPTY_NAME>>(DataTable A_0, string A_1, string A_2, string A_3)
		{
			int ndx = A_0.Columns.IndexOf(A_3);
			HashSet<string> hashSet = new HashSet<string>();
			if (Operators.CompareString(A_2, "", true) == 0)
			{
				A_2 = A_3;
			}
			DataView dataView = new DataView(A_0, A_1, A_2, DataViewRowState.CurrentRows);
			HashSet<string> result;
			if (dataView.Count == 0)
			{
				result = hashSet;
			}
			else if (Operators.CompareString(A_2, A_3, true) == 0)
			{
				string text = dataView[0][ndx].ToString();
				hashSet.Add(text);
				int num = dataView.Count - 1;
				for (int i = 1; i <= num; i++)
				{
					string text2 = dataView[i][ndx].ToString();
					if (Operators.CompareString(text, text2, true) != 0)
					{
						hashSet.Add(text2);
						text = text2;
					}
				}
				result = hashSet;
			}
			else
			{
				int num2 = dataView.Count - 1;
				for (int j = 0; j <= num2; j++)
				{
					string text2 = dataView[j][ndx].ToString();
					hashSet.Add(text2);
				}
				result = hashSet;
			}
			return result;
		}

		// Token: 0x0600472D RID: 18221 RVA: 0x001D47F4 File Offset: 0x001D29F4
		internal static List<string[]> <<EMPTY_NAME>>(DataTable A_0, string A_1, string A_2, params string[] A_3)
		{
			Operators.CompareString(A_2, "", true);
			string text = A_2;
			if (Operators.CompareString(text, "", true) == 0)
			{
				foreach (string str in A_3)
				{
					if (Operators.CompareString(text, "", true) > 0)
					{
						text += ",";
					}
					text += str;
				}
			}
			List<string[]> list = new List<string[]>();
			DataView dataView = new DataView(A_0, A_1, text, DataViewRowState.CurrentRows);
			List<string[]> result;
			if (dataView.Count == 0)
			{
				result = list;
			}
			else
			{
				int num = A_3.Length - 1;
				int[] array = new int[num + 1];
				string[] array2 = new string[num + 1];
				int num2 = num;
				for (int j = 0; j <= num2; j++)
				{
					array[j] = A_0.Columns.IndexOf(A_3[j]);
				}
				HashSet<string> hashSet = new HashSet<string>();
				int num3 = dataView.Count - 1;
				for (int k = 0; k <= num3; k++)
				{
					string text2 = "";
					array2 = (string[])Array.CreateInstance(typeof(string), A_3.Length);
					int num4 = num;
					for (int l = 0; l <= num4; l++)
					{
						array2[l] = dataView[k][array[l]].ToString();
						text2 = text2 + "," + array2[l];
					}
					int count = hashSet.Count;
					hashSet.Add(text2);
					if (count < hashSet.Count)
					{
						list.Add(array2);
					}
				}
				result = list;
			}
			return result;
		}

		// Token: 0x0600472E RID: 18222 RVA: 0x001D4976 File Offset: 0x001D2B76
		public static void <<EMPTY_NAME>>(DataTable A_0, string A_1, DataTable A_2, string A_3)
		{
			OooOOoOOo.oooOoo.Oo.(A_0, new string[]
			{
				A_1
			}, A_2, new string[]
			{
				A_3
			});
		}

		// Token: 0x0600472F RID: 18223 RVA: 0x001D4994 File Offset: 0x001D2B94
		public static void <<EMPTY_NAME>>(DataTable A_0, string[] A_1, DataTable A_2, string[] A_3)
		{
			string text = "";
			int num = A_1.Length - 1;
			for (int i = 0; i <= num; i++)
			{
				text = text + ",[" + A_1[i] + "]";
			}
			text = text.Trim(new char[]
			{
				','
			});
			DataView dataView = new DataView(A_0, "", text, DataViewRowState.CurrentRows);
			object[] array = new object[A_1.Length - 1 + 1];
			Dictionary<DataRow, DataRow> dictionary = new Dictionary<DataRow, DataRow>();
			try
			{
				foreach (object obj in A_2.Rows)
				{
					DataRow dataRow = (DataRow)obj;
					int num2 = A_3.Length - 1;
					for (int j = 0; j <= num2; j++)
					{
						array[j] = RuntimeHelpers.GetObjectValue(dataRow[A_3[j]]);
					}
					int num3 = dataView.Find(array);
					if (num3 < 0)
					{
						DataRow dataRow2 = A_0.NewRow();
						int num4 = A_1.Length - 1;
						for (int k = 0; k <= num4; k++)
						{
							dataRow2[A_1[k]] = RuntimeHelpers.GetObjectValue(array[k]);
						}
						A_0.Rows.Add(dataRow2);
						dictionary.Add(dataRow2, dataRow);
					}
					else
					{
						dictionary.Add(dataView[num3].Row, dataRow);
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
			List<string> list = new List<string>();
			try
			{
				foreach (object obj2 in A_2.Columns)
				{
					DataColumn dataColumn = (DataColumn)obj2;
					bool flag = false;
					int num5 = A_3.Length - 1;
					for (int l = 0; l <= num5; l++)
					{
						if (Operators.CompareString(A_3[l], dataColumn.ColumnName, true) == 0)
						{
							flag = true;
							break;
						}
					}
					if (!flag)
					{
						if (A_0.Columns.Contains(dataColumn.ColumnName))
						{
							int num6 = 0;
							do
							{
								num6++;
							}
							while (A_0.Columns.Contains(dataColumn.ColumnName + Conversions.ToString(num6)));
							dataColumn.ColumnName += Conversions.ToString(num6);
						}
						A_0.Columns.Add(dataColumn.ColumnName, dataColumn.DataType);
						if (dataColumn.DataType == typeof(string))
						{
							A_0.Columns[dataColumn.ColumnName].MaxLength = dataColumn.MaxLength;
						}
						A_0.Columns[dataColumn.ColumnName].Caption = dataColumn.Caption;
						list.Add(dataColumn.ColumnName);
					}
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
			try
			{
				foreach (DataRow dataRow3 in dictionary.Keys)
				{
					DataRow dataRow4 = dictionary[dataRow3];
					try
					{
						foreach (string columnName in list)
						{
							dataRow3[columnName] = RuntimeHelpers.GetObjectValue(dataRow4[columnName]);
						}
					}
					finally
					{
						List<string>.Enumerator enumerator4;
						((IDisposable)enumerator4).Dispose();
					}
				}
			}
			finally
			{
				Dictionary<DataRow, DataRow>.KeyCollection.Enumerator enumerator3;
				((IDisposable)enumerator3).Dispose();
			}
		}

		// Token: 0x06004730 RID: 18224 RVA: 0x001D4D24 File Offset: 0x001D2F24
		internal static bool <<EMPTY_NAME>>(string A_0, string A_1)
		{
			try
			{
				foreach (object obj in O00O0_oo_.o0._OO.().Relations)
				{
					DataRelation dataRelation = (DataRelation)obj;
					if (dataRelation.ParentTable != dataRelation.ChildTable && Operators.CompareString(dataRelation.ChildTable.TableName, A_0, true) == 0)
					{
						Operators.CompareString(dataRelation.ParentTable.TableName, A_1, true);
						if (OooOOoOOo.OoO___._O0.(dataRelation, A_1))
						{
							return true;
						}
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
			return false;
		}

		// Token: 0x06004731 RID: 18225 RVA: 0x001D4DC4 File Offset: 0x001D2FC4
		private static bool <<EMPTY_NAME>>(DataRelation A_0, string A_1)
		{
			try
			{
				foreach (object obj in O00O0_oo_.o0._OO.().Relations)
				{
					DataRelation dataRelation = (DataRelation)obj;
					if (dataRelation.ParentTable != dataRelation.ChildTable && dataRelation.ChildTable == A_0.ParentTable)
					{
						if (Operators.CompareString(dataRelation.ParentTable.TableName, A_1, true) == 0)
						{
							return true;
						}
						if (OooOOoOOo.OoO___._O0.(dataRelation, A_1))
						{
							return true;
						}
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
			return false;
		}

		// Token: 0x06004732 RID: 18226 RVA: 0x001D4E64 File Offset: 0x001D3064
		internal static string <<EMPTY_NAME>>(JoinTableProperty A_0)
		{
			SQLJoinTableBuilder sqljoinTableBuilder = new SQLJoinTableBuilder("temptable", A_0.BaseTable);
			sqljoinTableBuilder.Filter = A_0.Filter;
			sqljoinTableBuilder.Order = A_0.Order;
			sqljoinTableBuilder.Top = A_0.Top;
			sqljoinTableBuilder.Distinct = A_0.Distinct;
			checked
			{
				if (Operators.CompareString(A_0.LinkTables, "", true) > 0)
				{
					string[] array = A_0.LinkTables.Split(new char[]
					{
						'\n'
					});
					for (int i = 0; i < array.Length; i++)
					{
						string[] array2 = array[i].Split(new char[]
						{
							'\t'
						});
						if (Operators.CompareString(array2[0], "", true) > 0 && Operators.CompareString(array2[1], "", true) > 0 && Operators.CompareString(array2[2], "", true) > 0 && Operators.CompareString(array2[3], "", true) > 0)
						{
							string[] leftCol = array2[1].Split(new char[]
							{
								','
							}, StringSplitOptions.RemoveEmptyEntries);
							string[] rightCol = array2[3].Split(new char[]
							{
								','
							}, StringSplitOptions.RemoveEmptyEntries);
							sqljoinTableBuilder.AddTable(array2[0], leftCol, array2[2], rightCol, (JoinModeEnum)Conversions.ToInteger(Enum.Parse(typeof(JoinModeEnum), array2[4])));
						}
					}
				}
				if (Operators.CompareString(A_0.Columns, "", true) > 0)
				{
					string[] array3 = A_0.Columns.Split(new char[]
					{
						'\n'
					});
					for (int j = 0; j < array3.Length; j++)
					{
						string[] array4 = array3[j].Split(new char[]
						{
							'\t'
						});
						if (Operators.CompareString(array4[1], "", true) > 0)
						{
							if (Operators.CompareString(array4[2], "1", true) == 0)
							{
								sqljoinTableBuilder.AddExp(array4[1], array4[0], true);
							}
							else
							{
								sqljoinTableBuilder.AddExp(array4[1], array4[0], false);
							}
						}
						else if (Operators.CompareString(array4[2], "1", true) == 0)
						{
							sqljoinTableBuilder.AddCols(new object[]
							{
								array4[0],
								true
							});
						}
						else
						{
							sqljoinTableBuilder.AddCols(new object[]
							{
								array4[0],
								false
							});
						}
					}
				}
				return sqljoinTableBuilder.BuildSql();
			}
		}

		// Token: 0x06004733 RID: 18227 RVA: 0x001D5098 File Offset: 0x001D3298
		internal static DataServerTypeEnum <<EMPTY_NAME>>(OleDbConnection A_0)
		{
			string provider = A_0.Provider;
			DataServerTypeEnum result;
			if (provider.StartsWith("Microsoft.Jet.OLEDB.4.0", StringComparison.CurrentCultureIgnoreCase) || provider.StartsWith("Microsoft.ACE.OLEDB.12.0", StringComparison.CurrentCultureIgnoreCase))
			{
				result = DataServerTypeEnum.Access;
			}
			else if (O__OO0__O.oO_OO0.OOoOO.(A_0))
			{
				result = DataServerTypeEnum.SqlServer;
			}
			else if (O__OO0__O.OO_.0oo00Oo0O_.(A_0))
			{
				result = DataServerTypeEnum.Oracle;
			}
			return result;
		}

		// Token: 0x06004734 RID: 18228 RVA: 0x001D50E8 File Offset: 0x001D32E8
		internal static List<string> <<EMPTY_NAME>>(DataRow A_0, DataCol A_1, FTPClient A_2, string A_3)
		{
			List<string> list = new List<string>();
			BeforeAddFileEventArgs beforeAddFileEventArgs = new BeforeAddFileEventArgs(A_1.DataTable, A_0, A_1);
			string a_ = "BeforeAddFile";
			O00O0_oo_.OOoo0_00.O0o_O.(A_1.DataTable.O.O00_O., a_, new object[]
			{
				beforeAddFileEventArgs
			}, false, A_1.DataTable.Name, false);
			List<string> result;
			if (beforeAddFileEventArgs.Cancel)
			{
				result = list;
			}
			else
			{
				if (A_1.DataTable.GlobalHandler.BeforeAddFile)
				{
					O00O0_oo_.OOoo0_00.O0o_O.(O00O0_oo_.O___.O_0OoO., a_, new object[]
					{
						beforeAddFileEventArgs
					}, false, "全局表事件", false);
				}
				if (beforeAddFileEventArgs.Cancel)
				{
					result = list;
				}
				else
				{
					if (A_2 == null)
					{
						OpenFileDialog openFileDialog = new OpenFileDialog();
						try
						{
							if (Operators.CompareString(beforeAddFileEventArgs.Path, "", true) > 0)
							{
								openFileDialog.InitialDirectory = beforeAddFileEventArgs.Path.Replace("/", "\\");
							}
							else if (Operators.CompareString(A_1.LastFolder, "", true) > 0 && OO_00oOO.FileSys.DirectoryExists(A_1.LastFolder))
							{
								openFileDialog.InitialDirectory = A_1.LastFolder;
							}
							else if (Operators.CompareString(A_1.SourceFolder, "", true) > 0 && OO_00oOO.FileSys.DirectoryExists(A_1.SourceFolder))
							{
								openFileDialog.InitialDirectory = A_1.SourceFolder;
							}
							else if (Operators.CompareString(A_1.DefaultFolder, "", true) > 0)
							{
								string text = A_1.DefaultFolder;
								if (Operators.CompareString(text.Substring(1, 1), ":", true) != 0 && !text.StartsWith("\\\\"))
								{
									text = OO_00oOO.ProjectPath + "Attachments\\" + text.Trim(new char[]
									{
										'\\'
									});
								}
								if (OO_00oOO.FileSys.DirectoryExists(text))
								{
									openFileDialog.InitialDirectory = text;
								}
							}
							openFileDialog.Multiselect = true;
							if (Operators.CompareString(A_3, "", true) == 0)
							{
								openFileDialog.Filter = A_1.FileFilter;
							}
							else
							{
								openFileDialog.Filter = A_3;
							}
						}
						catch (Exception a_2)
						{
							O0_0_O__.o0OOo__._o.(a_2, "");
						}
						if (openFileDialog.ShowDialog() == DialogResult.OK)
						{
							A_1.LastFolder = OO_00oOO.FileSys.GetParentPath(openFileDialog.FileName);
							foreach (string text2 in openFileDialog.FileNames)
							{
								text2 = O0_0_O__.oO_0.o0o0o.(text2, A_0, A_1);
								list.Add(text2);
							}
						}
					}
					else
					{
						List<string> list2;
						if (Operators.CompareString(beforeAddFileEventArgs.Path, "", true) > 0)
						{
							list2 = A_2.SelectFile(beforeAddFileEventArgs.Path.Replace("\\", "/"));
						}
						else
						{
							list2 = A_2.SelectFile();
						}
						if (list2 != null)
						{
							list = list2;
						}
					}
					result = list;
				}
			}
			return result;
		}

		// Token: 0x06004735 RID: 18229 RVA: 0x001D53B8 File Offset: 0x001D35B8
		internal static string <<EMPTY_NAME>>(DataRow A_0, DataCol A_1, FTPClient A_2, string A_3)
		{
			BeforeAddFileEventArgs beforeAddFileEventArgs = new BeforeAddFileEventArgs(A_1.DataTable, A_0, A_1, true);
			string a_ = "BeforeAddFile";
			O00O0_oo_.OOoo0_00.O0o_O.(A_1.DataTable.O.O00_O., a_, new object[]
			{
				beforeAddFileEventArgs
			}, false, A_1.DataTable.Name, false);
			string result;
			if (beforeAddFileEventArgs.Cancel)
			{
				result = "";
			}
			else
			{
				if (A_1.DataTable.GlobalHandler.BeforeAddFile)
				{
					O00O0_oo_.OOoo0_00.O0o_O.(O00O0_oo_.O___.O_0OoO., a_, new object[]
					{
						beforeAddFileEventArgs
					}, false, "全局表事件", false);
				}
				if (beforeAddFileEventArgs.Cancel)
				{
					result = "";
				}
				else
				{
					if (A_2 == null)
					{
						FolderBrowserDialog folderBrowserDialog = new FolderBrowserDialog();
						if (folderBrowserDialog.ShowDialog() == DialogResult.OK)
						{
							string text = folderBrowserDialog.SelectedPath;
							string text2;
							if (Operators.CompareString(A_1.DefaultFolder, "", true) > 0)
							{
								text2 = A_1.DefaultFolder;
								if (Operators.CompareString(text2.Substring(1, 1), ":", true) != 0 && !text2.StartsWith("\\\\"))
								{
									text2 = OO_00oOO.ProjectPath + "Attachments\\" + text2.Trim(new char[]
									{
										'\\'
									});
								}
							}
							else
							{
								text2 = OO_00oOO.ProjectPath + "Attachments\\";
							}
							if (Operators.CompareString(text.TrimEnd(new char[]
							{
								'\\'
							}) + "\\", text2.TrimEnd(new char[]
							{
								'\\'
							}) + "\\", true) == 0)
							{
								text = "\\";
							}
							else if (text.StartsWith(text2, StringComparison.CurrentCultureIgnoreCase))
							{
								text = text.Substring(text2.Length).Trim(new char[]
								{
									'\\'
								});
							}
							return "[" + text + "]";
						}
					}
					else
					{
						string text3;
						if (Operators.CompareString(beforeAddFileEventArgs.Path, "", true) > 0)
						{
							text3 = A_2.SelectFolder(beforeAddFileEventArgs.Path);
						}
						else
						{
							text3 = A_2.SelectFolder();
						}
						if (Operators.CompareString(text3, "", true) > 0)
						{
							return "[" + text3 + "]";
						}
					}
					result = "";
				}
			}
			return result;
		}

		// Token: 0x06004736 RID: 18230 RVA: 0x001D55D0 File Offset: 0x001D37D0
		internal static bool <<EMPTY_NAME>>(DataRow A_0, DataCol A_1, string A_2)
		{
			BeforeDeleteFileEventArgs beforeDeleteFileEventArgs = new BeforeDeleteFileEventArgs(A_1.DataTable, A_0, A_1, A_2);
			string a_ = "BeforeDeleteFile";
			O00O0_oo_.OOoo0_00.O0o_O.(A_1.DataTable.O.O00_O., a_, new object[]
			{
				beforeDeleteFileEventArgs
			}, false, A_1.DataTable.Name, false);
			bool result;
			if (beforeDeleteFileEventArgs.Cancel)
			{
				result = false;
			}
			else
			{
				if (A_1.DataTable.GlobalHandler.BeforeDeleteFile)
				{
					O00O0_oo_.OOoo0_00.O0o_O.(O00O0_oo_.O___.O_0OoO., a_, new object[]
					{
						beforeDeleteFileEventArgs
					}, false, "全局表事件", false);
				}
				if (beforeDeleteFileEventArgs.Cancel)
				{
					result = false;
				}
				else if (A_2.StartsWith("[") && A_2.EndsWith("]"))
				{
					result = true;
				}
				else
				{
					bool flag;
					if (beforeDeleteFileEventArgs.HaveSetDeleteMode)
					{
						flag = beforeDeleteFileEventArgs.DeleteLocalFile;
					}
					else
					{
						DialogResult dialogResult = O0_0_O__.oO.oO_o__.(A_1);
						if (dialogResult == DialogResult.Yes)
						{
							flag = true;
						}
						else if (dialogResult == DialogResult.Cancel)
						{
							return false;
						}
					}
					if (flag)
					{
						A_1.Oo_o.O0.(A_2);
					}
					result = true;
				}
			}
			return result;
		}

		// Token: 0x06004737 RID: 18231 RVA: 0x001D56C0 File Offset: 0x001D38C0
		internal static void <<EMPTY_NAME>>(DataRow A_0, DataCol A_1, FTPClient A_2, string A_3, bool A_4)
		{
			string text = OooOOoOOo.OoO___._O0.(A_0, A_1, A_2, A_3, A_4);
			if (Operators.CompareString(text, "", true) > 0)
			{
				SaveFileDialog saveFileDialog = new SaveFileDialog();
				saveFileDialog.FileName = OO_00oOO.FileSys.GetName(text);
				saveFileDialog.Filter = Path.GetExtension(text).Trim(new char[]
				{
					'.'
				}) + "|*" + Path.GetExtension(text);
				if (saveFileDialog.ShowDialog() == DialogResult.OK)
				{
					OO_00oOO.FileSys.CopyFile(text, saveFileDialog.FileName, true);
				}
			}
		}

		// Token: 0x06004738 RID: 18232 RVA: 0x001D5748 File Offset: 0x001D3948
		internal static bool <<EMPTY_NAME>>(DataRow A_0, DataCol A_1, FTPClient A_2, string A_3, bool A_4)
		{
			string text = OooOOoOOo.OoO___._O0.(A_0, A_1, A_2, A_3, A_4);
			if (Operators.CompareString(text, "", true) > 0)
			{
				try
				{
					Process.Start(text);
					return true;
				}
				catch (Exception a_)
				{
					O0_0_O__.o0OOo__._o.(a_, "");
				}
			}
			return false;
		}

		// Token: 0x06004739 RID: 18233 RVA: 0x001D57A8 File Offset: 0x001D39A8
		internal static string <<EMPTY_NAME>>(DataRow A_0, DataCol A_1, FTPClient A_2, string A_3, bool A_4)
		{
			BeforeOpenFileEventArgs beforeOpenFileEventArgs = new BeforeOpenFileEventArgs(A_1.DataTable, A_0, A_1, A_3, A_4);
			string a_ = "BeforeOpenFile";
			O00O0_oo_.OOoo0_00.O0o_O.(A_1.DataTable.O.O00_O., a_, new object[]
			{
				beforeOpenFileEventArgs
			}, false, A_1.DataTable.Name, false);
			string result;
			if (beforeOpenFileEventArgs.Cancel)
			{
				result = "";
			}
			else
			{
				if (A_1.DataTable.GlobalHandler.BeforeOpenFile)
				{
					O00O0_oo_.OOoo0_00.O0o_O.(O00O0_oo_.O___.O_0OoO., a_, new object[]
					{
						beforeOpenFileEventArgs
					}, false, "全局表事件", false);
				}
				if (beforeOpenFileEventArgs.Cancel)
				{
					result = "";
				}
				else
				{
					A_3 = beforeOpenFileEventArgs.FileName;
					if (A_2 == null)
					{
						A_3 = A_3.Replace("/", "\\");
						if (A_3.StartsWith("[") && A_3.EndsWith("]"))
						{
							string text = A_3.Substring(1);
							text = text.Substring(0, text.Length - 1);
							text = text.Trim();
							if (Operators.CompareString(text, "", true) == 0 || text.Length == 1 || (!text.StartsWith("\\\\") && Operators.CompareString(text.Substring(1, 1), ":", true) != 0))
							{
								text = text.Trim(new char[]
								{
									'\\'
								});
								if (Operators.CompareString(text, "", true) == 0)
								{
									text = OO_00oOO.ProjectPath + "Attachments\\";
								}
								else if (Operators.CompareString(A_1.DefaultFolder, "", true) > 0)
								{
									text = A_1.DefaultFolder.Trim(new char[]
									{
										'\\'
									}) + "\\" + text;
									if (Operators.CompareString(text.Substring(1, 1), ":", true) != 0 && !text.StartsWith("\\\\"))
									{
										text = OO_00oOO.ProjectPath + "Attachments\\" + text;
									}
								}
								else
								{
									text = OO_00oOO.ProjectPath + "Attachments\\" + text;
								}
							}
							if (OO_00oOO.FileSys.DirectoryExists(text))
							{
								Process.Start(text);
							}
							else
							{
								MessageBox.Show("未找到以下目录:\r\n" + text, "提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
							}
							return "";
						}
						if (Operators.CompareString(A_3.Substring(1, 1), ":", true) != 0 && !A_3.StartsWith("\\\\"))
						{
							if (Operators.CompareString(A_1.DefaultFolder, "", true) > 0)
							{
								A_3 = A_1.DefaultFolder.TrimEnd(new char[]
								{
									'\\'
								}) + "\\" + A_3;
								if (Operators.CompareString(A_3.Substring(1, 1), ":", true) != 0 && !A_3.StartsWith("\\\\"))
								{
									A_3 = OO_00oOO.ProjectPath + "Attachments\\" + A_3.Trim(new char[]
									{
										'\\'
									});
								}
							}
							else
							{
								A_3 = O0_0_O__.oo_0._0.(A_3);
							}
						}
						if (OO_00oOO.FileSys.FileExists(A_3))
						{
							return A_3;
						}
						MessageBox.Show("未找到以下文件：\r\n" + beforeOpenFileEventArgs.FileName, "提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
					}
					else
					{
						A_3 = A_3.Replace("\\", "/");
						if (A_3.StartsWith("[") && A_3.EndsWith("]"))
						{
							string text2 = A_3.Substring(1);
							text2 = text2.Substring(0, text2.Length - 1);
							A_2.OpenManager(text2);
							return "";
						}
						string fileName = beforeOpenFileEventArgs.FileName;
						string text3 = OO_00oOO.ProjectPath + "RemoteFiles\\" + fileName.Replace("/", "\\").Trim(new char[]
						{
							'\\'
						});
						if (O00O0_oo_.o0_.0..Contains(fileName.ToLower()))
						{
							MessageBox.Show("其它进程正在下载此文件。", "提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
							return "";
						}
						bool flag;
						if (A_2 != null && beforeOpenFileEventArgs.AutoUpdate && OO_00oOO.FileSys.FileExists(text3) && !A_2.o_O0oo.O___0.(fileName, text3))
						{
							flag = true;
						}
						if ((!OO_00oOO.FileSys.FileExists(text3) || flag) && new O\u3002O\u3002(A_2, fileName, text3).ShowDialog() == DialogResult.Cancel)
						{
							return "";
						}
						if (OO_00oOO.FileSys.FileExists(text3))
						{
							return text3;
						}
					}
					result = "";
				}
			}
			return result;
		}

		// Token: 0x0600473A RID: 18234 RVA: 0x001D5BE8 File Offset: 0x001D3DE8
		internal static string <<EMPTY_NAME>>()
		{
			if (Operators.CompareString(OooOOoOOo.o._00., O00O0_oo_.O.oO__o.(), true) != 0)
			{
				OooOOoOOo.o._00. = O00O0_oo_.O.oO__o.();
				OooOOoOOo.O.Oo0. = OooOOoOOo.o._00.;
				OooOOoOOo.O.Oo0. = o_0_oOO__.oO._0o_O0oOo.(OooOOoOOo.O.Oo0.);
				OooOOoOOo.O.Oo0. = OooOOoOOo.O.Oo0..Substring(0, 6);
			}
			return OooOOoOOo.O.Oo0.;
		}

		// Token: 0x0600473B RID: 18235 RVA: 0x001D5C40 File Offset: 0x001D3E40
		internal static DataCol <<EMPTY_NAME>>(string A_0)
		{
			int num = A_0.LastIndexOf(".");
			if (num > 0)
			{
				string text = A_0.Substring(0, num);
				string text2 = A_0.Substring(num + 1);
				if (Operators.CompareString(text, "", true) > 0 && Operators.CompareString(text2, "", true) > 0 && OO_00oOO.Tables.get_Contains(text) && OO_00oOO.Tables[text].Cols.Contains(text2))
				{
					return OO_00oOO.Tables[text].Cols[text2].DataCol;
				}
			}
			return null;
		}

		// Token: 0x0600473C RID: 18236 RVA: 0x001D5CD4 File Offset: 0x001D3ED4
		internal static bool <<EMPTY_NAME>>(string A_0)
		{
			string text = "";
			if (OO_00oOO.DataTables.Contains("DataTableName"))
			{
				text = OO_00oOO.DataTables[A_0].Developer;
			}
			else
			{
				O00O0_oo_.DeveloperValider developerValider = new O00O0_oo_.DeveloperValider();
				DataRow dataRow = O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.O.__o__oOo.()].Rows.Find(new object[]
				{
					A_0,
					""
				});
				if (dataRow != null)
				{
					O__OO0__O.oO_OO0.OOoOO.(developerValider, Conversions.ToString(dataRow["Config"]), '\v');
					text = developerValider.Developer;
				}
			}
			bool result;
			if (Operators.CompareString(text, "", true) > 0 && OO_00oOO.User.Type != UserTypeEnum.Developer && Operators.CompareString(OO_00oOO.User.Name, text, true) != 0)
			{
				MessageBox.Show("此表的责任设计者为\"" + text + "\", 请不要越权设计!", "提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
				result = false;
			}
			else
			{
				result = true;
			}
			return result;
		}

		// Token: 0x0600473D RID: 18237 RVA: 0x001D5DB8 File Offset: 0x001D3FB8
		internal static void <<EMPTY_NAME>>(string A_0, string A_1, string A_2, string A_3)
		{
			if (OooOOoOOo.o._00. == null)
			{
				Interlocked.CompareExchange<StaticLocalInitFlag>(ref OooOOoOOo.o._00., new StaticLocalInitFlag(), null);
			}
			bool flag = false;
			try
			{
				Monitor.Enter(OooOOoOOo.o._00., ref flag);
				if (OooOOoOOo.o._00..State == 0)
				{
					OooOOoOOo.o._00..State = 2;
					OooOOoOOo.o._00. = null;
				}
				else if (OooOOoOOo.o._00..State == 2)
				{
					throw new IncompleteInitialization();
				}
			}
			finally
			{
				OooOOoOOo.o._00..State = 1;
				if (flag)
				{
					Monitor.Exit(OooOOoOOo.o._00.);
				}
			}
			if (OooOOoOOo.O.Oo0. == null)
			{
				Interlocked.CompareExchange<StaticLocalInitFlag>(ref OooOOoOOo.O.Oo0., new StaticLocalInitFlag(), null);
			}
			bool flag2 = false;
			try
			{
				Monitor.Enter(OooOOoOOo.O.Oo0., ref flag2);
				if (OooOOoOOo.O.Oo0..State == 0)
				{
					OooOOoOOo.O.Oo0..State = 2;
					OooOOoOOo.o._00. = null;
				}
				else if (OooOOoOOo.O.Oo0..State == 2)
				{
					throw new IncompleteInitialization();
				}
			}
			finally
			{
				OooOOoOOo.O.Oo0..State = 1;
				if (flag2)
				{
					Monitor.Exit(OooOOoOOo.O.Oo0.);
				}
			}
			if (Operators.CompareString(OooOOoOOo.o0OOOO.0O_0_o_., OO_00oOO.ProjectFile, true) != 0)
			{
				OooOOoOOo.o0OOOO.0O_0_o_. = OO_00oOO.ProjectFile;
				string text = OO_00oOO.ProjectPath + "RemoteFiles\\_foxdownloadinfo.mdb";
				if (!OO_00oOO.FileSys.FileExists(text))
				{
					CatalogClass catalogClass = new CatalogClass();
					ADOX.Table table = new TableClass();
					Guid.NewGuid().ToString();
					((_Catalog)catalogClass).Create(OooOOoOOo.oo0OOooO0_o0._.(text));
					table = new TableClass();
					table.Name = "Files";
					table.Columns.Append("remfile", ADOX.DataTypeEnum.adVarWChar, 255);
					table.Columns.Append("remtime", ADOX.DataTypeEnum.adVarWChar, 24);
					table.Columns.Append("remsize", ADOX.DataTypeEnum.adVarWChar, 24);
					table.Columns.Append("loctime", ADOX.DataTypeEnum.adVarWChar, 24);
					((_Catalog)catalogClass).Tables.Append(table);
					((Connection)((_Catalog)catalogClass).ActiveConnection).Close();
				}
				OooOOoOOo.o._00. = new OleDbConnection(OooOOoOOo.o00OOO0.o_.(text));
				OooOOoOOo.o._00. = new OleDbCommand("", OooOOoOOo.o._00.);
			}
			OooOOoOOo.o._00..Open();
			OooOOoOOo.o._00..CommandText = "Select Count(*) From [Files] Where [remfile] = '" + A_0 + "'";
			if (Conversions.ToInteger(OooOOoOOo.o._00..ExecuteScalar()) == 0)
			{
				OooOOoOOo.o._00..CommandText = string.Concat(new string[]
				{
					"Insert Into [Files] ([remfile],[remtime],[remsize],[loctime]) Values('",
					A_0,
					"','",
					A_1,
					"','",
					A_2,
					"', '",
					A_3,
					"')"
				});
			}
			else
			{
				OooOOoOOo.o._00..CommandText = string.Concat(new string[]
				{
					"Update [Files] Set [remtime] = '",
					A_1,
					"', [remsize] = '",
					A_2,
					"',[locTime] = '",
					A_3,
					"' Where [remfile] = '",
					A_0,
					"'"
				});
			}
			OooOOoOOo.o._00..ExecuteNonQuery();
			OooOOoOOo.o._00..Close();
		}

		// Token: 0x0600473E RID: 18238 RVA: 0x001D60CC File Offset: 0x001D42CC
		internal static bool <<EMPTY_NAME>>(Foxtable.Table A_0)
		{
			if (A_0.AllowBackEndFilter && !A_0.IsRelation && A_0.DataTable.SourceType > 0)
			{
				if (A_0.Cols[A_0.ColSel].DataCol.IsTemporary)
				{
					string expression = A_0.Cols[A_0.ColSel].DataCol.Expression;
					if (Operators.CompareString(expression, "", true) == 0)
					{
						return false;
					}
					if (expression.IndexOf("trim(", StringComparison.CurrentCultureIgnoreCase) >= 0)
					{
						return false;
					}
					if (expression.IndexOf("convert", StringComparison.CurrentCultureIgnoreCase) >= 0)
					{
						return false;
					}
					if (expression.IndexOf("Parent(", StringComparison.CurrentCultureIgnoreCase) >= 0)
					{
						return false;
					}
					if (expression.IndexOf("Parent.", StringComparison.CurrentCultureIgnoreCase) >= 0)
					{
						return false;
					}
					if (expression.IndexOf("Child(", StringComparison.CurrentCultureIgnoreCase) >= 0)
					{
						return false;
					}
					if (expression.IndexOf("Child.", StringComparison.CurrentCultureIgnoreCase) >= 0)
					{
						return false;
					}
					if ((O__OO0__O.OO_.0oo00Oo0O_.(A_0.DataTable.frd_Connection) || O__OO0__O.oO_OO0.OOoOO.(A_0.DataTable.frd_Connection)) && expression.IndexOf("iif(", StringComparison.CurrentCultureIgnoreCase) >= 0)
					{
						return false;
					}
				}
				if (Operators.CompareString(A_0.DataTable.LoadTop, "", true) > 0)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x0600473F RID: 18239 RVA: 0x001D6230 File Offset: 0x001D4430
		internal static string <<EMPTY_NAME>>(DataTable A_0, string A_1)
		{
			if (O__OO0__O.OO_.0oo00Oo0O_.(A_0.frd_Connection))
			{
				for (;;)
				{
					int num = A_1.IndexOf("len(", StringComparison.CurrentCultureIgnoreCase);
					if (num < 0)
					{
						break;
					}
					A_1 = A_1.Substring(0, num) + "LENGTH(" + A_1.Substring(num + 4);
				}
				for (;;)
				{
					int num = A_1.IndexOf("isnull(", StringComparison.CurrentCultureIgnoreCase);
					if (num < 0)
					{
						break;
					}
					A_1 = A_1.Substring(0, num) + "NVL(" + A_1.Substring(num + 7);
				}
				for (;;)
				{
					int num = A_1.IndexOf("substring(", StringComparison.CurrentCultureIgnoreCase);
					if (num < 0)
					{
						break;
					}
					A_1 = A_1.Substring(0, num) + "SUBSTR(" + A_1.Substring(num + 10);
				}
			}
			else if (!O__OO0__O.oO_OO0.OOoOO.(A_0.frd_Connection))
			{
				for (;;)
				{
					int num = A_1.IndexOf("substring(", StringComparison.CurrentCultureIgnoreCase);
					if (num < 0)
					{
						break;
					}
					A_1 = A_1.Substring(0, num) + "MID(" + A_1.Substring(num + 10);
				}
			}
			return A_1;
		}

		// Token: 0x06004740 RID: 18240 RVA: 0x001D6320 File Offset: 0x001D4520
		internal static string <<EMPTY_NAME>>(string A_0)
		{
			string result;
			if (A_0.StartsWith("[") && A_0.EndsWith("]"))
			{
				result = A_0;
			}
			else
			{
				result = "{" + A_0 + "}";
			}
			return result;
		}

		// Token: 0x06004741 RID: 18241 RVA: 0x001D6360 File Offset: 0x001D4560
		public static string <<EMPTY_NAME>>(AggregateEnum A_0)
		{
			switch (A_0)
			{
			case AggregateEnum.Sum:
				return "合计";
			case AggregateEnum.Count:
				return "记录数";
			case AggregateEnum.Average:
				return "平均";
			case AggregateEnum.Max:
				return "最大";
			case AggregateEnum.Min:
				return "最小";
			}
			return "";
		}

		// Token: 0x06004742 RID: 18242 RVA: 0x001D63C4 File Offset: 0x001D45C4
		internal static string <<EMPTY_NAME>>(string A_0)
		{
			OooOOoOOo.o._0_0o_.(A_0);
			A_0 = A_0.Replace("\r", " ");
			A_0 = A_0.Replace("\n", " ");
			A_0 = A_0.Replace("  ", " ");
			A_0 = A_0.Replace("  ", " ");
			string[] array = A_0.Split(new char[]
			{
				' '
			}, StringSplitOptions.RemoveEmptyEntries);
			string str;
			if (Operators.CompareString(array[1], "Distinct", true) == 0)
			{
				str = "Select Distinct";
			}
			else
			{
				str = "Select";
			}
			int num;
			if (Operators.CompareString(array[1], "top", true) == 0)
			{
				if (Operators.CompareString(array[3], "PERCENT", true) == 0)
				{
					num = 4;
				}
				else
				{
					num = 3;
				}
			}
			else if (Operators.CompareString(array[2], "top", true) == 0)
			{
				if (Operators.CompareString(array[4], "PERCENT", true) == 0)
				{
					num = 5;
				}
				else
				{
					num = 4;
				}
			}
			else if (Operators.CompareString(array[1], "Distinct", true) == 0)
			{
				num = 2;
			}
			else
			{
				num = 1;
			}
			int startIndex = A_0.IndexOf(" " + array[num] + " ", StringComparison.CurrentCultureIgnoreCase) + 1;
			A_0 = str + " " + A_0.Substring(startIndex);
			return A_0;
		}

		// Token: 0x06004743 RID: 18243 RVA: 0x001D64F0 File Offset: 0x001D46F0
		internal static string <<EMPTY_NAME>>(string A_0)
		{
			bool flag;
			int num;
			do
			{
				flag = false;
				num++;
				string right = A_0 + Conversions.ToString(num);
				try
				{
					IEnumerator<DataTable> enumerator = OO_00oOO.DataTables.GetEnumerator();
					while (enumerator.MoveNext())
					{
						if (Operators.CompareString(enumerator.Current.Name, right, true) == 0)
						{
							flag = true;
							break;
						}
					}
				}
				finally
				{
					IEnumerator<DataTable> enumerator;
					if (enumerator != null)
					{
						enumerator.Dispose();
					}
				}
			}
			while (flag);
			return A_0 + Conversions.ToString(num);
		}

		// Token: 0x06004744 RID: 18244 RVA: 0x001D6568 File Offset: 0x001D4768
		internal static bool <<EMPTY_NAME>>()
		{
			try
			{
				IEnumerator<Foxtable.Table> enumerator = OO_00oOO.Tables.GetEnumerator();
				while (enumerator.MoveNext())
				{
					if (enumerator.Current.NeedSaveSetting)
					{
						return true;
					}
				}
			}
			finally
			{
				IEnumerator<Foxtable.Table> enumerator;
				if (enumerator != null)
				{
					enumerator.Dispose();
				}
			}
			return false;
		}

		// Token: 0x06004745 RID: 18245 RVA: 0x001D65BC File Offset: 0x001D47BC
		internal static bool <<EMPTY_NAME>>(List<string> A_0, DataRow A_1, DataRow A_2)
		{
			try
			{
				foreach (string columnName in A_0)
				{
					if (Operators.CompareString(A_1[columnName].ToString(), A_2[columnName].ToString(), true) != 0)
					{
						return true;
					}
				}
			}
			finally
			{
				List<string>.Enumerator enumerator;
				((IDisposable)enumerator).Dispose();
			}
			return false;
		}

		// Token: 0x04001D0F RID: 7439
		internal static bool <<EMPTY_NAME>>;

		// Token: 0x04001D10 RID: 7440
		private static int <<EMPTY_NAME>> = 2;

		// Token: 0x04001D11 RID: 7441
		private static string <<EMPTY_NAME>>;

		// Token: 0x04001D12 RID: 7442
		private static string <<EMPTY_NAME>>;

		// Token: 0x04001D13 RID: 7443
		private static string <<EMPTY_NAME>>;

		// Token: 0x04001D14 RID: 7444
		private static OleDbCommand <<EMPTY_NAME>>;

		// Token: 0x04001D15 RID: 7445
		private static StaticLocalInitFlag <<EMPTY_NAME>>;

		// Token: 0x04001D16 RID: 7446
		private static OleDbConnection <<EMPTY_NAME>>;

		// Token: 0x04001D17 RID: 7447
		private static StaticLocalInitFlag <<EMPTY_NAME>>;

		// Token: 0x02000436 RID: 1078
		internal class O0O_O0O
		{
			// Token: 0x06004746 RID: 18246 RVA: 0x001D662C File Offset: 0x001D482C
			public O0O_O0O()
			{
				this.Ooo_OO.oOO_0. = OooOOoOOo.O0_0Oo_0oo_._O.();
				this.oo00._O. = this.Ooo_OO.oOO_0..Substring(24, 4) + o_0_oOO__.OO00o._O_O__oO.();
				this.OOO00.OOOOo___. = this.Ooo_OO.oOO_0..Substring(8, 4);
				this.O___00.O. = OooOOoOOo.o00.o0.();
				this.OoO._0. = "";
				this.o00OO._o. = "A8d5WJZGnluJO/h4uElNcg==";
				this.O00.__0_O. = "my";
				this.o0.Oo0__. = "home";
				this.o.O_o000O. = "2048";
				this.o_oO0_._0. = "";
				this.oo0._o0OO_o_. = "";
				this.o_.O__0oo0_. = "";
				this.o._o_. = "";
				this.o.0_0o. = "";
				this.o_.Oo_oO. = "";
				this.o0O_.O0_ooOo__. = "htm";
			}

			// Token: 0x06004747 RID: 18247 RVA: 0x001D670C File Offset: 0x001D490C
			internal bool <<EMPTY_NAME>>()
			{
				int num;
				bool result;
				int num8;
				object obj;
				try
				{
					IL_00:
					ProjectData.ClearProjectError();
					num = 1;
					IL_07:
					int num2 = 2;
					this.o.O_o000O. = this.o.O_o000O..TrimEnd(new char[]
					{
						'.'
					});
					IL_25:
					num2 = 3;
					if (Versioned.IsNumeric(this.o.O_o000O.))
					{
						goto IL_41;
					}
					IL_34:
					num2 = 4;
					this.o_.Oo_oO. = "web";
					IL_41:
					num2 = 5;
					if (Conversion.Val(this.o.O_o000O.) != 0.0)
					{
						goto IL_66;
					}
					IL_59:
					num2 = 6;
					this.o_.Oo_oO. = "http";
					IL_66:
					num2 = 7;
					if (Operators.CompareString(this.o_.Oo_oO., "", true) != 0)
					{
						goto IL_3A8;
					}
					IL_7E:
					num2 = 8;
					this.Ooo_OO.oOO_0. = (long)((int)Math.Floor(Conversion.Val(this.o.O_o000O.)));
					IL_98:
					num2 = 9;
					if (this.o.O_o000O..IndexOf(".") < 0)
					{
						goto IL_D1;
					}
					IL_AE:
					num2 = 10;
					this.o_oO0_._0. = this.o.O_o000O..Substring(this.o.O_o000O..IndexOf('.') + 1);
					IL_D1:
					num2 = 11;
					if (this.Ooo_OO.oOO_0. <= 0L)
					{
						goto IL_2C4;
					}
					IL_E1:
					num2 = 12;
					if (this.Ooo_OO.oOO_0. != 0L)
					{
						goto IL_FF;
					}
					IL_EC:
					num2 = 13;
					this.o_.Oo_oO. = "ssl";
					goto IL_2C4;
					IL_FF:
					num2 = 15;
					this.o.O_o000O. = this.Ooo_OO.oOO_0..ToString();
					IL_113:
					num2 = 16;
					int num3 = 1;
					do
					{
						IL_119:
						num2 = 17;
						this.oo0._o0OO_o_. = Strings.Right(this.o.O_o000O., 4);
						IL_12E:
						num2 = 18;
						this.Ooo_OO.oOO_0. = long.Parse(this.oo0._o0OO_o_.);
						IL_142:
						num2 = 19;
						this.oo0._o0OO_o_. = this.Ooo_OO.oOO_0..ToString();
						IL_156:
						num2 = 20;
						if (num3 == 1)
						{
							IL_15E:
							num2 = 21;
							this.o.0_0o. = this.oo0._o0OO_o_.;
						}
						else
						{
							IL_172:
							num2 = 23;
							if (this.Ooo_OO.oOO_0. > 0L)
							{
								IL_17F:
								num2 = 24;
								this.o._o_. = this.oo0._o0OO_o_. + Conversions.ToString(this.o0O_.O0_ooOo__.[num3 - 2]);
							}
							IL_1A7:
							num2 = 25;
							if (Operators.CompareString(this.o.0_0o., "", true) > 0)
							{
								IL_1BE:
								num2 = 26;
								if (this.Ooo_OO.oOO_0. == 0L || this.o_.O__0oo0_..Length < 4 || this.oo0._o0OO_o_..EndsWith("0"))
								{
									IL_1E9:
									num2 = 27;
									this.o.0_0o. = this.o._o_. + "z" + this.o.0_0o.;
								}
								else
								{
									IL_20A:
									num2 = 29;
									this.o.0_0o. = this.o._o_. + this.o.0_0o.;
								}
							}
							else
							{
								IL_226:
								num2 = 31;
								this.o.0_0o. = this.o._o_.;
							}
						}
						IL_235:
						num2 = 32;
						this.o_.O__0oo0_. = this.oo0._o0OO_o_.;
						IL_244:
						num2 = 33;
						if (this.o.O_o000O..Length <= 4)
						{
							break;
						}
						IL_255:
						num2 = 36;
						this.o.O_o000O. = this.o.O_o000O..Substring(0, this.o.O_o000O..Length - 4);
						IL_277:
						num2 = 37;
						num3++;
					}
					while (num3 <= 4);
					IL_288:
					num2 = 38;
					this.o.0_0o. = this.o.0_0o..Replace("ftp", "");
					IL_2A6:
					num2 = 39;
					this.o.0_0o. = this.o.0_0o..Replace("http", "d");
					IL_2C4:
					num2 = 40;
					if (Operators.CompareString(this.o_oO0_._0., "", true) <= 0)
					{
						goto IL_397;
					}
					IL_2DE:
					num2 = 41;
					if (Operators.CompareString(this.o.0_0o., "", true) != 0)
					{
						goto IL_304;
					}
					IL_2F4:
					num2 = 42;
					this.o.0_0o. = "https";
					goto IL_31D;
					IL_304:
					num2 = 44;
					this.o.0_0o. += "sll";
					IL_31D:
					num2 = 45;
					int num4 = this.o_oO0_._0..Length - this.o_oO0_._0..TrimStart(new char[]
					{
						'0'
					}).Length;
					IL_349:
					num2 = 46;
					if (num4 <= 0)
					{
						goto IL_373;
					}
					IL_351:
					num2 = 47;
					this.o.0_0o. += "w".PadLeft(num4, 'w');
					IL_373:
					num2 = 48;
					this.o.0_0o. += Conversions.ToString(Conversions.ToInteger(this.o_oO0_._0.));
					IL_397:
					num2 = 49;
					this.o_.Oo_oO. = this.o.0_0o.;
					goto IL_3B7;
					IL_3A8:
					num2 = 51;
					this.o_.Oo_oO. = this.o.0_0o.;
					IL_3B7:
					num2 = 52;
					if (Operators.CompareString(this.o_.Oo_oO., this.o.0_0o., true) != 0)
					{
						goto IL_655;
					}
					IL_3D1:
					num2 = 53;
					if (Operators.CompareString(this.O___00.O., "", true) != 0)
					{
						goto IL_3F1;
					}
					IL_3E7:
					num2 = 54;
					result = false;
					goto IL_655;
					IL_3F1:
					num2 = 55;
					string o___00.O. = this.O___00.O.;
					IL_3FC:
					num2 = 56;
					this.O___00.O. = o_0_oOO__.o0.0oO0.();
					IL_40A:
					num2 = 57;
					int.TryParse(this.oo00._O., out this.Ooo_OO.oOO_0.);
					IL_41F:
					num2 = 58;
					int.TryParse(this.OOO00.OOOOo___., out this.OOO00.OOOOo___.);
					IL_434:
					num2 = 59;
					if (this.OOO00.OOOOo___. != 0)
					{
						goto IL_44A;
					}
					IL_43F:
					num2 = 60;
					this.OOO00.OOOOo___. = 17;
					IL_44A:
					num2 = 61;
					this.O0O.O__O. = this.O0_.o___0.(this.Ooo_OO.oOO_0., this.OOO00.OOOOo___.);
					IL_465:
					num2 = 62;
					this.oo00._O. = o__Oo__OOO0_.EncryptText(this.O0O.O__O., "my", "home");
					IL_483:
					num2 = 63;
					this.Oo.000OOO. = o__Oo__OOO0_.o__0__.o0o0O_.(this.oo00._O., this.O00.__0_O., this.o0.Oo0__.);
					IL_4A3:
					num2 = 64;
					this.oo00._O. = O__OO0__O.O.__.(o__Oo__OOO0_.MD5Encrypt(this.Oo.000OOO.).Trim(new char[]
					{
						'='
					}));
					IL_4CC:
					num2 = 65;
					this.OoO._0. = "";
					IL_4DA:
					num2 = 66;
					int num5 = 0;
					do
					{
						IL_4E0:
						num2 = 67;
						this.OoO._0. += Conversions.ToString((int)(this.oo00._O.[num5] % '\t' + '\u0001'));
						IL_50B:
						num2 = 68;
						num5++;
					}
					while (num5 <= 7);
					IL_519:
					num2 = 69;
					this.O0o0.O_O0_O. = this.O0_.o___0.(Conversions.ToInteger(this.OoO._0.));
					IL_533:
					num2 = 70;
					string a_ = o__Oo__OOO0_.o__0__.o0o0O_.(this.O0o0.O_O0_O., o___00.O..Substring(4, 4), o___00.O..Substring(8, 4));
					IL_555:
					num2 = 71;
					this.oo00._O. = O_0_O_00_.oO0o._oo0oO.(a_);
					IL_565:
					num2 = 72;
					this.OoO._0. = "";
					IL_573:
					num2 = 73;
					int num6 = 0;
					do
					{
						IL_579:
						num2 = 74;
						this.OoO._0. += Conversions.ToString((int)(this.oo00._O.[num6] % '\t' + '\u0001'));
						IL_5A4:
						num2 = 75;
						num6++;
					}
					while (num6 <= 3);
					IL_5B2:
					num2 = 76;
					int.TryParse(this.OoO._0., out this.Ooo_OO.oOO_0.);
					IL_5C7:
					num2 = 77;
					int.TryParse(this.O___00.O., out this.O0oOO.o_00_.);
					IL_5DC:
					num2 = 78;
					if (Operators.CompareString(o__Oo__OOO0_.EncryptText((this.Ooo_OO.oOO_0. + this.O0oOO.o_00_.).ToString(), this.O00.__0_O., this.o0.Oo0__.), this.o00OO._o., true) != 0 && Operators.CompareString(o__Oo__OOO0_.EncryptText((this.Ooo_OO.oOO_0. - this.O0oOO.o_00_.).ToString(), this.O00.__0_O., this.o0.Oo0__.), this.o00OO._o., true) != 0)
					{
						goto IL_650;
					}
					IL_649:
					num2 = 79;
					result = true;
					goto IL_655;
					IL_650:
					num2 = 81;
					result = false;
					IL_655:
					goto IL_7EF;
					IL_65A:
					int num7 = num8 + 1;
					num8 = 0;
					@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num7);
					IL_7B0:
					goto IL_7E4;
					IL_7B2:
					num8 = num2;
					@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num);
					IL_7C2:;
				}
				catch when (endfilter(obj is Exception & num != 0 & num8 == 0))
				{
					Exception ex = (Exception)obj2;
					goto IL_7B2;
				}
				IL_7E4:
				throw ProjectData.CreateProjectError(-2146828237);
				IL_7EF:
				if (num8 != 0)
				{
					ProjectData.ClearProjectError();
				}
				return result;
			}

			// Token: 0x06004748 RID: 18248 RVA: 0x001D6F30 File Offset: 0x001D5130
			private string <<EMPTY_NAME>>(int A_0, int A_1)
			{
				int num;
				string result;
				int num6;
				object obj;
				try
				{
					IL_00:
					ProjectData.ClearProjectError();
					num = 1;
					IL_07:
					int num2 = 2;
					string text = "";
					IL_10:
					num2 = 3;
					A_0 += 1111;
					IL_1B:
					num2 = 4;
					if (A_0 % A_1 != 0)
					{
						goto IL_29;
					}
					IL_22:
					num2 = 5;
					A_0 += 7;
					IL_29:
					num2 = 6;
					int num3 = 1;
					do
					{
						IL_2E:
						num2 = 7;
						int num4 = A_0 / A_1;
						IL_35:
						num2 = 8;
						text += Conversions.ToString(num4);
						IL_47:
						num2 = 9;
						A_0 = (A_0 - A_1 * num4) * 10;
						IL_55:
						num2 = 10;
						num3++;
					}
					while (num3 <= 1000);
					IL_67:
					num2 = 11;
					text = text.Trim(new char[]
					{
						'0'
					});
					IL_7E:
					num2 = 12;
					if (text.Length > 8)
					{
						goto IL_94;
					}
					IL_8B:
					num2 = 13;
					string text2 = text;
					goto IL_AA;
					IL_94:
					num2 = 15;
					text2 = text.Substring(text.Length - 8, 8);
					IL_AA:
					num2 = 16;
					result = text2;
					IL_B0:
					goto IL_146;
					IL_B5:
					int num5 = num6 + 1;
					num6 = 0;
					@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num5);
					IL_107:
					goto IL_13B;
					IL_109:
					num6 = num2;
					@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num);
					IL_119:;
				}
				catch when (endfilter(obj is Exception & num != 0 & num6 == 0))
				{
					Exception ex = (Exception)obj2;
					goto IL_109;
				}
				IL_13B:
				throw ProjectData.CreateProjectError(-2146828237);
				IL_146:
				if (num6 != 0)
				{
					ProjectData.ClearProjectError();
				}
				return result;
			}

			// Token: 0x06004749 RID: 18249 RVA: 0x001D70A8 File Offset: 0x001D52A8
			private string <<EMPTY_NAME>>(int A_0)
			{
				int num;
				string result;
				int num5;
				object obj;
				try
				{
					IL_00:
					ProjectData.ClearProjectError();
					num = 1;
					IL_07:
					int num2 = 2;
					string text = "";
					IL_10:
					num2 = 3;
					string text2 = "lyeshwiqbjs";
					IL_19:
					num2 = 4;
					DateTime dateTime = new DateTime(598950720000000000L).AddDays((double)(A_0 % 9999));
					IL_3C:
					num2 = 5;
					int year = dateTime.Year;
					IL_47:
					num2 = 6;
					int month = dateTime.Month;
					IL_52:
					num2 = 7;
					int day = dateTime.Day;
					IL_5D:
					num2 = 8;
					string text3 = year.ToString();
					IL_68:
					num2 = 9;
					string text4 = "";
					IL_72:
					num2 = 10;
					string str = "";
					IL_7C:
					num2 = 11;
					string str2 = "";
					IL_86:
					num2 = 12;
					int num3 = text3.Length - 1;
					for (int i = 0; i <= num3; i++)
					{
						IL_99:
						num2 = 13;
						text4 += Conversions.ToString(text2[int.Parse(Conversions.ToString(text3[i]))]);
						IL_C4:
						num2 = 14;
					}
					IL_D3:
					num2 = 15;
					if (month >= 10)
					{
						goto IL_FB;
					}
					IL_DC:
					num2 = 16;
					str = "ling" + Conversions.ToString(text2[month]);
					goto IL_130;
					IL_FB:
					num2 = 18;
					if (month != 10)
					{
						goto IL_110;
					}
					IL_104:
					num2 = 19;
					str = "yishi";
					goto IL_130;
					IL_110:
					num2 = 21;
					str = "yishi" + Conversions.ToString(text2[month % 10]);
					IL_130:
					num2 = 22;
					if (day >= 10)
					{
						goto IL_158;
					}
					IL_139:
					num2 = 23;
					str2 = "ling" + Conversions.ToString(text2[day]);
					goto IL_1C4;
					IL_158:
					num2 = 25;
					if (day >= 10)
					{
						goto IL_180;
					}
					IL_161:
					num2 = 26;
					str2 = "ling" + Conversions.ToString(text2[10]);
					goto IL_1C4;
					IL_180:
					num2 = 28;
					str2 = Strings.Mid(text2, day / 10 + 1, 1) + "shi";
					IL_19E:
					num2 = 29;
					if (day % 10 <= 0)
					{
						goto IL_1C4;
					}
					IL_1A9:
					num2 = 30;
					str2 += Strings.Mid(text2, day % 10 + 1, 1);
					IL_1C4:
					num2 = 31;
					foreach (byte b in Encoding.Unicode.GetBytes(str2 + text4 + str))
					{
						IL_1EA:
						num2 = 32;
						text += b.ToString();
						IL_1FD:
						num2 = 33;
					}
					IL_20E:
					num2 = 34;
					result = text;
					IL_214:
					goto IL_2F2;
					IL_219:
					int num4 = num5 + 1;
					num5 = 0;
					@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num4);
					IL_2B3:
					goto IL_2E7;
					IL_2B5:
					num5 = num2;
					@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num);
					IL_2C5:;
				}
				catch when (endfilter(obj is Exception & num != 0 & num5 == 0))
				{
					Exception ex = (Exception)obj2;
					goto IL_2B5;
				}
				IL_2E7:
				throw ProjectData.CreateProjectError(-2146828237);
				IL_2F2:
				if (num5 != 0)
				{
					ProjectData.ClearProjectError();
				}
				return result;
			}

			// Token: 0x04001D18 RID: 7448
			private string <<EMPTY_NAME>>;

			// Token: 0x04001D19 RID: 7449
			private string <<EMPTY_NAME>>;

			// Token: 0x04001D1A RID: 7450
			private string <<EMPTY_NAME>>;

			// Token: 0x04001D1B RID: 7451
			private string <<EMPTY_NAME>>;

			// Token: 0x04001D1C RID: 7452
			private string <<EMPTY_NAME>>;

			// Token: 0x04001D1D RID: 7453
			private int <<EMPTY_NAME>>;

			// Token: 0x04001D1E RID: 7454
			private int <<EMPTY_NAME>>;

			// Token: 0x04001D1F RID: 7455
			private int <<EMPTY_NAME>>;

			// Token: 0x04001D20 RID: 7456
			private string <<EMPTY_NAME>>;

			// Token: 0x04001D21 RID: 7457
			private string <<EMPTY_NAME>>;

			// Token: 0x04001D22 RID: 7458
			private string <<EMPTY_NAME>>;

			// Token: 0x04001D23 RID: 7459
			private string <<EMPTY_NAME>>;

			// Token: 0x04001D24 RID: 7460
			private string <<EMPTY_NAME>>;

			// Token: 0x04001D25 RID: 7461
			private string <<EMPTY_NAME>>;

			// Token: 0x04001D26 RID: 7462
			private string <<EMPTY_NAME>>;

			// Token: 0x04001D27 RID: 7463
			private long <<EMPTY_NAME>>;

			// Token: 0x04001D28 RID: 7464
			private string <<EMPTY_NAME>>;

			// Token: 0x04001D29 RID: 7465
			private string <<EMPTY_NAME>>;

			// Token: 0x04001D2A RID: 7466
			private string <<EMPTY_NAME>>;

			// Token: 0x04001D2B RID: 7467
			private string <<EMPTY_NAME>>;

			// Token: 0x04001D2C RID: 7468
			private string <<EMPTY_NAME>>;

			// Token: 0x04001D2D RID: 7469
			private string <<EMPTY_NAME>>;

			// Token: 0x04001D2E RID: 7470
			private string <<EMPTY_NAME>>;
		}
	}
}
