using System;
using System.ComponentModel;

namespace Foxtable
{
	// Token: 0x020001C1 RID: 449
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class Server_UserEventArgs
	{
		// Token: 0x060015CB RID: 5579 RVA: 0x000994D3 File Offset: 0x000976D3
		public Server_UserEventArgs(string A_0, IMServer A_1)
		{
			this.O.OOOo00__oO_. = A_0;
			this.O.OOOo00__oO_. = A_1;
		}

		/// <summary>
		/// 用户名
		/// </summary>
		// Token: 0x17000451 RID: 1105
		// (get) Token: 0x060015CC RID: 5580 RVA: 0x000994E9 File Offset: 0x000976E9
		public string UserName
		{
			get
			{
				return this.O.OOOo00__oO_.;
			}
		}

		// Token: 0x17000452 RID: 1106
		// (get) Token: 0x060015CD RID: 5581 RVA: 0x000994F1 File Offset: 0x000976F1
		[EditorBrowsable(EditorBrowsableState.Never)]
		public IMServer Server
		{
			get
			{
				return this.O.OOOo00__oO_.;
			}
		}

		// Token: 0x04000884 RID: 2180
		private string <<EMPTY_NAME>>;

		// Token: 0x04000885 RID: 2181
		private IMServer <<EMPTY_NAME>>;
	}
}
