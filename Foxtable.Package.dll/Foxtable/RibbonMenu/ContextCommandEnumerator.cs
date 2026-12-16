using System;
using System.Collections;
using System.ComponentModel;

namespace Foxtable.RibbonMenu
{
	// Token: 0x0200002A RID: 42
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class ContextCommandEnumerator : IEnumerator
	{
		// Token: 0x0600014F RID: 335 RVA: 0x00003CBA File Offset: 0x00001EBA
		public ContextCommandEnumerator(ContextCommandCollection A_0)
		{
			this.O0o.oOo. = -1;
			this.O0o.oOo. = A_0;
		}

		// Token: 0x1700009E RID: 158
		// (get) Token: 0x06000150 RID: 336 RVA: 0x00003CD0 File Offset: 0x00001ED0
		public object Current
		{
			get
			{
				return this.O0o.oOo.[this.O0o.oOo.];
			}
		}

		// Token: 0x06000151 RID: 337 RVA: 0x00003CE4 File Offset: 0x00001EE4
		public bool MoveNext()
		{
			this.O0o.oOo.++;
			return this.O0o.oOo. < this.O0o.oOo..Count;
		}

		// Token: 0x06000152 RID: 338 RVA: 0x00003D19 File Offset: 0x00001F19
		public void Reset()
		{
			this.O0o.oOo. = -1;
		}

		// Token: 0x04000045 RID: 69
		private ContextCommandCollection <<EMPTY_NAME>>;

		// Token: 0x04000046 RID: 70
		private int <<EMPTY_NAME>>;
	}
}
