using System;
using System.ComponentModel;
using System.Windows.Forms;
using Foxtable.WinForm;

namespace Foxtable
{
	// Token: 0x020002BC RID: 700
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class UpDownButtonClickEventArgs : ControlEventArgs
	{
		// Token: 0x06002632 RID: 9778 RVA: 0x0011A711 File Offset: 0x00118911
		public UpDownButtonClickEventArgs(System.Windows.Forms.Control A_0, Foxtable.WinForm.Form A_1, int A_2) : base(A_0, A_1)
		{
			this.oOoo0oOOo_._Oo. = A_2;
		}

		/// <summary>
		/// 整数型，1表示按的是向上的微调按钮，-1表示按的是向下的微调按钮
		/// </summary>
		// Token: 0x1700084A RID: 2122
		// (get) Token: 0x06002633 RID: 9779 RVA: 0x0011A722 File Offset: 0x00118922
		public int Direction
		{
			get
			{
				return this.oOoo0oOOo_._Oo.;
			}
		}

		// Token: 0x04000FD6 RID: 4054
		private int <<EMPTY_NAME>>;
	}
}
