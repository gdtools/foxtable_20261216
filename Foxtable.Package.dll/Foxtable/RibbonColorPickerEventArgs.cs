using System;
using System.ComponentModel;
using Foxtable.RibbonMenu;

namespace Foxtable
{
	// Token: 0x020004A9 RID: 1193
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class RibbonColorPickerEventArgs
	{
		// Token: 0x06004DAD RID: 19885 RVA: 0x00202A70 File Offset: 0x00200C70
		public RibbonColorPickerEventArgs(ColorPicker A_0)
		{
			this.O_0O_oOOo.0_o. = A_0;
		}

		// Token: 0x170011A9 RID: 4521
		// (get) Token: 0x06004DAE RID: 19886 RVA: 0x00202A7F File Offset: 0x00200C7F
		public ColorPicker ColorPicker
		{
			get
			{
				return this.O_0O_oOOo.0_o.;
			}
		}

		// Token: 0x04002023 RID: 8227
		private ColorPicker <<EMPTY_NAME>>;
	}
}
