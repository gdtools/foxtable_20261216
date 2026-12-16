using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.OleDb;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using System.Windows.Forms;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Newtonsoft.Json.Linq;

namespace Foxtable
{
	// Token: 0x0200028D RID: 653
	[o_00__("0696")]
	[ComVisible(true)]
	public class SQLCommand
	{
		// Token: 0x17000738 RID: 1848
		// (get) Token: 0x06001FCE RID: 8142 RVA: 0x000D1873 File Offset: 0x000CFA73
		// (set) Token: 0x06001FCF RID: 8143 RVA: 0x000D187B File Offset: 0x000CFA7B
		public bool ThrowException { get; set; }

		// Token: 0x06001FD0 RID: 8144 RVA: 0x000D1884 File Offset: 0x000CFA84
		public SQLCommand()
		{
			this.oOoOO.0. = 30;
			this.oOoOO.0. = new oO0o0O();
			this.ThrowException = false;
		}

		// Token: 0x06001FD1 RID: 8145 RVA: 0x000D18A8 File Offset: 0x000CFAA8
		[o_00__("3312")]
		public void BeginTransaction()
		{
			OleDbConnection oleDbConnection = null;
			OO00OOO oo00OOO = null;
			this.oo_0OO__.OOo.(ref oleDbConnection, ref oo00OOO);
			if (oleDbConnection != null)
			{
				if (!this.AsyncExecute || O__OO0__O.oO_OO0.OOoOO.(oleDbConnection))
				{
					this.oOoOO.0. = new OleDbConnection(oleDbConnection.ConnectionString);
					this.oOoOO.0..Open();
					this.oo_O_00O._0o. = this.oOoOO.0..BeginTransaction();
					return;
				}
				throw new NotSupportedException("只有SQL Server数据源才支持多线程事务!");
			}
			else
			{
				if (oo00OOO != null)
				{
					throw new NotSupportedException("WEB数据源不支持事务!");
				}
				return;
			}
		}

		// Token: 0x06001FD2 RID: 8146 RVA: 0x000D191D File Offset: 0x000CFB1D
		[o_00__("3312")]
		public void Commit()
		{
			if (this.oOoOO.0. != null)
			{
				if (this.oo_O_00O._0o. != null)
				{
					this.oo_O_00O._0o..Commit();
					this.oo_O_00O._0o. = null;
				}
				this.oOoOO.0..Close();
				this.oOoOO.0. = null;
			}
		}

		// Token: 0x06001FD3 RID: 8147 RVA: 0x000D1953 File Offset: 0x000CFB53
		[o_00__("3312")]
		public void Rollback()
		{
			if (this.oOoOO.0. != null)
			{
				if (this.oo_O_00O._0o. != null)
				{
					this.oo_O_00O._0o..Rollback();
					this.oo_O_00O._0o. = null;
				}
				this.oOoOO.0..Close();
				this.oOoOO.0. = null;
			}
		}

		// Token: 0x06001FD4 RID: 8148 RVA: 0x000D1989 File Offset: 0x000CFB89
		public SQLCommand(string A_0)
		{
			this.oOoOO.0. = 30;
			this.oOoOO.0. = new oO0o0O();
			this.ThrowException = false;
			this.o_O_.Oo. = A_0;
		}

		// Token: 0x06001FD5 RID: 8149 RVA: 0x000D19B2 File Offset: 0x000CFBB2
		public SQLCommand(string A_0, string A_1)
		{
			this.oOoOO.0. = 30;
			this.oOoOO.0. = new oO0o0O();
			this.ThrowException = false;
			this.o_O_.Oo. = A_0;
			this.oOoOO.0. = A_1;
		}

		// Token: 0x17000739 RID: 1849
		// (get) Token: 0x06001FD6 RID: 8150 RVA: 0x000D19E2 File Offset: 0x000CFBE2
		// (set) Token: 0x06001FD7 RID: 8151 RVA: 0x000D19EA File Offset: 0x000CFBEA
		public string ConnectionName
		{
			get
			{
				return this.oOoOO.0.;
			}
			set
			{
				this.oOoOO.0. = value;
			}
		}

		// Token: 0x1700073A RID: 1850
		// (get) Token: 0x06001FD8 RID: 8152 RVA: 0x000D19F3 File Offset: 0x000CFBF3
		// (set) Token: 0x06001FD9 RID: 8153 RVA: 0x000D19FB File Offset: 0x000CFBFB
		public string CommandText
		{
			get
			{
				return this.o_O_.Oo.;
			}
			set
			{
				this.o_O_.Oo. = value;
			}
		}

		// Token: 0x1700073B RID: 1851
		// (get) Token: 0x06001FDA RID: 8154 RVA: 0x000D1A04 File Offset: 0x000CFC04
		internal bool AsyncExecute
		{
			get
			{
				return Thread.CurrentThread.ManagedThreadId != Main.O0.oOO00.;
			}
		}

		// Token: 0x1700073C RID: 1852
		// (get) Token: 0x06001FDB RID: 8155 RVA: 0x000D1A1A File Offset: 0x000CFC1A
		[o_00__("3266")]
		public oO0o0O Parameters
		{
			get
			{
				return this.oOoOO.0.;
			}
		}

