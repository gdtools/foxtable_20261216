using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Data.OleDb;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	/// <summary>
	/// 数据源
	/// </summary>
	// Token: 0x020002A3 RID: 675
	[ComVisible(true)]
	public class Connection
	{
		/// <param name="Name">数据源名称</param>
		/// <param name="ConnectionString">链接字符串</param>
		// Token: 0x06002268 RID: 8808 RVA: 0x000F69BD File Offset: 0x000F4BBD
		public Connection(string A_0, string A_1)
		{
			this.oooO_OO_o.O0. = A_0;
			this.o_.0o_O_O0O. = A_1;
		}

		/// <summary>
		/// 数据源名称
		/// </summary>
		// Token: 0x17000755 RID: 1877
		// (get) Token: 0x06002269 RID: 8809 RVA: 0x000F69D3 File Offset: 0x000F4BD3
		public string Name
		{
			get
			{
				return this.oooO_OO_o.O0.;
			}
		}

		/// <summary>
		/// 链接字符串
		/// </summary>
		// Token: 0x17000756 RID: 1878
		// (get) Token: 0x0600226A RID: 8810 RVA: 0x000F69DB File Offset: 0x000F4BDB
		public string ConnectionString
		{
			get
			{
				return this.o_.0o_O_O0O.;
			}
		}

		/// <summary>
		/// 如果是WEB数据源，返回1，否则返回0
		/// </summary>
		// Token: 0x17000757 RID: 1879
		// (get) Token: 0x0600226B RID: 8811 RVA: 0x000F69E4 File Offset: 0x000F4BE4
		public int Type
		{
			get
			{
				int result;
				if (this.ConnectionString.StartsWith("http://", StringComparison.OrdinalIgnoreCase) || this.ConnectionString.StartsWith("https://", StringComparison.OrdinalIgnoreCase))
				{
					result = 1;
				}
				else
				{
					result = 0;
				}
				return result;
			}
		}

		/// <summary>
		/// 用于动态设置WEB数据源的属性
		/// </summary>
		// Token: 0x17000758 RID: 1880
		// (get) Token: 0x0600226C RID: 8812 RVA: 0x000F6A20 File Offset: 0x000F4C20
		[o_00__("A286")]
		public Dictionary<string, string> FormData
		{
			get
			{
				Dictionary<string, string> result;
				if (O00O0_oo_.oo___O0OO.0.().ContainsKey(this.Name))
				{
					result = O00O0_oo_.oo___O0OO.0.()[this.Name].o00O.o0.();
				}
				else
				{
					result = new Dictionary<string, string>();
				}
				return result;
			}
		}

		/// <summary>
		/// 用于动态设置WEB数据源的Cookies
		/// </summary>
		// Token: 0x17000759 RID: 1881
		// (get) Token: 0x0600226D RID: 8813 RVA: 0x000F6A60 File Offset: 0x000F4C60
		[o_00__("A286")]
		public Dictionary<string, string> Cookies
		{
			get
			{
				Dictionary<string, string> result;
				if (O00O0_oo_.oo___O0OO.0.().ContainsKey(this.Name))
				{
					result = O00O0_oo_.oo___O0OO.0.()[this.Name].o_.O0O_O0o0.();
				}
				else
				{
					result = new Dictionary<string, string>();
				}
				return result;
			}
		}

		/// <summary>
		/// WEB数据源的超时时限
		/// </summary>
		// Token: 0x1700075A RID: 1882
		// (get) Token: 0x0600226E RID: 8814 RVA: 0x000F6AA0 File Offset: 0x000F4CA0
		// (set) Token: 0x0600226F RID: 8815 RVA: 0x000F6AD6 File Offset: 0x000F4CD6
		public int TimeOut
		{
			get
			{
				int result;
				if (O00O0_oo_.oo___O0OO.0.().ContainsKey(this.Name))
				{
					result = O00O0_oo_.oo___O0OO.0.()[this.Name].o_.O0O_O0o0.();
				}
				return result;
			}
			set
			{
				if (O00O0_oo_.oo___O0OO.0.().ContainsKey(this.Name))
				{
					O00O0_oo_.oo___O0OO.0.()[this.Name].o_oo0O.0.(value);
				}
			}
		}

		/// <summary>
		/// WEB数据源的服务端地址
		/// </summary>
		// Token: 0x1700075B RID: 1883
		// (get) Token: 0x06002270 RID: 8816 RVA: 0x000F6B00 File Offset: 0x000F4D00
		// (set) Token: 0x06002271 RID: 8817 RVA: 0x000F6B3E File Offset: 0x000F4D3E
		[o_00__("A286")]
		public string DataServer
		{
			get
			{
				string result;
				if (O00O0_oo_.oo___O0OO.0.().ContainsKey(this.Name))
				{
					result = O00O0_oo_.oo___O0OO.0.()[this.Name].o00O.o0.();
				}
				else
				{
					result = "";
				}
				return result;
			}
			set
			{
				if (O00O0_oo_.oo___O0OO.0.().ContainsKey(this.Name))
				{
					O00O0_oo_.oo___O0OO.0.()[this.Name].o.00_0o.(value);
				}
			}
		}

		/// <summary>
		/// 返回一个字符串集合，包括此数据源所有的表名。
		/// </summary>
		// Token: 0x06002272 RID: 8818 RVA: 0x000F6B68 File Offset: 0x000F4D68
		public object GetTableNames()
		{
			List<string> list = new List<string>();
			if (O00O0_oo_.O.o0o_.().ContainsKey(this.Name))
			{
				OleDbConnection oleDbConnection = O00O0_oo_.O.o0o_.()[this.Name];
				oleDbConnection.Open();
				DataTable dataTable;
				if (O__OO0__O.OO_.0oo00Oo0O_.(oleDbConnection))
				{
					DbDataAdapter dbDataAdapter = new OleDbDataAdapter("select owner,table_name from all_tables where owner not LIKE '%SYS%'", oleDbConnection);
					dataTable = new DataTable();
					dbDataAdapter.Fill(dataTable);
					try
					{
						foreach (object obj in dataTable.Rows)
						{
							DataRow dataRow = (DataRow)obj;
							list.Add(string.Concat(new string[]
							{
								"\"",
								dataRow["OWNER"].ToString(),
								"\".\"",
								dataRow["TABLE_NAME"].ToString(),
								"\""
							}));
						}
						goto IL_1B3;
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
				dataTable = oleDbConnection.GetSchema("Tables");
				foreach (DataRow dataRow2 in dataTable.Select("[TABLE_TYPE]='TABLE'"))
				{
					string text = Conversions.ToString(dataRow2["TABLE_NAME"]);
					if (!dataRow2.IsNull("TABLE_SCHEMA") && Operators.CompareString(dataRow2["TABLE_SCHEMA"].ToString(), "dbo", true) != 0)
					{
						text = string.Concat(new string[]
						{
							"[",
							dataRow2["TABLE_SCHEMA"].ToString(),
							"].[",
							text,
							"]"
						});
					}
					if (!text.StartsWith("~"))
					{
						list.Add(text);
					}
				}
				IL_1B3:
				oleDbConnection.Close();
			}
			else if (O00O0_oo_.oo___O0OO.0.().ContainsKey(this.Name))
			{
				list = O00O0_oo_.oo___O0OO.0.()[this.Name].o_oo0O.0.();
			}
			object result;
			if (O0_0_O__.oO.oO_o__.())
			{
				result = list.ToArray();
			}
			else
			{
				result = list;
			}
			return result;
		}

		/// <summary>
		/// 返回一个字符串集合，包括此数据源所有的视图名
		/// </summary>
		// Token: 0x06002273 RID: 8819 RVA: 0x000F6D7C File Offset: 0x000F4F7C
		public object GetViewNames()
		{
			List<string> list = new List<string>();
			checked
			{
				if (O00O0_oo_.O.o0o_.().ContainsKey(this.Name))
				{
					OleDbConnection oleDbConnection = O00O0_oo_.O.o0o_.()[this.Name];
					oleDbConnection.Open();
					DataTable dataTable;
					if (O__OO0__O.OO_.0oo00Oo0O_.(oleDbConnection))
					{
						DbDataAdapter dbDataAdapter = new OleDbDataAdapter("select owner,view_name from all_views where owner not LIKE '%SYS%'", oleDbConnection);
						dataTable = new DataTable();
						dbDataAdapter.Fill(dataTable);
						try
						{
							foreach (object obj in dataTable.Rows)
							{
								DataRow dataRow = (DataRow)obj;
								list.Add(string.Concat(new string[]
								{
									"\"",
									dataRow["OWNER"].ToString(),
									"\".\"",
									dataRow["VIEW_NAME"].ToString(),
									"\""
								}));
							}
							goto IL_13C;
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
					dataTable = oleDbConnection.GetSchema("Tables");
					DataRow[] array = dataTable.Select("[TABLE_TYPE]='VIEW'");
					for (int i = 0; i < array.Length; i++)
					{
						string text = Conversions.ToString(array[i]["TABLE_NAME"]);
						if (!text.StartsWith("~"))
						{
							list.Add(text);
						}
					}
					IL_13C:
					oleDbConnection.Close();
				}
				else
				{
					list = O00O0_oo_.oo___O0OO.0.()[this.Name].o.00_0o.();
				}
				object result;
				if (O0_0_O__.oO.oO_o__.())
				{
					result = list.ToArray();
				}
				else
				{
					result = list;
				}
				return result;
			}
		}

		/// <summary>
		/// 返回数据源的类型，1表示Access，2表示SQL Server，3表示Oracle
		/// </summary>
		// Token: 0x1700075C RID: 1884
		// (get) Token: 0x06002274 RID: 8820 RVA: 0x000F6F08 File Offset: 0x000F5108
		public int SourceType
		{
			get
			{
				int result;
				if (O00O0_oo_.O.o0o_.().ContainsKey(this.Name))
				{
					result = (int)OooOOoOOo.oOooo_.OO_0o0.(O00O0_oo_.O.o0o_.()[this.Name]);
				}
				else if (O00O0_oo_.oo___O0OO.0.().ContainsKey(this.Name))
				{
					DataServerTypeEnum oo.o00. = O00O0_oo_.oo___O0OO.0.()[this.Name].Oo.o00.;
					if (oo.o00. == DataServerTypeEnum.Access || oo.o00. == DataServerTypeEnum.Buildin)
					{
						result = 1;
					}
					else
					{
						result = (int)O00O0_oo_.oo___O0OO.0.()[this.Name].Oo.o00.;
					}
				}
				return result;
			}
		}

		/// <summary>
		/// 开启事务
		/// </summary>
		// Token: 0x06002275 RID: 8821 RVA: 0x000F6F8C File Offset: 0x000F518C
		[o_00__("2933")]
		public void BeginTransaction()
		{
			if (this.oooO_OO_o.O0.())
			{
				OleDbConnection oleDbConnection = O00O0_oo_.O.o0o_.()[this.Name];
				if (!OO_00oOO.Connections.oooO_OO_o.O0..ContainsKey(oleDbConnection))
				{
					if (oleDbConnection.State != ConnectionState.Open)
					{
						oleDbConnection.Open();
					}
					OleDbTransaction value = oleDbConnection.BeginTransaction();
					OO_00oOO.Connections.oooO_OO_o.O0..Add(oleDbConnection, value);
				}
			}
		}

		/// <summary>
		/// 提交事务
		/// </summary>
		// Token: 0x06002276 RID: 8822 RVA: 0x000F6FEC File Offset: 0x000F51EC
		[o_00__("2933")]
		public void Commit()
		{
			if (this.oooO_OO_o.O0.())
			{
				OleDbConnection oleDbConnection = O00O0_oo_.O.o0o_.()[this.Name];
				if (OO_00oOO.Connections.oooO_OO_o.O0..ContainsKey(oleDbConnection))
				{
					OleDbTransaction oleDbTransaction = OO_00oOO.Connections.oooO_OO_o.O0.[oleDbConnection];
					OO_00oOO.Connections.oooO_OO_o.O0..Remove(oleDbConnection);
					oleDbTransaction.Commit();
					if (oleDbConnection.State == ConnectionState.Open)
					{
						oleDbConnection.Close();
					}
				}
			}
		}

		/// <summary>
		/// 回滚事务
		/// </summary>
		// Token: 0x06002277 RID: 8823 RVA: 0x000F705C File Offset: 0x000F525C
		[o_00__("2933")]
		public void Rollback()
		{
			if (this.oooO_OO_o.O0.())
			{
				OleDbConnection oleDbConnection = O00O0_oo_.O.o0o_.()[this.Name];
				if (OO_00oOO.Connections.oooO_OO_o.O0..ContainsKey(oleDbConnection))
				{
					OleDbTransaction oleDbTransaction = OO_00oOO.Connections.oooO_OO_o.O0.[oleDbConnection];
					OO_00oOO.Connections.oooO_OO_o.O0..Remove(oleDbConnection);
					oleDbTransaction.Rollback();
					if (oleDbConnection.State == ConnectionState.Open)
					{
						oleDbConnection.Close();
					}
				}
			}
		}

		// Token: 0x06002278 RID: 8824 RVA: 0x000F70CC File Offset: 0x000F52CC
		private bool <<EMPTY_NAME>>()
		{
			bool result;
			if (!O00O0_oo_.O.o0o_.().ContainsKey(this.Name))
			{
				if (O00O0_oo_.oo___O0OO.0.().ContainsKey(this.Name))
				{
					MessageBox.Show("Web数据源不支持事务", "提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
				}
				result = false;
			}
			else
			{
				result = true;
			}
			return result;
		}

		// Token: 0x04000E4D RID: 3661
		private string <<EMPTY_NAME>>;

		// Token: 0x04000E4E RID: 3662
		private string <<EMPTY_NAME>>;
	}
}
