using System;
using System.ComponentModel;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x020000B0 RID: 176
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class FTPUploadEventArgs
	{
		// Token: 0x0600070A RID: 1802 RVA: 0x00027120 File Offset: 0x00025320
		public FTPUploadEventArgs(string A_0, string A_1, string A_2)
		{
			this.Oo_O0O0_._. = A_0;
			this.O.0O0O0_OOOo. = A_1.TrimEnd(new char[]
			{
				'/'
			});
			if (Operators.CompareString(this.O.0O0O0_OOOo., "", true) == 0)
			{
				this.O.0O0O0_OOOo. = "/";
			}
			this.oo.o0_o0o. = A_2;
		}

		// Token: 0x170001F4 RID: 500
		// (get) Token: 0x0600070B RID: 1803 RVA: 0x00027176 File Offset: 0x00025376
		public string LocalFile
		{
			get
			{
				return this.Oo_O0O0_._.;
			}
		}

		// Token: 0x170001F5 RID: 501
		// (get) Token: 0x0600070C RID: 1804 RVA: 0x0002717E File Offset: 0x0002537E
		public string CurFolder
		{
			get
			{
				return this.O.0O0O0_OOOo.;
			}
		}

		// Token: 0x170001F6 RID: 502
		// (get) Token: 0x0600070D RID: 1805 RVA: 0x00027186 File Offset: 0x00025386
		public string FTPName
		{
			get
			{
				return this.oo.o0_o0o.;
			}
		}

		// Token: 0x170001F7 RID: 503
		// (get) Token: 0x0600070E RID: 1806 RVA: 0x0002718E File Offset: 0x0002538E
		// (set) Token: 0x0600070F RID: 1807 RVA: 0x00027196 File Offset: 0x00025396
		public bool Cancel
		{
			get
			{
				return this.Oo_O0O0_._.;
			}
			set
			{
				this.Oo_O0O0_._. = true;
			}
		}

		// Token: 0x170001F8 RID: 504
		// (get) Token: 0x06000710 RID: 1808 RVA: 0x0002719F File Offset: 0x0002539F
		// (set) Token: 0x06000711 RID: 1809 RVA: 0x000271A7 File Offset: 0x000253A7
		public bool CancelAll
		{
			get
			{
				return this.O.0O0O0_OOOo.;
			}
			set
			{
				this.O.0O0O0_OOOo. = value;
			}
		}

		// Token: 0x040001FE RID: 510
		private string <<EMPTY_NAME>>;

		// Token: 0x040001FF RID: 511
		private string <<EMPTY_NAME>>;

		// Token: 0x04000200 RID: 512
		private string <<EMPTY_NAME>>;

		// Token: 0x04000201 RID: 513
		private bool <<EMPTY_NAME>>;

		// Token: 0x04000202 RID: 514
		private bool <<EMPTY_NAME>>;
	}
}
