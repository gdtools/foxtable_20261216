using System;
using System.ComponentModel;
using Foxtable.RibbonMenu;

namespace Foxtable
{
	// Token: 0x020004B6 RID: 1206
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class RibbonNumericBoxEventArgs
	{
		// Token: 0x0600505C RID: 20572 RVA: 0x002399D5 File Offset: 0x00237BD5
		public RibbonNumericBoxEventArgs(NumericBox A_0)
		{
			this.o._OO0. = A_0;
		}

		/// <summary>
		/// 返回触发事件的数值输入框
		/// </summary>
		// Token: 0x170011A9 RID: 4521
		// (get) Token: 0x0600505D RID: 20573 RVA: 0x002399E4 File Offset: 0x00237BE4
		public NumericBox NumericBox
		{
			get
			{
				return this.o._OO0.;
			}
		}

		// Token: 0x0400210E RID: 8462
		private NumericBox <<EMPTY_NAME>>;
	}
}
