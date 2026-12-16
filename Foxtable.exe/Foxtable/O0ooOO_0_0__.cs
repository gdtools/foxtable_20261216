using System;
using System.Collections.Generic;
using System.ComponentModel;

namespace Foxtable
{
	// Token: 0x020004DB RID: 1243
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class O0ooOO_0_0__ : Oo_O0_O_
	{
		// Token: 0x060051A3 RID: 20899 RVA: 0x00245A7C File Offset: 0x00243C7C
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

		// Token: 0x060051A4 RID: 20900 RVA: 0x00245B1E File Offset: 0x00243D1E
		public void <<EMPTY_NAME>>()
		{
			this.oO_0OO0.0OO0.();
		}

		// Token: 0x060051A5 RID: 20901 RVA: 0x00245B28 File Offset: 0x00243D28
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

		// Token: 0x0400218E RID: 8590
		private Table <<EMPTY_NAME>>;

		// Token: 0x0400218F RID: 8591
		private Dictionary<string, int> <<EMPTY_NAME>>;
	}
}
