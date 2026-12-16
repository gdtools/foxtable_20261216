using System;
using System.ComponentModel;

namespace Foxtable
{
	// Token: 0x020001C4 RID: 452
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class Server_UserLogoutEventArgs
	{
		// Token: 0x060015E1 RID: 5601 RVA: 0x000997CF File Offset: 0x000979CF
		public Server_UserLogoutEventArgs(string A_0, IMServer A_1, int A_2)
		{
			this.OO_o.__O. = A_0;
			this.O0O0o_.0__Oo_. = A_1;
			this.O0O0o_.0__Oo_. = A_2;
		}

		/// <summary>
		/// 返回退出登录用户名
		/// </summary>
		// Token: 0x1700045D RID: 1117
		// (get) Token: 0x060015E2 RID: 5602 RVA: 0x000997EC File Offset: 0x000979EC
		public string UserName
		{
			get
			{
				return this.OO_o.__O.;
			}
		}

		// Token: 0x1700045E RID: 1118
		// (get) Token: 0x060015E3 RID: 5603 RVA: 0x000997F4 File Offset: 0x000979F4
		[EditorBrowsable(EditorBrowsableState.Never)]
		public IMServer Server
		{
			get
			{
				return this.O0O0o_.0__Oo_.;
			}
		}

		/// <summary>
		/// 整数型，返回用户退出登录的原因
		/// </summary>
		// Token: 0x1700045F RID: 1119
		// (get) Token: 0x060015E4 RID: 5604 RVA: 0x000997FC File Offset: 0x000979FC
		public int Mode
		{
			get
			{
				return this.O0O0o_.0__Oo_.;
			}
		}

		// Token: 0x04000893 RID: 2195
		private string <<EMPTY_NAME>>;

		// Token: 0x04000894 RID: 2196
		private IMServer <<EMPTY_NAME>>;

		// Token: 0x04000895 RID: 2197
		private int <<EMPTY_NAME>>;
	}
}
