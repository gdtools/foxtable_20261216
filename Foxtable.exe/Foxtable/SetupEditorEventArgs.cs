using System;
using System.ComponentModel;
using System.Windows.Forms;
using Foxtable.WinForm;

namespace Foxtable
{
	// Token: 0x0200030B RID: 779
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class SetupEditorEventArgs
	{
		// Token: 0x06002A23 RID: 10787 RVA: 0x0012BE7B File Offset: 0x0012A07B
		public SetupEditorEventArgs(Table A_0, Row A_1, Col A_2, System.Windows.Forms.Control A_3, RecordGrid A_4)
		{
			this.OO_o.__O. = A_0;
			this.OO_o.__O. = A_1;
			this.OO_o.__O. = A_2;
			this.OO_o.__O. = A_3;
			this.OO_o.__O. = A_4;
		}

		// Token: 0x17000944 RID: 2372
		// (get) Token: 0x06002A24 RID: 10788 RVA: 0x0012BEA8 File Offset: 0x0012A0A8
		public Table Table
		{
			get
			{
				return this.OO_o.__O.;
			}
		}

		// Token: 0x17000945 RID: 2373
		// (get) Token: 0x06002A25 RID: 10789 RVA: 0x0012BEB0 File Offset: 0x0012A0B0
		public Row Row
		{
			get
			{
				return this.OO_o.__O.;
			}
		}

		// Token: 0x17000946 RID: 2374
		// (get) Token: 0x06002A26 RID: 10790 RVA: 0x0012BEB8 File Offset: 0x0012A0B8
		public Col Col
		{
			get
			{
				return this.OO_o.__O.;
			}
		}

		// Token: 0x17000947 RID: 2375
		// (get) Token: 0x06002A27 RID: 10791 RVA: 0x0012BEC0 File Offset: 0x0012A0C0
		public System.Windows.Forms.Control Editor
		{
			get
			{
				return this.OO_o.__O.;
			}
		}

		// Token: 0x17000948 RID: 2376
		// (get) Token: 0x06002A28 RID: 10792 RVA: 0x0012BEC8 File Offset: 0x0012A0C8
		// (set) Token: 0x06002A29 RID: 10793 RVA: 0x0012BED0 File Offset: 0x0012A0D0
		public bool Cancel
		{
			get
			{
				return this.OO_o.__O.;
			}
			set
			{
				this.OO_o.__O. = value;
			}
		}

		// Token: 0x17000949 RID: 2377
		// (get) Token: 0x06002A2A RID: 10794 RVA: 0x0012BED9 File Offset: 0x0012A0D9
		public RecordGrid RecordGrid
		{
			get
			{
				return this.OO_o.__O.;
			}
		}

		// Token: 0x1700094A RID: 2378
		// (get) Token: 0x06002A2B RID: 10795 RVA: 0x0012BEE1 File Offset: 0x0012A0E1
		public Foxtable.WinForm.Form Form
		{
			get
			{
				return this.Table.Form;
			}
		}

		// Token: 0x0400116E RID: 4462
		private Table <<EMPTY_NAME>>;

		// Token: 0x0400116F RID: 4463
		private Row <<EMPTY_NAME>>;

		// Token: 0x04001170 RID: 4464
		private Col <<EMPTY_NAME>>;

		// Token: 0x04001171 RID: 4465
		private System.Windows.Forms.Control <<EMPTY_NAME>>;

		// Token: 0x04001172 RID: 4466
		private bool <<EMPTY_NAME>>;

		// Token: 0x04001173 RID: 4467
		private RecordGrid <<EMPTY_NAME>>;
	}
}
