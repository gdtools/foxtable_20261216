using System;
using System.ComponentModel;
using Foxtable.WinForm;

namespace Foxtable
{
	// Token: 0x020002F3 RID: 755
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class DrawRowEventArgs
	{
		// Token: 0x060027BD RID: 10173 RVA: 0x0010C514 File Offset: 0x0010A714
		public DrawRowEventArgs(Table A_0, Row A_1, int A_2)
		{
			this.O0oO__o.OooOo. = A_0;
			this.O0oO__o.OooOo. = A_1;
			this.O0oO__o.OooOo. = A_2;
		}

		// Token: 0x17000912 RID: 2322
		// (get) Token: 0x060027BE RID: 10174 RVA: 0x0010C531 File Offset: 0x0010A731
		public Table Table
		{
			get
			{
				return this.O0oO__o.OooOo.;
			}
		}

		// Token: 0x17000913 RID: 2323
		// (get) Token: 0x060027BF RID: 10175 RVA: 0x0010C539 File Offset: 0x0010A739
		public Row Row
		{
			get
			{
				return this.O0oO__o.OooOo.;
			}
		}

		// Token: 0x17000914 RID: 2324
		// (get) Token: 0x060027C0 RID: 10176 RVA: 0x0010C541 File Offset: 0x0010A741
		// (set) Token: 0x060027C1 RID: 10177 RVA: 0x0010C549 File Offset: 0x0010A749
		public int Height
		{
			get
			{
				return this.O0oO__o.OooOo.;
			}
			set
			{
				this.O0oO__o.OooOo. = value;
			}
		}

		// Token: 0x17000915 RID: 2325
		// (get) Token: 0x060027C2 RID: 10178 RVA: 0x0010C552 File Offset: 0x0010A752
		public Form Form
		{
			get
			{
				return this.Table.Form;
			}
		}

		// Token: 0x04001080 RID: 4224
		private Table <<EMPTY_NAME>>;

		// Token: 0x04001081 RID: 4225
		private Row <<EMPTY_NAME>>;

		// Token: 0x04001082 RID: 4226
		private int <<EMPTY_NAME>>;
	}
}
