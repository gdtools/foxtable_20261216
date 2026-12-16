using System;
using System.ComponentModel;
using System.Windows.Forms;
using Foxtable.WinForm;

namespace Foxtable
{
	// Token: 0x020003DF RID: 991
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class ControlKeyPressEventArgs : ControlEventArgs
	{
		// Token: 0x06003F11 RID: 16145 RVA: 0x001B3917 File Offset: 0x001B1B17
		public ControlKeyPressEventArgs(System.Windows.Forms.Control A_0, Foxtable.WinForm.Form A_1, string A_2) : base(A_0, A_1)
		{
			this.oOo.oo. = A_2;
		}

		// Token: 0x17000DB9 RID: 3513
		// (get) Token: 0x06003F12 RID: 16146 RVA: 0x001B3928 File Offset: 0x001B1B28
		// (set) Token: 0x06003F13 RID: 16147 RVA: 0x001B3930 File Offset: 0x001B1B30
		public string KeyChar
		{
			get
			{
				return this.oOo.oo.;
			}
			set
			{
				this.oOo.oo. = value;
			}
		}

		// Token: 0x04001999 RID: 6553
		private string <<EMPTY_NAME>>;
	}
}
