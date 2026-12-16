using System;
using System.ComponentModel;
using System.Windows.Forms;
using Foxtable.WinForm;

namespace Foxtable
{
	// Token: 0x020003EF RID: 1007
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class ControlKeyPressEventArgs : ControlEventArgs
	{
		// Token: 0x0600417E RID: 16766 RVA: 0x001D8EA3 File Offset: 0x001D70A3
		public ControlKeyPressEventArgs(System.Windows.Forms.Control A_0, Foxtable.WinForm.Form A_1, string A_2) : base(A_0, A_1)
		{
			this.oOo.oo. = A_2;
		}

		/// <summary>
		/// 返回所按下的字符
		/// </summary>
		// Token: 0x17000DBE RID: 3518
		// (get) Token: 0x0600417F RID: 16767 RVA: 0x001D8EB4 File Offset: 0x001D70B4
		// (set) Token: 0x06004180 RID: 16768 RVA: 0x001D8EBC File Offset: 0x001D70BC
		public string KeyChar
		{
			get
			{
				return this.oOo.oo.;
			}
			set
			{
				this.oOo.oo. = value;
			}
		}

		// Token: 0x04001A69 RID: 6761
		private string <<EMPTY_NAME>>;
	}
}
