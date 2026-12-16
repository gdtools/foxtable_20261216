using System;
using System.Collections.Generic;
using System.ComponentModel;

namespace Foxtable
{
	// Token: 0x020004C8 RID: 1224
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class O0ooOO_0_0__ : Oo_O0_O_
	{
		// Token: 0x06004EB9 RID: 20153 RVA: 0x0020A1F4 File Offset: 0x002083F4
		public O0ooOO_0_0__(Table A_0)
		{
			this.oO_0OO0.0OO0. = new Dictionary<string, int>();
			this.oO_0OO0.0OO0. = A_0;
			oO0__0Oo0 oO0__0Oo = this.oO_0OO0.0OO0..foxGrid;
			int @fixed = oO0__0Oo.Cols.Fixed;
			int num = oO0__0Oo.Cols.Count - 1;
			for (int i = @fixed; i <= num; i++)
			{
				if (!this.oO_0OO0.0OO0..ContainsKey(oO0__0Oo.Cols[i].Name))
				{
					this.oO_0OO0.0OO0..Add(oO0__0Oo.Cols[i].Name, oO0__0Oo.Cols[i].Width);
				}
			}
		}

		// Token: 0x06004EBA RID: 20154 RVA: 0x0020A296 File Offset: 0x00208496
		public void <<EMPTY_NAME>>()
		{
			this.oO_0OO0.0OO0.();
		}

		// Token: 0x06004EBB RID: 20155 RVA: 0x0020A2A0 File Offset: 0x002084A0
		public void <<EMPTY_NAME>>()
		{
			oO0__0Oo0 oO0__0Oo = this.oO_0OO0.0OO0..foxGrid;
			Dictionary<string, int> dictionary = new Dictionary<string, int>();
			int @fixed = oO0__0Oo.Cols.Fixed;
			int num = oO0__0Oo.Cols.Count - 1;
			for (int i = @fixed; i <= num; i++)
			{
				dictionary.Add(oO0__0Oo.Cols[i].Name, oO0__0Oo.Cols[i].Width);
			}
			int fixed2 = oO0__0Oo.Cols.Fixed;
			int num2 = oO0__0Oo.Cols.Count - 1;
			for (int j = fixed2; j <= num2; j++)
			{
				if (this.oO_0OO0.0OO0..ContainsKey(oO0__0Oo.Cols[j].Name))
				{
					oO0__0Oo.Cols[j].Width = this.oO_0OO0.0OO0.[oO0__0Oo.Cols[j].Name];
				}
			}
			this.oO_0OO0.0OO0..Clear();
			try
			{
				foreach (string key in dictionary.Keys)
				{
					this.oO_0OO0.0OO0..Add(key, dictionary[key]);
				}
			}
			finally
			{
				Dictionary<string, int>.KeyCollection.Enumerator enumerator;
				((IDisposable)enumerator).Dispose();
			}
		}

		// Token: 0x0400209C RID: 8348
		private Table <<EMPTY_NAME>>;

		// Token: 0x0400209D RID: 8349
		private Dictionary<string, int> <<EMPTY_NAME>>;
	}
}
