using System;
using System.ComponentModel;
using System.Windows.Forms;
using C1.Win.C1Command;
using Foxtable.WinForm;

namespace Foxtable
{
	// Token: 0x020002B9 RID: 697
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class TabPageChangingEventArgs : ControlEventArgs
	{
		// Token: 0x06002629 RID: 9769 RVA: 0x0011A68C File Offset: 0x0011888C
		public TabPageChangingEventArgs(System.Windows.Forms.Control A_0, Foxtable.WinForm.Form A_1, SelectedIndexChangingEventArgs A_2) : base(A_0, A_1)
		{
			this.O.0Oo__. = A_2;
		}

		/// <summary>
		/// 新页面的位置
		/// </summary>
		// Token: 0x17000845 RID: 2117
		// (get) Token: 0x0600262A RID: 9770 RVA: 0x0011A69D File Offset: 0x0011889D
		public int NewIndex
		{
			get
			{
				return this.O.0Oo__..NewIndex;
			}
		}

		/// <summary>
		/// 是否取消本次操作
		/// </summary>
		// Token: 0x17000846 RID: 2118
		// (get) Token: 0x0600262B RID: 9771 RVA: 0x0011A6AA File Offset: 0x001188AA
		// (set) Token: 0x0600262C RID: 9772 RVA: 0x0011A6B7 File Offset: 0x001188B7
		public new bool Cancel
		{
			get
			{
				return this.O.0Oo__..Cancel;
			}
			set
			{
				this.O.0Oo__..Cancel = value;
			}
		}

		// Token: 0x04000FD2 RID: 4050
		private SelectedIndexChangingEventArgs <<EMPTY_NAME>>;
	}
}
