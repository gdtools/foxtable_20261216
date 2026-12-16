using System;
using System.ComponentModel;
using Foxtable.WinForm;

namespace Foxtable
{
	// Token: 0x0200024A RID: 586
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class SortEventArgs
	{
		// Token: 0x06001B2F RID: 6959 RVA: 0x000ACE16 File Offset: 0x000AB016
		public SortEventArgs(Table A_0, string A_1)
		{
			this.OO.__o_O_o0. = A_0;
			this.OO.__o_O_o0. = A_1;
		}

		// Token: 0x17000639 RID: 1593
		// (get) Token: 0x06001B30 RID: 6960 RVA: 0x000ACE2C File Offset: 0x000AB02C
		public Table Table
		{
			get
			{
				return this.OO.__o_O_o0.;
			}
		}

		// Token: 0x1700063A RID: 1594
		// (get) Token: 0x06001B31 RID: 6961 RVA: 0x000ACE34 File Offset: 0x000AB034
		// (set) Token: 0x06001B32 RID: 6962 RVA: 0x000ACE3C File Offset: 0x000AB03C
		public string Sort
		{
			get
			{
				return this.OO.__o_O_o0.;
			}
			set
			{
				this.OO.__o_O_o0. = value;
			}
		}

		// Token: 0x1700063B RID: 1595
		// (get) Token: 0x06001B33 RID: 6963 RVA: 0x000ACE45 File Offset: 0x000AB045
		// (set) Token: 0x06001B34 RID: 6964 RVA: 0x000ACE4D File Offset: 0x000AB04D
		public bool Cancel
		{
			get
			{
				return this.OO.__o_O_o0.;
			}
			set
			{
				this.OO.__o_O_o0. = value;
			}
		}

		// Token: 0x1700063C RID: 1596
		// (get) Token: 0x06001B35 RID: 6965 RVA: 0x000ACE56 File Offset: 0x000AB056
		public Form Form
		{
			get
			{
				return this.Table.Form;
			}
		}

		// Token: 0x04000B87 RID: 2951
		private Table <<EMPTY_NAME>>;

		// Token: 0x04000B88 RID: 2952
		private string <<EMPTY_NAME>>;

		// Token: 0x04000B89 RID: 2953
		private bool <<EMPTY_NAME>>;
	}
}
