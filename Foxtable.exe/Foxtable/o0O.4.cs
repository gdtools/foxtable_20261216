using System;
using System.Collections.Generic;
using System.Data;
using System.Reflection;
using System.Runtime.CompilerServices;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x020004D7 RID: 1239
	internal class o0O : Oo_O0_O_
	{
		// Token: 0x06005194 RID: 20884 RVA: 0x002451EC File Offset: 0x002433EC
		public o0O(Table A_0, string A_1)
		{
			this.O000OO.O0___. = new List<DataRow>();
			this.O000OO.O0___. = new List<object>();
			this.O000OO.O0___. = A_0;
			this.O000OO.O0___. = A_1;
		}

		// Token: 0x06005195 RID: 20885 RVA: 0x00245218 File Offset: 0x00243418
		internal void <<EMPTY_NAME>>(DataRow A_0)
		{
			this.O000OO.O0___..Add(A_0);
			this.O000OO.O0___..Add(RuntimeHelpers.GetObjectValue(A_0[this.O000OO.O0___.]));
		}

		// Token: 0x06005196 RID: 20886 RVA: 0x00245242 File Offset: 0x00243442
		internal void <<EMPTY_NAME>>()
		{
			this.O000OO.O0___..RemoveAt(this.O000OO.O0___..Count - 1);
			this.O000OO.O0___..RemoveAt(this.O000OO.O0___..Count - 1);
		}

		// Token: 0x06005197 RID: 20887 RVA: 0x00245274 File Offset: 0x00243474
		internal int <<EMPTY_NAME>>()
		{
			return this.O000OO.O0___..Count;
		}

		// Token: 0x06005198 RID: 20888 RVA: 0x00245284 File Offset: 0x00243484
		public void <<EMPTY_NAME>>()
		{
			int num = this.O000OO.O0___..Count - 1;
			for (int i = 0; i <= num; i++)
			{
				DataRow dataRow = this.O000OO.O0___.[i];
				object objectValue = RuntimeHelpers.GetObjectValue(dataRow[this.O000OO.O0___.]);
				if (Operators.CompareString(objectValue.ToString(), this.O000OO.O0___.[i].ToString(), true) != 0)
				{
					dataRow[this.O000OO.O0___.] = RuntimeHelpers.GetObjectValue(this.O000OO.O0___.[i]);
					this.O000OO.O0___.[i] = RuntimeHelpers.GetObjectValue(objectValue);
					int a_ = this.O000OO.O0___..View.oo_Oo_Oo._oo.(dataRow);
					MethodInfo o_OoO0o.oo. = this.O000OO.O0___..DataTable.O_OoO0o.oo.;
					if (o_OoO0o.oo. != null && OO_00oOO.SystemReady)
					{
						RowColEventArgs rowColEventArgs = new RowColEventArgs(this.O000OO.O0___., new Row(this.O000OO.O0___., this.O000OO.O0___..View.O_.o_oOo_O.(a_)), this.O000OO.O0___..Cols[this.O000OO.O0___.], null);
						try
						{
							o_OoO0o.oo..Invoke(null, new object[]
							{
								rowColEventArgs
							});
						}
						catch (Exception a_2)
						{
							O0_0_O__.o0OOo__._o.(a_2, "表，" + this.O000OO.O0___..DataTable.Name + "，AfterEdit");
						}
					}
					OooOOoOOo.o__o0__O_0O.0_.(this.O000OO.O0___.[i]);
				}
			}
		}

		// Token: 0x06005199 RID: 20889 RVA: 0x00245404 File Offset: 0x00243604
		public void <<EMPTY_NAME>>()
		{
			this.O000OO.O0___.();
		}

		// Token: 0x04002181 RID: 8577
		private Table <<EMPTY_NAME>>;

		// Token: 0x04002182 RID: 8578
		private string <<EMPTY_NAME>>;

		// Token: 0x04002183 RID: 8579
		private List<DataRow> <<EMPTY_NAME>>;

		// Token: 0x04002184 RID: 8580
		private List<object> <<EMPTY_NAME>>;
	}
}
