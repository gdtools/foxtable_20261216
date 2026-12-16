using System;
using System.ComponentModel;

namespace Foxtable
{
	// Token: 0x020001B1 RID: 433
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class Client_BuddyLogoutEventArgs
	{
		// Token: 0x0600146A RID: 5226 RVA: 0x00080F7C File Offset: 0x0007F17C
		internal Client_BuddyLogoutEventArgs(string A_0, IMClient A_1, int A_2)
		{
			this.o._OO. = A_0;
			this.o._OO. = A_2;
			this.o._OO. = A_1;
		}

		// Token: 0x17000447 RID: 1095
		// (get) Token: 0x0600146B RID: 5227 RVA: 0x00080F99 File Offset: 0x0007F199
		public string BuddyName
		{
			get
			{
				return this.o._OO.;
			}
		}

		// Token: 0x17000448 RID: 1096
		// (get) Token: 0x0600146C RID: 5228 RVA: 0x00080FA1 File Offset: 0x0007F1A1
		[EditorBrowsable(EditorBrowsableState.Never)]
		public IMClient Client
		{
			get
			{
				return this.o._OO.;
			}
		}

		// Token: 0x17000449 RID: 1097
		// (get) Token: 0x0600146D RID: 5229 RVA: 0x00080FA9 File Offset: 0x0007F1A9
		public int Mode
		{
			get
			{
				return this.o._OO.;
			}
		}

		// Token: 0x040007ED RID: 2029
		private string <<EMPTY_NAME>>;

		// Token: 0x040007EE RID: 2030
		private IMClient <<EMPTY_NAME>>;

		// Token: 0x040007EF RID: 2031
		private int <<EMPTY_NAME>>;
	}
}
