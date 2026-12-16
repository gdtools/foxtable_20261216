using System;
using System.ComponentModel;
using Foxtable.RibbonMenu;

namespace Foxtable
{
	// Token: 0x020004B5 RID: 1205
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class RibbonDatePickerEventArgs
	{
		// Token: 0x0600505A RID: 20570 RVA: 0x002399BE File Offset: 0x00237BBE
		public RibbonDatePickerEventArgs(DatePicker A_0)
		{
			this.o0.oo0o. = A_0;
		}

		/// <summary>
		/// 返回触发事件的日期输入框
		/// </summary>
		// Token: 0x170011A8 RID: 4520
		// (get) Token: 0x0600505B RID: 20571 RVA: 0x002399CD File Offset: 0x00237BCD
		public DatePicker DatePicker
		{
			get
			{
				return this.o0.oo0o.;
			}
		}

		// Token: 0x0400210D RID: 8461
		private DatePicker <<EMPTY_NAME>>;
	}
}
