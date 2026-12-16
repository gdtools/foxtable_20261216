using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Runtime.CompilerServices;

namespace Foxtable
{
	// Token: 0x020004D4 RID: 1236
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class Oo_0Oo_0_0o : Oo_O0_O_
	{
		// Token: 0x06005187 RID: 20871 RVA: 0x00244E4F File Offset: 0x0024304F
		public Oo_0Oo_0_0o()
		{
			this.oo.O00O_. = new List<DataRow>();
			this.oo.O00O_. = new List<object>();
		}

		// Token: 0x06005188 RID: 20872 RVA: 0x00244E6D File Offset: 0x0024306D
		internal void <<EMPTY_NAME>>(DataRow A_0)
		{
			this.oo.O00O_..Add(A_0);
			this.oo.O00O_..Add(RuntimeHelpers.GetObjectValue(A_0["_Locked"]));
		}

		// Token: 0x06005189 RID: 20873 RVA: 0x00244E96 File Offset: 0x00243096
		public void <<EMPTY_NAME>>()
		{
			this.oo.O00O_.();
		}

		// Token: 0x0600518A RID: 20874 RVA: 0x00244EA0 File Offset: 0x002430A0
		public void <<EMPTY_NAME>>()
		{
			int num = this.oo.O00O_..Count - 1;
			for (int i = 0; i <= num; i++)
			{
				object objectValue = RuntimeHelpers.GetObjectValue(this.oo.O00O_.[i]["_Locked"]);
				this.oo.O00O_.[i]["_Locked"] = RuntimeHelpers.GetObjectValue(this.oo.O00O_.[i]);
				this.oo.O00O_.[i] = RuntimeHelpers.GetObjectValue(objectValue);
				if (OO_00oOO.DataTables[this.oo.O00O_.[i].Table.TableName].frd_IsInnerTable)
				{
					OooOOoOOo.o__o0__O_0O.0_.(this.oo.O00O_.[i]);
				}
			}
		}

		// Token: 0x0600518B RID: 20875 RVA: 0x00244F5A File Offset: 0x0024315A
		public int <<EMPTY_NAME>>()
		{
			return this.oo.O00O_..Count;
		}

		// Token: 0x04002179 RID: 8569
		private List<DataRow> <<EMPTY_NAME>>;

		// Token: 0x0400217A RID: 8570
		private List<object> <<EMPTY_NAME>>;
	}
}
