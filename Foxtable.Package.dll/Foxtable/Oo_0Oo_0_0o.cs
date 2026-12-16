using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Runtime.CompilerServices;

namespace Foxtable
{
	// Token: 0x020004C1 RID: 1217
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class Oo_0Oo_0_0o : Oo_O0_O_
	{
		// Token: 0x06004E9D RID: 20125 RVA: 0x002095C7 File Offset: 0x002077C7
		public Oo_0Oo_0_0o()
		{
			this.oo.O00O_. = new List<DataRow>();
			this.oo.O00O_. = new List<object>();
		}

		// Token: 0x06004E9E RID: 20126 RVA: 0x002095E5 File Offset: 0x002077E5
		internal void <<EMPTY_NAME>>(DataRow A_0)
		{
			this.oo.O00O_..Add(A_0);
			this.oo.O00O_..Add(RuntimeHelpers.GetObjectValue(A_0["_Locked"]));
		}

		// Token: 0x06004E9F RID: 20127 RVA: 0x0020960E File Offset: 0x0020780E
		public void <<EMPTY_NAME>>()
		{
			this.oo.O00O_.();
		}

		// Token: 0x06004EA0 RID: 20128 RVA: 0x00209618 File Offset: 0x00207818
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

		// Token: 0x06004EA1 RID: 20129 RVA: 0x002096D2 File Offset: 0x002078D2
		public int <<EMPTY_NAME>>()
		{
			return this.oo.O00O_..Count;
		}

		// Token: 0x04002087 RID: 8327
		private List<DataRow> <<EMPTY_NAME>>;

		// Token: 0x04002088 RID: 8328
		private List<object> <<EMPTY_NAME>>;
	}
}
