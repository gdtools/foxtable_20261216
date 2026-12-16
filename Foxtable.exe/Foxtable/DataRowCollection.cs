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
	// Token: 0x020002AA RID: 682
	[EditorBrowsable(EditorBrowsableState.Never)]
	[o_00__("0419")]
	[ComVisible(true)]
	public class DataRowCollection : IEnumerable<DataRow>
	{
		// Token: 0x060023A1 RID: 9121 RVA: 0x000FDA44 File Offset: 0x000FBC44
		public DataRowCollection(DataTable A_0)
		{
			lock (A_0)
			{
				this._Rows = A_0.Select("", "", DataViewRowState.CurrentRows);
				this._DataTable = A_0;
			}
		}

		/// <summary>
		/// 返回行数
		/// </summary>
		/// <returns></returns>
		// Token: 0x170007D9 RID: 2009
		// (get) Token: 0x060023A2 RID: 9122 RVA: 0x000FDAA0 File Offset: 0x000FBCA0
		public int Count
		{
			get
			{
				return this._Rows.Length;
			}
		}

		/// <summary>
		/// 清除数据，即刻生效，且不能撤销，慎重使用
		/// </summary>
		/// <param name="ReLoad">清除数据之后，是否刷新数据</param>
		// Token: 0x060023A3 RID: 9123 RVA: 0x000FDAAC File Offset: 0x000FBCAC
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

		// Token: 0x060023A4 RID: 9124 RVA: 0x000FDE10 File Offset: 0x000FC010
		[EditorBrowsable(EditorBrowsableState.Never)]
		public DataRow Add()
		{
			return OO_00oOO.DataTables[this._DataTable.TableName].AddNew(1);
		}

		/// <summary>
		/// 增加行
		/// </summary>
		// Token: 0x060023A5 RID: 9125 RVA: 0x000FDE2D File Offset: 0x000FC02D
		public DataRow AddNew()
		{
			return this.Add();
		}

		/// <summary>
		/// 增加多行
		/// </summary>
		/// <param name="Count">要增加的行数</param>
		// Token: 0x060023A6 RID: 9126 RVA: 0x000FDE35 File Offset: 0x000FC035
		public DataRow AddNew(int Count)
		{
			return OO_00oOO.DataTables[this._DataTable.TableName].AddNew(Count);
		}

		/// <summary>
		/// 删除指定位置的行
		/// </summary>
		/// <param name="Index">行位置</param>
		// Token: 0x060023A7 RID: 9127 RVA: 0x000FDE52 File Offset: 0x000FC052
		public bool Delete(int Index)
		{
			return this[Index].Delete();
		}

		/// <summary>
		/// 移除指定位置的行
		/// </summary>
		/// <param name="Index">行位置</param>
		// Token: 0x060023A8 RID: 9128 RVA: 0x000FDE60 File Offset: 0x000FC060
		public void Remove(int Index)
		{
			this[Index].BaseRow.RowError = "a";
			this._DataTable.Rows.RemoveAt(Index);
		}

		// Token: 0x170007DA RID: 2010
		[EditorBrowsable(EditorBrowsableState.Never)]
		public DataRow this[int Index]
		{
			get
			{
				return new DataRow(this._Rows[Index]);
			}
		}

		// Token: 0x060023AA RID: 9130 RVA: 0x000FDE98 File Offset: 0x000FC098
		[EditorBrowsable(EditorBrowsableState.Never)]
		public IEnumerator<DataRow> GetEnumerator()
		{
			return new o0_oo0_(this._Rows);
		}

		// Token: 0x060023AB RID: 9131 RVA: 0x000FDEA5 File Offset: 0x000FC0A5
		[EditorBrowsable(EditorBrowsableState.Never)]
		public IEnumerator GetEnumerator1()
		{
			return new o0_oo0_(this._Rows);
		}

		// Token: 0x04000EBA RID: 3770
		private DataTable _DataTable;

		// Token: 0x04000EBB RID: 3771
		internal DataRow[] _Rows;
	}
}
