using System;
using System.ComponentModel;
using Foxtable.RibbonMenu;

namespace Foxtable
{
	// Token: 0x020004B4 RID: 1204
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class RibbonTextBoxEventArgs
	{
		// Token: 0x06005057 RID: 20567 RVA: 0x0023999F File Offset: 0x00237B9F
		public RibbonTextBoxEventArgs(TextBox A_0)
		{
			this.OoO0OoO.OO. = A_0;
		}

		/// <summary>
		/// 返回触发事件的文本框
		/// </summary>
		// Token: 0x170011A6 RID: 4518
		// (get) Token: 0x06005058 RID: 20568 RVA: 0x002399AE File Offset: 0x00237BAE
		public TextBox TextBox
		{
			get
			{
				return this.OoO0OoO.OO.;
			}
		}

		// Token: 0x170011A7 RID: 4519
		// (get) Token: 0x06005059 RID: 20569 RVA: 0x002399B6 File Offset: 0x00237BB6
		[EditorBrowsable(EditorBrowsableState.Never)]
		public TextBox EditBox
		{
			get
			{
				return this.TextBox;
			}
		}

		// Token: 0x0400210C RID: 8460
		private TextBox <<EMPTY_NAME>>;
	}
}
