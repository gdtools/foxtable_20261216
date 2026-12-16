using System;
using System.ComponentModel;
using Foxtable.RibbonMenu;

namespace Foxtable
{
	// Token: 0x020004A7 RID: 1191
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class RibbonComboBoxEventArgs
	{
		// Token: 0x06004DA9 RID: 19881 RVA: 0x00202A42 File Offset: 0x00200C42
		public RibbonComboBoxEventArgs(ComboBox A_0)
		{
			this.o__0.____. = A_0;
		}

		// Token: 0x170011A7 RID: 4519
		// (get) Token: 0x06004DAA RID: 19882 RVA: 0x00202A51 File Offset: 0x00200C51
		public ComboBox ComboBox
		{
			get
			{
				return this.o__0.____.;
			}
		}

		// Token: 0x04002021 RID: 8225
		private ComboBox <<EMPTY_NAME>>;
	}
}
