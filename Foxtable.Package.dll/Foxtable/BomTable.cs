using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x0200008B RID: 139
	[ComVisible(true)]
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class BomTable
	{
		// Token: 0x1700013A RID: 314
		// (get) Token: 0x06000514 RID: 1300 RVA: 0x0001CDBB File Offset: 0x0001AFBB
		// (set) Token: 0x06000515 RID: 1301 RVA: 0x0001CDC3 File Offset: 0x0001AFC3
		public DataTable DataTable { get; set; }

		// Token: 0x1700013B RID: 315
		// (get) Token: 0x06000516 RID: 1302 RVA: 0x0001CDCC File Offset: 0x0001AFCC
		// (set) Token: 0x06000517 RID: 1303 RVA: 0x0001CDD4 File Offset: 0x0001AFD4
		public string ParentCol { get; set; }

		// Token: 0x1700013C RID: 316
		// (get) Token: 0x06000518 RID: 1304 RVA: 0x0001CDDD File Offset: 0x0001AFDD
		// (set) Token: 0x06000519 RID: 1305 RVA: 0x0001CDE5 File Offset: 0x0001AFE5
		public string PathCol { get; set; }

		// Token: 0x1700013D RID: 317
		// (get) Token: 0x0600051A RID: 1306 RVA: 0x0001CDEE File Offset: 0x0001AFEE
		// (set) Token: 0x0600051B RID: 1307 RVA: 0x0001CDFB File Offset: 0x0001AFFB
		public string Separator
		{
			get
			{
				return Conversions.ToString(this.Separator2);
			}
			set
			{
				if (value.Length > 0)
				{
					this.Separator2 = value[0];
				}
			}
		}

		// Token: 0x1700013E RID: 318
		// (get) Token: 0x0600051C RID: 1308 RVA: 0x0001CE13 File Offset: 0x0001B013
		// (set) Token: 0x0600051D RID: 1309 RVA: 0x0001CE1B File Offset: 0x0001B01B
		internal char Separator2 { get; set; }

		// Token: 0x1700013F RID: 319
		// (get) Token: 0x0600051E RID: 1310 RVA: 0x0001CE24 File Offset: 0x0001B024
		// (set) Token: 0x0600051F RID: 1311 RVA: 0x0001CE78 File Offset: 0x0001B078
		public object[] Lengths
		{
			get
			{
				List<object> list = new List<object>();
				if (this.lengths2 != null && this.lengths2.Length > 0)
				{
					foreach (int num in this.lengths2)
					{
						list.Add(num);
					}
				}
				return list.ToArray();
			}
			set
			{
				List<int> list = new List<int>();
				checked
				{
					for (int i = 0; i < value.Length; i++)
					{
						object objectValue = RuntimeHelpers.GetObjectValue(value[i]);
						if (objectValue is int)
						{
							list.Add(Conversions.ToInteger(objectValue));
						}
					}
					this.lengths2 = list.ToArray();
				}
			}
		}

		// Token: 0x17000140 RID: 320
		// (get) Token: 0x06000520 RID: 1312 RVA: 0x0001CEC4 File Offset: 0x0001B0C4
		// (set) Token: 0x06000521 RID: 1313 RVA: 0x0001CECC File Offset: 0x0001B0CC
		internal int[] lengths2 { get; set; }

		// Token: 0x17000141 RID: 321
		// (get) Token: 0x06000522 RID: 1314 RVA: 0x0001CED5 File Offset: 0x0001B0D5
		// (set) Token: 0x06000523 RID: 1315 RVA: 0x0001CEDD File Offset: 0x0001B0DD
		public string MaterialCol { get; set; }

		// Token: 0x17000142 RID: 322
		// (get) Token: 0x06000524 RID: 1316 RVA: 0x0001CEE6 File Offset: 0x0001B0E6
		// (set) Token: 0x06000525 RID: 1317 RVA: 0x0001CEEE File Offset: 0x0001B0EE
		public string QuantityCol { get; set; }

		// Token: 0x04000117 RID: 279
		[CompilerGenerated]
		private DataTable <<EMPTY_NAME>>;

		// Token: 0x04000118 RID: 280
		[CompilerGenerated]
		private string <<EMPTY_NAME>>;

		// Token: 0x04000119 RID: 281
		[CompilerGenerated]
		private string <<EMPTY_NAME>>;

		// Token: 0x0400011A RID: 282
		[CompilerGenerated]
		private char <<EMPTY_NAME>>;

		// Token: 0x0400011B RID: 283
		[CompilerGenerated]
		private int[] <<EMPTY_NAME>>;

		// Token: 0x0400011C RID: 284
		[CompilerGenerated]
		private string <<EMPTY_NAME>>;

		// Token: 0x0400011D RID: 285
		[CompilerGenerated]
		private string <<EMPTY_NAME>>;
	}
}
