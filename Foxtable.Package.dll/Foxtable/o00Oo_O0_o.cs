using System;

namespace Foxtable
{
	// Token: 0x02000047 RID: 71
	internal class o00Oo_O0_o : IComparable
	{
		// Token: 0x060002AB RID: 683 RVA: 0x00005E2C File Offset: 0x0000402C
		public o00Oo_O0_o(string A_0, double A_1)
		{
			this.o0.0O00oo0_O0_. = A_0;
			this.o0.0O00oo0_O0_. = A_1;
		}

		// Token: 0x17000122 RID: 290
		// (get) Token: 0x060002AC RID: 684 RVA: 0x00005E42 File Offset: 0x00004042
		// (set) Token: 0x060002AD RID: 685 RVA: 0x00005E4A File Offset: 0x0000404A
		public string Name
		{
			get
			{
				return this.o0.0O00oo0_O0_.;
			}
			set
			{
				this.o0.0O00oo0_O0_. = value;
			}
		}

		// Token: 0x060002AE RID: 686 RVA: 0x00005E53 File Offset: 0x00004053
		public double <<EMPTY_NAME>>()
		{
			return this.o0.0O00oo0_O0_.;
		}

		// Token: 0x060002AF RID: 687 RVA: 0x00005E5B File Offset: 0x0000405B
		public void <<EMPTY_NAME>>(double A_0)
		{
			this.o0.0O00oo0_O0_. = A_0;
		}

		// Token: 0x060002B0 RID: 688 RVA: 0x00005E64 File Offset: 0x00004064
		public int <<EMPTY_NAME>>(object A_0)
		{
			double num = ((o00Oo_O0_o)A_0).o0.0O00oo0_O0_.;
			int result;
			if (num == this.o0.0O00oo0_O0_.)
			{
				string strB = ((o00Oo_O0_o)A_0).o0.0O00oo0_O0_.;
				result = string.Compare(this.o0.0O00oo0_O0_., strB);
			}
			else if (num > this.o0.0O00oo0_O0_.)
			{
				result = -1;
			}
			else
			{
				result = 1;
			}
			return result;
		}

		// Token: 0x04000066 RID: 102
		private double <<EMPTY_NAME>>;

		// Token: 0x04000067 RID: 103
		private string <<EMPTY_NAME>>;
	}
}
