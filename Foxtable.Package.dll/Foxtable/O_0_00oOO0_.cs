using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Windows.Forms;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x020000BB RID: 187
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class O_0_00oOO0_ : IComparer<TreeNode>
	{
		// Token: 0x06000833 RID: 2099 RVA: 0x00037A61 File Offset: 0x00035C61
		public O_0_00oOO0_(bool A_0)
		{
			this.O_.oo. = A_0;
		}

		// Token: 0x06000834 RID: 2100 RVA: 0x00037A70 File Offset: 0x00035C70
		public int <<EMPTY_NAME>>(TreeNode A_0, TreeNode A_1)
		{
			string text = A_0.Text;
			string text2 = A_1.Text;
			int result;
			if (Operators.CompareString(text, "显示所有行", true) == 0)
			{
				result = -1;
			}
			else if (Operators.CompareString(text2, "显示所有行", true) == 0)
			{
				result = 1;
			}
			else
			{
				if (text.IndexOf("(") > 0 && text.EndsWith(")"))
				{
					text = text.Substring(0, text.IndexOf("("));
				}
				if (text2.IndexOf("(") > 0 && text2.EndsWith(")"))
				{
					text2 = text2.Substring(0, text2.IndexOf("("));
				}
				if (this.O_.oo.)
				{
					result = -string.Compare(A_0.Text, A_1.Text, true);
				}
				else
				{
					result = string.Compare(A_0.Text, A_1.Text, true);
				}
			}
			return result;
		}

		// Token: 0x040002C1 RID: 705
		private bool <<EMPTY_NAME>>;
	}
}
