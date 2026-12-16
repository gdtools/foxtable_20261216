using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x020001CE RID: 462
	internal class o000_Oo
	{
		// Token: 0x0600159E RID: 5534 RVA: 0x0008E9E8 File Offset: 0x0008CBE8
		internal o000_Oo(object A_0, UdpClient A_1, IPEndPoint A_2, string A_3, IMBuddy A_4, string A_5, SendTypeEnum A_6)
		{
			this.o._o00_. = 8;
			this.oOO._o_0. = 8;
			this.O_OOoO.o_O. = 1024;
			this.o.OO_0__o0. = new AutoResetEvent(false);
			this.OOoO.o0O. = new ReaderWriterLock();
			this.OOoO.o0O. = new List<int>();
			this.oOO._o_0. = new List<int>();
			this.OoO.0_o__O_o_o. = new Dictionary<int, DateTime>();
			this.O_.oO0. = -1;
			this.OOoO.o0O. = RuntimeHelpers.GetObjectValue(A_0);
			this.o._o00_. = A_1;
			this.OoO.0_o__O_o_o. = A_2;
			this.OoO.0_o__O_o_o. = A_3;
			this.o.OO_0__o0. = A_6;
			this.OoO.0_o__O_o_o. = new FileStream(A_3, FileMode.Open, FileAccess.Read, FileShare.Read);
			this.oOO._o_0. = this.OoO.0_o__O_o_o..Length;
			this.o.OO_0__o0. = A_4;
			this.O0OO0_.0ooO. = A_5;
			if (A_2.Address.ToString().StartsWith("192.168."))
			{
				this.O_OOoO.o_O. = 10240;
			}
		}

		// Token: 0x0600159F RID: 5535 RVA: 0x0008EAD0 File Offset: 0x0008CCD0
		internal string <<EMPTY_NAME>>()
		{
			return this.o0o_0o00_.o.;
		}

		// Token: 0x060015A0 RID: 5536 RVA: 0x0008EAD8 File Offset: 0x0008CCD8
		internal void <<EMPTY_NAME>>(string A_0)
		{
			this.o0o_0o00_.o. = A_0;
		}

		// Token: 0x060015A1 RID: 5537 RVA: 0x0008EAE1 File Offset: 0x0008CCE1
		internal string <<EMPTY_NAME>>()
		{
			return this.O0OO0_.0ooO.;
		}

		// Token: 0x060015A2 RID: 5538 RVA: 0x0008EAE9 File Offset: 0x0008CCE9
		internal IMBuddy <<EMPTY_NAME>>()
		{
			return this.o.OO_0__o0.;
		}

		// Token: 0x060015A3 RID: 5539 RVA: 0x0008EAF1 File Offset: 0x0008CCF1
		internal SendTypeEnum <<EMPTY_NAME>>()
		{
			return this.o.OO_0__o0.;
		}

		// Token: 0x060015A4 RID: 5540 RVA: 0x0008EAF9 File Offset: 0x0008CCF9
		internal void <<EMPTY_NAME>>(SendTypeEnum A_0)
		{
			this.o.OO_0__o0. = A_0;
		}

		// Token: 0x060015A5 RID: 5541 RVA: 0x0008EB02 File Offset: 0x0008CD02
		internal bool <<EMPTY_NAME>>()
		{
			return this.O0OO0_.0ooO.;
		}

		// Token: 0x060015A6 RID: 5542 RVA: 0x0008EB0A File Offset: 0x0008CD0A
		private void <<EMPTY_NAME>>(bool A_0)
		{
			this.O0OO0_.0ooO. = A_0;
		}

		// Token: 0x060015A7 RID: 5543 RVA: 0x0008EB13 File Offset: 0x0008CD13
		internal bool <<EMPTY_NAME>>()
		{
			return this.o0o_0o00_.o.;
		}

		// Token: 0x060015A8 RID: 5544 RVA: 0x0008EB1B File Offset: 0x0008CD1B
		private void <<EMPTY_NAME>>(bool A_0)
		{
			this.o0o_0o00_.o. = A_0;
		}

		// Token: 0x060015A9 RID: 5545 RVA: 0x0008EB24 File Offset: 0x0008CD24
		internal void <<EMPTY_NAME>>()
		{
			try
			{
				string s = string.Concat(new string[]
				{
					Conversions.ToString(this.oOO._o_0.),
					":",
					Conversions.ToString(this.O_OOoO.o_O.),
					":",
					Conversions.ToString(this.OoO.0_o__O_o_o..Length)
				});
				byte[] bytes = Encoding.Unicode.GetBytes(s);
				this.o._o00_..Send(bytes, bytes.Length, this.OoO.0_o__O_o_o.);
				DateTime now = DateTime.Now;
				UdpClient udpClient = null;
				IMBuddy imbuddy = null;
				if (this.OOoO.o0O. is IMClient && this.o__.o_O_.() != null && !(this.o__.o_O_.() is oOO_O) && !(this.o__.o_O_.() is OOO_0))
				{
					imbuddy = this.o__.o_O_.();
				}
				bool flag;
				while (DateTime.Compare(DateTime.Now, now.AddSeconds(5.0)) < 0)
				{
					if (this.o._o00_..Available > 0)
					{
						IPEndPoint ipendPoint = new IPEndPoint(IPAddress.Any, 0);
						byte[] bytes2 = this.o._o00_..Receive(ref ipendPoint);
						string text = Encoding.Unicode.GetString(bytes2);
						if (Operators.CompareString(ipendPoint.ToString(), this.OoO.0_o__O_o_o..ToString(), true) != 0)
						{
							continue;
						}
						if (text.StartsWith("@") && text.EndsWith("@"))
						{
							text = text.Substring(1, text.Length - 2);
						}
						string[] array = text.Split(new char[]
						{
							':'
						});
						if (array.Length == 2 && int.TryParse(array[0], out this.oOO._o_0.) && int.TryParse(array[1], out this.O_OOoO.o_O.))
						{
							this.oOO._o_0. = Math.Abs(this.oOO._o_0.);
							this.O_OOoO.o_O. = Math.Abs(this.O_OOoO.o_O.);
							this.OOoO.o0O. = new object[(int)Math.Ceiling((double)this.OoO.0_o__O_o_o..Length / (double)this.O_OOoO.o_O.) - 1 + 1];
							this.OoO.0_o__O_o_o. = new int[(int)Math.Ceiling((double)this.OOoO.o0O..Length / (double)this.oOO._o_0.) - 1 + 1];
							this.oOO._o_0. = new int[(int)Math.Ceiling((double)this.OOoO.o0O..Length / (double)this.oOO._o_0.) - 1 + 1];
							flag = true;
							break;
						}
					}
					if (udpClient != null && udpClient.Available > 0)
					{
						IPEndPoint ipendPoint2 = new IPEndPoint(IPAddress.Any, 0);
						byte[] bytes3 = udpClient.Receive(ref ipendPoint2);
						string text2 = Encoding.Unicode.GetString(bytes3);
						if (Operators.CompareString(ipendPoint2.ToString(), this.OoO.0_o__O_o_o..ToString(), true) != 0)
						{
							continue;
						}
						if (Operators.CompareString(text2, "Ping", true) == 0)
						{
							s = string.Concat(new string[]
							{
								Conversions.ToString(this.oOO._o_0.),
								":",
								Conversions.ToString(this.O_OOoO.o_O.),
								":",
								Conversions.ToString(this.OoO.0_o__O_o_o..Length)
							});
							bytes = Encoding.Unicode.GetBytes(s);
							udpClient.Send(bytes, bytes.Length, this.OoO.0_o__O_o_o.);
							continue;
						}
						if (text2.StartsWith("@") && text2.EndsWith("@"))
						{
							text2 = text2.Substring(1, text2.Length - 2);
						}
						string[] array2 = text2.Split(new char[]
						{
							':'
						});
						if (array2.Length == 2 && int.TryParse(array2[0], out this.oOO._o_0.) && int.TryParse(array2[1], out this.O_OOoO.o_O.))
						{
							this.oOO._o_0. = Math.Abs(this.oOO._o_0.);
							this.O_OOoO.o_O. = Math.Abs(this.O_OOoO.o_O.);
							this.OOoO.o0O. = new object[(int)Math.Ceiling((double)this.OoO.0_o__O_o_o..Length / (double)this.O_OOoO.o_O.) - 1 + 1];
							this.OoO.0_o__O_o_o. = new int[(int)Math.Ceiling((double)this.OOoO.o0O..Length / (double)this.oOO._o_0.) - 1 + 1];
							this.oOO._o_0. = new int[(int)Math.Ceiling((double)this.OOoO.o0O..Length / (double)this.oOO._o_0.) - 1 + 1];
							flag = true;
							this.o._o00_. = udpClient;
							break;
						}
					}
					if ((DateTime.Now - now).TotalSeconds > 1.0 && imbuddy != null)
					{
						IMClient imclient = (IMClient)this.OOoO.o0O.;
						if (udpClient == null)
						{
							string text3 = "\v";
							if (this.OOoO.o0O. is IMServer)
							{
								udpClient = o0000O___0.O_00o._O.((IMServer)this.OOoO.o0O.);
							}
							else
							{
								udpClient = new UdpClient(0);
							}
							o0000O___0.ooo__O00.0.(udpClient);
							udpClient.Client.SendBufferSize = 81920;
							udpClient.Client.ReceiveBufferSize = 81920;
							byte[] bytes4 = Encoding.Unicode.GetBytes(string.Concat(new string[]
							{
								"%02",
								text3,
								imclient.UserName,
								text3,
								imclient.o_o_0_oO0_.0oo.,
								text3,
								this.OoO.0_o__O_o_o..ToString(),
								text3,
								this.o0o_.__0_O.()
							}));
							udpClient.Send(bytes4, bytes4.Length, imclient.O0o0__0__OO._.);
							bytes4 = Encoding.Unicode.GetBytes("Ping");
							udpClient.Send(bytes4, bytes4.Length, this.OoO.0_o__O_o_o.);
						}
					}
				}
				if (!flag)
				{
					this.o._o00_..Close();
					this.OoO.0_o__O_o_o..Close();
					this.O.0_0__0_00.(true);
					this.O0Oo000.__. = true;
				}
				else
				{
					this.o._o00_. = DateTime.Now;
					this.o0o_o__.0. = DateTime.Now;
					this.o._o00_..BeginReceive(new AsyncCallback(this.O.0_0__0_00.), null);
					int num = Math.Min(this.o._o00_. - 1, this.OoO.0_o__O_o_o..Length - 1);
					for (int i = 0; i <= num; i++)
					{
						this.oOOooo.0O_O_.(i);
						this.OOoO.o0O..Add(i);
						this.oOO._o_0..Add(i);
					}
					int num2 = this.OOoO.o0O.[this.OOoO.o0O..Count - 1];
					int millisecondsTimeout = 2000;
					now = DateTime.Now;
					try
					{
						foreach (int a_ in this.OOoO.o0O.)
						{
							this.OO.0o0.(a_);
							Thread.Sleep(10);
						}
					}
					finally
					{
						List<int>.Enumerator enumerator;
						((IDisposable)enumerator).Dispose();
					}
					this.OOoO.o0O..Clear();
					int num3;
					if (this.o__.o_O_.() == SendTypeEnum.Capture)
					{
						num3 = 5;
					}
					else
					{
						num3 = 20;
					}
					bool a_3;
					while ((!(this.OOoO.o0O. is IMClient) || !((IMClient)this.OOoO.o0O.).O0o0_0oO._.) && (!(this.OOoO.o0O. is IMServer) || !((IMServer)this.OOoO.o0O.).o0.o0_O.) && !this.OoO.0_o__O_o_o. && !this.oOOooo.0O_O_.())
					{
						bool flag2;
						try
						{
							foreach (int a_2 in this.OOoO.o0O.)
							{
								if (flag2)
								{
									Thread.Sleep(10);
								}
								this.OO.0o0.(a_2);
							}
						}
						finally
						{
							List<int>.Enumerator enumerator2;
							((IDisposable)enumerator2).Dispose();
						}
						flag2 = false;
						bool flag3 = false;
						this.OOoO.o0O..Clear();
						if (this.o.OO_0__o0..WaitOne(millisecondsTimeout))
						{
							flag3 = true;
							millisecondsTimeout = 1000;
						}
						object obj = this.oOO._o_0.;
						int num4;
						lock (obj)
						{
							for (int j = this.oOO._o_0..Count - 1; j >= 0; j += -1)
							{
								if (this.oOO._o_0.[this.oOO._o_0.[j]] > 0)
								{
									this.oOO._o_0..RemoveAt(j);
									flag3 = true;
								}
							}
							if (flag3)
							{
								num4 = 0;
								while (this.oOO._o_0..Count < this.o._o00_. && num2 < this.OoO.0_o__O_o_o..Length - 1)
								{
									num2++;
									this.oOOooo.0O_O_.(num2);
									this.OOoO.o0O..Add(num2);
									this.oOO._o_0..Add(num2);
								}
								if (this.oOO._o_0..Count == 0)
								{
									a_3 = true;
									break;
								}
								for (int k = this.oOO._o_0..Count - 1; k >= 0; k += -1)
								{
									int num5 = this.oOO._o_0.[k];
									if (!this.OOoO.o0O..Contains(num5))
									{
										if (this.O_.oO0. - num5 >= 1)
										{
											bytes = BitConverter.GetBytes(num5);
											this.o._o00_..Send(bytes, bytes.Length, this.OoO.0_o__O_o_o.);
										}
										if (this.O_.oO0. - num5 >= 3 && (DateTime.Now - this.OoO.0_o__O_o_o.[num5]).TotalMilliseconds > this.O0OO0_.0ooO. * (double)(1 + this.OoO.0_o__O_o_o.[num5]) && !this.OOoO.o0O..Contains(num5))
										{
											this.OOoO.o0O..Insert(0, num5);
											int num6;
											num6++;
										}
									}
								}
							}
							else
							{
								num4++;
								if (this.oOO._o_0..Count == 0)
								{
									a_3 = true;
									break;
								}
								if (num4 == 1)
								{
									this.OOoO.o0O..AddRange(this.oOO._o_0.);
								}
								else
								{
									int index = o00O_O.O_o_O0000.O0_o.(0, this.oOO._o_0..Count);
									this.OOoO.o0O..Add(this.oOO._o_0.[index]);
								}
								flag2 = true;
								millisecondsTimeout = 1500;
								try
								{
									foreach (int value in this.oOO._o_0.)
									{
										bytes = BitConverter.GetBytes(value);
										this.o._o00_..Send(bytes, bytes.Length, this.OoO.0_o__O_o_o.);
									}
								}
								finally
								{
									List<int>.Enumerator enumerator3;
									((IDisposable)enumerator3).Dispose();
								}
								int num6;
								num6 += this.OOoO.o0O..Count;
							}
						}
						try
						{
							foreach (int num7 in this.OOoO.o0O.)
							{
								if (this.OoO.0_o__O_o_o.[num7] >= num3)
								{
									this.O0Oo000.__. = true;
									goto IL_A96;
								}
							}
						}
						finally
						{
							List<int>.Enumerator enumerator4;
							((IDisposable)enumerator4).Dispose();
						}
						if (num4 > 20)
						{
							this.O0Oo000.__. = true;
							break;
						}
						if (this.o._o00_. != null && this.o._o00_..FindForm() != null && (DateTime.Now - this.o0o_o__.0.).TotalSeconds >= 0.5 && OO_00oOO.BaseMainForm != null && OO_00oOO.BaseMainForm.IsHandleCreated)
						{
							OO_00oOO.BaseMainForm.Invoke(new o000_Oo.OoOOo0_0_0(this.o.OO_0__o0.));
						}
					}
					IL_A96:
					this.OOoO.o0O..AcquireWriterLock(-1);
					double totalSeconds = (DateTime.Now - now).TotalSeconds;
					this.OoO.0_o__O_o_o. = true;
					this.o._o00_..Close();
					this.OOoO.o0O..ReleaseWriterLock();
					if (!this.oOOooo.0O_O_.())
					{
						this.oOOooo.0O_O_.(a_3);
					}
					this.OoO.0_o__O_o_o..Close();
				}
			}
			catch (Exception a_4)
			{
				O0_0_O__.o0OOo__._o.(a_4, "");
			}
			finally
			{
				this.OoO.0_o__O_o_o. = true;
				this.O.0_0__0_00.(true);
				if (OO_00oOO.BaseMainForm != null && OO_00oOO.BaseMainForm.IsHandleCreated)
				{
					OO_00oOO.BaseMainForm.Invoke(new o000_Oo.OO0O(this.oOOooo.0O_O_.));
				}
			}
		}

		// Token: 0x060015AA RID: 5546 RVA: 0x0008F724 File Offset: 0x0008D924
		private void <<EMPTY_NAME>>()
		{
			if (this.o__.o_O_.() == SendTypeEnum.Capture && !this.oOOooo.0O_O_.() && this.OOoO.o0O. is IMClient && !(this.o__.o_O_.() is OOO_0) && !(this.o__.o_O_.() is oOO_O))
			{
				string a_ = "\u0002/\u0002=(" + this.OoO.0_o__O_o_o..Substring((OO_00oOO.ProjectPath + "QQClient\\CaptureFiles\\").Length) + ")=\\\u0002";
				IMClient imclient = (IMClient)this.OOoO.o0O.;
				((IMClient)this.OOoO.o0O.).O.oooO___OO.(this.o__.o_O_.().Name, a_, 1, 1, null);
			}
		}

		// Token: 0x060015AB RID: 5547 RVA: 0x0008F7CC File Offset: 0x0008D9CC
		private void <<EMPTY_NAME>>()
		{
			TimeSpan timeSpan = DateTime.Now - this.o._o00_.;
			double num = (double)this.o.OO_0__o0. / 1024.0 / timeSpan.TotalSeconds;
			if (num < 1000.0)
			{
				this.o._o00_..o._0Oo0_0__oO_.().Text = Strings.Format(num, "0.0") + "K/S";
			}
			else
			{
				this.o._o00_..o._0Oo0_0__oO_.().Text = Strings.Format(num / 1024.0, "0.00") + "M/S";
			}
			long num2 = this.o.OO_0__o0. / 1024L;
			string str;
			if (num2 < 1000L)
			{
				str = num2.ToString() + "K";
			}
			else
			{
				str = Strings.Format((double)this.o.OO_0__o0. / 1024.0 / 1024.0, "0.00") + "M";
			}
			num2 = this.oOO._o_0. / 1014L;
			string str2;
			if (num2 < 1000L)
			{
				str2 = num2.ToString() + "K";
			}
			else
			{
				str2 = Strings.Format((double)this.oOO._o_0. / 1024.0 / 1024.0, "0.00") + "M";
			}
			this.o._o00_..o000_ooO__.o.().Text = str + "/" + str2;
			this.o._o00_..o._0Oo0_0__oO_.().Value = Math.Min(100, (int)Math.Round((double)this.o.OO_0__o0. / (double)this.oOO._o_0. * 100.0));
			this.o0o_o__.0. = DateTime.Now;
		}

		// Token: 0x060015AC RID: 5548 RVA: 0x0008F994 File Offset: 0x0008DB94
		private void <<EMPTY_NAME>>(int A_0)
		{
			this.OoO.0_o__O_o_o.[A_0] = this.OoO.0_o__O_o_o.[A_0] + 1;
			this.OoO.0_o__O_o_o.[A_0] = DateTime.Now;
			int num = A_0 * this.oOO._o_0.;
			int num2 = Math.Min(num + this.oOO._o_0. - 1, this.OOoO.o0O..Length - 1);
			int num3 = num2;
			for (int i = num; i <= num3; i++)
			{
				byte[] array = (byte[])this.OOoO.o0O.[i];
				if (array != null)
				{
					if (this.OoO.0_o__O_o_o.[A_0] > 1)
					{
						Array.Copy(BitConverter.GetBytes(-BitConverter.ToInt32(array, 0)), 0, array, 0, 4);
					}
					if (this.oOO._o_0.[A_0] > 0)
					{
						break;
					}
					this.o._o00_..Send(array, array.Length, this.OoO.0_o__O_o_o.);
				}
			}
		}

		// Token: 0x060015AD RID: 5549 RVA: 0x0008FA48 File Offset: 0x0008DC48
		private void <<EMPTY_NAME>>(int A_0)
		{
			int num = A_0 * this.oOO._o_0.;
			int num2 = Math.Min(num + this.oOO._o_0. - 1, this.OOoO.o0O..Length - 1);
			byte[] array = new byte[this.O_OOoO.o_O. - 1 + 1];
			int num3 = num2;
			for (int i = num; i <= num3; i++)
			{
				int num4 = this.OoO.0_o__O_o_o..Read(array, 0, this.O_OOoO.o_O.);
				byte[] array2 = new byte[num4 + 3 + 1];
				Array.Copy(BitConverter.GetBytes(i), 0, array2, 0, 4);
				Array.Copy(array, 0, array2, 4, num4);
				this.OOoO.o0O.[i] = array2;
			}
		}

		// Token: 0x060015AE RID: 5550 RVA: 0x0008FADC File Offset: 0x0008DCDC
		private void <<EMPTY_NAME>>(int A_0)
		{
			int num = A_0 * this.oOO._o_0.;
			int num2 = Math.Min(num + this.oOO._o_0. - 1, this.OOoO.o0O..Length - 1);
			int num3 = num2;
			for (int i = num; i <= num3; i++)
			{
				this.OOoO.o0O.[i] = null;
			}
		}

		// Token: 0x060015AF RID: 5551 RVA: 0x0008FB24 File Offset: 0x0008DD24
		private void <<EMPTY_NAME>>(IAsyncResult A_0)
		{
			this.OOoO.o0O..AcquireReaderLock(-1);
			try
			{
				if (!this.OoO.0_o__O_o_o.)
				{
					IPEndPoint ipendPoint = new IPEndPoint(IPAddress.Any, 0);
					byte[] bytes = this.o._o00_..EndReceive(A_0, ref ipendPoint);
					string @string = Encoding.Unicode.GetString(bytes);
					if (Operators.CompareString(this.OoO.0_o__O_o_o..ToString(), ipendPoint.ToString(), true) == 0)
					{
						object obj = this.oOO._o_0.;
						bool flag2;
						lock (obj)
						{
							int num;
							if (int.TryParse(@string, out num))
							{
								if (num == 2147483647 || num == -2147483648)
								{
									this.oOOooo.0O_O_.(true);
									this.o.OO_0__o0..Set();
									return;
								}
								num = Math.Abs(num);
								if (this.oOO._o_0..Contains(num))
								{
									this.oOO._o_0..Remove(num);
									this.o__.o_O_.(num);
								}
								if (num >= 0 && num <= this.oOO._o_0..Length - 1)
								{
									if (this.oOO._o_0.[num] == 0)
									{
										this.o.OO_0__o0. += (long)(this.oOO._o_0. * this.O_OOoO.o_O.);
										this.O_.oO0. = Math.Max(this.O_.oO0., num);
										flag2 = true;
										if (this.OoO.0_o__O_o_o.[num] == 1)
										{
											this.o._o00_. += (DateTime.Now - this.OoO.0_o__O_o_o.[num]).TotalMilliseconds;
											this.O0Oo000.__.++;
											this.O0OO0_.0ooO. = this.o._o00_. / (double)this.O0Oo000.__.;
										}
									}
									this.oOO._o_0.[num] = this.oOO._o_0.[num] + 1;
								}
							}
							while (this.o._o00_..Available > 0)
							{
								ipendPoint = new IPEndPoint(IPAddress.Any, 0);
								bytes = this.o._o00_..Receive(ref ipendPoint);
								@string = Encoding.Unicode.GetString(bytes);
								if (Operators.CompareString(this.OoO.0_o__O_o_o..ToString(), ipendPoint.ToString(), true) == 0 && int.TryParse(@string, out num))
								{
									if (num == 2147483647 || num == -2147483648)
									{
										this.oOOooo.0O_O_.(true);
										this.o.OO_0__o0..Set();
										return;
									}
									num = Math.Abs(num);
									if (this.oOO._o_0..Contains(num))
									{
										this.oOO._o_0..Remove(num);
										this.o__.o_O_.(num);
									}
									if (num >= 0 && num <= this.oOO._o_0..Length - 1)
									{
										if (this.oOO._o_0.[num] == 0)
										{
											this.o.OO_0__o0. += (long)(this.oOO._o_0. * this.O_OOoO.o_O.);
											this.O_.oO0. = Math.Max(this.O_.oO0., num);
											flag2 = true;
											if (this.OoO.0_o__O_o_o.[num] == 1)
											{
												this.o._o00_. += (DateTime.Now - this.OoO.0_o__O_o_o.[num]).TotalMilliseconds;
												this.O0Oo000.__.++;
												this.O0OO0_.0ooO. = this.o._o00_. / (double)this.O0Oo000.__.;
											}
										}
										this.oOO._o_0.[num] = this.oOO._o_0.[num] + 1;
									}
								}
							}
						}
						if (flag2)
						{
							this.o.OO_0__o0..Set();
						}
						if (!this.OoO.0_o__O_o_o.)
						{
							this.o._o00_..BeginReceive(new AsyncCallback(this.O.0_0__0_00.), null);
						}
					}
				}
			}
			catch (Exception a_)
			{
				O0_0_O__.o0OOo__._o.(a_, "");
			}
			finally
			{
				this.OOoO.o0O..ReleaseReaderLock();
			}
		}

		// Token: 0x040008D2 RID: 2258
		private object <<EMPTY_NAME>>;

		// Token: 0x040008D3 RID: 2259
		private UdpClient <<EMPTY_NAME>>;

		// Token: 0x040008D4 RID: 2260
		private IPEndPoint <<EMPTY_NAME>>;

		// Token: 0x040008D5 RID: 2261
		internal string <<EMPTY_NAME>>;

		// Token: 0x040008D6 RID: 2262
		private FileStream <<EMPTY_NAME>>;

		// Token: 0x040008D7 RID: 2263
		private int <<EMPTY_NAME>>;

		// Token: 0x040008D8 RID: 2264
		private int <<EMPTY_NAME>>;

		// Token: 0x040008D9 RID: 2265
		private int <<EMPTY_NAME>>;

		// Token: 0x040008DA RID: 2266
		private object[] <<EMPTY_NAME>>;

		// Token: 0x040008DB RID: 2267
		private int[] <<EMPTY_NAME>>;

		// Token: 0x040008DC RID: 2268
		private int[] <<EMPTY_NAME>>;

		// Token: 0x040008DD RID: 2269
		private AutoResetEvent <<EMPTY_NAME>>;

		// Token: 0x040008DE RID: 2270
		internal bool <<EMPTY_NAME>>;

		// Token: 0x040008DF RID: 2271
		private ReaderWriterLock <<EMPTY_NAME>>;

		// Token: 0x040008E0 RID: 2272
		private List<int> <<EMPTY_NAME>>;

		// Token: 0x040008E1 RID: 2273
		private List<int> <<EMPTY_NAME>>;

		// Token: 0x040008E2 RID: 2274
		private Dictionary<int, DateTime> <<EMPTY_NAME>>;

		// Token: 0x040008E3 RID: 2275
		private double <<EMPTY_NAME>>;

		// Token: 0x040008E4 RID: 2276
		private int <<EMPTY_NAME>>;

		// Token: 0x040008E5 RID: 2277
		private double <<EMPTY_NAME>>;

		// Token: 0x040008E6 RID: 2278
		private int <<EMPTY_NAME>>;

		// Token: 0x040008E7 RID: 2279
		private IMBuddy <<EMPTY_NAME>>;

		// Token: 0x040008E8 RID: 2280
		private string <<EMPTY_NAME>>;

		// Token: 0x040008E9 RID: 2281
		private SendTypeEnum <<EMPTY_NAME>>;

		// Token: 0x040008EA RID: 2282
		private bool <<EMPTY_NAME>>;

		// Token: 0x040008EB RID: 2283
		private bool <<EMPTY_NAME>>;

		// Token: 0x040008EC RID: 2284
		internal bool <<EMPTY_NAME>>;

		// Token: 0x040008ED RID: 2285
		private string <<EMPTY_NAME>>;

		// Token: 0x040008EE RID: 2286
		internal O_o <<EMPTY_NAME>>;

		// Token: 0x040008EF RID: 2287
		private long <<EMPTY_NAME>>;

		// Token: 0x040008F0 RID: 2288
		internal long <<EMPTY_NAME>>;

		// Token: 0x040008F1 RID: 2289
		private DateTime <<EMPTY_NAME>>;

		// Token: 0x040008F2 RID: 2290
		private DateTime <<EMPTY_NAME>>;

		// Token: 0x040008F3 RID: 2291
		internal string <<EMPTY_NAME>>;

		// Token: 0x020001CF RID: 463
		// (Invoke) Token: 0x060015B3 RID: 5555
		public delegate void OO0O();

		// Token: 0x020001D0 RID: 464
		// (Invoke) Token: 0x060015B7 RID: 5559
		public delegate void OoOOo0_0_0();
	}
}
