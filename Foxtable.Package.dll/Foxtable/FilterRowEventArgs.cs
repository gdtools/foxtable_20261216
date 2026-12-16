using System;
using System.ComponentModel;
using Foxtable.WinForm;

namespace Foxtable
{
	// Token: 0x020002F4 RID: 756
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class FilterRowEventArgs
	{
		// Token: 0x060027C3 RID: 10179 RVA: 0x0010C55F File Offset: 0x0010A75F
		public FilterRowEventArgs(Table A_0, Row A_1, bool A_2)
		{
			this.O_oOo__.0O__. = true;
			this.O_oOo__.0O__. = A_0;
			this.O_oOo__.0O__. = A_1;
			this.O_oOo__.0O__. = A_2;
		}

		// Token: 0x17000916 RID: 2326
		// (get) Token: 0x060027C4 RID: 10180 RVA: 0x0010C583 File Offset: 0x0010A783
		public Table Table
		{
			get
			{
				return this.O_oOo__.0O__.;
			}
		}

		// Token: 0x17000917 RID: 2327
		// (get) Token: 0x060027C5 RID: 10181 RVA: 0x0010C58B File Offset: 0x0010A78B
		public Row Row
		{
			get
			{
				return this.O_oOo__.0O__.;
			}
		}

		// Token: 0x17000918 RID: 2328
		// (get) Token: 0x060027C6 RID: 10182 RVA: 0x0010C593 File Offset: 0x0010A793
		// (set) Token: 0x060027C7 RID: 10183 RVA: 0x0010C59B File Offset: 0x0010A79B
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

		// Token: 0x17000919 RID: 2329
		// (get) Token: 0x060027C8 RID: 10184 RVA: 0x0010C5A4 File Offset: 0x0010A7A4
		public Form Form
		{
			get
			{
				return this.Table.Form;
			}
		}

		// Token: 0x04001083 RID: 4227
		private Table <<EMPTY_NAME>>;

		// Token: 0x04001084 RID: 4228
		private Row <<EMPTY_NAME>>;

		// Token: 0x04001085 RID: 4229
		private bool <<EMPTY_NAME>>;
	}
}
