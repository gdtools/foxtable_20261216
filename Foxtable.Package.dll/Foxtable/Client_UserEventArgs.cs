using System;
using System.ComponentModel;

namespace Foxtable
{
	// Token: 0x02000185 RID: 389
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class Client_UserEventArgs
	{
		// Token: 0x0600121E RID: 4638 RVA: 0x0006E9CA File Offset: 0x0006CBCA
		public Client_UserEventArgs(IMClient A_0)
		{
			this.O.Oo_O0O0O_. = A_0;
		}

		// Token: 0x170003E3 RID: 995
		// (get) Token: 0x0600121F RID: 4639 RVA: 0x0006E9D9 File Offset: 0x0006CBD9
		[EditorBrowsable(EditorBrowsableState.Never)]
		public IMClient Client
		{
			get
			{
				return this.O.Oo_O0O0O_.;
			}
		}

		// Token: 0x040006F9 RID: 1785
		private IMClient <<EMPTY_NAME>>;
	}
}
