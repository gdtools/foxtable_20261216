using System;
using System.ComponentModel;

namespace Foxtable
{
	// Token: 0x02000240 RID: 576
	[o_00__("0668")]
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class BeforeCloseProjectEventArgs
	{
		// Token: 0x17000616 RID: 1558
		// (get) Token: 0x06001AF8 RID: 6904 RVA: 0x000ACAE8 File Offset: 0x000AACE8
		// (set) Token: 0x06001AF9 RID: 6905 RVA: 0x000ACAF0 File Offset: 0x000AACF0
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

		// Token: 0x17000617 RID: 1559
		// (get) Token: 0x06001AFA RID: 6906 RVA: 0x000ACAF9 File Offset: 0x000AACF9
		// (set) Token: 0x06001AFB RID: 6907 RVA: 0x000ACB01 File Offset: 0x000AAD01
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

		// Token: 0x04000B69 RID: 2921
		private bool <<EMPTY_NAME>>;

		// Token: 0x04000B6A RID: 2922
		private bool <<EMPTY_NAME>>;
	}
}
