using System;
using System.ComponentModel;
using Foxtable.RibbonMenu;

namespace Foxtable
{
	// Token: 0x020004A4 RID: 1188
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class RibbonNumericBoxEventArgs
	{
		// Token: 0x06004DA3 RID: 19875 RVA: 0x002029FD File Offset: 0x00200BFD
		public RibbonNumericBoxEventArgs(NumericBox A_0)
		{
			this.o._OO0. = A_0;
		}

		// Token: 0x170011A4 RID: 4516
		// (get) Token: 0x06004DA4 RID: 19876 RVA: 0x00202A0C File Offset: 0x00200C0C
		public NumericBox NumericBox
		{
			get
			{
				return this.o._OO0.;
			}
		}

		// Token: 0x0400201E RID: 8222
		private NumericBox <<EMPTY_NAME>>;
	}
}
