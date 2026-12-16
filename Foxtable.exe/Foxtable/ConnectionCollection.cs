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
	// Token: 0x020002A4 RID: 676
	[o_00__("1944")]
	[EditorBrowsable(EditorBrowsableState.Never)]
	[ComVisible(true)]
	public class ConnectionCollection : IEnumerable<Connection>
	{
		// Token: 0x06002279 RID: 8825 RVA: 0x000F7117 File Offset: 0x000F5317
		public ConnectionCollection()
		{
			this.oooO_OO_o.O0. = new Dictionary<OleDbConnection, OleDbTransaction>();
		}

		/// <summary>
		/// 数据源的数量
		/// </summary>
		// Token: 0x1700075D RID: 1885
		// (get) Token: 0x0600227A RID: 8826 RVA: 0x000F712A File Offset: 0x000F532A
		public int Count
		{
			get
			{
				return O00O0_oo_.O.o0o_.().Count + O00O0_oo_.oo___O0OO.0.().Count;
			}
		}

		/// <summary>
		/// 判断是否包括指定名称的数据源
		/// </summary>
		/// <param name="ConnectionName">数据源名称</param>
		// Token: 0x0600227B RID: 8827 RVA: 0x000F7144 File Offset: 0x000F5344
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

		// Token: 0x1700075E RID: 1886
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

		// Token: 0x1700075F RID: 1887
		// (get) Token: 0x0600227D RID: 8829 RVA: 0x000F724C File Offset: 0x000F544C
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

		// Token: 0x17000760 RID: 1888
		// (get) Token: 0x0600227E RID: 8830 RVA: 0x000F739C File Offset: 0x000F559C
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

		/// <summary>
		/// 删除指定名称的额数据源
		/// </summary>
		/// <param name="ConnectionName">数据源名称</param>
		// Token: 0x0600227F RID: 8831 RVA: 0x000F7498 File Offset: 0x000F5698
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

		/// <summary>
		/// 增加数据源
		/// </summary>
		/// <param name="ConnectionName">数据源名称</param>
		/// <param name="ConnectionString">连接字符串</param>
		// Token: 0x06002280 RID: 8832 RVA: 0x000F7524 File Offset: 0x000F5724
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

		// Token: 0x06002281 RID: 8833 RVA: 0x000F7654 File Offset: 0x000F5854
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

		/// <summary>
		/// 测试指定的连接字符串能否连通
		/// </summary>
		/// <param name="ConnectionString">连接字符串</param>
		/// <param name="ErrMsg">指定一个字符串变量，用于获取导致数据源无法连接的错误原因</param>
		// Token: 0x06002282 RID: 8834 RVA: 0x000F76CC File Offset: 0x000F58CC
		public bool TryConnect(string ConnectionString, ref string ErrMsg = "")
		{
			return this.TestConnString(ConnectionString, ref ErrMsg);
		}

		// Token: 0x06002283 RID: 8835 RVA: 0x000F76D6 File Offset: 0x000F58D6
		[EditorBrowsable(EditorBrowsableState.Never)]
		public IEnumerator<Connection> GetEnumerator()
		{
			return new O00o_0_OoO_0o();
		}

		// Token: 0x06002284 RID: 8836 RVA: 0x000F76DD File Offset: 0x000F58DD
		[EditorBrowsable(EditorBrowsableState.Never)]
		public IEnumerator GetEnumerator1()
		{
			return new O00o_0_OoO_0o();
		}

		// Token: 0x04000E4F RID: 3663
		internal Dictionary<OleDbConnection, OleDbTransaction> <<EMPTY_NAME>>;
	}
}
