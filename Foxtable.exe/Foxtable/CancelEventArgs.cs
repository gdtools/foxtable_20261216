using System;
using System.ComponentModel;

namespace Foxtable
{
	// Token: 0x020002FB RID: 763
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class CancelEventArgs
	{
		/// <summary>
		/// 取消本次操作
		/// </summary>
		// Token: 0x170008E9 RID: 2281
		// (get) Token: 0x0600299A RID: 10650 RVA: 0x0012B1D3 File Offset: 0x001293D3
		// (set) Token: 0x0600299B RID: 10651 RVA: 0x0012B1DB File Offset: 0x001293DB
		public bool Cancel
		{
			get
			{
				return this.O0ooO00o_o.__o.;
			}
			set
			{
				this.O0ooO00o_o.__o. = value;
			}
		}

		// Token: 0x0400112E RID: 4398
		private bool <<EMPTY_NAME>>;
	}
}
