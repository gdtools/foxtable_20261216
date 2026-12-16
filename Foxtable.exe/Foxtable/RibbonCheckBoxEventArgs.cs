using System;
using System.ComponentModel;
using Foxtable.RibbonMenu;

namespace Foxtable
{
	// Token: 0x020004B2 RID: 1202
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class RibbonCheckBoxEventArgs
	{
		// Token: 0x06005053 RID: 20563 RVA: 0x00239971 File Offset: 0x00237B71
		public RibbonCheckBoxEventArgs(CheckBox A_0)
		{
			this.O_0O_oOOo.0_o. = A_0;
		}

		/// <summary>
		/// 返回触发事件的检查框
		/// </summary>
		// Token: 0x170011A4 RID: 4516
		// (get) Token: 0x06005054 RID: 20564 RVA: 0x00239980 File Offset: 0x00237B80
		public CheckBox CheckBox
		{
			get
			{
				return this.O_0O_oOOo.0_o.;
			}
		}

		// Token: 0x0400210A RID: 8458
		private CheckBox <<EMPTY_NAME>>;
	}
}
