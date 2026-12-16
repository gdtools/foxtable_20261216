using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.InteropServices;

namespace Foxtable
{
	// Token: 0x02000092 RID: 146
	[EditorBrowsable(EditorBrowsableState.Never)]
	[ComVisible(true)]
	public class MRPExtendTables : IEnumerable<o0_0_0oO>
	{
		// Token: 0x06000572 RID: 1394 RVA: 0x0001D35B File Offset: 0x0001B55B
		public MRPExtendTables()
		{
			this.o0oO.00_Oo_o. = new Collection<o0_0_0oO>();
		}

		// Token: 0x06000573 RID: 1395 RVA: 0x0001D36E File Offset: 0x0001B56E
		public void Add(DataTable DataTable, string MaterialCol, string QuantityCol, string NewName)
		{
			this.o0oO.00_Oo_o..Add(new o0_0_0oO(DataTable, MaterialCol, QuantityCol, NewName));
		}

		// Token: 0x1700015D RID: 349
		// (get) Token: 0x06000574 RID: 1396 RVA: 0x0001D385 File Offset: 0x0001B585
		public int Count
		{
			get
			{
				return this.o0oO.00_Oo_o..Count;
			}
		}

		// Token: 0x06000575 RID: 1397 RVA: 0x0001D392 File Offset: 0x0001B592
		public void Clear()
		{
			this.o0oO.00_Oo_o..Clear();
		}

		// Token: 0x06000576 RID: 1398 RVA: 0x0001D39F File Offset: 0x0001B59F
		public IEnumerator<o0_0_0oO> GetEnumerator()
		{
			return this.o0oO.00_Oo_o..GetEnumerator();
		}

		// Token: 0x06000577 RID: 1399 RVA: 0x0001D3AC File Offset: 0x0001B5AC
		IEnumerator IEnumerable.<<EMPTY_NAME>>()
		{
			return this.GetEnumerator();
		}

		// Token: 0x0400013E RID: 318
		private Collection<o0_0_0oO> <<EMPTY_NAME>>;
	}
}
