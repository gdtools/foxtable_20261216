using System;
using System.Collections;
using System.Runtime.InteropServices;

namespace Foxtable
{
	// Token: 0x02000319 RID: 793
	[ComVisible(true)]
	[o_00__("2653")]
	public class TableDataMap
	{
		// Token: 0x17000A30 RID: 2608
		// (get) Token: 0x06002B1C RID: 11036 RVA: 0x0012E357 File Offset: 0x0012C557
		// (set) Token: 0x06002B1D RID: 11037 RVA: 0x0012E35F File Offset: 0x0012C55F
		public string DataTable
		{
			get
			{
				return this.OOo_o.O0.;
			}
			set
			{
				this.OOo_o.O0. = value;
			}
		}

		// Token: 0x17000A31 RID: 2609
		// (get) Token: 0x06002B1E RID: 11038 RVA: 0x0012E368 File Offset: 0x0012C568
		// (set) Token: 0x06002B1F RID: 11039 RVA: 0x0012E370 File Offset: 0x0012C570
		public string ValueCol
		{
			get
			{
				return this.o.__oO___0Oo.;
			}
			set
			{
				this.o.__oO___0Oo. = value;
			}
		}

		// Token: 0x17000A32 RID: 2610
		// (get) Token: 0x06002B20 RID: 11040 RVA: 0x0012E379 File Offset: 0x0012C579
		// (set) Token: 0x06002B21 RID: 11041 RVA: 0x0012E381 File Offset: 0x0012C581
		public string DisplayCol
		{
			get
			{
				return this.O__O_.oOOoOoO.;
			}
			set
			{
				this.O__O_.oOOoOoO. = value;
			}
		}

		// Token: 0x17000A33 RID: 2611
		// (get) Token: 0x06002B22 RID: 11042 RVA: 0x0012E38A File Offset: 0x0012C58A
		// (set) Token: 0x06002B23 RID: 11043 RVA: 0x0012E392 File Offset: 0x0012C592
		public string ListCols
		{
			get
			{
				return this.oo0Oo.oo000_O.;
			}
			set
			{
				this.oo0Oo.oo000_O. = value;
			}
		}

		// Token: 0x17000A34 RID: 2612
		// (get) Token: 0x06002B24 RID: 11044 RVA: 0x0012E39B File Offset: 0x0012C59B
		// (set) Token: 0x06002B25 RID: 11045 RVA: 0x0012E3A3 File Offset: 0x0012C5A3
		public string Filter
		{
			get
			{
				return this.O_.__OOOO.;
			}
			set
			{
				this.O_.__OOOO. = value;
			}
		}

		// Token: 0x17000A35 RID: 2613
		// (get) Token: 0x06002B26 RID: 11046 RVA: 0x0012E3AC File Offset: 0x0012C5AC
		// (set) Token: 0x06002B27 RID: 11047 RVA: 0x0012E3B4 File Offset: 0x0012C5B4
		public string Sort
		{
			get
			{
				return this.O00OO_oO.O.;
			}
			set
			{
				this.O00OO_oO.O. = value;
			}
		}

		// Token: 0x06002B28 RID: 11048 RVA: 0x0012E3BD File Offset: 0x0012C5BD
		public IDictionary CreateDataMap()
		{
			return OooOOoOOo.oooOoo.Oo.(this.DataTable, this.ListCols, this.ValueCol, this.DisplayCol, this.Filter, this.Sort);
		}

		// Token: 0x04001180 RID: 4480
		private string <<EMPTY_NAME>>;

		// Token: 0x04001181 RID: 4481
		private string <<EMPTY_NAME>>;

		// Token: 0x04001182 RID: 4482
		private string <<EMPTY_NAME>>;

		// Token: 0x04001183 RID: 4483
		private string <<EMPTY_NAME>>;

		// Token: 0x04001184 RID: 4484
		private string <<EMPTY_NAME>>;

		// Token: 0x04001185 RID: 4485
		private string <<EMPTY_NAME>>;
	}
}
