using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using C1.Win.C1FlexGrid;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable.Syscmd
{
	// Token: 0x0200052E RID: 1326
	[StandardModule]
	public sealed class Edit
	{
		// Token: 0x06005771 RID: 22385 RVA: 0x00227F3C File Offset: 0x0022613C
		[o_00__("0140")]
		public static void SerialFill()
		{
			if (OO_00oOO.CurrentTable != null)
			{
				OO_00oOO.CurrentTable.oOO0.00.();
			}
		}

		// Token: 0x06005772 RID: 22386 RVA: 0x00227F4F File Offset: 0x0022614F
		[o_00__("0140")]
		public static void RepeatFill()
		{
			if (OO_00oOO.CurrentTable != null)
			{
				OO_00oOO.CurrentTable.oO0O0_O_o_O0._.();
			}
		}

		// Token: 0x06005773 RID: 22387 RVA: 0x00227F64 File Offset: 0x00226164
		[o_00__("0138")]
		public static void Find()
		{
			if (Edit.OoO.ooo0Oo_00. == null || Edit.OoO.ooo0Oo_00..IsDisposed)
			{
				Edit.OoO.ooo0Oo_00. = new O__\u3002\u3002\u3000\u3000\u3002\u3002();
			}
			Edit.OoO.ooo0Oo_00..Owner = Main.O0.oOO00.;
			Edit.OoO.ooo0Oo_00..O00._o0Oo0Oo.(false);
			Edit.OoO.ooo0Oo_00..Show();
		}

		// Token: 0x06005774 RID: 22388 RVA: 0x00227FB4 File Offset: 0x002261B4
		[o_00__("0139")]
		public static void Replace()
		{
			if (Edit.O__0_.o0. == null || Edit.O__0_.o0..IsDisposed)
			{
				Edit.O__0_.o0. = new O__\u3002\u3002\u3000\u3000\u3002\u3002();
			}
			Edit.O__0_.o0..Owner = Main.O0.oOO00.;
			Edit.O__0_.o0..O00._o0Oo0Oo.(true);
			Edit.O__0_.o0..Text = "替换";
			Edit.O__0_.o0..Show();
		}

		// Token: 0x06005775 RID: 22389 RVA: 0x00228011 File Offset: 0x00226211
		public static void Undo()
		{
			if (OO_00oOO.CurrentTable != null)
			{
				OO_00oOO.CurrentTable.Undo();
			}
		}

		// Token: 0x06005776 RID: 22390 RVA: 0x00228024 File Offset: 0x00226224
		public static void Redo()
		{
			if (OO_00oOO.CurrentTable != null)
			{
				OO_00oOO.CurrentTable.Redo();
			}
		}

		// Token: 0x06005777 RID: 22391 RVA: 0x00228037 File Offset: 0x00226237
		public static void Copy()
		{
			SendKeys.Send("^C");
		}

		// Token: 0x06005778 RID: 22392 RVA: 0x00228043 File Offset: 0x00226243
		public static void Paste()
		{
			SendKeys.Send("^V");
		}

		// Token: 0x06005779 RID: 22393 RVA: 0x0022804F File Offset: 0x0022624F
		public static void Cut()
		{
			SendKeys.Send("^X");
		}

		// Token: 0x0600577A RID: 22394 RVA: 0x0022805B File Offset: 0x0022625B
		public static void Delete()
		{
			SendKeys.Send("{DELETE}");
		}

		// Token: 0x0600577B RID: 22395 RVA: 0x00228067 File Offset: 0x00226267
		[EditorBrowsable(EditorBrowsableState.Never)]
		public static void InsertFile()
		{
			OO_00oOO.CurrentTable;
		}

		// Token: 0x0600577C RID: 22396 RVA: 0x0022806F File Offset: 0x0022626F
		[o_00__("0142")]
		public static void Symbol()
		{
			if (Edit.OoO.ooo0Oo_00. == null || Edit.OoO.ooo0Oo_00..IsDisposed)
			{
				Edit.OoO.ooo0Oo_00. = new o\u3000\u3000\u3002\u3002\u3000\u3000_\u3000O\u3000();
			}
			Edit.OoO.ooo0Oo_00..Owner = Main.O0.oOO00.;
			Edit.OoO.ooo0Oo_00..Show();
		}

		// Token: 0x0600577D RID: 22397 RVA: 0x002280A8 File Offset: 0x002262A8
		[o_00__("1631")]
		public static void Reject()
		{
			List<DataRow> list = new List<DataRow>();
			if (OO_00oOO.CurrentTable != null)
			{
				CellRange cellRange = OO_00oOO.CurrentTable.foxGrid.Selection;
				if (cellRange.BottomRow != -1 && cellRange.TopRow != -1 && cellRange.LeftCol != -1 && cellRange.RightCol != -1)
				{
					if ((cellRange.RightCol - cellRange.LeftCol + 1) * (cellRange.BottomRow - cellRange.TopRow + 1) < 500)
					{
						OO_00oOO.CurrentTable.O00O00oO.Oo0..oOoo0oOOo_._Oo.(new o_00O(OO_00oOO.CurrentTable, OO_00oOO.CurrentTable.foxGrid.Selection));
					}
					else
					{
						if (MessageBox.Show("确定要还原选定区域吗？", "提示", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
						{
							return;
						}
						OO_00oOO.CurrentTable.ClearEditInfos();
					}
					cellRange = default(CellRange);
					Table table = OO_00oOO.CurrentTable;
					int num = table.TopPosition;
					int num2 = table.BottomPosition;
					for (int i = num; i <= num2; i++)
					{
						DataRow dataRow = table.Rows[i].BaseDataRow;
						if (dataRow.RowState == DataRowState.Modified)
						{
							int leftCol = table.foxGrid.Selection.LeftCol;
							int rightCol = table.foxGrid.Selection.RightCol;
							for (int j = leftCol; j <= rightCol; j++)
							{
								string name = table.foxGrid.Cols[j].Name;
								if (Operators.CompareString(dataRow[name].ToString(), dataRow[name, DataRowVersion.Original].ToString(), true) != 0)
								{
									dataRow[name] = RuntimeHelpers.GetObjectValue(dataRow[name, DataRowVersion.Original]);
								}
							}
						}
						list.Add(dataRow);
					}
					try
					{
						foreach (DataRow dataRow in list)
						{
							OooOOoOOo.o__o0__O_0O.0_.(dataRow);
						}
					}
					finally
					{
						List<DataRow>.Enumerator enumerator;
						((IDisposable)enumerator).Dispose();
					}
				}
			}
		}

		// Token: 0x0600577E RID: 22398 RVA: 0x002282B4 File Offset: 0x002264B4
		[o_00__("1648")]
		public static void ClearZero()
		{
			Table table = OO_00oOO.CurrentTable;
			int leftCol = table.foxGrid.Selection.LeftCol;
			int rightCol = table.foxGrid.Selection.RightCol;
			for (int i = leftCol; i <= rightCol; i++)
			{
				string name = table.foxGrid.Cols[i].Name;
				if (table.DataTable.DataCols[name].IsNumeric)
				{
					int num = table.TopPosition;
					int num2 = table.BottomPosition;
					for (int j = num; j <= num2; j++)
					{
						DataRow dataRow = table.Rows[j].BaseDataRow;
						if (!dataRow.IsNull(name) && Conversion.Val(RuntimeHelpers.GetObjectValue(dataRow[name])) == 0.0)
						{
							dataRow[name] = null;
						}
					}
				}
			}
		}

		// Token: 0x0400224D RID: 8781
		private static O__\u3002\u3002\u3000\u3000\u3002\u3002 <<EMPTY_NAME>>;

		// Token: 0x0400224E RID: 8782
		private static O__\u3002\u3002\u3000\u3000\u3002\u3002 <<EMPTY_NAME>>;

		// Token: 0x0400224F RID: 8783
		private static o\u3000\u3000\u3002\u3002\u3000\u3000_\u3000O\u3000 <<EMPTY_NAME>>;
	}
}