		// Token: 0x06001FDC RID: 8156 RVA: 0x000D1A24 File Offset: 0x000CFC24
		private void <<EMPTY_NAME>>(ref OleDbConnection A_0, ref OO00OOO A_1)
		{
			if (Operators.CompareString(this.ConnectionName, "", true) == 0)
			{
				A_0 = O00O0_oo_.O_._0o_Oo0.();
				return;
			}
			if (O00O0_oo_.O.o0o_.().ContainsKey(this.ConnectionName))
			{
				A_0 = O00O0_oo_.O.o0o_.()[this.ConnectionName];
				return;
			}
			if (O00O0_oo_.oo___O0OO.0.().ContainsKey(this.ConnectionName))
			{
				A_1 = O00O0_oo_.oo___O0OO.0.()[this.ConnectionName];
				return;
			}
			MessageBox.Show("指定的数据源名称\"" + this.ConnectionName + "\"错误!", "提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
		}

		// Token: 0x06001FDD RID: 8157 RVA: 0x000D1ABC File Offset: 0x000CFCBC
		public object ExecuteScalar()
		{
			object result;
			if (this.oOoOO.0. != null)
			{
				result = this.ExecuteScalar2();
			}
			else
			{
				OleDbConnection oleDbConnection = null;
				OO00OOO oo00OOO = null;
				this.oo_0OO__.OOo.(ref oleDbConnection, ref oo00OOO);
				if (oleDbConnection != null)
				{
					if (oleDbConnection != O00O0_oo_.O_._0o_Oo0.() && !this.AsyncExecute && this.oOoOO.0. == null && O00O0_oo_.O.o0o_.().ContainsKey(this.ConnectionName) && OO_00oOO.Connections.oooO_OO_o.O0..ContainsKey(oleDbConnection))
					{
						result = this.ExecuteScalar2();
					}
					else
					{
						OleDbCommand oleDbCommand = this.oo_0OO__.OOo.();
						if (oleDbCommand != null)
						{
							ConnectionState state = oleDbCommand.Connection.State;
							try
							{
								if (oleDbCommand.Connection.State != ConnectionState.Open)
								{
									oleDbCommand.Connection.Open();
								}
								object objectValue = RuntimeHelpers.GetObjectValue(oleDbCommand.ExecuteScalar());
								this.oOoOO.0.(oleDbCommand);
								if (objectValue == DBNull.Value)
								{
									return null;
								}
								return objectValue;
							}
							catch (Exception ex)
							{
								if (this.ThrowException)
								{
									if (ex.InnerException != null)
									{
										throw ex.InnerException;
									}
									throw ex;
								}
								else
								{
									O0_0_O__.o0OOo__._o.(ex, "");
								}
							}
							finally
							{
								if (this.oOoOO.0. == null)
								{
									if (this.AsyncExecute)
									{
										oleDbCommand.Connection.Close();
									}
									else if (state != ConnectionState.Open && !OO_00oOO.Connections.oooO_OO_o.O0..ContainsKey(oleDbCommand.Connection))
									{
										oleDbCommand.Connection.Close();
									}
								}
							}
						}
						result = null;
					}
				}
				else if (oo00OOO != null)
				{
					this.oo_O_00O._0o. = oo00OOO.o_.O0O_O0o0.();
					this.CommandText = OooOOoOOo.OoO_0_OoO_._.(oo00OOO.Oo.o00., this.CommandText, false);
					this.oo_0OO__.OOo.();
					this.oo_O_00O._0o..FormData["Action"] = 15.ToString();
					this.oo_O_00O._0o..Select = this.CommandText;
					if (this.CommandTimeOut != 30)
					{
						this.oo_O_00O._0o..ReadWriteTimeout = this.CommandTimeOut;
					}
					if (this.StoredProcedure)
					{
						this.oo_O_00O._0o..FormData["StoredProcedure"] = "True";
					}
					DataSet dataSet = this.oo_O_00O._0o..o0oO_o___O0.oo.();
					if (dataSet != null && dataSet.Tables.Count > 0)
					{
						DataTable dataTable = dataSet.Tables[0];
						DataRow dataRow = dataTable.Rows[0];
						int num = dataTable.Columns.Count - 1;
						for (int i = 1; i <= num; i++)
						{
							DataColumn dataColumn = dataTable.Columns[i];
							if (dataRow.IsNull(dataColumn))
							{
								this.Parameters[dataColumn.ColumnName] = null;
							}
							else
							{
								this.Parameters[dataColumn.ColumnName] = RuntimeHelpers.GetObjectValue(dataRow[dataColumn]);
							}
						}
						if (dataRow.IsNull(0))
						{
							result = null;
						}
						else
						{
							result = dataRow[0];
						}
					}
					else
					{
						result = null;
					}
				}
			}
			return result;
		}

		// Token: 0x06001FDE RID: 8158 RVA: 0x000D1DA8 File Offset: 0x000CFFA8
		[EditorBrowsable(EditorBrowsableState.Never)]
		public object ExecuteScalar2()
		{
			OleDbCommand oleDbCommand = this.oo_0OO__.OOo.();
			object result;
			if (oleDbCommand != null)
			{
				object objectValue = RuntimeHelpers.GetObjectValue(oleDbCommand.ExecuteScalar());
				if (objectValue == DBNull.Value)
				{
					result = null;
				}
				else
				{
					result = objectValue;
				}
			}
			else
			{
				result = null;
			}
			return result;
		}

		// Token: 0x06001FDF RID: 8159 RVA: 0x000D1DE0 File Offset: 0x000CFFE0
		public int ExecuteNonQuery()
		{
			int result;
			if (this.oOoOO.0. != null)
			{
				result = this.ExecuteNonQuery2();
			}
			else
			{
				OleDbConnection oleDbConnection = null;
				OO00OOO oo00OOO = null;
				this.oo_0OO__.OOo.(ref oleDbConnection, ref oo00OOO);
				if (oleDbConnection != null)
				{
					if (oleDbConnection != O00O0_oo_.O_._0o_Oo0.() && !this.AsyncExecute && this.oOoOO.0. == null && O00O0_oo_.O.o0o_.().ContainsKey(this.ConnectionName) && OO_00oOO.Connections.oooO_OO_o.O0..ContainsKey(oleDbConnection))
					{
						result = this.ExecuteNonQuery2();
					}
					else
					{
						OleDbCommand oleDbCommand = this.oo_0OO__.OOo.();
						if (oleDbCommand != null)
						{
							ConnectionState state = oleDbCommand.Connection.State;
							try
							{
								if (oleDbCommand.Connection.State != ConnectionState.Open)
								{
									oleDbCommand.Connection.Open();
								}
								int result2 = oleDbCommand.ExecuteNonQuery();
								this.oOoOO.0.(oleDbCommand);
								return result2;
							}
							catch (Exception ex)
							{
								if (this.ThrowException)
								{
									if (ex.InnerException != null)
									{
										throw ex.InnerException;
									}
									throw ex;
								}
								else
								{
									O0_0_O__.o0OOo__._o.(ex, "");
								}
							}
							finally
							{
								if (this.oOoOO.0. == null)
								{
									if (this.AsyncExecute)
									{
										oleDbCommand.Connection.Close();
									}
									else if (state != ConnectionState.Open && !OO_00oOO.Connections.oooO_OO_o.O0..ContainsKey(oleDbCommand.Connection))
									{
										oleDbCommand.Connection.Close();
									}
								}
							}
						}
						result = -1;
					}
				}
				else if (oo00OOO != null)
				{
					this.oo_O_00O._0o. = oo00OOO.o_.O0O_O0o0.();
					this.CommandText = OooOOoOOo.OoO_0_OoO_._.(oo00OOO.Oo.o00., this.CommandText, false);
					this.oo_0OO__.OOo.();
					this.oo_O_00O._0o..FormData["Action"] = 16.ToString();
					this.oo_O_00O._0o..Select = this.CommandText;
					if (this.CommandTimeOut != 30)
					{
						this.oo_O_00O._0o..ReadWriteTimeout = this.CommandTimeOut;
					}
					if (this.StoredProcedure)
					{
						this.oo_O_00O._0o..FormData["StoredProcedure"] = "True";
					}
					DataSet dataSet = this.oo_O_00O._0o..o0oO_o___O0.oo.();
					if (dataSet != null && dataSet.Tables.Count > 0)
					{
						DataTable dataTable = dataSet.Tables[0];
						DataRow dataRow = dataTable.Rows[0];
						int num = dataTable.Columns.Count - 1;
						for (int i = 1; i <= num; i++)
						{
							DataColumn dataColumn = dataTable.Columns[i];
							if (dataRow.IsNull(dataColumn))
							{
								this.Parameters[dataColumn.ColumnName] = null;
							}
							else
							{
								this.Parameters[dataColumn.ColumnName] = RuntimeHelpers.GetObjectValue(dataRow[dataColumn]);
							}
						}
						if (dataRow.IsNull(0))
						{
							result = 0;
						}
						else
						{
							result = (int)Math.Round(Conversion.Val(RuntimeHelpers.GetObjectValue(dataRow[0])));
						}
					}
					else
					{
						result = 0;
					}
				}
			}
			return result;
		}

		// Token: 0x06001FE0 RID: 8160 RVA: 0x000D20C4 File Offset: 0x000D02C4
		[EditorBrowsable(EditorBrowsableState.Never)]
		public int ExecuteNonQuery2()
		{
			OleDbCommand oleDbCommand = this.oo_0OO__.OOo.();
			int result;
			if (oleDbCommand != null)
			{
				result = oleDbCommand.ExecuteNonQuery();
			}
			return result;
		}

		// Token: 0x06001FE1 RID: 8161 RVA: 0x000D20E4 File Offset: 0x000D02E4
		private void <<EMPTY_NAME>>(DataTable A_0)
		{
			if (A_0.PrimaryKey.Length == 1 && Operators.CompareString(A_0.PrimaryKey[0].ColumnName, "_Identify", true) == 0)
			{
				A_0.Columns["_Identify"].AutoIncrement = true;
				A_0.Columns["_Identify"].AutoIncrementStep = 1L;
				A_0.Columns["_Identify"].AutoIncrementSeed = 1L;
				if (A_0.Rows.Count > 0 && A_0.Rows.Count > 0)
				{
					A_0.Columns["_Identify"].AutoIncrementSeed = (long)(Conversions.ToInteger(A_0.Compute("Max([_Identify])", "")) + 1);
				}
			}
		}

		// Token: 0x06001FE2 RID: 8162 RVA: 0x000D21AC File Offset: 0x000D03AC
		[EditorBrowsable(EditorBrowsableState.Never)]
		public DataTable <<EMPTY_NAME>>(bool A_0 = false)
		{
			DataTable dataTable = new DataTable();
			OleDbCommand oleDbCommand = this.oo_0OO__.OOo.(A_0);
			string a_ = "";
			DataTable result;
			if (oleDbCommand == null)
			{
				result = null;
			}
			else
			{
				OleDbDataAdapter oleDbDataAdapter = new OleDbDataAdapter(oleDbCommand);
				if (A_0)
				{
					oleDbDataAdapter.FillSchema(dataTable, SchemaType.Source);
				}
				oleDbDataAdapter.Fill(dataTable);
				this.oOoOO.0.(oleDbCommand);
				if (A_0)
				{
					O__OO0__O.oO_OO0.OOoOO.(oleDbDataAdapter);
					if (dataTable.PrimaryKey.Length > 0)
					{
						dataTable.PrimaryKey[0].ReadOnly = false;
					}
					a_ = oleDbDataAdapter.UpdateCommand.CommandText.Split(new char[]
					{
						' '
					}, StringSplitOptions.RemoveEmptyEntries)[1].Trim(new char[]
					{
						'[',
						']',
						'"'
					});
				}
				DataTable dataTable2 = new DataTable(dataTable, oleDbDataAdapter, oleDbCommand.Connection, a_, O00O0_oo_.O_._0o_Oo0.());
				dataTable2.OoO.OO0. = true;
				dataTable2.AddByCode = true;
				dataTable2.Oo0O._.();
				if (A_0 & Operators.CompareString(this.oOoOO.0., "", true) == 0)
				{
					dataTable2.O0O0_0.o. = true;
					this.o_O_.Oo.(dataTable);
				}
				result = dataTable2;
			}
			return result;
		}

		// Token: 0x06001FE3 RID: 8163 RVA: 0x000D22B0 File Offset: 0x000D04B0
		public DataTable ExecuteReader(bool Save = false)
		{
			DataTable result;
			if (this.oOoOO.0. != null)
			{
				result = this.oo_0OO__.OOo.(Save);
			}
			else
			{
				OleDbConnection oleDbConnection = null;
				OO00OOO oo00OOO = null;
				this.oo_0OO__.OOo.(ref oleDbConnection, ref oo00OOO);
				if (oleDbConnection != null)
				{
					DataTable dataTable = new DataTable();
					OleDbCommand oleDbCommand = this.oo_0OO__.OOo.(Save);
					string a_ = "";
					if (oleDbCommand == null)
					{
						result = null;
					}
					else
					{
						OleDbDataAdapter oleDbDataAdapter = new OleDbDataAdapter(oleDbCommand);
						try
						{
							if (Save)
							{
								oleDbDataAdapter.FillSchema(dataTable, SchemaType.Source);
							}
							oleDbDataAdapter.Fill(dataTable);
							this.oOoOO.0.(oleDbCommand);
						}
						catch (Exception ex)
						{
							if (!this.ThrowException)
							{
								O0_0_O__.o0OOo__._o.(ex, "");
								return null;
							}
							if (ex.InnerException != null)
							{
								throw ex.InnerException;
							}
							throw ex;
						}
						finally
						{
							if (this.oOoOO.0. == null && this.AsyncExecute)
							{
								oleDbCommand.Connection.Close();
							}
						}
						if (Save)
						{
							O__OO0__O.oO_OO0.OOoOO.(oleDbDataAdapter);
							if (dataTable.PrimaryKey.Length > 0)
							{
								dataTable.PrimaryKey[0].ReadOnly = false;
							}
							a_ = oleDbDataAdapter.UpdateCommand.CommandText.Split(new char[]
							{
								' '
							}, StringSplitOptions.RemoveEmptyEntries)[1].Trim(new char[]
							{
								'[',
								']',
								'"'
							});
						}
						DataTable dataTable2 = new DataTable(dataTable, oleDbDataAdapter, oleDbCommand.Connection, a_, O00O0_oo_.O_._0o_Oo0.());
						dataTable2.OoO.OO0. = true;
						dataTable2.AddByCode = true;
						dataTable2.Oo0O._.();
						if (Save & Operators.CompareString(this.oOoOO.0., "", true) == 0)
						{
							dataTable2.O0O0_0.o. = true;
							this.o_O_.Oo.(dataTable);
						}
						result = dataTable2;
					}
				}
				else
				{
					if (oo00OOO != null)
					{
						this.oo_O_00O._0o. = oo00OOO.o_.O0O_O0o0.();
						this.CommandText = OooOOoOOo.OoO_0_OoO_._.(oo00OOO.Oo.o00., this.CommandText, false);
						this.oo_0OO__.OOo.();
						this.oo_O_00O._0o..FormData["Action"] = 17.ToString();
						this.oo_O_00O._0o..Select = this.CommandText;
						if (this.CommandTimeOut != 30)
						{
							this.oo_O_00O._0o..ReadWriteTimeout = this.CommandTimeOut;
						}
						if (this.StoredProcedure)
						{
							this.oo_O_00O._0o..FormData["StoredProcedure"] = "True";
						}
						if (!Save)
						{
							this.oo_O_00O._0o..FormData["IgnoreSchema"] = "True";
						}
						DataSet dataSet = this.oo_O_00O._0o..o0oO_o___O0.oo.();
						if (dataSet != null && dataSet.Tables.Count > 0)
						{
							DataTable dataTable3 = new DataTable(dataSet.Tables[0], null, null, null, null);
							dataTable3.OoO.OO0. = true;
							dataTable3.AddByCode = true;
							dataTable3.Oo0O._.();
							dataTable3.ConnectionName = this.ConnectionName;
							dataTable3.DataServer = this.oo_O_00O._0o..O_.OO_00O0o.;
							dataTable3.HttpSelect = this.CommandText;
							if (dataSet.Tables.Count > 1)
							{
								DataTable dataTable4 = dataSet.Tables[1];
								DataRow dataRow = dataTable4.Rows[0];
								if (!dataRow.IsNull(0))
								{
									string[] collection = dataRow[0].ToString().Split(new char[]
									{
										'|'
									});
									List<string> list = new List<string>();
									list.AddRange(collection);
									dataTable3.UpdateServer = dataTable3.DataServer;
									dataTable3.UpdateColumns = list;
									string text = OooOOoOOo.o._0_0o_.(this.CommandText);
									dataTable3.o_oO._. = text.Trim(new char[]
									{
										'[',
										']',
										'"'
									});
								}
								int num = dataTable4.Columns.Count - 1;
								for (int i = 1; i <= num; i++)
								{
									DataColumn dataColumn = dataTable4.Columns[i];
									if (dataRow.IsNull(dataColumn))
									{
										this.Parameters[dataColumn.ColumnName] = null;
									}
									else
									{
										this.Parameters[dataColumn.ColumnName] = RuntimeHelpers.GetObjectValue(dataRow[dataColumn]);
									}
								}
							}
							if (Save && dataTable3.BaseTable.PrimaryKey.Length > 0)
							{
								dataTable3.BaseTable.PrimaryKey[0].ReadOnly = false;
							}
							dataSet.Tables.Clear();
							return dataTable3;
						}
					}
					result = null;
				}
			}
			return result;
		}

		// Token: 0x06001FE4 RID: 8164 RVA: 0x000D26F4 File Offset: 0x000D08F4
		public Dictionary<string, object> ExecuteValues()
		{
			return this.ExcuteValues();
		}

		// Token: 0x06001FE5 RID: 8165 RVA: 0x000D26FC File Offset: 0x000D08FC
		private Dictionary<string, object> <<EMPTY_NAME>>()
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>(StringComparer.OrdinalIgnoreCase);
			OleDbDataReader oleDbDataReader = this.oo_0OO__.OOo.().ExecuteReader(CommandBehavior.SingleRow);
			if (oleDbDataReader.HasRows)
			{
				int fieldCount = oleDbDataReader.FieldCount;
				oleDbDataReader.Read();
				int num = fieldCount - 1;
				for (int i = 0; i <= num; i++)
				{
					dictionary.Add(oleDbDataReader.GetName(i), RuntimeHelpers.GetObjectValue(oleDbDataReader[i]));
				}
				oleDbDataReader.Close();
			}
			return dictionary;
		}

