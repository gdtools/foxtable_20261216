using System;
using System.ComponentModel;

namespace Foxtable
{
	// Token: 0x020001BB RID: 443
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class Client_LogoutEventArgs
	{
		// Token: 0x060015AD RID: 5549 RVA: 0x00099307 File Offset: 0x00097507
		public Client_LogoutEventArgs(IMClient A_0, int A_1)
		{
			this.o._OO. = A_1;
			this.o._OO. = A_0;
		}

		// Token: 0x17000440 RID: 1088
		// (get) Token: 0x060015AE RID: 5550 RVA: 0x0009931D File Offset: 0x0009751D
		[EditorBrowsable(EditorBrowsableState.Never)]
		public IMClient Client
		{
			get
			{
				return this.o._OO.;
			}
		}

		/// <summary>
		/// 整数型，返回连接中断的原因
		/// </summary>
		// Token: 0x17000441 RID: 1089
		// (get) Token: 0x060015AF RID: 5551 RVA: 0x00099325 File Offset: 0x00097525
		public int Mode
		{
			get
			{
				return this.o._OO.;
			}
		}

		// Token: 0x04000872 RID: 2162
		private IMClient <<EMPTY_NAME>>;

		// Token: 0x04000873 RID: 2163
		private int <<EMPTY_NAME>>;
	}
}
