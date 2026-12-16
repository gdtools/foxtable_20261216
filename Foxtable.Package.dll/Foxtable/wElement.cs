using System;
using System.ComponentModel;

namespace Foxtable
{
	// Token: 0x02000200 RID: 512
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class wElement
	{
		// Token: 0x06001872 RID: 6258 RVA: 0x0009FE1C File Offset: 0x0009E01C
		internal wElement(string A_0, string A_1)
		{
			this.O00O.__. = A_0.ToLower();
			this.oo.__ooO. = A_1.ToLower();
		}

		// Token: 0x1700055B RID: 1371
		// (get) Token: 0x06001873 RID: 6259 RVA: 0x0009FE3C File Offset: 0x0009E03C
		public string PID
		{
			get
			{
				return this.O00O.__.;
			}
		}

		// Token: 0x1700055C RID: 1372
		// (get) Token: 0x06001874 RID: 6260 RVA: 0x0009FE44 File Offset: 0x0009E044
		public string ID
		{
			get
			{
				return this.oo.__ooO.;
			}
		}

		// Token: 0x1700055D RID: 1373
		// (get) Token: 0x06001875 RID: 6261 RVA: 0x0009FE4C File Offset: 0x0009E04C
		// (set) Token: 0x06001876 RID: 6262 RVA: 0x0009FE54 File Offset: 0x0009E054
		[o_00__("A0056")]
		public string Class
		{
			get
			{
				return this.oO._O_OooO.;
			}
			set
			{
				this.oO._O_OooO. = value;
			}
		}

		// Token: 0x1700055E RID: 1374
		// (get) Token: 0x06001877 RID: 6263 RVA: 0x0009FE5D File Offset: 0x0009E05D
		// (set) Token: 0x06001878 RID: 6264 RVA: 0x0009FE65 File Offset: 0x0009E065
		[o_00__("A0056")]
		public string Attribute
		{
			get
			{
				return this.O_0_O_O.o.;
			}
			set
			{
				this.O_0_O_O.o. = value;
			}
		}

		// Token: 0x04000A3D RID: 2621
		private string <<EMPTY_NAME>>;

		// Token: 0x04000A3E RID: 2622
		private string <<EMPTY_NAME>>;

		// Token: 0x04000A3F RID: 2623
		private string <<EMPTY_NAME>>;

		// Token: 0x04000A40 RID: 2624
		private string <<EMPTY_NAME>>;

		// Token: 0x04000A41 RID: 2625
		internal bool <<EMPTY_NAME>>;
	}
}
