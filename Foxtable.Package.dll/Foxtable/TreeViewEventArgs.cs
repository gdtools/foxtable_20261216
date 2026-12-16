using System;
using System.ComponentModel;
using System.Windows.Forms;
using Foxtable.WinForm;

namespace Foxtable
{
	// Token: 0x020003E4 RID: 996
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class TreeViewEventArgs : ControlEventArgs
	{
		// Token: 0x06003F26 RID: 16166 RVA: 0x001B3A40 File Offset: 0x001B1C40
		public TreeViewEventArgs(System.Windows.Forms.Control A_0, Foxtable.WinForm.Form A_1, Foxtable.WinForm.TreeNode A_2) : base(A_0, A_1)
		{
			this.O0OO00.0_. = A_2;
		}

		// Token: 0x17000DC4 RID: 3524
		// (get) Token: 0x06003F27 RID: 16167 RVA: 0x001B3A51 File Offset: 0x001B1C51
		public Foxtable.WinForm.TreeNode Node
		{
			get
			{
				return this.O0OO00.0_.;
			}
		}

		// Token: 0x040019A1 RID: 6561
		private Foxtable.WinForm.TreeNode <<EMPTY_NAME>>;
	}
}
