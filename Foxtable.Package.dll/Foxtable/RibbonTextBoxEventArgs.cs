using System;
using System.ComponentModel;
using Foxtable.RibbonMenu;

namespace Foxtable
{
	// Token: 0x020004A2 RID: 1186
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class RibbonTextBoxEventArgs
	{
		// Token: 0x06004D9E RID: 19870 RVA: 0x002029C7 File Offset: 0x00200BC7
		public RibbonTextBoxEventArgs(TextBox A_0)
		{
			this.OoO0OoO.OO. = A_0;
		}

		// Token: 0x170011A1 RID: 4513
		// (get) Token: 0x06004D9F RID: 19871 RVA: 0x002029D6 File Offset: 0x00200BD6
		public TextBox TextBox
		{
			get
			{
				return this.OoO0OoO.OO.;
			}
		}

		// Token: 0x170011A2 RID: 4514
		// (get) Token: 0x06004DA0 RID: 19872 RVA: 0x002029DE File Offset: 0x00200BDE
		[EditorBrowsable(EditorBrowsableState.Never)]
		public TextBox EditBox
		{
			get
			{
				return this.TextBox;
			}
		}

		// Token: 0x0400201C RID: 8220
		private TextBox <<EMPTY_NAME>>;
	}
}
