using System;
using System.ComponentModel;
using Foxtable.RibbonMenu;

namespace Foxtable
{
	// Token: 0x020004AC RID: 1196
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class RibbonToggleGroupEventArgs
	{
		// Token: 0x06004DB3 RID: 19891 RVA: 0x00202AB5 File Offset: 0x00200CB5
		public RibbonToggleGroupEventArgs(ToggleGroup A_0)
		{
			this.o0oo0.0Oo__0_. = A_0;
		}

		// Token: 0x170011AC RID: 4524
		// (get) Token: 0x06004DB4 RID: 19892 RVA: 0x00202AC4 File Offset: 0x00200CC4
		public ToggleGroup ToggleGroup
		{
			get
			{
				return this.o0oo0.0Oo__0_.;
			}
		}

		// Token: 0x04002026 RID: 8230
		private ToggleGroup <<EMPTY_NAME>>;
	}
}
