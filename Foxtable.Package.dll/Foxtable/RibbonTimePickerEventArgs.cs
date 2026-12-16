using System;
using System.ComponentModel;
using Foxtable.RibbonMenu;

namespace Foxtable
{
	// Token: 0x020004B2 RID: 1202
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class RibbonTimePickerEventArgs
	{
		// Token: 0x06004DBF RID: 19903 RVA: 0x00202B3F File Offset: 0x00200D3F
		public RibbonTimePickerEventArgs(TimePicker A_0)
		{
			this.OO_00.0Oo_O. = A_0;
		}

		// Token: 0x170011B2 RID: 4530
		// (get) Token: 0x06004DC0 RID: 19904 RVA: 0x00202B4E File Offset: 0x00200D4E
		public TimePicker TimePicker
		{
			get
			{
				return this.OO_00.0Oo_O.;
			}
		}

		// Token: 0x0400202C RID: 8236
		private TimePicker <<EMPTY_NAME>>;
	}
}
