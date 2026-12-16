using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.OleDb;
using System.Drawing;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Windows.Forms;
using C1.Win.C1Command;
using Foxtable.My;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x020001C9 RID: 457
	[o_00__("2987")]
	[ComVisible(true)]
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class IMClient
	{
		// Token: 0x06001525 RID: 5413 RVA: 0x00088430 File Offset: 0x00086630
		internal IMClient(string A_0)
		{
			this.oo.O__. = true;
			this.O.Oo0OO00. = new ReaderWriterLock();
			this.O0o0_0oO._. = true;
			this.O.Oo0OO00. = new Queue<O_oO_>();
			this.OoO.000O0o. = new IMBuddyCollections();
			this.StopHeartbratServer = false;
			this.StopHeartbratBuddy = false;
			this.o__OOo_.o. = -1;
			this.o.0_o0_0O. = 5;
			this.OOo_o0._oO. = 81920;
			this.O_O__.o00o_0. = 81920;
			this.o._Oo0_. = true;
			this.oOo_o____o.o. = new Dictionary<string, OOO_0>();
			this.oOo_o____o.o. = new Dictionary<string, oOO_O>();
			this.OOooO._o0_. = new Dictionary<string, OoO>();
			this.OOooO._o0_. = new Dictionary<string, o000_Oo>();
			this.o0.0o_OOo. = new Dictionary<string, o000_Oo>();
			this.O0o0__0__OO._. = new List<object>();
			this.oOo_o____o.o. = new List<int>();
			this.oOo_o____o.o. = RuntimeHelpers.GetObjectValue(new object());
			this.O.ooooO0oO. = new List<int>();
			this.O.Oo0OO00. = new Dictionary<int, OOo>();
			this.O.Oo0OO00. = new Dictionary<string, DateTime>();
			this.o.O0o_0O0ooO. = true;
			this.o0.0o_OOo. = new Dictionary<string, DateTime>();
			this.O0o0__0__OO._. = new Dictionary<string, string>();
			this.O_O__.o00o_0. = A_0;
		}

		// Token: 0x17000483 RID: 1155
		// (get) Token: 0x06001526 RID: 5414 RVA: 0x0008854D File Offset: 0x0008674D
		[EditorBrowsable(EditorBrowsableState.Never)]
		public string Name
		{
			get
			{
				return this.O_O__.o00o_0.;
			}
		}

		// Token: 0x17000484 RID: 1156
		// (get) Token: 0x06001527 RID: 5415 RVA: 0x00088555 File Offset: 0x00086755
		public IMBuddyCollections Buddies
		{
			get
			{
				return this.OoO.000O0o.;
			}
		}

		// Token: 0x17000485 RID: 1157
		// (get) Token: 0x06001528 RID: 5416 RVA: 0x0008855D File Offset: 0x0008675D
		// (set) Token: 0x06001529 RID: 5417 RVA: 0x00088565 File Offset: 0x00086765
		public string ServerIP
		{
			get
			{
				return this.o__OOo.o00oo_0.;
			}
			set
			{
				this.o__OOo.o00oo_0. = value;
			}
		}

		// Token: 0x17000486 RID: 1158
		// (get) Token: 0x0600152A RID: 5418 RVA: 0x0008856E File Offset: 0x0008676E
		// (set) Token: 0x0600152B RID: 5419 RVA: 0x00088576 File Offset: 0x00086776
		public int ServerPort
		{
			get
			{
				return this.OOooO._o0_.;
			}
			set
			{
				this.OOooO._o0_. = value;
			}
		}

		// Token: 0x17000487 RID: 1159
		// (get) Token: 0x0600152C RID: 5420 RVA: 0x0008857F File Offset: 0x0008677F
		public string ServerMessage
		{
			get
			{
				return this.o__OOo_.o.;
			}
		}

		// Token: 0x17000488 RID: 1160
		// (get) Token: 0x0600152D RID: 5421 RVA: 0x00088587 File Offset: 0x00086787
		// (set) Token: 0x0600152E RID: 5422 RVA: 0x0008858F File Offset: 0x0008678F
		internal bool Heartbeat
		{
			get
			{
				return this.oo.O__.;
			}
			set
			{
				this.oo.O__. = value;
			}
		}

		// Token: 0x17000489 RID: 1161
		// (get) Token: 0x0600152F RID: 5423 RVA: 0x00088598 File Offset: 0x00086798
		// (set) Token: 0x06001530 RID: 5424 RVA: 0x000885A0 File Offset: 0x000867A0
		internal int HeartbeatInterval
		{
			get
			{
				return this.o.0_0O.;
			}
			set
			{
				if (value < 5)
				{
					value = 5;
				}
				this.o.0_0O. = value;
			}
		}

		// Token: 0x1700048A RID: 1162
		// (get) Token: 0x06001531 RID: 5425 RVA: 0x000885B0 File Offset: 0x000867B0
		// (set) Token: 0x06001532 RID: 5426 RVA: 0x000885B8 File Offset: 0x000867B8
		internal int HeartbeatTimeout
		{
			get
			{
				return this.o.o_0_.;
			}
			set
			{
				if (value < 10)
				{
					value = 10;
				}
				this.o.o_0_. = value;
			}
		}

		// Token: 0x1700048B RID: 1163
		// (get) Token: 0x06001533 RID: 5427 RVA: 0x000885CA File Offset: 0x000867CA
		// (set) Token: 0x06001534 RID: 5428 RVA: 0x000885D2 File Offset: 0x000867D2
		internal DateTime LastReceiveHeartbeatTime
		{
			get
			{
				return this.OoO.000O0o.;
			}
			set
			{
				this.OoO.000O0o. = value;
			}
		}

		// Token: 0x1700048C RID: 1164
		// (get) Token: 0x06001535 RID: 5429 RVA: 0x000885DB File Offset: 0x000867DB
		// (set) Token: 0x06001536 RID: 5430 RVA: 0x000885E3 File Offset: 0x000867E3
		public string UserName
		{
			get
			{
				return this.OOooO._o0_.;
			}
			set
			{
				this.OOooO._o0_. = value;
			}
		}

		// Token: 0x1700048D RID: 1165
		// (get) Token: 0x06001537 RID: 5431 RVA: 0x000885EC File Offset: 0x000867EC
		// (set) Token: 0x06001538 RID: 5432 RVA: 0x000885F4 File Offset: 0x000867F4
		public string Password
		{
			get
			{
				return this.O_0O__0o_O.o_0.;
			}
			set
			{
				this.O_0O__0o_O.o_0. = value;
			}
		}

		// Token: 0x1700048E RID: 1166
		// (get) Token: 0x06001539 RID: 5433 RVA: 0x000885FD File Offset: 0x000867FD
		// (set) Token: 0x0600153A RID: 5434 RVA: 0x00088605 File Offset: 0x00086805
		internal IPEndPoint WanIP
		{
			get
			{
				return this.O.ooooO0oO.;
			}
			set
			{
				this.O.ooooO0oO. = value;
			}
		}

		// Token: 0x1700048F RID: 1167
		// (get) Token: 0x0600153B RID: 5435 RVA: 0x0008860E File Offset: 0x0008680E
		// (set) Token: 0x0600153C RID: 5436 RVA: 0x00088616 File Offset: 0x00086816
		public bool Ready
		{
			get
			{
				return this.o__OOo.o00oo_0.;
			}
			private set
			{
				this.o__OOo.o00oo_0. = value;
			}
		}

		// Token: 0x17000490 RID: 1168
		// (get) Token: 0x0600153D RID: 5437 RVA: 0x0008861F File Offset: 0x0008681F
		// (set) Token: 0x0600153E RID: 5438 RVA: 0x00088627 File Offset: 0x00086827
		[EditorBrowsable(EditorBrowsableState.Never)]
		public int ReceiveBufferSize
		{
			get
			{
				return this.OOo_o0._oO.;
			}
			set
			{
				this.OOo_o0._oO. = value;
			}
		}

		// Token: 0x17000491 RID: 1169
		// (get) Token: 0x0600153F RID: 5439 RVA: 0x00088630 File Offset: 0x00086830
		// (set) Token: 0x06001540 RID: 5440 RVA: 0x00088638 File Offset: 0x00086838
		[EditorBrowsable(EditorBrowsableState.Never)]
		public int SendBufferSize
		{
			get
			{
				return this.O_O__.o00o_0.;
			}
			set
			{
				this.O_O__.o00o_0. = value;
			}
		}

		// Token: 0x17000492 RID: 1170
		// (get) Token: 0x06001541 RID: 5441 RVA: 0x00088644 File Offset: 0x00086844
		// (set) Token: 0x06001542 RID: 5442 RVA: 0x0008867F File Offset: 0x0008687F
		[EditorBrowsable(EditorBrowsableState.Never)]
		public string DataFile
		{
			get
			{
				string result;
				if (Operators.CompareString(this.OoO.0_o., "", true) == 0)
				{
					result = this.UserName + ".mdb";
				}
				else
				{
					result = this.OoO.0_o.;
				}
				return result;
			}
			set
			{
				this.OoO.0_o. = value;
			}
		}

		// Token: 0x17000493 RID: 1171
		// (get) Token: 0x06001543 RID: 5443 RVA: 0x00088688 File Offset: 0x00086888
		// (set) Token: 0x06001544 RID: 5444 RVA: 0x00088690 File Offset: 0x00086890
		public bool ThroughServer
		{
			get
			{
				return this.oo_Ooo.O.;
			}
			set
			{
				this.oo_Ooo.O. = value;
			}
		}

		// Token: 0x17000494 RID: 1172
		// (get) Token: 0x06001545 RID: 5445 RVA: 0x00088699 File Offset: 0x00086899
		// (set) Token: 0x06001546 RID: 5446 RVA: 0x000886A1 File Offset: 0x000868A1
		public bool AllowSendFile
		{
			get
			{
				return this.o._Oo0_.;
			}
			set
			{
				this.o._Oo0_. = value;
			}
		}

		// Token: 0x17000495 RID: 1173
		// (get) Token: 0x06001547 RID: 5447 RVA: 0x000886AA File Offset: 0x000868AA
		// (set) Token: 0x06001548 RID: 5448 RVA: 0x000886B2 File Offset: 0x000868B2
		public bool ReceiveNotice
		{
			get
			{
				return this.o.O0o_0O0ooO.;
			}
			set
			{
				this.o.O0o_0O0ooO. = value;
			}
		}

		// Token: 0x06001549 RID: 5449 RVA: 0x000886BB File Offset: 0x000868BB
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void ClearWeChatUsers()
		{
			this.O0o0__0__OO._..Clear();
		}

		// Token: 0x0600154A RID: 5450 RVA: 0x000886C8 File Offset: 0x000868C8
		public bool Start(int Timeout = 5)
		{
			bool result;
			if (this.O0o0__0__OO._. != null)
			{
				MessageBox.Show("此IMClient已经启动，请先停止，才能重新启动！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
				result = false;
			}
			else if (this.OOooO._o0_. == 0 || Operators.CompareString(this.o__OOo.o00oo_0., "", true) == 0)
			{
				MessageBox.Show("必须指定服务器的IP地址和端口号,才能启动IMClient!", "提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
				result = false;
			}
			else
			{
				bool flag;
				if (Operators.CompareString(this.UserName, "", true) == 0 && Operators.CompareString(this.Password, "", true) == 0)
				{
					if (Operators.CompareString(OO_00oOO.User.Group, "", true) > 0)
					{
						this.UserName = OO_00oOO.User.Group + "." + OO_00oOO.User.Name;
					}
					else
					{
						this.UserName = OO_00oOO.User.Name;
					}
					this.Password = OO_00oOO.User.Password;
					flag = true;
				}
				this.o__OOo_.o. = -1;
				this.Buddies.oO._Ooo.();
				this.o_o_0_oO0_.0oo. = o00O_O.oo0.0o0_0.(4);
				if (Timeout != 5)
				{
					Timeout = Math.Max(1, Timeout);
					this.o.0_o0_0O. = Timeout;
				}
				try
				{
					string[] array = this.o__OOo.o00oo_0..Split(new char[]
					{
						'.'
					});
					if (array.Length == 4 && Versioned.IsNumeric(array[0]) && Versioned.IsNumeric(array[1]) && Versioned.IsNumeric(array[2]) && Versioned.IsNumeric(array[3]))
					{
						this.O0o0__0__OO._. = new IPEndPoint(IPAddress.Parse(this.o__OOo.o00oo_0.), this.OOooO._o0_.);
					}
					else
					{
						foreach (IPAddress ipaddress in Dns.GetHostEntry(this.o__OOo.o00oo_0.).AddressList)
						{
							if (ipaddress.AddressFamily == AddressFamily.InterNetwork)
							{
								this.O0o0__0__OO._. = new IPEndPoint(ipaddress, this.OOooO._o0_.);
								break;
							}
						}
					}
					if (this.O0o0__0__OO._. == null)
					{
						MessageBox.Show("IMserver服务器地址无效", "提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
						result = false;
					}
					else
					{
						this.O0o0__0__OO._. = new UdpClient(0);
						this.Oo0_o00o.o. = new UdpClient(0);
						this.O0o0__0__OO._..Client.ReceiveBufferSize = this.ReceiveBufferSize;
						this.O0o0__0__OO._..Client.SendBufferSize = this.SendBufferSize;
						this.Oo0_o00o.o..Client.ReceiveBufferSize = 81920;
						o0000O___0.ooo__O00.0.(this.O0o0__0__OO._.);
						o0000O___0.ooo__O00.0.(this.Oo0_o00o.o.);
						string text;
						if (flag)
						{
							text = string.Concat(new string[]
							{
								"@1\v",
								this.OOooO._o0_.,
								"\v",
								this.O_0O__0o_O.o_0.,
								"\v",
								this.o_o_0_oO0_.0oo.,
								"\v"
							});
						}
						else
						{
							text = string.Concat(new string[]
							{
								"@\v",
								this.OOooO._o0_.,
								"\v",
								this.O_0O__0o_O.o_0.,
								"\v",
								this.o_o_0_oO0_.0oo.,
								"\v"
							});
						}
						string text2 = o0000O___0.O_00o._O.();
						if (Operators.CompareString(text2, "", true) > 0)
						{
							string text3 = this.O0o0__0__OO._..Client.LocalEndPoint.ToString();
							text3 = text3.Substring(text3.IndexOf(":") + 1);
							text = text + text2 + ":" + text3;
						}
						else
						{
							text += "None";
						}
						this.O.oooO___OO.(this.O0o0__0__OO._., text);
						DateTime now = DateTime.Now;
						while (DateTime.Compare(DateTime.Now, now.AddSeconds((double)Timeout)) < 0)
						{
							if (this.O0o0__0__OO._..Available > 0)
							{
								IPEndPoint ipendPoint = new IPEndPoint(IPAddress.Any, 0);
								byte[] bytes = this.O0o0__0__OO._..Receive(ref ipendPoint);
								string @string = Encoding.Unicode.GetString(bytes);
								string[] array2 = @string.Split(new char[]
								{
									'\v'
								});
								if (array2.Length == 7 && Operators.CompareString(array2[0], this.OOooO._o0_., true) == 0)
								{
									this.O0o0_0oO._. = false;
									this.o__OOo_.o. = array2[1];
									if (Operators.CompareString(array2[2], "1", true) == 0)
									{
										this.Heartbeat = true;
									}
									else
									{
										this.Heartbeat = false;
									}
									this.HeartbeatInterval = Conversions.ToInteger(array2[3]);
									this.HeartbeatTimeout = Conversions.ToInteger(array2[4]);
									this.LastReceiveHeartbeatTime = DateTime.Now;
									this.oO_oO0Oo.oO0o_. = false;
									this.o.0_o0_0O. = false;
									this.WanIP = o0000O___0.O_00o._O.(array2[5]);
									this.o__OOo_.o. = Conversions.ToInteger(array2[6]);
									this.oO0.0o_o_0.();
									this.o__.O0.();
									this.O_O0.oO_.(Timeout, this.o__OOo_.o.);
									if (this.Heartbeat)
									{
										this.O0o0__0__OO._. = new System.Threading.Timer(new TimerCallback(this.O.oooO___OO.), null, this.HeartbeatInterval * 1000, this.HeartbeatInterval * 1000);
									}
									this.o__OOo.o00oo_0. = true;
									text = "+@\v" + this.UserName + "\v" + this.o_o_0_oO0_.0oo.;
									this.O.oooO___OO.(this.O0o0__0__OO._., text);
									this.Oo0_o00o.o. = DateTime.Now;
									this.O__.0OO____. = false;
									Client_UserEventArgs client_UserEventArgs = new Client_UserEventArgs(this);
									O00O0_oo_.OOoo0_00.O0o_O.(O00O0_oo_.O___.O_0OoO., "Connected", new object[]
									{
										client_UserEventArgs
									}, true, "项目", false);
									if (this.UnreadCount > 0 && OO_00oOO.FileSys.FileExists(O00O0_oo_.Ooo_Oo.O0ooO.() + "msg2.wav"))
									{
										OO_00oOO.Audio.Play(O00O0_oo_.Ooo_Oo.O0ooO.() + "msg2.wav", AudioPlayMode.Background);
									}
									return true;
								}
								if (this.O0o0__0__OO._. != null && this.O0o0__0__OO._. != null)
								{
									text = "-@\v" + this.UserName + "\v" + this.o_o_0_oO0_.0oo.;
									this.O.oooO___OO.(this.O0o0__0__OO._., text);
								}
								this.o__OOo.o00oo_0. = false;
								this.O0o0_0oO._. = true;
								this.Buddies.oO._Ooo.();
								if (this.O0o0__0__OO._. != null)
								{
									this.O0o0__0__OO._..Close();
									this.O0o0__0__OO._. = null;
								}
								if (this.Oo0_o00o.o. != null)
								{
									this.Oo0_o00o.o..Close();
									this.Oo0_o00o.o. = null;
								}
								if (this.O0o0__0__OO._. != null)
								{
									this.O0o0__0__OO._..Dispose();
									this.O0o0__0__OO._. = null;
								}
								this.O0o0__0__OO._. = null;
								this.o__OOo_.o. = @string;
								return false;
							}
						}
						this.o__OOo_.o. = "规定时间内未获服务器响应!";
						this.oo_0_0OoO._o0_.();
						result = false;
					}
				}
				catch (Exception a_)
				{
					this.oo_0_0OoO._o0_.();
					O0_0_O__.o0OOo__._o.(a_, "启动IMClient");
				}
			}
			return result;
		}

		// Token: 0x0600154B RID: 5451 RVA: 0x00088D4C File Offset: 0x00086F4C
		private void <<EMPTY_NAME>>()
		{
			if (this.O0o0__0__OO._. != null && this.O0o0__0__OO._. != null)
			{
				string a_ = "-@\v" + this.UserName + "\v" + this.o_o_0_oO0_.0oo.;
				this.O.oooO___OO.(this.O0o0__0__OO._., a_);
			}
			this.Buddies.oO._Ooo.();
			this.o__OOo.o00oo_0. = false;
			this.O0o0_0oO._. = true;
			if (this.O0o0__0__OO._. != null)
			{
				this.O0o0__0__OO._..Close();
				this.O0o0__0__OO._. = null;
			}
			if (this.Oo0_o00o.o. != null)
			{
				this.Oo0_o00o.o..Close();
				this.Oo0_o00o.o. = null;
			}
			if (this.O0o0__0__OO._. != null)
			{
				this.O0o0__0__OO._..Dispose();
				this.O0o0__0__OO._. = null;
			}
			this.O0o0__0__OO._. = null;
		}

		// Token: 0x0600154C RID: 5452 RVA: 0x00088E00 File Offset: 0x00087000
		public void Stop()
		{
			if (!this.O0o0_0oO._.)
			{
				if (this.OOooO._o0_. != null)
				{
					this.OOooO._o0_..Close();
					this.OOooO._o0_. = null;
				}
				Client_LogoutEventArgs client_LogoutEventArgs = new Client_LogoutEventArgs(this, 1);
				O00O0_oo_.OOoo0_00.O0o_O.(O00O0_oo_.O___.O_0OoO., "Disconnected", new object[]
				{
					client_LogoutEventArgs
				}, true, "项目", false);
				string text = "!1\v" + this.OOooO._o0_. + "\v" + this.o_o_0_oO0_.0oo.;
				byte[] bytes = Encoding.Unicode.GetBytes(text);
				this.O0o0__0__OO._..Send(bytes, bytes.Length, this.O0o0__0__OO._.);
				try
				{
					foreach (IMBuddy imbuddy in this.Buddies)
					{
						this.O.oooO___OO.(imbuddy.Name, text);
					}
				}
				finally
				{
					IEnumerator<IMBuddy> enumerator;
					if (enumerator != null)
					{
						enumerator.Dispose();
					}
				}
				this.dispose();
			}
		}

		// Token: 0x0600154D RID: 5453 RVA: 0x00088EE8 File Offset: 0x000870E8
		public void dispose()
		{
			if (this.O0o0__0__OO._. != null)
			{
				if (this.OOooO._o0_. != null)
				{
					this.OOooO._o0_..Close();
					this.OOooO._o0_. = null;
				}
				this.o__OOo.o00oo_0. = false;
				this.O0o0_0oO._. = true;
				this.O.Oo0OO00..AcquireWriterLock(-1);
				Exception ex = null;
				try
				{
					if (this.O0o0__0__OO._. != null)
					{
						this.O0o0__0__OO._..Dispose();
						this.O0o0__0__OO._. = null;
					}
					object o.Oo0OO00. = this.O.Oo0OO00.;
					lock (o.Oo0OO00.)
					{
						this.O.Oo0OO00..Clear();
					}
					this.Buddies.oO._Ooo.();
					this.oOo_o____o.o..Clear();
					this.oOo_o____o.o..Clear();
					this.O0o0__0__OO._. = null;
					this.O0o0__0__OO._..Close();
					this.O0o0__0__OO._. = null;
					this.Oo0_o00o.o..Close();
					this.Oo0_o00o.o. = null;
					this.OoO.000O0o..Close();
					this.oo.O__. = null;
					this.OoO.000O0o. = null;
					if (this.oo.O__. != null)
					{
						this.oo.O__..Clear();
						this.oo.O__. = null;
					}
				}
				catch (Exception ex2)
				{
					ex = ex2;
				}
				finally
				{
					this.O.Oo0OO00..ReleaseWriterLock();
				}
				if (ex != null)
				{
					O0_0_O__.o0OOo__._o.(ex, "关闭IMClient");
				}
			}
		}

		// Token: 0x0600154E RID: 5454 RVA: 0x0008904C File Offset: 0x0008724C
		private void <<EMPTY_NAME>>()
		{
			Exception ex = null;
			this.O.Oo0OO00..AcquireReaderLock(-1);
			try
			{
				this.O0o0__0__OO._..BeginReceive(new AsyncCallback(this.O_O0.oO_.), null);
			}
			catch (Exception ex2)
			{
				ex = ex2;
			}
			finally
			{
				this.O.Oo0OO00..ReleaseReaderLock();
			}
			if (ex != null)
			{
				this.Stop();
				O0_0_O__.o0OOo__._o.(ex, "IMClient异步接收");
			}
		}

		// Token: 0x0600154F RID: 5455 RVA: 0x000890D0 File Offset: 0x000872D0
		private void <<EMPTY_NAME>>(IAsyncResult A_0)
		{
			if (!this.O0o0_0oO._.)
			{
				Exception ex = null;
				this.O.Oo0OO00..AcquireReaderLock(-1);
				try
				{
					IPEndPoint ipendPoint = new IPEndPoint(IPAddress.Any, 0);
					byte[] array = this.O0o0__0__OO._..EndReceive(A_0, ref ipendPoint);
					string text = Encoding.Unicode.GetString(array);
					if (Operators.CompareString(text, "", true) > 0)
					{
						if (text.StartsWith("#\v"))
						{
							string[] array2 = text.Split(new char[]
							{
								'\v'
							});
							if (Operators.CompareString(array2[1], this.UserName, true) == 0 && Operators.CompareString(array2[2], this.o_o_0_oO0_.0oo., true) == 0)
							{
								this.LastReceiveHeartbeatTime = DateTime.Now;
								this.oO_oO0Oo.oO0o_. = false;
								this.o.0_o0_0O. = false;
							}
							else if (this.Buddies.Contains(array2[1]) && Operators.CompareString(this.Buddies[array2[1]].RandKey, array2[2], true) == 0)
							{
								if (this.Buddies[array2[1]].OoO_o__oOOo.o. == 0)
								{
									this.Buddies[array2[1]].OoO_o__oOOo.o. = this.Buddies[array2[1]].OoO_o__oOOo.o. + 1;
									text = "#\v" + this.UserName + "\v" + this.o_o_0_oO0_.0oo.;
									array = Encoding.Unicode.GetBytes(text);
									this.O0o0__0__OO._..Send(array, array.Length, ipendPoint);
									this.Buddies[array2[1]].WanIP = ipendPoint;
									text = "##\v" + this.UserName + "\v" + this.o_o_0_oO0_.0oo.;
									array = Encoding.Unicode.GetBytes(text);
									this.O0o0__0__OO._..Send(array, array.Length, ipendPoint);
								}
								this.Buddies[array2[1]].LastReceiveHeartbeatTime = DateTime.Now;
							}
						}
						else if (text.StartsWith("#1\v"))
						{
							string[] array3 = text.Split(new char[]
							{
								'\v'
							});
							if (this.Buddies.Contains(array3[1]) && Operators.CompareString(this.Buddies[array3[1]].RandKey, array3[2], true) == 0)
							{
								this.Buddies[array3[1]].OoO_o__oOOo.o. = this.Buddies[array3[1]].OoO_o__oOOo.o. + 1;
								this.Buddies[array3[1]].WanIP = ipendPoint;
								this.Buddies[array3[1]].LastReceiveHeartbeatTime = DateTime.Now;
								text = "##\v" + this.UserName + "\v" + this.o_o_0_oO0_.0oo.;
								array = Encoding.Unicode.GetBytes(text);
								this.O0o0__0__OO._..Send(array, array.Length, ipendPoint);
							}
							text = "#\v" + this.UserName + "\v" + this.o_o_0_oO0_.0oo.;
							array = Encoding.Unicode.GetBytes(text);
							this.O0o0__0__OO._..Send(array, array.Length, ipendPoint);
						}
						else if (text.StartsWith("##\v"))
						{
							string[] array4 = text.Split(new char[]
							{
								'\v'
							});
							if (this.Buddies.Contains(array4[1]) && Operators.CompareString(this.Buddies[array4[1]].RandKey, array4[2], true) == 0)
							{
								this.Buddies[array4[1]].ooOOo__.OO. = this.Buddies[array4[1]].ooOOo__.OO. + 1;
							}
						}
						else if (text.StartsWith("###\v"))
						{
							string[] array5 = text.Split(new char[]
							{
								'\v'
							});
							if (this.Buddies.Contains(array5[1]) && Operators.CompareString(this.Buddies[array5[1]].RandKey, array5[2], true) == 0)
							{
								text = "##\v" + this.UserName + "\v" + this.o_o_0_oO0_.0oo.;
								array = Encoding.Unicode.GetBytes(text);
								this.O0o0__0__OO._..Send(array, array.Length, ipendPoint);
							}
						}
						else if (text.StartsWith("%1\v"))
						{
							string[] array6 = text.Split(new char[]
							{
								'\v'
							});
							if (this.Buddies.Contains(array6[1]) && this.Buddies[array6[1]].OnLine && array6.Length == 7)
							{
								string text2 = "\v";
								IPEndPoint ipendPoint2 = new IPEndPoint(this.Buddies[array6[1]].WanIP.Address, Conversions.ToInteger(array6[4]));
								UdpClient udpClient = new UdpClient(0);
								o0000O___0.ooo__O00.0.(udpClient);
								udpClient.Client.ReceiveBufferSize = 81920;
								text = "Ping";
								array = Encoding.Unicode.GetBytes(text);
								udpClient.Send(array, array.Length, ipendPoint2);
								string text3 = udpClient.Client.LocalEndPoint.ToString();
								text3 = text3.Substring(text3.IndexOf(":") + 1);
								text = string.Concat(new string[]
								{
									"%1",
									text2,
									array6[1],
									text2,
									text3,
									text2,
									array6[5]
								});
								array = Encoding.Unicode.GetBytes(text);
								this.O.oooO___OO.(ipendPoint, text);
								OoO ooO = new OoO(this, udpClient, ipendPoint2, array6[2], array6[1], array6[6], (SendTypeEnum)Conversions.ToInteger(array6[3]));
								object ooooO._o0_. = this.OOooO._o0_.;
								lock (ooooO._o0_.)
								{
									this.OOooO._o0_..Add(ooO.O_OO0.0.(), ooO);
								}
								new Thread(new ThreadStart(ooO.O0_.Oo0OOO.)).Start();
							}
						}
						else if (text.StartsWith("%2\v"))
						{
							string[] array7 = text.Split(new char[]
							{
								'\v'
							});
							if (array7.Length == 6 && this.Buddies.Contains(array7[1]))
							{
								UdpClient udpClient2 = new UdpClient(0);
								o0000O___0.ooo__O00.0.(udpClient2);
								udpClient2.Client.ReceiveBufferSize = 81920;
								string ipString = array7[4].Substring(0, array7[4].IndexOf(":"));
								string value = array7[4].Substring(array7[4].IndexOf(":") + 1);
								IPEndPoint ipendPoint3 = new IPEndPoint(IPAddress.Parse(ipString), Conversions.ToInteger(value));
								array = Encoding.Unicode.GetBytes("Ping");
								udpClient2.Send(array, array.Length, ipendPoint3);
								text = "%2\v" + array7[1] + "\v" + array7[4];
								array = Encoding.Unicode.GetBytes(text);
								udpClient2.Send(array, array.Length, this.O0o0__0__OO._.);
								OoO ooO2 = new OoO(this, udpClient2, ipendPoint3, array7[2], array7[1], array7[5], (SendTypeEnum)Conversions.ToInteger(array7[3]));
								object ooooO._o0_.2 = this.OOooO._o0_.;
								lock (ooooO._o0_.2)
								{
									this.OOooO._o0_..Add(ooO2.O_OO0.0.(), ooO2);
								}
								new Thread(new ThreadStart(ooO2.O0_.Oo0OOO.)).Start();
							}
						}
						else if (text.StartsWith("%8\v"))
						{
							string[] array8 = text.Split(new char[]
							{
								'\v'
							});
							if (array8.Length == 3)
							{
								UdpClient udpClient3 = new UdpClient(0);
								o0000O___0.ooo__O00.0.(udpClient3);
								udpClient3.Client.ReceiveBufferSize = 81920;
								int port = Conversions.ToInteger(array8[1]);
								IPEndPoint ipendPoint4 = new IPEndPoint(this.O0o0__0__OO._..Address, port);
								array = Encoding.Unicode.GetBytes("Ping");
								udpClient3.Send(array, array.Length, ipendPoint4);
								OoO ooO3 = new OoO(this, udpClient3, ipendPoint4, array8[2], null, o00O_O.oo0.0o0_0.(8), SendTypeEnum.AutoFile);
								if (this.o0.0o_OOo..ContainsKey(array8[2].ToLower()) && (DateTime.Now - this.o0.0o_OOo.[array8[2].ToLower()]).TotalSeconds < 10.0 && OO_00oOO.BaseMainForm != null && OO_00oOO.BaseMainForm.IsHandleCreated)
								{
									OO_00oOO.BaseMainForm.Invoke(new IMClient.O000O0_0o_OOO(this.O_.o0_0_0oo00.), new object[]
									{
										null,
										array8[2],
										ooO3
									});
								}
								object ooooO._o0_.3 = this.OOooO._o0_.;
								lock (ooooO._o0_.3)
								{
									this.OOooO._o0_..Add(ooO3.O_OO0.0.(), ooO3);
								}
								new Thread(new ThreadStart(ooO3.O0_.Oo0OOO.)).Start();
							}
						}
						else if (text.StartsWith("%10\v"))
						{
							string[] array9 = text.Split(new char[]
							{
								'\v'
							});
							if (array9.Length == 5 && this.Buddies.Contains(array9[1]) && Operators.CompareString(ipendPoint.ToString(), this.O0o0__0__OO._..ToString(), true) == 0)
							{
								UdpClient udpClient4 = new UdpClient(0);
								o0000O___0.ooo__O00.0.(udpClient4);
								udpClient4.Client.ReceiveBufferSize = 81920;
								int port2 = Conversions.ToInteger(array9[3]);
								IPEndPoint ipendPoint5 = new IPEndPoint(this.O0o0__0__OO._..Address, port2);
								array = Encoding.Unicode.GetBytes("Ping");
								udpClient4.Send(array, array.Length, ipendPoint5);
								OoO ooO4 = new OoO(this, udpClient4, ipendPoint5, array9[2], array9[1], array9[4], SendTypeEnum.AutoFile);
								object ooooO._o0_.4 = this.OOooO._o0_.;
								lock (ooooO._o0_.4)
								{
									this.OOooO._o0_..Add(ooO4.O_OO0.0.(), ooO4);
								}
								new Thread(new ThreadStart(ooO4.O0_.Oo0OOO.)).Start();
							}
						}
						else
						{
							object o.Oo0OO00. = this.O.Oo0OO00.;
							lock (o.Oo0OO00.)
							{
								this.O.Oo0OO00..Enqueue(new O_oO_(ipendPoint, text));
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
					this.O.Oo0OO00..ReleaseReaderLock();
				}
				if (ex == null)
				{
					if (!this.O0o0_0oO._.)
					{
						this.oO0.0o_o_0.();
						return;
					}
				}
				else
				{
					O0_0_O__.o0OOo__._o.(ex, "IMClient异步接收回调过程");
				}
			}
		}

		// Token: 0x06001550 RID: 5456 RVA: 0x00089BD4 File Offset: 0x00087DD4
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void Send(params object[] args)
		{
			if (args.Length == 1)
			{
				this.Send(Conversions.ToString(args[0]));
				return;
			}
			if (args.Length == 2)
			{
				this.Send(Conversions.ToString(args[0]), Conversions.ToString(args[1]), false, false);
				return;
			}
			if (args.Length == 3)
			{
				this.Send(Conversions.ToString(args[0]), Conversions.ToString(args[1]), Conversions.ToBoolean(args[2]), false);
				return;
			}
			if (args.Length == 4)
			{
				this.Send(Conversions.ToString(args[0]), Conversions.ToString(args[1]), Conversions.ToBoolean(args[2]), Conversions.ToBoolean(args[3]));
			}
		}

		// Token: 0x06001551 RID: 5457 RVA: 0x00089C6C File Offset: 0x00087E6C
		public void Send(string Msg)
		{
			Msg = string.Concat(new string[]
			{
				"$\v",
				this.UserName,
				"\v",
				Msg.Replace("\v", ""),
				"\v",
				this.o_o_0_oO0_.0oo.
			});
			this.O.oooO___OO.("", Msg);
		}

		// Token: 0x06001552 RID: 5458 RVA: 0x00089CD0 File Offset: 0x00087ED0
		[o_00__("2990")]
		public bool Send(string UserName, string Msg, bool AnyWay = false, bool ThroughServer = false)
		{
			Msg = o0000O___0.OO0_.0_.(Msg);
			bool result;
			if (Operators.CompareString(UserName, "", true) == 0)
			{
				this.Send(Msg);
				result = true;
			}
			else if (this.Buddies.Contains(UserName))
			{
				IMBuddy imbuddy = this.Buddies[UserName];
				if (!imbuddy.OnLine && !AnyWay && !imbuddy.FromWeChat)
				{
					result = false;
				}
				else if (imbuddy.OoO_o__oOOo.o. > 0 && !imbuddy.FromWeChat && imbuddy.ooOOo__.OO. > 0 && !this.ThroughServer && !ThroughServer)
				{
					Msg = string.Concat(new string[]
					{
						"$\v",
						this.UserName,
						"\v",
						Msg.Replace("\v", ""),
						"\v",
						this.o_o_0_oO0_.0oo.
					});
					this.O.oooO___OO.(UserName, Msg);
					result = true;
				}
				else
				{
					string text = UserName;
					if (imbuddy.FromWeChat)
					{
						text = "\"" + text + "\"";
					}
					Msg = string.Concat(new string[]
					{
						"=$\v",
						text,
						"\v",
						this.UserName,
						"\v",
						Msg.Replace("\v", ""),
						"\v",
						this.o_o_0_oO0_.0oo.
					});
					this.O.oooO___OO.("", Msg);
					result = true;
				}
			}
			else
			{
				result = false;
			}
			return result;
		}

		// Token: 0x06001553 RID: 5459 RVA: 0x00089E3C File Offset: 0x0008803C
		internal void <<EMPTY_NAME>>(string A_0, string A_1, bool A_2 = true)
		{
			char value = '\v';
			if (A_2)
			{
				string text = A_1.Replace(Conversions.ToString(value), "");
				if (text.StartsWith("{!}"))
				{
					text = text.Substring(3);
				}
				this.O.oooO___OO.(A_0, text, 2, 1, this.UserName);
			}
			if (this.oOo_o____o.o..ContainsKey(A_0))
			{
				string a_ = string.Concat(new string[]
				{
					"*1",
					Conversions.ToString(value),
					this.UserName,
					Conversions.ToString(value),
					this.o_o_0_oO0_.0oo.,
					Conversions.ToString(value),
					A_0,
					Conversions.ToString(value),
					A_1.Replace(Conversions.ToString(value), "")
				});
				try
				{
					foreach (IMBuddy imbuddy in this.oOo_o____o.o.[A_0].o0_OO0__.oooO_.())
					{
						if (imbuddy.OoO_o__oOOo.o. > 0 && imbuddy.ooOOo__.OO. > 0 && !this.ThroughServer)
						{
							this.O.oooO___OO.(imbuddy.Name, a_);
						}
						else
						{
							string a_2 = string.Concat(new string[]
							{
								"*1",
								Conversions.ToString(value),
								imbuddy.Name,
								Conversions.ToString(value),
								this.UserName,
								Conversions.ToString(value),
								this.o_o_0_oO0_.0oo.,
								Conversions.ToString(value),
								A_0,
								Conversions.ToString(value),
								A_1.Replace(Conversions.ToString(value), "")
							});
							this.O.oooO___OO.(a_2);
						}
					}
					return;
				}
				finally
				{
					List<IMBuddy>.Enumerator enumerator;
					((IDisposable)enumerator).Dispose();
				}
			}
			if (this.oOo_o____o.o..ContainsKey(A_0))
			{
				string a_3 = string.Concat(new string[]
				{
					"*1",
					Conversions.ToString(value),
					this.UserName,
					Conversions.ToString(value),
					this.o_o_0_oO0_.0oo.,
					Conversions.ToString(value),
					A_0,
					Conversions.ToString(value),
					A_1.Replace(Conversions.ToString(value), "")
				});
				try
				{
					foreach (string text2 in this.oOo_o____o.o.[A_0].o0_o.00o__O.())
					{
						if (Operators.CompareString(text2, this.UserName, true) != 0)
						{
							if (this.Buddies.Contains(text2) && this.Buddies[text2].OoO_o__oOOo.o. > 0 && this.Buddies[text2].ooOOo__.OO. > 0 && !this.ThroughServer)
							{
								this.O.oooO___OO.(text2, a_3);
							}
							else
							{
								string a_4 = string.Concat(new string[]
								{
									"*1",
									Conversions.ToString(value),
									text2,
									Conversions.ToString(value),
									this.UserName,
									Conversions.ToString(value),
									this.o_o_0_oO0_.0oo.,
									Conversions.ToString(value),
									A_0,
									Conversions.ToString(value),
									A_1.Replace(Conversions.ToString(value), "")
								});
								this.O.oooO___OO.(a_4);
							}
						}
					}
				}
				finally
				{
					List<string>.Enumerator enumerator2;
					((IDisposable)enumerator2).Dispose();
				}
			}
		}

		// Token: 0x06001554 RID: 5460 RVA: 0x0008A1B8 File Offset: 0x000883B8
		[o_00__("3021")]
		public void SendChatMessage(string BuddyName, string msg)
		{
			IMBuddy imbuddy = null;
			if (this.Buddies.Contains(BuddyName))
			{
				imbuddy = this.Buddies[BuddyName];
			}
			if (imbuddy == null)
			{
				try
				{
					foreach (OOO_0 ooo_ in this.oOo_o____o.o..Values)
					{
						if (Operators.CompareString(ooo_.oo__o0_O0.o00.(), BuddyName, true) == 0)
						{
							imbuddy = ooo_;
						}
					}
				}
				finally
				{
					Dictionary<string, OOO_0>.ValueCollection.Enumerator enumerator;
					((IDisposable)enumerator).Dispose();
				}
			}
			if (imbuddy == null)
			{
				try
				{
					foreach (oOO_O oOO_O in this.oOo_o____o.o..Values)
					{
						if (Operators.CompareString(oOO_O.Name, BuddyName, true) == 0)
						{
							imbuddy = oOO_O;
						}
					}
				}
				finally
				{
					Dictionary<string, oOO_O>.ValueCollection.Enumerator enumerator2;
					((IDisposable)enumerator2).Dispose();
				}
			}
			if (imbuddy != null)
			{
				if (imbuddy is OOO_0)
				{
					this.O.oooO___OO.(((OOO_0)imbuddy).o0.o_O_Oo_00o_.(), msg, true);
					return;
				}
				if (imbuddy is oOO_O)
				{
					this.O.oooO___OO.(((oOO_O)imbuddy).o00o0_O_.____.(), msg, true);
					return;
				}
				if (imbuddy is IMBuddy)
				{
					if (imbuddy.OnLine)
					{
						this.O000o._0_.++;
						this.O.Oo0OO00..Add(this.O000o._0_., new OOo(imbuddy, msg));
						this.Send(imbuddy.Name, string.Concat(new string[]
						{
							"={",
							msg,
							"\u0004",
							this.O000o._0_..ToString(),
							"}="
						}), true, false);
					}
					else
					{
						this.Send(imbuddy.Name, "={" + msg + "}=", true, false);
					}
					string text = msg.Replace("\v", "");
					if (text.StartsWith("{!}"))
					{
						text = text.Substring(3);
					}
					this.O.oooO___OO.(imbuddy.Name, text, 2, 1, null);
				}
			}
		}

		// Token: 0x06001555 RID: 5461 RVA: 0x0008A3AC File Offset: 0x000885AC
		internal void <<EMPTY_NAME>>(string A_0)
		{
			this.O.oooO___OO.("", A_0);
		}

		// Token: 0x06001556 RID: 5462 RVA: 0x0008A3BC File Offset: 0x000885BC
		internal void <<EMPTY_NAME>>(string A_0, string A_1)
		{
			IPEndPoint ipendPoint = null;
			if (Operators.CompareString(A_0, "", true) == 0)
			{
				ipendPoint = this.O0o0__0__OO._.;
			}
			else if (this.Buddies.Contains(A_0))
			{
				ipendPoint = this.Buddies[A_0].WanIP;
			}
			if (ipendPoint != null)
			{
				this.O.oooO___OO.(ipendPoint, A_1);
			}
		}

		// Token: 0x06001557 RID: 5463 RVA: 0x0008A410 File Offset: 0x00088610
		internal void <<EMPTY_NAME>>(IPEndPoint A_0, string A_1)
		{
			byte[] bytes = Encoding.Unicode.GetBytes(A_1);
			this.O0o0__0__OO._..Send(bytes, bytes.Length, A_0);
		}

		// Token: 0x06001558 RID: 5464 RVA: 0x0008A43C File Offset: 0x0008863C
		internal void <<EMPTY_NAME>>(int A_0 = 5, int A_1 = -1)
		{
			if (!this.O0o0_0oO._.)
			{
				object buddies = this.Buddies;
				lock (buddies)
				{
					DataView dataView;
					checked
					{
						if (A_1 > 0)
						{
							string s = "^\v" + this.OOooO._o0_. + "\v" + this.o_o_0_oO0_.0oo.;
							byte[] bytes = Encoding.Unicode.GetBytes(s);
							this.Oo0_o00o.o..Send(bytes, bytes.Length, this.O0o0__0__OO._.);
							DateTime now = DateTime.Now;
							this.Buddies.oO._Ooo.();
							while (DateTime.Compare(DateTime.Now, now.AddSeconds((double)A_0)) < 0)
							{
								if (this.Oo0_o00o.o..Available > 0)
								{
									now = DateTime.Now;
									IPEndPoint ipendPoint = new IPEndPoint(IPAddress.Any, 0);
									byte[] bytes2 = this.Oo0_o00o.o..Receive(ref ipendPoint);
									string[] array = Encoding.Unicode.GetString(bytes2).Split(new char[]
									{
										'\v'
									});
									for (int i = 0; i < array.Length; i++)
									{
										string[] array2 = array[i].Split(new char[]
										{
											'\t'
										});
										if (array2.Length == 5 && Operators.CompareString(array2[0], "^", true) == 0)
										{
											IPEndPoint a_ = o0000O___0.O_00o._O.(array2[2]);
											this.Buddies.ooOOo__.OO.(new IMBuddy(array2[1], a_, array2[3]));
											if (Operators.CompareString(array2[4], "None", true) != 0)
											{
												this.Buddies[array2[1]].LanIP = o0000O___0.O_00o._O.(array2[4]);
											}
											this.Buddies[array2[1]].Ready = true;
										}
										else if (array2.Length == 2 && Operators.CompareString(array2[0], "^", true) == 0)
										{
											this.Buddies.ooOOo__.OO.(new IMBuddy(array2[1], null, null));
										}
									}
									if (this.Buddies.Count == this.o__OOo_.o.)
									{
										break;
									}
								}
							}
						}
						if (this.ReceiveNotice)
						{
							IMBuddy imbuddy = new IMBuddy("[System]", null, null);
							imbuddy.SimpleName = "系统通知";
							this.Buddies.ooOOo__.OO.(imbuddy);
						}
						if (!o_0_oOO__.o0.0oO0.() && this.Buddies.Count > 20)
						{
							IMBuddyCollections imbuddyCollections = new IMBuddyCollections();
							try
							{
								foreach (IMBuddy a_2 in this.Buddies)
								{
									imbuddyCollections.ooOOo__.OO.(a_2);
									if (imbuddyCollections.Count >= 20)
									{
										break;
									}
								}
							}
							finally
							{
								IEnumerator<IMBuddy> enumerator;
								if (enumerator != null)
								{
									enumerator.Dispose();
								}
							}
							this.OoO.000O0o. = imbuddyCollections;
						}
						try
						{
							foreach (IMBuddy imbuddy2 in this.Buddies)
							{
								if (imbuddy2.OnLine)
								{
									if (imbuddy2.OoO_o__oOOo.o. == 0 && imbuddy2.LanIP != null)
									{
										string text = imbuddy2.WanIP.ToString();
										string text2 = this.WanIP.ToString();
										text = text.Substring(0, text.IndexOf(":"));
										text2 = text2.Substring(0, text2.IndexOf(":"));
										if (Operators.CompareString(text, text2, true) == 0)
										{
											this.O.oooO___OO.(imbuddy2.LanIP, "#1\v" + this.UserName + "\v" + this.o_o_0_oO0_.0oo.);
										}
									}
									this.O.oooO___OO.(imbuddy2.Name, "#\v" + this.UserName + "\v" + this.o_o_0_oO0_.0oo.);
									imbuddy2.LastReceiveHeartbeatTime = DateTime.Now;
									imbuddy2.ooOOo__.OO. = DateTime.Now;
								}
							}
						}
						finally
						{
							IEnumerator<IMBuddy> enumerator2;
							if (enumerator2 != null)
							{
								enumerator2.Dispose();
							}
						}
						this.o.oOOO000.();
						if (this.O0o0__0__OO._..Count > 0)
						{
							List<string> list = new List<string>();
							List<string> list2 = new List<string>();
							try
							{
								foreach (string text3 in this.O0o0__0__OO._..Keys)
								{
									list.Add(text3);
									list2.Add(this.O0o0__0__OO._.[text3]);
								}
							}
							finally
							{
								Dictionary<string, string>.KeyCollection.Enumerator enumerator3;
								((IDisposable)enumerator3).Dispose();
							}
							this.O_0__o00._O0o0.(list, list2);
						}
						dataView = new DataView(this.oo.O__., "[Read] = 0", "Name", DataViewRowState.CurrentRows);
					}
					if (dataView.Count > 0)
					{
						string text4 = dataView[0]["Name"].ToString();
						int num = 1;
						int num2 = dataView.Count - 1;
						for (int j = 1; j <= num2; j++)
						{
							if (Operators.CompareString(dataView[j]["Name"].ToString(), text4, true) == 0)
							{
								num++;
							}
							else
							{
								this.O_.o0_0_0oo00.(text4, num);
								num = 1;
								text4 = dataView[j]["Name"].ToString();
							}
						}
						this.O_.o0_0_0oo00.(text4, num);
					}
				}
			}
		}

		// Token: 0x06001559 RID: 5465 RVA: 0x0008A970 File Offset: 0x00088B70
		private void <<EMPTY_NAME>>(string A_0, int A_1)
		{
			if (this.oOo_o____o.o..ContainsKey(A_0))
			{
				this.oOo_o____o.o.[A_0].O_o000o._. = A_1;
				return;
			}
			if (this.oOo_o____o.o..ContainsKey(A_0))
			{
				this.oOo_o____o.o.[A_0].O_o000o._. = A_1;
				return;
			}
			if (this.Buddies.Contains(A_0))
			{
				this.Buddies[A_0].O_o000o._. = A_1;
			}
		}

		// Token: 0x0600155A RID: 5466 RVA: 0x0008A9E0 File Offset: 0x00088BE0
		private void <<EMPTY_NAME>>()
		{
			if (!this.O0o0_0oO._.)
			{
				UdpClient udpClient = new UdpClient(0);
				o0000O___0.ooo__O00.0.(udpClient);
				udpClient.Client.ReceiveBufferSize = 81920;
				string s = "+$\v" + this.OOooO._o0_. + "\v" + this.o_o_0_oO0_.0oo.;
				byte[] bytes = Encoding.Unicode.GetBytes(s);
				udpClient.Send(bytes, bytes.Length, this.O0o0__0__OO._.);
				o00o_0OOO0oO0 o00o_0OOO0oO = new o00o_0OOO0oO0(udpClient, this.O0o0__0__OO._.);
				if (o00o_0OOO0oO.O.o0O__OOoOo0.())
				{
					string text = o00o_0OOO0oO.O.o0O__OOoOo0.();
					if (Operators.CompareString(text, "", true) == 0)
					{
						this.oo.O__..Fill(this.oo.O__.);
						return;
					}
					string[] array = text.Split(new char[]
					{
						'\f'
					});
					List<Client_MessageEventargs> list = new List<Client_MessageEventargs>();
					List<weMessageReceived> list2 = new List<weMessageReceived>();
					string[] array2 = array;
					for (int i = 0; i < array2.Length; i = checked(i + 1))
					{
						string[] array3 = array2[i].Split(new char[]
						{
							'\v'
						});
						if (Operators.CompareString(array3[0], "*", true) == 0 && array3.Length == 7)
						{
							if (Operators.CompareString(array3[1], this.UserName, true) == 0)
							{
								OOO_0 ooo_ = new OOO_0(array3[2], this.WanIP, array3[4], array3[3]);
								ooo_.oo.___.(Conversions.ToDate(array3[6]));
								List<IMBuddy> list3 = new List<IMBuddy>();
								foreach (string text2 in array3[5].Split(new char[]
								{
									','
								}))
								{
									if (this.Buddies.Contains(text2))
									{
										list3.Add(this.Buddies[text2]);
									}
								}
								ooo_.oo.___.(list3);
								this.oOo_o____o.o..Add(ooo_.o0.o_O_Oo_00o_.(), ooo_);
							}
							else if (this.Buddies.Contains(array3[1]))
							{
								oOO_O oOO_O = new oOO_O(array3[2], array3[4], this.Buddies[array3[1]], array3[3], array3[5]);
								oOO_O.o0_o.00o__O.(Conversions.ToDate(array3[6]));
								this.oOo_o____o.o..Add(oOO_O.o00o0_O_.____.(), oOO_O);
							}
							DataRow[] array5 = this.o.0_0O..Select("MeetingKey = '" + array3[4] + "'");
							DataRow dataRow;
							if (array5.Length > 0)
							{
								dataRow = array5[0];
							}
							else
							{
								dataRow = this.o.0_0O..NewRow();
								dataRow["MeetingKey"] = array3[4];
								this.o.0_0O..Rows.Add(dataRow);
							}
							dataRow["Hostess"] = array3[1];
							dataRow["MeetingName"] = array3[2];
							dataRow["DateTime"] = array3[6];
							dataRow["Description"] = array3[3];
							dataRow["Members"] = array3[5];
							dataRow["Finish"] = false;
						}
						else if (Operators.CompareString(array3[0], "*", true) == 0 && array3.Length == 8)
						{
							if (!this.oOo_o____o.o..ContainsKey(array3[4]) && !this.oOo_o____o.o..ContainsKey(array3[4]))
							{
								DataRow dataRow2 = this.o.0_0O..NewRow();
								dataRow2["MeetingKey"] = array3[4];
								dataRow2["Hostess"] = array3[1];
								dataRow2["MeetingName"] = array3[2];
								dataRow2["DateTime"] = array3[6];
								dataRow2["Description"] = array3[3];
								dataRow2["Members"] = array3[5];
								dataRow2["Finish"] = true;
								this.o.0_0O..Rows.Add(dataRow2);
							}
						}
						else if (array3.Length == 4 && Operators.CompareString(array3[0], "$", true) == 0)
						{
							if (this.Buddies.Contains(array3[1]) || Operators.CompareString(array3[1], "", true) == 0)
							{
								if (array3[2].StartsWith("={") && array3[2].EndsWith("}="))
								{
									DataRow dataRow3 = this.oo.O__..NewRow();
									dataRow3["Name"] = array3[1];
									dataRow3["Type"] = 1;
									string text3 = array3[2].Substring(2, array3[2].Length - 4);
									if (text3.StartsWith("{!}"))
									{
										text3 = text3.Substring(3);
										string text4 = array3[1];
										if (Operators.CompareString(text4, "[System]", true) == 0)
										{
											text4 = "系统通知";
										}
										OO_00oOO.PopMessage(text3, text4, PopiconEnum.Infomation, -1);
									}
									dataRow3["Content"] = text3;
									dataRow3["Time"] = Conversions.ToDate(array3[3]);
									dataRow3["Read"] = 0;
									this.oo.O__..Rows.Add(dataRow3);
								}
								else
								{
									Client_MessageEventargs client_MessageEventargs = new Client_MessageEventargs(this, array3[1], array3[2]);
									DateTime dateTime;
									if (DateTime.TryParse(array3[3], out dateTime))
									{
										client_MessageEventargs.SendTime = client_MessageEventargs.SendTime;
									}
									list.Add(client_MessageEventargs);
								}
							}
						}
						else if (array3.Length == 4 && Operators.CompareString(array3[0], "=$", true) == 0)
						{
							if (array3[2].StartsWith("={") && array3[2].EndsWith("}="))
							{
								DataRow dataRow4 = this.oo.O__..NewRow();
								if (array3[1].IndexOf('\t') < 0)
								{
									dataRow4["Name"] = array3[1];
								}
								else
								{
									string[] array6 = array3[1].Split(new char[]
									{
										'\t'
									});
									dataRow4["Name"] = array6[0];
									if (!this.O0o0__0__OO._..ContainsKey(array6[0]) && array6.Length == 2)
									{
										this.O0o0__0__OO._..Add(array6[0], array6[1]);
									}
								}
								dataRow4["Type"] = 1;
								string text5 = array3[2].Substring(2, array3[2].Length - 4);
								if (text5.StartsWith("{!}"))
								{
									text5 = text5.Substring(3);
								}
								dataRow4["Content"] = text5;
								dataRow4["Time"] = Conversions.ToDate(array3[3]);
								dataRow4["Read"] = 0;
								this.oo.O__..Rows.Add(dataRow4);
							}
							else
							{
								string text6 = array3[2];
								int a_;
								if (text6.StartsWith("\u0002=?") && text6.EndsWith("?="))
								{
									a_ = 1;
								}
								else if (text6.StartsWith("\u0002<?") && text6.EndsWith("?>"))
								{
									a_ = 2;
								}
								weMessageReceived item = new weMessageReceived(this, array3[1], a_, text6);
								list2.Add(item);
							}
						}
						else if (array3.Length == 5 && Operators.CompareString(array3[0], "*1", true) == 0)
						{
							DataRow dataRow5 = this.oo.O__..NewRow();
							dataRow5["Name"] = array3[2];
							dataRow5["Type"] = 1;
							dataRow5["Content"] = array3[3];
							dataRow5["Time"] = Conversions.ToDate(array3[4]);
							dataRow5["Read"] = 0;
							dataRow5["MeetingSender"] = array3[1];
							this.oo.O__..Rows.Add(dataRow5);
						}
					}
					this.o.0_0O..Update(this.o.0_0O.);
					this.oo.O__..Update(this.oo.O__.);
					this.oo.O__..Rows.Clear();
					this.oo.O__..Fill(this.oo.O__.);
					try
					{
						foreach (Client_MessageEventargs client_MessageEventargs2 in list)
						{
							O00O0_oo_.OOoo0_00.O0o_O.(O00O0_oo_.O___.O_0OoO., "Client_ReceivedMessage", new object[]
							{
								client_MessageEventargs2
							}, true, "项目", false);
						}
					}
					finally
					{
						List<Client_MessageEventargs>.Enumerator enumerator;
						((IDisposable)enumerator).Dispose();
					}
					try
					{
						foreach (weMessageReceived weMessageReceived in list2)
						{
							O00O0_oo_.OOoo0_00.O0o_O.(O00O0_oo_.O___.O_0OoO., "Client_WeMessageReceived", new object[]
							{
								weMessageReceived
							}, true, "项目", false);
						}
					}
					finally
					{
						List<weMessageReceived>.Enumerator enumerator2;
						((IDisposable)enumerator2).Dispose();
					}
				}
			}
		}

		// Token: 0x0600155B RID: 5467 RVA: 0x0008B290 File Offset: 0x00089490
		[EditorBrowsable(EditorBrowsableState.Never)]
		public string SendWait(params object[] args)
		{
			string result;
			if (args.Length == 1)
			{
				result = this.SendWait(Conversions.ToString(args[0]), -1);
			}
			else if (args.Length == 2)
			{
				result = this.SendWait(Conversions.ToString(args[0]), Conversions.ToInteger(args[1]));
			}
			return result;
		}

		// Token: 0x0600155C RID: 5468 RVA: 0x0008B2D4 File Offset: 0x000894D4
		[o_00__("2991")]
		public string SendWait(string msg, int TimeOut = -1)
		{
			string result;
			if (this.O0o0_0oO._.)
			{
				result = "";
			}
			else
			{
				this.O_0__o00._O0o0.();
				if (TimeOut == -1)
				{
					TimeOut = this.o.0_o0_0O.;
				}
				TimeOut = Math.Max(1, TimeOut);
				msg = string.Concat(new string[]
				{
					"$\v",
					this.OOooO._o0_.,
					"\v",
					msg,
					"\v",
					this.o_o_0_oO0_.0oo.
				});
				byte[] bytes = Encoding.Unicode.GetBytes(msg);
				this.Oo0_o00o.o..Send(bytes, bytes.Length, this.O0o0__0__OO._.);
				DateTime now = DateTime.Now;
				while (DateTime.Compare(DateTime.Now, now.AddSeconds((double)TimeOut)) < 0)
				{
					if (this.Oo0_o00o.o..Available > 0)
					{
						IPEndPoint ipendPoint = new IPEndPoint(IPAddress.Any, 0);
						byte[] bytes2 = this.Oo0_o00o.o..Receive(ref ipendPoint);
						string[] array = Encoding.Unicode.GetString(bytes2).Split(new char[]
						{
							'\v'
						});
						if (array.Length == 4 && Operators.CompareString(array[3], this.o_o_0_oO0_.0oo., true) == 0)
						{
							return array[2];
						}
						return "";
					}
				}
				result = "";
			}
			return result;
		}

		// Token: 0x0600155D RID: 5469 RVA: 0x0008B404 File Offset: 0x00089604
		internal string <<EMPTY_NAME>>(string A_0, int A_1 = -1)
		{
			string result;
			if (this.O0o0_0oO._.)
			{
				result = "";
			}
			else
			{
				this.O_0__o00._O0o0.();
				if (A_1 == -1)
				{
					A_1 = this.o.0_o0_0O.;
				}
				A_1 = Math.Max(1, A_1);
				byte[] bytes = Encoding.Unicode.GetBytes(A_0);
				this.Oo0_o00o.o..Send(bytes, bytes.Length, this.O0o0__0__OO._.);
				DateTime now = DateTime.Now;
				while (DateTime.Compare(DateTime.Now, now.AddSeconds((double)A_1)) < 0)
				{
					if (this.Oo0_o00o.o..Available > 0)
					{
						IPEndPoint ipendPoint = new IPEndPoint(IPAddress.Any, 0);
						byte[] bytes2 = this.Oo0_o00o.o..Receive(ref ipendPoint);
						return Encoding.Unicode.GetString(bytes2);
					}
				}
				result = "";
			}
			return result;
		}

		// Token: 0x0600155E RID: 5470 RVA: 0x0008B4C0 File Offset: 0x000896C0
		private void <<EMPTY_NAME>>()
		{
			while (this.Oo0_o00o.o..Available > 0)
			{
				IPEndPoint ipendPoint = new IPEndPoint(IPAddress.Any, 0);
				this.Oo0_o00o.o..Receive(ref ipendPoint);
			}
		}

		// Token: 0x0600155F RID: 5471 RVA: 0x0008B4F8 File Offset: 0x000896F8
		internal void <<EMPTY_NAME>>(object A_0)
		{
			object buddies = this.Buddies;
			lock (buddies)
			{
				if (!this.O0o0_0oO._.)
				{
					string s = "#\v" + this.UserName + "\v" + this.o_o_0_oO0_.0oo.;
					byte[] bytes = Encoding.Unicode.GetBytes(s);
					byte[] bytes2 = Encoding.Unicode.GetBytes("###\v" + this.UserName + "\v" + this.o_o_0_oO0_.0oo.);
					if (!this.StopHeartbratServer)
					{
						this.O0o0__0__OO._..Send(bytes, bytes.Length, this.O0o0__0__OO._.);
					}
					if (!this.StopHeartbratBuddy)
					{
						try
						{
							foreach (IMBuddy imbuddy in this.Buddies)
							{
								if (imbuddy.OnLine)
								{
									this.O0o0__0__OO._..Send(bytes, bytes.Length, imbuddy.WanIP);
									if (imbuddy.ooOOo__.OO. == 0 && imbuddy.O_.0o_0_0. < 3)
									{
										this.O0o0__0__OO._..Send(bytes2, bytes2.Length, imbuddy.WanIP);
										imbuddy.O_.0o_0_0.++;
									}
								}
							}
						}
						finally
						{
							IEnumerator<IMBuddy> enumerator;
							if (enumerator != null)
							{
								enumerator.Dispose();
							}
						}
					}
				}
			}
		}

		// Token: 0x06001560 RID: 5472 RVA: 0x0008B664 File Offset: 0x00089864
		internal DataRow <<EMPTY_NAME>>(string A_0, string A_1, int A_2, int A_3, string A_4)
		{
			try
			{
				if (this.OoO.000O0o. != null)
				{
					DataRow dataRow = this.oo.O__..NewRow();
					dataRow["Name"] = A_0;
					dataRow["Type"] = A_2;
					dataRow["Content"] = A_1;
					dataRow["Time"] = DateTime.Now;
					dataRow["Read"] = A_3;
					dataRow["MeetingSender"] = A_4;
					this.oo.O__..Rows.Add(dataRow);
					this.oo.O__..Update(new DataRow[]
					{
						dataRow
					});
					dataRow["_Identify"] = RuntimeHelpers.GetObjectValue(this.oOo_o____o.o..ExecuteScalar());
					dataRow.AcceptChanges();
					IMBuddy imbuddy = null;
					if (A_4 == null)
					{
						if (!this.Buddies.Contains(A_0))
						{
							return null;
						}
						imbuddy = this.Buddies[A_0];
					}
					else if (this.oOo_o____o.o..ContainsKey(A_0))
					{
						imbuddy = this.oOo_o____o.o.[A_0];
					}
					else if (this.oOo_o____o.o..ContainsKey(A_0))
					{
						imbuddy = this.oOo_o____o.o.[A_0];
					}
					else
					{
						if (this.OOooO._o0_..o0O_oO_OO0O.o. != null && this.OOooO._o0_..o0O_oO_OO0O.o..Tag is o000_oo00o0O)
						{
							o000_oo00o0O o000_oo00o0O = (o000_oo00o0O)this.OOooO._o0_..o0O_oO_OO0O.o..Tag;
							if (this.oOo_o____o.o..ContainsKey(o000_oo00o0O.o0_O._o_0_0O0.()))
							{
								imbuddy = this.oOo_o____o.o.[o000_oo00o0O.o0_O._o_0_0O0.()];
							}
							else if (this.oOo_o____o.o..ContainsKey(o000_oo00o0O.o0_O._o_0_0O0.()))
							{
								imbuddy = this.oOo_o____o.o.[o000_oo00o0O.o0_O._o_0_0O0.()];
							}
						}
						if (imbuddy == null)
						{
							return null;
						}
					}
					if (this.OOooO._o0_. != null && this.OOooO._o0_..O__0ooo.o.)
					{
						if (this.OOooO._o0_..o0O_oO_OO0O.o. != null && this.OOooO._o0_..o0O_oO_OO0O.o..Tag == imbuddy && this.OOooO._o0_..o0O_oO_OO0O.o..TopicPage.Index != 0)
						{
							this.OOooO._o0_..oooo_o._000o_.();
						}
						C1TopicLink c1TopicLink = this.OOooO._o0_..oO0o0o.O_0o.().Pages[0].FindLinkByTag(imbuddy);
						bool flag = false;
						if (c1TopicLink != this.OOooO._o0_..o0O_oO_OO0O.o. && c1TopicLink != null && this.OOooO._o0_..o0O_oO_OO0O.o. != null && this.OOooO._o0_..o0O_oO_OO0O.o..Tag is o000_oo00o0O)
						{
							o000_oo00o0O o000_oo00o0O2 = (o000_oo00o0O)this.OOooO._o0_..o0O_oO_OO0O.o..Tag;
							if (this.oOo_o____o.o..ContainsKey(o000_oo00o0O2.o0_O._o_0_0O0.()) && c1TopicLink.Tag == this.oOo_o____o.o.[o000_oo00o0O2.o0_O._o_0_0O0.()])
							{
								flag = true;
							}
							else if (this.oOo_o____o.o..ContainsKey(o000_oo00o0O2.o0_O._o_0_0O0.()) && c1TopicLink.Tag == this.oOo_o____o.o.[o000_oo00o0O2.o0_O._o_0_0O0.()])
							{
								flag = true;
							}
						}
						if ((c1TopicLink != null && this.OOooO._o0_..o0O_oO_OO0O.o. == c1TopicLink) || flag)
						{
							o0oOooOO00o0 o0oOooOO00o = this.OOooO._o0_..Oo_.oOoo00_.();
							o0oOooOO00o.BeginUpdate();
							this.OOooO._o0_..O__o0o.__.(o0oOooOO00o, dataRow);
							o0oOooOO00o.EndUpdate();
							o0oOooOO00o.ShowCell(o0oOooOO00o.Rows.Count - 1, 0);
							if (o0oOooOO00o.Row == 0)
							{
								o0oOooOO00o.Select(1, 1, 2, 1);
							}
						}
						else
						{
							imbuddy.O_o000o._.++;
							if (c1TopicLink == null)
							{
								c1TopicLink = new C1TopicLink();
								c1TopicLink.Text = imbuddy.SimpleName + "(" + Conversions.ToString(imbuddy.O_o000o._.) + ")";
								c1TopicLink.Tag = imbuddy;
								if (imbuddy is OOO_0 || imbuddy is oOO_O)
								{
									c1TopicLink.ImageIndex = 9;
								}
								else if (imbuddy.FromWeChat)
								{
									c1TopicLink.ImageIndex = 20;
								}
								else if (imbuddy.OnLine)
								{
									c1TopicLink.ImageIndex = 0;
								}
								else
								{
									c1TopicLink.ImageIndex = 1;
								}
								this.OOooO._o0_..oO0o0o.O_0o.().Pages[0].Links.Add(c1TopicLink);
								if (!this.OOooO._o0_..oO0o0o.O_0o.().Pages[0].PageVisible)
								{
									this.OOooO._o0_..oO0o0o.O_0o.().Pages[0].PageVisible = true;
								}
							}
							else
							{
								c1TopicLink.Text = imbuddy.SimpleName + "(" + Conversions.ToString(imbuddy.O_o000o._.) + ")";
							}
						}
					}
					else if (A_3 == 0)
					{
						imbuddy.O_o000o._.++;
					}
					if (A_2 == 1 && OO_00oOO.FileSys.FileExists(O00O0_oo_.Ooo_Oo.O0ooO.() + "msg.wav"))
					{
						OO_00oOO.Audio.Play(O00O0_oo_.Ooo_Oo.O0ooO.() + "msg.wav", AudioPlayMode.Background);
					}
					return dataRow;
				}
				return null;
			}
			catch (Exception a_)
			{
				O0_0_O__.o0OOo__._o.(a_, "");
			}
			return null;
		}

		// Token: 0x06001561 RID: 5473 RVA: 0x0008BB80 File Offset: 0x00089D80
		internal void <<EMPTY_NAME>>()
		{
			try
			{
				if (!OO_00oOO.FileSys.DirectoryExists(OO_00oOO.ProjectPath + "QQClient"))
				{
					OO_00oOO.FileSys.CreateDirectory(OO_00oOO.ProjectPath + "QQClient");
				}
				if (!OO_00oOO.FileSys.FileExists(OO_00oOO.ProjectPath + "QQClient\\" + this.DataFile))
				{
					OO_00oOO.FileSys.CopyFile(O00O0_oo_.Ooo_Oo.O0ooO.() + "IMclient.mdb", OO_00oOO.ProjectPath + "QQClient\\" + this.DataFile);
				}
				this.oo.O__. = new DataTable();
				this.o.0_0O. = new DataTable();
				this.OoO.000O0o. = new OleDbConnection(OooOOoOOo.o00OOO0.o_.(OO_00oOO.ProjectPath + "QQClient\\" + this.DataFile));
				this.oo.O__. = new OleDbDataAdapter("Select * From [Messages] Where [Read] = 0", this.OoO.000O0o.);
				this.oo.O__..FillSchema(this.oo.O__., SchemaType.Source);
				this.o.0_0O. = new OleDbDataAdapter("Select * From [Meetings]", this.OoO.000O0o.);
				this.o.0_0O..FillSchema(this.o.0_0O., SchemaType.Source);
				this.o.0_0O..Fill(this.o.0_0O.);
				O__OO0__O.oO_OO0.OOoOO.(this.oo.O__.);
				O__OO0__O.oO_OO0.OOoOO.(this.o.0_0O.);
				this.oOo_o____o.o. = new OleDbCommand("Select @@IDENTITY", this.OoO.000O0o.);
				this.OoO.000O0o..Open();
			}
			catch (Exception a_)
			{
				O0_0_O__.o0OOo__._o.(a_, "");
			}
		}

		// Token: 0x06001562 RID: 5474 RVA: 0x0008BD20 File Offset: 0x00089F20
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void OpenChatWindow(params object[] args)
		{
			if (args.Length == 0)
			{
				this.OpenChatWindow();
				return;
			}
			if (args.Length == 1)
			{
				this.OpenChatWindow(Conversions.ToString(args[0]));
				return;
			}
			if (args.Length == 2)
			{
				this.OpenChatWindow(Conversions.ToString(args[0]), Conversions.ToString(args[1]));
			}
		}

		// Token: 0x06001563 RID: 5475 RVA: 0x0008BD5F File Offset: 0x00089F5F
		[o_00__("2993")]
		public void OpenChatWindow()
		{
			this.OpenChatWindow("", "");
		}

		// Token: 0x06001564 RID: 5476 RVA: 0x0008BD71 File Offset: 0x00089F71
		[o_00__("2993")]
		public void OpenChatWindow(string Caption)
		{
			this.OpenChatWindow(Caption, "");
		}

		// Token: 0x06001565 RID: 5477 RVA: 0x0008BD80 File Offset: 0x00089F80
		[o_00__("2993")]
		public void OpenChatWindow(string Caption, string ImageFile)
		{
			if (this.OOooO._o0_. == null)
			{
				f4 f = new f4(this);
				this.OOooO._o0_. = f;
				f.Owner = OO_00oOO.BaseMainForm;
				f.OOo_0oo__0.O_O.().Enabled = this.AllowSendFile;
				if (Operators.CompareString(Caption, "", true) > 0)
				{
					f.Text = Caption + "(" + this.UserName + ")";
				}
				if (!string.IsNullOrEmpty(ImageFile))
				{
					if (string.IsNullOrEmpty(Path.GetPathRoot(ImageFile)))
					{
						if (OO_00oOO.FileSys.FileExists(O00O0_oo_.Oo.O_. + ImageFile))
						{
							ImageFile = O00O0_oo_.Oo.O_. + ImageFile;
						}
						else
						{
							ImageFile = O0_0_O__.oo_0._0.(ImageFile);
						}
						if (!File.Exists(ImageFile))
						{
							ImageFile = c.oo0o__o00O._.().FileSystem.GetParentPath(Application.ExecutablePath) + "\\images\\" + c.oo0o__o00O._.().FileSystem.GetName(ImageFile);
						}
					}
					if (OO_00oOO.FileSys.FileExists(ImageFile))
					{
						f.Icon = new Icon(ImageFile);
					}
				}
				f.Show();
			}
		}

		// Token: 0x06001566 RID: 5478 RVA: 0x0008BE8C File Offset: 0x0008A08C
		internal void <<EMPTY_NAME>>(IMBuddy A_0)
		{
			A_0.OnLine = false;
			if (this.OOooO._o0_. != null && this.OOooO._o0_..O__0ooo.o.)
			{
				try
				{
					foreach (object obj in this.OOooO._o0_..oO0o0o.O_0o.().Pages)
					{
						C1TopicPage c1TopicPage = (C1TopicPage)obj;
						C1TopicLink c1TopicLink = c1TopicPage.FindLinkByTag(A_0);
						if (c1TopicLink != null)
						{
							if (c1TopicLink.TopicPage.Index == 0)
							{
								c1TopicLink.ImageIndex = 1;
							}
							else
							{
								c1TopicLink.ImageIndex = 12;
							}
							int num = 0;
							int num2 = c1TopicPage.Links.Count - 1;
							for (int i = 0; i <= num2; i++)
							{
								object objectValue = RuntimeHelpers.GetObjectValue(c1TopicPage.Links[i].Tag);
								if (objectValue is OOO_0 || objectValue is oOO_O || ((IMBuddy)objectValue).OnLine)
								{
									num++;
								}
							}
							num = Math.Min(num, c1TopicPage.Links.Count - 1);
							if (num != c1TopicLink.Index)
							{
								c1TopicPage.Links.Remove(c1TopicLink);
								c1TopicPage.Links.Insert(num, c1TopicLink);
							}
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
				if (this.OOooO._o0_..o0O_oO_OO0O.o. != null && this.OOooO._o0_..o0O_oO_OO0O.o..Tag == A_0)
				{
					this.OOooO._o0_..o_0.O_O0.("对方已经离线,您可以继续发送离线消息!");
				}
			}
		}

		// Token: 0x06001567 RID: 5479 RVA: 0x0008C008 File Offset: 0x0008A208
		internal void <<EMPTY_NAME>>(object A_0)
		{
			object[] array = (object[])A_0;
			IMBuddy a_ = (IMBuddy)array[0];
			string a_2 = array[1].ToString();
			SendTypeEnum a_3 = (SendTypeEnum)Conversions.ToInteger(array[2]);
			O_o a_4 = null;
			if (array[3] != null)
			{
				a_4 = (O_o)array[3];
			}
			bool a_5;
			if (array.Length == 5)
			{
				a_5 = Conversions.ToBoolean(array[4]);
			}
			this.O.oooO___OO.(a_, a_2, a_3, a_4, a_5);
		}

		// Token: 0x06001568 RID: 5480 RVA: 0x0008C068 File Offset: 0x0008A268
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void SendFile(params object[] args)
		{
			switch (args.Length)
			{
			case 1:
				this.SendFile(Conversions.ToString(args[0]), false);
				return;
			case 2:
				if (args[1] is bool)
				{
					this.SendFile(Conversions.ToString(args[0]), Conversions.ToBoolean(args[1]));
					return;
				}
				this.SendFile(Conversions.ToString(args[0]), Conversions.ToString(args[1]), false);
				return;
			case 3:
				this.SendFile(Conversions.ToString(args[0]), Conversions.ToString(args[1]), Conversions.ToBoolean(args[2]));
				return;
			default:
				return;
			}
		}

		// Token: 0x06001569 RID: 5481 RVA: 0x0008C0F8 File Offset: 0x0008A2F8
		[o_00__("3020")]
		public void SendFile(string BuddyName, string FileName, bool ShowProcess = false)
		{
			if (OO_00oOO.FileSys.FileExists(FileName) && this.Buddies.Contains(BuddyName) && (this.Buddies[BuddyName].OnLine || this.Buddies[BuddyName].FromWeChat))
			{
				object[] array = new object[5];
				array[0] = this.Buddies[BuddyName];
				array[1] = FileName;
				if (this.Buddies[BuddyName].FromWeChat)
				{
					array[2] = SendTypeEnum.ManualFile;
				}
				else
				{
					array[2] = SendTypeEnum.AutoFile;
				}
				if (ShowProcess)
				{
					O_o o_o = new O_o(this, this.Buddies[BuddyName], FileName, SendTypeEnum.ManualFile);
					o_o.o.o0O_00oOO__.().Text = OO_00oOO.FileSys.GetName(FileName);
					o_o.oo_o0__.o_.().Visible = false;
					o_o.o.0o_o0___0O0.().Enabled = false;
					FileInfo fileInfo = new FileInfo(FileName);
					string text;
					if (fileInfo.Length / 1024L < 1000L)
					{
						text = (fileInfo.Length / 1024L).ToString() + "K";
					}
					else
					{
						text = Strings.Format((double)fileInfo.Length / 1024.0 / 1024.0, "0.00") + "M";
					}
					o_o.o000_ooO__.o.().Text = text;
					if (this.oOo_o____o.o. == null)
					{
						this.oOo_o____o.o. = new O\u3002\u3002\u3002(this);
						this.oOo_o____o.o..Owner = OO_00oOO.BaseMainForm;
					}
					this.oOo_o____o.o..ooO.0O.(o_o);
					this.oOo_o____o.o..Show();
					array[3] = o_o;
				}
				else
				{
					array[3] = null;
				}
				array[4] = false;
				new Thread(new ParameterizedThreadStart(this.oOoo0O0.O0.)).Start(array);
			}
		}

		// Token: 0x0600156A RID: 5482 RVA: 0x0008C2C0 File Offset: 0x0008A4C0
		[o_00__("3020")]
		public void SendFile(string FileName, bool ShowProcess = false)
		{
			if (OO_00oOO.FileSys.FileExists(FileName))
			{
				object[] array = new object[5];
				array[0] = null;
				array[1] = FileName;
				array[2] = SendTypeEnum.AutoFile;
				if (ShowProcess)
				{
					O_o o_o = new O_o(this, null, FileName, SendTypeEnum.ManualFile);
					o_o.o.o0O_00oOO__.().Text = OO_00oOO.FileSys.GetName(FileName);
					o_o.oo_o0__.o_.().Visible = false;
					o_o.o.0o_o0___0O0.().Enabled = false;
					FileInfo fileInfo = new FileInfo(FileName);
					string text;
					if (fileInfo.Length / 1024L < 1000L)
					{
						text = (fileInfo.Length / 1024L).ToString() + "K";
					}
					else
					{
						text = Strings.Format((double)fileInfo.Length / 1024.0 / 1024.0, "0.00") + "M";
					}
					o_o.o000_ooO__.o.().Text = text;
					if (this.oOo_o____o.o. == null)
					{
						this.oOo_o____o.o. = new O\u3002\u3002\u3002(this);
						this.oOo_o____o.o..Owner = OO_00oOO.BaseMainForm;
					}
					this.oOo_o____o.o..ooO.0O.(o_o);
					this.oOo_o____o.o..Show();
					array[3] = o_o;
				}
				else
				{
					array[3] = null;
				}
				array[4] = false;
				new Thread(new ParameterizedThreadStart(this.oOoo0O0.O0.)).Start(array);
			}
		}

		// Token: 0x0600156B RID: 5483 RVA: 0x0008C418 File Offset: 0x0008A618
		[o_00__("3022")]
		public void SendChatFile(string BuddyName, string FileName, bool ShowProcess = false)
		{
			if (OO_00oOO.FileSys.FileExists(FileName))
			{
				this.O.oooO___OO.(BuddyName, FileName, false, ShowProcess);
			}
		}

		// Token: 0x0600156C RID: 5484 RVA: 0x0008C431 File Offset: 0x0008A631
		[o_00__("3023")]
		public void SendChatImage(string BuddyName, string FileName, bool ShowProcess = false)
		{
			if (OO_00oOO.FileSys.FileExists(FileName))
			{
				this.O.oooO___OO.(BuddyName, FileName, true, ShowProcess);
			}
		}

		// Token: 0x0600156D RID: 5485 RVA: 0x0008C44C File Offset: 0x0008A64C
		private void <<EMPTY_NAME>>(string A_0, string A_1, bool A_2, bool A_3)
		{
			string a_ = null;
			string a_2 = null;
			IMBuddy imbuddy = null;
			if (OO_00oOO.FileSys.FileExists(A_1))
			{
				if (this.Buddies.Contains(A_0))
				{
					imbuddy = this.Buddies[A_0];
					a_2 = A_0;
				}
				if (imbuddy == null)
				{
					try
					{
						foreach (OOO_0 ooo_ in this.oOo_o____o.o..Values)
						{
							if (Operators.CompareString(ooo_.oo__o0_O0.o00.(), A_0, true) == 0)
							{
								imbuddy = ooo_;
								a_2 = ooo_.o0.o_O_Oo_00o_.();
								a_ = this.UserName;
							}
						}
					}
					finally
					{
						Dictionary<string, OOO_0>.ValueCollection.Enumerator enumerator;
						((IDisposable)enumerator).Dispose();
					}
				}
				if (imbuddy == null)
				{
					try
					{
						foreach (oOO_O oOO_O in this.oOo_o____o.o..Values)
						{
							if (Operators.CompareString(oOO_O.Name, A_0, true) == 0)
							{
								imbuddy = oOO_O;
								a_2 = oOO_O.o00o0_O_.____.();
								a_ = this.UserName;
							}
						}
					}
					finally
					{
						Dictionary<string, oOO_O>.ValueCollection.Enumerator enumerator2;
						((IDisposable)enumerator2).Dispose();
					}
				}
				if (imbuddy != null)
				{
					if (A_2)
					{
						string text;
						if (A_1.StartsWith(OO_00oOO.ProjectPath + "QQClient\\CaptureFiles\\", StringComparison.CurrentCultureIgnoreCase))
						{
							text = A_1.Substring((OO_00oOO.ProjectPath + "QQClient\\CaptureFiles\\").Length);
						}
						else
						{
							string text2 = string.Concat(new string[]
							{
								OO_00oOO.ProjectPath,
								"QQClient\\CaptureFiles\\",
								Strings.Format(DateTime.Today, "yyyyMM"),
								"\\",
								o00O_O.oo0.0o0_0.(10),
								Path.GetExtension(A_1)
							});
							OO_00oOO.FileSys.CopyFile(A_1, text2, true);
							text = text2.Substring((OO_00oOO.ProjectPath + "QQClient\\CaptureFiles\\").Length);
							A_1 = text2;
						}
						text = "\u0002=(" + text + ")=";
						this.O.oooO___OO.(a_2, text, 2, 1, a_);
					}
					object[] array = new object[5];
					array[0] = imbuddy;
					array[1] = A_1;
					if (A_2)
					{
						array[2] = SendTypeEnum.Capture;
					}
					else
					{
						array[2] = SendTypeEnum.ManualFile;
					}
					if (A_3)
					{
						O_o o_o = new O_o(this, imbuddy, A_1, SendTypeEnum.ManualFile);
						o_o.o.o0O_00oOO__.().Text = OO_00oOO.FileSys.GetName(A_1);
						o_o.oo_o0__.o_.().Visible = false;
						o_o.o.0o_o0___0O0.().Enabled = false;
						FileInfo fileInfo = new FileInfo(A_1);
						string text3;
						if (fileInfo.Length / 1024L < 1000L)
						{
							text3 = (fileInfo.Length / 1024L).ToString() + "K";
						}
						else
						{
							text3 = Strings.Format((double)fileInfo.Length / 1024.0 / 1024.0, "0.00") + "M";
						}
						o_o.o000_ooO__.o.().Text = text3;
						if (this.oOo_o____o.o. == null)
						{
							this.oOo_o____o.o. = new O\u3002\u3002\u3002(this);
							this.oOo_o____o.o..Owner = OO_00oOO.BaseMainForm;
						}
						this.oOo_o____o.o..ooO.0O.(o_o);
						this.oOo_o____o.o..Show();
						array[3] = o_o;
					}
					else
					{
						array[3] = null;
					}
					array[4] = false;
					new Thread(new ParameterizedThreadStart(this.oOoo0O0.O0.)).Start(array);
				}
			}
		}

		// Token: 0x0600156E RID: 5486 RVA: 0x0008C79C File Offset: 0x0008A99C
		internal void <<EMPTY_NAME>>(IMBuddy A_0, string A_1, SendTypeEnum A_2, O_o A_3, bool A_4)
		{
			string text = o00O_O.oo0.0o0_0.(6);
			if (A_3 != null)
			{
				text = A_3.o0.O__oO_.;
			}
			UdpClient udpClient = new UdpClient(0);
			o0000O___0.ooo__O00.0.(udpClient);
			udpClient.Client.SendBufferSize = 81920;
			string text2 = "\v";
			bool flag;
			bool flag4;
			if (A_0 != null && !A_0.FromWeChat && A_0.OoO_o__oOOo.o. > 0 && A_0.ooOOo__.OO. > 0 && !A_4)
			{
				IPEndPoint ipendPoint = A_0.WanIP;
				if (ipendPoint.ToString().StartsWith("192.168.") || ipendPoint.ToString().StartsWith("127.0.0.1"))
				{
					string text3 = udpClient.Client.LocalEndPoint.ToString();
					text3 = text3.Substring(text3.IndexOf(":") + 1);
					string s = string.Concat(new string[]
					{
						"%1",
						text2,
						this.UserName,
						text2,
						this.o_o_0_oO0_.0oo.,
						text2,
						A_0.Name,
						text2,
						A_0.RandKey,
						text2,
						OO_00oOO.FileSys.GetName(A_1),
						text2,
						Conversions.ToString((int)A_2),
						text2,
						text3,
						text2,
						text
					});
					byte[] bytes = Encoding.Unicode.GetBytes(s);
					udpClient.Send(bytes, bytes.Length, this.O0o0__0__OO._.);
					DateTime now = DateTime.Now;
					flag = true;
					while (DateTime.Compare(DateTime.Now, now.AddSeconds(5.0)) < 0)
					{
						if (udpClient.Available > 0)
						{
							IPEndPoint ipendPoint2 = new IPEndPoint(IPAddress.Any, 0);
							byte[] bytes2 = udpClient.Receive(ref ipendPoint2);
							int port;
							if (int.TryParse(Encoding.Unicode.GetString(bytes2), out port))
							{
								IPEndPoint a_ = new IPEndPoint(A_0.WanIP.Address, port);
								o000_Oo o000_Oo = new o000_Oo(this, udpClient, a_, A_1, A_0, text, A_2);
								o000_Oo.o._o00_. = A_3;
								bool flag2 = false;
								object ooooO._o0_. = this.OOooO._o0_.;
								lock (ooooO._o0_.)
								{
									if (!this.OOooO._o0_..ContainsKey(o000_Oo.o0o_.__0_O.()))
									{
										this.OOooO._o0_..Add(o000_Oo.o0o_.__0_O.(), o000_Oo);
										flag2 = true;
									}
								}
								if (flag2)
								{
									flag4 = true;
									o000_Oo.OO.0o0.();
									break;
								}
								break;
							}
						}
					}
				}
			}
			if (flag)
			{
				if (!flag4 && OO_00oOO.BaseMainForm != null && OO_00oOO.BaseMainForm.IsHandleCreated)
				{
					if (A_2 == SendTypeEnum.Capture)
					{
						OO_00oOO.BaseMainForm.Invoke(new IMClient.OO_O_o00oo_(this.o.oOOO000.), new object[]
						{
							A_0,
							A_1
						});
						return;
					}
					if (A_2 == SendTypeEnum.ManualFile)
					{
						OO_00oOO.BaseMainForm.Invoke(new IMClient.OO_O_o00oo_(this.O_O0.oO_.), new object[]
						{
							A_0,
							A_1
						});
						return;
					}
				}
			}
			else
			{
				if (A_0 != null && !A_0.FromWeChat && A_0.OoO_o__oOOo.o. > 0 && A_0.ooOOo__.OO. > 0 && !A_4)
				{
					string s = string.Concat(new string[]
					{
						"%2",
						text2,
						this.UserName,
						text2,
						this.o_o_0_oO0_.0oo.,
						text2,
						OO_00oOO.FileSys.GetName(A_1),
						text2,
						Conversions.ToString((int)A_2),
						text2,
						A_0.Name,
						text2,
						A_0.RandKey,
						text2,
						text
					});
					byte[] bytes = Encoding.Unicode.GetBytes(s);
					udpClient.Send(bytes, bytes.Length, this.O0o0__0__OO._.);
					DateTime now = DateTime.Now;
					flag = true;
					while (DateTime.Compare(DateTime.Now, now.AddSeconds(5.0)) < 0)
					{
						if (udpClient.Available > 0)
						{
							IPEndPoint ipendPoint3 = new IPEndPoint(IPAddress.Any, 0);
							byte[] bytes3 = udpClient.Receive(ref ipendPoint3);
							string[] array = Encoding.Unicode.GetString(bytes3).Split(new char[]
							{
								':'
							});
							if (array.Length == 2)
							{
								IPAddress address = IPAddress.Parse(array[0]);
								int port2;
								if (int.TryParse(array[1], out port2))
								{
									IPEndPoint a_ = new IPEndPoint(address, port2);
									o000_Oo o000_Oo2 = new o000_Oo(this, udpClient, a_, A_1, A_0, text, A_2);
									o000_Oo2.o._o00_. = A_3;
									bool flag5 = false;
									object ooooO._o0_.2 = this.OOooO._o0_.;
									lock (ooooO._o0_.2)
									{
										if (!this.OOooO._o0_..ContainsKey(o000_Oo2.o0o_.__0_O.()))
										{
											this.OOooO._o0_..Add(o000_Oo2.o0o_.__0_O.(), o000_Oo2);
											flag5 = true;
										}
									}
									if (flag5)
									{
										flag4 = true;
										o000_Oo2.OO.0o0.();
										break;
									}
									break;
								}
							}
						}
					}
				}
				if (flag)
				{
					if (!flag4 && OO_00oOO.BaseMainForm != null && OO_00oOO.BaseMainForm.IsHandleCreated)
					{
						if (A_2 == SendTypeEnum.Capture)
						{
							OO_00oOO.BaseMainForm.Invoke(new IMClient.OO_O_o00oo_(this.o.oOOO000.), new object[]
							{
								A_0,
								A_1
							});
							return;
						}
						if (A_2 == SendTypeEnum.ManualFile)
						{
							OO_00oOO.BaseMainForm.Invoke(new IMClient.OO_O_o00oo_(this.O_O0.oO_.), new object[]
							{
								A_0,
								A_1
							});
							return;
						}
					}
				}
				else
				{
					if (A_2 == SendTypeEnum.AutoFile && A_0 != null && !A_0.FromWeChat && !(A_0 is OOO_0) && !(A_0 is oOO_O))
					{
						if (A_0.OnLine)
						{
							string s = string.Concat(new string[]
							{
								"%10",
								text2,
								this.UserName,
								text2,
								this.o_o_0_oO0_.0oo.,
								text2,
								OO_00oOO.FileSys.GetName(A_1),
								text2,
								A_0.Name,
								text2,
								A_0.RandKey,
								text2,
								text
							});
							byte[] bytes = Encoding.Unicode.GetBytes(s);
							udpClient.Send(bytes, bytes.Length, this.O0o0__0__OO._.);
							DateTime now = DateTime.Now;
							while (DateTime.Compare(DateTime.Now, now.AddSeconds(5.0)) < 0)
							{
								if (udpClient.Available > 0)
								{
									IPEndPoint ipendPoint4 = new IPEndPoint(IPAddress.Any, 0);
									byte[] bytes4 = udpClient.Receive(ref ipendPoint4);
									string[] array2 = Encoding.Unicode.GetString(bytes4).Split(new char[]
									{
										'\t'
									});
									int port3;
									if (array2.Length == 2 && int.TryParse(array2[0], out port3) && Operators.CompareString(array2[1], text, true) == 0)
									{
										IPEndPoint a_ = new IPEndPoint(this.O0o0__0__OO._..Address, port3);
										o000_Oo o000_Oo3 = new o000_Oo(this, udpClient, a_, A_1, A_0, text, SendTypeEnum.AutoFile);
										bool flag7 = false;
										object ooooO._o0_.3 = this.OOooO._o0_.;
										lock (ooooO._o0_.3)
										{
											if (!this.OOooO._o0_..ContainsKey(o000_Oo3.o0o_.__0_O.()))
											{
												this.OOooO._o0_..Add(o000_Oo3.o0o_.__0_O.(), o000_Oo3);
												flag7 = true;
											}
										}
										if (flag7)
										{
											flag4 = true;
											o000_Oo3.OO.0o0.();
											break;
										}
										break;
									}
								}
							}
						}
					}
					else
					{
						string s = string.Concat(new string[]
						{
							"%3",
							text2,
							this.UserName,
							text2,
							this.o_o_0_oO0_.0oo.,
							text2,
							OO_00oOO.FileSys.GetName(A_1),
							text2,
							Conversions.ToString((int)A_2),
							text2,
							text
						});
						byte[] bytes = Encoding.Unicode.GetBytes(s);
						udpClient.Send(bytes, bytes.Length, this.O0o0__0__OO._.);
						DateTime now = DateTime.Now;
						while (DateTime.Compare(DateTime.Now, now.AddSeconds(5.0)) < 0)
						{
							if (udpClient.Available > 0)
							{
								IPEndPoint ipendPoint5 = new IPEndPoint(IPAddress.Any, 0);
								byte[] bytes5 = udpClient.Receive(ref ipendPoint5);
								string[] array3 = Encoding.Unicode.GetString(bytes5).Split(new char[]
								{
									'\t'
								});
								int port4;
								if (array3.Length == 2 && int.TryParse(array3[1], out port4))
								{
									IPEndPoint a_ = new IPEndPoint(this.O0o0__0__OO._..Address, port4);
									o000_Oo o000_Oo4 = new o000_Oo(this, udpClient, a_, A_1, A_0, text, A_2);
									o000_Oo4.o._o00_. = A_3;
									o000_Oo4.O.0_0__0_00.(array3[0]);
									bool flag9 = false;
									object ooooO._o0_.4 = this.OOooO._o0_.;
									lock (ooooO._o0_.4)
									{
										if (!this.OOooO._o0_..ContainsKey(o000_Oo4.o0o_.__0_O.()))
										{
											this.OOooO._o0_..Add(o000_Oo4.o0o_.__0_O.(), o000_Oo4);
											flag9 = true;
										}
									}
									if (flag9)
									{
										flag4 = true;
										o000_Oo4.OO.0o0.();
										break;
									}
									break;
								}
							}
						}
					}
					if (!flag4 && OO_00oOO.BaseMainForm != null && OO_00oOO.BaseMainForm.IsHandleCreated)
					{
						if (A_2 == SendTypeEnum.Capture)
						{
							OO_00oOO.BaseMainForm.Invoke(new IMClient.OO_O_o00oo_(this.o.oOOO000.), new object[]
							{
								A_0,
								A_1
							});
							return;
						}
						if (A_2 == SendTypeEnum.ManualFile)
						{
							OO_00oOO.BaseMainForm.Invoke(new IMClient.OO_O_o00oo_(this.O_O0.oO_.), new object[]
							{
								A_0,
								A_1
							});
							return;
						}
						if (A_2 == SendTypeEnum.AutoFile)
						{
							AfterSendFileEventArgs afterSendFileEventArgs = new AfterSendFileEventArgs(Interaction.IIf(A_0 == null, "", A_0.Name).ToString(), A_1, false);
							OO_00oOO.BaseMainForm.Invoke(new IMClient.o0_0OO__O_O_(this.O_0__o00._O0o0.), new object[]
							{
								afterSendFileEventArgs
							});
						}
					}
				}
			}
		}

		// Token: 0x0600156F RID: 5487 RVA: 0x0008D158 File Offset: 0x0008B358
		private void <<EMPTY_NAME>>(IMBuddy A_0, string A_1)
		{
			string a_ = "\u0002/\u0002=(" + A_1.Substring((OO_00oOO.ProjectPath + "QQClient\\CaptureFiles\\").Length) + ")=\\\u0002";
			this.O.oooO___OO.(A_0.Name, a_, 1, 1, null);
		}

		// Token: 0x06001570 RID: 5488 RVA: 0x0008D1A0 File Offset: 0x0008B3A0
		private void <<EMPTY_NAME>>(IMBuddy A_0, string A_1)
		{
			FileInfo fileInfo = new FileInfo(A_1);
			string a_ = string.Concat(new string[]
			{
				"\u0002{因网络问题，文件发送失败\"",
				OO_00oOO.FileSys.GetName(A_1),
				"\"(",
				o0000O___0.OO0_.0_.(fileInfo.Length),
				")}\u0002"
			});
			this.O.oooO___OO.(A_0.Name, a_, 2, 1, null);
		}

		// Token: 0x06001571 RID: 5489 RVA: 0x0008D205 File Offset: 0x0008B405
		private void <<EMPTY_NAME>>(AfterSendFileEventArgs A_0)
		{
			O00O0_oo_.OOoo0_00.O0o_O.(O00O0_oo_.O___.O_0OoO., "Client_AfterSendFile", new object[]
			{
				A_0
			}, true, "项目", false);
		}

		// Token: 0x06001572 RID: 5490 RVA: 0x0008D228 File Offset: 0x0008B428
		[o_00__("2992")]
		public string ChangePassWord(string OldPassword, string NewPassword)
		{
			string text = "\v";
			string a_ = string.Concat(new string[]
			{
				".",
				text,
				this.UserName,
				text,
				this.o_o_0_oO0_.0oo.,
				text,
				OldPassword,
				text,
				NewPassword
			});
			return this.O.oooO___OO.(a_, -1);
		}

		// Token: 0x06001573 RID: 5491 RVA: 0x0008D284 File Offset: 0x0008B484
		[o_00__("3044")]
		public int RequestFile(string FileName, int TimeOut = 5, bool ShowProcess = false)
		{
			this.O_0__o00._O0o0.();
			if ((DateTime.Now - this.oooO.O0O.).TotalSeconds > 10.0)
			{
				this.o0.0o_OOo..Clear();
			}
			this.oooO.O0O. = DateTime.Now;
			string key = OO_00oOO.FileSys.GetName(FileName).ToLower();
			if (this.o0.0o_OOo..ContainsKey(key))
			{
				this.o0.0o_OOo..Remove(key);
			}
			if (ShowProcess)
			{
				this.o0.0o_OOo..Add(key, DateTime.Now);
			}
			string text = string.Concat(new string[]
			{
				"%9\v",
				this.UserName,
				"\v",
				this.o_o_0_oO0_.0oo.,
				"\v",
				FileName
			});
			byte[] bytes = Encoding.Unicode.GetBytes(text);
			this.Oo0_o00o.o..Send(bytes, bytes.Length, this.O0o0__0__OO._.);
			DateTime now = DateTime.Now;
			while ((DateTime.Now - now).TotalSeconds < (double)TimeOut)
			{
				if (this.Oo0_o00o.o..Available > 0)
				{
					IPEndPoint ipendPoint = new IPEndPoint(IPAddress.Any, 0);
					byte[] bytes2 = this.Oo0_o00o.o..Receive(ref ipendPoint);
					text = Encoding.Unicode.GetString(bytes2);
					break;
				}
			}
			int result;
			if (Operators.CompareString(text, "None", true) == 0)
			{
				result = 0;
			}
			else if (Operators.CompareString(text, "OK", true) == 0)
			{
				result = 1;
			}
			else
			{
				result = 2;
			}
			return result;
		}

		// Token: 0x06001574 RID: 5492 RVA: 0x0008D3F0 File Offset: 0x0008B5F0
		[o_00__("A4103")]
		public void AddWeChatUser(string id, string Name)
		{
			List<string> list = new List<string>();
			List<string> list2 = new List<string>();
			list.Add(id);
			list2.Add(Name);
			this.AddWeChatUsers(list, list2);
		}

		// Token: 0x06001575 RID: 5493 RVA: 0x0008D420 File Offset: 0x0008B620
		[o_00__("A4104")]
		public void AddWeChatUsers(List<string> IDS, List<string> Names)
		{
			if (IDS.Count == Names.Count)
			{
				int num = IDS.Count - 1;
				for (int i = 0; i <= num; i++)
				{
					if (!this.O0o0__0__OO._..ContainsKey(IDS[i]))
					{
						this.O0o0__0__OO._..Add(IDS[i], Names[i]);
					}
				}
				if (this.Ready)
				{
					this.O_0__o00._O0o0.(IDS, Names);
				}
			}
		}

		// Token: 0x06001576 RID: 5494 RVA: 0x0008D490 File Offset: 0x0008B690
		private void <<EMPTY_NAME>>(List<string> A_0, List<string> A_1)
		{
			int num = A_0.Count - 1;
			for (int i = 0; i <= num; i++)
			{
				if (!this.Buddies.Contains(A_0[i]))
				{
					IMBuddy imbuddy = new IMBuddy(A_0[i], A_1[i]);
					this.Buddies.ooOOo__.OO.(imbuddy);
					imbuddy.O_o000o._. = Conversions.ToInteger(this.oo.O__..Compute("Count([_Identify])", "Name = '" + imbuddy.Name + "'"));
				}
			}
			if (this.OOooO._o0_. != null && this.OOooO._o0_..O__0ooo.o.)
			{
				C1TopicPage c1TopicPage = this.OOooO._o0_..oO0o0o.O_0o.().Pages[0];
				int num2 = A_0.Count - 1;
				for (int j = 0; j <= num2; j++)
				{
					if (this.Buddies.Contains(A_0[j]))
					{
						IMBuddy imbuddy2 = this.Buddies[A_0[j]];
						C1TopicPage c1TopicPage2 = this.OOooO._o0_..oO0o0o.O_0o.().FindPage(imbuddy2.UserGroup);
						if (c1TopicPage2 == null)
						{
							c1TopicPage2 = new C1TopicPage();
							c1TopicPage2.Text = imbuddy2.UserGroup;
							c1TopicPage2.Collapsed = true;
							c1TopicPage2.ImageList = this.OOooO._o0_..o0_O000O0.OO00.();
							this.OOooO._o0_..oO0o0o.O_0o.().Pages.Add(c1TopicPage2);
						}
						C1TopicLink c1TopicLink = new C1TopicLink();
						c1TopicLink.Text = imbuddy2.SimpleName;
						c1TopicLink.Tag = imbuddy2;
						c1TopicLink.ImageIndex = 20;
						c1TopicPage2.Links.Add(c1TopicLink);
						if (imbuddy2.O_o000o._. > 0)
						{
							c1TopicLink = new C1TopicLink();
							if (imbuddy2.O_o000o._. > 0)
							{
								c1TopicLink.Text = imbuddy2.SimpleName + "(" + Conversions.ToString(imbuddy2.O_o000o._.) + ")";
							}
							else
							{
								c1TopicLink.Text = imbuddy2.SimpleName;
							}
							c1TopicLink.Tag = imbuddy2;
							c1TopicLink.ImageIndex = 20;
							c1TopicPage.Links.Add(c1TopicLink);
						}
					}
				}
			}
		}

		// Token: 0x17000496 RID: 1174
		// (get) Token: 0x06001577 RID: 5495 RVA: 0x0008D6A4 File Offset: 0x0008B8A4
		public int UnreadCount
		{
			get
			{
				return Conversions.ToInteger(RuntimeHelpers.GetObjectValue(this.oo.O__..Compute("Count([_Identify])", "Read = 0")));
			}
		}

		// Token: 0x06001578 RID: 5496 RVA: 0x0008D6C8 File Offset: 0x0008B8C8
		private void <<EMPTY_NAME>>(IMBuddy A_0, string A_1, OoO A_2)
		{
			oO0oooOo oO0oooOo = new oO0oooOo(this, A_0, A_1, A_2.O_OO0.0.());
			oO0oooOo.o__.o_O_. = true;
			oO0oooOo.O0o0._00__O0_o.().Text = OO_00oOO.FileSys.GetName(A_1);
			oO0oooOo.o_____.o.().Visible = false;
			oO0oooOo.oO0oOoO.OO.().Enabled = false;
			if (this.oOo_o____o.o. == null)
			{
				this.oOo_o____o.o. = new O\u3002\u3002\u3002(this);
				this.oOo_o____o.o..Owner = OO_00oOO.BaseMainForm;
			}
			this.oOo_o____o.o..ooO.0O.(oO0oooOo);
			this.oOo_o____o.o..Show();
			A_2.O00_00O_.Oo. = oO0oooOo;
		}

		// Token: 0x17000497 RID: 1175
		// (get) Token: 0x06001579 RID: 5497 RVA: 0x0008D75B File Offset: 0x0008B95B
		// (set) Token: 0x0600157A RID: 5498 RVA: 0x0008D763 File Offset: 0x0008B963
		[o_00__("3076")]
		public string MenuItems
		{
			get
			{
				return this.O0oo.o_O.;
			}
			set
			{
				this.O0oo.o_O. = value;
				if (this.OOooO._o0_. != null && this.OOooO._o0_..O__0ooo.o.)
				{
					this.OOooO._o0_..O.ooOo00o.();
				}
			}
		}

		// Token: 0x0600157B RID: 5499 RVA: 0x0008D78C File Offset: 0x0008B98C
		internal void <<EMPTY_NAME>>(Form A_0)
		{
			if (this.OOooO._o0_. != null && this.OOooO._o0_..Visible)
			{
				Point location = this.OOooO._o0_..Location;
				int value = this.OOooO._o0_..oO0o0o.O_0o.().VerticalScroll.Value;
				Dictionary<string, bool> dictionary = new Dictionary<string, bool>();
				object obj = null;
				if (this.OOooO._o0_..o0O_oO_OO0O.o. != null)
				{
					obj = RuntimeHelpers.GetObjectValue(this.OOooO._o0_..o0O_oO_OO0O.o..Tag);
				}
				try
				{
					foreach (object obj2 in this.OOooO._o0_..oO0o0o.O_0o.().Pages)
					{
						C1TopicPage c1TopicPage = (C1TopicPage)obj2;
						dictionary.Add(c1TopicPage.Text, c1TopicPage.Collapsed);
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
				this.OOooO._o0_..Close();
				this.OOooO._o0_. = null;
				this.OpenChatWindow();
				this.OOooO._o0_..Location = location;
				try
				{
					foreach (object obj3 in this.OOooO._o0_..oO0o0o.O_0o.().Pages)
					{
						C1TopicPage c1TopicPage2 = (C1TopicPage)obj3;
						if (dictionary.ContainsKey(c1TopicPage2.Text))
						{
							c1TopicPage2.Collapsed = dictionary[c1TopicPage2.Text];
						}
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
				this.OOooO._o0_..oO0o0o.O_0o.().VerticalScroll.Value = Math.Max(this.OOooO._o0_..oO0o0o.O_0o.().VerticalScroll.Minimum, Math.Min(value, this.OOooO._o0_..oO0o0o.O_0o.().VerticalScroll.Maximum));
				if (obj == null)
				{
					return;
				}
				try
				{
					foreach (object obj4 in this.OOooO._o0_..oO0o0o.O_0o.().Pages)
					{
						C1TopicLink c1TopicLink = ((C1TopicPage)obj4).FindLinkByTag(RuntimeHelpers.GetObjectValue(obj));
						if (c1TopicLink != null)
						{
							this.OOooO._o0_..OOO.000o0O.(c1TopicLink);
							break;
						}
					}
					return;
				}
				finally
				{
					IEnumerator enumerator3;
					if (enumerator3 is IDisposable)
					{
						(enumerator3 as IDisposable).Dispose();
					}
				}
			}
			this.OpenChatWindow();
		}

		// Token: 0x0400087A RID: 2170
		private string <<EMPTY_NAME>>;

		// Token: 0x0400087B RID: 2171
		private string <<EMPTY_NAME>>;

		// Token: 0x0400087C RID: 2172
		private string <<EMPTY_NAME>>;

		// Token: 0x0400087D RID: 2173
		private int <<EMPTY_NAME>>;

		// Token: 0x0400087E RID: 2174
		internal IPEndPoint <<EMPTY_NAME>>;

		// Token: 0x0400087F RID: 2175
		private IPEndPoint <<EMPTY_NAME>>;

		// Token: 0x04000880 RID: 2176
		private bool <<EMPTY_NAME>>;

		// Token: 0x04000881 RID: 2177
		private int <<EMPTY_NAME>>;

		// Token: 0x04000882 RID: 2178
		private int <<EMPTY_NAME>>;

		// Token: 0x04000883 RID: 2179
		private DateTime <<EMPTY_NAME>>;

		// Token: 0x04000884 RID: 2180
		private System.Threading.Timer <<EMPTY_NAME>>;

		// Token: 0x04000885 RID: 2181
		internal UdpClient <<EMPTY_NAME>>;

		// Token: 0x04000886 RID: 2182
		internal UdpClient <<EMPTY_NAME>>;

		// Token: 0x04000887 RID: 2183
		private ReaderWriterLock <<EMPTY_NAME>>;

		// Token: 0x04000888 RID: 2184
		internal bool <<EMPTY_NAME>>;

		// Token: 0x04000889 RID: 2185
		internal Queue<O_oO_> <<EMPTY_NAME>>;

		// Token: 0x0400088A RID: 2186
		private IMBuddyCollections <<EMPTY_NAME>>;

		// Token: 0x0400088B RID: 2187
		private string <<EMPTY_NAME>>;

		// Token: 0x0400088C RID: 2188
		private string <<EMPTY_NAME>>;

		// Token: 0x0400088D RID: 2189
		internal string <<EMPTY_NAME>>;

		// Token: 0x0400088E RID: 2190
		internal string <<EMPTY_NAME>>;

		// Token: 0x0400088F RID: 2191
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool StopHeartbratServer;

		// Token: 0x04000890 RID: 2192
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool StopHeartbratBuddy;

		// Token: 0x04000891 RID: 2193
		private bool <<EMPTY_NAME>>;

		// Token: 0x04000892 RID: 2194
		internal bool <<EMPTY_NAME>>;

		// Token: 0x04000893 RID: 2195
		internal bool <<EMPTY_NAME>>;

		// Token: 0x04000894 RID: 2196
		private int <<EMPTY_NAME>>;

		// Token: 0x04000895 RID: 2197
		private int <<EMPTY_NAME>>;

		// Token: 0x04000896 RID: 2198
		private int <<EMPTY_NAME>>;

		// Token: 0x04000897 RID: 2199
		private int <<EMPTY_NAME>>;

		// Token: 0x04000898 RID: 2200
		internal OleDbConnection <<EMPTY_NAME>>;

		// Token: 0x04000899 RID: 2201
		internal OleDbDataAdapter <<EMPTY_NAME>>;

		// Token: 0x0400089A RID: 2202
		internal DataTable <<EMPTY_NAME>>;

		// Token: 0x0400089B RID: 2203
		internal OleDbDataAdapter <<EMPTY_NAME>>;

		// Token: 0x0400089C RID: 2204
		internal DataTable <<EMPTY_NAME>>;

		// Token: 0x0400089D RID: 2205
		private OleDbCommand <<EMPTY_NAME>>;

		// Token: 0x0400089E RID: 2206
		private bool <<EMPTY_NAME>>;

		// Token: 0x0400089F RID: 2207
		private bool <<EMPTY_NAME>>;

		// Token: 0x040008A0 RID: 2208
		private string <<EMPTY_NAME>>;

		// Token: 0x040008A1 RID: 2209
		internal f4 <<EMPTY_NAME>>;

		// Token: 0x040008A2 RID: 2210
		internal O\u3002\u3002\u3002 <<EMPTY_NAME>>;

		// Token: 0x040008A3 RID: 2211
		internal Dictionary<string, OOO_0> <<EMPTY_NAME>>;

		// Token: 0x040008A4 RID: 2212
		internal Dictionary<string, oOO_O> <<EMPTY_NAME>>;

		// Token: 0x040008A5 RID: 2213
		internal Dictionary<string, OoO> <<EMPTY_NAME>>;

		// Token: 0x040008A6 RID: 2214
		internal Dictionary<string, o000_Oo> <<EMPTY_NAME>>;

		// Token: 0x040008A7 RID: 2215
		internal Dictionary<string, o000_Oo> <<EMPTY_NAME>>;

		// Token: 0x040008A8 RID: 2216
		internal List<object> <<EMPTY_NAME>>;

		// Token: 0x040008A9 RID: 2217
		internal List<int> <<EMPTY_NAME>>;

		// Token: 0x040008AA RID: 2218
		internal int <<EMPTY_NAME>>;

		// Token: 0x040008AB RID: 2219
		internal object <<EMPTY_NAME>>;

		// Token: 0x040008AC RID: 2220
		internal List<int> <<EMPTY_NAME>>;

		// Token: 0x040008AD RID: 2221
		internal Dictionary<int, OOo> <<EMPTY_NAME>>;

		// Token: 0x040008AE RID: 2222
		internal int <<EMPTY_NAME>>;

		// Token: 0x040008AF RID: 2223
		internal DateTime <<EMPTY_NAME>>;

		// Token: 0x040008B0 RID: 2224
		internal bool <<EMPTY_NAME>>;

		// Token: 0x040008B1 RID: 2225
		internal Dictionary<string, DateTime> <<EMPTY_NAME>>;

		// Token: 0x040008B2 RID: 2226
		private bool <<EMPTY_NAME>>;

		// Token: 0x040008B3 RID: 2227
		private Dictionary<string, DateTime> <<EMPTY_NAME>>;

		// Token: 0x040008B4 RID: 2228
		private Dictionary<string, string> <<EMPTY_NAME>>;

		// Token: 0x040008B5 RID: 2229
		private string <<EMPTY_NAME>>;

		// Token: 0x040008B6 RID: 2230
		private DateTime <<EMPTY_NAME>>;

		// Token: 0x020002E1 RID: 737
		// (Invoke) Token: 0x0600273C RID: 10044
		private delegate void OO_O_o00oo_(IMBuddy A_0, string A_1);

		// Token: 0x020002E2 RID: 738
		// (Invoke) Token: 0x06002740 RID: 10048
		private delegate void o0_0OO__O_O_(AfterSendFileEventArgs A_0);

		// Token: 0x020002E3 RID: 739
		// (Invoke) Token: 0x06002744 RID: 10052
		private delegate void O000O0_0o_OOO(IMBuddy A_0, string A_1, OoO A_2);
	}
}
