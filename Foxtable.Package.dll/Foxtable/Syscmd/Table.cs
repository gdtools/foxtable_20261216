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
	// Token: 0x02000533 RID: 1331
	[StandardModule]
	public sealed class Table
	{
		// Token: 0x06005813 RID: 22547 RVA: 0x0022DF9F File Offset: 0x0022C19F
		internal static bool <<EMPTY_NAME>>()
		{
			return true;
		}

		// Token: 0x06005814 RID: 22548 RVA: 0x0022DFA2 File Offset: 0x0022C1A2
		[o_00__("0003")]
		public static void AddDataTable()
		{
		}

		// Token: 0x06005815 RID: 22549 RVA: 0x0022DFA4 File Offset: 0x0022C1A4
		[o_00__("0193")]
		public static void ModiStructure()
		{
		}

		// Token: 0x06005816 RID: 22550 RVA: 0x0022DFA6 File Offset: 0x0022C1A6
		[o_00__("0192")]
		public static void Copy()
		{
		}

		// Token: 0x06005817 RID: 22551 RVA: 0x0022DFA8 File Offset: 0x0022C1A8
		[o_00__("0626")]
		public static void AddTemporaryTable()
		{
		}

		// Token: 0x06005818 RID: 22552 RVA: 0x0022DFAA File Offset: 0x0022C1AA
		[o_00__("1812")]
		public static void OuterTableManager()
		{
		}

		// Token: 0x06005819 RID: 22553 RVA: 0x0022DFAC File Offset: 0x0022C1AC
		[o_00__("2321")]
		public static void QueryManager()
		{
		}

		// Token: 0x0600581A RID: 22554 RVA: 0x0022DFAE File Offset: 0x0022C1AE
		[EditorBrowsable(EditorBrowsableState.Never)]
		public static void AddOuterTable()
		{
		}

		// Token: 0x0600581B RID: 22555 RVA: 0x0022DFB0 File Offset: 0x0022C1B0
		[EditorBrowsable(EditorBrowsableState.Never)]
		public static void ModifyOuterTableSetting()
		{
		}

		// Token: 0x0600581C RID: 22556 RVA: 0x0022DFB2 File Offset: 0x0022C1B2
		[EditorBrowsable(EditorBrowsableState.Never)]
		public static void AddOuterQuery()
		{
		}

		// Token: 0x0600581D RID: 22557 RVA: 0x0022DFB4 File Offset: 0x0022C1B4
		[EditorBrowsable(EditorBrowsableState.Never)]
		public static void ModifyOuterQuerySetting()
		{
		}

		// Token: 0x0600581E RID: 22558 RVA: 0x0022DFB6 File Offset: 0x0022C1B6
		[EditorBrowsable(EditorBrowsableState.Never)]
		public static void AddInnerQuery()
		{
		}

		// Token: 0x0600581F RID: 22559 RVA: 0x0022DFB8 File Offset: 0x0022C1B8
		[EditorBrowsable(EditorBrowsableState.Never)]
		public static void ModifyInnerQuery()
		{
		}

		// Token: 0x06005820 RID: 22560 RVA: 0x0022DFBA File Offset: 0x0022C1BA
		[o_00__("0022")]
		public static void Delete()
		{
		}

		// Token: 0x06005821 RID: 22561 RVA: 0x0022DFBC File Offset: 0x0022C1BC
		[o_00__("0009")]
		public static void Rename()
		{
		}

		// Token: 0x06005822 RID: 22562 RVA: 0x0022DFC0 File Offset: 0x0022C1C0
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

		// Token: 0x06005823 RID: 22563 RVA: 0x0022E6B0 File Offset: 0x0022C8B0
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

		// Token: 0x06005824 RID: 22564 RVA: 0x0022EAFC File Offset: 0x0022CCFC
		[o_00__("0091")]
		public static void ModifyDataRelation()
		{
		}

		// Token: 0x06005825 RID: 22565 RVA: 0x0022EAFE File Offset: 0x0022CCFE
		[o_00__("0011")]
		public static void ModifyProperty()
		{
			if (O0_0_O__.o_0O_0oo.oo0.() && OO_00oOO.CurrentTable != null)
			{
				OO_00oOO.CurrentTable.DataTable.AddByCode;
			}
		}

		// Token: 0x06005826 RID: 22566 RVA: 0x0022EB1E File Offset: 0x0022CD1E
		[o_00__("0656")]
		public static void ModifyUserCellStyle()
		{
			if (O0_0_O__.o_0O_0oo.oo0.() && OO_00oOO.CurrentTable != null && !OO_00oOO.CurrentTable.DataTable.AddByCode)
			{
				new o\u3002\u3002_\u3000\u3002\u3000\u3002\u3002\u3002\u3000\u3000\u3000(OO_00oOO.CurrentTable.DataTable).ShowDialog();
			}
		}

		// Token: 0x06005827 RID: 22567 RVA: 0x0022EB54 File Offset: 0x0022CD54
		[o_00__("0013")]
		public static void ModifyLookAndFeel()
		{
			if (O0_0_O__.o_0O_0oo.oo0.() && OO_00oOO.CurrentTable != null && !OO_00oOO.CurrentTable.DataTable.AddByCode)
			{
				new OO\u3002\u3002\u3000\u3002\u3000(OO_00oOO.CurrentTable.DataTable).ShowDialog();
			}
		}

		// Token: 0x06005828 RID: 22568 RVA: 0x0022EB8A File Offset: 0x0022CD8A
		[o_00__("0157")]
		public static void SetMergeMode()
		{
			if (OO_00oOO.CurrentTable != null)
			{
				new O\u3000\u3002\u3002\u3000\u3000\u3000\u3002\u3000(OO_00oOO.CurrentTable).ShowDialog();
			}
		}

		// Token: 0x06005829 RID: 22569 RVA: 0x0022EBA4 File Offset: 0x0022CDA4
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

		// Token: 0x0600582A RID: 22570 RVA: 0x0022EBF1 File Offset: 0x0022CDF1
		[o_00__("00144")]
		public static void SetSubtotalMode()
		{
			if (OO_00oOO.CurrentTable != null)
			{
				new du(OO_00oOO.CurrentTable, false).ShowDialog();
			}
		}

		// Token: 0x0600582B RID: 22571 RVA: 0x0022EC0B File Offset: 0x0022CE0B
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

		// Token: 0x0600582C RID: 22572 RVA: 0x0022EC47 File Offset: 0x0022CE47
		[o_00__("00144")]
		public static void NewSubtotalMode()
		{
			if (OO_00oOO.CurrentTable != null)
			{
				new du(OO_00oOO.CurrentTable, true).ShowDialog();
			}
		}

		// Token: 0x0600582D RID: 22573 RVA: 0x0022EC64 File Offset: 0x0022CE64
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

		// Token: 0x0600582E RID: 22574 RVA: 0x0022ECE4 File Offset: 0x0022CEE4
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

		// Token: 0x0600582F RID: 22575 RVA: 0x0022EE94 File Offset: 0x0022D094
		[o_00__("2748")]
		public static void SetGrandTotal()
		{
			if (OO_00oOO.CurrentTable != null)
			{
				new o\u3000\u3002(OO_00oOO.CurrentTable).ShowDialog();
			}
		}

		// Token: 0x06005830 RID: 22576 RVA: 0x0022EEB0 File Offset: 0x0022D0B0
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

		// Token: 0x06005831 RID: 22577 RVA: 0x0022EEF8 File Offset: 0x0022D0F8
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

		// Token: 0x06005832 RID: 22578 RVA: 0x0022EF68 File Offset: 0x0022D168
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

		// Token: 0x06005833 RID: 22579 RVA: 0x0022EFD7 File Offset: 0x0022D1D7
		public static void ToggleFontBold()
		{
			if (OO_00oOO.CurrentTable != null)
			{
				OO_00oOO.CurrentTable.Font = new Font(OO_00oOO.CurrentTable.Font, OO_00oOO.CurrentTable.Font.Style ^ FontStyle.Bold);
			}
		}

		// Token: 0x06005834 RID: 22580 RVA: 0x0022F00A File Offset: 0x0022D20A
		public static void ToggleFontItalic()
		{
			if (OO_00oOO.CurrentTable != null)
			{
				OO_00oOO.CurrentTable.Font = new Font(OO_00oOO.CurrentTable.Font, OO_00oOO.CurrentTable.Font.Style ^ FontStyle.Italic);
			}
		}

		// Token: 0x06005835 RID: 22581 RVA: 0x0022F03D File Offset: 0x0022D23D
		public static void ToggleFontUnderLine()
		{
			if (OO_00oOO.CurrentTable != null)
			{
				OO_00oOO.CurrentTable.Font = new Font(OO_00oOO.CurrentTable.Font, OO_00oOO.CurrentTable.Font.Style ^ FontStyle.Underline);
			}
		}

		// Token: 0x06005836 RID: 22582 RVA: 0x0022F070 File Offset: 0x0022D270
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

		// Token: 0x06005837 RID: 22583 RVA: 0x0022F144 File Offset: 0x0022D344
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

		// Token: 0x06005838 RID: 22584 RVA: 0x0022F218 File Offset: 0x0022D418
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

		// Token: 0x06005839 RID: 22585 RVA: 0x0022F2DC File Offset: 0x0022D4DC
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

		// Token: 0x0600583A RID: 22586 RVA: 0x0022F36C File Offset: 0x0022D56C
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

		// Token: 0x0600583B RID: 22587 RVA: 0x0022F490 File Offset: 0x0022D690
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

		// Token: 0x0600583C RID: 22588 RVA: 0x0022F598 File Offset: 0x0022D798
		[o_00__("0034")]
		public static void Lock()
		{
			if (OO_00oOO.DataTables.AllowEdit && OO_00oOO.CurrentTable != null && !OO_00oOO.CurrentTable.DataTable.frd_IsInnerQuery && !OO_00oOO.CurrentTable.DataTable.frd_IsOuterQuery)
			{
				OO_00oOO.CurrentTable.O00O00oO.Oo0..oOoo0oOOo_._Oo.(new o0o_oooOO_ooO(OO_00oOO.CurrentTable.DataTable));
				OO_00oOO.CurrentTable.DataTable.AllowEdit = false;
			}
		}

		// Token: 0x0600583D RID: 22589 RVA: 0x0022F608 File Offset: 0x0022D808
		[o_00__("0034")]
		public static void Unlock()
		{
			if (OO_00oOO.DataTables.AllowEdit && OO_00oOO.CurrentTable != null && !OO_00oOO.CurrentTable.DataTable.frd_IsInnerQuery && !OO_00oOO.CurrentTable.DataTable.frd_IsOuterQuery)
			{
				OO_00oOO.CurrentTable.O00O00oO.Oo0..oOoo0oOOo_._Oo.(new o0o_oooOO_ooO(OO_00oOO.CurrentTable.DataTable));
				OO_00oOO.CurrentTable.DataTable.AllowEdit = true;
			}
		}

		// Token: 0x0600583E RID: 22590 RVA: 0x0022F678 File Offset: 0x0022D878
		[EditorBrowsable(EditorBrowsableState.Never)]
		public static void GetAllValue()
		{
		}

		// Token: 0x0600583F RID: 22591 RVA: 0x0022F67C File Offset: 0x0022D87C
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

		// Token: 0x06005840 RID: 22592 RVA: 0x0022F6E0 File Offset: 0x0022D8E0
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

		// Token: 0x06005841 RID: 22593 RVA: 0x0022F744 File Offset: 0x0022D944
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

		// Token: 0x06005842 RID: 22594 RVA: 0x0022F774 File Offset: 0x0022D974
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

		// Token: 0x06005843 RID: 22595 RVA: 0x0022F7B0 File Offset: 0x0022D9B0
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

		// Token: 0x06005844 RID: 22596 RVA: 0x0022F81C File Offset: 0x0022DA1C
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

		// Token: 0x06005845 RID: 22597 RVA: 0x0022F85B File Offset: 0x0022DA5B
		[o_00__("0094")]
		public static void DockSetting()
		{
			if (O0_0_O__.o_0O_0oo.oo0.() && OO_00oOO.CurrentTable != null && OO_00oOO.CurrentTable.IsRelation)
			{
				new O\u3002\u3000(OO_00oOO.CurrentTable).ShowDialog();
			}
		}

		// Token: 0x06005846 RID: 22598 RVA: 0x0022F887 File Offset: 0x0022DA87
		[EditorBrowsable(EditorBrowsableState.Never)]
		public static void StatusViewer()
		{
		}

		// Token: 0x06005847 RID: 22599 RVA: 0x0022F889 File Offset: 0x0022DA89
		[o_00__("0191")]
		public static void SaveTableView()
		{
			if (OO_00oOO.CurrentTable != null)
			{
				new O\u3002\u3002\u3000\u3000\u3002\u3002(OO_00oOO.CurrentTable).ShowDialog();
			}
		}

		// Token: 0x06005848 RID: 22600 RVA: 0x0022F8A2 File Offset: 0x0022DAA2
		[o_00__("0191")]
		public static void TableViewManager()
		{
			if (OO_00oOO.CurrentTable != null)
			{
				new O\u3002\u3000\u3002(OO_00oOO.CurrentTable).ShowDialog();
			}
		}

		// Token: 0x06005849 RID: 22601 RVA: 0x0022F8BB File Offset: 0x0022DABB
		[EditorBrowsable(EditorBrowsableState.Never)]
		public static void Refresh()
		{
			Table.Load();
		}

		// Token: 0x0600584A RID: 22602 RVA: 0x0022F8C4 File Offset: 0x0022DAC4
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

		// Token: 0x0600584B RID: 22603 RVA: 0x0022F925 File Offset: 0x0022DB25
		[o_00__("0158")]
		public static void BuildGroupTable()
		{
			if (Table.Oo.o_0O_.())
			{
				new j6(false).ShowDialog();
				OO_00oOO.MainTable.foxGrid.Focus();
			}
		}

		// Token: 0x0600584C RID: 22604 RVA: 0x0022F94A File Offset: 0x0022DB4A
		[o_00__("0158")]
		public static void NewGroupTable()
		{
			if (Table.Oo.o_0O_.())
			{
				new j6(true).ShowDialog();
				OO_00oOO.MainTable.foxGrid.Focus();
			}
		}

		// Token: 0x0600584D RID: 22605 RVA: 0x0022F970 File Offset: 0x0022DB70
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

		// Token: 0x0600584E RID: 22606 RVA: 0x0022FB04 File Offset: 0x0022DD04
		[o_00__("0165")]
		public static void BuildCrossTable()
		{
			if (Table.Oo.o_0O_.())
			{
				new me(false).ShowDialog();
				OO_00oOO.MainTable.foxGrid.Focus();
			}
		}

		// Token: 0x0600584F RID: 22607 RVA: 0x0022FB29 File Offset: 0x0022DD29
		[o_00__("0165")]
		public static void NewCrossTable()
		{
			if (Table.Oo.o_0O_.())
			{
				new me(true).ShowDialog();
				OO_00oOO.MainTable.foxGrid.Focus();
			}
		}

		// Token: 0x06005850 RID: 22608 RVA: 0x0022FB50 File Offset: 0x0022DD50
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

		// Token: 0x06005851 RID: 22609 RVA: 0x0022FCE0 File Offset: 0x0022DEE0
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

		// Token: 0x06005852 RID: 22610 RVA: 0x0022FD3C File Offset: 0x0022DF3C
		[EditorBrowsable(EditorBrowsableState.Never)]
		public static void Move()
		{
			MessageBox.Show("用鼠标左右拖动表标题，即可调整表的位置！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
		}

		// Token: 0x06005853 RID: 22611 RVA: 0x0022FD51 File Offset: 0x0022DF51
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

		// Token: 0x06005854 RID: 22612 RVA: 0x0022FD84 File Offset: 0x0022DF84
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

		// Token: 0x06005855 RID: 22613 RVA: 0x0022FDB7 File Offset: 0x0022DFB7
		public static void CodeReportManager()
		{
			if (O0_0_O__.o_0O_0oo.oo0.())
			{
				new O\u3002\u3002O\u3002\u3000\u3000\u3002().ShowDialog();
			}
		}

		// Token: 0x06005856 RID: 22614 RVA: 0x0022FDCC File Offset: 0x0022DFCC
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

		// Token: 0x06005857 RID: 22615 RVA: 0x0022FE28 File Offset: 0x0022E028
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

		// Token: 0x06005858 RID: 22616 RVA: 0x0022FEB0 File Offset: 0x0022E0B0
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

		// Token: 0x06005859 RID: 22617 RVA: 0x0022FF42 File Offset: 0x0022E142
		[o_00__("1797")]
		public static void SetFunctionColumn()
		{
		}

		// Token: 0x0600585A RID: 22618 RVA: 0x0022FF44 File Offset: 0x0022E144
		[o_00__("3337")]
		public static void InlineMRPBuilder()
		{
			new o_\u3000\u3000\u3000\u3002O\u3002
			{
				Owner = Main.O0.oOO00.
			}.ShowDialog();
		}

		// Token: 0x0600585B RID: 22619 RVA: 0x0022FF5C File Offset: 0x0022E15C
		[o_00__("3341")]
		public static void LayersMRPBuilder()
		{
			new di
			{
				Owner = Main.O0.oOO00.
			}.ShowDialog();
		}

		// Token: 0x0600585C RID: 22620 RVA: 0x0022FF74 File Offset: 0x0022E174
		[o_00__("3342")]
		public static void InlineGroupBuilder()
		{
			new hy
			{
				Owner = Main.O0.oOO00.
			}.ShowDialog();
		}

		// Token: 0x0600585D RID: 22621 RVA: 0x0022FF8C File Offset: 0x0022E18C
		[o_00__("3347")]
		public static void LayersGroupBuilder()
		{
			new ev
			{
				Owner = Main.O0.oOO00.
			}.ShowDialog();
		}

		// Token: 0x0600585E RID: 22622 RVA: 0x0022FFA4 File Offset: 0x0022E1A4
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

		// Token: 0x0600585F RID: 22623 RVA: 0x0022FFE1 File Offset: 0x0022E1E1
		public static void CloseGridTree()
		{
			OO_00oOO.MainTable.CloseGridTree();
		}

		// Token: 0x06005860 RID: 22624 RVA: 0x0022FFED File Offset: 0x0022E1ED
		public static void ShowGridTree()
		{
			if (!OO_00oOO.MainTable.ShowGridTree())
			{
				Table.SetGridTree();
			}
		}

		// Token: 0x06005861 RID: 22625 RVA: 0x00230000 File Offset: 0x0022E200
		[o_00__("3377")]
		public static void BatchUpdate()
		{
			new O\u3000\u3000\u3002\u3000\u3002\u3000\u3000\u3000(false)
			{
				Owner = Main.O0.oOO00.
			}.ShowDialog();
		}

		// Token: 0x06005862 RID: 22626 RVA: 0x00230019 File Offset: 0x0022E219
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
