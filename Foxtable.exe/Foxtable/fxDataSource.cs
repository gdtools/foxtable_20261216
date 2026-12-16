using System;
using System.Collections.Generic;
using System.Data;
using System.Windows.Forms;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x02000248 RID: 584
	public class fxDataSource : DataTable
	{
		// Token: 0x06001BE4 RID: 7140 RVA: 0x000C37FD File Offset: 0x000C19FD
		public void Combine(string LeftCol, fxDataSource RightTable, string RightCol)
		{
			OooOOoOOo.O_.OOOo.(this, LeftCol, RightTable, RightCol);
		}

		// Token: 0x06001BE5 RID: 7141 RVA: 0x000C3808 File Offset: 0x000C1A08
		public void Combine(string[] LeftCol, fxDataSource RightTable, string[] RightCol)
		{
			OooOOoOOo.oooOoo.Oo.(this, LeftCol, RightTable, RightCol);
		}

		// Token: 0x06001BE6 RID: 7142 RVA: 0x000C3813 File Offset: 0x000C1A13
		public void Union(fxDataSource DataTable2)
		{
			base.Merge(DataTable2, false, MissingSchemaAction.Ignore);
		}

		// Token: 0x06001BE7 RID: 7143 RVA: 0x000C381E File Offset: 0x000C1A1E
		public DataTable ConvetToDataTable()
		{
			DataTable dataTable = new DataTable(this, null, null, "", O00O0_oo_.O_._0o_Oo0.());
			dataTable.Oo0O._.();
			return dataTable;
		}

		// Token: 0x06001BE8 RID: 7144 RVA: 0x000C3838 File Offset: 0x000C1A38
		public void Show(string TableName, string TableCaption = "")
		{
			string left = OO_00oOO.MainTable.Name;
			if (OO_00oOO.DataTables.Contains(TableName))
			{
				if (OO_00oOO.DataTables[TableName].AddByCode)
				{
					OO_00oOO.DataTables.Delete(TableName);
				}
				if (OO_00oOO.DataTables.Contains(TableName))
				{
					MessageBox.Show("表" + TableName + "已经存在！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
					return;
				}
			}
			base.TableName = TableName;
			O00O0_oo_.o0._OO.().Tables.Add(this);
			OO_00oOO.DataTables.oO._Oo.(new DataTable(this, null, null, TableName, O00O0_oo_.O_._0o_Oo0.()));
			OO_00oOO.DataTables[TableName].Oo0O._.();
			OO_00oOO.DataTables[TableName].AddByCode = true;
			OO_00oOO.DataTables[TableName].Caption = TableCaption;
			DataTable dataTable = OO_00oOO.DataTables[TableName];
			try
			{
				foreach (DataCol dataCol in dataTable.DataCols)
				{
					if (Operators.CompareString(dataCol.BaseColumn.Caption, "", true) > 0)
					{
						dataCol.Caption = dataCol.BaseColumn.Caption;
						dataCol.BaseColumn.Caption = "";
					}
				}
			}
			finally
			{
				IEnumerator<DataCol> enumerator;
				if (enumerator != null)
				{
					enumerator.Dispose();
				}
			}
			new OOOoO__0_o0(O00O0_oo_.o.0_o0.(), this);
			OO_00oOO.Tables.o0Oo._0o.(O00O0_oo_.o.0_o0.()[TableName]);
			Main.O0.oOO00..O.0o_Oo0__.(TableName, true, false);
			if (Operators.CompareString(left, TableName, true) == 0)
			{
				OO_00oOO.MainTable = OO_00oOO.Tables[TableName];
			}
		}

		// Token: 0x06001BE9 RID: 7145 RVA: 0x000C39D0 File Offset: 0x000C1BD0
		public DataTable ToDataTable()
		{
			DataTable dataTable = new DataTable(this, null, null, "", null);
			dataTable.Oo0O._.();
			try
			{
				foreach (DataCol dataCol in dataTable.DataCols)
				{
					if (Operators.CompareString(dataCol.BaseColumn.Caption, "", true) > 0)
					{
						dataCol.Caption = dataCol.BaseColumn.Caption;
						dataCol.BaseColumn.Caption = "";
					}
				}
			}
			finally
			{
				IEnumerator<DataCol> enumerator;
				if (enumerator != null)
				{
					enumerator.Dispose();
				}
			}
			return dataTable;
		}

		// Token: 0x04000BC9 RID: 3017
		internal GroupTableBuilder <<EMPTY_NAME>>;

		// Token: 0x04000BCA RID: 3018
		internal CrossTableBuilder <<EMPTY_NAME>>;
	}
}
