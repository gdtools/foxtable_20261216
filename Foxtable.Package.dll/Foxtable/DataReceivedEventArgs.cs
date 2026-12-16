using System;
using System.ComponentModel;

namespace Foxtable
{
	// Token: 0x020004BC RID: 1212
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class DataReceivedEventArgs
	{
		// Token: 0x06004E87 RID: 20103 RVA: 0x00209365 File Offset: 0x00207565
		public DataReceivedEventArgs(Port A_0)
		{
			this.oo._o. = A_0;
		}

		// Token: 0x170011B4 RID: 4532
		// (get) Token: 0x06004E88 RID: 20104 RVA: 0x00209374 File Offset: 0x00207574
		public Port Port
		{
			get
			{
				return this.oo._o.;
			}
		}

		// Token: 0x04002085 RID: 8325
		private Port <<EMPTY_NAME>>;
	}
}
