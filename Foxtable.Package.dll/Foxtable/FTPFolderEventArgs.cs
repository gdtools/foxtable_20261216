using System;
using System.ComponentModel;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x020000AE RID: 174
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class FTPFolderEventArgs
	{
		// Token: 0x060006FD RID: 1789 RVA: 0x00027048 File Offset: 0x00025248
		public FTPFolderEventArgs(string A_0, string A_1)
		{
			this.oO0_0_._o__. = A_0.TrimEnd(new char[]
			{
				'/'
			});
			if (Operators.CompareString(this.oO0_0_._o__., "", true) == 0)
			{
				this.oO0_0_._o__. = "/";
			}
			this.OooOo__Oo_O_.0. = A_1;
		}

		// Token: 0x170001EB RID: 491
		// (get) Token: 0x060006FE RID: 1790 RVA: 0x00027097 File Offset: 0x00025297
		public string FolderName
		{
			get
			{
				return this.oO0_0_._o__.;
			}
		}

		// Token: 0x170001EC RID: 492
		// (get) Token: 0x060006FF RID: 1791 RVA: 0x0002709F File Offset: 0x0002529F
		public string FTPName
		{
			get
			{
				return this.OooOo__Oo_O_.0.;
			}
		}

		// Token: 0x170001ED RID: 493
		// (get) Token: 0x06000700 RID: 1792 RVA: 0x000270A7 File Offset: 0x000252A7
		// (set) Token: 0x06000701 RID: 1793 RVA: 0x000270AF File Offset: 0x000252AF
		public bool Cancel
		{
			get
			{
				return this.oO0_0_._o__.;
			}
			set
			{
				this.oO0_0_._o__. = value;
			}
		}

		// Token: 0x040001F5 RID: 501
		private string <<EMPTY_NAME>>;

		// Token: 0x040001F6 RID: 502
		private string <<EMPTY_NAME>>;

		// Token: 0x040001F7 RID: 503
		private bool <<EMPTY_NAME>>;
	}
}
