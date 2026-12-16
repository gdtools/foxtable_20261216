using System;
using System.Collections.Generic;
using System.ComponentModel;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable.Syscmd
{
	/// <summary>
	/// 和排序相关的系统命令
	/// </summary>
	// Token: 0x02000545 RID: 1349
	[o_00__("0116")]
	[StandardModule]
	public sealed class Sort
	{
		/// <summary>
		/// 升序排序
		/// </summary>
		// Token: 0x06005AF9 RID: 23289 RVA: 0x0026D61C File Offset: 0x0026B81C
		public static void Ascending()
		{
			Sort.Oo.o_0O_.(false);
		}

		/// <summary>
		/// 降序排序
		/// </summary>
		// Token: 0x06005AFA RID: 23290 RVA: 0x0026D624 File Offset: 0x0026B824
		public static void Descending()
		{
			Sort.Oo.o_0O_.(true);
		}

		// Token: 0x06005AFB RID: 23291 RVA: 0x0026D62C File Offset: 0x0026B82C
		private static void <<EMPTY_NAME>>(bool A_0)
		{
			Table table = OO_00oOO.CurrentTable;
			if (table != null)
			{
				table.ClearEditInfos();
				string text = "";
				string text2 = "";
				int leftCol = table.foxGrid.Selection.LeftCol;
				int rightCol = table.foxGrid.Selection.RightCol;
				for (int i = leftCol; i <= rightCol; i++)
				{
					if (Operators.CompareString(text2, "", true) > 0)
					{
						text2 += ",";
					}
					string text3 = table.foxGrid.Cols[i].Name.ToLower();
					text2 += text3;
					if (A_0)
					{
						text2 += " DESC";
					}
					if (table.OoOoo.0O_O..ContainsKey(text3.ToLower()))
					{
						table.OoOoo.0O_O..Remove(text3);
					}
				}
				try
				{
					foreach (string text4 in table.OoOoo.0O_O..Keys)
					{
						if (Operators.CompareString(text, "", true) > 0)
						{
							text += ",";
						}
						if (table.OoOoo.0O_O.[text4] == ListSortDirection.Descending)
						{
							text = text + text4 + " DESC";
						}
						else
						{
							text += text4;
						}
					}
				}
				finally
				{
					Dictionary<string, ListSortDirection>.KeyCollection.Enumerator enumerator;
					((IDisposable)enumerator).Dispose();
				}
				if (Operators.CompareString(text2, "", true) > 0)
				{
					if (Operators.CompareString(text, "", true) > 0)
					{
						table.Sort = text2 + "," + text;
						return;
					}
					table.Sort = text2;
				}
			}
		}

		/// <summary>
		/// 取消排序
		/// </summary>
		// Token: 0x06005AFC RID: 23292 RVA: 0x0026D7C4 File Offset: 0x0026B9C4
		public static void UnSort()
		{
			Table table = OO_00oOO.CurrentTable;
			if (table != null)
			{
				table.ClearEditInfos();
				table.View.o_.0oO.("");
				table.Sort = "";
			}
		}
	}
}