		// Token: 0x06001FE6 RID: 8166 RVA: 0x000D2768 File Offset: 0x000D0968
		[EditorBrowsable(EditorBrowsableState.Never)]
		public Dictionary<string, object> ExcuteValues()
		{
			Dictionary<string, object> result;
			if (this.oOoOO.0. != null)
			{
				result = this.oo_0OO__.OOo.();
			}
			else
			{
				OleDbConnection oleDbConnection = null;
				OO00OOO oo00OOO = null;
				this.oo_0OO__.OOo.(ref oleDbConnection, ref oo00OOO);
				Dictionary<string, object> dictionary = new Dictionary<string, object>(StringComparer.OrdinalIgnoreCase);
				if (oleDbConnection != null)
				{
					OleDbCommand oleDbCommand = this.oo_0OO__.OOo.();
					if (oleDbCommand != null)
					{
						ConnectionState state = oleDbCommand.Connection.State;
						try
						{
							if (oleDbCommand.Connection.State != ConnectionState.Open)
							{
								oleDbCommand.Connection.Open();
							}
							OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader(CommandBehavior.SingleRow);
							if (oleDbDataReader.HasRows)
							{
								int fieldCount = oleDbDataReader.FieldCount;
								oleDbDataReader.Read();
								int num = fieldCount - 1;
								for (int i = 0; i <= num; i++)
								{
									dictionary.Add(oleDbDataReader.GetName(i), RuntimeHelpers.GetObjectValue(oleDbDataReader[i]));
								}
								oleDbDataReader.Close();
							}
						}
						catch (Exception ex)
						{
							if (this.ThrowException)
							{
								if (ex.InnerException != null)
								{
									throw ex.InnerException;
								}
								throw ex;
							}
							else
							{
								O0_0_O__.o0OOo__._o.(ex, "");
							}
						}
						finally
						{
							if (this.oOoOO.0. == null)
							{
								if (this.AsyncExecute)
								{
									oleDbCommand.Connection.Close();
								}
								else if (state != ConnectionState.Open && !OO_00oOO.Connections.oooO_OO_o.O0..ContainsKey(oleDbCommand.Connection))
								{
									oleDbCommand.Connection.Close();
								}
							}
						}
					}
					result = dictionary;
				}
				else if (oo00OOO != null)
				{
					this.oo_O_00O._0o. = oo00OOO.o_.O0O_O0o0.();
					this.CommandText = OooOOoOOo.OoO_0_OoO_._.(oo00OOO.Oo.o00., this.CommandText, false);
					this.oo_0OO__.OOo.();
					this.oo_O_00O._0o..FormData["Action"] = 18.ToString();
					this.oo_O_00O._0o..Select = this.CommandText;
					if (this.CommandTimeOut != 30)
					{
						this.oo_O_00O._0o..ReadWriteTimeout = this.CommandTimeOut;
					}
					if (this.StoredProcedure)
					{
						this.oo_O_00O._0o..FormData["StoredProcedure"] = "True";
					}
					DataSet dataSet = this.oo_O_00O._0o..o0oO_o___O0.oo.();
					if (dataSet != null)
					{
						if (dataSet.Tables.Count == 2)
						{
							DataTable dataTable = dataSet.Tables[1];
							DataRow dataRow = dataTable.Rows[0];
							int num2 = dataTable.Columns.Count - 1;
							for (int j = 0; j <= num2; j++)
							{
								DataColumn dataColumn = dataTable.Columns[j];
								if (dataRow.IsNull(dataColumn))
								{
									this.Parameters[dataColumn.ColumnName] = null;
								}
								else
								{
									this.Parameters[dataColumn.ColumnName] = RuntimeHelpers.GetObjectValue(dataRow[dataColumn]);
								}
							}
						}
						if (dataSet.Tables.Count > 0)
						{
							DataTable dataTable2 = dataSet.Tables[0];
							DataRow dataRow2 = dataTable2.Rows[0];
							try
							{
								foreach (object obj in dataTable2.Columns)
								{
									DataColumn dataColumn2 = (DataColumn)obj;
									if (dataRow2.IsNull(dataColumn2))
									{
										dictionary.Add(dataColumn2.ColumnName, null);
									}
									else
									{
										dictionary.Add(dataColumn2.ColumnName, RuntimeHelpers.GetObjectValue(dataRow2[dataColumn2]));
									}
								}
							}
							finally
							{
								IEnumerator enumerator;
								if (enumerator is IDisposable)
								{
									(enumerator as IDisposable).Dispose();
								}
							}
						}
					}
					result = dictionary;
				}
			}
			return result;
		}

