using System;
using System.ComponentModel;

namespace Foxtable
{
	// Token: 0x0200003A RID: 58
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class OuterTableSetting
	{
		// Token: 0x060000A2 RID: 162 RVA: 0x000052D4 File Offset: 0x000034D4
		public OuterTableSetting()
		{
			this._AllFields = true;
			this._AllRows = true;
		}

		// Token: 0x1700004B RID: 75
		// (get) Token: 0x060000A3 RID: 163 RVA: 0x000052EA File Offset: 0x000034EA
		// (set) Token: 0x060000A4 RID: 164 RVA: 0x000052F2 File Offset: 0x000034F2
		public string SourceTable
		{
			get
			{
				return this._SourceTable;
			}
			set
			{
				this._SourceTable = value;
			}
		}

		// Token: 0x1700004C RID: 76
		// (get) Token: 0x060000A5 RID: 165 RVA: 0x000052FB File Offset: 0x000034FB
		// (set) Token: 0x060000A6 RID: 166 RVA: 0x00005303 File Offset: 0x00003503
		public int Top
		{
			get
			{
				return this._Top;
			}
			set
			{
				this._Top = value;
			}
		}

		// Token: 0x1700004D RID: 77
		// (get) Token: 0x060000A7 RID: 167 RVA: 0x0000530C File Offset: 0x0000350C
		// (set) Token: 0x060000A8 RID: 168 RVA: 0x00005314 File Offset: 0x00003514
		public bool Percent
		{
			get
			{
				return this._Percent;
			}
			set
			{
				this._Percent = value;
			}
		}

		// Token: 0x1700004E RID: 78
		// (get) Token: 0x060000A9 RID: 169 RVA: 0x0000531D File Offset: 0x0000351D
		// (set) Token: 0x060000AA RID: 170 RVA: 0x00005325 File Offset: 0x00003525
		public string Order
		{
			get
			{
				return this._Order;
			}
			set
			{
				this._Order = value;
			}
		}

		// Token: 0x1700004F RID: 79
		// (get) Token: 0x060000AB RID: 171 RVA: 0x0000532E File Offset: 0x0000352E
		// (set) Token: 0x060000AC RID: 172 RVA: 0x00005336 File Offset: 0x00003536
		public string Fields
		{
			get
			{
				return this._Fields;
			}
			set
			{
				this._Fields = value;
			}
		}

		// Token: 0x17000050 RID: 80
		// (get) Token: 0x060000AD RID: 173 RVA: 0x0000533F File Offset: 0x0000353F
		// (set) Token: 0x060000AE RID: 174 RVA: 0x00005347 File Offset: 0x00003547
		public bool Exclude
		{
			get
			{
				return this._Exclude;
			}
			set
			{
				this._Exclude = value;
			}
		}

		// Token: 0x17000051 RID: 81
		// (get) Token: 0x060000AF RID: 175 RVA: 0x00005350 File Offset: 0x00003550
		// (set) Token: 0x060000B0 RID: 176 RVA: 0x00005358 File Offset: 0x00003558
		public bool Include
		{
			get
			{
				return this._Include;
			}
			set
			{
				this._Include = value;
			}
		}

		// Token: 0x17000052 RID: 82
		// (get) Token: 0x060000B1 RID: 177 RVA: 0x00005361 File Offset: 0x00003561
		// (set) Token: 0x060000B2 RID: 178 RVA: 0x00005369 File Offset: 0x00003569
		public string Filter
		{
			get
			{
				return this._Filter;
			}
			set
			{
				this._Filter = value;
			}
		}

		// Token: 0x17000053 RID: 83
		// (get) Token: 0x060000B3 RID: 179 RVA: 0x00005372 File Offset: 0x00003572
		// (set) Token: 0x060000B4 RID: 180 RVA: 0x0000537A File Offset: 0x0000357A
		public bool AllRows
		{
			get
			{
				return this._AllRows;
			}
			set
			{
				this._AllRows = value;
			}
		}

		// Token: 0x17000054 RID: 84
		// (get) Token: 0x060000B5 RID: 181 RVA: 0x00005383 File Offset: 0x00003583
		// (set) Token: 0x060000B6 RID: 182 RVA: 0x0000538B File Offset: 0x0000358B
		public bool AllFields
		{
			get
			{
				return this._AllFields;
			}
			set
			{
				this._AllFields = value;
			}
		}

		// Token: 0x04000177 RID: 375
		private string _SourceTable;

		// Token: 0x04000178 RID: 376
		private int _Top;

		// Token: 0x04000179 RID: 377
		private bool _Percent;

		// Token: 0x0400017A RID: 378
		private string _Order;

		// Token: 0x0400017B RID: 379
		private string _Fields;

		// Token: 0x0400017C RID: 380
		private bool _Exclude;

		// Token: 0x0400017D RID: 381
		private bool _Include;

		// Token: 0x0400017E RID: 382
		private string _Filter;

		// Token: 0x0400017F RID: 383
		private bool _AllFields;

		// Token: 0x04000180 RID: 384
		private bool _AllRows;
	}
}
