using System;
using System.ComponentModel;

namespace Foxtable
{
	// Token: 0x020001B7 RID: 439
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class Server_UserLogoutEventArgs
	{
		// Token: 0x06001492 RID: 5266 RVA: 0x000813A7 File Offset: 0x0007F5A7
		public Server_UserLogoutEventArgs(string A_0, IMServer A_1, int A_2)
		{
			this.OO_o.__O. = A_0;
			this.O0O0o_.0__Oo_. = A_1;
			this.O0O0o_.0__Oo_. = A_2;
		}

		// Token: 0x1700045C RID: 1116
		// (get) Token: 0x06001493 RID: 5267 RVA: 0x000813C4 File Offset: 0x0007F5C4
		public string UserName
		{
			get
			{
				return this.OO_o.__O.;
			}
		}

		// Token: 0x1700045D RID: 1117
		// (get) Token: 0x06001494 RID: 5268 RVA: 0x000813CC File Offset: 0x0007F5CC
		[EditorBrowsable(EditorBrowsableState.Never)]
		public IMServer Server
		{
			get
			{
				return this.O0O0o_.0__Oo_.;
			}
		}

		// Token: 0x1700045E RID: 1118
		// (get) Token: 0x06001495 RID: 5269 RVA: 0x000813D4 File Offset: 0x0007F5D4
		public int Mode
		{
			get
			{
				return this.O0O0o_.0__Oo_.;
			}
		}

		// Token: 0x04000806 RID: 2054
		private string <<EMPTY_NAME>>;

		// Token: 0x04000807 RID: 2055
		private IMServer <<EMPTY_NAME>>;

		// Token: 0x04000808 RID: 2056
		private int <<EMPTY_NAME>>;
	}
}
