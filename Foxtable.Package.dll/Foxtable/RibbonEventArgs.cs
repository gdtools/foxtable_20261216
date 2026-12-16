using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace Foxtable
{
	// Token: 0x0200049B RID: 1179
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class RibbonEventArgs
	{
		// Token: 0x06004D8F RID: 19855 RVA: 0x00202912 File Offset: 0x00200B12
		public RibbonEventArgs(object A_0)
		{
			this.Oo_0.0oO. = RuntimeHelpers.GetObjectValue(A_0);
		}

		// Token: 0x17001199 RID: 4505
		// (get) Token: 0x06004D90 RID: 19856 RVA: 0x00202926 File Offset: 0x00200B26
		public object Sender
		{
			get
			{
				return this.Oo_0.0oO.;
			}
		}

		// Token: 0x04002014 RID: 8212
		private object <<EMPTY_NAME>>;
	}
}
