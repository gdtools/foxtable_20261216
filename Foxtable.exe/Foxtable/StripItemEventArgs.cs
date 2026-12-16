using System;
using System.ComponentModel;
using System.Windows.Forms;
using Foxtable.WinForm;

namespace Foxtable
{
	// Token: 0x02000182 RID: 386
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class StripItemEventArgs
	{
		// Token: 0x0600126D RID: 4717 RVA: 0x000814CC File Offset: 0x0007F6CC
		public StripItemEventArgs(ToolStrip A_0, ToolStripItem A_1, ToolStripItem A_2, Foxtable.WinForm.Form A_3)
		{
			this.O_o.oO_o_o. = A_0;
			this.O_o.oO_o_o. = A_1;
			this.O_.0o_O0Oo0_oo. = A_2;
			this.O_o.oO_o_o. = A_3;
		}

		/// <summary>
		/// 触发事件的菜单
		/// </summary>
		// Token: 0x170003AE RID: 942
		// (get) Token: 0x0600126E RID: 4718 RVA: 0x000814F1 File Offset: 0x0007F6F1
		public Strip Strip
		{
			get
			{
				return new Strip(this.O_o.oO_o_o., this.O_o.oO_o_o.);
			}
		}

		// Token: 0x170003AF RID: 943
		// (get) Token: 0x0600126F RID: 4719 RVA: 0x00081504 File Offset: 0x0007F704
		[EditorBrowsable(EditorBrowsableState.Never)]
		public StripItem ParentItem
		{
			get
			{
				StripItem result;
				if (this.O_.0o_O0Oo0_oo. == null)
				{
					result = null;
				}
				else
				{
					result = new StripItem(this.O_.0o_O0Oo0_oo., this.O_o.oO_o_o.);
				}
				return result;
			}
		}

		/// <summary>
		/// 触发事件的菜单项目
		/// </summary>
		// Token: 0x170003B0 RID: 944
		// (get) Token: 0x06001270 RID: 4720 RVA: 0x00081530 File Offset: 0x0007F730
		public StripItem StripItem
		{
			get
			{
				return new StripItem(this.O_o.oO_o_o., this.O_o.oO_o_o.);
			}
		}

		/// <summary>
		/// 触发事件的窗口
		/// </summary>
		// Token: 0x170003B1 RID: 945
		// (get) Token: 0x06001271 RID: 4721 RVA: 0x00081543 File Offset: 0x0007F743
		public Foxtable.WinForm.Form Form
		{
			get
			{
				return this.O_o.oO_o_o.;
			}
		}

		// Token: 0x04000706 RID: 1798
		private ToolStrip <<EMPTY_NAME>>;

		// Token: 0x04000707 RID: 1799
		private ToolStripItem <<EMPTY_NAME>>;

		// Token: 0x04000708 RID: 1800
		private ToolStripItem <<EMPTY_NAME>>;

		// Token: 0x04000709 RID: 1801
		private Foxtable.WinForm.Form <<EMPTY_NAME>>;
	}
}
