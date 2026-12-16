using System;
using System.ComponentModel;

namespace Foxtable
{
	// Token: 0x02000184 RID: 388
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class Client_ChangeUserPasswordEventArgs
	{
		// Token: 0x0600121C RID: 4636 RVA: 0x0006E9B3 File Offset: 0x0006CBB3
		public Client_ChangeUserPasswordEventArgs(IMClient A_0)
		{
			this.o._OO. = A_0;
		}

		// Token: 0x170003E2 RID: 994
		// (get) Token: 0x0600121D RID: 4637 RVA: 0x0006E9C2 File Offset: 0x0006CBC2
		[EditorBrowsable(EditorBrowsableState.Never)]
		public IMClient Client
		{
			get
			{
				return this.o._OO.;
			}
		}

		// Token: 0x040006F8 RID: 1784
		private IMClient <<EMPTY_NAME>>;
	}
}
