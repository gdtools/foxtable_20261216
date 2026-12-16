using System;
using System.ComponentModel;
using System.Data;
using System.Runtime.CompilerServices;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x02000091 RID: 145
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class o0_0_0oO
	{
		// Token: 0x06000565 RID: 1381 RVA: 0x0001D260 File Offset: 0x0001B460
		[CompilerGenerated]
		public DataTable <<EMPTY_NAME>>()
		{
			return this.o0oO.00_Oo_o.;
		}

		// Token: 0x06000566 RID: 1382 RVA: 0x0001D268 File Offset: 0x0001B468
		[CompilerGenerated]
		public void <<EMPTY_NAME>>(DataTable A_0)
		{
			this.o0oO.00_Oo_o. = A_0;
		}

		// Token: 0x06000567 RID: 1383 RVA: 0x0001D271 File Offset: 0x0001B471
		[CompilerGenerated]
		public string <<EMPTY_NAME>>()
		{
			return this.o0oO.00_Oo_o.;
		}

		// Token: 0x06000568 RID: 1384 RVA: 0x0001D279 File Offset: 0x0001B479
		[CompilerGenerated]
		public void <<EMPTY_NAME>>(string A_0)
		{
			this.o0oO.00_Oo_o. = A_0;
		}

		// Token: 0x06000569 RID: 1385 RVA: 0x0001D282 File Offset: 0x0001B482
		[CompilerGenerated]
		public string <<EMPTY_NAME>>()
		{
			return this.o_00o._ooo_.;
		}

		// Token: 0x0600056A RID: 1386 RVA: 0x0001D28A File Offset: 0x0001B48A
		[CompilerGenerated]
		public void <<EMPTY_NAME>>(string A_0)
		{
			this.o_00o._ooo_. = A_0;
		}

		// Token: 0x0600056B RID: 1387 RVA: 0x0001D293 File Offset: 0x0001B493
		[CompilerGenerated]
		public string <<EMPTY_NAME>>()
		{
			return this.Oo0.__o.;
		}

		// Token: 0x0600056C RID: 1388 RVA: 0x0001D29B File Offset: 0x0001B49B
		[CompilerGenerated]
		public void <<EMPTY_NAME>>(string A_0)
		{
			this.Oo0.__o. = A_0;
		}

		// Token: 0x0600056D RID: 1389 RVA: 0x0001D2A4 File Offset: 0x0001B4A4
		[CompilerGenerated]
		public bool <<EMPTY_NAME>>()
		{
			return this.o0oO.00_Oo_o.;
		}

		// Token: 0x0600056E RID: 1390 RVA: 0x0001D2AC File Offset: 0x0001B4AC
		[CompilerGenerated]
		public void <<EMPTY_NAME>>(bool A_0)
		{
			this.o0oO.00_Oo_o. = A_0;
		}

		// Token: 0x0600056F RID: 1391 RVA: 0x0001D2B5 File Offset: 0x0001B4B5
		public DataView <<EMPTY_NAME>>()
		{
			if (this.o0oO.00_Oo_o. == null)
			{
				this.o0oO.00_Oo_o. = new DataView(this.o__O_0.O_OOo.().BaseTable, "", this.oo0oO0.__00O.(), DataViewRowState.CurrentRows);
			}
			return this.o0oO.00_Oo_o.;
		}

		// Token: 0x06000570 RID: 1392 RVA: 0x0001D2E8 File Offset: 0x0001B4E8
		internal o0_0_0oO(DataTable A_0, string A_1, string A_2, string A_3)
		{
			this.o__O_0.O_OOo.(false);
			this.o__O_0.O_OOo.(A_0);
			this.o__O_0.O_OOo.(A_1);
			this.Oo0.__o.(A_2);
			this.oOoO_oO.O.(A_3);
		}

		// Token: 0x06000571 RID: 1393 RVA: 0x0001D314 File Offset: 0x0001B514
		public string <<EMPTY_NAME>>()
		{
			string result;
			if (Operators.CompareString(this.oOoO_oO.O.(), "", true) > 0)
			{
				result = this.oOoO_oO.O.();
			}
			else
			{
				if (!this.o__O_0.O_OOo.())
				{
					throw new Exception("未指定扩展列名称！");
				}
				result = this.oOoo.0O_.();
			}
			return result;
		}

		// Token: 0x04000138 RID: 312
		[CompilerGenerated]
		private DataTable <<EMPTY_NAME>>;

		// Token: 0x04000139 RID: 313
		[CompilerGenerated]
		private string <<EMPTY_NAME>>;

		// Token: 0x0400013A RID: 314
		[CompilerGenerated]
		private string <<EMPTY_NAME>>;

		// Token: 0x0400013B RID: 315
		[CompilerGenerated]
		private string <<EMPTY_NAME>>;

		// Token: 0x0400013C RID: 316
		[CompilerGenerated]
		private bool <<EMPTY_NAME>>;

		// Token: 0x0400013D RID: 317
		private DataView <<EMPTY_NAME>>;
	}
}
