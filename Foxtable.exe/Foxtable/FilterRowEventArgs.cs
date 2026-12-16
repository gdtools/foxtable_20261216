using System;
using System.ComponentModel;
using Foxtable.WinForm;

namespace Foxtable
{
	// Token: 0x02000303 RID: 771
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class FilterRowEventArgs
	{
		// Token: 0x060029E2 RID: 10722 RVA: 0x0012BA03 File Offset: 0x00129C03
		public FilterRowEventArgs(Table A_0, Row A_1, bool A_2)
		{
			this.O_oOo__.0O__. = true;
			this.O_oOo__.0O__. = A_0;
			this.O_oOo__.0O__. = A_1;
			this.O_oOo__.0O__. = A_2;
		}

		// Token: 0x1700091B RID: 2331
		// (get) Token: 0x060029E3 RID: 10723 RVA: 0x0012BA27 File Offset: 0x00129C27
		public Table Table
		{
			get
			{
				return this.O_oOo__.0O__.;
			}
		}

		// Token: 0x1700091C RID: 2332
		// (get) Token: 0x060029E4 RID: 10724 RVA: 0x0012BA2F File Offset: 0x00129C2F
		public Row Row
		{
			get
			{
				return this.O_oOo__.0O__.;
			}
		}

		// Token: 0x1700091D RID: 2333
		// (get) Token: 0x060029E5 RID: 10725 RVA: 0x0012BA37 File Offset: 0x00129C37
		// (set) Token: 0x060029E6 RID: 10726 RVA: 0x0012BA3F File Offset: 0x00129C3F
		public bool Visible
		{
			get
			{
				return this.O_oOo__.0O__.;
			}
			set
			{
				this.O_oOo__.0O__. = value;
			}
		}

		// Token: 0x1700091E RID: 2334
		// (get) Token: 0x060029E7 RID: 10727 RVA: 0x0012BA48 File Offset: 0x00129C48
		public Form Form
		{
			get
			{
				return this.Table.Form;
			}
		}

		// Token: 0x04001153 RID: 4435
		private Table <<EMPTY_NAME>>;

		// Token: 0x04001154 RID: 4436
		private Row <<EMPTY_NAME>>;

		// Token: 0x04001155 RID: 4437
		private bool <<EMPTY_NAME>>;
	}
}