		// Token: 0x06001FE7 RID: 8167 RVA: 0x000D2AE8 File Offset: 0x000D0CE8
		internal DataTable <<EMPTY_NAME>>()
		{
			OleDbConnection oleDbConnection = null;
			OO00OOO oo00OOO = null;
			this.oo_0OO__.OOo.(ref oleDbConnection, ref oo00OOO);
			DataTable dataTable = new DataTable();
			DataTable dataTable2 = null;
			if (oleDbConnection != null)
			{
				OleDbCommand oleDbCommand = this.oo_0OO__.OOo.();
				if (oleDbCommand == null)
				{
					return null;
				}
				OleDbDataAdapter oleDbDataAdapter = new OleDbDataAdapter(oleDbCommand);
				try
				{
					oleDbDataAdapter.FillSchema(dataTable, SchemaType.Source);
				}
				catch (Exception a_)
				{
					O0_0_O__.o0OOo__._o.(a_, "");
					return null;
				}
				finally
				{
					if (this.oOoOO.0. == null && this.AsyncExecute)
					{
						oleDbCommand.Connection.Close();
					}
				}
				dataTable2 = new DataTable(dataTable, null, null, null, null);
			}
			else if (oo00OOO != null)
			{
				this.oo_O_00O._0o. = oo00OOO.o_.O0O_O0o0.();
				this.CommandText = OooOOoOOo.OoO_0_OoO_._.(oo00OOO.Oo.o00., this.CommandText, false);
				this.oo_O_00O._0o..FormData["Action"] = 12.ToString();
				this.oo_O_00O._0o..Select = this.CommandText;
				if (this.CommandTimeOut != 30)
				{
					this.oo_O_00O._0o..ReadWriteTimeout = this.CommandTimeOut;
				}
				this.oo_O_00O._0o..FormData["IgnoreSchema"] = "True";
				dataTable = this.oo_O_00O._0o..GetBaseDataTable();
				dataTable2 = new DataTable(dataTable, null, null, null, null);
			}
			dataTable2.AddByCode = true;
			dataTable2.Oo0O._.();
			return dataTable2;
		}

