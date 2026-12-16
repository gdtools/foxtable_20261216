using System;
using System.ComponentModel;

namespace Foxtable
{
	// Token: 0x02000191 RID: 401
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class Client_ChangeUserPasswordEventArgs
	{
		// Token: 0x06001322 RID: 4898 RVA: 0x00083DE7 File Offset: 0x00081FE7
		public Client_ChangeUserPasswordEventArgs(IMClient A_0)
		{
			this.o._OO. = A_0;
		}

		// Token: 0x170003E3 RID: 995
		// (get) Token: 0x06001323 RID: 4899 RVA: 0x00083DF6 File Offset: 0x00081FF6
		[EditorBrowsable(EditorBrowsableState.Never)]
		public IMClient Client
		{
			get
			{
				return this.o._OO.;
			}
		}

		// Token: 0x0400076C RID: 1900
		private IMClient <<EMPTY_NAME>>;
	}
}
