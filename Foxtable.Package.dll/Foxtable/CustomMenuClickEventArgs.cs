using System;
using System.ComponentModel;

namespace Foxtable
{
	// Token: 0x02000186 RID: 390
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class CustomMenuClickEventArgs : OpenQQMenuEventArgs
	{
		// Token: 0x06001220 RID: 4640 RVA: 0x0006E9E1 File Offset: 0x0006CBE1
		public CustomMenuClickEventArgs(string A_0, string A_1, string A_2, int A_3, string A_4, DateTime A_5) : base(A_1, A_2, A_3, A_4, A_5)
		{
			this.O.__O. = A_0;
		}

		// Token: 0x170003E4 RID: 996
		// (get) Token: 0x06001221 RID: 4641 RVA: 0x0006E9F8 File Offset: 0x0006CBF8
		public string MenuText
		{
			get
			{
				return this.O.__O.;
			}
		}

		// Token: 0x040006FA RID: 1786
		private string <<EMPTY_NAME>>;
	}
}
