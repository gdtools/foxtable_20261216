using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Windows.Forms;
using C1.Win.C1FlexGrid;
using Foxtable.RibbonMenu;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable.Syscmd
{
	/// <summary>
	/// 与行相关的系统命令
	/// </summary>
	// Token: 0x02000544 RID: 1348
	[StandardModule]
	public sealed class Row
	{
		/// <summary>
		/// 增加一行
		/// </summary>
		// Token: 0x06005AE8 RID: 23272 RVA: 0x0026C610 File Offset: 0x0026A810
		[o_00__("0109")]
		public static void AddNew()
		{
			Table table = OO_00oOO.CurrentTable;
			if (table != null && (table.GridTreeVisible || table.foxGrid.o0O__._O.()))
			{
				GridTree.AddSlibing();
				return;
			}
			Row.AddNews(1);
		}

		/// <summary>
		/// 增加多行
		/// </summary>
		/// <param name="Rows">要增加行的行数，如果省略，会出现一个窗口用于输入行数</param>
		// Token: 0x06005AE9 RID: 23273 RVA: 0x0026C648 File Offset: 0x0026A848
		[o_00__("0109")]
		public static void AddNews(int Rows = -1)
		{
			if (OO_00oOO.CurrentTable != null && Row.Oo.o_0O_.() && !OO_00oOO.CurrentTable.GridTreeVisible && !OO_00oOO.CurrentTable.foxGrid.o0O__._O.())
			{
				if (Rows == -1)
				{
					o\u3002\u3000\u3002\u3002\u3000o\u3000\u3000\u3002\u3000\u3002\u3000 o_u3002_u3000_u3002_u3002_u3000o_u3000_u3000_u3002_u3000_u3002_u = new o\u3002\u3000\u3002\u3002\u3000o\u3000\u3000\u3002\u3000\u3002\u3000("新增行", "请输入行数:", 5, 1, 300, "每次最多允许增加300行！");
					if (o_u3002_u3000_u3002_u3002_u3000o_u3000_u3000_u3002_u3000_u3002_u.ShowDialog() == DialogResult.Cancel)
					{
						return;
					}
					Rows = o_u3002_u3000_u3002_u3002_u3000o_u3000_u3000_u3002_u3000_u3002_u.Value;
				}
				if (Rows >= 1)
				{
					try
					{
						DataTable dataTable = OO_00oOO.CurrentTable.View.oo_Oo_Oo._oo.();
						int count = OO_00oOO.CurrentTable.View.Count;
						if (dataTable.Rows.Count > 0)
						{
							DataRow dataRow = dataTable.Rows[dataTable.Rows.Count - 1];
						}
						OO_00oOO.CurrentTable.Rows.AddNew(Rows);
						if (OO_00oOO.CurrentTable.View.Count > count)
						{
							OO_00oOO.CurrentTable.ClearEditInfos();
						}
					}
					catch (Exception a_)
					{
						O0_0_O__.o0OOo__._o.(a_, "");
					}
				}
			}
		}

		/// <summary>
		/// 克隆行
		/// </summary>
		// Token: 0x06005AEA RID: 23274 RVA: 0x0026C76C File Offset: 0x0026A96C
		[o_00__("1792")]
		public static void Clone()
		{
			if (OO_00oOO.CurrentTable != null && Row.Oo.o_0O_.())
			{
				if (OO_00oOO.CurrentTable.GridTreeVisible || OO_00oOO.CurrentTable.foxGrid.o0O__._O.())
				{
					GridTree.Clone();
					return;
				}
				if (OO_00oOO.CurrentTable != null && OO_00oOO.CurrentTable.Current != null)
				{
					DataTable dataTable = OO_00oOO.CurrentTable.View.oo_Oo_Oo._oo.();
					int count = dataTable.Rows.Count;
					if (count > 0)
					{
						DataRow dataRow = dataTable.Rows[dataTable.Rows.Count - 1];
					}
					OO_00oOO.CurrentTable.Current.Clone();
					if (dataTable.Rows.Count > count)
					{
						OO_00oOO.CurrentTable.O00O00oO.Oo0..Clear();
						if (OO_00oOO.CurrentTable.foxGrid.Row <= OO_00oOO.CurrentTable.foxGrid.Rows.Fixed)
						{
							OO_00oOO.CurrentTable.foxGrid.Row = OO_00oOO.CurrentTable.foxGrid.Rows.Fixed;
						}
					}
				}
			}
		}

		/// <summary>
		/// 插入行
		/// </summary>
		// Token: 0x06005AEB RID: 23275 RVA: 0x0026C87C File Offset: 0x0026AA7C
		[o_00__("1791")]
		public static void Insert()
		{
			Table table = OO_00oOO.CurrentTable;
			if (table != null && (table.GridTreeVisible || table.foxGrid.o0O__._O.()))
			{
				GridTree.InsertSlibing();
				return;
			}
			if (Row.Oo.o_0O_.() && OO_00oOO.CurrentTable != null)
			{
				OO_00oOO.CurrentTable.Rows.InsertNew();
			}
		}

		// Token: 0x06005AEC RID: 23276 RVA: 0x0026C8CC File Offset: 0x0026AACC
		internal static bool <<EMPTY_NAME>>()
		{
			bool result;
			if (!OO_00oOO.CurrentTable.AllowEdit)
			{
				result = false;
			}
			else if (OO_00oOO.CurrentTable.View.oo_Oo_Oo._oo.() != null && OO_00oOO.CurrentTable.View.oo_Oo_Oo._oo.().Row.RowState == DataRowState.Detached)
			{
				MessageBox.Show("在当前行输入主键值之前，不能增加新行！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
				result = false;
			}
			else if (OO_00oOO.CurrentTable.IsSubtotal)
			{
				MessageBox.Show("不能在汇总模式下增加行，请先退出汇总模式！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
				result = false;
			}
			else if (!OO_00oOO.CurrentTable.AllowAddNew)
			{
				MessageBox.Show("增加行失败，Table\"" + OO_00oOO.CurrentTable.Name + "\"的AllowAddNew属性为False！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
				result = false;
			}
			else
			{
				result = true;
			}
			return result;
		}

		/// <summary>
		/// 删除行
		/// </summary>
		// Token: 0x06005AED RID: 23277 RVA: 0x0026C990 File Offset: 0x0026AB90
		[o_00__("0110")]
		public static void Delete()
		{
			if (OO_00oOO.CurrentTable.Position >= 0 && OO_00oOO.CurrentTable.AllowEdit)
			{
				if (OO_00oOO.CurrentTable.IsSubtotal)
				{
					MessageBox.Show("不能在汇总模式下删除行，请先退出汇总模式！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
					return;
				}
				if (!OO_00oOO.CurrentTable.DataTable.DeleteRowPrompt || MessageBox.Show("是否要删除选定行？", "提示", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.No)
				{
					if (!OO_00oOO.CurrentTable.AllowDelete)
					{
						MessageBox.Show("删除行失败，Table\"" + OO_00oOO.CurrentTable.Name + "\"的AllowDelete属性为False！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
						return;
					}
					if (OO_00oOO.CurrentTable.GridTreeVisible)
					{
						oO0__0Oo0 oO0__0Oo = OO_00oOO.CurrentTable.foxGrid;
						int topRow = oO0__0Oo.Selection.TopRow;
						int bottomRow = oO0__0Oo.Selection.BottomRow;
						int i = topRow;
						while (i <= bottomRow)
						{
							if (!oO0__0Oo.Rows[i].Visible)
							{
								if (MessageBox.Show("选定区域含有不可见的折叠行，是否继续执行删除行操作?", "确定", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
								{
									return;
								}
								break;
							}
							else
							{
								i++;
							}
						}
					}
					List<oooo_> list = new List<oooo_>();
					OO_00oOO.CurrentTable.ClearEditInfos();
					Foxtable.RibbonMenu.StatusBar.Message1 = "正在删除记录...";
					Application.DoEvents();
					List<DataTable> list2 = new List<DataTable>();
					try
					{
						OO_00oOO.LockBaseMainForm();
						List<DataRow> list3 = new List<DataRow>();
						list2.Add(OO_00oOO.CurrentTable.DataTable.BaseTable);
						Row.Oo.o_0O_.(list2, OO_00oOO.CurrentTable.DataTable.BaseTable);
						int topRow2 = OO_00oOO.CurrentTable.foxGrid.Selection.TopRow;
						int bottomRow2 = OO_00oOO.CurrentTable.foxGrid.Selection.BottomRow;
						OO_00oOO.CurrentTable.foxGrid;
						int num = topRow2;
						for (int j = bottomRow2; j >= num; j += -1)
						{
							int dataIndex = OO_00oOO.CurrentTable.foxGrid.Rows[j].DataIndex;
							if (dataIndex >= 0)
							{
								list3.Add(OO_00oOO.CurrentTable.View.O_.o_oOo_O.(dataIndex).Row);
							}
						}
						if (list3.Count > 1)
						{
							if (OO_00oOO.CurrentTable.GridTreeVisible)
							{
								try
								{
									foreach (DataTable dataTable in list2)
									{
										OO_00oOO.DataTables[dataTable.TableName].IsDeletingRows = true;
									}
									goto IL_2CF;
								}
								finally
								{
									List<DataTable>.Enumerator enumerator;
									((IDisposable)enumerator).Dispose();
								}
							}
							try
							{
								foreach (DataTable dataTable2 in list2)
								{
									try
									{
										foreach (Table table in OO_00oOO.Tables)
										{
											if (table.View.oo_Oo_Oo._oo.() == dataTable2)
											{
												list.Add(new oooo_(table));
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
								}
							}
							finally
							{
								List<DataTable>.Enumerator enumerator2;
								((IDisposable)enumerator2).Dispose();
							}
						}
						IL_2CF:
						try
						{
							foreach (DataRow a_ in list3)
							{
								if (!new DataRow(a_).o0o.0_O0o__oo.())
								{
									break;
								}
							}
						}
						finally
						{
							List<DataRow>.Enumerator enumerator4;
							((IDisposable)enumerator4).Dispose();
						}
					}
					catch (Exception a_2)
					{
						O0_0_O__.o0OOo__._o.(a_2, "");
					}
					finally
					{
						Foxtable.RibbonMenu.StatusBar.Message1 = "";
						try
						{
							foreach (oooo_ oooo_ in list)
							{
								oooo_.Oo_0_o__.o_oo_.(null);
							}
						}
						finally
						{
							List<oooo_>.Enumerator enumerator5;
							((IDisposable)enumerator5).Dispose();
						}
						try
						{
							foreach (DataTable dataTable3 in list2)
							{
								if (OO_00oOO.DataTables[dataTable3.TableName].IsDeletingRows)
								{
									OO_00oOO.DataTables[dataTable3.TableName].IsDeletingRows = false;
									try
									{
										foreach (Table table2 in OO_00oOO.Tables)
										{
											if (table2.View.oo_Oo_Oo._oo.() == dataTable3)
											{
												table2.RaiseCurrentChanged();
												table2.RaisePositionChanged();
											}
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
							}
						}
						finally
						{
							List<DataTable>.Enumerator enumerator6;
							((IDisposable)enumerator6).Dispose();
						}
						OO_00oOO.UnlockBaseMainForm();
					}
				}
			}
		}

		// Token: 0x06005AEE RID: 23278 RVA: 0x0026CE98 File Offset: 0x0026B098
		internal static void <<EMPTY_NAME>>(List<DataTable> A_0, DataTable A_1)
		{
			try
			{
				foreach (object obj in A_1.ChildRelations)
				{
					DataRelation dataRelation = (DataRelation)obj;
					if (!A_0.Contains(dataRelation.ChildTable))
					{
						A_0.Add(dataRelation.ChildTable);
						Row.Oo.o_0O_.(A_0, dataRelation.ChildTable);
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

		/// <summary>
		/// 锁定行
		/// </summary>
		// Token: 0x06005AEF RID: 23279 RVA: 0x0026CF14 File Offset: 0x0026B114
		[o_00__("0111")]
		public static void Lock()
		{
			if (OO_00oOO.CurrentTable.AllowEdit && OO_00oOO.CurrentTable.Position >= 0)
			{
				if (!OO_00oOO.CurrentTable.AllowLockRow)
				{
					MessageBox.Show("锁定行失败，Table\"" + OO_00oOO.CurrentTable.Name + "\"的AllowLockRow属性为False！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
					return;
				}
				int num = Math.Min(OO_00oOO.CurrentTable.foxGrid.Row, OO_00oOO.CurrentTable.foxGrid.RowSel);
				int num2 = Math.Max(OO_00oOO.CurrentTable.foxGrid.Row, OO_00oOO.CurrentTable.foxGrid.RowSel);
				Oo_0Oo_0_0o oo_0Oo_0_0o = new Oo_0Oo_0_0o();
				int num3 = num2;
				for (int i = num; i <= num3; i++)
				{
					int dataIndex = OO_00oOO.CurrentTable.foxGrid.Rows[i].DataIndex;
					if (dataIndex >= 0)
					{
						Row row = OO_00oOO.CurrentTable.Rows[dataIndex];
						if (row.DataRow != null)
						{
							if (!row.Locked)
							{
								oo_0Oo_0_0o.oo.O00O_.(row.DataRow.BaseRow);
								row.Locked = true;
								OooOOoOOo.o__o0__O_0O.0_.(row.DataRow.BaseRow);
							}
						}
					}
				}
				if (oo_0Oo_0_0o.oo.O00O_.() > 0)
				{
					OO_00oOO.CurrentTable.O00O00oO.Oo0..oOoo0oOOo_._Oo.(oo_0Oo_0_0o);
				}
			}
		}

		/// <summary>
		/// 取消锁定行
		/// </summary>
		// Token: 0x06005AF0 RID: 23280 RVA: 0x0026D060 File Offset: 0x0026B260
		[o_00__("0111")]
		public static void UnLock()
		{
			if (OO_00oOO.CurrentTable.Position >= 0 && OO_00oOO.CurrentTable.AllowEdit)
			{
				if (!OO_00oOO.CurrentTable.AllowUnLockRow)
				{
					MessageBox.Show("取消锁定行失败，Table\"" + OO_00oOO.CurrentTable.Name + "\"的AllowUnlockRow属性为False！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
					return;
				}
				int num = Math.Min(OO_00oOO.CurrentTable.foxGrid.Row, OO_00oOO.CurrentTable.foxGrid.RowSel);
				int num2 = Math.Max(OO_00oOO.CurrentTable.foxGrid.Row, OO_00oOO.CurrentTable.foxGrid.RowSel);
				Oo_0Oo_0_0o oo_0Oo_0_0o = new Oo_0Oo_0_0o();
				int num3 = num2;
				for (int i = num; i <= num3; i++)
				{
					int dataIndex = OO_00oOO.CurrentTable.foxGrid.Rows[i].DataIndex;
					if (dataIndex >= 0)
					{
						Row row = OO_00oOO.CurrentTable.Rows[dataIndex];
						if (row.DataRow != null)
						{
							if (row.Locked)
							{
								oo_0Oo_0_0o.oo.O00O_.(row.DataRow.BaseRow);
								row.Locked = false;
								OooOOoOOo.o__o0__O_0O.0_.(row.DataRow.BaseRow);
							}
						}
					}
				}
				if (oo_0Oo_0_0o.oo.O00O_.() > 0)
				{
					OO_00oOO.CurrentTable.O00O00oO.Oo0..oOoo0oOOo_._Oo.(oo_0Oo_0_0o);
				}
			}
		}

		/// <summary>
		/// 设置行高
		/// </summary>
		// Token: 0x06005AF1 RID: 23281 RVA: 0x0026D1A9 File Offset: 0x0026B3A9
		[o_00__("0114")]
		public static void Height()
		{
			if (OO_00oOO.CurrentTable != null)
			{
				new O\u3002\u3000\u3002\u3002\u3000\u3000(OO_00oOO.CurrentTable).ShowDialog();
			}
		}

		// Token: 0x06005AF2 RID: 23282 RVA: 0x0026D1C2 File Offset: 0x0026B3C2
		[EditorBrowsable(EditorBrowsableState.Never)]
		public static void Refresh()
		{
			Row.Load();
		}

		/// <summary>
		/// 同步行
		/// </summary>
		// Token: 0x06005AF3 RID: 23283 RVA: 0x0026D1CC File Offset: 0x0026B3CC
		[o_00__("0115")]
		public static void Load()
		{
			if (!OO_00oOO.CurrentTable.DataTable.frd_IsTemporary && OO_00oOO.CurrentTable.foxGrid.Selection.TopRow >= 0)
			{
				List<DataRow> list = new List<DataRow>();
				int topRow = OO_00oOO.CurrentTable.foxGrid.Selection.TopRow;
				int bottomRow = OO_00oOO.CurrentTable.foxGrid.Selection.BottomRow;
				for (int i = topRow; i <= bottomRow; i++)
				{
					if (OO_00oOO.CurrentTable.foxGrid.Rows[i].DataIndex >= 0)
					{
						list.Add(new DataRow(OO_00oOO.CurrentTable.View.O_.o_oOo_O.(OO_00oOO.CurrentTable.foxGrid.Rows[i].DataIndex).Row));
					}
				}
				if (Operators.CompareString(OO_00oOO.CurrentTable.DataTable.DataServer, "", true) == 0)
				{
					ConnectionState state = OO_00oOO.CurrentTable.DataTable.frd_Connection.State;
					try
					{
						if (state != ConnectionState.Open)
						{
							OO_00oOO.CurrentTable.DataTable.frd_Connection.Open();
						}
						try
						{
							foreach (DataRow dataRow in list)
							{
								if (dataRow.RowState != DataRowState.Added)
								{
									dataRow.Load(true);
								}
							}
						}
						finally
						{
							List<DataRow>.Enumerator enumerator;
							((IDisposable)enumerator).Dispose();
						}
						return;
					}
					catch (Exception ex)
					{
						return;
					}
					finally
					{
						if (state != ConnectionState.Open)
						{
							OO_00oOO.CurrentTable.DataTable.frd_Connection.Close();
						}
					}
				}
				Row row = OO_00oOO.CurrentTable.Current;
				if (row != null)
				{
					row.Load(true);
				}
			}
		}

		/// <summary>
		/// 隐藏未选定航
		/// </summary>
		// Token: 0x06005AF4 RID: 23284 RVA: 0x0026D398 File Offset: 0x0026B598
		[o_00__("1543")]
		public static void HideUnSelectedRows()
		{
			if (OO_00oOO.CurrentTable != null)
			{
				OO_00oOO.CurrentTable.O.OOoOOo_.(1);
			}
		}

		/// <summary>
		/// 隐藏选定行
		/// </summary>
		// Token: 0x06005AF5 RID: 23285 RVA: 0x0026D3AC File Offset: 0x0026B5AC
		[o_00__("1543")]
		public static void HideSelectedRows()
		{
			if (OO_00oOO.CurrentTable != null)
			{
				OO_00oOO.CurrentTable.O.OOoOOo_.(0);
			}
		}

		// Token: 0x06005AF6 RID: 23286 RVA: 0x0026D3C0 File Offset: 0x0026B5C0
		[EditorBrowsable(EditorBrowsableState.Never)]
		public static void ShowHideRows()
		{
		}

		/// <summary>
		/// 上移行
		/// </summary>
		// Token: 0x06005AF7 RID: 23287 RVA: 0x0026D3C4 File Offset: 0x0026B5C4
		public static void MoveUp()
		{
			Table table = OO_00oOO.CurrentTable;
			if (table != null)
			{
				if (table.GridTreeVisible || table.foxGrid.o0O__._O.())
				{
					GridTree.MoveUp();
					return;
				}
				try
				{
					Table table2 = table;
					table2.StopRedraw();
					CellRange selection = table2.foxGrid.Selection;
					if (selection.TopRow != -1 && selection.BottomRow != -1)
					{
						if (table2.TopPosition == table2.BottomPosition)
						{
							if (!table2.Current.Move(table2.Position - 1))
							{
								return;
							}
						}
						else if (table2.TopPosition <= 0 || !table2.Rows[table2.TopPosition - 1].Move(table2.BottomPosition))
						{
							return;
						}
						table2.foxGrid.Select(selection.r1 - 1, selection.c1, selection.r2 - 1, selection.c2);
						table2.ClearEditInfos();
					}
				}
				catch (Exception a_)
				{
					O0_0_O__.o0OOo__._o.(a_, "");
				}
				finally
				{
					table.ResumeRedraw();
				}
			}
		}

		/// <summary>
		/// 下移行
		/// </summary>
		// Token: 0x06005AF8 RID: 23288 RVA: 0x0026D4EC File Offset: 0x0026B6EC
		public static void MoveDown()
		{
			Table table = OO_00oOO.CurrentTable;
			if (table != null)
			{
				if (table.GridTreeVisible || table.foxGrid.o0O__._O.())
				{
					GridTree.MoveDown();
					return;
				}
				try
				{
					Table table2 = table;
					table2.StopRedraw();
					CellRange selection = table2.foxGrid.Selection;
					if (selection.TopRow != -1 && selection.BottomRow != -1)
					{
						if (table2.TopPosition == table2.BottomPosition)
						{
							if (!table2.Current.Move(table2.Position + 1))
							{
								return;
							}
						}
						else if (table2.BottomPosition >= table2.o0.00o.(false) - 1 || !table2.Rows[table2.BottomPosition + 1].Move(table2.TopPosition))
						{
							return;
						}
						table2.foxGrid.Select(selection.r1 + 1, selection.c1, selection.r2 + 1, selection.c2);
						table2.ClearEditInfos();
					}
				}
				catch (Exception a_)
				{
					O0_0_O__.o0OOo__._o.(a_, "");
				}
				finally
				{
					table.ResumeRedraw();
				}
			}
		}
	}
}
