using System;
using System.ComponentModel;
using Foxtable.WinForm;

namespace Foxtable
{
	// Token: 0x020002EF RID: 751
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class ChangeEditEventArgs
	{
		// Token: 0x0600278C RID: 10124 RVA: 0x0010BDE8 File Offset: 0x00109FE8
		public ChangeEditEventArgs(Table A_0, Row A_1, Col A_2, string A_3, RecordGrid A_4)
		{
			this.o0_00.OO00. = A_0;
			this.o0_00.OO00. = A_1;
			this.o0_00.OO00. = A_2;
			this.o0_00.OO00. = A_3;
			this.o0_00.OO00. = A_4;
		}

		// Token: 0x170008EF RID: 2287
		// (get) Token: 0x0600278D RID: 10125 RVA: 0x0010BE15 File Offset: 0x0010A015
		public Table Table
		{
			get
			{
				return this.o0_00.OO00.;
			}
		}

		// Token: 0x170008F0 RID: 2288
		// (get) Token: 0x0600278E RID: 10126 RVA: 0x0010BE1D File Offset: 0x0010A01D
		public Row Row
		{
			get
			{
				return this.o0_00.OO00.;
			}
		}

		// Token: 0x170008F1 RID: 2289
		// (get) Token: 0x0600278F RID: 10127 RVA: 0x0010BE25 File Offset: 0x0010A025
		public Col Col
		{
			get
			{
				return this.o0_00.OO00.;
			}
		}

		// Token: 0x170008F2 RID: 2290
		// (get) Token: 0x06002790 RID: 10128 RVA: 0x0010BE2D File Offset: 0x0010A02D
		public string Text
		{
			get
			{
				return this.o0_00.OO00.;
			}
		}

		// Token: 0x170008F3 RID: 2291
		// (get) Token: 0x06002791 RID: 10129 RVA: 0x0010BE35 File Offset: 0x0010A035
		public RecordGrid RecordGrid
		{
			get
			{
				return this.o0_00.OO00.;
			}
		}

		// Token: 0x170008F4 RID: 2292
		// (get) Token: 0x06002792 RID: 10130 RVA: 0x0010BE3D File Offset: 0x0010A03D
		public Form Form
		{
			get
			{
				return this.Table.Form;
			}
		}

		// Token: 0x04001067 RID: 4199
		private Table <<EMPTY_NAME>>;

		// Token: 0x04001068 RID: 4200
		private Row <<EMPTY_NAME>>;

		// Token: 0x04001069 RID: 4201
		private Col <<EMPTY_NAME>>;

		// Token: 0x0400106A RID: 4202
		private string <<EMPTY_NAME>>;

		// Token: 0x0400106B RID: 4203
		private RecordGrid <<EMPTY_NAME>>;
	}
}
