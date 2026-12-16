using System;
using System.Collections;
using System.ComponentModel;
using System.Data;
using System.Windows.Forms;

namespace Foxtable
{
	// Token: 0x020000B6 RID: 182
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class o_0oo0O : IComparer
	{
		// Token: 0x06000784 RID: 1924 RVA: 0x0002F7FA File Offset: 0x0002D9FA
		public o_0oo0O(string A_0, bool A_1, bool A_2)
		{
			this.O_0__.oo. = '\0';
			this.O_0__.oo. = new OoO0o0_o0o(A_0, A_1);
			this.O_0__.oo. = A_2;
		}

		// Token: 0x06000785 RID: 1925 RVA: 0x0002F81D File Offset: 0x0002DA1D
		public o_0oo0O(string A_0, bool A_1, bool A_2, char A_3)
		{
			this.O_0__.oo. = '\0';
			this.O_0__.oo. = new OoO0o0_o0o(A_0, A_1, A_3);
			this.O_0__.oo. = A_2;
			this.O_0__.oo. = A_3;
		}

		// Token: 0x06000786 RID: 1926 RVA: 0x0002F84C File Offset: 0x0002DA4C
		public int <<EMPTY_NAME>>(object A_0, object A_1)
		{
			if (!this.O_0__.oo.)
			{
				int num = string.Compare(((TreeNode)A_0).Name, ((TreeNode)A_1).Name);
				if (num != 0)
				{
					return num;
				}
			}
			int num2 = this.O_0__.oo..o00O.O0oooO0o_.((DataRowView)((TreeNode)A_0).Tag, (DataRowView)((TreeNode)A_1).Tag);
			int result;
			if (num2 == 0)
			{
				result = string.Compare(((TreeNode)A_0).Text, ((TreeNode)A_1).Text);
			}
			else
			{
				result = num2;
			}
			return result;
		}

		// Token: 0x04000240 RID: 576
		private OoO0o0_o0o <<EMPTY_NAME>>;

		// Token: 0x04000241 RID: 577
		private bool <<EMPTY_NAME>>;

		// Token: 0x04000242 RID: 578
		private char <<EMPTY_NAME>>;
	}
}
