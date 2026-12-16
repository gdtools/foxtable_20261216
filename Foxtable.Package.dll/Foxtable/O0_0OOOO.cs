using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Windows.Forms;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x0200009C RID: 156
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class O0_0OOOO : IComparer<TreeNode>
	{
		// Token: 0x060005C5 RID: 1477 RVA: 0x0001E189 File Offset: 0x0001C389
		public O0_0OOOO(Dictionary<TreeNode, DataRowView> A_0, string A_1, bool A_2)
		{
			this.O_.oo. = A_0;
			this.O_.oo. = new OoO0o0_o0o(A_1, A_2);
		}

		// Token: 0x060005C6 RID: 1478 RVA: 0x0001E1A5 File Offset: 0x0001C3A5
		public O0_0OOOO(Dictionary<TreeNode, DataRowView> A_0, string A_1, bool A_2, char A_3)
		{
			this.O_.oo. = A_0;
			this.O_.oo. = new OoO0o0_o0o(A_1, A_2, A_3);
		}

		// Token: 0x060005C7 RID: 1479 RVA: 0x0001E1C4 File Offset: 0x0001C3C4
		public int <<EMPTY_NAME>>(TreeNode A_0, TreeNode A_1)
		{
			DataRowView dataRowView = null;
			DataRowView dataRowView2 = null;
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
				this.O_.oo..TryGetValue(A_0, out dataRowView);
				this.O_.oo..TryGetValue(A_1, out dataRowView2);
				if (dataRowView == null || dataRowView2 == null)
				{
					result = 0;
				}
				else
				{
					int num = this.O_.oo..o00O.O0oooO0o_.(dataRowView, dataRowView2);
					if (num == 0)
					{
						result = Comparer.DefaultInvariant.Compare(A_0.Text, A_1.Text);
					}
					else
					{
						result = num;
					}
				}
			}
			return result;
		}

		// Token: 0x04000163 RID: 355
		private Dictionary<TreeNode, DataRowView> <<EMPTY_NAME>>;

		// Token: 0x04000164 RID: 356
		private OoO0o0_o0o <<EMPTY_NAME>>;
	}
}
