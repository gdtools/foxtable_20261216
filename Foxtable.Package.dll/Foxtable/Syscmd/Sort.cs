using System;
using System.Collections.Generic;
using System.ComponentModel;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable.Syscmd
{
	// Token: 0x02000532 RID: 1330
	[StandardModule]
	[o_00__("0116")]
	public sealed class Sort
	{
		// Token: 0x0600580F RID: 22543 RVA: 0x0022DDC0 File Offset: 0x0022BFC0
		public static void Ascending()
		{
			Sort.Oo.o_0O_.(false);
		}

		// Token: 0x06005810 RID: 22544 RVA: 0x0022DDC8 File Offset: 0x0022BFC8
		public static void Descending()
		{
			Sort.Oo.o_0O_.(true);
		}

		// Token: 0x06005811 RID: 22545 RVA: 0x0022DDD0 File Offset: 0x0022BFD0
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

		// Token: 0x06005812 RID: 22546 RVA: 0x0022DF68 File Offset: 0x0022C168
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
