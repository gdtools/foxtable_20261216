using System;
using System.ComponentModel;
using System.Windows.Forms;
using Foxtable.WinForm;

namespace Foxtable
{
	// Token: 0x020002A7 RID: 679
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class BeforeGetImageEventArgs
	{
		// Token: 0x060023FD RID: 9213 RVA: 0x000FAA51 File Offset: 0x000F8C51
		public BeforeGetImageEventArgs(System.Windows.Forms.Control A_0, Foxtable.WinForm.Form A_1, string A_2)
		{
			if (A_0 is System.Windows.Forms.PictureBox && A_0.Parent is CustomPictureBox)
			{
				A_0 = A_0.Parent;
			}
			this.OoOOoO0o__.O. = A_0;
			this.OoOOoO0o__.O. = A_2;
			this.OoOOoO0o__.O. = A_1;
		}

		// Token: 0x1700083B RID: 2107
		// (get) Token: 0x060023FE RID: 9214 RVA: 0x000FAA8B File Offset: 0x000F8C8B
		public object Sender
		{
			get
			{
				if (this.OoOOoO0o__.O. == null)
				{
					this.OoOOoO0o__.O. = oooO0.O_0.Oo_00.(this.OoOOoO0o__.O.);
					this.OoOOoO0o__.O..O0_.__0o. = this.Form;
				}
				return this.OoOOoO0o__.O.;
			}
		}

		// Token: 0x1700083C RID: 2108
		// (get) Token: 0x060023FF RID: 9215 RVA: 0x000FAABD File Offset: 0x000F8CBD
		public Foxtable.WinForm.Form Form
		{
			get
			{
				return this.OoOOoO0o__.O.;
			}
		}

		// Token: 0x1700083D RID: 2109
		// (get) Token: 0x06002400 RID: 9216 RVA: 0x000FAAC5 File Offset: 0x000F8CC5
		// (set) Token: 0x06002401 RID: 9217 RVA: 0x000FAACD File Offset: 0x000F8CCD
		public string File
		{
			get
			{
				return this.OoOOoO0o__.O.;
			}
			set
			{
				this.OoOOoO0o__.O. = value;
			}
		}

		// Token: 0x04000EE7 RID: 3815
		private System.Windows.Forms.Control <<EMPTY_NAME>>;

		// Token: 0x04000EE8 RID: 3816
		private string <<EMPTY_NAME>>;

		// Token: 0x04000EE9 RID: 3817
		private Foxtable.WinForm.Form <<EMPTY_NAME>>;

		// Token: 0x04000EEA RID: 3818
		private Foxtable.WinForm.Control <<EMPTY_NAME>>;
	}
}
