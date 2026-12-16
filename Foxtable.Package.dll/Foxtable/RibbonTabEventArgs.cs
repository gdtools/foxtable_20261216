using System;
using System.ComponentModel;
using Foxtable.RibbonMenu;

namespace Foxtable
{
	// Token: 0x020004AD RID: 1197
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class RibbonTabEventArgs
	{
		// Token: 0x06004DB5 RID: 19893 RVA: 0x00202ACC File Offset: 0x00200CCC
		public RibbonTabEventArgs(Tab A_0)
		{
			this.Oo.ooo. = A_0;
		}

		// Token: 0x170011AD RID: 4525
		// (get) Token: 0x06004DB6 RID: 19894 RVA: 0x00202ADB File Offset: 0x00200CDB
		public Tab Tab
		{
			get
			{
				return this.Oo.ooo.;
			}
		}

		// Token: 0x04002027 RID: 8231
		private Tab <<EMPTY_NAME>>;
	}
}
