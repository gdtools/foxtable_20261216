using System;
using System.ComponentModel;

namespace Foxtable
{
	// Token: 0x02000192 RID: 402
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class Client_UserEventArgs
	{
		// Token: 0x06001324 RID: 4900 RVA: 0x00083DFE File Offset: 0x00081FFE
		public Client_UserEventArgs(IMClient A_0)
		{
			this.O.Oo_O0O0O_. = A_0;
		}

		// Token: 0x170003E4 RID: 996
		// (get) Token: 0x06001325 RID: 4901 RVA: 0x00083E0D File Offset: 0x0008200D
		[EditorBrowsable(EditorBrowsableState.Never)]
		public IMClient Client
		{
			get
			{
				return this.O.Oo_O0O0O_.;
			}
		}

		// Token: 0x0400076D RID: 1901
		private IMClient <<EMPTY_NAME>>;
	}
}
