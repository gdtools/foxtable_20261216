using System;
using System.ComponentModel;
using Foxtable.WinForm;

namespace Foxtable
{
	// Token: 0x020002F1 RID: 753
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class DragColumnEventArgs
	{
		// Token: 0x0600279D RID: 10141 RVA: 0x0010BF34 File Offset: 0x0010A134
		public DragColumnEventArgs(Table A_0, int A_1, int A_2, int A_3)
		{
			this.oO0OOO.O0_0. = A_0;
			this.oo_0Oo0.o0O. = A_1;
			this.oo__oOO0O.__00. = A_2;
			this.O0O._oO0_O. = A_3;
		}

		// Token: 0x170008FC RID: 2300
		// (get) Token: 0x0600279E RID: 10142 RVA: 0x0010BF59 File Offset: 0x0010A159
		public Table Table
		{
			get
			{
				return this.oO0OOO.O0_0.;
			}
		}

		// Token: 0x170008FD RID: 2301
		// (get) Token: 0x0600279F RID: 10143 RVA: 0x0010BF61 File Offset: 0x0010A161
		public int c1
		{
			get
			{
				return this.oo_0Oo0.o0O.;
			}
		}

		// Token: 0x170008FE RID: 2302
		// (get) Token: 0x060027A0 RID: 10144 RVA: 0x0010BF69 File Offset: 0x0010A169
		public int c2
		{
			get
			{
				return this.oo__oOO0O.__00.;
			}
		}

		// Token: 0x170008FF RID: 2303
		// (get) Token: 0x060027A1 RID: 10145 RVA: 0x0010BF71 File Offset: 0x0010A171
		// (set) Token: 0x060027A2 RID: 10146 RVA: 0x0010BF79 File Offset: 0x0010A179
		public int Position
		{
			get
			{
				return this.O0O._oO0_O.;
			}
			set
			{
				this.O0O._oO0_O. = value;
			}
		}

		// Token: 0x17000900 RID: 2304
		// (get) Token: 0x060027A3 RID: 10147 RVA: 0x0010BF82 File Offset: 0x0010A182
		// (set) Token: 0x060027A4 RID: 10148 RVA: 0x0010BF8A File Offset: 0x0010A18A
		public bool Cancel
		{
			get
			{
				return this.oO0OOO.O0_0.;
			}
			set
			{
				this.oO0OOO.O0_0. = value;
			}
		}

		// Token: 0x17000901 RID: 2305
		// (get) Token: 0x060027A5 RID: 10149 RVA: 0x0010BF93 File Offset: 0x0010A193
		public Form Form
		{
			get
			{
				return this.Table.Form;
			}
		}

		// Token: 0x04001072 RID: 4210
		private Table <<EMPTY_NAME>>;

		// Token: 0x04001073 RID: 4211
		private int <<EMPTY_NAME>>;

		// Token: 0x04001074 RID: 4212
		private int <<EMPTY_NAME>>;

		// Token: 0x04001075 RID: 4213
		private int <<EMPTY_NAME>>;

		// Token: 0x04001076 RID: 4214
		private bool <<EMPTY_NAME>>;
	}
}
