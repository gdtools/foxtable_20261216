using System;
using System.ComponentModel;
using Foxtable.RibbonMenu;

namespace Foxtable
{
	// Token: 0x020004B1 RID: 1201
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class RibbonSplitButtonEventArgs
	{
		// Token: 0x06005051 RID: 20561 RVA: 0x0023995A File Offset: 0x00237B5A
		public RibbonSplitButtonEventArgs(SplitButton A_0)
		{
			this.O0O.O__00__Oo0. = A_0;
		}

		/// <summary>
		/// 返回触发事件的组合按钮
		/// </summary>
		// Token: 0x170011A3 RID: 4515
		// (get) Token: 0x06005052 RID: 20562 RVA: 0x00239969 File Offset: 0x00237B69
		public SplitButton SplitButton
		{
			get
			{
				return this.O0O.O__00__Oo0.;
			}
		}

		// Token: 0x04002109 RID: 8457
		private SplitButton <<EMPTY_NAME>>;
	}
}
