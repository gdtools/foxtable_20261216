using System;
using System.ComponentModel;
using Foxtable.WinForm;

namespace Foxtable
{
	// Token: 0x020002B8 RID: 696
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class DropDownClosedEventArgs
	{
		// Token: 0x06002626 RID: 9766 RVA: 0x0011A666 File Offset: 0x00118866
		public DropDownClosedEventArgs(Form A_0, bool A_1)
		{
			this.o0_0OOO.o. = A_0;
			this.o0_0OOO.o. = A_1;
		}

		/// <summary>
		/// 返回触发事件的窗口
		/// </summary>
		// Token: 0x17000843 RID: 2115
		// (get) Token: 0x06002627 RID: 9767 RVA: 0x0011A67C File Offset: 0x0011887C
		public Form Form
		{
			get
			{
				return this.o0_0OOO.o.;
			}
		}

		/// <summary>
		/// 是否在下拉窗口选择了值
		/// </summary>
		// Token: 0x17000844 RID: 2116
		// (get) Token: 0x06002628 RID: 9768 RVA: 0x0011A684 File Offset: 0x00118884
		public bool Selected
		{
			get
			{
				return this.o0_0OOO.o.;
			}
		}

		// Token: 0x04000FD0 RID: 4048
		private Form <<EMPTY_NAME>>;

		// Token: 0x04000FD1 RID: 4049
		private bool <<EMPTY_NAME>>;
	}
}
