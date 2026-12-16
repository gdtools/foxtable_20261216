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
	/// <summary>
	/// 用于执行SQL语句
	/// </summary>
	// Token: 0x0200029D RID: 669
	[ComVisible(true)]
	[o_00__("0696")]
	public class SQLCommand
	{
		// Token: 0x1700073D RID: 1853
		// (get) Token: 0x060021F3 RID: 8691 RVA: 0x000F140F File Offset: 0x000EF60F
		// (set) Token: 0x060021F4 RID: 8692 RVA: 0x000F1417 File Offset: 0x000EF617
		public bool ThrowException { get; set; }

		// Token: 0x060021F5 RID: 8693 RVA: 0x000F1420 File Offset: 0x000EF620
		public SQLCommand()
		{
			this.oOoOO.0. = 30;
			this.oOoOO.0. = new oO0o0O();
			this.ThrowException = false;
		}

		/// <summary>
		/// 开始事务
		/// </summary>
		// Token: 0x060021F6 RID: 8694 RVA: 0x000F1444 File Offset: 0x000EF644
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

		/// <summary>
		/// 提交事务
		/// </summary>
		// Token: 0x060021F7 RID: 8695 RVA: 0x000F14B9 File Offset: 0x000EF6B9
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

		/// <summary>
		/// 回滚事务
		/// </summary>
		// Token: 0x060021F8 RID: 8696 RVA: 0x000F14EF File Offset: 0x000EF6EF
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

		/// <param name="CommandText">要执行的SQL语句</param>
		// Token: 0x060021F9 RID: 8697 RVA: 0x000F1525 File Offset: 0x000EF725
		public SQLCommand(string A_0)
		{
			this.oOoOO.0. = 30;
			this.oOoOO.0. = new oO0o0O();
			this.ThrowException = false;
			this.o_O_.Oo. = A_0;
		}

		/// <param name="CommandText">要执行的SQL语句</param>
		/// <param name="ConnectionName">数据源名称</param>
		// Token: 0x060021FA RID: 8698 RVA: 0x000F154E File Offset: 0x000EF74E
		public SQLCommand(string A_0, string A_1)
		{
			this.oOoOO.0. = 30;
			this.oOoOO.0. = new oO0o0O();
			this.ThrowException = false;
			this.o_O_.Oo. = A_0;
			this.oOoOO.0. = A_1;
		}

		/// <summary>
		/// 数据源名称
		/// </summary>
		// Token: 0x1700073E RID: 1854
		// (get) Token: 0x060021FB RID: 8699 RVA: 0x000F157E File Offset: 0x000EF77E
		// (set) Token: 0x060021FC RID: 8700 RVA: 0x000F1586 File Offset: 0x000EF786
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

		/// <summary>
		/// SQL语句
		/// </summary>
		// Token: 0x1700073F RID: 1855
		// (get) Token: 0x060021FD RID: 8701 RVA: 0x000F158F File Offset: 0x000EF78F
		// (set) Token: 0x060021FE RID: 8702 RVA: 0x000F1597 File Offset: 0x000EF797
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

		// Token: 0x17000740 RID: 1856
		// (get) Token: 0x060021FF RID: 8703 RVA: 0x000F15A0 File Offset: 0x000EF7A0
		internal bool AsyncExecute
		{
			get
			{
				return Thread.CurrentThread.ManagedThreadId != Main.O0.oOO00.;
			}
		}

		/// <summary>
		/// 参数集合
		/// </summary>
		// Token: 0x17000741 RID: 1857
		// (get) Token: 0x06002200 RID: 8704 RVA: 0x000F15B6 File Offset: 0x000EF7B6
		[o_00__("3266")]
		public oO0o0O Parameters
		{
			get
			{
				return this.oOoOO.0.;
			}
		}

		// Token: 0x06002201 RID: 8705 RVA: 0x000F15C0 File Offset: 0x000EF7C0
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

		/// <summary>
		/// 用于执行返回单个值的命令
		/// </summary>
		// Token: 0x06002202 RID: 8706 RVA: 0x000F1658 File Offset: 0x000EF858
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

		// Token: 0x06002203 RID: 8707 RVA: 0x000F1944 File Offset: 0x000EFB44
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

		/// <summary>
		/// 用于执行不返回任何值的SQL命令，例如DELETE和UPDATE命令
		/// </summary>
		// Token: 0x06002204 RID: 8708 RVA: 0x000F197C File Offset: 0x000EFB7C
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

		// Token: 0x06002205 RID: 8709 RVA: 0x000F1C60 File Offset: 0x000EFE60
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

		// Token: 0x06002206 RID: 8710 RVA: 0x000F1C80 File Offset: 0x000EFE80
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

		// Token: 0x06002207 RID: 8711 RVA: 0x000F1D48 File Offset: 0x000EFF48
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

		/// <summary>
		/// 用于执行Select语句并返回一个临时的DataTable
		/// </summary>
		/// <param name="Save">生成的DataTable是否可以编辑保存</param>
		// Token: 0x06002208 RID: 8712 RVA: 0x000F1E4C File Offset: 0x000F004C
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

		/// <summary>
		/// 用于执行一次返回多个值的命令
		/// </summary>
		// Token: 0x06002209 RID: 8713 RVA: 0x000F2290 File Offset: 0x000F0490
		public Dictionary<string, object> ExecuteValues()
		{
			return this.ExcuteValues();
		}

		// Token: 0x0600220A RID: 8714 RVA: 0x000F2298 File Offset: 0x000F0498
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

		// Token: 0x0600220B RID: 8715 RVA: 0x000F2304 File Offset: 0x000F0504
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

		// Token: 0x0600220C RID: 8716 RVA: 0x000F2684 File Offset: 0x000F0884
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

		/// <summary>
		/// 是否是存储过程
		/// </summary>
		// Token: 0x17000742 RID: 1858
		// (get) Token: 0x0600220D RID: 8717 RVA: 0x000F27F8 File Offset: 0x000F09F8
		// (set) Token: 0x0600220E RID: 8718 RVA: 0x000F2800 File Offset: 0x000F0A00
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

		// Token: 0x0600220F RID: 8719 RVA: 0x000F2809 File Offset: 0x000F0A09
		private OleDbCommand <<EMPTY_NAME>>()
		{
			return this.oo_0OO__.OOo.(false);
		}

		// Token: 0x06002210 RID: 8720 RVA: 0x000F2814 File Offset: 0x000F0A14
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

		/// <summary>
		/// 超时时限，默认为30秒
		/// </summary>
		// Token: 0x17000743 RID: 1859
		// (get) Token: 0x06002211 RID: 8721 RVA: 0x000F2D58 File Offset: 0x000F0F58
		// (set) Token: 0x06002212 RID: 8722 RVA: 0x000F2D60 File Offset: 0x000F0F60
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

		// Token: 0x06002213 RID: 8723 RVA: 0x000F2D6C File Offset: 0x000F0F6C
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

		// Token: 0x06002214 RID: 8724 RVA: 0x000F2E10 File Offset: 0x000F1010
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

		// Token: 0x06002215 RID: 8725 RVA: 0x000F2F74 File Offset: 0x000F1174
		private void <<EMPTY_NAME>>(DataTable A_0)
		{
		}

		// Token: 0x06002216 RID: 8726 RVA: 0x000F2F78 File Offset: 0x000F1178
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

		// Token: 0x04000E28 RID: 3624
		private string <<EMPTY_NAME>>;

		// Token: 0x04000E29 RID: 3625
		private string <<EMPTY_NAME>>;

		// Token: 0x04000E2A RID: 3626
		private bool <<EMPTY_NAME>>;

		// Token: 0x04000E2B RID: 3627
		private int <<EMPTY_NAME>>;

		// Token: 0x04000E2C RID: 3628
		private bool <<EMPTY_NAME>>;

		// Token: 0x04000E2D RID: 3629
		private oO0o0O <<EMPTY_NAME>>;

		// Token: 0x04000E2E RID: 3630
		private HttpClient <<EMPTY_NAME>>;

		// Token: 0x04000E2F RID: 3631
		private OleDbTransaction <<EMPTY_NAME>>;

		// Token: 0x04000E30 RID: 3632
		private OleDbConnection <<EMPTY_NAME>>;

		// Token: 0x04000E31 RID: 3633
		[CompilerGenerated]
		private bool <<EMPTY_NAME>>;
	}
}
