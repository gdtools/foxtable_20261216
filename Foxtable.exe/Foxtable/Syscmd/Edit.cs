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
	/// <summary>
	/// 和编辑相关的系统命令
	/// </summary>
	// Token: 0x02000541 RID: 1345
	[StandardModule]
	public sealed class Edit
	{
		/// <summary>
		/// 系列填充
		/// </summary>
		// Token: 0x06005A5B RID: 23131 RVA: 0x002659E4 File Offset: 0x00263BE4
		[o_00__("0140")]
		public static void SerialFill()
		{
			if (OO_00oOO.CurrentTable != null)
			{
				OO_00oOO.CurrentTable.oOO0.00.();
			}
		}

		/// <summary>
		/// 重复填充
		/// </summary>
		// Token: 0x06005A5C RID: 23132 RVA: 0x002659F7 File Offset: 0x00263BF7
		[o_00__("0140")]
		public static void RepeatFill()
		{
			if (OO_00oOO.CurrentTable != null)
			{
				OO_00oOO.CurrentTable.oO0O0_O_o_O0._.();
			}
		}

		/// <summary>
		/// 查找
		/// </summary>
		// Token: 0x06005A5D RID: 23133 RVA: 0x00265A0C File Offset: 0x00263C0C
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

		/// <summary>
		/// 替换
		/// </summary>
		// Token: 0x06005A5E RID: 23134 RVA: 0x00265A5C File Offset: 0x00263C5C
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

		/// <summary>
		/// 撤销
		/// </summary>
		// Token: 0x06005A5F RID: 23135 RVA: 0x00265AB9 File Offset: 0x00263CB9
		public static void Undo()
		{
			if (OO_00oOO.CurrentTable != null)
			{
				OO_00oOO.CurrentTable.Undo();
			}
		}

		/// <summary>
		/// 重做
		/// </summary>
		// Token: 0x06005A60 RID: 23136 RVA: 0x00265ACC File Offset: 0x00263CCC
		public static void Redo()
		{
			if (OO_00oOO.CurrentTable != null)
			{
				OO_00oOO.CurrentTable.Redo();
			}
		}

		/// <summary>
		/// 复制
		/// </summary>
		// Token: 0x06005A61 RID: 23137 RVA: 0x00265ADF File Offset: 0x00263CDF
		public static void Copy()
		{
			SendKeys.Send("^C");
		}

		/// <summary>
		/// 粘贴
		/// </summary>
		// Token: 0x06005A62 RID: 23138 RVA: 0x00265AEB File Offset: 0x00263CEB
		public static void Paste()
		{
			SendKeys.Send("^V");
		}

		/// <summary>
		/// 剪切
		/// </summary>
		// Token: 0x06005A63 RID: 23139 RVA: 0x00265AF7 File Offset: 0x00263CF7
		public static void Cut()
		{
			SendKeys.Send("^X");
		}

		/// <summary>
		/// 删除
		/// </summary>
		// Token: 0x06005A64 RID: 23140 RVA: 0x00265B03 File Offset: 0x00263D03
		public static void Delete()
		{
			SendKeys.Send("{DELETE}");
		}

		// Token: 0x06005A65 RID: 23141 RVA: 0x00265B0F File Offset: 0x00263D0F
		[EditorBrowsable(EditorBrowsableState.Never)]
		public static void InsertFile()
		{
			OO_00oOO.CurrentTable;
		}

		/// <summary>
		/// 插入符号
		/// </summary>
		// Token: 0x06005A66 RID: 23142 RVA: 0x00265B17 File Offset: 0x00263D17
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

		/// <summary>
		/// 还原数据
		/// </summary>
		// Token: 0x06005A67 RID: 23143 RVA: 0x00265B50 File Offset: 0x00263D50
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

		/// <summary>
		/// 清零
		/// </summary>
		// Token: 0x06005A68 RID: 23144 RVA: 0x00265D5C File Offset: 0x00263F5C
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

		// Token: 0x0400233F RID: 9023
		private static O__\u3002\u3002\u3000\u3000\u3002\u3002 <<EMPTY_NAME>>;

		// Token: 0x04002340 RID: 9024
		private static O__\u3002\u3002\u3000\u3000\u3002\u3002 <<EMPTY_NAME>>;

		// Token: 0x04002341 RID: 9025
		private static o\u3000\u3000\u3002\u3002\u3000\u3000_\u3000O\u3000 <<EMPTY_NAME>>;
	}
}
