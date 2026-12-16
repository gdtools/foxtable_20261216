using System;
using System.ComponentModel;

namespace Foxtable
{
	// Token: 0x020001BE RID: 446
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class Client_BuddyLogoutEventArgs
	{
		// Token: 0x060015B9 RID: 5561 RVA: 0x000993A4 File Offset: 0x000975A4
		internal Client_BuddyLogoutEventArgs(string A_0, IMClient A_1, int A_2)
		{
			this.o._OO. = A_0;
			this.o._OO. = A_2;
			this.o._OO. = A_1;
		}

		/// <summary>
		/// 下线好友名称
		/// </summary>
		// Token: 0x17000448 RID: 1096
		// (get) Token: 0x060015BA RID: 5562 RVA: 0x000993C1 File Offset: 0x000975C1
		public string BuddyName
		{
			get
			{
				return this.o._OO.;
			}
		}

		// Token: 0x17000449 RID: 1097
		// (get) Token: 0x060015BB RID: 5563 RVA: 0x000993C9 File Offset: 0x000975C9
		[EditorBrowsable(EditorBrowsableState.Never)]
		public IMClient Client
		{
			get
			{
				return this.o._OO.;
			}
		}

		/// <summary>
		/// 整数型，返回好友下线原因
		/// </summary>
		// Token: 0x1700044A RID: 1098
		// (get) Token: 0x060015BC RID: 5564 RVA: 0x000993D1 File Offset: 0x000975D1
		public int Mode
		{
			get
			{
				return this.o._OO.;
			}
		}

		// Token: 0x0400087A RID: 2170
		private string <<EMPTY_NAME>>;

		// Token: 0x0400087B RID: 2171
		private IMClient <<EMPTY_NAME>>;

		// Token: 0x0400087C RID: 2172
		private int <<EMPTY_NAME>>;
	}
}
