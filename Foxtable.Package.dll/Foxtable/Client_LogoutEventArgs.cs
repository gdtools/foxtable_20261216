using System;
using System.ComponentModel;

namespace Foxtable
{
	// Token: 0x020001AE RID: 430
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class Client_LogoutEventArgs
	{
		// Token: 0x0600145E RID: 5214 RVA: 0x00080EDF File Offset: 0x0007F0DF
		public Client_LogoutEventArgs(IMClient A_0, int A_1)
		{
			this.o._OO. = A_1;
			this.o._OO. = A_0;
		}

		// Token: 0x1700043F RID: 1087
		// (get) Token: 0x0600145F RID: 5215 RVA: 0x00080EF5 File Offset: 0x0007F0F5
		[EditorBrowsable(EditorBrowsableState.Never)]
		public IMClient Client
		{
			get
			{
				return this.o._OO.;
			}
		}

		// Token: 0x17000440 RID: 1088
		// (get) Token: 0x06001460 RID: 5216 RVA: 0x00080EFD File Offset: 0x0007F0FD
		public int Mode
		{
			get
			{
				return this.o._OO.;
			}
		}

		// Token: 0x040007E5 RID: 2021
		private IMClient <<EMPTY_NAME>>;

		// Token: 0x040007E6 RID: 2022
		private int <<EMPTY_NAME>>;
	}
}