		// Token: 0x1700073D RID: 1853
		// (get) Token: 0x06001FE8 RID: 8168 RVA: 0x000D2C5C File Offset: 0x000D0E5C
		// (set) Token: 0x06001FE9 RID: 8169 RVA: 0x000D2C64 File Offset: 0x000D0E64
		[o_00__("3267")]
		public bool StoredProcedure
		{
			get
			{
				return this.oo_O_00O._0o.;
			}
			set
			{
				this.oo_O_00O._0o. = value;
			}
		}

		// Token: 0x06001FEA RID: 8170 RVA: 0x000D2C6D File Offset: 0x000D0E6D
		private OleDbCommand <<EMPTY_NAME>>()
		{
			return this.oo_0OO__.OOo.(false);
		}

		// Token: 0x06001FEB RID: 8171 RVA: 0x000D2C78 File Offset: 0x000D0E78
		private OleDbCommand <<EMPTY_NAME>>(bool A_0 = false)
		{
			int num;
			OleDbCommand result;
			int num4;
			object obj;
			try
			{
				IL_00:
				ProjectData.ClearProjectError();
				num = 1;
				IL_07:
				int num2 = 2;
				OleDbCommand oleDbCommand = new OleDbCommand();
				IL_10:
				num2 = 3;
				OleDbConnection oleDbConnection = null;
				IL_15:
				num2 = 4;
				string text = this.CommandText;
				IL_1F:
				num2 = 5;
				if (Operators.CompareString(this.ConnectionName, "", true) <= 0)
				{
					goto IL_C6;
				}
				IL_38:
				num2 = 6;
				if (!O00O0_oo_.O.o0o_.().ContainsKey(this.ConnectionName))
				{
					goto IL_65;
				}
				IL_4C:
				num2 = 7;
				oleDbConnection = O00O0_oo_.O.o0o_.()[this.ConnectionName];
				goto IL_112;
				IL_65:
				num2 = 9;
				Dictionary<string, OleDbConnection>.KeyCollection.Enumerator enumerator = O00O0_oo_.O.o0o_.().Keys.GetEnumerator();
				while (enumerator.MoveNext())
				{
					string text2 = enumerator.Current;
					IL_84:
					num2 = 10;
					if (Operators.CompareString(text2, this.ConnectionName, true) == 0)
					{
						IL_97:
						num2 = 11;
						oleDbConnection = O00O0_oo_.O.o0o_.()[text2];
					}
					IL_A8:
					num2 = 12;
				}
				IL_B4:
				num2 = 13;
				((IDisposable)enumerator).Dispose();
				goto IL_112;
				IL_C6:
				num2 = 15;
				oleDbConnection = O00O0_oo_.O_._0o_Oo0.();
				IL_D0:
				num2 = 16;
				if (Operators.CompareString(text, "", true) <= 0 || !text.StartsWith("create ", StringComparison.CurrentCultureIgnoreCase))
				{
					goto IL_112;
				}
				IL_F2:
				num2 = 17;
				MessageBox.Show("内部表禁止执行Create语句!", "提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
				IL_108:
				num2 = 18;
				result = null;
				goto IL_3D2;
				IL_112:
				num2 = 19;
				text = OooOOoOOo.OoO_0_OoO_._.(oleDbConnection, text, false);
				IL_121:
				num2 = 20;
				if (oleDbConnection != null && Operators.CompareString(text, "", true) != 0)
				{
					goto IL_141;
				}
				IL_137:
				num2 = 21;
				result = null;
				goto IL_3D2;
				IL_141:
				num2 = 22;
				if (this.oOoOO.0. == null)
				{
					goto IL_159;
				}
				IL_14C:
				num2 = 23;
				oleDbConnection = this.oOoOO.0.;
				goto IL_175;
				IL_159:
				num2 = 25;
				if (!this.AsyncExecute)
				{
					goto IL_175;
				}
				IL_164:
				num2 = 26;
				oleDbConnection = new OleDbConnection(oleDbConnection.ConnectionString);
				IL_175:
				num2 = 27;
				oleDbCommand.Connection = oleDbConnection;
				IL_181:
				num2 = 28;
				oleDbCommand.CommandText = text;
				IL_18D:
				num2 = 29;
				oleDbCommand.CommandTimeout = this.CommandTimeOut;
				IL_19D:
				num2 = 30;
				if (this.oo_O_00O._0o. == null)
				{
					goto IL_1BA;
				}
				IL_1A8:
				num2 = 31;
				oleDbCommand.Transaction = this.oo_O_00O._0o.;
				goto IL_1F3;
				IL_1BA:
				num2 = 33;
				if (this.AsyncExecute || !OO_00oOO.Connections.oooO_OO_o.O0..ContainsKey(oleDbConnection))
				{
					goto IL_1F3;
				}
				IL_1D8:
				num2 = 34;
				oleDbCommand.Transaction = OO_00oOO.Connections.oooO_OO_o.O0.[oleDbConnection];
				IL_1F3:
				num2 = 35;
				if (!this.StoredProcedure)
				{
					goto IL_20B;
				}
				IL_1FE:
				num2 = 36;
				oleDbCommand.CommandType = CommandType.StoredProcedure;
				goto IL_216;
				IL_20B:
				num2 = 38;
				oleDbCommand.CommandType = CommandType.Text;
				IL_216:
				num2 = 39;
				if (this.Parameters.Count <= 0)
				{
					goto IL_3CC;
				}
				IL_22A:
				num2 = 40;
				Dictionary<string, object>.KeyCollection.Enumerator enumerator2 = this.Parameters.Keys.GetEnumerator();
				while (enumerator2.MoveNext())
				{
					string text3 = enumerator2.Current;
					IL_24D:
					num2 = 41;
					OleDbParameter oleDbParameter;
					if (!A_0)
					{
						IL_253:
						num2 = 42;
						oleDbParameter = oleDbCommand.Parameters.AddWithValue(text3, RuntimeHelpers.GetObjectValue(this.Parameters[text3]));
					}
					else
					{
						IL_27A:
						num2 = 44;
						oleDbParameter = oleDbCommand.Parameters.Add(text3, this.oo_0OO__.OOo.(RuntimeHelpers.GetObjectValue(this.Parameters[text3])));
						IL_2A5:
						num2 = 45;
						if (this.Parameters[text3] is string)
						{
							IL_2BC:
							num2 = 46;
							oleDbParameter.Size = this.Parameters[text3].ToString().Length;
						}
						IL_2DD:
						num2 = 47;
						oleDbParameter.Value = RuntimeHelpers.GetObjectValue(this.Parameters[text3]);
					}
					IL_2F9:
					num2 = 48;
					if (this.Parameters.O.Ooo0o0.(text3))
					{
						IL_30B:
						num2 = 49;
						oleDbParameter.Direction = ParameterDirection.InputOutput;
						IL_316:
						num2 = 50;
						if (typeof(string) == this.Parameters[text3].GetType())
						{
							IL_337:
							num2 = 51;
							oleDbParameter.Size = this.Parameters.ooO00.__.[text3];
						}
					}
					IL_353:
					num2 = 52;
					if (this.Parameters.ooO00.__.(text3))
					{
						IL_365:
						num2 = 53;
						oleDbParameter.Direction = ParameterDirection.ReturnValue;
						IL_370:
						num2 = 54;
						if (typeof(string) == this.Parameters[text3].GetType())
						{
							IL_391:
							num2 = 55;
							oleDbParameter.Size = this.Parameters.ooO00.__.[text3];
						}
					}
					IL_3AD:
					num2 = 56;
				}
				IL_3BC:
				num2 = 57;
				((IDisposable)enumerator2).Dispose();
				IL_3CC:
				num2 = 58;
				result = oleDbCommand;
				IL_3D2:
				goto IL_510;
				IL_3D7:
				int num3 = num4 + 1;
				num4 = 0;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num3);
				IL_4D1:
				goto IL_505;
				IL_4D3:
				num4 = num2;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num);
				IL_4E3:;
			}
			catch when (endfilter(obj is Exception & num != 0 & num4 == 0))
			{
				Exception ex = (Exception)obj2;
				goto IL_4D3;
			}
			IL_505:
			throw ProjectData.CreateProjectError(-2146828237);
			IL_510:
			if (num4 != 0)
			{
				ProjectData.ClearProjectError();
			}
			return result;
		}

