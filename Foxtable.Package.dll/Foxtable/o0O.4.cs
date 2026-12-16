using System;
using System.Collections.Generic;
using System.Data;
using System.Reflection;
using System.Runtime.CompilerServices;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x020004C4 RID: 1220
	internal class o0O : Oo_O0_O_
	{
		// Token: 0x06004EAA RID: 20138 RVA: 0x00209964 File Offset: 0x00207B64
		public o0O(Table A_0, string A_1)
		{
			this.O000OO.O0___. = new List<DataRow>();
			this.O000OO.O0___. = new List<object>();
			this.O000OO.O0___. = A_0;
			this.O000OO.O0___. = A_1;
		}

		// Token: 0x06004EAB RID: 20139 RVA: 0x00209990 File Offset: 0x00207B90
		internal void <<EMPTY_NAME>>(DataRow A_0)
		{
			this.O000OO.O0___..Add(A_0);
			this.O000OO.O0___..Add(RuntimeHelpers.GetObjectValue(A_0[this.O000OO.O0___.]));
		}

		// Token: 0x06004EAC RID: 20140 RVA: 0x002099BA File Offset: 0x00207BBA
		internal void <<EMPTY_NAME>>()
		{
			this.O000OO.O0___..RemoveAt(this.O000OO.O0___..Count - 1);
			this.O000OO.O0___..RemoveAt(this.O000OO.O0___..Count - 1);
		}

		// Token: 0x06004EAD RID: 20141 RVA: 0x002099EC File Offset: 0x00207BEC
		internal int <<EMPTY_NAME>>()
		{
			return this.O000OO.O0___..Count;
		}

		// Token: 0x06004EAE RID: 20142 RVA: 0x002099FC File Offset: 0x00207BFC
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

		// Token: 0x06004EAF RID: 20143 RVA: 0x00209B7C File Offset: 0x00207D7C
		public void <<EMPTY_NAME>>()
		{
			this.O000OO.O0___.();
		}

		// Token: 0x0400208F RID: 8335
		private Table <<EMPTY_NAME>>;

		// Token: 0x04002090 RID: 8336
		private string <<EMPTY_NAME>>;

		// Token: 0x04002091 RID: 8337
		private List<DataRow> <<EMPTY_NAME>>;

		// Token: 0x04002092 RID: 8338
		private List<object> <<EMPTY_NAME>>;
	}
}
