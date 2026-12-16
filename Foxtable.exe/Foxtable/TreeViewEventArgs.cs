using System;
using System.ComponentModel;
using System.Windows.Forms;
using Foxtable.WinForm;

namespace Foxtable
{
	// Token: 0x020003F4 RID: 1012
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class TreeViewEventArgs : ControlEventArgs
	{
		// Token: 0x06004193 RID: 16787 RVA: 0x001D8FCC File Offset: 0x001D71CC
		public TreeViewEventArgs(System.Windows.Forms.Control A_0, Foxtable.WinForm.Form A_1, Foxtable.WinForm.TreeNode A_2) : base(A_0, A_1)
		{
			this.O0OO00.0_. = A_2;
		}

		/// <summary>
		/// 触发事件的节点
		/// </summary>
		// Token: 0x17000DC9 RID: 3529
		// (get) Token: 0x06004194 RID: 16788 RVA: 0x001D8FDD File Offset: 0x001D71DD
		public Foxtable.WinForm.TreeNode Node
		{
			get
			{
				return this.O0OO00.0_.;
			}
		}

		// Token: 0x04001A71 RID: 6769
		private Foxtable.WinForm.TreeNode <<EMPTY_NAME>>;
	}
}