		// Token: 0x1700073E RID: 1854
		// (get) Token: 0x06001FEC RID: 8172 RVA: 0x000D31BC File Offset: 0x000D13BC
		// (set) Token: 0x06001FED RID: 8173 RVA: 0x000D31C4 File Offset: 0x000D13C4
		public int CommandTimeOut
		{
			get
			{
				return this.oOoOO.0.;
			}
			set
			{
				this.oOoOO.0. = value;
			}
		}

		// Token: 0x06001FEE RID: 8174 RVA: 0x000D31D0 File Offset: 0x000D13D0
		private void <<EMPTY_NAME>>(OleDbCommand A_0)
		{
			try
			{
				foreach (object obj in A_0.Parameters)
				{
					OleDbParameter oleDbParameter = (OleDbParameter)obj;
					if (((oleDbParameter.Direction == ParameterDirection.InputOutput | oleDbParameter.Direction == ParameterDirection.Output) || oleDbParameter.Direction == ParameterDirection.ReturnValue) && this.Parameters.ContainsKey(oleDbParameter.ParameterName))
					{
						this.Parameters[oleDbParameter.ParameterName] = RuntimeHelpers.GetObjectValue(oleDbParameter.Value);
					}
				}
			}
			finally
			{
				IEnumerator enumerator;
				if (enumerator is IDisposable)
				{
					(enumerator as IDisposable).Dispose();
				}
			}
		}

