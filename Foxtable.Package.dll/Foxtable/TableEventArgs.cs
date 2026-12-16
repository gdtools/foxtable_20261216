using System;
using System.ComponentModel;
using Foxtable.WinForm;

namespace Foxtable
{
	// Token: 0x020002FD RID: 765
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class TableEventArgs
	{
		// Token: 0x0600280D RID: 10253 RVA: 0x0010CA4A File Offset: 0x0010AC4A
		public TableEventArgs(Table A_0)
		{
			this.OOo_o.O0. = A_0;
		}

		// Token: 0x17000946 RID: 2374
		// (get) Token: 0x0600280E RID: 10254 RVA: 0x0010CA59 File Offset: 0x0010AC59
		public Table Table
		{
			get
			{
				return this.OOo_o.O0.;
			}
		}

		// Token: 0x17000947 RID: 2375
		// (get) Token: 0x0600280F RID: 10255 RVA: 0x0010CA61 File Offset: 0x0010AC61
		public Form Form
		{
			get
			{
				return this.Table.Form;
			}
		}

		// Token: 0x040010A4 RID: 4260
		private Table <<EMPTY_NAME>>;
	}
}
