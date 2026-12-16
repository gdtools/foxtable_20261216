using System;
using System.Data;
using System.Reflection;
using System.Runtime.CompilerServices;

namespace Foxtable
{
	// Token: 0x020004C3 RID: 1219
	internal class Oo_0OoOoO : Oo_O0_O_
	{
		// Token: 0x06004EA7 RID: 20135 RVA: 0x00209794 File Offset: 0x00207994
		public Oo_0OoOoO(Table A_0, DataRow A_1, string A_2)
		{
			this.O000O_0O.o000_. = A_0;
			this.O000O_0O.o000_. = A_1;
			this.O000O_0O.o000_. = A_2;
			this.O000O_0O.o000_. = RuntimeHelpers.GetObjectValue(A_1[A_2]);
		}

		// Token: 0x06004EA8 RID: 20136 RVA: 0x002097C4 File Offset: 0x002079C4
		internal void <<EMPTY_NAME>>()
		{
			object objectValue = RuntimeHelpers.GetObjectValue(this.O000O_0O.o000_.[this.O000O_0O.o000_.]);
			this.O000O_0O.o000_..foxGrid.Col = this.O000O_0O.o000_..foxGrid.Cols.IndexOf(this.O000O_0O.o000_.);
			if (string.Compare(this.O000O_0O.o000_..ToString(), objectValue.ToString(), false) != 0)
			{
				this.O000O_0O.o000_.[this.O000O_0O.o000_.] = RuntimeHelpers.GetObjectValue(this.O000O_0O.o000_.);
				if (this.O000O_0O.o000_..View.oo_Oo_Oo._oo.().Row != this.O000O_0O.o000_.)
				{
					this.O000O_0O.o000_..View.Position = this.O000O_0O.o000_..View.oo_Oo_Oo._oo.(this.O000O_0O.o000_.);
				}
				MethodInfo o_OoO0o.oo. = this.O000O_0O.o000_..DataTable.O_OoO0o.oo.;
				if (o_OoO0o.oo. != null && OO_00oOO.SystemReady)
				{
					RowColEventArgs rowColEventArgs = new RowColEventArgs(this.O000O_0O.o000_., new Row(this.O000O_0O.o000_., this.O000O_0O.o000_..View.oo_Oo_Oo._oo.()), this.O000O_0O.o000_..Cols[this.O000O_0O.o000_.], null);
					try
					{
						o_OoO0o.oo..Invoke(null, new object[]
						{
							rowColEventArgs
						});
					}
					catch (Exception a_)
					{
						O0_0_O__.o0OOo__._o.(a_, "表，" + this.O000O_0O.o000_..DataTable.Name + "，AfterEdit");
					}
				}
			}
			OooOOoOOo.o__o0__O_0O.0_.(this.O000O_0O.o000_.);
			this.O000O_0O.o000_. = RuntimeHelpers.GetObjectValue(objectValue);
		}

		// Token: 0x06004EA9 RID: 20137 RVA: 0x0020995C File Offset: 0x00207B5C
		public void <<EMPTY_NAME>>()
		{
			this.O000O_0O.o000_.();
		}

		// Token: 0x0400208B RID: 8331
		private Table <<EMPTY_NAME>>;

		// Token: 0x0400208C RID: 8332
		private DataRow <<EMPTY_NAME>>;

		// Token: 0x0400208D RID: 8333
		private string <<EMPTY_NAME>>;

		// Token: 0x0400208E RID: 8334
		private object <<EMPTY_NAME>>;
	}
}
