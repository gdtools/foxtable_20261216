using System;
using System.Collections.Generic;
using System.ComponentModel;

namespace Foxtable
{
	// Token: 0x020004D5 RID: 1237
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class oOo_o0O0 : Oo_O0_O_
	{
		// Token: 0x0600518C RID: 20876 RVA: 0x00244F67 File Offset: 0x00243167
		public oOo_o0O0()
		{
			this.O_O_0_.o_. = new List<DataCol>();
			this.O_O_0_.o_. = new List<bool>();
		}

		// Token: 0x0600518D RID: 20877 RVA: 0x00244F85 File Offset: 0x00243185
		internal void <<EMPTY_NAME>>(DataCol A_0)
		{
			this.O_O_0_.o_..Add(A_0);
			this.O_O_0_.o_..Add(A_0.AllowEdit);
		}

		// Token: 0x0600518E RID: 20878 RVA: 0x00244FA4 File Offset: 0x002431A4
		public void <<EMPTY_NAME>>()
		{
			this.O_O_0_.o_.();
		}

		// Token: 0x0600518F RID: 20879 RVA: 0x00244FAC File Offset: 0x002431AC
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

		// Token: 0x06005190 RID: 20880 RVA: 0x0024500F File Offset: 0x0024320F
		public int <<EMPTY_NAME>>()
		{
			return this.O_O_0_.o_..Count;
		}

		// Token: 0x0400217B RID: 8571
		private List<DataCol> <<EMPTY_NAME>>;

		// Token: 0x0400217C RID: 8572
		private List<bool> <<EMPTY_NAME>>;
	}
}
