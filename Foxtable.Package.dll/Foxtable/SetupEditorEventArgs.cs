using System;
using System.ComponentModel;
using System.Windows.Forms;
using Foxtable.WinForm;

namespace Foxtable
{
	// Token: 0x020002FC RID: 764
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class SetupEditorEventArgs
	{
		// Token: 0x06002804 RID: 10244 RVA: 0x0010C9D7 File Offset: 0x0010ABD7
		public SetupEditorEventArgs(Table A_0, Row A_1, Col A_2, System.Windows.Forms.Control A_3, RecordGrid A_4)
		{
			this.OO_o.__O. = A_0;
			this.OO_o.__O. = A_1;
			this.OO_o.__O. = A_2;
			this.OO_o.__O. = A_3;
			this.OO_o.__O. = A_4;
		}

		// Token: 0x1700093F RID: 2367
		// (get) Token: 0x06002805 RID: 10245 RVA: 0x0010CA04 File Offset: 0x0010AC04
		public Table Table
		{
			get
			{
				return this.OO_o.__O.;
			}
		}

		// Token: 0x17000940 RID: 2368
		// (get) Token: 0x06002806 RID: 10246 RVA: 0x0010CA0C File Offset: 0x0010AC0C
		public Row Row
		{
			get
			{
				return this.OO_o.__O.;
			}
		}

		// Token: 0x17000941 RID: 2369
		// (get) Token: 0x06002807 RID: 10247 RVA: 0x0010CA14 File Offset: 0x0010AC14
		public Col Col
		{
			get
			{
				return this.OO_o.__O.;
			}
		}

		// Token: 0x17000942 RID: 2370
		// (get) Token: 0x06002808 RID: 10248 RVA: 0x0010CA1C File Offset: 0x0010AC1C
		public System.Windows.Forms.Control Editor
		{
			get
			{
				return this.OO_o.__O.;
			}
		}

		// Token: 0x17000943 RID: 2371
		// (get) Token: 0x06002809 RID: 10249 RVA: 0x0010CA24 File Offset: 0x0010AC24
		// (set) Token: 0x0600280A RID: 10250 RVA: 0x0010CA2C File Offset: 0x0010AC2C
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

		// Token: 0x17000944 RID: 2372
		// (get) Token: 0x0600280B RID: 10251 RVA: 0x0010CA35 File Offset: 0x0010AC35
		public RecordGrid RecordGrid
		{
			get
			{
				return this.OO_o.__O.;
			}
		}

		// Token: 0x17000945 RID: 2373
		// (get) Token: 0x0600280C RID: 10252 RVA: 0x0010CA3D File Offset: 0x0010AC3D
		public Foxtable.WinForm.Form Form
		{
			get
			{
				return this.Table.Form;
			}
		}

		// Token: 0x0400109E RID: 4254
		private Table <<EMPTY_NAME>>;

		// Token: 0x0400109F RID: 4255
		private Row <<EMPTY_NAME>>;

		// Token: 0x040010A0 RID: 4256
		private Col <<EMPTY_NAME>>;

		// Token: 0x040010A1 RID: 4257
		private System.Windows.Forms.Control <<EMPTY_NAME>>;

		// Token: 0x040010A2 RID: 4258
		private bool <<EMPTY_NAME>>;

		// Token: 0x040010A3 RID: 4259
		private RecordGrid <<EMPTY_NAME>>;
	}
}
