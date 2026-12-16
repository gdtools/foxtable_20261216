using System;
using System.ComponentModel;

namespace Foxtable
{
	// Token: 0x020002EB RID: 747
	[o_00__("1615")]
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class BeforeOpenProjectEventArgs : CancelEventArgs
	{
		// Token: 0x06002777 RID: 10103 RVA: 0x0010BD06 File Offset: 0x00109F06
		public BeforeOpenProjectEventArgs(string A_0)
		{
			this.oO_O_O.0. = A_0;
		}

		// Token: 0x170008E2 RID: 2274
		// (get) Token: 0x06002778 RID: 10104 RVA: 0x0010BD15 File Offset: 0x00109F15
		public string File
		{
			get
			{
				return this.oO_O_O.0.;
			}
		}

		// Token: 0x170008E3 RID: 2275
		// (set) Token: 0x06002779 RID: 10105 RVA: 0x0010BD1D File Offset: 0x00109F1D
		public bool HideSplashForm
		{
			set
			{
				if (value)
				{
					OO_00oOO.CloseSplashForm();
				}
			}
		}

		// Token: 0x0400105D RID: 4189
		private string <<EMPTY_NAME>>;
	}
}
