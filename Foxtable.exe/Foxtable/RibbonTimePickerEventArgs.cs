using System;
using System.ComponentModel;
using Foxtable.RibbonMenu;

namespace Foxtable
{
	// Token: 0x020004C4 RID: 1220
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class RibbonTimePickerEventArgs
	{
		// Token: 0x06005078 RID: 20600 RVA: 0x00239B17 File Offset: 0x00237D17
		public RibbonTimePickerEventArgs(TimePicker A_0)
		{
			this.OO_00.0Oo_O. = A_0;
		}

		/// <summary>
		/// 返回触发事件的时间输入框
		/// </summary>
		// Token: 0x170011B7 RID: 4535
		// (get) Token: 0x06005079 RID: 20601 RVA: 0x00239B26 File Offset: 0x00237D26
		public TimePicker TimePicker
		{
			get
			{
				return this.OO_00.0Oo_O.;
			}
		}

		// Token: 0x0400211C RID: 8476
		private TimePicker <<EMPTY_NAME>>;
	}
}
