using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.OleDb;
using System.Drawing;
using System.Windows.Forms;
using C1.Win.C1FlexGrid;
using Foxtable.My;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable.Syscmd
{
	/// <summary>
	/// 和表相关的系统命令
	/// </summary>
	// Token: 0x02000546 RID: 1350
	[StandardModule]
	public sealed class Table
	{
		// Token: 0x06005AFD RID: 23293 RVA: 0x0026D7FB File Offset: 0x0026B9FB
		internal static bool <<EMPTY_NAME>>()
		{
			return true;
		}

		/// <summary>
		/// 增加数据表
		/// </summary>
		// Token: 0x06005AFE RID: 23294 RVA: 0x0026D800 File Offset: 0x0026BA00
		[o_00__("0003")]
		public static void AddDataTable()
		{
			if (Table.oO00.o0.() && O0_0_O__.o_0O_0oo.oo0.() && OO_00oOO.DataTables.AllowEdit && new O\u3000\u3002\u3000\u3000\u3002\u3002\u3000\u3002\u3002\u3002().ShowDialog() == DialogResult.OK)
			{
				OO_00oOO.MainTable.foxGrid.Focus();
				try
				{
					foreach (Col col in OO_00oOO.MainTable.Cols)
					{
						col.OpenWindow(0);
					}
				}
				finally
				{
					IEnumerator<Col> enumerator;
					if (enumerator != null)
					{
						enumerator.Dispose();
					}
				}
			}
		}

		/// <summary>
		/// 查看表结构
		/// </summary>
		// Token: 0x06005AFF RID: 23295 RVA: 0x0026D888 File Offset: 0x0026BA88
		[o_00__("0193")]
		public static void ModiStructure()
		{
			if (O0_0_O__.o_0O_0oo.oo0.())
			{
				new o\u3002\u3002\u3002\u3000\u3002\u3000().ShowDialog();
			}
		}

		/// <summary>
		/// 复制表
		/// </summary>
		// Token: 0x06005B00 RID: 23296 RVA: 0x0026D89C File Offset: 0x0026BA9C
		[o_00__("0192")]
		public static void Copy()
		{
			if (O0_0_O__.o_0O_0oo.oo0.())
			{
				if (!OO_00oOO.MainTable.DataTable.frd_IsInnerTable && !OO_00oOO.MainTable.DataTable.frd_IsOuterTable)
				{
					MessageBox.Show("只能复制数据表！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
					return;
				}
				new o\u3002\u3000\u3000\u3000\u3000\u3000\u3002\u3000\u3002o().ShowDialog();
			}
		}

		/// <summary>
		/// 增加临时表
		/// </summary>
		// Token: 0x06005B01 RID: 23297 RVA: 0x0026D8F4 File Offset: 0x0026BAF4
		[o_00__("0626")]
		public static void AddTemporaryTable()
		{
			if (Table.oO00.o0.() && O0_0_O__.o_0O_0oo.oo0.() && OO_00oOO.DataTables.AllowEdit)
			{
				MessageBox.Show("临时表的数据不会永久保存，通常用于在运行过程中临时储存动态生成的数据，例如统计数据。", "提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
				O\u3000\u3002\u3000\u3000\u3002\u3002\u3000\u3002\u3002\u3002 o_u3000_u3002_u3000_u3000_u3002_u3002_u3000_u3002_u3002_u = new O\u3000\u3002\u3000\u3000\u3002\u3002\u3000\u3002\u3002\u3002();
				o_u3000_u3002_u3000_u3000_u3002_u3002_u3000_u3002_u3002_u.oo__o._00_00o.().Enabled = false;
				o_u3000_u3002_u3000_u3000_u3002_u3002_u3000_u3002_u3002_u.OoO0O.o000O. = true;
				o_u3000_u3002_u3000_u3000_u3002_u3002_u3000_u3002_u3002_u.Text = "增加临时表";
				o_u3000_u3002_u3000_u3000_u3002_u3002_u3000_u3002_u3002_u.ShowDialog();
			}
		}

		/// <summary>
		/// 打开外部表管理器
		/// </summary>
		// Token: 0x06005B02 RID: 23298 RVA: 0x0026D958 File Offset: 0x0026BB58
		[o_00__("1812")]
		public static void OuterTableManager()
		{
			if (O0_0_O__.o_0O_0oo.oo0.() && OO_00oOO.DataTables.AllowEdit)
			{
				OO_00oOO.Forms.O.0__OO_oOoOoo.();
				if (O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.o_o_oOo_O_._.()].Rows.Count == 0)
				{
					MessageBox.Show("请在数据库功能区执行外部数据源命令，定义好有效的外部数据源，才能添加外部表！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
					return;
				}
				new O\u3002\u3000\u3000\u3002\u3000\u3002
				{
					Owner = Main.O0.oOO00.
				}.ShowDialog();
			}
		}

		/// <summary>
		/// 打开查询表管理器
		/// </summary>
		// Token: 0x06005B03 RID: 23299 RVA: 0x0026D9CC File Offset: 0x0026BBCC
		[o_00__("2321")]
		public static void QueryManager()
		{
			if (O0_0_O__.o_0O_0oo.oo0.() && OO_00oOO.DataTables.AllowEdit)
			{
				OO_00oOO.Forms.O.0__OO_oOoOoo.();
				new o\u3000\u3002\u3002\u3002\u3000\u3000\u3002\u3002\u3002\u3002
				{
					Owner = Main.O0.oOO00.
				}.ShowDialog();
			}
		}

		// Token: 0x06005B04 RID: 23300 RVA: 0x0026DA01 File Offset: 0x0026BC01
		[EditorBrowsable(EditorBrowsableState.Never)]
		public static void AddOuterTable()
		{
		}

		// Token: 0x06005B05 RID: 23301 RVA: 0x0026DA03 File Offset: 0x0026BC03
		[EditorBrowsable(EditorBrowsableState.Never)]
		public static void ModifyOuterTableSetting()
		{
		}

		// Token: 0x06005B06 RID: 23302 RVA: 0x0026DA05 File Offset: 0x0026BC05
		[EditorBrowsable(EditorBrowsableState.Never)]
		public static void AddOuterQuery()
		{
		}

		// Token: 0x06005B07 RID: 23303 RVA: 0x0026DA07 File Offset: 0x0026BC07
		[EditorBrowsable(EditorBrowsableState.Never)]
		public static void ModifyOuterQuerySetting()
		{
		}

		// Token: 0x06005B08 RID: 23304 RVA: 0x0026DA09 File Offset: 0x0026BC09
		[EditorBrowsable(EditorBrowsableState.Never)]
		public static void AddInnerQuery()
		{
		}

		// Token: 0x06005B09 RID: 23305 RVA: 0x0026DA0B File Offset: 0x0026BC0B
		[EditorBrowsable(EditorBrowsableState.Never)]
		public static void ModifyInnerQuery()
		{
		}

		/// <summary>
		/// 删除表
		/// </summary>
		// Token: 0x06005B0A RID: 23306 RVA: 0x0026DA10 File Offset: 0x0026BC10
		[o_00__("0022")]
		public static void Delete()
		{
			if (O0_0_O__.o_0O_0oo.oo0.())
			{
				if (OO_00oOO.CurrentTable.IsRelation)
				{
					MessageBox.Show("不能删除关联表！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
					return;
				}
				if (OO_00oOO.CurrentTable.TableType == TableTypeEnum.Normal && OO_00oOO.CurrentTable.DataTable.oO_.oo_o0.())
				{
					OO_00oOO.Forms.O.0__OO_oOoOoo.();
					OO_00oOO.DataTables.oO._Oo.(OO_00oOO.CurrentTable.Name, true);
				}
			}
		}

		/// <summary>
		/// 重命名表
		/// </summary>
		// Token: 0x06005B0B RID: 23307 RVA: 0x0026DA84 File Offset: 0x0026BC84
		[o_00__("0009")]
		public static void Rename()
		{
			if (O0_0_O__.o_0O_0oo.oo0.() && !OO_00oOO.CurrentTable.DataTable.AddByCode)
			{
				if (OO_00oOO.CurrentTable.IsRelation)
				{
					MessageBox.Show("关联表不能重命名！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
					return;
				}
				if (OO_00oOO.CurrentTable.DataTable.oO_.oo_o0.())
				{
					Table.Oo.o_0O_.(OO_00oOO.CurrentTable.DataTable);
				}
			}
		}

		// Token: 0x06005B0C RID: 23308 RVA: 0x0026DAEC File Offset: 0x0026BCEC
		internal static void <<EMPTY_NAME>>(DataTable A_0)
		{
			OO_00oOO.Forms.O.0__OO_oOoOoo.();
			string text = A_0.Name;
			string text2 = A_0.Caption;
			o\u3000\u3002\u3002\u3002\u3000\u3000\u3000\u3000\u3002\u3002\u3000\u3002 o_u3000_u3002_u3002_u3002_u3000_u3000_u3000_u3000_u3002_u3002_u3000_u = new o\u3000\u3002\u3002\u3002\u3000\u3000\u3000\u3000\u3002\u3002\u3000\u3002(text, text2);
			if (o_u3000_u3002_u3002_u3002_u3000_u3000_u3000_u3000_u3002_u3002_u3000_u.ShowDialog() == DialogResult.OK && (Operators.CompareString(o_u3000_u3002_u3002_u3002_u3000_u3000_u3000_u3000_u3002_u3002_u3000_u.OOO_.o.(), text2, true) != 0 || Operators.CompareString(o_u3000_u3002_u3002_u3002_u3000_u3000_u3000_u3000_u3002_u3002_u3000_u.o__O_.0.(), text, true) != 0))
			{
				string text3 = o_u3000_u3002_u3002_u3002_u3000_u3000_u3000_u3000_u3002_u3002_u3000_u.o__O_.0.();
				string text4 = o_u3000_u3002_u3002_u3002_u3000_u3000_u3000_u3000_u3002_u3002_u3000_u.OOO_.o.();
				A_0.Caption = text4;
				try
				{
					foreach (Table table in OO_00oOO.Tables)
					{
						if (table.foxGrid.FindForm() != null && table.DataTable == A_0)
						{
							table._frdTableLayout.O0oO_.o___0_o.();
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
				if (Operators.CompareString(text4, text2, true) != 0)
				{
					A_0.o0O_oO0._.(false);
				}
				if (Operators.CompareString(text, text3, true) == 0)
				{
					OO_00oOO.Tables[A_0.Name].o0o_0_0o.0.(text);
					return;
				}
				if (!OO_00oOO.DataTables[text].AddByCode)
				{
					if (OO_00oOO.DataTables[text].frd_IsTemporary)
					{
						DataRow dataRow = O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.O_.O_oo.()].Rows.Find(text);
						if (dataRow != null)
						{
							dataRow["Name"] = text3;
						}
						OooOOoOOo.OoO_0_OoO_._.(O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.O_.O_oo.()], true);
					}
					else if (OO_00oOO.DataTables[text].frd_IsInnerTable)
					{
						OOoOO__0_O_0O oooOO__0_O_0O = new OOoOO__0_O_0O(O00O0_oo_.O_._0o_Oo0.(), false, true);
						oooOO__0_O_0O.O0._OO_0.().o.o00o_.(text).Name = text3;
						oooOO__0_O_0O.O_.oO0_0oOOOOO.(false, false);
						OO_00oOO.DataTables[text].o0O__0o.oO0.("~TMPCLP" + text3);
						oooOO__0_O_0O.O_.0O0ooo_o.();
					}
					else
					{
						DataRow dataRow2 = O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.OoOoooO.oooO0o.()].Rows.Find(text);
						if (dataRow2 != null)
						{
							dataRow2["Name"] = text3;
						}
						OooOOoOOo.OoO_0_OoO_._.(O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.OoOoooO.oooO0o.()], true);
					}
				}
				OO_00oOO.SystemReady = false;
				ShareLibriay.LockWindowUpdate(Main.O0.oOO00..Handle);
				try
				{
					try
					{
						foreach (Table table2 in OO_00oOO.Tables)
						{
							table2.StopRedraw();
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
					List<OOOoO__0_o0> list = new List<OOOoO__0_o0>();
					DataTable dataTable = OO_00oOO.DataTables[text];
					O00O0_oo_.o0._OO.().Tables[text].TableName = text3;
					OO_00oOO.DataTables.o_o0O_00_O.o0.(text);
					OO_00oOO.DataTables.oO._Oo.(dataTable);
					try
					{
						foreach (OOOoO__0_o0 ooooO__0_o in O00O0_oo_.o.0_o0.().Values)
						{
							string text5 = ooooO__0_o.oo0O.oo_O0__O.();
							if (Operators.CompareString(ooooO__0_o.oo0O.oo_O0__O.(), text, true) == 0)
							{
								ooooO__0_o.oO_0Ooo.O0_.(text3);
							}
							else if (ooooO__0_o.oo0O.oo_O0__O.().StartsWith(text + "."))
							{
								ooooO__0_o.oO_0Ooo.O0_.(text3 + ooooO__0_o.oo0O.oo_O0__O.().Substring(ooooO__0_o.oo0O.oo_O0__O.().IndexOf(".")));
							}
							else if (ooooO__0_o.oo0O.oo_O0__O.().EndsWith("." + text))
							{
								ooooO__0_o.oO_0Ooo.O0_.(ooooO__0_o.oo0O.oo_O0__O.().Substring(0, ooooO__0_o.oo0O.oo_O0__O.().LastIndexOf(".") + 1) + text3);
							}
							else if (ooooO__0_o.oo0O.oo_O0__O.().IndexOf("." + text + ".", StringComparison.CurrentCultureIgnoreCase) > 0)
							{
								ooooO__0_o.oO_0Ooo.O0_.(ooooO__0_o.oo0O.oo_O0__O.().Replace("." + text + ".", "." + text3 + "."));
							}
							if (Operators.CompareString(ooooO__0_o.oo0O.oo_O0__O.(), text5, true) != 0)
							{
								try
								{
									foreach (Table table3 in OO_00oOO.Tables)
									{
										if (table3.View == ooooO__0_o)
										{
											OO_00oOO.Tables.o0Oo._0o.(table3);
											OO_00oOO.Tables.ooo__Oo.OOO.(table3);
											if (Operators.CompareString(ooooO__0_o.DataMember, text, true) == 0)
											{
												ooooO__0_o.DataMember = text3;
											}
											table3.o0o_0_0o.0.(text5);
											list.Add(ooooO__0_o);
											break;
										}
									}
								}
								finally
								{
									IEnumerator<Table> enumerator4;
									if (enumerator4 != null)
									{
										enumerator4.Dispose();
									}
								}
							}
						}
					}
					finally
					{
						Dictionary<string, OOOoO__0_o0>.ValueCollection.Enumerator enumerator3;
						((IDisposable)enumerator3).Dispose();
					}
					try
					{
						foreach (OOOoO__0_o0 ooooO__0_o2 in list)
						{
							try
							{
								foreach (string key in O00O0_oo_.o.0_o0.().Keys)
								{
									if (O00O0_oo_.o.0_o0.()[key] == ooooO__0_o2)
									{
										O00O0_oo_.o.0_o0.().Remove(key);
										O00O0_oo_.o.0_o0.().Add(ooooO__0_o2.oo0O.oo_O0__O.(), ooooO__0_o2);
										break;
									}
								}
							}
							finally
							{
								Dictionary<string, OOOoO__0_o0>.KeyCollection.Enumerator enumerator6;
								((IDisposable)enumerator6).Dispose();
							}
						}
					}
					finally
					{
						List<OOOoO__0_o0>.Enumerator enumerator5;
						((IDisposable)enumerator5).Dispose();
					}
					if (dataTable.frd_IsInnerTable)
					{
						OleDbCommand oleDbCommand = new OleDbCommand("", dataTable.frd_Connection);
						oleDbCommand.CommandText = string.Concat(new string[]
						{
							"Update [",
							o0oO0O0_0__.Oo_.O.(),
							"] Set [Table] = '~TMPCLP",
							text3,
							"' Where [Table] = '~TMPCLP",
							text,
							"'"
						});
						dataTable.frd_Connection.Open();
						oleDbCommand.ExecuteNonQuery();
						dataTable.frd_Connection.Close();
					}
					Table.Oo.o_0O_.(text, text3);
					try
					{
						foreach (Table table4 in OO_00oOO.Tables)
						{
							table4.o.____O_.(true, false);
							if (table4.DataTable == A_0)
							{
								table4._frdTableLayout.ooO._O.();
							}
							table4.ResumeRedraw();
						}
					}
					finally
					{
						IEnumerator<Table> enumerator7;
						if (enumerator7 != null)
						{
							enumerator7.Dispose();
						}
					}
				}
				catch (Exception a_)
				{
					O0_0_O__.o0OOo__._o.(a_, "");
				}
				finally
				{
					ShareLibriay.LockWindowUpdate(IntPtr.Zero);
					OO_00oOO.SystemReady = true;
				}
			}
		}

		// Token: 0x06005B0D RID: 23309 RVA: 0x0026E1DC File Offset: 0x0026C3DC
		internal static void <<EMPTY_NAME>>(string A_0, string A_1)
		{
			try
			{
				foreach (object obj in O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.O.__o__oOo.()].Rows)
				{
					DataRow dataRow = (DataRow)obj;
					if (Operators.CompareString(Conversions.ToString(dataRow["Table"]), A_0, true) == 0)
					{
						dataRow["Table"] = A_1;
					}
					if (Operators.CompareString(Conversions.ToString(dataRow["Table"]), "[" + A_0 + "]", true) == 0)
					{
						dataRow["Table"] = "[" + A_1 + "]";
					}
					if (Operators.CompareString(Conversions.ToString(dataRow["Table"]), "{" + A_0 + "}", true) == 0)
					{
						dataRow["Table"] = "{" + A_1 + "}";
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
			OooOOoOOo.OoO_0_OoO_._.(O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.O.__o__oOo.()], true);
			try
			{
				foreach (object obj2 in O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.Oo.oOO_0_O0.()].Rows)
				{
					DataRow dataRow2 = (DataRow)obj2;
					if (Operators.CompareString(Conversions.ToString(dataRow2["Table"]), A_0, true) == 0)
					{
						dataRow2["Table"] = A_1;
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
			OooOOoOOo.OoO_0_OoO_._.(O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.Oo.oOO_0_O0.()], true);
			try
			{
				foreach (object obj3 in O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.oO_o_0oo_.O.()].Rows)
				{
					DataRow dataRow3 = (DataRow)obj3;
					if (!dataRow3.IsNull("Table") && Operators.CompareString(Conversions.ToString(dataRow3["Table"]), A_0, true) == 0)
					{
						dataRow3["Table"] = A_1;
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
			OooOOoOOo.OoO_0_OoO_._.(O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.oO_o_0oo_.O.()], true);
			try
			{
				foreach (object obj4 in O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.oO_00_0_0o_.o0.()].Rows)
				{
					DataRow dataRow4 = (DataRow)obj4;
					if (Operators.CompareString(Conversions.ToString(dataRow4["Table"]), A_0, true) == 0)
					{
						dataRow4["Table"] = A_1;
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
			OooOOoOOo.OoO_0_OoO_._.(O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.oO_00_0_0o_.o0.()], true);
			try
			{
				foreach (object obj5 in O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.oO.00o00O.()].Rows)
				{
					DataRow dataRow5 = (DataRow)obj5;
					if (Operators.CompareString(Conversions.ToString(dataRow5["ParentTable"]), A_0, true) == 0)
					{
						dataRow5["ParentTable"] = A_1;
					}
					if (Operators.CompareString(Conversions.ToString(dataRow5["ChildTable"]), A_0, true) == 0)
					{
						dataRow5["ChildTable"] = A_1;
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
			OooOOoOOo.OoO_0_OoO_._.(O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.oO.00o00O.()], true);
			string file = string.Concat(new string[]
			{
				OO_00oOO.ProjectPath,
				"Bin\\",
				OooOOo.ooo_O.0.(""),
				".DataTable.",
				A_0,
				".dll"
			});
			if (OO_00oOO.FileSys.FileExists(file))
			{
				OO_00oOO.FileSys.RenameFile(file, OooOOo.ooo_O.0.("") + ".DataTable." + A_1 + ".dll");
			}
		}

		/// <summary>
		/// 设置关联
		/// </summary>
		// Token: 0x06005B0E RID: 23310 RVA: 0x0026E628 File Offset: 0x0026C828
		[o_00__("0091")]
		public static void ModifyDataRelation()
		{
			if (O0_0_O__.o_0O_0oo.oo0.())
			{
				if (OO_00oOO.CurrentTable.DataTable.frd_IsTemporary)
				{
					MessageBox.Show("临时表不能建立关联！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
					return;
				}
				OO_00oOO.Forms.O.0__OO_oOoOoo.();
				new O\u3002\u3000\u3002\u3002\u3000\u3002\u3002\u3000\u3000\u3000o
				{
					Owner = Main.O0.oOO00.
				}.ShowDialog();
				bool flag;
				try
				{
					foreach (object obj in O00O0_oo_.o0._OO.().Relations)
					{
						DataRelation dataRelation = (DataRelation)obj;
						int num = dataRelation.ChildColumns.Length - 1;
						for (int i = 0; i <= num; i++)
						{
							if (!O__OO0__O.oO0.o0O..Contains(dataRelation.ChildColumns[i].ColumnName) && !O__OO0__O.oO0.o0O..Contains(dataRelation.ParentColumns[i].ColumnName) && (OO_00oOO.DataTables[dataRelation.ChildTable.TableName].DataCols[dataRelation.ChildColumns[i].ColumnName].o0.0O. || OO_00oOO.DataTables[dataRelation.ParentTable.TableName].DataCols[dataRelation.ParentColumns[i].ColumnName].o0.0O.))
							{
								flag = true;
								break;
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
				if (flag)
				{
					MessageBox.Show("需要重新打开项目，才能确保有关设置生效！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
					Project.Open(OO_00oOO.ProjectFile, new string[0]);
					if (Operators.CompareString(OO_00oOO.ProjectFile, O00O0_oo_.O00O0O_0.0_oo., true) == 0)
					{
						Main.O0.oOO00..o.0_OO0OO. = true;
					}
				}
			}
		}

		/// <summary>
		/// 设置表属性
		/// </summary>
		// Token: 0x06005B0F RID: 23311 RVA: 0x0026E7E0 File Offset: 0x0026C9E0
		[o_00__("0011")]
		public static void ModifyProperty()
		{
			if (O0_0_O__.o_0O_0oo.oo0.() && OO_00oOO.CurrentTable != null && !OO_00oOO.CurrentTable.DataTable.AddByCode && OO_00oOO.CurrentTable.DataTable.oO_.oo_o0.())
			{
				new O\u3000\u3000\u3000\u3000\u3002(OO_00oOO.CurrentTable.DataTable).ShowDialog();
			}
		}

		/// <summary>
		/// 自定义样式
		/// </summary>
		// Token: 0x06005B10 RID: 23312 RVA: 0x0026E832 File Offset: 0x0026CA32
		[o_00__("0656")]
		public static void ModifyUserCellStyle()
		{
			if (O0_0_O__.o_0O_0oo.oo0.() && OO_00oOO.CurrentTable != null && !OO_00oOO.CurrentTable.DataTable.AddByCode)
			{
				new o\u3002\u3002_\u3000\u3002\u3000\u3002\u3002\u3002\u3000\u3000\u3000(OO_00oOO.CurrentTable.DataTable).ShowDialog();
			}
		}

		/// <summary>
		/// 修改表样式
		/// </summary>
		// Token: 0x06005B11 RID: 23313 RVA: 0x0026E868 File Offset: 0x0026CA68
		[o_00__("0013")]
		public static void ModifyLookAndFeel()
		{
			if (O0_0_O__.o_0O_0oo.oo0.() && OO_00oOO.CurrentTable != null && !OO_00oOO.CurrentTable.DataTable.AddByCode)
			{
				new OO\u3002\u3002\u3000\u3002\u3000(OO_00oOO.CurrentTable.DataTable).ShowDialog();
			}
		}

		/// <summary>
		/// 设置合并模式
		/// </summary>
		// Token: 0x06005B12 RID: 23314 RVA: 0x0026E89E File Offset: 0x0026CA9E
		[o_00__("0157")]
		public static void SetMergeMode()
		{
			if (OO_00oOO.CurrentTable != null)
			{
				new O\u3000\u3002\u3002\u3000\u3000\u3000\u3002\u3000(OO_00oOO.CurrentTable).ShowDialog();
			}
		}

		/// <summary>
		/// 切换合并模式
		/// </summary>
		// Token: 0x06005B13 RID: 23315 RVA: 0x0026E8B8 File Offset: 0x0026CAB8
		[o_00__("0157")]
		public static void ToggleMergeMode()
		{
			if (OO_00oOO.CurrentTable != null)
			{
				OO_00oOO.CurrentTable.ClearEditInfos();
				if (OO_00oOO.CurrentTable.MergeCols.Count > 0)
				{
					OO_00oOO.CurrentTable.AllowMerge = !OO_00oOO.CurrentTable.AllowMerge;
					return;
				}
				Table.SetMergeMode();
			}
		}

		/// <summary>
		/// 打开汇总模式设置窗口，并加载最近一次统计的设置
		/// </summary>
		// Token: 0x06005B14 RID: 23316 RVA: 0x0026E905 File Offset: 0x0026CB05
		[o_00__("00144")]
		public static void SetSubtotalMode()
		{
			if (OO_00oOO.CurrentTable != null)
			{
				new du(OO_00oOO.CurrentTable, false).ShowDialog();
			}
		}

		/// <summary>
		/// 按上一次的设置，重新生成汇总模式
		/// </summary>
		// Token: 0x06005B15 RID: 23317 RVA: 0x0026E91F File Offset: 0x0026CB1F
		[o_00__("00144")]
		public static void ReSubtotal()
		{
			if (OO_00oOO.CurrentTable != null && OO_00oOO.CurrentTable.SubtotalGroups.Count > 0)
			{
				if (!OO_00oOO.CurrentTable.IsSubtotal)
				{
					OO_00oOO.CurrentTable.ClearEditInfos();
				}
				OO_00oOO.CurrentTable.Subtotal(false);
			}
		}

		/// <summary>
		/// 打开汇总模式设置窗口，不加载最近一次统计的设置
		/// </summary>
		// Token: 0x06005B16 RID: 23318 RVA: 0x0026E95B File Offset: 0x0026CB5B
		[o_00__("00144")]
		public static void NewSubtotalMode()
		{
			if (OO_00oOO.CurrentTable != null)
			{
				new du(OO_00oOO.CurrentTable, true).ShowDialog();
			}
		}

		/// <summary>
		/// 切换汇总模式
		/// </summary>
		// Token: 0x06005B17 RID: 23319 RVA: 0x0026E978 File Offset: 0x0026CB78
		[o_00__("00144")]
		public static void ToggleSubtotalMode()
		{
			if (OO_00oOO.CurrentTable != null)
			{
				OO_00oOO.CurrentTable.foxGrid;
				if (OO_00oOO.CurrentTable.IsSubtotal)
				{
					OO_00oOO.CurrentTable.Sort = "";
					OO_00oOO.CurrentTable.ClearEditInfos();
					OO_00oOO.CurrentTable.ClearSubtotal();
				}
				else if (OO_00oOO.CurrentTable.SubtotalGroups.Count > 0)
				{
					OO_00oOO.CurrentTable.ClearEditInfos();
					OO_00oOO.CurrentTable.Subtotal(false);
				}
				else
				{
					Table.SetSubtotalMode();
				}
			}
		}

		/// <summary>
		/// 切换合计模式
		/// </summary>
		// Token: 0x06005B18 RID: 23320 RVA: 0x0026E9F8 File Offset: 0x0026CBF8
		[o_00__("2748")]
		public static void ToggleGrandTotal()
		{
			if (OO_00oOO.CurrentTable != null && !OO_00oOO.CurrentTable.IsSubtotal && !OO_00oOO.CurrentTable.foxGrid.o0O__._O.())
			{
				if (!OO_00oOO.CurrentTable.GrandTotal)
				{
					int num;
					try
					{
						foreach (Col col in OO_00oOO.CurrentTable.Cols)
						{
							if (col.GrandTotal && col.IsNumeric())
							{
								num++;
							}
						}
					}
					finally
					{
						IEnumerator<Col> enumerator;
						if (enumerator != null)
						{
							enumerator.Dispose();
						}
					}
					if (num != 0)
					{
						OO_00oOO.CurrentTable.ClearSubtotal();
						OO_00oOO.CurrentTable.GrandTotal = true;
						C1FlexGrid c1FlexGrid = OO_00oOO.CurrentTable.Grid;
						c1FlexGrid.TopRow = c1FlexGrid.Rows.Count - 1;
						return;
					}
					if (Operators.CompareString(OO_00oOO.CurrentTable.O0O.oO., "", true) > 0)
					{
						foreach (string text in OO_00oOO.CurrentTable.O0O.oO..Split(new char[]
						{
							','
						}))
						{
							if (OO_00oOO.CurrentTable.Cols.Contains(text) && OO_00oOO.CurrentTable.Cols[text].IsNumeric())
							{
								OO_00oOO.CurrentTable.Cols[text].GrandTotal = true;
								num++;
							}
						}
					}
					if (num == 0)
					{
						Table.SetGrandTotal();
						return;
					}
					OO_00oOO.CurrentTable.ClearSubtotal();
					OO_00oOO.CurrentTable.GrandTotal = true;
					C1FlexGrid c1FlexGrid2 = OO_00oOO.CurrentTable.Grid;
					c1FlexGrid2.TopRow = c1FlexGrid2.Rows.Count - 1;
					return;
				}
				else
				{
					OO_00oOO.CurrentTable.GrandTotal = false;
				}
			}
		}

		/// <summary>
		/// 设置合计模式
		/// </summary>
		// Token: 0x06005B19 RID: 23321 RVA: 0x0026EBA8 File Offset: 0x0026CDA8
		[o_00__("2748")]
		public static void SetGrandTotal()
		{
			if (OO_00oOO.CurrentTable != null)
			{
				new o\u3000\u3002(OO_00oOO.CurrentTable).ShowDialog();
			}
		}

		/// <summary>
		/// 修改表字体
		/// </summary>
		// Token: 0x06005B1A RID: 23322 RVA: 0x0026EBC4 File Offset: 0x0026CDC4
		public static void ChangeFont()
		{
			FontDialog fontDialog = new FontDialog();
			fontDialog.Font = OO_00oOO.CurrentTable.Font;
			if (fontDialog.ShowDialog() == DialogResult.OK)
			{
				OO_00oOO.CurrentTable.Font = fontDialog.Font;
				OO_00oOO.CurrentTable.NeedSaveSetting = true;
			}
		}

		/// <summary>
		/// 修改表的字体名称
		/// </summary>
		/// <param name="FontName">字体名称</param>
		// Token: 0x06005B1B RID: 23323 RVA: 0x0026EC0C File Offset: 0x0026CE0C
		public static void ChangeFontName(string FontName)
		{
			if (OO_00oOO.CurrentTable != null)
			{
				OO_00oOO.CurrentTable.Font = new Font(FontName, OO_00oOO.CurrentTable.Font.Size, OO_00oOO.CurrentTable.Font.Style);
				oO0__0Oo0 oO0__0Oo = OO_00oOO.CurrentTable.foxGrid;
				if (oO0__0Oo.TopRow > 0)
				{
					oO0__0Oo.AutoSizeCols(oO0__0Oo.TopRow, 0, oO0__0Oo.BottomRow, 0, 0, AutoSizeFlags.None);
				}
			}
		}

		/// <summary>
		/// 修改表的字体大小
		/// </summary>
		/// <param name="FontSize">字体大小</param>
		// Token: 0x06005B1C RID: 23324 RVA: 0x0026EC7C File Offset: 0x0026CE7C
		public static void ChangeFontSize(int FontSize)
		{
			if (OO_00oOO.CurrentTable != null)
			{
				OO_00oOO.CurrentTable.Font = new Font(OO_00oOO.CurrentTable.Font.Name, (float)FontSize, OO_00oOO.CurrentTable.Font.Style);
				oO0__0Oo0 oO0__0Oo = OO_00oOO.CurrentTable.foxGrid;
				if (oO0__0Oo.TopRow > 0)
				{
					oO0__0Oo.AutoSizeCols(oO0__0Oo.TopRow, 0, oO0__0Oo.BottomRow, 0, 0, AutoSizeFlags.None);
				}
			}
		}

		/// <summary>
		/// 切换表字体的粗体样式
		/// </summary>
		// Token: 0x06005B1D RID: 23325 RVA: 0x0026ECEB File Offset: 0x0026CEEB
		public static void ToggleFontBold()
		{
			if (OO_00oOO.CurrentTable != null)
			{
				OO_00oOO.CurrentTable.Font = new Font(OO_00oOO.CurrentTable.Font, OO_00oOO.CurrentTable.Font.Style ^ FontStyle.Bold);
			}
		}

		/// <summary>
		/// 切换表字体的斜体样式
		/// </summary>
		// Token: 0x06005B1E RID: 23326 RVA: 0x0026ED1E File Offset: 0x0026CF1E
		public static void ToggleFontItalic()
		{
			if (OO_00oOO.CurrentTable != null)
			{
				OO_00oOO.CurrentTable.Font = new Font(OO_00oOO.CurrentTable.Font, OO_00oOO.CurrentTable.Font.Style ^ FontStyle.Italic);
			}
		}

		/// <summary>
		/// 切换表字体的下划线
		/// </summary>
		// Token: 0x06005B1F RID: 23327 RVA: 0x0026ED51 File Offset: 0x0026CF51
		public static void ToggleFontUnderLine()
		{
			if (OO_00oOO.CurrentTable != null)
			{
				OO_00oOO.CurrentTable.Font = new Font(OO_00oOO.CurrentTable.Font, OO_00oOO.CurrentTable.Font.Style ^ FontStyle.Underline);
			}
		}

		/// <summary>
		/// 设置背景颜色
		/// </summary>
		/// <param name="color">颜色</param>
		// Token: 0x06005B20 RID: 23328 RVA: 0x0026ED84 File Offset: 0x0026CF84
		public static void ChangeBackColor(Color color)
		{
			if (OO_00oOO.CurrentTable != null)
			{
				try
				{
					foreach (Table table in OO_00oOO.Tables)
					{
						if (table.DataTable == OO_00oOO.CurrentTable.DataTable)
						{
							if (table.foxGrid.Styles.Normal.BackColor == table.foxGrid.Styles.Alternate.BackColor)
							{
								table.foxGrid.Styles.Alternate.BackColor = color;
							}
							table.foxGrid.Styles.Normal.BackColor = color;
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
				OO_00oOO.CurrentTable.DataTable.frd_LookAndFeel.BackColor = color;
			}
		}

		/// <summary>
		/// 设置字体颜色
		/// </summary>
		/// <param name="color">颜色</param>
		// Token: 0x06005B21 RID: 23329 RVA: 0x0026EE58 File Offset: 0x0026D058
		public static void ChangeForeColor(Color color)
		{
			if (OO_00oOO.CurrentTable != null)
			{
				try
				{
					foreach (Table table in OO_00oOO.Tables)
					{
						if (table.DataTable == OO_00oOO.CurrentTable.DataTable)
						{
							if (table.foxGrid.Styles.Normal.ForeColor == table.foxGrid.Styles.Alternate.ForeColor)
							{
								table.foxGrid.Styles.Alternate.ForeColor = color;
							}
							table.foxGrid.Styles.Normal.ForeColor = color;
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
				OO_00oOO.CurrentTable.DataTable.frd_LookAndFeel.ForeColor = color;
			}
		}

		/// <summary>
		/// 设置交替行的背景颜色
		/// </summary>
		/// <param name="color"></param>
		// Token: 0x06005B22 RID: 23330 RVA: 0x0026EF2C File Offset: 0x0026D12C
		public static void ChangeAlterBackColor(Color color)
		{
			if (OO_00oOO.CurrentTable != null)
			{
				try
				{
					foreach (Table table in OO_00oOO.Tables)
					{
						if (table.DataTable == OO_00oOO.CurrentTable.DataTable)
						{
							if (color == table.foxGrid.Styles.Normal.BackColor)
							{
								table.foxGrid.Styles.Alternate.Clear(StyleElementFlags.BackColor);
							}
							else
							{
								table.foxGrid.Styles.Alternate.BackColor = color;
							}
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
				OO_00oOO.CurrentTable.DataTable.frd_LookAndFeel.AlterRowBackColor = color;
			}
		}

		/// <summary>
		/// 设置网格线颜色
		/// </summary>
		/// <param name="color">颜色</param>
		// Token: 0x06005B23 RID: 23331 RVA: 0x0026EFF0 File Offset: 0x0026D1F0
		public static void ChangeGridLineColor(Color color)
		{
			if (OO_00oOO.CurrentTable != null)
			{
				try
				{
					foreach (Table table in OO_00oOO.Tables)
					{
						if (table.DataTable == OO_00oOO.CurrentTable.DataTable)
						{
							table.foxGrid.Styles.Normal.Border.Color = color;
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
				OO_00oOO.CurrentTable.DataTable.frd_LookAndFeel.GridColor = color;
			}
		}

		/// <summary>
		/// 设置网格线方向
		/// </summary>
		/// <param name="Direction">网格线方向</param>
		// Token: 0x06005B24 RID: 23332 RVA: 0x0026F080 File Offset: 0x0026D280
		public static void ChangeGridLineDirection(GridLineDirectionEnum Direction)
		{
			if (OO_00oOO.CurrentTable != null)
			{
				try
				{
					foreach (Table table in OO_00oOO.Tables)
					{
						if (table.DataTable == OO_00oOO.CurrentTable.DataTable)
						{
							if (table.foxGrid.Styles.Normal.Border.Style == BorderStyleEnum.None)
							{
								table.foxGrid.Styles.Normal.Border.Style = BorderStyleEnum.Flat;
							}
							switch (Direction)
							{
							case GridLineDirectionEnum.Both:
								table.foxGrid.Styles.Normal.Border.Direction = BorderDirEnum.Both;
								break;
							case GridLineDirectionEnum.Horizontal:
								table.foxGrid.Styles.Normal.Border.Direction = BorderDirEnum.Horizontal;
								break;
							case GridLineDirectionEnum.Vertical:
								table.foxGrid.Styles.Normal.Border.Direction = BorderDirEnum.Vertical;
								break;
							}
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
				OO_00oOO.CurrentTable.DataTable.frd_LookAndFeel.GridLineDirection = Direction;
			}
		}

		/// <summary>
		/// 切换排序和筛选
		/// </summary>
		// Token: 0x06005B25 RID: 23333 RVA: 0x0026F1A4 File Offset: 0x0026D3A4
		[o_00__("")]
		public static void ToggleSortAndFilter()
		{
			Table table = OO_00oOO.CurrentTable;
			if (table != null)
			{
				table.ClearEditInfos();
				if (Operators.CompareString(table.View.get_Filter(), "", true) > 0 || Operators.CompareString(table.View.o_O0_O._OOO.(), "", true) > 0 || table.DataTable.InBackEndFilterMode)
				{
					if (Operators.CompareString(table.View.o_O0_O._OOO.(), "", true) > 0)
					{
						table.ApplySort = false;
					}
					else
					{
						table.View.o_.0oO.("");
						table.View.o0_000_O.OoOoo.();
					}
					if (Operators.CompareString(table.View.get_Filter(), "", true) > 0)
					{
						table.ApplyFilter = false;
					}
					else
					{
						table.View.oo0O.oo_O0__O.("");
					}
					if (table.AllowBackEndFilter)
					{
						table.DataTable.o__._.();
						return;
					}
				}
				else
				{
					table.ApplySort = true;
					if (table.AllowBackEndFilter)
					{
						table.DataTable.o__._.();
						return;
					}
					table.ApplyFilter = true;
				}
			}
		}

		/// <summary>
		/// 锁定表
		/// </summary>
		// Token: 0x06005B26 RID: 23334 RVA: 0x0026F2AC File Offset: 0x0026D4AC
		[o_00__("0034")]
		public static void Lock()
		{
			if (OO_00oOO.DataTables.AllowEdit && OO_00oOO.CurrentTable != null && !OO_00oOO.CurrentTable.DataTable.frd_IsInnerQuery && !OO_00oOO.CurrentTable.DataTable.frd_IsOuterQuery)
			{
				OO_00oOO.CurrentTable.O00O00oO.Oo0..oOoo0oOOo_._Oo.(new o0o_oooOO_ooO(OO_00oOO.CurrentTable.DataTable));
				OO_00oOO.CurrentTable.DataTable.AllowEdit = false;
			}
		}

		/// <summary>
		/// 取消锁定表
		/// </summary>
		// Token: 0x06005B27 RID: 23335 RVA: 0x0026F31C File Offset: 0x0026D51C
		[o_00__("0034")]
		public static void Unlock()
		{
			if (OO_00oOO.DataTables.AllowEdit && OO_00oOO.CurrentTable != null && !OO_00oOO.CurrentTable.DataTable.frd_IsInnerQuery && !OO_00oOO.CurrentTable.DataTable.frd_IsOuterQuery)
			{
				OO_00oOO.CurrentTable.O00O00oO.Oo0..oOoo0oOOo_._Oo.(new o0o_oooOO_ooO(OO_00oOO.CurrentTable.DataTable));
				OO_00oOO.CurrentTable.DataTable.AllowEdit = true;
			}
		}

		// Token: 0x06005B28 RID: 23336 RVA: 0x0026F38C File Offset: 0x0026D58C
		[EditorBrowsable(EditorBrowsableState.Never)]
		public static void GetAllValue()
		{
		}

		/// <summary>
		/// 导出为文本文件
		/// </summary>
		// Token: 0x06005B29 RID: 23337 RVA: 0x0026F390 File Offset: 0x0026D590
		[o_00__("0180")]
		public static void ExportToText()
		{
			O\u3002O\u3000\u3000 o_u3002O_u3000_u = new O\u3002O\u3000\u3000();
			if (o_u3002O_u3000_u.o.O0OO0__O.().ShowDialog() == DialogResult.OK)
			{
				o_u3002O_u3000_u.O.oooo0O_. = o_u3002O_u3000_u.o.O0OO0__O.().FileName;
				o_u3002O_u3000_u.Text = o_u3002O_u3000_u.Text + " - " + c.oo0o__o00O._.().FileSystem.GetName(o_u3002O_u3000_u.O.oooo0O_.);
				o_u3002O_u3000_u.ShowDialog();
			}
		}

		/// <summary>
		/// 导出为XML文件
		/// </summary>
		// Token: 0x06005B2A RID: 23338 RVA: 0x0026F3F4 File Offset: 0x0026D5F4
		public static void ExportToXML()
		{
			O\u3000\u3002\u3000\u3002\u3000\u3002 o_u3000_u3002_u3000_u3002_u3000_u = new O\u3000\u3002\u3000\u3002\u3000\u3002();
			if (o_u3000_u3002_u3000_u3002_u3000_u.o_o_00o0._.().ShowDialog() == DialogResult.OK)
			{
				o_u3000_u3002_u3000_u3002_u3000_u.oO.0O_O. = o_u3000_u3002_u3000_u3002_u3000_u.o_o_00o0._.().FileName;
				o_u3000_u3002_u3000_u3002_u3000_u.Text = o_u3000_u3002_u3000_u3002_u3000_u.Text + " - " + c.oo0o__o00O._.().FileSystem.GetName(o_u3000_u3002_u3000_u3002_u3000_u.oO.0O_O.);
				o_u3000_u3002_u3000_u3002_u3000_u.ShowDialog();
			}
		}

		/// <summary>
		/// 合并表
		/// </summary>
		// Token: 0x06005B2B RID: 23339 RVA: 0x0026F458 File Offset: 0x0026D658
		[o_00__("")]
		public static void Merge()
		{
			O\u3000\u3002\u3002O\u3002o\u3002 o_u3000_u3002_u3002O_u3002o_u = new O\u3000\u3002\u3002O\u3002o\u3002("");
			if (o_u3000_u3002_u3002O_u3002o_u.OoO0.0O00__.())
			{
				o_u3000_u3002_u3002O_u3002o_u.Oo__0oO.OOO0.();
				o_u3000_u3002_u3002O_u3002o_u.ShowDialog();
			}
		}

		/// <summary>
		/// 快速合并
		/// </summary>
		// Token: 0x06005B2C RID: 23340 RVA: 0x0026F488 File Offset: 0x0026D688
		[o_00__("0187")]
		public static void QuickMerge()
		{
			OpenFileDialog openFileDialog = new OpenFileDialog();
			openFileDialog.Filter = "Excel(*.xls,*.xlsx)|*.XLS;*.XLSX|Access(*.mdb,*.accdb)|*.MDB;*.ACCDB|dBASE(*.dbf)|*.DBF|Text(*.txt)|*.TXT";
			if (openFileDialog.ShowDialog() == DialogResult.OK)
			{
				new O\u3000\u3002\u3002O\u3002o\u3002(openFileDialog.FileName, true).ShowDialog();
			}
		}

		/// <summary>
		/// 从XML文件合并
		/// </summary>
		// Token: 0x06005B2D RID: 23341 RVA: 0x0026F4C4 File Offset: 0x0026D6C4
		public static void MergeFromXML()
		{
			o\u3002\u3000\u3000\u3000\u3000\u3002\u3002\u3002\u3002 o_u3002_u3000_u3000_u3000_u3000_u3002_u3002_u3002_u = new o\u3002\u3000\u3000\u3000\u3000\u3002\u3002\u3002\u3002();
			if (o_u3002_u3000_u3000_u3000_u3000_u3002_u3002_u3002_u.oo___oo00o0O._.().ShowDialog() == DialogResult.OK)
			{
				o_u3002_u3000_u3000_u3000_u3000_u3002_u3002_u3002_u.Oo0o.O. = o_u3002_u3000_u3000_u3000_u3000_u3002_u3002_u3002_u.oo___oo00o0O._.().FileName;
				o_u3002_u3000_u3000_u3000_u3000_u3002_u3002_u3002_u.Text = o_u3002_u3000_u3000_u3000_u3000_u3002_u3002_u3002_u.Text + " - " + c.oo0o__o00O._.().FileSystem.GetName(o_u3002_u3000_u3000_u3000_u3000_u3002_u3002_u3002_u.Oo0o.O.);
				o_u3002_u3000_u3000_u3000_u3000_u3002_u3002_u3002_u.oo___oo00o0O._.();
				o_u3002_u3000_u3000_u3000_u3000_u3002_u3002_u3002_u.ShowDialog();
			}
		}

		/// <summary>
		/// 从文本文件合并
		/// </summary>
		// Token: 0x06005B2E RID: 23342 RVA: 0x0026F530 File Offset: 0x0026D730
		[o_00__("0187")]
		public static void MergeFromText()
		{
			O\u3000\u3000 o_u3000_u = new O\u3000\u3000();
			if (o_u3000_u.o0._0.().ShowDialog() == DialogResult.OK)
			{
				o_u3000_u.oOo.0ooo0o_O. = o_u3000_u.o0._0.().FileName;
				o_u3000_u.O_oO.0.();
				o_u3000_u.ShowDialog();
			}
		}

		/// <summary>
		/// 设置停靠位置,仅对关联表有效
		/// </summary>
		// Token: 0x06005B2F RID: 23343 RVA: 0x0026F56F File Offset: 0x0026D76F
		[o_00__("0094")]
		public static void DockSetting()
		{
			if (O0_0_O__.o_0O_0oo.oo0.() && OO_00oOO.CurrentTable != null && OO_00oOO.CurrentTable.IsRelation)
			{
				new O\u3002\u3000(OO_00oOO.CurrentTable).ShowDialog();
			}
		}

		// Token: 0x06005B30 RID: 23344 RVA: 0x0026F59B File Offset: 0x0026D79B
		[EditorBrowsable(EditorBrowsableState.Never)]
		public static void StatusViewer()
		{
		}

		/// <summary>
		/// 保存表视图
		/// </summary>
		// Token: 0x06005B31 RID: 23345 RVA: 0x0026F59D File Offset: 0x0026D79D
		[o_00__("0191")]
		public static void SaveTableView()
		{
			if (OO_00oOO.CurrentTable != null)
			{
				new O\u3002\u3002\u3000\u3000\u3002\u3002(OO_00oOO.CurrentTable).ShowDialog();
			}
		}

		/// <summary>
		/// 打开表视图管理窗口
		/// </summary>
		// Token: 0x06005B32 RID: 23346 RVA: 0x0026F5B6 File Offset: 0x0026D7B6
		[o_00__("0191")]
		public static void TableViewManager()
		{
			if (OO_00oOO.CurrentTable != null)
			{
				new O\u3002\u3000\u3002(OO_00oOO.CurrentTable).ShowDialog();
			}
		}

		// Token: 0x06005B33 RID: 23347 RVA: 0x0026F5CF File Offset: 0x0026D7CF
		[EditorBrowsable(EditorBrowsableState.Never)]
		public static void Refresh()
		{
			Table.Load();
		}

		/// <summary>
		/// 重新加载表数据
		/// </summary>
		// Token: 0x06005B34 RID: 23348 RVA: 0x0026F5D8 File Offset: 0x0026D7D8
		[o_00__("0115")]
		public static void Load()
		{
			if (OO_00oOO.CurrentTable != null)
			{
				Main.ProcessForm.O0O.O_O000o0O.("正在同步" + OO_00oOO.CurrentTable.Name + "，请稍候...");
				Main.ProcessForm.Show();
				Application.DoEvents();
				OO_00oOO.CurrentTable.DataTable.O0._O0OoO0____.(true, null);
				Main.ProcessForm.Close();
			}
		}

		/// <summary>
		/// 开分组统计设置窗口，并加载最近一次统计的设置
		/// </summary>
		// Token: 0x06005B35 RID: 23349 RVA: 0x0026F639 File Offset: 0x0026D839
		[o_00__("0158")]
		public static void BuildGroupTable()
		{
			if (Table.Oo.o_0O_.())
			{
				new j6(false).ShowDialog();
				OO_00oOO.MainTable.foxGrid.Focus();
			}
		}

		/// <summary>
		/// 打开分组统计设置窗口，不加载最近一次统计的设置
		/// </summary>
		// Token: 0x06005B36 RID: 23350 RVA: 0x0026F65E File Offset: 0x0026D85E
		[o_00__("0158")]
		public static void NewGroupTable()
		{
			if (Table.Oo.o_0O_.())
			{
				new j6(true).ShowDialog();
				OO_00oOO.MainTable.foxGrid.Focus();
			}
		}

		/// <summary>
		/// 根据最近一次的设置，重新生成分组统计表
		/// </summary>
		// Token: 0x06005B37 RID: 23351 RVA: 0x0026F684 File Offset: 0x0026D884
		[o_00__("0158")]
		public static void RebuildGroupTable()
		{
			if (Table.Oo.o_0O_.())
			{
				GroupTableBuilder o__oO.00_o. = OO_00oOO.CurrentTable.O__oO.00_o.;
				if (o__oO.00_o. != null)
				{
					if (OO_00oOO.CurrentTable.OO_OoOO.O0o_. != null && OO_00oOO.CurrentTable.OO_OoOO.O0o_..FindForm() == Main.O0.oOO00. && Operators.CompareString(OO_00oOO.CurrentTable.DataTable.LoadTop, "", true) > 0 && OO_00oOO.CurrentTable.AllowBackEndFilter)
					{
						string text = "";
						if (!o__oO.00_o..FromAll)
						{
							text = OO_00oOO.CurrentTable.DataTable.LoadFilter;
						}
						if (Operators.CompareString(o__oO.00_o..ExtendFilter, "", true) > 0)
						{
							if (Operators.CompareString(text, "", true) > 0)
							{
								text = "(" + text + ") And " + o__oO.00_o..ExtendFilter;
							}
							else
							{
								text = o__oO.00_o..ExtendFilter;
							}
						}
						bool fromServer = o__oO.00_o..FromServer;
						o__oO.00_o..FromServer = true;
						o__oO.00_o..Filter = text;
						o__oO.00_o..Build();
						o__oO.00_o..FromServer = fromServer;
					}
					else
					{
						string text2 = OooOOoOOo.o0oo.0O00_o.(OO_00oOO.CurrentTable, o__oO.00_o..FromServer);
						if (Operators.CompareString(o__oO.00_o..ExtendFilter, "", true) > 0)
						{
							if (Operators.CompareString(text2, "", true) > 0)
							{
								text2 = "(" + text2 + ") And " + o__oO.00_o..ExtendFilter;
							}
							else
							{
								text2 = o__oO.00_o..ExtendFilter;
							}
						}
						o__oO.00_o..Filter = text2;
						o__oO.00_o..Build();
					}
					if (OO_00oOO.Tables.get_Contains(o__oO.00_o..TableName))
					{
						OO_00oOO.MainTable = OO_00oOO.Tables[o__oO.00_o..TableName];
						return;
					}
				}
				else
				{
					Table.BuildGroupTable();
				}
			}
		}

		/// <summary>
		/// 打开交叉统计设置窗口，并加载最近一次统计的设置
		/// </summary>
		// Token: 0x06005B38 RID: 23352 RVA: 0x0026F818 File Offset: 0x0026DA18
		[o_00__("0165")]
		public static void BuildCrossTable()
		{
			if (Table.Oo.o_0O_.())
			{
				new me(false).ShowDialog();
				OO_00oOO.MainTable.foxGrid.Focus();
			}
		}

		/// <summary>
		/// 打开交叉统计设置窗口，不加载最近一次统计的设置
		/// </summary>
		// Token: 0x06005B39 RID: 23353 RVA: 0x0026F83D File Offset: 0x0026DA3D
		[o_00__("0165")]
		public static void NewCrossTable()
		{
			if (Table.Oo.o_0O_.())
			{
				new me(true).ShowDialog();
				OO_00oOO.MainTable.foxGrid.Focus();
			}
		}

		/// <summary>
		/// 根据最近一次的设置，重新生成交叉统计表
		/// </summary>
		// Token: 0x06005B3A RID: 23354 RVA: 0x0026F864 File Offset: 0x0026DA64
		[o_00__("0165")]
		public static void RebuildCrossTable()
		{
			if (Table.Oo.o_0O_.())
			{
				CrossTableBuilder o__oO.00_o. = OO_00oOO.CurrentTable.O__oO.00_o.;
				if (o__oO.00_o. != null)
				{
					if (OO_00oOO.CurrentTable.OO_OoOO.O0o_. != null && OO_00oOO.CurrentTable.OO_OoOO.O0o_..FindForm() == Main.O0.oOO00. && Operators.CompareString(OO_00oOO.CurrentTable.DataTable.LoadTop, "", true) > 0 && OO_00oOO.CurrentTable.AllowBackEndFilter)
					{
						string text = "";
						if (!o__oO.00_o..FromAll)
						{
							text = OO_00oOO.CurrentTable.DataTable.LoadFilter;
						}
						if (Operators.CompareString(o__oO.00_o..ExtendFilter, "", true) > 0)
						{
							if (Operators.CompareString(text, "", true) > 0)
							{
								text = "(" + text + ") And " + o__oO.00_o..ExtendFilter;
							}
							else
							{
								text = o__oO.00_o..ExtendFilter;
							}
						}
						bool fromServer = o__oO.00_o..FromServer;
						o__oO.00_o..FromServer = true;
						o__oO.00_o..Filter = text;
						o__oO.00_o..Build();
						o__oO.00_o..FromServer = fromServer;
					}
					else
					{
						string text2 = OooOOoOOo.o0oo.0O00_o.(OO_00oOO.CurrentTable, o__oO.00_o..FromServer);
						if (Operators.CompareString(o__oO.00_o..ExtendFilter, "", true) > 0)
						{
							if (Operators.CompareString(text2, "", true) > 0)
							{
								text2 = text2 + " And " + o__oO.00_o..ExtendFilter;
							}
							else
							{
								text2 = o__oO.00_o..ExtendFilter;
							}
						}
						o__oO.00_o..Filter = text2;
						o__oO.00_o..Build();
					}
					if (OO_00oOO.Tables.get_Contains(o__oO.00_o..TableName))
					{
						OO_00oOO.MainTable = OO_00oOO.Tables[o__oO.00_o..TableName];
						return;
					}
				}
				else
				{
					Table.BuildCrossTable();
				}
			}
		}

		// Token: 0x06005B3B RID: 23355 RVA: 0x0026F9F4 File Offset: 0x0026DBF4
		internal static bool <<EMPTY_NAME>>()
		{
			bool result;
			if ((OO_00oOO.CurrentTable == null || OO_00oOO.CurrentTable.Rows.Count < 2) && Operators.CompareString(OO_00oOO.CurrentTable.DataTable.LoadFilter, "", true) == 0)
			{
				MessageBox.Show("至少要有多于一行的数据，才能进行分组统计！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
				result = false;
			}
			else
			{
				result = true;
			}
			return result;
		}

		// Token: 0x06005B3C RID: 23356 RVA: 0x0026FA50 File Offset: 0x0026DC50
		[EditorBrowsable(EditorBrowsableState.Never)]
		public static void Move()
		{
			MessageBox.Show("用鼠标左右拖动表标题，即可调整表的位置！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
		}

		/// <summary>
		/// 打开Excel报表管理器
		/// </summary>
		// Token: 0x06005B3D RID: 23357 RVA: 0x0026FA65 File Offset: 0x0026DC65
		[o_00__("0199")]
		public static void ExcelReportManager()
		{
			if (Operators.CompareString(OO_00oOO.ProjectFile, O00O0_oo_.O00O0O_0.0_oo., true) == 0)
			{
				MessageBox.Show("必须先保存项目，才能管理报表模版！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
				return;
			}
			new O\u3000\u3002\u3002\u3000\u3002\u3002().ShowDialog();
		}

		/// <summary>
		/// 打开Word报表管理器
		/// </summary>
		// Token: 0x06005B3E RID: 23358 RVA: 0x0026FA98 File Offset: 0x0026DC98
		[o_00__("2879")]
		public static void WordReportManager()
		{
			if (Operators.CompareString(OO_00oOO.ProjectFile, O00O0_oo_.O00O0O_0.0_oo., true) == 0)
			{
				MessageBox.Show("必须先保存项目，才能管理报表模版！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
				return;
			}
			new O0\u3000\u3002\u3002\u3000\u3002\u3000().ShowDialog();
		}

		/// <summary>
		/// 打开专业报表管理器
		/// </summary>
		// Token: 0x06005B3F RID: 23359 RVA: 0x0026FACB File Offset: 0x0026DCCB
		public static void CodeReportManager()
		{
			if (O0_0_O__.o_0O_0oo.oo0.())
			{
				new O\u3002\u3002O\u3002\u3000\u3000\u3002().ShowDialog();
			}
		}

		/// <summary>
		/// 回收已经删除的行
		/// </summary>
		// Token: 0x06005B40 RID: 23360 RVA: 0x0026FAE0 File Offset: 0x0026DCE0
		[o_00__("1632")]
		public static void Recyle()
		{
			if (OO_00oOO.CurrentTable.DataTable.BaseTable.Select("", "", DataViewRowState.Deleted).Length == 0)
			{
				MessageBox.Show("没有可回收的删除行！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
				return;
			}
			new o\u3002\u3000\u3002\u3000\u3000\u3002\u3002\u3000\u3002\u3000\u3000\u3000(OO_00oOO.CurrentTable.DataTable).ShowDialog();
		}

		/// <summary>
		/// 左移表
		/// </summary>
		// Token: 0x06005B41 RID: 23361 RVA: 0x0026FB3C File Offset: 0x0026DD3C
		public static void MoveLeft()
		{
			int selectedIndex = Main.O0.oOO00..oO00_.O.().SelectedIndex;
			if (selectedIndex > 0)
			{
				ShareLibriay.LockWindowUpdate(OO_00oOO.BaseMainForm.Handle);
				OO_00oOO.BaseMainForm.SuspendLayout();
				O_O_o_o_O_o o_O_o_o_O_o = Main.O0.oOO00..oO00_.O.();
				o_O_o_o_O_o.SuspendLayout();
				o_O_o_o_O_o.TabPages.Insert(selectedIndex - 1, o_O_o_o_O_o.SelectedTab);
				o_O_o_o_O_o.SelectedIndex = selectedIndex - 1;
				o_O_o_o_O_o.ResumeLayout();
				OO_00oOO.BaseMainForm.ResumeLayout();
				ShareLibriay.LockWindowUpdate(IntPtr.Zero);
			}
		}

		/// <summary>
		/// 右移表
		/// </summary>
		// Token: 0x06005B42 RID: 23362 RVA: 0x0026FBC4 File Offset: 0x0026DDC4
		public static void MoveRight()
		{
			int selectedIndex = Main.O0.oOO00..oO00_.O.().SelectedIndex;
			O_O_o_o_O_o o_O_o_o_O_o = Main.O0.oOO00..oO00_.O.();
			if (selectedIndex < o_O_o_o_O_o.TabPages.Count - 1)
			{
				ShareLibriay.LockWindowUpdate(OO_00oOO.BaseMainForm.Handle);
				OO_00oOO.BaseMainForm.SuspendLayout();
				o_O_o_o_O_o.SuspendLayout();
				o_O_o_o_O_o.TabPages.Insert(selectedIndex + 1, o_O_o_o_O_o.SelectedTab);
				o_O_o_o_O_o.SelectedIndex = selectedIndex + 1;
				o_O_o_o_O_o.ResumeLayout();
				OO_00oOO.BaseMainForm.ResumeLayout();
				ShareLibriay.LockWindowUpdate(IntPtr.Zero);
			}
		}

		/// <summary>
		/// 设置标志列
		/// </summary>
		// Token: 0x06005B43 RID: 23363 RVA: 0x0026FC56 File Offset: 0x0026DE56
		[o_00__("1797")]
		public static void SetFunctionColumn()
		{
			OO_00oOO.DataTables.Save();
			new OO_\u3002_\u3002\u3000\u3000\u3002\u3002\u3002
			{
				Owner = Main.O0.oOO00.
			}.ShowDialog();
		}

		/// <summary>
		/// 内联MRP统计
		/// </summary>
		// Token: 0x06005B44 RID: 23364 RVA: 0x0026FC79 File Offset: 0x0026DE79
		[o_00__("3337")]
		public static void InlineMRPBuilder()
		{
			new o_\u3000\u3000\u3000\u3002O\u3002
			{
				Owner = Main.O0.oOO00.
			}.ShowDialog();
		}

		/// <summary>
		/// 层级MRP统计
		/// </summary>
		// Token: 0x06005B45 RID: 23365 RVA: 0x0026FC91 File Offset: 0x0026DE91
		[o_00__("3341")]
		public static void LayersMRPBuilder()
		{
			new di
			{
				Owner = Main.O0.oOO00.
			}.ShowDialog();
		}

		/// <summary>
		/// 内联分组统计
		/// </summary>
		// Token: 0x06005B46 RID: 23366 RVA: 0x0026FCA9 File Offset: 0x0026DEA9
		[o_00__("3342")]
		public static void InlineGroupBuilder()
		{
			new hy
			{
				Owner = Main.O0.oOO00.
			}.ShowDialog();
		}

		/// <summary>
		/// 层级分组统计
		/// </summary>
		// Token: 0x06005B47 RID: 23367 RVA: 0x0026FCC1 File Offset: 0x0026DEC1
		[o_00__("3347")]
		public static void LayersGroupBuilder()
		{
			new ev
			{
				Owner = Main.O0.oOO00.
			}.ShowDialog();
		}

		/// <summary>
		/// 设置折叠模式
		/// </summary>
		// Token: 0x06005B48 RID: 23368 RVA: 0x0026FCDC File Offset: 0x0026DEDC
		[o_00__("3318")]
		public static void SetGridTree()
		{
			Table table = OO_00oOO.MainTable;
			if (table != null && new O_\u3000(table)
			{
				Owner = Main.O0.oOO00.
			}.ShowDialog() == DialogResult.OK)
			{
				table.NeedSaveSetting = true;
				table.O.O0_00o.(true);
			}
		}

		/// <summary>
		/// 关闭折叠模式
		/// </summary>
		// Token: 0x06005B49 RID: 23369 RVA: 0x0026FD19 File Offset: 0x0026DF19
		public static void CloseGridTree()
		{
			OO_00oOO.MainTable.CloseGridTree();
		}

		/// <summary>
		/// 根据最近一次设置，重新生成折叠模式
		/// </summary>
		// Token: 0x06005B4A RID: 23370 RVA: 0x0026FD25 File Offset: 0x0026DF25
		public static void ShowGridTree()
		{
			if (!OO_00oOO.MainTable.ShowGridTree())
			{
				Table.SetGridTree();
			}
		}

		/// <summary>
		/// 批量更新数据
		/// </summary>
		// Token: 0x06005B4B RID: 23371 RVA: 0x0026FD38 File Offset: 0x0026DF38
		[o_00__("3377")]
		public static void BatchUpdate()
		{
			new O\u3000\u3000\u3002\u3000\u3002\u3000\u3000\u3000(false)
			{
				Owner = Main.O0.oOO00.
			}.ShowDialog();
		}

		/// <summary>
		/// 批量复制数据
		/// </summary>
		// Token: 0x06005B4C RID: 23372 RVA: 0x0026FD51 File Offset: 0x0026DF51
		[o_00__("3378")]
		public static void BatchCopy()
		{
			new O\u3000\u3000\u3002\u3000\u3002\u3000\u3000\u3000(true)
			{
				Owner = Main.O0.oOO00.
			}.ShowDialog();
		}
	}
}