		// Token: 0x06001FEF RID: 8175 RVA: 0x000D3274 File Offset: 0x000D1474
		private void <<EMPTY_NAME>>()
		{
			if (this.Parameters.Count > 0 && this.oo_O_00O._0o. != null)
			{
				try
				{
					foreach (string text in this.Parameters.Keys)
					{
						JObject jobject = new JObject();
						jobject["Name"] = text;
						jobject["Value"] = this.Parameters[text].ToString();
						jobject["Type"] = (int)Information.VarType(RuntimeHelpers.GetObjectValue(this.Parameters[text]));
						if (this.Parameters.ooO00.__.(text))
						{
							jobject["Return"] = this.Parameters.O.Ooo0o0.[text];
						}
						if (this.Parameters.O.Ooo0o0.(text))
						{
							jobject["Output"] = this.Parameters.ooO00.__.[text];
						}
						this.oo_O_00O._0o..FormData.Add("@{" + text + "}", HttpFunctions.CompressJson(jobject));
					}
				}
				finally
				{
					Dictionary<string, object>.KeyCollection.Enumerator enumerator;
					((IDisposable)enumerator).Dispose();
				}
			}
		}

		// Token: 0x06001FF0 RID: 8176 RVA: 0x000D33D8 File Offset: 0x000D15D8
		private void <<EMPTY_NAME>>(DataTable A_0)
		{
		}

