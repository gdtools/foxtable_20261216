using System;
using System.ComponentModel;
using System.Windows.Forms;
using Foxtable.WinForm;

namespace Foxtable
{
	// Token: 0x02000306 RID: 774
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class KeyEventArgs : KeyEventArgs
	{
		// Token: 0x060029FA RID: 10746 RVA: 0x0012BBE1 File Offset: 0x00129DE1
		public KeyEventArgs(Table A_0, Keys A_1) : base(A_1)
		{
			this.oO00_O_o_.0. = A_0;
		}

		/// <summary>
		/// 触发事件的Table
		/// </summary>
		// Token: 0x1700092A RID: 2346
		// (get) Token: 0x060029FB RID: 10747 RVA: 0x0012BBF1 File Offset: 0x00129DF1
		public Table Table
		{
			get
			{
				return this.oO00_O_o_.0.;
			}
		}

		/// <summary>
		/// 设置为True,取消本次按键操作
		/// </summary>
		// Token: 0x1700092B RID: 2347
		// (get) Token: 0x060029FC RID: 10748 RVA: 0x0012BBF9 File Offset: 0x00129DF9
		// (set) Token: 0x060029FD RID: 10749 RVA: 0x0012BC01 File Offset: 0x00129E01
		public bool Cancel
		{
			get
			{
				return base.Handled;
			}
			set
			{
				base.Handled = value;
				base.SuppressKeyPress = value;
			}
		}

		/// <summary>
		/// 如果Table位于用户窗口中，可通过此属性获取Form对象
		/// </summary>
		// Token: 0x1700092C RID: 2348
		// (get) Token: 0x060029FE RID: 10750 RVA: 0x0012BC11 File Offset: 0x00129E11
		public Foxtable.WinForm.Form Form
		{
			get
			{
				return this.Table.Form;
			}
		}

		// Token: 0x0400115C RID: 4444
		private Table <<EMPTY_NAME>>;
	}
}
