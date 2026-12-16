using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.OleDb;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using C1.Win.C1Command;
using Foxtable.RibbonMenu;
using Foxtable.WinForm;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x020002AD RID: 685
	[ComVisible(true)]
	[EditorBrowsable(EditorBrowsableState.Never)]
	[o_00__("0365")]
	public class DataTableCollection : IEnumerable<DataTable>
	{
		// Token: 0x060024C8 RID: 9416 RVA: 0x0010AC91 File Offset: 0x00108E91
		public DataTableCollection()
		{
			this.Oo_0OO_O.o0O_. = new Dictionary<string, DataTable>();
			this.Oo_0OO_O.o0O_. = true;
		}

		// Token: 0x060024C9 RID: 9417 RVA: 0x0010ACAB File Offset: 0x00108EAB
		internal void <<EMPTY_NAME>>(DataTable A_0)
		{
			this.Oo_0OO_O.o0O_..Add(A_0.Name, A_0);
		}

		// Token: 0x060024CA RID: 9418 RVA: 0x0010ACBF File Offset: 0x00108EBF
		internal void <<EMPTY_NAME>>(string A_0)
		{
			this.Oo_0OO_O.o0O_..Remove(A_0);
		}

		// Token: 0x17000830 RID: 2096
		// (get) Token: 0x060024CB RID: 9419 RVA: 0x0010ACD0 File Offset: 0x00108ED0
		[EditorBrowsable(EditorBrowsableState.Never)]
		public DataTable Item
		{
			get
			{
				if (!this.Oo_0OO_O.o0O_..ContainsKey(TableName))
				{
					try
					{
						foreach (string text in this.Oo_0OO_O.o0O_..Keys)
						{
							if (Operators.CompareString(text, TableName, true) == 0)
							{
								return this.Oo_0OO_O.o0O_.[text];
							}
						}
					}
					finally
					{
						Dictionary<string, DataTable>.KeyCollection.Enumerator enumerator;
						((IDisposable)enumerator).Dispose();
					}
					throw new Exception("不存在名称为\"" + TableName + "\"的DataTable！");
				}
				return this.Oo_0OO_O.o0O_.[TableName];
			}
		}

		// Token: 0x17000831 RID: 2097
		// (get) Token: 0x060024CC RID: 9420 RVA: 0x0010AD70 File Offset: 0x00108F70
		[EditorBrowsable(EditorBrowsableState.Never)]
		public DataTable Item
		{
			get
			{
				return this.Oo_0OO_O.o0O_.[O00O0_oo_.o0._OO.().Tables[Index].TableName];
			}
		}

		// Token: 0x17000832 RID: 2098
		[EditorBrowsable(EditorBrowsableState.Never)]
		public DataTable this[object A_0]
		{
			get
			{
				int index = -1;
				DataTable result;
				if (int.TryParse(A_0.ToString(), out index))
				{
					result = this.get_Item(index);
				}
				else
				{
					result = this.get_Item(A_0.ToString());
				}
				return result;
			}
		}

		// Token: 0x060024CE RID: 9422 RVA: 0x0010ADCA File Offset: 0x00108FCA
		[EditorBrowsable(EditorBrowsableState.Never)]
		public IEnumerator<DataTable> GetEnumerator()
		{
			return (IEnumerator<DataTable>)this.Oo_0OO_O.o0O_..Values.GetEnumerator();
		}

		// Token: 0x060024CF RID: 9423 RVA: 0x0010ADE6 File Offset: 0x00108FE6
		[EditorBrowsable(EditorBrowsableState.Never)]
		public IEnumerator GetEnumerator1()
		{
			return (IEnumerator)this.Oo_0OO_O.o0O_..Values.GetEnumerator();
		}

		/// <summary>
		/// 是否包含指定名称的DataTable
		/// </summary>
		/// <param name="DataTableName">表名</param>
		// Token: 0x060024D0 RID: 9424 RVA: 0x0010AE04 File Offset: 0x00109004
		public bool Contains(string DataTableName)
		{
			bool result;
			if (this.Oo_0OO_O.o0O_..ContainsKey(DataTableName))
			{
				result = true;
			}
			else
			{
				try
				{
					Dictionary<string, DataTable>.KeyCollection.Enumerator enumerator = this.Oo_0OO_O.o0O_..Keys.GetEnumerator();
					while (enumerator.MoveNext())
					{
						if (Operators.CompareString(enumerator.Current, DataTableName, true) == 0)
						{
							return true;
						}
					}
				}
				finally
				{
					Dictionary<string, DataTable>.KeyCollection.Enumerator enumerator;
					((IDisposable)enumerator).Dispose();
				}
				result = false;
			}
			return result;
		}

		/// <summary>
		/// 返回表DataTable的数量
		/// </summary>
		/// <returns></returns>
		// Token: 0x17000833 RID: 2099
		// (get) Token: 0x060024D1 RID: 9425 RVA: 0x0010AE78 File Offset: 0x00109078
		public int Count
		{
			get
			{
				return this.Oo_0OO_O.o0O_..Count;
			}
		}

		// Token: 0x060024D2 RID: 9426 RVA: 0x0010AE88 File Offset: 0x00109088
		internal void <<EMPTY_NAME>>(string A_0, string A_1, List<string> A_2, List<Type> A_3, List<int> A_4, List<string> A_5, List<string> A_6)
		{
			DataTable dataTable = new DataTable();
			if (OO_00oOO.DataTables.Contains(A_0))
			{
				MessageBox.Show("表" + A_0 + "已经存在！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
				return;
			}
			if (OooOOoOOo.oOoo0.0_O_.(A_0) && A_2.Count != 0 && A_2.Count == A_3.Count && A_2.Count == A_4.Count && A_2.Count == A_5.Count)
			{
				dataTable.TableName = A_0;
				int num = A_2.Count - 1;
				for (int i = 0; i <= num; i++)
				{
					if (!O__OO0__O.O.__.(A_2[i], "列名", 64, false))
					{
						return;
					}
					dataTable.Columns.Add(A_2[i], A_3[i]);
					if (A_3[i] == typeof(string))
					{
						dataTable.Columns[A_2[i]].MaxLength = A_4[i];
					}
				}
				O00O0_oo_.o0._OO.().Tables.Add(dataTable);
				int num2 = A_2.Count - 1;
				for (int j = 0; j <= num2; j++)
				{
					if (Operators.CompareString(A_6[j], "", true) > 0)
					{
						try
						{
							dataTable.Columns[A_2[j]].Expression = A_6[j];
						}
						catch (Exception a_)
						{
							O0_0_O__.o0OOo__._o.(a_, "");
							break;
						}
					}
				}
				this.Oo_0OO_O.o0O_..Add(A_0, new DataTable(dataTable, null, null, A_0, O00O0_oo_.O_._0o_Oo0.()));
				OO_00oOO.DataTables[A_0].Oo0O._.();
				OO_00oOO.DataTables[A_0].Caption = A_1;
				OO_00oOO.DataTables[A_0].AddByCode = true;
				try
				{
					foreach (DataCol dataCol in OO_00oOO.DataTables[A_0].DataCols)
					{
						dataCol.Caption = A_5[A_2.IndexOf(dataCol.Name)];
					}
				}
				finally
				{
					IEnumerator<DataCol> enumerator;
					if (enumerator != null)
					{
						enumerator.Dispose();
					}
				}
			}
		}

		/// <summary>
		/// 删除指定名称的DataTable
		/// </summary>
		/// <param name="DataTableName">表名</param>
		// Token: 0x060024D3 RID: 9427 RVA: 0x0010B0D0 File Offset: 0x001092D0
		public void Delete(string DataTableName)
		{
			if (!this.Oo_0OO_O.o0O_..ContainsKey(DataTableName))
			{
				MessageBox.Show("找不到你要删除的表[" + DataTableName + "]！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
				return;
			}
			if (!this.Oo_0OO_O.o0O_.[DataTableName].AddByCode)
			{
				MessageBox.Show("只能删除用代码增加的表，其余表请通过菜单删除！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
				return;
			}
			this.Remove(DataTableName);
		}

		// Token: 0x060024D4 RID: 9428 RVA: 0x0010B138 File Offset: 0x00109338
		private void Remove(string TableName)
		{
			int num2;
			int num4;
			object obj2;
			try
			{
				IL_00:
				int num = 1;
				Dictionary<string, DataTable>.ValueCollection.Enumerator enumerator = this.Oo_0OO_O.o0O_..Values.GetEnumerator();
				while (enumerator.MoveNext())
				{
					DataTable dataTable = enumerator.Current;
					IL_1E:
					num = 2;
					if (Operators.CompareString(dataTable.Name, TableName, true) == 0)
					{
						IL_30:
						num = 3;
						TableName = dataTable.Name;
						break;
					}
					IL_3D:
					num = 5;
				}
				IL_48:
				num = 6;
				((IDisposable)enumerator).Dispose();
				IL_57:
				num = 7;
				if (!this.Oo_0OO_O.o0O_..ContainsKey(TableName))
				{
					goto IL_342;
				}
				IL_6A:
				num = 8;
				IEnumerator<Foxtable.WinForm.Form> enumerator2 = OO_00oOO.Forms.GetEnumerator();
				while (enumerator2.MoveNext())
				{
					Foxtable.WinForm.Form form = enumerator2.Current;
					IL_83:
					num = 9;
					if (form.Opened && Operators.CompareString(form.ooO_Oo_O.0., TableName, true) == 0 && (form.FormStyle == FormStyleEnum.主窗口 || form.FormStyle == FormStyleEnum.停靠 || form.FormStyle == FormStyleEnum.并列))
					{
						IL_BC:
						num = 10;
						form.Close();
					}
					IL_C6:
					num = 11;
				}
				IL_D2:
				num = 12;
				if (enumerator2 != null)
				{
					enumerator2.Dispose();
				}
				IL_E0:
				num = 13;
				IEnumerator<Table> enumerator3 = OO_00oOO.Tables.GetEnumerator();
				while (enumerator3.MoveNext())
				{
					Table table = enumerator3.Current;
					IL_FA:
					num = 14;
					if (table.IsCopy && Operators.CompareString(table.DataTable.Name, TableName, true) == 0)
					{
						IL_11B:
						num = 15;
						table.foxGrid.Enabled = false;
						IL_12B:
						num = 16;
						table.StopRedraw();
					}
					IL_135:
					num = 17;
				}
				IL_141:
				num = 18;
				if (enumerator3 != null)
				{
					enumerator3.Dispose();
				}
				IL_14F:
				num = 19;
				IEnumerator enumerator4 = Main.O0.oOO00..oO00_.O.().TabPages.GetEnumerator();
				while (enumerator4.MoveNext())
				{
					object obj = enumerator4.Current;
					C1DockingTabPage c1DockingTabPage = (C1DockingTabPage)obj;
					IL_178:
					num = 20;
					if (Operators.CompareString(c1DockingTabPage.Name, TableName, true) == 0)
					{
						IL_18B:
						num = 21;
						Main.O0.oOO00..oO00_.O.().TabPages.Remove(c1DockingTabPage);
						IL_1A4:
						num = 22;
						ooOOoOoOo_O ooOOoOoOo_O = (ooOOoOoOo_O)c1DockingTabPage;
						IL_1B0:
						num = 23;
						ooOOoOoOo_O.O.o0ooo_0_oo_.(null);
						IL_1BB:
						num = 24;
						ooOOoOoOo_O.OO.Oo0ooO_.(null);
						IL_1C6:
						ooOOoOoOo_O = null;
						IL_1C9:
						num = 26;
						c1DockingTabPage.Controls.Clear();
						IL_1D8:
						num = 27;
						c1DockingTabPage.Dispose();
						break;
					}
					IL_1E4:
					num = 29;
				}
				IL_1F3:
				num = 30;
				if (enumerator4 is IDisposable)
				{
					(enumerator4 as IDisposable).Dispose();
				}
				IL_20B:
				ProjectData.ClearProjectError();
				num2 = 1;
				IL_212:
				num = 32;
				bool a_ = OO_00oOO.SystemReady;
				IL_21C:
				num = 33;
				OO_00oOO.SystemReady = false;
				IL_225:
				num = 34;
				DataTable dataTable2 = OO_00oOO.DataTables[TableName].BaseTable;
				IL_23A:
				num = 35;
				oO0__0Oo0 oO0__0Oo = OO_00oOO.Tables[TableName].foxGrid;
				IL_24F:
				num = 36;
				OOOoO__0_o0 ooooO__0_o = OO_00oOO.Tables[TableName].View;
				IL_264:
				num = 37;
				O__OO0__O.Oo_.o_00oo.(OO_00oOO.Tables[TableName]);
				IL_277:
				num = 38;
				OO_00oOO.Tables[TableName].foxGrid = null;
				IL_28B:
				num = 39;
				OO_00oOO.Tables.o0Oo._0o.(TableName);
				IL_299:
				num = 40;
				OO_00oOO.DataTables.o_o0O_00_O.o0.(TableName);
				IL_2A7:
				num = 41;
				O00O0_oo_.o.0_o0.().Remove(O00O0_oo_.o.0_o0.()[TableName].oo0O.oo_O0__O.());
				IL_2C5:
				num = 42;
				O00O0_oo_.o0._OO.().Tables.Remove(TableName);
				IL_2D8:
				num = 43;
				oO0__0Oo.o.OoO00OOo0O0o. = null;
				IL_2E3:
				num = 44;
				oO0__0Oo.SetDataBinding(null, null);
				IL_2EF:
				num = 45;
				ooooO__0_o.Dispose();
				IL_2F9:
				num = 46;
				dataTable2.Reset();
				IL_303:
				num = 47;
				dataTable2.Dispose();
				IL_30D:
				num = 48;
				oO0__0Oo.O0_o_0__o.0O.();
				IL_317:
				num = 49;
				oO0__0Oo.Controls.Clear();
				IL_326:
				num = 50;
				oO0__0Oo.Dispose();
				IL_330:
				num = 51;
				OO_00oOO.SystemReady = a_;
				IL_33A:
				num = 52;
				GC.Collect();
				IL_342:
				goto IL_468;
				IL_347:
				int num3 = num4 + 1;
				num4 = 0;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num3);
				IL_429:
				goto IL_45D;
				IL_42B:
				num4 = num;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num2);
				IL_43B:;
			}
			catch when (endfilter(obj2 is Exception & num2 != 0 & num4 == 0))
			{
				Exception ex = (Exception)obj3;
				goto IL_42B;
			}
			IL_45D:
			throw ProjectData.CreateProjectError(-2146828237);
			IL_468:
			if (num4 != 0)
			{
				ProjectData.ClearProjectError();
			}
		}

		// Token: 0x060024D5 RID: 9429 RVA: 0x0010B5D4 File Offset: 0x001097D4
		internal bool <<EMPTY_NAME>>(string A_0, bool A_1)
		{
			bool result;
			if (this.Count == 1)
			{
				MessageBox.Show("至少要保留一个表！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
				result = false;
			}
			else
			{
				try
				{
					foreach (object obj in O00O0_oo_.o0._OO.().Relations)
					{
						DataRelation dataRelation = (DataRelation)obj;
						if (Operators.CompareString(dataRelation.ParentTable.TableName, A_0, true) == 0 | Operators.CompareString(dataRelation.ChildTable.TableName, A_0, true) == 0)
						{
							MessageBox.Show("请在删除表[" + A_0 + "]之前，先删除有关的表间关联！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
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
				if (!OO_00oOO.MainTable.DataTable.AddByCode && MessageBox.Show("表删除操作是不可撤销的，确定要删除表[" + A_0 + "]吗？", "提示", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
				{
					result = false;
				}
				else
				{
					if (!OO_00oOO.DataTables[A_0].AddByCode)
					{
						if (OO_00oOO.DataTables[A_0].frd_IsTemporary)
						{
							try
							{
								foreach (object obj2 in O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.O_.O_oo.()].Rows)
								{
									DataRow dataRow = (DataRow)obj2;
									if (Operators.CompareString(Conversions.ToString(dataRow["Name"]), A_0, true) == 0)
									{
										dataRow.Delete();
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
							OooOOoOOo.OoO_0_OoO_._.(O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.O_.O_oo.()], true);
						}
						else if (OO_00oOO.DataTables[A_0].frd_IsInnerTable)
						{
							OOoOO__0_O_0O oooOO__0_O_0O = new OOoOO__0_O_0O(O00O0_oo_.O_._0o_Oo0.(), false, true);
							oooOO__0_O_0O.O0._OO_0.().o.o00o_.(A_0);
							oooOO__0_O_0O.O_.oO0_0oOOOOO.(true, false);
							OleDbCommand oleDbCommand = new OleDbCommand(string.Concat(new string[]
							{
								"Delete * From [",
								o0oO0O0_0__.Oo_.O.(),
								"] Where [Table] = '~TMPCLP",
								A_0,
								"'"
							}), OO_00oOO.DataTables[A_0].frd_Connection);
							OO_00oOO.DataTables[A_0].frd_Connection.Open();
							oleDbCommand.ExecuteNonQuery();
							OO_00oOO.DataTables[A_0].frd_Connection.Close();
						}
						else
						{
							try
							{
								foreach (object obj3 in O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.OoOoooO.oooO0o.()].Rows)
								{
									DataRow dataRow2 = (DataRow)obj3;
									if (Operators.CompareString(Conversions.ToString(dataRow2["Name"]), A_0, true) == 0)
									{
										dataRow2.Delete();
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
							OooOOoOOo.OoO_0_OoO_._.(O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.OoOoooO.oooO0o.()], true);
						}
					}
					int num = Main.O0.oOO00..oO00_.O.().TabPages.Count - 1;
					for (int i = 0; i <= num; i++)
					{
						C1DockingTabPage c1DockingTabPage = Main.O0.oOO00..oO00_.O.().TabPages[i];
						if (Operators.CompareString(c1DockingTabPage.Name, A_0, true) == 0)
						{
							if (i > 0)
							{
								Main.O0.oOO00..oO00_.O.().SelectedIndex = i - 1;
							}
							else
							{
								Main.O0.oOO00..oO00_.O.().SelectedIndex = i + 1;
							}
							Main.O0.oOO00..oO00_.O.().TabPages.Remove(c1DockingTabPage);
							break;
						}
					}
					Table table = OO_00oOO.Tables[A_0];
					DataTable dataTable = OO_00oOO.Tables[A_0].DataTable.BaseTable;
					OO_00oOO.Tables.o0Oo._0o.(A_0);
					OO_00oOO.DataTables.o_o0O_00_O.o0.(A_0);
					O00O0_oo_.o.0_o0.().Remove(O00O0_oo_.o.0_o0.()[A_0].oo0O.oo_O0__O.());
					O00O0_oo_.o0._OO.().Tables.Remove(A_0);
					table.o0o.0oo_.();
					dataTable.Reset();
					dataTable.Dispose();
					this.oO._Oo.(A_0);
					GC.Collect();
					GC.Collect();
					GC.Collect();
					result = true;
				}
			}
			return result;
		}

		// Token: 0x060024D6 RID: 9430 RVA: 0x0010BA0C File Offset: 0x00109C0C
		internal void <<EMPTY_NAME>>(string A_0)
		{
			try
			{
				foreach (object obj in O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.Oo.oOO_0_O0.()].Rows)
				{
					DataRow dataRow = (DataRow)obj;
					if (Operators.CompareString(Conversions.ToString(dataRow["Table"]), A_0, true) == 0)
					{
						dataRow.Delete();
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
			OooOOoOOo.OoO_0_OoO_._.(O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.Oo.oOO_0_O0.()], true);
			try
			{
				foreach (object obj2 in O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.O.__o__oOo.()].Rows)
				{
					DataRow dataRow2 = (DataRow)obj2;
					if (Operators.CompareString(Conversions.ToString(dataRow2["Table"]), A_0, true) == 0 || Operators.CompareString(Conversions.ToString(dataRow2["Table"]), "{" + A_0 + "}", true) == 0 || Operators.CompareString(Conversions.ToString(dataRow2["Table"]), "[" + A_0 + "]", true) == 0)
					{
						dataRow2.Delete();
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
			OooOOoOOo.OoO_0_OoO_._.(O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.O.__o__oOo.()], true);
			try
			{
				foreach (object obj3 in O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.oO_00_0_0o_.o0.()].Rows)
				{
					DataRow dataRow3 = (DataRow)obj3;
					if (Operators.CompareString(Conversions.ToString(dataRow3["Table"]), A_0, true) == 0)
					{
						dataRow3.Delete();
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
			OooOOoOOo.OoO_0_OoO_._.(O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.oO_00_0_0o_.o0.()], true);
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
				OO_00oOO.FileSys.DeleteFile(file);
			}
		}

		/// <summary>
		/// 保存所有DataTable
		/// </summary>
		/// <returns></returns>
		// Token: 0x060024D7 RID: 9431 RVA: 0x0010BC88 File Offset: 0x00109E88
		public bool Save()
		{
			List<string> list = new List<string>();
			if (OO_00oOO.CurrentTable != null)
			{
				oO0__0Oo0 oO0__0Oo = OO_00oOO.CurrentTable.foxGrid;
				if (oO0__0Oo.Editor != null)
				{
					oO0__0Oo.FinishEditing();
				}
			}
			CancelEventArgs cancelEventArgs = new CancelEventArgs();
			O00O0_oo_.OOoo0_00.O0o_O.(O00O0_oo_.O___.O_0OoO., "BeforeSaveProject", new object[]
			{
				cancelEventArgs
			}, false, "项目", false);
			bool result;
			if (cancelEventArgs.Cancel)
			{
				result = false;
			}
			else
			{
				try
				{
					Foxtable.RibbonMenu.StatusBar.Message1 = "正在保存，请稍候...";
					Application.DoEvents();
					try
					{
						foreach (DataTable dataTable in this.Oo_0OO_O.o0O_..Values)
						{
							if (Operators.CompareString(dataTable.DataServer, "", true) > 0)
							{
								if (Operators.CompareString(dataTable.UpdateServer, "", true) > 0)
								{
									if (!dataTable.O00Oo_.OOOo_0_.())
									{
										return false;
									}
									try
									{
										foreach (Table table in OO_00oOO.Tables)
										{
											if (table.View.oo_Oo_Oo._oo.() == dataTable.BaseTable)
											{
												table.O_000.o0_0_0O_.();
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
									dataTable.O00.o_OO0o.();
								}
							}
							else if (dataTable.frd_IsTemporary || dataTable.frd_IsInnerQuery || dataTable.frd_IsOuterQuery)
							{
								dataTable.BaseTable.AcceptChanges();
							}
							else if (!dataTable.O00Oo_.OOOo_0_.())
							{
								return false;
							}
						}
					}
					finally
					{
						Dictionary<string, DataTable>.ValueCollection.Enumerator enumerator;
						((IDisposable)enumerator).Dispose();
					}
					O00O0_oo_.O_._0o_Oo0.().Open();
					try
					{
						foreach (OleDbConnection oleDbConnection in O00O0_oo_.O.o0o_.().Values)
						{
							oleDbConnection.Open();
						}
					}
					finally
					{
						Dictionary<string, OleDbConnection>.ValueCollection.Enumerator enumerator3;
						((IDisposable)enumerator3).Dispose();
					}
					try
					{
						foreach (DataTable dataTable2 in this.Oo_0OO_O.o0O_..Values)
						{
							if (Operators.CompareString(dataTable2.UpdateServer, "", true) <= 0)
							{
								dataTable2.O0oO0_o.0_o0.();
								if (dataTable2.frd_IsInnerTable)
								{
									dataTable2.o_o_0__.oO0O_.(true, false);
								}
								else
								{
									if (!dataTable2.AddByCode)
									{
										try
										{
											foreach (Table table2 in OO_00oOO.Tables)
											{
												if (table2.View.oo_Oo_Oo._oo.() == dataTable2.BaseTable)
												{
													table2.O_000.o0_0_0O_.();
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
									}
									if (dataTable2.frd_IsOuterTable)
									{
										list.Add(dataTable2.Name);
									}
								}
							}
						}
					}
					finally
					{
						Dictionary<string, DataTable>.ValueCollection.Enumerator enumerator4;
						((IDisposable)enumerator4).Dispose();
					}
					if (list.Count > 0)
					{
						int num = O00O0_oo_.o0._OO.().Relations.Count - 1;
						for (int i = 0; i <= num; i++)
						{
							try
							{
								foreach (object obj in O00O0_oo_.o0._OO.().Relations)
								{
									DataRelation dataRelation = (DataRelation)obj;
									if (OO_00oOO.DataTables[dataRelation.ParentTable.TableName].frd_IsOuterTable && OO_00oOO.DataTables[dataRelation.ChildTable.TableName].frd_IsOuterTable)
									{
										int num2 = list.IndexOf(dataRelation.ParentTable.TableName);
										int num3 = list.IndexOf(dataRelation.ChildTable.TableName);
										if (num2 > num3)
										{
											list.Remove(dataRelation.ChildTable.TableName);
											list.Remove(dataRelation.ParentTable.TableName);
											list.Insert(num3, dataRelation.ParentTable.TableName);
											list.Insert(num2, dataRelation.ChildTable.TableName);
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
						}
						if (O00O0_oo_.o0._OO.().HasChanges())
						{
							int num4 = list.Count - 1;
							for (int j = 0; j <= num4; j++)
							{
								string a_ = list[j];
								OO_00oOO.DataTables[a_].O.o000o__O_oo0.(new DataRow[0]);
								OO_00oOO.DataTables[a_].O_0._.(new DataRow[0]);
							}
							for (int k = list.Count - 1; k >= 0; k += -1)
							{
								string a_2 = list[k];
								OO_00oOO.DataTables[a_2].O0O0._O0__0o.(new DataRow[0]);
							}
						}
					}
					OooOOoOOo.OoO_0_OoO_._.(O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.oO_00_0_0o_.o0.()], true);
					OooOOoOOo.OoO_0_OoO_._.(O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.O.__o__oOo.()], true);
					O00O0_oo_.OOoo0_00.O0o_O.(O00O0_oo_.O___.O_0OoO., "AfterSaveProject", null, false, "项目", false);
					Main.O0.oOO00..o.0_OO0OO. = false;
					try
					{
						foreach (Table table3 in OO_00oOO.Tables)
						{
							if (table3.IsChild)
							{
								table3.Refresh();
							}
							table3.foxGrid.Invalidate();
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
					result = !O00O0_oo_.o0._OO.().HasChanges();
				}
				catch (Exception ex)
				{
					result = false;
				}
				finally
				{
					Foxtable.RibbonMenu.StatusBar.Message1 = "";
					O00O0_oo_.O_._0o_Oo0.().Close();
					try
					{
						foreach (OleDbConnection oleDbConnection2 in O00O0_oo_.O.o0o_.().Values)
						{
							oleDbConnection2.Close();
						}
					}
					finally
					{
						Dictionary<string, OleDbConnection>.ValueCollection.Enumerator enumerator8;
						((IDisposable)enumerator8).Dispose();
					}
				}
			}
			return result;
		}

		// Token: 0x060024D8 RID: 9432 RVA: 0x0010C300 File Offset: 0x0010A500
		private string GetTopParentName(DataRelation re1)
		{
			try
			{
				foreach (object obj in O00O0_oo_.o0._OO.().Relations)
				{
					DataRelation dataRelation = (DataRelation)obj;
					if (dataRelation.ChildTable == re1.ParentTable)
					{
						return this.GetTopParentName(dataRelation);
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
			return re1.ParentTable.TableName;
		}

		/// <summary>
		/// 是否允许编辑数据
		/// </summary>
		// Token: 0x17000834 RID: 2100
		// (get) Token: 0x060024D9 RID: 9433 RVA: 0x0010C380 File Offset: 0x0010A580
		// (set) Token: 0x060024DA RID: 9434 RVA: 0x0010C388 File Offset: 0x0010A588
		public bool AllowEdit
		{
			get
			{
				return this.Oo_0OO_O.o0O_.;
			}
			set
			{
				this.Oo_0OO_O.o0O_. = value;
				Main.O0.oOO00..Refresh();
			}
		}

		/// <summary>
		/// 是否保持编辑模式
		/// </summary>
		// Token: 0x17000835 RID: 2101
		// (get) Token: 0x060024DB RID: 9435 RVA: 0x0010C39C File Offset: 0x0010A59C
		// (set) Token: 0x060024DC RID: 9436 RVA: 0x0010C3BC File Offset: 0x0010A5BC
		public bool PreserveEditMode
		{
			get
			{
				BooleanEnum oo_0OO_O.o0O_. = this.Oo_0OO_O.o0O_.;
				return this.Oo_0OO_O.o0O_. == BooleanEnum.True;
			}
			set
			{
				if (value)
				{
					this.Oo_0OO_O.o0O_. = BooleanEnum.True;
				}
				else
				{
					this.Oo_0OO_O.o0O_. = BooleanEnum.False;
				}
				try
				{
					foreach (DataTable dataTable in OO_00oOO.DataTables)
					{
						dataTable.O.O_o0_0_.();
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
		}

		/// <summary>
		/// 撤销自打开文件或最近一次保存以来的全部修改
		/// </summary>
		// Token: 0x060024DD RID: 9437 RVA: 0x0010C41C File Offset: 0x0010A61C
		public void RejectChanges()
		{
			O00O0_oo_.o0._OO.().RejectChanges();
			try
			{
				foreach (Table table in OO_00oOO.Tables)
				{
					table.ClearEditInfos();
					if (!table.IsRelation)
					{
						table.RefreshChildTables();
					}
					table.NeedSaveSetting = false;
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

		/// <summary>
		/// 加载表
		/// </summary>
		/// <param name="DataTableNames">要加载的表，表名和表名之间用符号“|”隔开</param>
		// Token: 0x060024DE RID: 9438 RVA: 0x0010C488 File Offset: 0x0010A688
		[o_00__("2755")]
		public void Load(string DataTableNames)
		{
			int num;
			int num6;
			object obj5;
			try
			{
				IL_00:
				ProjectData.ClearProjectError();
				num = 1;
				IL_07:
				int num2 = 2;
				string[] array = DataTableNames.Split(new char[]
				{
					'|'
				});
				IL_1B:
				num2 = 3;
				string[] array2 = array;
				int i = 0;
				checked
				{
					while (i < array2.Length)
					{
						string text = array2[i];
						IL_2F:
						num2 = 4;
						bool flag = false;
						IL_34:
						num2 = 5;
						if (OO_00oOO.DataTables.Contains(text))
						{
							IL_44:
							num2 = 6;
							MessageBox.Show("[" + text + "]已经加载!", "提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
						}
						else
						{
							IL_6A:
							num2 = 8;
							DataTable dataTable = O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.OoOoooO.oooO0o.()];
							IL_82:
							num2 = 9;
							IEnumerator enumerator = dataTable.Rows.GetEnumerator();
							while (enumerator.MoveNext())
							{
								object obj = enumerator.Current;
								DataRow dataRow = (DataRow)obj;
								IL_A3:
								num2 = 10;
								if (Operators.CompareString(Conversions.ToString(dataRow["Name"]), text, true) == 0)
								{
									IL_C1:
									num2 = 11;
									flag = true;
									IL_C7:
									num2 = 12;
									OooOOo.O0o_ooo.o.(dataRow, O00O0_oo_.O.o0o_.(), O00O0_oo_.oo___O0OO.0.(), O00O0_oo_.Oooo.0_o_O.(), O00O0_oo_.O_._0o_Oo0.(), O00O0_oo_.o0._OO.(), OO_00oOO.DataTables, OO_00oOO.User, O00O0_oo_.O___.O_0OoO., O00O0_oo_.O_._0o_Oo0.(), true, false, null);
								}
								IL_101:
								num2 = 13;
							}
							IL_10D:
							num2 = 14;
							if (enumerator is IDisposable)
							{
								(enumerator as IDisposable).Dispose();
							}
							IL_125:
							dataTable = null;
							IL_128:
							num2 = 16;
							if (!flag)
							{
								IL_12F:
								num2 = 17;
								OooOOo.o_o_.O_.(O00O0_oo_.O_._0o_Oo0.(), this, O00O0_oo_.o0._OO.(), "~TMPCLP" + text, true, OO_00oOO.User, O00O0_oo_.O___.O_0OoO., O00O0_oo_.O_._0o_Oo0.(), false);
							}
							IL_15F:
							num2 = 18;
							if (OO_00oOO.DataTables.Contains(text))
							{
								IL_173:
								num2 = 20;
								i++;
								continue;
							}
						}
						IL_8AD:
						goto IL_AD7;
					}
					IL_187:
					num2 = 21;
					IEnumerator enumerator2 = O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.oO.00o00O.()].Rows.GetEnumerator();
					while (enumerator2.MoveNext())
					{
						object obj2 = enumerator2.Current;
						DataRow dataRow2 = (DataRow)obj2;
						IL_1BD:
						num2 = 22;
						string right = Conversions.ToString(dataRow2["ParentTable"]);
						IL_1D3:
						num2 = 23;
						string left = Conversions.ToString(dataRow2["ChildTable"]);
						IL_1E9:
						num2 = 24;
						bool flag2 = false;
						IL_1EF:
						num2 = 25;
						foreach (string text2 in array)
						{
							IL_201:
							num2 = 26;
							if (Operators.CompareString(text2, right, true) == 0 || Operators.CompareString(left, text2, true) == 0)
							{
								IL_21C:
								num2 = 27;
								flag2 = true;
							}
							IL_222:
							num2 = 28;
						}
						IL_233:
						num2 = 29;
						if (flag2)
						{
							IL_23A:
							num2 = 30;
							OooOOo.o_o_.O_.(dataRow2, O00O0_oo_.o0._OO.());
							IL_249:
							num2 = 31;
							OooOOoOOo.Oo._oOo0Oo__oo.(Conversions.ToString(dataRow2["Name"]), false, false);
						}
						IL_264:
						num2 = 32;
					}
					IL_273:
					num2 = 33;
					if (enumerator2 is IDisposable)
					{
						(enumerator2 as IDisposable).Dispose();
					}
					IL_28B:
					num2 = 34;
					IEnumerator enumerator3 = O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.Oo.oOO_0_O0.()].Rows.GetEnumerator();
					while (enumerator3.MoveNext())
					{
						object obj3 = enumerator3.Current;
						DataRow dataRow3 = (DataRow)obj3;
						IL_2C1:
						num2 = 35;
						string text3 = Conversions.ToString(dataRow3["Table"]);
						IL_2D7:
						num2 = 36;
						bool flag3 = false;
						IL_2DD:
						num2 = 37;
						foreach (string left2 in array)
						{
							IL_2EF:
							num2 = 38;
							if (Operators.CompareString(left2, text3, true) == 0)
							{
								IL_2FE:
								num2 = 39;
								flag3 = true;
							}
							IL_304:
							num2 = 40;
						}
						IL_315:
						num2 = 41;
						if (flag3)
						{
							IL_31F:
							num2 = 42;
							string a_ = Conversions.ToString(dataRow3["Column"]);
							IL_335:
							num2 = 43;
							ColumnDataTypeEnum columnDataTypeEnum = (ColumnDataTypeEnum)Conversions.ToInteger(dataRow3["DataType"]);
							IL_34B:
							num2 = 44;
							int a_2;
							if (columnDataTypeEnum == ColumnDataTypeEnum.String && !dataRow3.IsNull("Maxlength"))
							{
								IL_365:
								num2 = 45;
								a_2 = Conversions.ToInteger(dataRow3["Maxlength"]);
							}
							else
							{
								IL_37D:
								num2 = 47;
								a_2 = -1;
							}
							IL_383:
							num2 = 48;
							OooOOo.O__o.OO0OO_o.(O00O0_oo_.o0._OO.().Tables[text3], a_, columnDataTypeEnum, string.Empty, a_2);
						}
						IL_3A7:
						num2 = 49;
					}
					IL_3B6:
					num2 = 50;
					if (enumerator3 is IDisposable)
					{
						(enumerator3 as IDisposable).Dispose();
					}
					IL_3CE:
					num2 = 51;
					foreach (string a_3 in array)
					{
						IL_3E3:
						num2 = 52;
						OO_00oOO.DataTables[a_3].Oo0O._.();
						IL_3F7:
						num2 = 53;
						OO_00oOO.DataTables[a_3].oO0O0._.();
						IL_40B:
						num2 = 54;
						IEnumerator<DataCol> enumerator4 = OO_00oOO.DataTables[a_3].DataCols.GetEnumerator();
						while (enumerator4.MoveNext())
						{
							DataCol dataCol = enumerator4.Current;
							IL_431:
							num2 = 55;
							dataCol.O0_o.0__o0O_.();
							IL_43B:
							num2 = 56;
						}
						IL_447:
						num2 = 57;
						if (enumerator4 != null)
						{
							enumerator4.Dispose();
						}
						IL_455:
						num2 = 58;
					}
					IL_469:
					num2 = 59;
					IEnumerator enumerator5 = O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.Oo.oOO_0_O0.()].Rows.GetEnumerator();
					while (enumerator5.MoveNext())
					{
						object obj4 = enumerator5.Current;
						DataRow dataRow4 = (DataRow)obj4;
						IL_49F:
						num2 = 60;
						string text4 = Conversions.ToString(dataRow4["Table"]);
						IL_4B5:
						num2 = 61;
						bool flag4 = false;
						IL_4BB:
						num2 = 62;
						foreach (string left3 in array)
						{
							IL_4CD:
							num2 = 63;
							if (Operators.CompareString(left3, text4, true) == 0)
							{
								IL_4DC:
								num2 = 64;
								flag4 = true;
							}
							IL_4E2:
							num2 = 65;
						}
						IL_4F3:
						num2 = 66;
						if (flag4)
						{
							IL_4FA:
							num2 = 67;
							string name = Conversions.ToString(dataRow4["Column"]);
							IL_510:
							num2 = 68;
							string text5 = Conversions.ToString(dataRow4["Expression"]);
							IL_526:
							num2 = 69;
							if (Operators.CompareString(text5, "", true) == 0)
							{
								IL_538:
								num2 = 70;
								text5 = string.Empty;
							}
							IL_542:
							num2 = 71;
							this.Oo_0OO_O.o0O_.(OO_00oOO.DataTables[text4].BaseTable.Columns[name], text5);
						}
						IL_56A:
						num2 = 72;
					}
					IL_579:
					num2 = 73;
					if (enumerator5 is IDisposable)
					{
						(enumerator5 as IDisposable).Dispose();
					}
					IL_591:
					num2 = 74;
					OO_00oOO.Tables.o0Oo._0o.();
					IL_59E:
					num2 = 75;
					foreach (string a_4 in array)
					{
						IL_5B0:
						num2 = 76;
						Main.O0.oOO00..O.0o_Oo0__.(a_4, true, true);
						IL_5C1:
						num2 = 77;
					}
					IL_5D2:
					num2 = 78;
					IEnumerator<Table> enumerator6 = OO_00oOO.Tables.GetEnumerator();
					while (enumerator6.MoveNext())
					{
						Table table = enumerator6.Current;
						IL_5EF:
						num2 = 79;
						bool flag5 = false;
						IL_5F5:
						num2 = 80;
						foreach (string left4 in array)
						{
							IL_607:
							num2 = 81;
							if (Operators.CompareString(left4, table.DataTable.Name, true) == 0)
							{
								IL_620:
								num2 = 82;
								flag5 = true;
							}
							IL_626:
							num2 = 83;
						}
						IL_637:
						num2 = 84;
						if (flag5)
						{
							IL_641:
							num2 = 85;
							if (table.IsRelation)
							{
								IL_650:
								num2 = 86;
								if (table.foxGrid.FindForm() == null)
								{
									IL_664:
									num2 = 88;
									table.foxGrid.Visible = false;
									IL_674:
									num2 = 89;
									Main.O0.oOO00..Controls.Add(table.foxGrid);
									IL_68D:
									num2 = 90;
									table.o.____O_.(true);
									IL_699:
									num2 = 91;
									Main.O0.oOO00..Controls.Remove(table.foxGrid);
									IL_6B2:
									num2 = 92;
									table.foxGrid.Visible = true;
									IL_6C2:
									num2 = 93;
									if (table._frdAutoOpen)
									{
										IL_6CE:
										num2 = 94;
										table.Visible = true;
									}
									IL_6D9:
									num2 = 95;
									table.foxGrid.O._00_0_. = table.foxGrid.BottomRow;
								}
							}
							else
							{
								IL_6F9:
								num2 = 97;
								if (table.TableType == TableTypeEnum.Normal && !table.View.O_O_OoO.0O.())
								{
									IL_719:
									num2 = 98;
									IEnumerator<Col> enumerator7 = table.Cols.GetEnumerator();
									while (enumerator7.MoveNext())
									{
										Col col = enumerator7.Current;
										IL_735:
										num2 = 99;
										if (col.DataCol.ExtendType == ExtendTypeEnum.Images || col.DataCol.ExtendType == ExtendTypeEnum.Files || (col.DataCol.IsString && (col.DataCol.MaxLength == -1 || col.DataCol.MaxLength > 2048)))
										{
											IL_786:
											num2 = 100;
											if (col.DataCol.AutoOpen)
											{
												IL_797:
												num2 = 101;
												col.OpenWindow(0);
											}
										}
										IL_7A2:
										num2 = 102;
									}
									IL_7B1:
									num2 = 103;
									if (enumerator7 != null)
									{
										enumerator7.Dispose();
									}
								}
							}
						}
						IL_7BF:
						num2 = 104;
					}
					IL_7CE:
					num2 = 105;
					if (enumerator6 != null)
					{
						enumerator6.Dispose();
					}
					IL_7DC:
					num2 = 106;
					IEnumerator<Foxtable.WinForm.Form> enumerator8 = OO_00oOO.Forms.GetEnumerator();
					while (enumerator8.MoveNext())
					{
						Foxtable.WinForm.Form form = enumerator8.Current;
						IL_7F9:
						num2 = 107;
						if (form.AutoOpen && form.FormStyle != FormStyleEnum.模式)
						{
							IL_812:
							num2 = 108;
							if (form.FormStyle == FormStyleEnum.主窗口 || form.FormStyle == FormStyleEnum.停靠 || form.FormStyle == FormStyleEnum.并列)
							{
								IL_832:
								num2 = 109;
								bool flag6 = false;
								IL_838:
								num2 = 110;
								foreach (string left5 in array)
								{
									IL_84A:
									num2 = 111;
									if (Operators.CompareString(left5, form.TableName, true) == 0)
									{
										IL_85E:
										num2 = 112;
										flag6 = true;
									}
									IL_864:
									num2 = 113;
								}
								IL_875:
								num2 = 114;
								if (flag6)
								{
									IL_87C:
									num2 = 115;
									form.Open(int.MaxValue, int.MaxValue);
								}
							}
						}
						IL_890:
						num2 = 116;
					}
					IL_89F:
					num2 = 117;
					if (enumerator8 != null)
					{
						enumerator8.Dispose();
						goto IL_8AD;
					}
					goto IL_8AD;
					IL_8B2:;
				}
				int num5 = num6 + 1;
				num6 = 0;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num5);
				IL_A98:
				goto IL_ACC;
				IL_A9A:
				num6 = num2;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num);
				IL_AAA:;
			}
			catch when (endfilter(obj5 is Exception & num != 0 & num6 == 0))
			{
				Exception ex = (Exception)obj6;
				goto IL_A9A;
			}
			IL_ACC:
			throw ProjectData.CreateProjectError(-2146828237);
			IL_AD7:
			if (num6 != 0)
			{
				ProjectData.ClearProjectError();
			}
		}

		// Token: 0x060024DF RID: 9439 RVA: 0x0010CF90 File Offset: 0x0010B190
		private void <<EMPTY_NAME>>(DataColumn A_0, string A_1)
		{
			try
			{
				A_0.Expression = A_1;
			}
			catch (Exception a_)
			{
				MessageBox.Show(string.Concat(new string[]
				{
					"无法将[",
					A_0.Table.TableName,
					"]表的[",
					A_0.ColumnName,
					"]列的表达式设置为:\r\n",
					A_1,
					"\r\n如果确定表达式无语法错误，且参与运算的各列的名称准确无误，那么请检查各列的数据类型是否正确，例如只有数值列才能参与加、减、乘、除等数学运算！"
				}), "提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk, MessageBoxDefaultButton.Button1);
				O0_0_O__.o0OOo__._o.(a_, "");
			}
		}

		/// <summary>
		/// 卸载表
		/// </summary>
		/// <param name="DataTableNames">要卸载的表名，表名和表名之间用符号“|”隔开</param>
		// Token: 0x060024E0 RID: 9440 RVA: 0x0010D024 File Offset: 0x0010B224
		[o_00__("2756")]
		public void Unload(string DataTableNames)
		{
			try
			{
				OO_00oOO.LockBaseMainForm();
				string[] array = DataTableNames.Split(new char[]
				{
					'|'
				});
				try
				{
					foreach (Relation relation in OO_00oOO.Relations)
					{
						string right = relation.ParentTable.Name;
						string right2 = relation.ChildTable.Name;
						bool flag;
						bool flag2;
						foreach (string left in array)
						{
							if (Operators.CompareString(left, right, true) == 0)
							{
								flag = true;
							}
							if (Operators.CompareString(left, right2, true) == 0)
							{
								flag2 = true;
							}
						}
						if (flag ^ flag2)
						{
							MessageBox.Show("关联表必须同步卸载！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
						}
					}
				}
				finally
				{
					IEnumerator<Relation> enumerator;
					if (enumerator != null)
					{
						enumerator.Dispose();
					}
				}
				foreach (string a_ in array)
				{
					try
					{
						foreach (DataCol dataCol in OO_00oOO.DataTables[a_].DataCols)
						{
							if (Operators.CompareString(dataCol.Expression, "", true) > 0)
							{
								dataCol.Expression = string.Empty;
							}
						}
					}
					finally
					{
						IEnumerator<DataCol> enumerator2;
						if (enumerator2 != null)
						{
							enumerator2.Dispose();
						}
					}
				}
				for (int k = OO_00oOO.Relations.Count - 1; k >= 0; k += -1)
				{
					Relation relation2 = OO_00oOO.Relations[k];
					string right3 = relation2.ParentTable.Name;
					string right4 = relation2.ChildTable.Name;
					bool flag3 = false;
					bool flag4 = false;
					foreach (string left2 in array)
					{
						if (Operators.CompareString(left2, right3, true) == 0)
						{
							flag3 = true;
						}
						if (Operators.CompareString(left2, right4, true) == 0)
						{
							flag4 = true;
						}
					}
					if (flag3 && flag4)
					{
						OooOOoOOo.OoO___._O0.(relation2.Name);
					}
				}
				foreach (string tableName in array)
				{
					this.Remove(tableName);
				}
			}
			catch (Exception a_2)
			{
				O0_0_O__.o0OOo__._o.(a_2, "");
			}
			finally
			{
				OO_00oOO.UnlockBaseMainForm();
			}
		}

		// Token: 0x060024E1 RID: 9441 RVA: 0x0010D298 File Offset: 0x0010B498
		[EditorBrowsable(EditorBrowsableState.Never)]
		public List<string> GetDetailNames()
		{
			List<string> list = new List<string>();
			O00O0_oo_.O_._0o_Oo0.().Open();
			DataRow[] array = O00O0_oo_.O_._0o_Oo0.().GetSchema("Tables").Select("[TABLE_TYPE]='TABLE' ");
			checked
			{
				for (int i = 0; i < array.Length; i++)
				{
					string text = Conversions.ToString(array[i]["TABLE_NAME"]);
					if (!O__OO0__O.O0O0.o_..Contains(text) && text.StartsWith("~TMPCLP"))
					{
						list.Add(text.Substring(7) + ".1");
					}
				}
				O00O0_oo_.O_._0o_Oo0.().Close();
				DataTable dataTable = O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.OoOoooO.oooO0o.()];
				try
				{
					foreach (object obj in dataTable.Rows)
					{
						DataRow dataRow = (DataRow)obj;
						OtherTableTypeEnum otherTableTypeEnum = (OtherTableTypeEnum)Conversions.ToInteger(dataRow["Type"]);
						string text2 = Conversions.ToString(dataRow["Name"]);
						if (otherTableTypeEnum == OtherTableTypeEnum.InnerQuery)
						{
							text2 += ".2";
						}
						else if (otherTableTypeEnum == OtherTableTypeEnum.Table)
						{
							text2 = text2 + ".3." + dataRow["DataSource"].ToString();
						}
						else if (otherTableTypeEnum == OtherTableTypeEnum.Query)
						{
							text2 = text2 + ".4." + dataRow["DataSource"].ToString();
						}
						list.Add(text2);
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
					foreach (object obj2 in O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.O_.O_oo.()].Rows)
					{
						DataRow dataRow2 = (DataRow)obj2;
						list.Add(Conversions.ToString(dataRow2["Name"]) + ".5");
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
				return list;
			}
		}

		// Token: 0x060024E2 RID: 9442 RVA: 0x0010D4A4 File Offset: 0x0010B6A4
		[EditorBrowsable(EditorBrowsableState.Never)]
		public List<string> GetDataTableNames()
		{
			List<string> list = new List<string>();
			O00O0_oo_.O_._0o_Oo0.().Open();
			DataRow[] array = O00O0_oo_.O_._0o_Oo0.().GetSchema("Tables").Select("[TABLE_TYPE]='TABLE' ");
			checked
			{
				for (int i = 0; i < array.Length; i++)
				{
					string text = Conversions.ToString(array[i]["TABLE_NAME"]);
					if (!O__OO0__O.O0O0.o_..Contains(text) && text.StartsWith("~TMPCLP"))
					{
						list.Add(text.Substring(7));
					}
				}
				O00O0_oo_.O_._0o_Oo0.().Close();
				DataTable dataTable = O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.OoOoooO.oooO0o.()];
				try
				{
					foreach (object obj in dataTable.Rows)
					{
						DataRow dataRow = (DataRow)obj;
						list.Add(Conversions.ToString(dataRow["Name"]));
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
					foreach (object obj2 in O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.O_.O_oo.()].Rows)
					{
						DataRow dataRow2 = (DataRow)obj2;
						list.Add(Conversions.ToString(dataRow2["Name"]));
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
				return list;
			}
		}

		// Token: 0x04000F31 RID: 3889
		internal Dictionary<string, DataTable> <<EMPTY_NAME>>;

		// Token: 0x04000F32 RID: 3890
		private bool <<EMPTY_NAME>>;

		// Token: 0x04000F33 RID: 3891
		private BooleanEnum <<EMPTY_NAME>>;
	}
}
