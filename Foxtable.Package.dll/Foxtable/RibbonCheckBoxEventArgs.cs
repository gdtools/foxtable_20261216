using System;
using System.ComponentModel;
using Foxtable.RibbonMenu;

namespace Foxtable
{
	// Token: 0x020004A0 RID: 1184
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class RibbonCheckBoxEventArgs
	{
		// Token: 0x06004D9A RID: 19866 RVA: 0x00202999 File Offset: 0x00200B99
		public RibbonCheckBoxEventArgs(CheckBox A_0)
		{
			this.O_0O_oOOo.0_o. = A_0;
		}

		// Token: 0x1700119F RID: 4511
		// (get) Token: 0x06004D9B RID: 19867 RVA: 0x002029A8 File Offset: 0x00200BA8
		public CheckBox CheckBox
		{
			get
			{
				return this.O_0O_oOOo.0_o.;
			}
		}

		// Token: 0x0400201A RID: 8218
		private CheckBox <<EMPTY_NAME>>;
	}
}
