using System;
using System.ComponentModel;

namespace Foxtable
{
	// Token: 0x020001AF RID: 431
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class Client_BuddyLoginEventArgs
	{
		// Token: 0x06001461 RID: 5217 RVA: 0x00080F05 File Offset: 0x0007F105
		internal Client_BuddyLoginEventArgs(string A_0, IMClient A_1)
		{
			this.o._OO. = A_0;
			this.o._OO. = A_1;
		}

		// Token: 0x17000441 RID: 1089
		// (get) Token: 0x06001462 RID: 5218 RVA: 0x00080F1B File Offset: 0x0007F11B
		public string BuddyName
		{
			get
			{
				return this.o._OO.;
			}
		}

		// Token: 0x17000442 RID: 1090
		// (get) Token: 0x06001463 RID: 5219 RVA: 0x00080F23 File Offset: 0x0007F123
		[EditorBrowsable(EditorBrowsableState.Never)]
		public IMClient Client
		{
			get
			{
				return this.o._OO.;
			}
		}

		// Token: 0x040007E7 RID: 2023
		private string <<EMPTY_NAME>>;

		// Token: 0x040007E8 RID: 2024
		private IMClient <<EMPTY_NAME>>;
	}
}
