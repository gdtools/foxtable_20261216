using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Runtime.CompilerServices;

namespace Foxtable
{
	// Token: 0x0200008A RID: 138
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class O_0o_O : IComparer<DataRow>
	{
		// Token: 0x06000510 RID: 1296 RVA: 0x0001CCC2 File Offset: 0x0001AEC2
		public O_0o_O(string A_0, bool A_1)
		{
			this.O_.oO0_0oOOOOO. = A_0;
			this.O_.oO0_0oOOOOO. = A_1;
		}

		// Token: 0x06000511 RID: 1297 RVA: 0x0001CCD8 File Offset: 0x0001AED8
		private int <<EMPTY_NAME>>(DataRow A_0, DataRow A_1)
		{
			int num = 0;
			int result;
			if (A_0.IsNull(this.O_.oO0_0oOOOOO.) && A_1.IsNull(this.O_.oO0_0oOOOOO.))
			{
				result = -1;
			}
			else
			{
				if (A_0.IsNull(this.O_.oO0_0oOOOOO.) || A_1.IsNull(this.O_.oO0_0oOOOOO.))
				{
					if (!A_0.IsNull(this.O_.oO0_0oOOOOO.))
					{
						num = 1;
					}
					else if (!A_1.IsNull(this.O_.oO0_0oOOOOO.))
					{
						num = -1;
					}
				}
				else
				{
					num = Comparer.DefaultInvariant.Compare(RuntimeHelpers.GetObjectValue(A_0[this.O_.oO0_0oOOOOO.]), RuntimeHelpers.GetObjectValue(A_1[this.O_.oO0_0oOOOOO.]));
				}
				if (!this.O_.oO0_0oOOOOO.)
				{
					result = num;
				}
				else
				{
					result = -num;
				}
			}
			return result;
		}

		// Token: 0x06000512 RID: 1298 RVA: 0x0001CD84 File Offset: 0x0001AF84
		public int <<EMPTY_NAME>>(DataRow A_0, DataRow A_1)
		{
			int result;
			if (A_0 == null || A_1 == null)
			{
				if (A_0 != null)
				{
					result = 1;
				}
				else if (A_1 != null)
				{
					result = -1;
				}
				else
				{
					result = 0;
				}
			}
			else
			{
				result = this.O_.oO0_0oOOOOO.(A_0, A_1);
			}
			return result;
		}

		// Token: 0x04000115 RID: 277
		private string <<EMPTY_NAME>>;

		// Token: 0x04000116 RID: 278
		private bool <<EMPTY_NAME>>;
	}
}
