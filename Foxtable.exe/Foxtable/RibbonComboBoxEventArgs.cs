using System;
using System.ComponentModel;
using Foxtable.RibbonMenu;

namespace Foxtable
{
	// Token: 0x020004B9 RID: 1209
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class RibbonComboBoxEventArgs
	{
		// Token: 0x06005062 RID: 20578 RVA: 0x00239A1A File Offset: 0x00237C1A
		public RibbonComboBoxEventArgs(ComboBox A_0)
		{
			this.o__0.____. = A_0;
		}

		/// <summary>
		/// 返回触发事件的组合框
		/// </summary>
		// Token: 0x170011AC RID: 4524
		// (get) Token: 0x06005063 RID: 20579 RVA: 0x00239A29 File Offset: 0x00237C29
		public ComboBox ComboBox
		{
			get
			{
				return this.o__0.____.;
			}
		}

		// Token: 0x04002111 RID: 8465
		private ComboBox <<EMPTY_NAME>>;
	}
}
