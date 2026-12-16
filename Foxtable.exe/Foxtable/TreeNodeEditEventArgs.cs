using System;
using System.ComponentModel;
using System.Windows.Forms;
using Foxtable.WinForm;

namespace Foxtable
{
	// Token: 0x020002BB RID: 699
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class TreeNodeEditEventArgs : ControlEventArgs
	{
		// Token: 0x0600262F RID: 9775 RVA: 0x0011A6E8 File Offset: 0x001188E8
		public TreeNodeEditEventArgs(System.Windows.Forms.Control A_0, Foxtable.WinForm.Form A_1, Foxtable.WinForm.TreeNode A_2, string A_3) : base(A_0, A_1)
		{
			this.o.0_O_oO_O0O_. = A_2;
			this.oOOo00.oO_0. = A_3;
		}

		/// <summary>
		/// 被编辑的节点
		/// </summary>
		// Token: 0x17000848 RID: 2120
		// (get) Token: 0x06002630 RID: 9776 RVA: 0x0011A701 File Offset: 0x00118901
		public Foxtable.WinForm.TreeNode Node
		{
			get
			{
				return this.o.0_O_oO_O0O_.;
			}
		}

		/// <summary>
		/// 输入的新标题
		/// </summary>
		// Token: 0x17000849 RID: 2121
		// (get) Token: 0x06002631 RID: 9777 RVA: 0x0011A709 File Offset: 0x00118909
		public string NewText
		{
			get
			{
				return this.oOOo00.oO_0.;
			}
		}

		// Token: 0x04000FD4 RID: 4052
		private Foxtable.WinForm.TreeNode <<EMPTY_NAME>>;

		// Token: 0x04000FD5 RID: 4053
		private string <<EMPTY_NAME>>;
	}
}
