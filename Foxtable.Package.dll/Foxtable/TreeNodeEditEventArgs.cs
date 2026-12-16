using System;
using System.ComponentModel;
using System.Windows.Forms;
using Foxtable.WinForm;

namespace Foxtable
{
	// Token: 0x020002AB RID: 683
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class TreeNodeEditEventArgs : ControlEventArgs
	{
		// Token: 0x0600240B RID: 9227 RVA: 0x000FAB58 File Offset: 0x000F8D58
		public TreeNodeEditEventArgs(System.Windows.Forms.Control A_0, Foxtable.WinForm.Form A_1, Foxtable.WinForm.TreeNode A_2, string A_3) : base(A_0, A_1)
		{
			this.o.0_O_oO_O0O_. = A_2;
			this.oOOo00.oO_0. = A_3;
		}

		// Token: 0x17000843 RID: 2115
		// (get) Token: 0x0600240C RID: 9228 RVA: 0x000FAB71 File Offset: 0x000F8D71
		public Foxtable.WinForm.TreeNode Node
		{
			get
			{
				return this.o.0_O_oO_O0O_.;
			}
		}

		// Token: 0x17000844 RID: 2116
		// (get) Token: 0x0600240D RID: 9229 RVA: 0x000FAB79 File Offset: 0x000F8D79
		public string NewText
		{
			get
			{
				return this.oOOo00.oO_0.;
			}
		}

		// Token: 0x04000EEF RID: 3823
		private Foxtable.WinForm.TreeNode <<EMPTY_NAME>>;

		// Token: 0x04000EF0 RID: 3824
		private string <<EMPTY_NAME>>;
	}
}
