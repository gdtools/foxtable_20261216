using System;
using System.ComponentModel;
using Foxtable.RibbonMenu;

namespace Foxtable
{
	// Token: 0x020004A3 RID: 1187
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class RibbonDatePickerEventArgs
	{
		// Token: 0x06004DA1 RID: 19873 RVA: 0x002029E6 File Offset: 0x00200BE6
		public RibbonDatePickerEventArgs(DatePicker A_0)
		{
			this.o0.oo0o. = A_0;
		}

		// Token: 0x170011A3 RID: 4515
		// (get) Token: 0x06004DA2 RID: 19874 RVA: 0x002029F5 File Offset: 0x00200BF5
		public DatePicker DatePicker
		{
			get
			{
				return this.o0.oo0o.;
			}
		}

		// Token: 0x0400201D RID: 8221
		private DatePicker <<EMPTY_NAME>>;
	}
}
