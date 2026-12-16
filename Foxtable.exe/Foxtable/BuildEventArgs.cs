using System;
using System.ComponentModel;
using Foxtable.XLS;

namespace Foxtable
{
	// Token: 0x020002F5 RID: 757
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class BuildEventArgs
	{
		// Token: 0x06002972 RID: 10610 RVA: 0x0012AF78 File Offset: 0x00129178
		public BuildEventArgs(Book A_0)
		{
			this.o___.0OOO. = A_0;
		}

		// Token: 0x170008D1 RID: 2257
		// (get) Token: 0x06002973 RID: 10611 RVA: 0x0012AF87 File Offset: 0x00129187
		public Book Book
		{
			get
			{
				return this.o___.0OOO.;
			}
		}

		// Token: 0x0400111B RID: 4379
		private Book <<EMPTY_NAME>>;
	}
}
