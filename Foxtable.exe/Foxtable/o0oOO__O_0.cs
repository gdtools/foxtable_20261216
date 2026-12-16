using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.OleDb;
using System.IO;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x02000200 RID: 512
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class o0oOO__O_0
	{
		// Token: 0x060019A1 RID: 6561 RVA: 0x000B6EF0 File Offset: 0x000B50F0
		internal o0oOO__O_0(RequestEventArgs A_0, string A_1, string A_2, bool A_3)
		{
			this.o_0Oo0_oo.o0. = A_0;
			this.O0.00. = A_1;
			this.oO_o0000O.O_0o. = A_2;
			this.o_0Oo0_oo.o0. = A_3;
		}

		// Token: 0x060019A2 RID: 6562 RVA: 0x000B6F15 File Offset: 0x000B5115
		public o0oOO__O_0(DataTable A_0, RequestEventArgs A_1)
		{
			this.oO_o0000O.O_0o. = A_0;
			this.o_0Oo0_oo.o0. = A_1;
		}

		// Token: 0x060019A3 RID: 6563 RVA: 0x000B6F2C File Offset: 0x000B512C
		internal void <<EMPTY_NAME>>(object A_0)
		{
			OleDbConnection oleDbConnection = null;
			if (Operators.CompareString(this.oO_o0000O.O_0o., "", true) > 0)
			{
				if (O00O0_oo_.O.o0o_.().ContainsKey(this.oO_o0000O.O_0o.))
				{
					oleDbConnection = O00O0_oo_.O.o0o_.()[this.oO_o0000O.O_0o.];
				}
				else
				{
					try
					{
						foreach (string text in O00O0_oo_.O.o0o_.().Keys)
						{
							if (Operators.CompareString(text, this.oO_o0000O.O_0o., true) == 0)
							{
								oleDbConnection = O00O0_oo_.O.o0o_.()[text];
							}
						}
					}
					finally
					{
						Dictionary<string, OleDbConnection>.KeyCollection.Enumerator enumerator;
						((IDisposable)enumerator).Dispose();
					}
				}
				if (oleDbConnection == null)
				{
					return;
				}
			}
			else
			{
				oleDbConnection = O00O0_oo_.O_._0o_Oo0.();
			}
			OleDbConnection oleDbConnection2 = oleDbConnection;
			oleDbConnection2 = new OleDbConnection(oleDbConnection.ConnectionString);
			OleDbDataAdapter oleDbDataAdapter = new OleDbDataAdapter(this.O0.00., oleDbConnection2);
			DataTable dataTable = new DataTable();
			dataTable.TableName = "temp";
			try
			{
				if (!this.o_0Oo0_oo.o0..PostValues.ContainsKey("IgnoreSchema") || this.o_0Oo0_oo.o0.)
				{
					oleDbDataAdapter.FillSchema(dataTable, SchemaType.Source);
					if (this.o_0Oo0_oo.o0. && dataTable.PrimaryKey.Length == 0)
					{
						this.o_0Oo0_oo.o0..AppendCookie("Error", "Select语句不包括主键，无法生成可更新DataTable！");
						this.o_0Oo0_oo.o0..Response.OutputStream.Close();
						this.o_0Oo0_oo.o0..Response.Close();
						this.o_0Oo0_oo.o0..Response.Abort();
						return;
					}
				}
				oleDbDataAdapter.Fill(dataTable);
			}
			catch (Exception ex)
			{
				this.o_0Oo0_oo.o0..AppendCookie("Error", ex.Message);
				this.o_0Oo0_oo.o0..Response.OutputStream.Close();
				this.o_0Oo0_oo.o0..Response.Close();
				this.o_0Oo0_oo.o0..Response.Abort();
				return;
			}
			DataSet dataSet = new DataSet();
			dataSet.Tables.Add(dataTable);
			if (this.o_0Oo0_oo.o0.)
			{
				string str = OooOOoOOo.o._0_0o_.(this.O0.00.);
				List<string> list = new List<string>();
				oleDbDataAdapter = new OleDbDataAdapter("Select * From " + str, oleDbConnection2);
				DataTable dataTable2 = new DataTable();
				oleDbDataAdapter.FillSchema(dataTable2, SchemaType.Source);
				try
				{
					foreach (object obj in dataTable2.Columns)
					{
						DataColumn dataColumn = (DataColumn)obj;
						list.Add(dataColumn.ColumnName.ToLower());
					}
				}
				finally
				{
					IEnumerator enumerator2;
					if (enumerator2 is IDisposable)
					{
						(enumerator2 as IDisposable).Dispose();
					}
				}
				DataTable dataTable3 = new DataTable();
				dataTable3.Columns.Add("Name", typeof(string));
				dataTable3.Columns.Add("Value", typeof(string));
				DataRow dataRow = dataTable3.NewRow();
				dataRow["Name"] = "UpdateColumns";
				dataRow["Value"] = string.Join("|", list.ToArray());
				dataTable3.Rows.Add(dataRow);
				dataTable3.AcceptChanges();
				dataSet.Tables.Add(dataTable3);
			}
			MemoryStream memoryStream = new MemoryStream();
			dataSet.WriteXml(memoryStream, XmlWriteMode.WriteSchema);
			oleDbConnection2.Close();
			dataSet.Tables.Clear();
			dataSet.Dispose();
			dataTable.Dispose();
			oleDbDataAdapter.Dispose();
			memoryStream.Position = 0L;
			new oo_0oOO00(memoryStream, this.o_0Oo0_oo.o0..Response).oO0o0_oo.O0oo0.(null);
		}

		// Token: 0x060019A4 RID: 6564 RVA: 0x000B72B0 File Offset: 0x000B54B0
		public void <<EMPTY_NAME>>(object A_0)
		{
			MemoryStream memoryStream = new MemoryStream();
			if (Operators.CompareString(this.oO_o0000O.O_0o..TableName, "", true) == 0)
			{
				this.oO_o0000O.O_0o..TableName = "TempDataTable";
			}
			if (this.oO_o0000O.O_0o..Rows.Count == 0)
			{
				this.oO_o0000O.O_0o..WriteXmlSchema(memoryStream);
			}
			else
			{
				this.oO_o0000O.O_0o..WriteXml(memoryStream, XmlWriteMode.WriteSchema);
			}
			memoryStream.Position = 0L;
			new oo_0oOO00(memoryStream, this.o_0Oo0_oo.o0..Response).oO0o0_oo.O0oo0.(null);
		}

		// Token: 0x04000A94 RID: 2708
		private string <<EMPTY_NAME>>;

		// Token: 0x04000A95 RID: 2709
		private string <<EMPTY_NAME>>;

		// Token: 0x04000A96 RID: 2710
		private bool <<EMPTY_NAME>>;

		// Token: 0x04000A97 RID: 2711
		private RequestEventArgs <<EMPTY_NAME>>;

		// Token: 0x04000A98 RID: 2712
		private DataTable <<EMPTY_NAME>>;
	}
}