		// Token: 0x06001FF1 RID: 8177 RVA: 0x000D33DC File Offset: 0x000D15DC
		private OleDbType <<EMPTY_NAME>>(object A_0)
		{
			Type type = A_0.GetType();
			OleDbType result;
			if (type == typeof(string))
			{
				result = OleDbType.VarWChar;
			}
			else if (type == typeof(char))
			{
				result = OleDbType.VarWChar;
			}
			else if (type == typeof(DateTime))
			{
				result = OleDbType.Date;
			}
			else if (type == typeof(decimal))
			{
				result = OleDbType.Numeric;
			}
			else if (type == typeof(double))
			{
				result = OleDbType.Double;
			}
			else if (type == typeof(float))
			{
				result = OleDbType.Single;
			}
			else if (type == typeof(long))
			{
				result = OleDbType.Integer;
			}
			else if (type == typeof(int))
			{
				result = OleDbType.Integer;
			}
			else if (type == typeof(short))
			{
				result = OleDbType.SmallInt;
			}
			else if (type == typeof(byte))
			{
				result = OleDbType.TinyInt;
			}
			else if (type == typeof(byte[]))
			{
				result = OleDbType.Binary;
			}
			else if (type == typeof(bool))
			{
				result = OleDbType.Boolean;
			}
			return result;
		}

		// Token: 0x04000D42 RID: 3394
		private string <<EMPTY_NAME>>;

		// Token: 0x04000D43 RID: 3395
		private string <<EMPTY_NAME>>;

		// Token: 0x04000D44 RID: 3396
		private bool <<EMPTY_NAME>>;

		// Token: 0x04000D45 RID: 3397
		private int <<EMPTY_NAME>>;

		// Token: 0x04000D46 RID: 3398
		private bool <<EMPTY_NAME>>;

		// Token: 0x04000D47 RID: 3399
		private oO0o0O <<EMPTY_NAME>>;

		// Token: 0x04000D48 RID: 3400
		private HttpClient <<EMPTY_NAME>>;

		// Token: 0x04000D49 RID: 3401
		private OleDbTransaction <<EMPTY_NAME>>;

		// Token: 0x04000D4A RID: 3402
		private OleDbConnection <<EMPTY_NAME>>;

		// Token: 0x04000D4B RID: 3403
		[CompilerGenerated]
		private bool <<EMPTY_NAME>>;
	}
}
