using System;
using System.ComponentModel;
using Foxtable.RibbonMenu;

namespace Foxtable
{
	// Token: 0x020004AE RID: 1198
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class RibbonButtonEventArgs
	{
		// Token: 0x0600504A RID: 20554 RVA: 0x00239906 File Offset: 0x00237B06
		public RibbonButtonEventArgs(Button A_0)
		{
			this.O_0O_oOOo.0_o. = A_0;
		}

		/// <summary>
		/// 触发事件的按钮
		/// </summary>
		// Token: 0x1700119F RID: 4511
		// (get) Token: 0x0600504B RID: 20555 RVA: 0x00239915 File Offset: 0x00237B15
		public Button Button
		{
			get
			{
				return this.O_0O_oOOo.0_o.;
			}
		}

		// Token: 0x04002105 RID: 8453
		private Button <<EMPTY_NAME>>;
	}
}
