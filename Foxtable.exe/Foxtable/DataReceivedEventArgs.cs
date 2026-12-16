using System;
using System.ComponentModel;

namespace Foxtable
{
	// Token: 0x020004CF RID: 1231
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class DataReceivedEventArgs
	{
		// Token: 0x06005171 RID: 20849 RVA: 0x00244BED File Offset: 0x00242DED
		public DataReceivedEventArgs(Port A_0)
		{
			this.oo._o. = A_0;
		}

		// Token: 0x170011B9 RID: 4537
		// (get) Token: 0x06005172 RID: 20850 RVA: 0x00244BFC File Offset: 0x00242DFC
		public Port Port
		{
			get
			{
				return this.oo._o.;
			}
		}

		// Token: 0x04002177 RID: 8567
		private Port <<EMPTY_NAME>>;
	}
}
