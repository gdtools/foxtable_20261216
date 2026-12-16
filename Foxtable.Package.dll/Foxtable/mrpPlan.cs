using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.InteropServices;

namespace Foxtable
{
	// Token: 0x02000093 RID: 147
	[ComVisible(true)]
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class mrpPlan
	{
		// Token: 0x06000578 RID: 1400 RVA: 0x0001D3B4 File Offset: 0x0001B5B4
		public mrpPlan()
		{
			this.oOO_oO.o0. = new Dictionary<string, double>();
		}

		// Token: 0x06000579 RID: 1401 RVA: 0x0001D3C7 File Offset: 0x0001B5C7
		public void Add(string key, double Value)
		{
			this.oOO_oO.o0..Add(key, Value);
		}

		// Token: 0x1700015E RID: 350
		// (get) Token: 0x0600057A RID: 1402 RVA: 0x0001D3D6 File Offset: 0x0001B5D6
		public IEnumerable<string> Keys
		{
			get
			{
				return this.oOO_oO.o0..Keys;
			}
		}

		// Token: 0x1700015F RID: 351
		public double this[string A_0]
		{
			get
			{
				return this.oOO_oO.o0.[A_0];
			}
			set
			{
				this.oOO_oO.o0.[A_0] = value;
			}
		}

		// Token: 0x17000160 RID: 352
		// (get) Token: 0x0600057D RID: 1405 RVA: 0x0001D400 File Offset: 0x0001B600
		public int Count
		{
			get
			{
				return this.oOO_oO.o0..Count;
			}
		}

		// Token: 0x0400013F RID: 319
		private Dictionary<string, double> <<EMPTY_NAME>>;
	}
}
