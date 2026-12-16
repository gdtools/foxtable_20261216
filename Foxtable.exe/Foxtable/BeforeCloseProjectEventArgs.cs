using System;
using System.ComponentModel;

namespace Foxtable
{
	// Token: 0x0200024D RID: 589
	[EditorBrowsable(EditorBrowsableState.Never)]
	[o_00__("0668")]
	public class BeforeCloseProjectEventArgs
	{
		/// <summary>
		/// 设为True，拒绝关闭项目
		/// </summary>
		// Token: 0x17000617 RID: 1559
		// (get) Token: 0x06001C47 RID: 7239 RVA: 0x000C4F10 File Offset: 0x000C3110
		// (set) Token: 0x06001C48 RID: 7240 RVA: 0x000C4F18 File Offset: 0x000C3118
		public bool Cancel
		{
			get
			{
				return this.oO0_o._O.;
			}
			set
			{
				this.oO0_o._O. = value;
			}
		}

		/// <summary>
		/// 设为True，将不保存项目，直接关闭
		/// </summary>
		// Token: 0x17000618 RID: 1560
		// (get) Token: 0x06001C49 RID: 7241 RVA: 0x000C4F21 File Offset: 0x000C3121
		// (set) Token: 0x06001C4A RID: 7242 RVA: 0x000C4F29 File Offset: 0x000C3129
		public bool SkipSave
		{
			get
			{
				return this.ooo_0_0._oo.;
			}
			set
			{
				this.ooo_0_0._oo. = value;
			}
		}

		// Token: 0x04000BF6 RID: 3062
		private bool <<EMPTY_NAME>>;

		// Token: 0x04000BF7 RID: 3063
		private bool <<EMPTY_NAME>>;
	}
}
