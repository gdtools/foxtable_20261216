using System;
using System.ComponentModel;
using System.Windows.Forms;
using Foxtable.WinForm;

namespace Foxtable
{
	// Token: 0x020003E1 RID: 993
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class ItemCheckEventArgs : ControlEventArgs
	{
		// Token: 0x06003F19 RID: 16153 RVA: 0x001B3973 File Offset: 0x001B1B73
		public ItemCheckEventArgs(System.Windows.Forms.Control A_0, Foxtable.WinForm.Form A_1, ItemCheckEventArgs A_2) : base(A_0, A_1)
		{
			this.O0.oO0_. = A_2;
		}

		// Token: 0x17000DBD RID: 3517
		// (get) Token: 0x06003F1A RID: 16154 RVA: 0x001B3984 File Offset: 0x001B1B84
		public int Index
		{
			get
			{
				return this.O0.oO0_..Index;
			}
		}

		// Token: 0x17000DBE RID: 3518
		// (get) Token: 0x06003F1B RID: 16155 RVA: 0x001B3991 File Offset: 0x001B1B91
		// (set) Token: 0x06003F1C RID: 16156 RVA: 0x001B39A1 File Offset: 0x001B1BA1
		public bool Checked
		{
			get
			{
				return this.O0.oO0_..NewValue == CheckState.Checked;
			}
			set
			{
				if (value)
				{
					this.O0.oO0_..NewValue = CheckState.Checked;
					return;
				}
				this.O0.oO0_..NewValue = CheckState.Unchecked;
			}
		}

		// Token: 0x0400199C RID: 6556
		private ItemCheckEventArgs <<EMPTY_NAME>>;
	}
}
