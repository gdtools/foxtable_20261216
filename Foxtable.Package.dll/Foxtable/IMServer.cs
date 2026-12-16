using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.Common;
using System.Data.OleDb;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Windows.Forms;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x020002DF RID: 735
	[ComVisible(true)]
	[o_00__("2979")]
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class IMServer
	{
		// Token: 0x060026FB RID: 9979 RVA: 0x00108AFC File Offset: 0x00106CFC
		public IMServer(string A_0)
		{
			this.Oo.0o0_OO0O0oo. = -1;
			this.oO__o00._o. = -1;
			this.o0oO0.0O_oO. = true;
			this.OO.Oo_00. = 30;
			this.O_oO.__00_o. = 100;
			this.o0.o0_O. = true;
			this.o0OO.oo. = new ReaderWriterLock();
			this.o0O.Oo. = new IMUserCollections();
			this.o0OO.oo. = new Queue<O_oO_>();
			this.Oo.0O0_. = 81920;
			this.oO0O.O. = 81920;
			this.o0oO0.0O_oO. = new Dictionary<string, o000_oo00o0O>();
			this.o0oO0.0O_oO. = new Dictionary<string, OoO>();
			this.o0OO.oo. = new Dictionary<string, o000_Oo>();
			this.Oo.0o0_OO0O0oo. = A_0;
		}

		// Token: 0x170008B5 RID: 2229
		// (get) Token: 0x060026FC RID: 9980 RVA: 0x00108B9A File Offset: 0x00106D9A
		public IMUserCollections Users
		{
			get
			{
				return this.o0O.Oo.;
			}
		}

		// Token: 0x170008B6 RID: 2230
		// (get) Token: 0x060026FD RID: 9981 RVA: 0x00108BA2 File Offset: 0x00106DA2
		[EditorBrowsable(EditorBrowsableState.Never)]
		public string Name
		{
			get
			{
				return this.Oo.0o0_OO0O0oo.;
			}
		}

		// Token: 0x170008B7 RID: 2231
		// (get) Token: 0x060026FE RID: 9982 RVA: 0x00108BAA File Offset: 0x00106DAA
		public bool Ready
		{
			get
			{
				return !this.o0.o0_O.;
			}
		}

		// Token: 0x170008B8 RID: 2232
		// (get) Token: 0x060026FF RID: 9983 RVA: 0x00108BB5 File Offset: 0x00106DB5
		// (set) Token: 0x06002700 RID: 9984 RVA: 0x00108BBD File Offset: 0x00106DBD
		public string ServerIP
		{
			get
			{
				return this.o0oO0.0O_oO.;
			}
			set
			{
				this.o0oO0.0O_oO. = value;
			}
		}

		// Token: 0x170008B9 RID: 2233
		// (get) Token: 0x06002701 RID: 9985 RVA: 0x00108BC6 File Offset: 0x00106DC6
		// (set) Token: 0x06002702 RID: 9986 RVA: 0x00108BCE File Offset: 0x00106DCE
		public int ServerPort
		{
			get
			{
				return this.o0oO0.0O_oO.;
			}
			set
			{
				this.o0oO0.0O_oO. = value;
			}
		}

		// Token: 0x170008BA RID: 2234
		// (get) Token: 0x06002703 RID: 9987 RVA: 0x00108BD7 File Offset: 0x00106DD7
		// (set) Token: 0x06002704 RID: 9988 RVA: 0x00108BDF File Offset: 0x00106DDF
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool MonitorHeartbeat
		{
			get
			{
				return this.o0oO0.0O_oO.;
			}
			set
			{
				this.o0oO0.0O_oO. = value;
			}
		}

		// Token: 0x170008BB RID: 2235
		// (get) Token: 0x06002705 RID: 9989 RVA: 0x00108BE8 File Offset: 0x00106DE8
		// (set) Token: 0x06002706 RID: 9990 RVA: 0x00108BF0 File Offset: 0x00106DF0
		public int HeartbeatInterval
		{
			get
			{
				return this.OO.Oo_00.;
			}
			set
			{
				if (value < 5)
				{
					value = 5;
				}
				this.OO.Oo_00. = value;
			}
		}

		// Token: 0x170008BC RID: 2236
		// (get) Token: 0x06002707 RID: 9991 RVA: 0x00108C00 File Offset: 0x00106E00
		// (set) Token: 0x06002708 RID: 9992 RVA: 0x00108C08 File Offset: 0x00106E08
		public int HeartbeatTimeout
		{
			get
			{
				return this.O_oO.__00_o.;
			}
			set
			{
				if (value < 10)
				{
					value = 10;
				}
				this.O_oO.__00_o. = value;
			}
		}

		// Token: 0x170008BD RID: 2237
		// (get) Token: 0x06002709 RID: 9993 RVA: 0x00108C1A File Offset: 0x00106E1A
		// (set) Token: 0x0600270A RID: 9994 RVA: 0x00108C22 File Offset: 0x00106E22
		[EditorBrowsable(EditorBrowsableState.Never)]
		public int ReceiveBufferSize
		{
			get
			{
				return this.Oo.0O0_.;
			}
			set
			{
				this.Oo.0O0_. = value;
			}
		}

		// Token: 0x170008BE RID: 2238
		// (get) Token: 0x0600270B RID: 9995 RVA: 0x00108C2B File Offset: 0x00106E2B
		// (set) Token: 0x0600270C RID: 9996 RVA: 0x00108C33 File Offset: 0x00106E33
		[EditorBrowsable(EditorBrowsableState.Never)]
		public int SendBufferSize
		{
			get
			{
				return this.oO0O.O.;
			}
			set
			{
				this.oO0O.O. = value;
			}
		}

		// Token: 0x170008BF RID: 2239
		// (get) Token: 0x0600270D RID: 9997 RVA: 0x00108C3C File Offset: 0x00106E3C
		// (set) Token: 0x0600270E RID: 9998 RVA: 0x00108C44 File Offset: 0x00106E44
		public bool Buildin
		{
			get
			{
				return this.oO__o00._o.;
			}
			set
			{
				DataRow dataRow = O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.O_Ooo_0.OOooO.()].Rows.Find(new object[]
				{
					"User",
					oooOo.o0_0_o00._.
				});
				if (dataRow != null && Operators.CompareString(dataRow["Config"].ToString(), "1", true) == 0)
				{
					this.oO__o00._o. = value;
				}
			}
		}

		// Token: 0x170008C0 RID: 2240
		// (get) Token: 0x0600270F RID: 9999 RVA: 0x00108CAF File Offset: 0x00106EAF
		internal Dictionary<string, o000_oo00o0O> MeetingInfos
		{
			get
			{
				return this.o0oO0.0O_oO.;
			}
		}

		// Token: 0x170008C1 RID: 2241
		// (get) Token: 0x06002710 RID: 10000 RVA: 0x00108CB7 File Offset: 0x00106EB7
		// (set) Token: 0x06002711 RID: 10001 RVA: 0x00108CC0 File Offset: 0x00106EC0
		[o_00__("3247")]
		public string PortRange
		{
			get
			{
				return this.O._O_oOo.;
			}
			set
			{
				this.O._O_oOo. = value;
				this.Oo.0o0_OO0O0oo. = -1;
				this.oO__o00._o. = -1;
				if (Operators.CompareString(value, "", true) > 0)
				{
					string[] array = value.Split(new char[]
					{
						'/',
						'\\'
					});
					if (array.Length >= 1 && int.TryParse(array[0], out this.Oo.0o0_OO0O0oo.))
					{
						this.Oo.0o0_OO0O0oo. = Math.Max(0, this.Oo.0o0_OO0O0oo.);
					}
					if (array.Length >= 2 && int.TryParse(array[1], out this.oO__o00._o.))
					{
						this.oO__o00._o. = Math.Min(65535, this.oO__o00._o.);
					}
				}
			}
		}

		// Token: 0x06002712 RID: 10002 RVA: 0x00108D5C File Offset: 0x00106F5C
		[o_00__("3024")]
		public bool Start()
		{
			bool result;
			if (this.o0OO.oo. != null)
			{
				MessageBox.Show("此IMServer已经启动，请先停止，才能重新启动！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
				result = false;
			}
			else if (this.o0oO0.0O_oO. == 0)
			{
				MessageBox.Show("必须同时指定端口,才能启动IMServer!", "提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
				result = false;
			}
			else
			{
				this.Users.oO.O00.();
				try
				{
					IPEndPoint localEP;
					if (Operators.CompareString(this.o0oO0.0O_oO., "", true) == 0)
					{
						localEP = new IPEndPoint(IPAddress.Any, this.o0oO0.0O_oO.);
					}
					else
					{
						localEP = new IPEndPoint(IPAddress.Parse(this.o0oO0.0O_oO.), this.o0oO0.0O_oO.);
					}
					this.o0OO.oo. = new UdpClient(localEP);
					this.o0OO.oo..Client.ReceiveBufferSize = this.ReceiveBufferSize;
					this.o0OO.oo..Client.SendBufferSize = this.SendBufferSize;
					o0000O___0.ooo__O00.0.(this.o0OO.oo.);
					this.o0.o0_O. = false;
					this.o__0_OOo.o.();
					this.OOoO.0_OO0_.();
					this.O_oo_._0O_O0.();
					result = true;
				}
				catch (Exception a_)
				{
					this.o0.o0_O. = true;
					if (this.o0OO.oo. != null)
					{
						this.o0OO.oo..Close();
						this.o0OO.oo. = null;
					}
					O0_0_O__.o0OOo__._o.(a_, "启动IMServer");
					result = false;
				}
			}
			return result;
		}

		// Token: 0x06002713 RID: 10003 RVA: 0x00108EA4 File Offset: 0x001070A4
		public void Stop()
		{
			this.o0.o0_O. = true;
			this.o0OO.oo..AcquireWriterLock(-1);
			Exception ex = null;
			try
			{
				try
				{
					foreach (IMUser imuser in this.Users)
					{
						string a_ = "&3\v" + imuser.Name + "\v" + this.Users[imuser.Name].oO_o0O.0__OO.;
						this.O0_OoO00_0.0.(imuser.Name, a_);
					}
				}
				finally
				{
					IEnumerator<IMUser> enumerator;
					if (enumerator != null)
					{
						enumerator.Dispose();
					}
				}
				this.Users.oO.O00.();
				this.MeetingInfos.Clear();
				object obj = this.o0OO.oo.;
				lock (obj)
				{
					this.o0OO.oo..Clear();
				}
				if (this.o0OO.oo. != null)
				{
					this.o0OO.oo..Close();
					this.o0OO.oo. = null;
				}
				if (this.o0O.Oo. != null)
				{
					if (this.o0O.Oo..State == ConnectionState.Open)
					{
						this.o0O.Oo..Close();
					}
					this.o0O.Oo. = null;
				}
			}
			catch (Exception ex2)
			{
				ex = ex2;
			}
			finally
			{
				this.o0OO.oo..ReleaseWriterLock();
			}
			if (ex != null)
			{
				O0_0_O__.o0OOo__._o.(ex, "关闭IMServer");
			}
		}

		// Token: 0x06002714 RID: 10004 RVA: 0x00109010 File Offset: 0x00107210
		[o_00__("3026")]
		public void KickOff(string UserName)
		{
			if (this.Users.Contains(UserName))
			{
				string a_ = "&1\v" + UserName + "\v" + this.Users[UserName].oO_o0O.0__OO.;
				this.O0_OoO00_0.0.(UserName, a_);
				a_ = "!2\v" + UserName + "\v" + this.Users[UserName].oO_o0O.0__OO.;
				try
				{
					foreach (IMUser imuser in this.Users)
					{
						if (imuser.Buddies.Contains(UserName))
						{
							this.O0_OoO00_0.0.(imuser.Name, a_);
						}
					}
				}
				finally
				{
					IEnumerator<IMUser> enumerator;
					if (enumerator != null)
					{
						enumerator.Dispose();
					}
				}
				this.Users.oO.O00.(UserName);
				Server_UserLogoutEventArgs server_UserLogoutEventArgs = new Server_UserLogoutEventArgs(UserName, this, 2);
				O00O0_oo_.OOoo0_00.O0o_O.(O00O0_oo_.O___.O_0OoO., "Server_UserLogout", new object[]
				{
					server_UserLogoutEventArgs
				}, true, "项目", false);
			}
		}

		// Token: 0x06002715 RID: 10005 RVA: 0x00109104 File Offset: 0x00107304
		private void <<EMPTY_NAME>>()
		{
			this.o0OO.oo..AcquireReaderLock(-1);
			Exception ex = null;
			try
			{
				this.o0OO.oo..BeginReceive(new AsyncCallback(this.o0O.ooo0_0.), null);
			}
			catch (Exception ex2)
			{
				ex = ex2;
			}
			finally
			{
				this.o0OO.oo..ReleaseReaderLock();
			}
			if (ex != null)
			{
				this.Stop();
				O0_0_O__.o0OOo__._o.(ex, "IMServer异步接收");
			}
		}

		// Token: 0x06002716 RID: 10006 RVA: 0x00109188 File Offset: 0x00107388
		private void <<EMPTY_NAME>>(IAsyncResult A_0)
		{
			if (!this.o0.o0_O.)
			{
				this.o0OO.oo..AcquireReaderLock(-1);
				Exception ex = null;
				try
				{
					IPEndPoint ipendPoint = new IPEndPoint(IPAddress.Any, 0);
					byte[] array = this.o0OO.oo..EndReceive(A_0, ref ipendPoint);
					string text = Encoding.Unicode.GetString(array);
					if (Operators.CompareString(text, "", true) > 0)
					{
						if (Operators.CompareString(text, "\u0005\v\u0005", true) == 0)
						{
							this.o0OO.oo..Send(array, array.Length, ipendPoint);
						}
						else if (text.StartsWith("#\v"))
						{
							string[] array2 = text.Split(new char[]
							{
								'\v'
							});
							if (this.Users.Contains(array2[1]) && Operators.CompareString(this.Users[array2[1]].oO_o0O.0__OO., array2[2], true) == 0)
							{
								this.o0OO.oo..Send(array, array.Length, ipendPoint);
								this.Users[array2[1]].LastHeartbeatTime = DateTime.Now;
							}
						}
						else if (text.StartsWith("=$\v"))
						{
							string[] array3 = text.Split(new char[]
							{
								'\v'
							});
							if (array3.Length == 5)
							{
								if (array3[1].StartsWith("\"") && array3[1].EndsWith("\""))
								{
									this.o0OO.oo..Enqueue(new O_oO_(ipendPoint, text));
								}
								else if (this.Users.Contains(array3[1]) && this.Users.Contains(array3[2]) && Operators.CompareString(this.Users[array3[2]].oO_o0O.0__OO., array3[4], true) == 0)
								{
									text = string.Concat(new string[]
									{
										"$\v",
										array3[2],
										"\v",
										array3[3],
										"\v",
										array3[4]
									});
									this.O0_OoO00_0.0.(array3[1], text);
								}
								else
								{
									text = "$\v" + array3[2] + "\v" + array3[3];
									this.o0O.Oo..CommandText = "Insert Into [Messages] ([Receiver],[Time],[Content]) Values(?, #" + Strings.Format(DateTime.Now, "MM/dd/yyyy HH:mm:ss") + "#,?)";
									this.o0O.Oo..Parameters.Clear();
									this.o0O.Oo..Parameters.Add(new OleDbParameter("@p1", array3[1]));
									this.o0O.Oo..Parameters.Add(new OleDbParameter("@p2", text));
									this.o0O.Oo..ExecuteNonQuery();
								}
							}
						}
						else if (text.StartsWith("*\v"))
						{
							string[] array4 = text.Split(new char[]
							{
								'\v'
							});
							if (array4.Length == 7 && this.Users.Contains(array4[1]) && Operators.CompareString(this.Users[array4[1]].oO_o0O.0__OO., array4[2], true) == 0)
							{
								string s = "{OK}";
								byte[] bytes = Encoding.Unicode.GetBytes(s);
								this.o0OO.oo..Send(bytes, bytes.Length, ipendPoint);
								new Thread(new ParameterizedThreadStart(this.OOoO.0_OO0_.)).Start(array4);
							}
						}
						else if (text.StartsWith("*1\v"))
						{
							string[] array5 = text.Split(new char[]
							{
								'\v'
							});
							if (array5.Length == 6)
							{
								char value = '\v';
								if (this.Users.Contains(array5[1]) && this.Users.Contains(array5[2]) && Operators.CompareString(this.Users[array5[2]].oO_o0O.0__OO., array5[3], true) == 0)
								{
									text = string.Concat(new string[]
									{
										"*1",
										Conversions.ToString(value),
										array5[2],
										Conversions.ToString(value),
										array5[3],
										Conversions.ToString(value),
										array5[4],
										Conversions.ToString(value),
										array5[5]
									});
									this.O0_OoO00_0.0.(array5[1], text);
								}
								else
								{
									text = string.Concat(new string[]
									{
										"*1",
										Conversions.ToString(value),
										array5[2],
										Conversions.ToString(value),
										array5[4],
										Conversions.ToString(value),
										array5[5]
									});
									this.o0O.Oo..CommandText = "Insert Into [Messages] ([Receiver],[Time],[Content]) Values(?, #" + Strings.Format(DateTime.Now, "MM/dd/yyyy HH:mm:ss") + "#, ?)";
									this.o0O.Oo..Parameters.Clear();
									this.o0O.Oo..Parameters.Add(new OleDbParameter("@p1", array5[1]));
									this.o0O.Oo..Parameters.Add(new OleDbParameter("@p2", text));
									this.o0O.Oo..ExecuteNonQuery();
								}
							}
						}
						else if (text.StartsWith("*2\v"))
						{
							string[] array6 = text.Split(new char[]
							{
								'\v'
							});
							if (array6.Length == 4 && this.MeetingInfos.ContainsKey(array6[3]) && this.Users.Contains(array6[1]) && Operators.CompareString(this.MeetingInfos[array6[3]].oO0O0o__.O0__.(), array6[1], true) == 0 && Operators.CompareString(this.Users[array6[1]].oO_o0O.0__OO., array6[2], true) == 0)
							{
								this.o0O.Oo..CommandText = "Delete From [Meetings] Where [MeetingKey]  = '" + array6[3] + "'";
								this.o0O.Oo..ExecuteNonQuery();
								try
								{
									foreach (string text2 in this.MeetingInfos[array6[3]].oO0O0o__.O0__.())
									{
										if (this.Users.Contains(text2))
										{
											this.O0_OoO00_0.0.(text2, text);
										}
									}
								}
								finally
								{
									List<string>.Enumerator enumerator;
									((IDisposable)enumerator).Dispose();
								}
								this.MeetingInfos.Remove(array6[3]);
							}
						}
						else if (text.StartsWith("*3\v"))
						{
							string[] array7 = text.Split(new char[]
							{
								'\v'
							});
							if (array7.Length == 5 && this.MeetingInfos.ContainsKey(array7[3]) && this.Users.Contains(array7[1]) && Operators.CompareString(this.MeetingInfos[array7[3]].oO0O0o__.O0__.(), array7[1], true) == 0 && Operators.CompareString(this.Users[array7[1]].oO_o0O.0__OO., array7[2], true) == 0)
							{
								this.MeetingInfos[array7[3]].oO.__o0_00.(array7[4]);
								this.o0O.Oo..CommandText = string.Concat(new string[]
								{
									"Update [Meetings] Set [Members] = '",
									array7[4],
									"' Where [MeetingKey]  = '",
									array7[3],
									"'"
								});
								this.o0O.Oo..ExecuteNonQuery();
							}
						}
						else if (text.StartsWith("%1\v"))
						{
							string[] array8 = text.Split(new char[]
							{
								'\v'
							});
							char value2 = '\v';
							if (array8.Length == 9)
							{
								if (this.Users.Contains(array8[1]) && Operators.CompareString(this.Users[array8[1]].oO_o0O.0__OO., array8[2], true) == 0 && this.Users.Contains(array8[3]) && Operators.CompareString(this.Users[array8[3]].oO_o0O.0__OO., array8[4], true) == 0)
								{
									text = string.Concat(new string[]
									{
										"%1",
										Conversions.ToString(value2),
										array8[1],
										Conversions.ToString(value2),
										array8[5],
										Conversions.ToString(value2),
										array8[6],
										Conversions.ToString(value2),
										array8[7],
										Conversions.ToString(value2),
										ipendPoint.ToString(),
										Conversions.ToString(value2),
										array8[8]
									});
									this.O0_OoO00_0.0.(array8[3], text);
								}
							}
							else if (array8.Length == 4 && this.Users.Contains(array8[1]))
							{
								string ipString = array8[3].Substring(0, array8[3].IndexOf(":"));
								string value3 = array8[3].Substring(array8[3].IndexOf(":") + 1);
								IPEndPoint endPoint = new IPEndPoint(IPAddress.Parse(ipString), Conversions.ToInteger(value3));
								byte[] bytes2 = Encoding.Unicode.GetBytes(array8[2]);
								this.o0OO.oo..Send(bytes2, bytes2.Length, endPoint);
							}
						}
						else if (text.StartsWith("%2\v"))
						{
							string[] array9 = text.Split(new char[]
							{
								'\v'
							});
							char value4 = '\v';
							if (array9.Length == 8)
							{
								if (this.Users.Contains(array9[1]) && Operators.CompareString(this.Users[array9[1]].oO_o0O.0__OO., array9[2], true) == 0 && this.Users.Contains(array9[5]) && Operators.CompareString(this.Users[array9[5]].oO_o0O.0__OO., array9[6], true) == 0)
								{
									text = string.Concat(new string[]
									{
										"%2",
										Conversions.ToString(value4),
										array9[1],
										Conversions.ToString(value4),
										array9[3],
										Conversions.ToString(value4),
										array9[4],
										Conversions.ToString(value4),
										ipendPoint.ToString(),
										Conversions.ToString(value4),
										array9[7]
									});
									this.O0_OoO00_0.0.(array9[5], text);
								}
							}
							else if (array9.Length == 3 && this.Users.Contains(array9[1]))
							{
								string ipString2 = array9[2].Substring(0, array9[2].IndexOf(":"));
								string value5 = array9[2].Substring(array9[2].IndexOf(":") + 1);
								IPEndPoint endPoint2 = new IPEndPoint(IPAddress.Parse(ipString2), Conversions.ToInteger(value5));
								byte[] bytes3 = Encoding.Unicode.GetBytes(ipendPoint.ToString());
								this.o0OO.oo..Send(bytes3, bytes3.Length, endPoint2);
							}
						}
						else if (text.StartsWith("%02\v"))
						{
							string[] array10 = text.Split(new char[]
							{
								'\v'
							});
							char value6 = '\v';
							if (array10.Length == 5 && this.Users.Contains(array10[1]) && Operators.CompareString(this.Users[array10[1]].oO_o0O.0__OO., array10[2], true) == 0)
							{
								string ipString3 = array10[3].Substring(0, array10[3].IndexOf(":"));
								string value7 = array10[3].Substring(array10[3].IndexOf(":") + 1);
								IPEndPoint endPoint3 = new IPEndPoint(IPAddress.Parse(ipString3), Conversions.ToInteger(value7));
								byte[] bytes4 = Encoding.Unicode.GetBytes(string.Concat(new string[]
								{
									"%02",
									Conversions.ToString(value6),
									array10[4],
									Conversions.ToString(value6),
									ipendPoint.ToString()
								}));
								this.o0OO.oo..Send(bytes4, bytes4.Length, endPoint3);
							}
						}
						else if (text.StartsWith("%10\v"))
						{
							string[] array11 = text.Split(new char[]
							{
								'\v'
							});
							if (array11.Length == 7 && this.Users.Contains(array11[1]) && Operators.CompareString(this.Users[array11[1]].oO_o0O.0__OO., array11[2], true) == 0 && this.Users.Contains(array11[4]) && Operators.CompareString(this.Users[array11[4]].oO_o0O.0__OO., array11[5], true) == 0)
							{
								new Thread(new ThreadStart(new oO_o0O_0
								{
									o0OOo.O_00o_O. = ipendPoint,
									o0OOo.O_00o_O. = array11[3],
									o0OOo.O_00o_O. = this.Users[array11[1]],
									oOoO0oO0o._. = this.Users[array11[4]],
									oOoO0oO0o._. = array11[6],
									o00o_o._Oo. = this
								}.o0OOo.O_00o_O.)).Start();
							}
						}
						else if (text.StartsWith("%3\v"))
						{
							string[] array12 = text.Split(new char[]
							{
								'\v'
							});
							if (array12.Length == 6 && this.Users.Contains(array12[1]) && Operators.CompareString(this.Users[array12[1]].oO_o0O.0__OO., array12[2], true) == 0)
							{
								string text3 = this.o0O.ooo0_0.(array12[3]);
								UdpClient udpClient = o0000O___0.O_00o._O.(this);
								o0000O___0.ooo__O00.0.(udpClient);
								udpClient.Client.ReceiveBufferSize = 81920;
								string text4 = udpClient.Client.LocalEndPoint.ToString();
								text4 = text3.Substring((OO_00oOO.ProjectPath + "QQServer\\UploadFiles\\").Length) + "\t" + text4.Substring(text4.IndexOf(":") + 1);
								byte[] bytes5 = Encoding.Unicode.GetBytes(text4);
								this.o0OO.oo..Send(bytes5, bytes5.Length, ipendPoint);
								OoO ooO = new OoO(this, udpClient, ipendPoint, text3, array12[1], array12[5], (SendTypeEnum)Conversions.ToInteger(array12[4]));
								bool flag = false;
								object obj = this.o0oO0.0O_oO.;
								lock (obj)
								{
									if (!this.o0oO0.0O_oO..ContainsKey(ooO.O_OO0.0.()))
									{
										this.o0oO0.0O_oO..Add(ooO.O_OO0.0.(), ooO);
										flag = true;
									}
								}
								if (flag)
								{
									new Thread(new ThreadStart(ooO.O0_.Oo0OOO.)).Start();
								}
							}
						}
						else if (text.StartsWith("%4\v"))
						{
							string[] array13 = text.Split(new char[]
							{
								'\v'
							});
							if (array13.Length == 4 && this.Users.Contains(array13[1]) && Operators.CompareString(this.Users[array13[1]].oO_o0O.0__OO., array13[2], true) == 0)
							{
								object[] parameter = new object[]
								{
									array13[3],
									ipendPoint
								};
								new Thread(new ParameterizedThreadStart(this.o_.O0ooOo.)).Start(parameter);
							}
						}
						else if (text.StartsWith("%9\v"))
						{
							string[] array14 = text.Split(new char[]
							{
								'\v'
							});
							if (array14.Length == 4 && this.Users.Contains(array14[1]) && Operators.CompareString(this.Users[array14[1]].oO_o0O.0__OO., array14[2], true) == 0)
							{
								string text5 = Path.Combine(OO_00oOO.ProjectPath + "QQServer\\UploadFiles\\", array14[3]);
								if (!text5.StartsWith(OO_00oOO.ProjectPath + "QQServer\\UploadFiles\\") || !OO_00oOO.FileSys.FileExists(text5))
								{
									array = Encoding.Unicode.GetBytes("None");
									this.o0OO.oo..Send(array, array.Length, ipendPoint);
								}
								else
								{
									array = Encoding.Unicode.GetBytes("OK");
									this.o0OO.oo..Send(array, array.Length, ipendPoint);
									this.SendFile(array14[1], text5);
								}
							}
						}
						else
						{
							object obj2 = this.o0OO.oo.;
							lock (obj2)
							{
								this.o0OO.oo..Enqueue(new O_oO_(ipendPoint, text));
							}
						}
					}
				}
				catch (Exception ex2)
				{
					ex = ex2;
				}
				finally
				{
					this.o0OO.oo..ReleaseReaderLock();
				}
				if (ex == null)
				{
					if (!this.o0.o0_O.)
					{
						this.O_oo_._0O_O0.();
						return;
					}
				}
				else
				{
					this.Stop();
					O0_0_O__.o0OOo__._o.(ex, "IMServer异步接收回调过程");
				}
			}
		}

		// Token: 0x06002717 RID: 10007 RVA: 0x0010A250 File Offset: 0x00108450
		private void <<EMPTY_NAME>>(object A_0)
		{
			try
			{
				object[] array = (object[])A_0;
				string text = OO_00oOO.ProjectPath + "QQServer\\UploadFiles\\" + array[0].ToString();
				IPEndPoint ipendPoint = (IPEndPoint)array[1];
				if (!OO_00oOO.FileSys.FileExists(text))
				{
					this.o0O.ooo0_0.(ipendPoint, "-1");
				}
				else
				{
					UdpClient udpClient = o0000O___0.O_00o._O.(this);
					o0000O___0.ooo__O00.0.(udpClient);
					udpClient.Client.SendBufferSize = 81920;
					string text2 = udpClient.Client.LocalEndPoint.ToString();
					text2 = text2.Substring(text2.IndexOf(":") + 1);
					byte[] bytes = Encoding.Unicode.GetBytes(text2);
					this.o0OO.oo..Send(bytes, bytes.Length, ipendPoint);
					DateTime now = DateTime.Now;
					while (DateTime.Compare(DateTime.Now, now.AddSeconds(5.0)) < 0)
					{
						if (udpClient.Available > 0)
						{
							IPEndPoint ipendPoint2 = new IPEndPoint(IPAddress.Any, 0);
							byte[] bytes2 = udpClient.Receive(ref ipendPoint2);
							if (Operators.CompareString(Encoding.Unicode.GetString(bytes2), "Ping", true) == 0)
							{
								o000_Oo o000_Oo = new o000_Oo(this, udpClient, ipendPoint, text, null, o00O_O.oo0.0o0_0.(8), SendTypeEnum.ManualFile);
								object obj = this.o0OO.oo.;
								lock (obj)
								{
									this.o0OO.oo..Add(o000_Oo.o0o_.__0_O.(), o000_Oo);
								}
								o000_Oo.OO.0o0.();
								break;
							}
						}
					}
				}
			}
			catch (Exception a_)
			{
				O0_0_O__.o0OOo__._o.(a_, "");
			}
		}

		// Token: 0x06002718 RID: 10008 RVA: 0x0010A418 File Offset: 0x00108618
		[o_00__("3027")]
		public void SendFile(string UserName, string FileName)
		{
			object[] parameter = new object[]
			{
				UserName,
				FileName
			};
			new Thread(new ParameterizedThreadStart(this.OOoo00._0_.)).Start(parameter);
		}

		// Token: 0x06002719 RID: 10009 RVA: 0x0010A44C File Offset: 0x0010864C
		private void <<EMPTY_NAME>>(object A_0)
		{
			object[] array = (object[])A_0;
			string text = array[0].ToString();
			string text2 = array[1].ToString();
			string text3 = "\v";
			UdpClient udpClient = o0000O___0.O_00o._O.(this);
			o0000O___0.ooo__O00.0.(udpClient);
			udpClient.Client.SendBufferSize = 81920;
			string text4 = udpClient.Client.LocalEndPoint.ToString();
			string text5 = string.Concat(new string[]
			{
				"%8",
				text3,
				text4.Substring(text4.IndexOf(":") + 1),
				text3,
				OO_00oOO.FileSys.GetName(text2)
			});
			this.O0_OoO00_0.0.(text, text5);
			DateTime now = DateTime.Now;
			bool flag2;
			while (DateTime.Compare(DateTime.Now, now.AddSeconds(5.0)) < 0)
			{
				if (udpClient.Available > 0)
				{
					IPEndPoint a_ = new IPEndPoint(IPAddress.Any, 0);
					byte[] bytes = udpClient.Receive(ref a_);
					text5 = Encoding.Unicode.GetString(bytes);
					if (Operators.CompareString(text5, "Ping", true) == 0)
					{
						o000_Oo o000_Oo = new o000_Oo(this, udpClient, a_, text2, null, o00O_O.oo0.0o0_0.(8), SendTypeEnum.AutoFile);
						o000_Oo.O0Oo000.__. = text;
						object obj = this.o0OO.oo.;
						lock (obj)
						{
							this.o0OO.oo..Add(o000_Oo.o0o_.__0_O.(), o000_Oo);
						}
						flag2 = true;
						o000_Oo.OO.0o0.();
						break;
					}
				}
			}
			if (!flag2)
			{
				AfterSendFileEventArgs afterSendFileEventArgs = new AfterSendFileEventArgs(text, text2, false);
				O00O0_oo_.OOoo0_00.O0o_O.(O00O0_oo_.O___.O_0OoO., "Server_AfterSendFile", new object[]
				{
					afterSendFileEventArgs
				}, true, "项目", false);
			}
		}

		// Token: 0x0600271A RID: 10010 RVA: 0x0010A5FC File Offset: 0x001087FC
		private void <<EMPTY_NAME>>()
		{
			DbDataAdapter dbDataAdapter = new OleDbDataAdapter("Select * From [Meetings] Where Finish = False Or Finish Is Null ", this.o0O.Oo.);
			DataTable dataTable = new DataTable();
			dbDataAdapter.Fill(dataTable);
			try
			{
				foreach (object obj in dataTable.Rows)
				{
					DataRow dataRow = (DataRow)obj;
					o000_oo00o0O o000_oo00o0O = new o000_oo00o0O(dataRow["MeetingName"].ToString(), dataRow["MeetingKey"].ToString(), dataRow["Hostess"].ToString(), dataRow["Description"].ToString(), dataRow["Members"].ToString(), false);
					o000_oo00o0O.oO.__o0_00.(Conversions.ToDate(dataRow["DateTime"]));
					this.MeetingInfos.Add(o000_oo00o0O.o0_O._o_0_0O0.(), o000_oo00o0O);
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

		// Token: 0x0600271B RID: 10011 RVA: 0x0010A6F4 File Offset: 0x001088F4
		private void <<EMPTY_NAME>>(object A_0)
		{
			try
			{
				string[] array = (string[])A_0;
				OleDbCommand oleDbCommand = new OleDbCommand("", this.o0O.Oo.);
				oleDbCommand.CommandText = string.Concat(new string[]
				{
					"Insert Into Meetings (MeetingName,MeetingKey,Hostess,Description,[DateTime],Members,[Finish]) Values(?, '",
					array[5],
					"','",
					array[1],
					"', ?, #",
					Strings.Format(DateTime.Now, "MM/dd/yyyy HH:ss"),
					"#,'",
					array[6],
					"',False)"
				});
				this.o0O.Oo..Parameters.Clear();
				oleDbCommand.Parameters.Add(new OleDbParameter("@p1", array[3]));
				oleDbCommand.Parameters.Add(new OleDbParameter("@p2", array[4]));
				oleDbCommand.ExecuteNonQuery();
				o000_oo00o0O o000_oo00o0O = new o000_oo00o0O(array[3], array[5], array[1], array[5], array[6], false);
				this.MeetingInfos.Add(array[5], o000_oo00o0O);
				string text = "\v";
				string text2 = string.Concat(new string[]
				{
					"*",
					text,
					array[1],
					text,
					array[3],
					text,
					array[4],
					text,
					array[5],
					text,
					array[6],
					text,
					Strings.Format(DateTime.Now, "MM/dd/yyyy HH:ss")
				});
				try
				{
					foreach (string text3 in o000_oo00o0O.oO0O0o__.O0__.())
					{
						if (this.Users.Contains(text3))
						{
							this.O0_OoO00_0.0.(text3, text2);
						}
						else
						{
							this.o0O.Oo..CommandText = string.Concat(new string[]
							{
								"Insert Into [Messages] ([Receiver],[Time],[Content]) Values('",
								text3,
								"',#",
								Strings.Format(DateTime.Now, "MM/dd/yyyy HH:mm:ss"),
								"#, ?)"
							});
							this.o0O.Oo..Parameters.Clear();
							this.o0O.Oo..Parameters.Add(new OleDbParameter("@p1", text2));
							this.o0O.Oo..ExecuteNonQuery();
						}
					}
				}
				finally
				{
					List<string>.Enumerator enumerator;
					((IDisposable)enumerator).Dispose();
				}
			}
			catch (Exception a_)
			{
				O0_0_O__.o0OOo__._o.(a_, "");
			}
		}

		// Token: 0x0600271C RID: 10012 RVA: 0x0010A984 File Offset: 0x00108B84
		[o_00__("2980")]
		public void Send(string UserName, string msg, bool AnyWay = false)
		{
			if (this.Users.Contains(UserName))
			{
				msg = "$\v\v" + msg.Replace("\v", "") + "\v" + this.Users[UserName].oO_o0O.0__OO.;
				IPEndPoint a_ = this.Users[UserName].WanIP;
				this.o0O.ooo0_0.(a_, msg);
				return;
			}
			if (AnyWay)
			{
				msg = "$\v\v" + msg;
				this.o0O.Oo..CommandText = string.Concat(new string[]
				{
					"Insert Into [Messages] ([Receiver],[Time],[Content]) Values('",
					UserName,
					"',#",
					Strings.Format(DateTime.Now, "MM/dd/yyyy HH:mm:ss"),
					"#, ?)"
				});
				this.o0O.Oo..Parameters.Clear();
				this.o0O.Oo..Parameters.Add(new OleDbParameter("@p1", msg));
				this.o0O.Oo..ExecuteNonQuery();
			}
		}

		// Token: 0x0600271D RID: 10013 RVA: 0x0010AA80 File Offset: 0x00108C80
		[o_00__("3062")]
		public void SendNotice(string UserName, string msg)
		{
			msg = "={" + msg.Replace("\v", "") + "}=";
			if (!this.Users.Contains(UserName))
			{
				try
				{
					foreach (o000_oo00o0O o000_oo00o0O in this.MeetingInfos.Values)
					{
						if (Operators.CompareString(o000_oo00o0O.OOO.0___oO.(), UserName, true) == 0)
						{
							try
							{
								foreach (string a_ in o000_oo00o0O.oO0O0o__.O0__.())
								{
									this.OO0O000o.0O.(a_, msg);
								}
								return;
							}
							finally
							{
								List<string>.Enumerator enumerator2;
								((IDisposable)enumerator2).Dispose();
							}
						}
					}
				}
				finally
				{
					Dictionary<string, o000_oo00o0O>.ValueCollection.Enumerator enumerator;
					((IDisposable)enumerator).Dispose();
				}
			}
			this.OO0O000o.0O.(UserName, msg);
		}

		// Token: 0x0600271E RID: 10014 RVA: 0x0010AB5C File Offset: 0x00108D5C
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void <<EMPTY_NAME>>(string A_0, string A_1)
		{
			if (this.Users.Contains(A_0))
			{
				A_1 = "$\v[System]\v" + A_1 + "\v" + this.Users[A_0].oO_o0O.0__OO.;
				IPEndPoint a_ = this.Users[A_0].WanIP;
				this.o0O.ooo0_0.(a_, A_1);
				return;
			}
			A_1 = "$\v[System]\v" + A_1;
			this.o0O.Oo..CommandText = string.Concat(new string[]
			{
				"Insert Into [Messages] ([Receiver],[Time],[Content]) Values('",
				A_0,
				"',#",
				Strings.Format(DateTime.Now, "MM/dd/yyyy HH:mm:ss"),
				"#, ?)"
			});
			this.o0O.Oo..Parameters.Clear();
			this.o0O.Oo..Parameters.Add(new OleDbParameter("@p1", A_1));
			this.o0O.Oo..ExecuteNonQuery();
		}

		// Token: 0x0600271F RID: 10015 RVA: 0x0010AC44 File Offset: 0x00108E44
		[o_00__("3063")]
		public void SendNoticeFile(string UserName, string FileName)
		{
			if (OO_00oOO.FileSys.FileExists(FileName))
			{
				string text = OO_00oOO.ProjectPath + "QQServer\\UploadFiles\\" + Strings.Format(DateTime.Today, "yyyyMM") + "\\";
				if (!OO_00oOO.FileSys.DirectoryExists(text))
				{
					OO_00oOO.FileSys.CreateDirectory(text);
				}
				string text2 = OO_00oOO.FileSys.GetName(FileName);
				text2 = text + text2;
				if (!OO_00oOO.FileSys.FileExists(text2) || Operators.CompareString(o__Oo__OOO0_.CRCCheckFile(FileName), o__Oo__OOO0_.CRCCheckFile(text2), true) != 0)
				{
					if (OO_00oOO.FileSys.FileExists(text2))
					{
						string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(text2);
						string extension = Path.GetExtension(text2);
						int num = 1;
						while (OO_00oOO.FileSys.FileExists(string.Concat(new string[]
						{
							text,
							fileNameWithoutExtension,
							"(",
							Conversions.ToString(num),
							")",
							extension
						})))
						{
							num++;
						}
						text2 = string.Concat(new string[]
						{
							text,
							fileNameWithoutExtension,
							"(",
							Conversions.ToString(num),
							")",
							extension
						});
					}
					if (Operators.CompareString(FileName.ToLower(), text2.ToLower(), true) != 0)
					{
						OO_00oOO.FileSys.CopyFile(FileName, text2, true);
					}
				}
				FileInfo fileInfo = new FileInfo(text2);
				string a_ = string.Concat(new string[]
				{
					"={\u0002\u0002<?",
					Strings.Format(DateTime.Today, "yyyyMM"),
					"\\",
					OO_00oOO.FileSys.GetName(text2),
					"\t",
					o0000O___0.OO0_.0_.(fileInfo.Length),
					"?>}="
				});
				if (!this.Users.Contains(UserName))
				{
					try
					{
						foreach (o000_oo00o0O o000_oo00o0O in this.MeetingInfos.Values)
						{
							if (Operators.CompareString(o000_oo00o0O.OOO.0___oO.(), UserName, true) == 0)
							{
								try
								{
									foreach (string a_2 in o000_oo00o0O.oO0O0o__.O0__.())
									{
										this.o_.O0ooOo.(a_2, a_);
									}
									return;
								}
								finally
								{
									List<string>.Enumerator enumerator2;
									((IDisposable)enumerator2).Dispose();
								}
							}
						}
					}
					finally
					{
						Dictionary<string, o000_oo00o0O>.ValueCollection.Enumerator enumerator;
						((IDisposable)enumerator).Dispose();
					}
				}
				this.o_.O0ooOo.(UserName, a_);
			}
		}

		// Token: 0x06002720 RID: 10016 RVA: 0x0010AEB8 File Offset: 0x001090B8
		private void <<EMPTY_NAME>>(string A_0, string A_1)
		{
			if (this.Users.Contains(A_0))
			{
				A_1 = "$\v[System]\v" + A_1 + "\v" + this.Users[A_0].oO_o0O.0__OO.;
				IPEndPoint a_ = this.Users[A_0].WanIP;
				this.o0O.ooo0_0.(a_, A_1);
				return;
			}
			A_1 = A_1.Replace("\u0002\u0002", "\u0002");
			A_1 = "$\v[System]\v" + A_1;
			this.o0O.Oo..CommandText = string.Concat(new string[]
			{
				"Insert Into [Messages] ([Receiver],[Time],[Content]) Values('",
				A_0,
				"',#",
				Strings.Format(DateTime.Now, "MM/dd/yyyy HH:mm:ss"),
				"#, ?)"
			});
			this.o0O.Oo..Parameters.Clear();
			this.o0O.Oo..Parameters.Add(new OleDbParameter("@p1", A_1));
			this.o0O.Oo..ExecuteNonQuery();
		}

		// Token: 0x06002721 RID: 10017 RVA: 0x0010AFB4 File Offset: 0x001091B4
		[o_00__("3064")]
		public void SendNoticeImage(string UserName, string FileName)
		{
			if (OO_00oOO.FileSys.FileExists(FileName))
			{
				string text = OO_00oOO.ProjectPath + "QQServer\\UploadFiles\\" + Strings.Format(DateTime.Today, "yyyyMM") + "\\";
				if (!OO_00oOO.FileSys.DirectoryExists(text))
				{
					OO_00oOO.FileSys.CreateDirectory(text);
				}
				string text2 = OO_00oOO.FileSys.GetName(FileName);
				text2 = text + text2;
				if (!OO_00oOO.FileSys.FileExists(text2) || Operators.CompareString(o__Oo__OOO0_.CRCCheckFile(FileName), o__Oo__OOO0_.CRCCheckFile(text2), true) != 0)
				{
					if (OO_00oOO.FileSys.FileExists(text2))
					{
						string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(text2);
						string extension = Path.GetExtension(text2);
						int num = 1;
						while (OO_00oOO.FileSys.FileExists(string.Concat(new string[]
						{
							text,
							fileNameWithoutExtension,
							"(",
							Conversions.ToString(num),
							")",
							extension
						})))
						{
							num++;
						}
						text2 = string.Concat(new string[]
						{
							text,
							fileNameWithoutExtension,
							"(",
							Conversions.ToString(num),
							")",
							extension
						});
					}
					if (Operators.CompareString(FileName.ToLower(), text2.ToLower(), true) != 0)
					{
						OO_00oOO.FileSys.CopyFile(FileName, text2, true);
					}
				}
				new FileInfo(text2);
				string a_ = string.Concat(new string[]
				{
					"={\u0002\u0002=?",
					Strings.Format(DateTime.Today, "yyyyMM"),
					"\\",
					OO_00oOO.FileSys.GetName(text2),
					"?=}="
				});
				if (!this.Users.Contains(UserName))
				{
					try
					{
						foreach (o000_oo00o0O o000_oo00o0O in this.MeetingInfos.Values)
						{
							if (Operators.CompareString(o000_oo00o0O.OOO.0___oO.(), UserName, true) == 0)
							{
								try
								{
									foreach (string a_2 in o000_oo00o0O.oO0O0o__.O0__.())
									{
										this.OOoo00._0_.(a_2, a_);
									}
									return;
								}
								finally
								{
									List<string>.Enumerator enumerator2;
									((IDisposable)enumerator2).Dispose();
								}
							}
						}
					}
					finally
					{
						Dictionary<string, o000_oo00o0O>.ValueCollection.Enumerator enumerator;
						((IDisposable)enumerator).Dispose();
					}
				}
				this.OOoo00._0_.(UserName, a_);
			}
		}

		// Token: 0x06002722 RID: 10018 RVA: 0x0010B210 File Offset: 0x00109410
		private void <<EMPTY_NAME>>(string A_0, string A_1)
		{
			if (this.Users.Contains(A_0))
			{
				A_1 = "$\v[System]\v" + A_1 + "\v" + this.Users[A_0].oO_o0O.0__OO.;
				IPEndPoint a_ = this.Users[A_0].WanIP;
				this.o0O.ooo0_0.(a_, A_1);
				return;
			}
			A_1 = A_1.Replace("\u0002\u0002", "\u0002");
			A_1 = "$\v[System]\v" + A_1;
			this.o0O.Oo..CommandText = string.Concat(new string[]
			{
				"Insert Into [Messages] ([Receiver],[Time],[Content]) Values('",
				A_0,
				"',#",
				Strings.Format(DateTime.Now, "MM/dd/yyyy HH:mm:ss"),
				"#, ?)"
			});
			this.o0O.Oo..Parameters.Clear();
			this.o0O.Oo..Parameters.Add(new OleDbParameter("@p1", A_1));
			this.o0O.Oo..ExecuteNonQuery();
		}

		// Token: 0x06002723 RID: 10019 RVA: 0x0010B30C File Offset: 0x0010950C
		internal void <<EMPTY_NAME>>(string A_0, string A_1)
		{
			if (this.Users.Contains(A_0))
			{
				IPEndPoint a_ = this.Users[A_0].WanIP;
				this.o0O.ooo0_0.(a_, A_1);
			}
		}

		// Token: 0x06002724 RID: 10020 RVA: 0x0010B344 File Offset: 0x00109544
		internal void <<EMPTY_NAME>>(IPEndPoint A_0, string A_1)
		{
			byte[] bytes = Encoding.Unicode.GetBytes(A_1);
			this.o0OO.oo..Send(bytes, bytes.Length, A_0);
		}

		// Token: 0x06002725 RID: 10021 RVA: 0x0010B370 File Offset: 0x00109570
		internal void <<EMPTY_NAME>>()
		{
			try
			{
				if (!OO_00oOO.FileSys.DirectoryExists(OO_00oOO.ProjectPath + "QQServer"))
				{
					OO_00oOO.FileSys.CreateDirectory(OO_00oOO.ProjectPath + "QQServer");
				}
				string text = OO_00oOO.ProjectPath + "QQServer\\" + this.Name + "_Cache.mdb";
				if (!OO_00oOO.FileSys.FileExists(text))
				{
					OO_00oOO.FileSys.CopyFile(O00O0_oo_.Ooo_Oo.O0ooO.() + "IMServer.mdb", text);
				}
				this.o0O.Oo. = new OleDbConnection(OooOOoOOo.o00OOO0.o_.(text));
				this.o0O.Oo. = new OleDbDataAdapter("Select * From [Messages] Where [_Identify] Is Null", this.o0O.Oo.);
				this.o0O.Oo. = new OleDbCommand("", this.o0O.Oo.);
				this.o0O.Oo..Open();
			}
			catch (Exception a_)
			{
				O0_0_O__.o0OOo__._o.(a_, "");
			}
		}

		// Token: 0x06002726 RID: 10022 RVA: 0x0010B468 File Offset: 0x00109668
		internal string <<EMPTY_NAME>>(string A_0)
		{
			object o0o0__0__OO._. = OO_00oOO.IMClients.O0o0__0__OO._.;
			ObjectFlowControl.CheckForSyncLockOnValueType(o0o0__0__OO._.);
			string result;
			lock (o0o0__0__OO._.)
			{
				if (Operators.CompareString(OO_00oOO.FileSys.GetParentPath(A_0), "", true) == 0)
				{
					string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(A_0);
					string extension = Path.GetExtension(A_0);
					string text = OO_00oOO.ProjectPath + "QQServer\\UploadFiles\\" + Strings.Format(DateTime.Today, "yyyyMM") + "\\";
					if (!OO_00oOO.FileSys.DirectoryExists(text))
					{
						OO_00oOO.FileSys.CreateDirectory(text);
					}
					if (!OO_00oOO.FileSys.FileExists(text + fileNameWithoutExtension + extension) && !IMServer.o0OO.oo..Contains(text + fileNameWithoutExtension + extension))
					{
						A_0 = text + fileNameWithoutExtension + extension;
						IMServer.o0OO.oo..Add(A_0);
					}
					else
					{
						int num = 1;
						while (OO_00oOO.FileSys.FileExists(string.Concat(new string[]
						{
							text,
							fileNameWithoutExtension,
							"(",
							Conversions.ToString(num),
							")",
							extension
						})) || IMServer.o0OO.oo..Contains(string.Concat(new string[]
						{
							text,
							fileNameWithoutExtension,
							"(",
							Conversions.ToString(num),
							")",
							extension
						})))
						{
							num++;
						}
						A_0 = string.Concat(new string[]
						{
							text,
							fileNameWithoutExtension,
							"(",
							Conversions.ToString(num),
							")",
							extension
						});
						IMServer.o0OO.oo..Add(A_0);
					}
				}
				result = A_0;
			}
			return result;
		}

		// Token: 0x06002727 RID: 10023 RVA: 0x0010B644 File Offset: 0x00109844
		[o_00__("A4106")]
		public void ForwardMessage(string WeChatID, string Receiver, string Message)
		{
			string text = "\v";
			Message = string.Concat(new string[]
			{
				"=$",
				text,
				WeChatID,
				text,
				Message
			});
			this.o0O.Oo.(Receiver, Message);
		}

		// Token: 0x06002728 RID: 10024 RVA: 0x0010B684 File Offset: 0x00109884
		[o_00__("A4107")]
		public void ForwardFile(string WeChatID, string Receiver, string FileName)
		{
			string text = "\v";
			string a_ = string.Concat(new string[]
			{
				"=$",
				text,
				WeChatID,
				text,
				"\u0002<?",
				FileName,
				"?>"
			});
			this.o0O.Oo.(Receiver, a_);
		}

		// Token: 0x06002729 RID: 10025 RVA: 0x0010B6D4 File Offset: 0x001098D4
		[o_00__("A4108")]
		public void ForwardChatMessage(string WeChatID, string Receiver, string Message)
		{
			string text = "\v";
			Message = string.Concat(new string[]
			{
				"=$",
				text,
				WeChatID,
				text,
				"={",
				Message,
				"}="
			});
			this.o0O.Oo.(Receiver, Message);
		}

		// Token: 0x0600272A RID: 10026 RVA: 0x0010B724 File Offset: 0x00109924
		[o_00__("A4109")]
		public void ForwardChatFile(string WeChatID, string Receiver, string FileName)
		{
			string text = "\v";
			string text2 = OO_00oOO.ProjectPath + "QQServer\\UploadFiles\\" + FileName;
			if (OO_00oOO.FileSys.FileExists(text2))
			{
				FileInfo fileInfo = new FileInfo(text2);
				string a_ = string.Concat(new string[]
				{
					"=$",
					text,
					WeChatID,
					text,
					"={\u0002<?",
					FileName,
					"\t",
					o0000O___0.OO0_.0_.(fileInfo.Length),
					"?>}="
				});
				this.o0O.Oo.(Receiver, a_);
			}
		}

		// Token: 0x0600272B RID: 10027 RVA: 0x0010B7B0 File Offset: 0x001099B0
		[o_00__("A4105")]
		public void ForwardChatImage(string WeChatID, string Receiver, string FileName)
		{
			string text = "\v";
			string a_ = string.Concat(new string[]
			{
				"=$",
				text,
				WeChatID,
				text,
				"={\u0002=?",
				FileName,
				"?=}="
			});
			this.o0O.Oo.(Receiver, a_);
		}

		// Token: 0x0600272C RID: 10028 RVA: 0x0010B800 File Offset: 0x00109A00
		private void <<EMPTY_NAME>>(string A_0, string A_1)
		{
			if (this.Users.Contains(A_0))
			{
				IPEndPoint a_ = this.Users[A_0].WanIP;
				this.o0O.ooo0_0.(a_, A_1);
				return;
			}
			this.o0O.Oo..CommandText = string.Concat(new string[]
			{
				"Insert Into [Messages] ([Receiver],[Time],[Content]) Values('",
				A_0,
				"',#",
				Strings.Format(DateTime.Now, "MM/dd/yyyy HH:mm:ss"),
				"#, ?)"
			});
			this.o0O.Oo..Parameters.Clear();
			this.o0O.Oo..Parameters.Add(new OleDbParameter("@p1", A_1));
			this.o0O.Oo..ExecuteNonQuery();
		}

		// Token: 0x04001028 RID: 4136
		private string <<EMPTY_NAME>>;

		// Token: 0x04001029 RID: 4137
		private int <<EMPTY_NAME>>;

		// Token: 0x0400102A RID: 4138
		private string <<EMPTY_NAME>>;

		// Token: 0x0400102B RID: 4139
		private string <<EMPTY_NAME>>;

		// Token: 0x0400102C RID: 4140
		internal int <<EMPTY_NAME>>;

		// Token: 0x0400102D RID: 4141
		internal int <<EMPTY_NAME>>;

		// Token: 0x0400102E RID: 4142
		private bool <<EMPTY_NAME>>;

		// Token: 0x0400102F RID: 4143
		private int <<EMPTY_NAME>>;

		// Token: 0x04001030 RID: 4144
		private int <<EMPTY_NAME>>;

		// Token: 0x04001031 RID: 4145
		internal bool <<EMPTY_NAME>>;

		// Token: 0x04001032 RID: 4146
		internal ReaderWriterLock <<EMPTY_NAME>>;

		// Token: 0x04001033 RID: 4147
		internal UdpClient <<EMPTY_NAME>>;

		// Token: 0x04001034 RID: 4148
		private IMUserCollections <<EMPTY_NAME>>;

		// Token: 0x04001035 RID: 4149
		private string <<EMPTY_NAME>>;

		// Token: 0x04001036 RID: 4150
		internal Queue<O_oO_> <<EMPTY_NAME>>;

		// Token: 0x04001037 RID: 4151
		private int <<EMPTY_NAME>>;

		// Token: 0x04001038 RID: 4152
		private int <<EMPTY_NAME>>;

		// Token: 0x04001039 RID: 4153
		private Dictionary<string, o000_oo00o0O> <<EMPTY_NAME>>;

		// Token: 0x0400103A RID: 4154
		internal OleDbConnection <<EMPTY_NAME>>;

		// Token: 0x0400103B RID: 4155
		internal OleDbDataAdapter <<EMPTY_NAME>>;

		// Token: 0x0400103C RID: 4156
		internal Dictionary<string, OoO> <<EMPTY_NAME>>;

		// Token: 0x0400103D RID: 4157
		internal Dictionary<string, o000_Oo> <<EMPTY_NAME>>;

		// Token: 0x0400103E RID: 4158
		private OleDbCommand <<EMPTY_NAME>>;

		// Token: 0x0400103F RID: 4159
		private bool <<EMPTY_NAME>>;

		// Token: 0x04001040 RID: 4160
		private static List<string> <<EMPTY_NAME>> = new List<string>();
	}
}
