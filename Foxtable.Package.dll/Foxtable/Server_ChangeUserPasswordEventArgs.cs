using System;
using System.ComponentModel;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x02000187 RID: 391
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class Server_ChangeUserPasswordEventArgs
	{
		// Token: 0x06001222 RID: 4642 RVA: 0x0006EA00 File Offset: 0x0006CC00
		internal Server_ChangeUserPasswordEventArgs(string A_0, IMServer A_1, string A_2, string A_3, O_oO_ A_4)
		{
			this.o0Oo_00.0. = A_0;
			this.o0Oo_00.0. = A_1;
			this.ooooo_.O_O_0. = A_2;
			this.O00._o. = A_3;
			this.o0Oo_00.0. = A_4;
		}

		// Token: 0x170003E5 RID: 997
		// (get) Token: 0x06001223 RID: 4643 RVA: 0x0006EA2D File Offset: 0x0006CC2D
		// (set) Token: 0x06001224 RID: 4644 RVA: 0x0006EA35 File Offset: 0x0006CC35
		public bool AsyncExecute
		{
			get
			{
				return this.o0Oo_00.0.;
			}
			set
			{
				this.o0Oo_00.0. = true;
			}
		}

		// Token: 0x170003E6 RID: 998
		// (get) Token: 0x06001225 RID: 4645 RVA: 0x0006EA3E File Offset: 0x0006CC3E
		public string UserName
		{
			get
			{
				return this.o0Oo_00.0.;
			}
		}

		// Token: 0x170003E7 RID: 999
		// (get) Token: 0x06001226 RID: 4646 RVA: 0x0006EA46 File Offset: 0x0006CC46
		[EditorBrowsable(EditorBrowsableState.Never)]
		public IMServer Server
		{
			get
			{
				return this.o0Oo_00.0.;
			}
		}

		// Token: 0x170003E8 RID: 1000
		// (get) Token: 0x06001227 RID: 4647 RVA: 0x0006EA4E File Offset: 0x0006CC4E
		public string OldPassword
		{
			get
			{
				return this.ooooo_.O_O_0.;
			}
		}

		// Token: 0x170003E9 RID: 1001
		// (get) Token: 0x06001228 RID: 4648 RVA: 0x0006EA56 File Offset: 0x0006CC56
		public string NewPassword
		{
			get
			{
				return this.O00._o.;
			}
		}

		// Token: 0x170003EA RID: 1002
		// (get) Token: 0x06001229 RID: 4649 RVA: 0x0006EA5E File Offset: 0x0006CC5E
		// (set) Token: 0x0600122A RID: 4650 RVA: 0x0006EA66 File Offset: 0x0006CC66
		public string ReturnMessage
		{
			get
			{
				return this.o__oOO_.Oo.;
			}
			set
			{
				this.o__oOO_.Oo. = value;
			}
		}

		// Token: 0x0600122B RID: 4651 RVA: 0x0006EA6F File Offset: 0x0006CC6F
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void <<EMPTY_NAME>>()
		{
			if (Operators.CompareString(this.o__oOO_.Oo., "", true) > 0)
			{
				this.o0Oo_00.0..o0O.ooo0_0.(this.o0Oo_00.0..OoO_oOo.00o00o.(), this.ReturnMessage);
			}
		}

		// Token: 0x170003EB RID: 1003
		// (set) Token: 0x0600122C RID: 4652 RVA: 0x0006EAA4 File Offset: 0x0006CCA4
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool Handled
		{
			set
			{
				if (value)
				{
					O0_0 method = new O0_0(this.O0.__o0.);
					if (OO_00oOO.BaseMainForm != null && OO_00oOO.BaseMainForm.IsHandleCreated)
					{
						OO_00oOO.BaseMainForm.Invoke(method);
					}
				}
			}
		}

		// Token: 0x040006FB RID: 1787
		private string <<EMPTY_NAME>>;

		// Token: 0x040006FC RID: 1788
		private IMServer <<EMPTY_NAME>>;

		// Token: 0x040006FD RID: 1789
		private string <<EMPTY_NAME>>;

		// Token: 0x040006FE RID: 1790
		private string <<EMPTY_NAME>>;

		// Token: 0x040006FF RID: 1791
		private string <<EMPTY_NAME>>;

		// Token: 0x04000700 RID: 1792
		private O_oO_ <<EMPTY_NAME>>;

		// Token: 0x04000701 RID: 1793
		private bool <<EMPTY_NAME>>;
	}
}
