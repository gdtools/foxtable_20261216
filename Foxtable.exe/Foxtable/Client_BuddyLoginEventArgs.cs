using System;
using System.ComponentModel;

namespace Foxtable
{
	// Token: 0x020001BC RID: 444
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class Client_BuddyLoginEventArgs
	{
		// Token: 0x060015B0 RID: 5552 RVA: 0x0009932D File Offset: 0x0009752D
		internal Client_BuddyLoginEventArgs(string A_0, IMClient A_1)
		{
			this.o._OO. = A_0;
			this.o._OO. = A_1;
		}

		/// <summary>
		/// 上线好友名称
		/// </summary>
		// Token: 0x17000442 RID: 1090
		// (get) Token: 0x060015B1 RID: 5553 RVA: 0x00099343 File Offset: 0x00097543
		public string BuddyName
		{
			get
			{
				return this.o._OO.;
			}
		}

		// Token: 0x17000443 RID: 1091
		// (get) Token: 0x060015B2 RID: 5554 RVA: 0x0009934B File Offset: 0x0009754B
		[EditorBrowsable(EditorBrowsableState.Never)]
		public IMClient Client
		{
			get
			{
				return this.o._OO.;
			}
		}

		// Token: 0x04000874 RID: 2164
		private string <<EMPTY_NAME>>;

		// Token: 0x04000875 RID: 2165
		private IMClient <<EMPTY_NAME>>;
	}
}
