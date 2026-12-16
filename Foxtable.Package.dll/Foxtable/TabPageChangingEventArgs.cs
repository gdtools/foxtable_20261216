using System;
using System.ComponentModel;
using System.Windows.Forms;
using C1.Win.C1Command;
using Foxtable.WinForm;

namespace Foxtable
{
	// Token: 0x020002A9 RID: 681
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class TabPageChangingEventArgs : ControlEventArgs
	{
		// Token: 0x06002405 RID: 9221 RVA: 0x000FAAFC File Offset: 0x000F8CFC
		public TabPageChangingEventArgs(System.Windows.Forms.Control A_0, Foxtable.WinForm.Form A_1, SelectedIndexChangingEventArgs A_2) : base(A_0, A_1)
		{
			this.O.0Oo__. = A_2;
		}

		// Token: 0x17000840 RID: 2112
		// (get) Token: 0x06002406 RID: 9222 RVA: 0x000FAB0D File Offset: 0x000F8D0D
		public int NewIndex
		{
			get
			{
				return this.O.0Oo__..NewIndex;
			}
		}

		// Token: 0x17000841 RID: 2113
		// (get) Token: 0x06002407 RID: 9223 RVA: 0x000FAB1A File Offset: 0x000F8D1A
		// (set) Token: 0x06002408 RID: 9224 RVA: 0x000FAB27 File Offset: 0x000F8D27
		public new bool Cancel
		{
			get
			{
				return this.O.0Oo__..Cancel;
			}
			set
			{
				this.O.0Oo__..Cancel = value;
			}
		}

		// Token: 0x04000EED RID: 3821
		private SelectedIndexChangingEventArgs <<EMPTY_NAME>>;
	}
}
