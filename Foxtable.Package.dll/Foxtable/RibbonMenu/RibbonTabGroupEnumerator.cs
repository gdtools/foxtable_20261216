using System;
using System.Collections;
using System.ComponentModel;

namespace Foxtable.RibbonMenu
{
	// Token: 0x02000036 RID: 54
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class RibbonTabGroupEnumerator : IEnumerator
	{
		// Token: 0x060001CA RID: 458 RVA: 0x00004EA4 File Offset: 0x000030A4
		public RibbonTabGroupEnumerator(RibbonTabGroupCollection A_0)
		{
			this.o._0oO. = -1;
			this.o._0oO. = A_0;
		}

		// Token: 0x170000C8 RID: 200
		// (get) Token: 0x060001CB RID: 459 RVA: 0x00004EBA File Offset: 0x000030BA
		public object Current
		{
			get
			{
				return this.o._0oO.[this.o._0oO.];
			}
		}

		// Token: 0x060001CC RID: 460 RVA: 0x00004ED0 File Offset: 0x000030D0
		public bool MoveNext()
		{
			this.o._0oO.++;
			return this.o._0oO. < this.o._0oO..Count;
		}

		// Token: 0x060001CD RID: 461 RVA: 0x00004F05 File Offset: 0x00003105
		public void Reset()
		{
			this.o._0oO. = -1;
		}

		// Token: 0x04000058 RID: 88
		private RibbonTabGroupCollection <<EMPTY_NAME>>;

		// Token: 0x04000059 RID: 89
		private int <<EMPTY_NAME>>;
	}
}
