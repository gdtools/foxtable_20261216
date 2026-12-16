using System;
using System.ComponentModel;
using Foxtable.RibbonMenu;

namespace Foxtable
{
	// Token: 0x020004BB RID: 1211
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class RibbonColorPickerEventArgs
	{
		// Token: 0x06005066 RID: 20582 RVA: 0x00239A48 File Offset: 0x00237C48
		public RibbonColorPickerEventArgs(ColorPicker A_0)
		{
			this.O_0O_oOOo.0_o. = A_0;
		}

		/// <summary>
		/// 返回触发事件的颜色选择框
		/// </summary>
		// Token: 0x170011AE RID: 4526
		// (get) Token: 0x06005067 RID: 20583 RVA: 0x00239A57 File Offset: 0x00237C57
		public ColorPicker ColorPicker
		{
			get
			{
				return this.O_0O_oOOo.0_o.;
			}
		}

		// Token: 0x04002113 RID: 8467
		private ColorPicker <<EMPTY_NAME>>;
	}
}
