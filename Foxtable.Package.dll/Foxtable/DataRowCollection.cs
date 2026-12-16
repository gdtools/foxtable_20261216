using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.OleDb;
using System.Runtime.InteropServices;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x0200029A RID: 666
	[o_00__("0419")]
	[ComVisible(true)]
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class DataRowCollection : IEnumerable<DataRow>
	{
		// Token: 0x0600217C RID: 8572 RVA: 0x000DDEA8 File Offset: 0x000DC0A8
		public DataRowCollection(DataTable A_0)
		{
			lock (A_0)
			{
				this._Rows = A_0.Select("", "", DataViewRowState.CurrentRows);
				this._DataTable = A_0;
			}
		}

		// Token: 0x170007D4 RID: 2004
		// (get) Token: 0x0600217D RID: 8573 RVA: 0x000DDF04 File Offset: 0x000DC104
		public int Count
		{
			get
			{
				return this._Rows.Length;
			}
		}

		// Token: 0x0600217E RID: 8574 RVA: 0x000DDF10 File Offset: 0x000DC110
		public void Clear(bool ReLoad = true)
		{
			DataTable dataTable = OO_00oOO.DataTables[this._DataTable.TableName];
			if (dataTable.frd_IsTemporary)
			{
				this._DataTable.Rows.Clear();
				object dataTable2 = this._DataTable;
				lock (dataTable2)
				{
					this._Rows = this._DataTable.Select("", "", DataViewRowState.CurrentRows);
					goto IL_31E;
				}
			}
			if (dataTable.frd_IsInnerTable || dataTable.frd_IsOuterTable)
			{
				if (dataTable.frd_Connection != null)
				{
					OleDbCommand oleDbCommand = new OleDbCommand();
					string commandText;
					if (O__OO0__O.OO_.0oo00Oo0O_.(dataTable.frd_Connection))
					{
						commandText = "Delete From " + dataTable.o_oO._.;
					}
					else
					{
						commandText = "Delete From [" + dataTable.o_oO._..Trim(new char[]
						{
							'[',
							']'
						}) + "]";
					}
					oleDbCommand.Connection = dataTable.frd_Connection;
					oleDbCommand.CommandText = commandText;
					if (Operators.CompareString(dataTable.LoadFilter, "", true) > 0)
					{
						oleDbCommand.CommandText = oleDbCommand.CommandText + " Where " + dataTable.LoadFilter;
					}
					ConnectionState state = dataTable.frd_Connection.State;
					try
					{
						dataTable.frd_Connection.Open();
						oleDbCommand.ExecuteNonQuery();
						if (dataTable.frd_IsInnerTable)
						{
							oleDbCommand.CommandText = string.Concat(new string[]
							{
								"Delete * From [",
								o0oO0O0_0__.Oo_.O.(),
								"] Where [Table]  = '",
								dataTable.o_oO._.,
								"'"
							});
							oleDbCommand.ExecuteNonQuery();
							oleDbCommand.CommandText = string.Concat(new string[]
							{
								"Insert into [",
								o0oO0O0_0__.Oo_.O.(),
								"] ([Table],[Identify]) values ('",
								dataTable.o_oO._.,
								"', 1)"
							});
							oleDbCommand.ExecuteNonQuery();
						}
						if (ReLoad)
						{
							this._DataTable.Rows.Clear();
							dataTable.O0._O0OoO0____.(true, null);
						}
						goto IL_31E;
					}
					catch (Exception a_)
					{
						O0_0_O__.o0OOo__._o.(a_, "");
						goto IL_31E;
					}
					finally
					{
						if (state != ConnectionState.Open)
						{
							dataTable.frd_Connection.Close();
						}
					}
				}
				if (Operators.CompareString(dataTable.UpdateServer, "", true) > 0)
				{
					OO00OOO oo00OOO = O00O0_oo_.oo___O0OO.0.()[dataTable.ConnectionName];
					HttpClient httpClient = oo00OOO.o_.O0O_O0o0.();
					string text;
					if (oo00OOO.Oo.o00. == DataServerTypeEnum.Oracle)
					{
						text = "Delete From " + dataTable.o_oO._.;
					}
					else
					{
						text = "Delete From [" + dataTable.o_oO._..Trim(new char[]
						{
							'[',
							']'
						}) + "]";
					}
					if (Operators.CompareString(dataTable.LoadFilter, "", true) > 0)
					{
						text = text + " Where " + dataTable.LoadFilter;
					}
					httpClient.Select = text;
					httpClient.FormData["Action"] = 7.ToString();
					try
					{
						httpClient.GetData();
						if (ReLoad)
						{
							this._DataTable.Rows.Clear();
							dataTable.O0._O0OoO0____.(true, null);
						}
					}
					catch (Exception a_2)
					{
						O0_0_O__.o0OOo__._o.(a_2, "");
					}
				}
			}
			IL_31E:
			dataTable = null;
		}

		// Token: 0x0600217F RID: 8575 RVA: 0x000DE274 File Offset: 0x000DC474
		[EditorBrowsable(EditorBrowsableState.Never)]
		public DataRow Add()
		{
			return OO_00oOO.DataTables[this._DataTable.TableName].AddNew(1);
		}

		// Token: 0x06002180 RID: 8576 RVA: 0x000DE291 File Offset: 0x000DC491
		public DataRow AddNew()
		{
			return this.Add();
		}

		// Token: 0x06002181 RID: 8577 RVA: 0x000DE299 File Offset: 0x000DC499
		public DataRow AddNew(int Count)
		{
			return OO_00oOO.DataTables[this._DataTable.TableName].AddNew(Count);
		}

		// Token: 0x06002182 RID: 8578 RVA: 0x000DE2B6 File Offset: 0x000DC4B6
		public bool Delete(int Index)
		{
			return this[Index].Delete();
		}

		// Token: 0x06002183 RID: 8579 RVA: 0x000DE2C4 File Offset: 0x000DC4C4
		public void Remove(int Index)
		{
			this[Index].BaseRow.RowError = "a";
			this._DataTable.Rows.RemoveAt(Index);
		}

		// Token: 0x170007D5 RID: 2005
		[EditorBrowsable(EditorBrowsableState.Never)]
		public DataRow this[int Index]
		{
			get
			{
				return new DataRow(this._Rows[Index]);
			}
		}

		// Token: 0x06002185 RID: 8581 RVA: 0x000DE2FC File Offset: 0x000DC4FC
		[EditorBrowsable(EditorBrowsableState.Never)]
		public IEnumerator<DataRow> GetEnumerator()
		{
			return new o0_oo0_(this._Rows);
		}

		// Token: 0x06002186 RID: 8582 RVA: 0x000DE309 File Offset: 0x000DC509
		[EditorBrowsable(EditorBrowsableState.Never)]
		public IEnumerator GetEnumerator1()
		{
			return new o0_oo0_(this._Rows);
		}

		// Token: 0x04000DD4 RID: 3540
		private DataTable _DataTable;

		// Token: 0x04000DD5 RID: 3541
		internal DataRow[] _Rows;
	}
}
