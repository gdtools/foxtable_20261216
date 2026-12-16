using System;
using System.ComponentModel;
using Foxtable.WinForm;

namespace Foxtable
{
	// Token: 0x02000243 RID: 579
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class FilterEventArgs
	{
		// Token: 0x06001B09 RID: 6921 RVA: 0x000ACBEB File Offset: 0x000AADEB
		public FilterEventArgs(Table A_0, string A_1)
		{
			this.Oo_0_o__.o_oo_. = A_0;
			this.Oo_0_o__.o_oo_. = A_1;
		}

		// Token: 0x17000620 RID: 1568
		// (get) Token: 0x06001B0A RID: 6922 RVA: 0x000ACC01 File Offset: 0x000AAE01
		public Table Table
		{
			get
			{
				return this.Oo_0_o__.o_oo_.;
			}
		}

		// Token: 0x17000621 RID: 1569
		// (get) Token: 0x06001B0B RID: 6923 RVA: 0x000ACC09 File Offset: 0x000AAE09
		// (set) Token: 0x06001B0C RID: 6924 RVA: 0x000ACC11 File Offset: 0x000AAE11
		public string Filter
		{
			get
			{
				return this.Oo_0_o__.o_oo_.;
			}
			set
			{
				this.Oo_0_o__.o_oo_. = value;
			}
		}

		// Token: 0x17000622 RID: 1570
		// (get) Token: 0x06001B0D RID: 6925 RVA: 0x000ACC1A File Offset: 0x000AAE1A
		// (set) Token: 0x06001B0E RID: 6926 RVA: 0x000ACC22 File Offset: 0x000AAE22
		public bool Cancel
		{
			get
			{
				return this.Oo_0_o__.o_oo_.;
			}
			set
			{
				this.Oo_0_o__.o_oo_. = value;
			}
		}

		// Token: 0x17000623 RID: 1571
		// (get) Token: 0x06001B0F RID: 6927 RVA: 0x000ACC2B File Offset: 0x000AAE2B
		public Form Form
		{
			get
			{
				return this.Table.Form;
			}
		}

		// Token: 0x04000B72 RID: 2930
		private Table <<EMPTY_NAME>>;

		// Token: 0x04000B73 RID: 2931
		private string <<EMPTY_NAME>>;

		// Token: 0x04000B74 RID: 2932
		private bool <<EMPTY_NAME>>;
	}
}
