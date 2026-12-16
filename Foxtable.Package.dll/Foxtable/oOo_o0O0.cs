using System;
using System.Collections.Generic;
using System.ComponentModel;

namespace Foxtable
{
	// Token: 0x020004C2 RID: 1218
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class oOo_o0O0 : Oo_O0_O_
	{
		// Token: 0x06004EA2 RID: 20130 RVA: 0x002096DF File Offset: 0x002078DF
		public oOo_o0O0()
		{
			this.O_O_0_.o_. = new List<DataCol>();
			this.O_O_0_.o_. = new List<bool>();
		}

		// Token: 0x06004EA3 RID: 20131 RVA: 0x002096FD File Offset: 0x002078FD
		internal void <<EMPTY_NAME>>(DataCol A_0)
		{
			this.O_O_0_.o_..Add(A_0);
			this.O_O_0_.o_..Add(A_0.AllowEdit);
		}

		// Token: 0x06004EA4 RID: 20132 RVA: 0x0020971C File Offset: 0x0020791C
		public void <<EMPTY_NAME>>()
		{
			this.O_O_0_.o_.();
		}

		// Token: 0x06004EA5 RID: 20133 RVA: 0x00209724 File Offset: 0x00207924
		public void <<EMPTY_NAME>>()
		{
			int num = this.O_O_0_.o_..Count - 1;
			for (int i = 0; i <= num; i++)
			{
				bool allowEdit = this.O_O_0_.o_.[i].AllowEdit;
				this.O_O_0_.o_.[i].AllowEdit = this.O_O_0_.o_.[i];
				this.O_O_0_.o_.[i] = allowEdit;
			}
		}

		// Token: 0x06004EA6 RID: 20134 RVA: 0x00209787 File Offset: 0x00207987
		public int <<EMPTY_NAME>>()
		{
			return this.O_O_0_.o_..Count;
		}

		// Token: 0x04002089 RID: 8329
		private List<DataCol> <<EMPTY_NAME>>;

		// Token: 0x0400208A RID: 8330
		private List<bool> <<EMPTY_NAME>>;
	}
}
