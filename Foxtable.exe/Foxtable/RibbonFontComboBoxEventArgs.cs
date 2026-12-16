using System;
using System.ComponentModel;
using Foxtable.RibbonMenu;

namespace Foxtable
{
	// Token: 0x020004BA RID: 1210
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class RibbonFontComboBoxEventArgs
	{
		// Token: 0x06005064 RID: 20580 RVA: 0x00239A31 File Offset: 0x00237C31
		public RibbonFontComboBoxEventArgs(FontComboBox A_0)
		{
			this.Oo_0.0oO. = A_0;
		}

		/// <summary>
		/// 返回触发事件的字体选择框
		/// </summary>
		// Token: 0x170011AD RID: 4525
		// (get) Token: 0x06005065 RID: 20581 RVA: 0x00239A40 File Offset: 0x00237C40
		public FontComboBox FontComboBox
		{
			get
			{
				return this.Oo_0.0oO.;
			}
		}

		// Token: 0x04002112 RID: 8466
		private FontComboBox <<EMPTY_NAME>>;
	}
}
