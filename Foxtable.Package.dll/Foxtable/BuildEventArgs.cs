using System;
using System.ComponentModel;
using Foxtable.XLS;

namespace Foxtable
{
	// Token: 0x020002E6 RID: 742
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class BuildEventArgs
	{
		// Token: 0x06002753 RID: 10067 RVA: 0x0010BAD4 File Offset: 0x00109CD4
		public BuildEventArgs(Book A_0)
		{
			this.o___.0OOO. = A_0;
		}

		// Token: 0x170008CC RID: 2252
		// (get) Token: 0x06002754 RID: 10068 RVA: 0x0010BAE3 File Offset: 0x00109CE3
		public Book Book
		{
			get
			{
				return this.o___.0OOO.;
			}
		}

		// Token: 0x0400104B RID: 4171
		private Book <<EMPTY_NAME>>;
	}
}
