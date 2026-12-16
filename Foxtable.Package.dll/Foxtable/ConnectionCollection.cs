using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data.OleDb;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x02000294 RID: 660
	[ComVisible(true)]
	[o_00__("1944")]
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class ConnectionCollection : IEnumerable<Connection>
	{
		// Token: 0x06002054 RID: 8276 RVA: 0x000D757B File Offset: 0x000D577B
		public ConnectionCollection()
		{
			this.oooO_OO_o.O0. = new Dictionary<OleDbConnection, OleDbTransaction>();
		}

		// Token: 0x17000758 RID: 1880
		// (get) Token: 0x06002055 RID: 8277 RVA: 0x000D758E File Offset: 0x000D578E
		public int Count
		{
			get
			{
				return O00O0_oo_.O.o0o_.().Count + O00O0_oo_.oo___O0OO.0.().Count;
			}
		}

		// Token: 0x06002056 RID: 8278 RVA: 0x000D75A8 File Offset: 0x000D57A8
		public bool Contains(string ConnectionName)
		{
			bool result;
			if (O00O0_oo_.O.o0o_.().ContainsKey(ConnectionName) || O00O0_oo_.oo___O0OO.0.().ContainsKey(ConnectionName))
			{
				result = true;
			}
			else
			{
				try
				{
					Dictionary<string, OleDbConnection>.KeyCollection.Enumerator enumerator = O00O0_oo_.O.o0o_.().Keys.GetEnumerator();
					while (enumerator.MoveNext())
					{
						if (Operators.CompareString(enumerator.Current, ConnectionName, true) == 0)
						{
							return true;
						}
					}
				}
				finally
				{
					Dictionary<string, OleDbConnection>.KeyCollection.Enumerator enumerator;
					((IDisposable)enumerator).Dispose();
				}
				try
				{
					Dictionary<string, OO00OOO>.KeyCollection.Enumerator enumerator2 = O00O0_oo_.oo___O0OO.0.().Keys.GetEnumerator();
					while (enumerator2.MoveNext())
					{
						if (Operators.CompareString(enumerator2.Current, ConnectionName, true) == 0)
						{
							return true;
						}
					}
				}
				finally
				{
					Dictionary<string, OO00OOO>.KeyCollection.Enumerator enumerator2;
					((IDisposable)enumerator2).Dispose();
				}
				result = false;
			}
			return result;
		}

		// Token: 0x17000759 RID: 1881
		[EditorBrowsable(EditorBrowsableState.Never)]
		public Connection this[object A_0]
		{
			get
			{
				int index = -1;
				Connection result;
				if (int.TryParse(A_0.ToString(), out index))
				{
					result = this.get_Item(index);
				}
				else
				{
					result = this.get_Item(A_0.ToString());
				}
				return result;
			}
		}

		// Token: 0x1700075A RID: 1882
		// (get) Token: 0x06002058 RID: 8280 RVA: 0x000D76B0 File Offset: 0x000D58B0
		[EditorBrowsable(EditorBrowsableState.Never)]
		public Connection Item
		{
			get
			{
				Connection result;
				if (O00O0_oo_.O.o0o_.().ContainsKey(ConnectionName))
				{
					OleDbConnection oleDbConnection = O00O0_oo_.O.o0o_.()[ConnectionName];
					result = new Connection(ConnectionName, oleDbConnection.ConnectionString);
				}
				else
				{
					if (!O00O0_oo_.oo___O0OO.0.().ContainsKey(ConnectionName))
					{
						try
						{
							foreach (string text in O00O0_oo_.O.o0o_.().Keys)
							{
								if (Operators.CompareString(text, ConnectionName, true) == 0)
								{
									OleDbConnection oleDbConnection2 = O00O0_oo_.O.o0o_.()[text];
									return new Connection(text, oleDbConnection2.ConnectionString);
								}
							}
						}
						finally
						{
							Dictionary<string, OleDbConnection>.KeyCollection.Enumerator enumerator;
							((IDisposable)enumerator).Dispose();
						}
						try
						{
							foreach (string text2 in O00O0_oo_.oo___O0OO.0.().Keys)
							{
								if (Operators.CompareString(text2, ConnectionName, true) == 0)
								{
									return new Connection(text2, O00O0_oo_.oo___O0OO.0.()[text2].o_.O0O_O0o0.());
								}
							}
						}
						finally
						{
							Dictionary<string, OO00OOO>.KeyCollection.Enumerator enumerator2;
							((IDisposable)enumerator2).Dispose();
						}
						throw new Exception("不存在名为\"" + ConnectionName + "\"的数据源！");
					}
					result = new Connection(ConnectionName, O00O0_oo_.oo___O0OO.0.()[ConnectionName].o_.O0O_O0o0.());
				}
				return result;
			}
		}

		// Token: 0x1700075B RID: 1883
		// (get) Token: 0x06002059 RID: 8281 RVA: 0x000D7800 File Offset: 0x000D5A00
		[EditorBrowsable(EditorBrowsableState.Never)]
		public Connection Item
		{
			get
			{
				if (Index <= O00O0_oo_.O.o0o_.().Count + O00O0_oo_.oo___O0OO.0.().Count - 1)
				{
					int num;
					try
					{
						foreach (string text in O00O0_oo_.O.o0o_.().Keys)
						{
							if (num == Index)
							{
								OleDbConnection oleDbConnection = O00O0_oo_.O.o0o_.()[text];
								return new Connection(text, oleDbConnection.ConnectionString);
							}
							num++;
						}
					}
					finally
					{
						Dictionary<string, OleDbConnection>.KeyCollection.Enumerator enumerator;
						((IDisposable)enumerator).Dispose();
					}
					try
					{
						foreach (string text2 in O00O0_oo_.oo___O0OO.0.().Keys)
						{
							if (num == Index)
							{
								return new Connection(text2, O00O0_oo_.oo___O0OO.0.()[text2].o_.O0O_O0o0.());
							}
							num++;
						}
					}
					finally
					{
						Dictionary<string, OO00OOO>.KeyCollection.Enumerator enumerator2;
						((IDisposable)enumerator2).Dispose();
					}
				}
				return null;
			}
		}

		// Token: 0x0600205A RID: 8282 RVA: 0x000D78FC File Offset: 0x000D5AFC
		public void Delete(string ConnectionName)
		{
			try
			{
				IEnumerator<DataTable> enumerator = OO_00oOO.DataTables.GetEnumerator();
				while (enumerator.MoveNext())
				{
					if (Operators.CompareString(enumerator.Current.ConnectionName, ConnectionName, true) == 0)
					{
						MessageBox.Show("该数据源仍在使用，不能被删除！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
					}
				}
			}
			finally
			{
				IEnumerator<DataTable> enumerator;
				if (enumerator != null)
				{
					enumerator.Dispose();
				}
			}
			O00O0_oo_.O.o0o_.().Remove(ConnectionName);
			O00O0_oo_.Oooo.0_o_O.().Remove(ConnectionName);
			O00O0_oo_.oo___O0OO.0.().Remove(ConnectionName);
		}

		// Token: 0x0600205B RID: 8283 RVA: 0x000D7988 File Offset: 0x000D5B88
		public void Add(string ConnectionName, string ConnectionString)
		{
			try
			{
				Dictionary<string, OleDbConnection>.KeyCollection.Enumerator enumerator = O00O0_oo_.O.o0o_.().Keys.GetEnumerator();
				while (enumerator.MoveNext())
				{
					if (Operators.CompareString(enumerator.Current, ConnectionName, true) == 0)
					{
						MessageBox.Show("数据连接\"" + ConnectionName + "\"已经存在！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
						return;
					}
				}
			}
			finally
			{
				Dictionary<string, OleDbConnection>.KeyCollection.Enumerator enumerator;
				((IDisposable)enumerator).Dispose();
			}
			try
			{
				if (ConnectionString.StartsWith("http://", StringComparison.OrdinalIgnoreCase) || ConnectionString.StartsWith("https://", StringComparison.OrdinalIgnoreCase))
				{
					OO00OOO oo00OOO = new OO00OOO(ConnectionString);
					if (oo00OOO.o_oo0O.0.())
					{
						O00O0_oo_.oo___O0OO.0.().Add(ConnectionName, oo00OOO);
					}
				}
				else
				{
					OoOO00 ooOO = new OoOO00();
					OleDbConnection oleDbConnection = new OleDbConnection(ConnectionString);
					oleDbConnection.Open();
					ooOO.oo0O.OooOO0.(true);
					oleDbConnection.Close();
					O00O0_oo_.O.o0o_.().Add(ConnectionName, oleDbConnection);
					O00O0_oo_.Oooo.0_o_O.().Add(ConnectionName, ooOO);
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show("创建外部连接\"" + ConnectionName + "\"失败，原因：\r\n\r\n" + ex.Message, "错误", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			}
		}

		// Token: 0x0600205C RID: 8284 RVA: 0x000D7AB8 File Offset: 0x000D5CB8
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool TestConnString(string ConnectionString, ref string ErrMsg = "")
		{
			bool result;
			try
			{
				if (ConnectionString.StartsWith("http://", StringComparison.OrdinalIgnoreCase) || ConnectionString.StartsWith("https://", StringComparison.OrdinalIgnoreCase))
				{
					result = new OO00OOO(ConnectionString).o_oo0O.0.();
				}
				else
				{
					OleDbConnection oleDbConnection = new OleDbConnection(ConnectionString);
					oleDbConnection.Open();
					oleDbConnection.Close();
					result = true;
				}
			}
			catch (Exception ex)
			{
				ErrMsg = ex.Message;
				result = false;
			}
			return result;
		}

		// Token: 0x0600205D RID: 8285 RVA: 0x000D7B30 File Offset: 0x000D5D30
		public bool TryConnect(string ConnectionString, ref string ErrMsg = "")
		{
			return this.TestConnString(ConnectionString, ref ErrMsg);
		}

		// Token: 0x0600205E RID: 8286 RVA: 0x000D7B3A File Offset: 0x000D5D3A
		[EditorBrowsable(EditorBrowsableState.Never)]
		public IEnumerator<Connection> GetEnumerator()
		{
			return new O00o_0_OoO_0o();
		}

		// Token: 0x0600205F RID: 8287 RVA: 0x000D7B41 File Offset: 0x000D5D41
		[EditorBrowsable(EditorBrowsableState.Never)]
		public IEnumerator GetEnumerator1()
		{
			return new O00o_0_OoO_0o();
		}

		// Token: 0x04000D69 RID: 3433
		internal Dictionary<OleDbConnection, OleDbTransaction> <<EMPTY_NAME>>;
	}
}
