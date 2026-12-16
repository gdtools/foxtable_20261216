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
	// Token: 0x02000293 RID: 659
	[ComVisible(true)]
	public class Connection
	{
		// Token: 0x06002043 RID: 8259 RVA: 0x000D6E21 File Offset: 0x000D5021
		public Connection(string A_0, string A_1)
		{
			this.oooO_OO_o.O0. = A_0;
			this.o_.0o_O_O0O. = A_1;
		}

		// Token: 0x17000750 RID: 1872
		// (get) Token: 0x06002044 RID: 8260 RVA: 0x000D6E37 File Offset: 0x000D5037
		public string Name
		{
			get
			{
				return this.oooO_OO_o.O0.;
			}
		}

		// Token: 0x17000751 RID: 1873
		// (get) Token: 0x06002045 RID: 8261 RVA: 0x000D6E3F File Offset: 0x000D503F
		public string ConnectionString
		{
			get
			{
				return this.o_.0o_O_O0O.;
			}
		}

		// Token: 0x17000752 RID: 1874
		// (get) Token: 0x06002046 RID: 8262 RVA: 0x000D6E48 File Offset: 0x000D5048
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

		// Token: 0x17000753 RID: 1875
		// (get) Token: 0x06002047 RID: 8263 RVA: 0x000D6E84 File Offset: 0x000D5084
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

		// Token: 0x17000754 RID: 1876
		// (get) Token: 0x06002048 RID: 8264 RVA: 0x000D6EC4 File Offset: 0x000D50C4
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

		// Token: 0x17000755 RID: 1877
		// (get) Token: 0x06002049 RID: 8265 RVA: 0x000D6F04 File Offset: 0x000D5104
		// (set) Token: 0x0600204A RID: 8266 RVA: 0x000D6F3A File Offset: 0x000D513A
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

		// Token: 0x17000756 RID: 1878
		// (get) Token: 0x0600204B RID: 8267 RVA: 0x000D6F64 File Offset: 0x000D5164
		// (set) Token: 0x0600204C RID: 8268 RVA: 0x000D6FA2 File Offset: 0x000D51A2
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

		// Token: 0x0600204D RID: 8269 RVA: 0x000D6FCC File Offset: 0x000D51CC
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

		// Token: 0x0600204E RID: 8270 RVA: 0x000D71E0 File Offset: 0x000D53E0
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

		// Token: 0x17000757 RID: 1879
		// (get) Token: 0x0600204F RID: 8271 RVA: 0x000D736C File Offset: 0x000D556C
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

		// Token: 0x06002050 RID: 8272 RVA: 0x000D73F0 File Offset: 0x000D55F0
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

		// Token: 0x06002051 RID: 8273 RVA: 0x000D7450 File Offset: 0x000D5650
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

		// Token: 0x06002052 RID: 8274 RVA: 0x000D74C0 File Offset: 0x000D56C0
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

		// Token: 0x06002053 RID: 8275 RVA: 0x000D7530 File Offset: 0x000D5730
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

		// Token: 0x04000D67 RID: 3431
		private string <<EMPTY_NAME>>;

		// Token: 0x04000D68 RID: 3432
		private string <<EMPTY_NAME>>;
	}
}
