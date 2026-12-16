using System;
using System.ComponentModel;

namespace Foxtable
{
	// Token: 0x020001B4 RID: 436
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class Server_UserEventArgs
	{
		// Token: 0x0600147C RID: 5244 RVA: 0x000810AB File Offset: 0x0007F2AB
		public Server_UserEventArgs(string A_0, IMServer A_1)
		{
			this.O.OOOo00__oO_. = A_0;
			this.O.OOOo00__oO_. = A_1;
		}

		// Token: 0x17000450 RID: 1104
		// (get) Token: 0x0600147D RID: 5245 RVA: 0x000810C1 File Offset: 0x0007F2C1
		public string UserName
		{
			get
			{
				return this.O.OOOo00__oO_.;
			}
		}

		// Token: 0x17000451 RID: 1105
		// (get) Token: 0x0600147E RID: 5246 RVA: 0x000810C9 File Offset: 0x0007F2C9
		[EditorBrowsable(EditorBrowsableState.Never)]
		public IMServer Server
		{
			get
			{
				return this.O.OOOo00__oO_.;
			}
		}

		// Token: 0x040007F7 RID: 2039
		private string <<EMPTY_NAME>>;

		// Token: 0x040007F8 RID: 2040
		private IMServer <<EMPTY_NAME>>;
	}
}
