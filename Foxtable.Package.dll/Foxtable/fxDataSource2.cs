using System;
using System.ComponentModel;
using System.Data;
using System.Runtime.InteropServices;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x02000090 RID: 144
	[EditorBrowsable(EditorBrowsableState.Never)]
	[ComVisible(true)]
	public class fxDataSource2
	{
		// Token: 0x0600055C RID: 1372 RVA: 0x0001D173 File Offset: 0x0001B373
		public fxDataSource2(fxDataSource A_0)
		{
			this.oO.oO_0Oo. = A_0;
		}

		// Token: 0x1700015C RID: 348
		// (get) Token: 0x0600055D RID: 1373 RVA: 0x0001D182 File Offset: 0x0001B382
		internal fxDataSource DataSource
		{
			get
			{
				return this.oO.oO_0Oo.;
			}
		}

		// Token: 0x0600055E RID: 1374 RVA: 0x0001D18C File Offset: 0x0001B38C
		public void Combine(params object[] args)
		{
			if (args[0] is string)
			{
				this.Combine(Conversions.ToString(args[0]), (fxDataSource2)args[1], Conversions.ToString(args[2]));
				return;
			}
			if (args[0] is string[])
			{
				string[] leftCol = O0_0_O__.oO_0.o0o0o.((object[])args[0]);
				string[] rightCol = O0_0_O__.oO_0.o0o0o.((object[])args[2]);
				this.Combine(leftCol, (fxDataSource2)args[1], rightCol);
			}
		}

		// Token: 0x0600055F RID: 1375 RVA: 0x0001D1F8 File Offset: 0x0001B3F8
		public void Combine(string LeftCol, fxDataSource2 RightTable, string RightCol)
		{
			OooOOoOOo.O_.OOOo.(this.oO.oO_0Oo., LeftCol, RightTable.DataSource, RightCol);
		}

		// Token: 0x06000560 RID: 1376 RVA: 0x0001D20D File Offset: 0x0001B40D
		public void Combine(string[] LeftCol, fxDataSource2 RightTable, string[] RightCol)
		{
			OooOOoOOo.oooOoo.Oo.(this.oO.oO_0Oo., LeftCol, RightTable.DataSource, RightCol);
		}

		// Token: 0x06000561 RID: 1377 RVA: 0x0001D222 File Offset: 0x0001B422
		public void Union(fxDataSource2 DataTable2)
		{
			this.oO.oO_0Oo..Merge(DataTable2.DataSource, false, MissingSchemaAction.Ignore);
		}

		// Token: 0x06000562 RID: 1378 RVA: 0x0001D237 File Offset: 0x0001B437
		public DataTable ConvetToDataTable()
		{
			return this.oO.oO_0Oo..ConvetToDataTable();
		}

		// Token: 0x06000563 RID: 1379 RVA: 0x0001D244 File Offset: 0x0001B444
		public void Show(string TableName, string TableCaption = "")
		{
			this.oO.oO_0Oo..Show(TableName, TableCaption);
		}

		// Token: 0x06000564 RID: 1380 RVA: 0x0001D253 File Offset: 0x0001B453
		public DataTable ToDataTable()
		{
			return this.oO.oO_0Oo..ToDataTable();
		}

		// Token: 0x04000137 RID: 311
		private fxDataSource <<EMPTY_NAME>>;
	}
}
