using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x020000A1 RID: 161
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class O0o_0
	{
		// Token: 0x060005FA RID: 1530 RVA: 0x0001FBDC File Offset: 0x0001DDDC
		[CompilerGenerated]
		public AggregateType <<EMPTY_NAME>>()
		{
			return this.oo__oO_0.O.;
		}

		// Token: 0x060005FB RID: 1531 RVA: 0x0001FBE4 File Offset: 0x0001DDE4
		[CompilerGenerated]
		public void <<EMPTY_NAME>>(AggregateType A_0)
		{
			this.oo__oO_0.O. = A_0;
		}

		// Token: 0x060005FC RID: 1532 RVA: 0x0001FBED File Offset: 0x0001DDED
		[CompilerGenerated]
		public string <<EMPTY_NAME>>()
		{
			return this.oo__oO_0.O.;
		}

		// Token: 0x060005FD RID: 1533 RVA: 0x0001FBF5 File Offset: 0x0001DDF5
		[CompilerGenerated]
		public void <<EMPTY_NAME>>(string A_0)
		{
			this.oo__oO_0.O. = A_0;
		}

		// Token: 0x060005FE RID: 1534 RVA: 0x0001FBFE File Offset: 0x0001DDFE
		[CompilerGenerated]
		public AggregateRange <<EMPTY_NAME>>()
		{
			return this.oo__oO_0.O.;
		}

		// Token: 0x060005FF RID: 1535 RVA: 0x0001FC06 File Offset: 0x0001DE06
		[CompilerGenerated]
		public void <<EMPTY_NAME>>(AggregateRange A_0)
		{
			this.oo__oO_0.O. = A_0;
		}

		// Token: 0x06000600 RID: 1536 RVA: 0x0001FC10 File Offset: 0x0001DE10
		public string <<EMPTY_NAME>>()
		{
			string result;
			if (Operators.CompareString(this.OO__o.O., "", true) == 0)
			{
				result = this.O_._0o0oo_Oo.();
			}
			else
			{
				result = this.OO__o.O.;
			}
			return result;
		}

		// Token: 0x06000601 RID: 1537 RVA: 0x0001FC41 File Offset: 0x0001DE41
		public void <<EMPTY_NAME>>(string A_0)
		{
			this.OO__o.O. = A_0;
		}

		// Token: 0x06000602 RID: 1538 RVA: 0x0001FC4A File Offset: 0x0001DE4A
		public O0o_0(string A_0) : this(A_0, A_0)
		{
		}

		// Token: 0x06000603 RID: 1539 RVA: 0x0001FC54 File Offset: 0x0001DE54
		public O0o_0(string A_0, string A_1) : this(A_0, A_1, AggregateRange.Both)
		{
		}

		// Token: 0x06000604 RID: 1540 RVA: 0x0001FC5F File Offset: 0x0001DE5F
		public O0o_0(string A_0, string A_1, AggregateRange A_2) : this(A_0, A_1, A_2, AggregateType.Sum)
		{
		}

		// Token: 0x06000605 RID: 1541 RVA: 0x0001FC6B File Offset: 0x0001DE6B
		public O0o_0(string A_0, string A_1, AggregateRange A_2, AggregateType A_3)
		{
			this.O_._0o0oo_Oo.(AggregateType.Sum);
			this.O_._0o0oo_Oo.(AggregateRange.Both);
			this.O_O0o._O.(A_0);
			this.O_._0o0oo_Oo.(A_1);
			this.O_._0o0oo_Oo.(A_2);
			this.O_._0o0oo_Oo.(A_3);
		}

		// Token: 0x06000606 RID: 1542 RVA: 0x0001FC9E File Offset: 0x0001DE9E
		public O0o_0(bool A_0, string A_1) : this(true, A_1, AggregateRange.Both)
		{
		}

		// Token: 0x06000607 RID: 1543 RVA: 0x0001FCA9 File Offset: 0x0001DEA9
		public O0o_0(bool A_0, string A_1, AggregateRange A_2)
		{
			this.O_._0o0oo_Oo.(AggregateType.Sum);
			this.O_._0o0oo_Oo.(AggregateRange.Both);
			this.O_._0o0oo_Oo.(A_1);
			this.O_._0o0oo_Oo.(AggregateType.Count);
			this.O_._0o0oo_Oo.(A_2);
		}

		// Token: 0x04000180 RID: 384
		[CompilerGenerated]
		private AggregateType <<EMPTY_NAME>>;

		// Token: 0x04000181 RID: 385
		[CompilerGenerated]
		private string <<EMPTY_NAME>>;

		// Token: 0x04000182 RID: 386
		[CompilerGenerated]
		private AggregateRange <<EMPTY_NAME>>;

		// Token: 0x04000183 RID: 387
		private string <<EMPTY_NAME>>;
	}
}
