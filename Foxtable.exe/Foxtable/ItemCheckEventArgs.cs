using System;
using System.ComponentModel;
using System.Windows.Forms;
using Foxtable.WinForm;

namespace Foxtable
{
	// Token: 0x020003F1 RID: 1009
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class ItemCheckEventArgs : ControlEventArgs
	{
		// Token: 0x06004186 RID: 16774 RVA: 0x001D8EFF File Offset: 0x001D70FF
		public ItemCheckEventArgs(System.Windows.Forms.Control A_0, Foxtable.WinForm.Form A_1, ItemCheckEventArgs A_2) : base(A_0, A_1)
		{
			this.O0.oO0_. = A_2;
		}

		/// <summary>
		/// 返回项目位置
		/// </summary>
		// Token: 0x17000DC2 RID: 3522
		// (get) Token: 0x06004187 RID: 16775 RVA: 0x001D8F10 File Offset: 0x001D7110
		public int Index
		{
			get
			{
				return this.O0.oO0_..Index;
			}
		}

		/// <summary>
		/// 返回或设置项目新的选中状态
		/// </summary>
		// Token: 0x17000DC3 RID: 3523
		// (get) Token: 0x06004188 RID: 16776 RVA: 0x001D8F1D File Offset: 0x001D711D
		// (set) Token: 0x06004189 RID: 16777 RVA: 0x001D8F2D File Offset: 0x001D712D
		public bool Checked
		{
			get
			{
				return this.O0.oO0_..NewValue == CheckState.Checked;
			}
			set
			{
				if (value)
				{
					this.O0.oO0_..NewValue = CheckState.Checked;
					return;
				}
				this.O0.oO0_..NewValue = CheckState.Unchecked;
			}
		}

		// Token: 0x04001A6C RID: 6764
		private ItemCheckEventArgs <<EMPTY_NAME>>;
	}
}
