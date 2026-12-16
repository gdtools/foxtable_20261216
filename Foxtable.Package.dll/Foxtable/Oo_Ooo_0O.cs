using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Windows.Forms;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x020000B5 RID: 181
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class Oo_Ooo_0O : IComparer<TreeNode>
	{
		// Token: 0x06000782 RID: 1922 RVA: 0x0002F748 File Offset: 0x0002D948
		public Oo_Ooo_0O(bool A_0)
		{
			this.O_.oo. = A_0;
		}

		// Token: 0x06000783 RID: 1923 RVA: 0x0002F758 File Offset: 0x0002D958
		public int <<EMPTY_NAME>>(TreeNode A_0, TreeNode A_1)
		{
			int result;
			if (Operators.CompareString(A_0.Text, "显示所有行", true) == 0)
			{
				result = -1;
			}
			else if (Operators.CompareString(A_1.Text, "显示所有行", true) == 0)
			{
				result = 1;
			}
			else
			{
				int x;
				int y;
				int num;
				if (int.TryParse(A_0.Name, out x) && int.TryParse(A_1.Name, out y))
				{
					num = Comparer<int>.Default.Compare(x, y);
				}
				else
				{
					num = Comparer<string>.Default.Compare(A_0.Name, A_1.Name);
				}
				if (num == 0)
				{
					num = string.Compare(A_0.O_0.Oooo.(), A_1.O_0.Oooo.());
				}
				if (this.O_.oo.)
				{
					num = -num;
				}
				result = num;
			}
			return result;
		}

		// Token: 0x0400023F RID: 575
		private bool <<EMPTY_NAME>>;
	}
}
