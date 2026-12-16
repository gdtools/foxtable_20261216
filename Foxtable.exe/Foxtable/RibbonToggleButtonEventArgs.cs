using System;
using System.ComponentModel;
using Foxtable.RibbonMenu;

namespace Foxtable
{
	// Token: 0x020004B0 RID: 1200
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class RibbonToggleButtonEventArgs
	{
		// Token: 0x0600504F RID: 20559 RVA: 0x00239943 File Offset: 0x00237B43
		public RibbonToggleButtonEventArgs(ToggleButton A_0)
		{
			this.o0oo0.0Oo__0_. = A_0;
		}

		/// <summary>
		/// 返回触发事件的状态按钮
		/// </summary>
		// Token: 0x170011A2 RID: 4514
		// (get) Token: 0x06005050 RID: 20560 RVA: 0x00239952 File Offset: 0x00237B52
		public ToggleButton ToggleButton
		{
			get
			{
				return this.o0oo0.0Oo__0_.;
			}
		}

		// Token: 0x04002108 RID: 8456
		private ToggleButton <<EMPTY_NAME>>;
	}
}
