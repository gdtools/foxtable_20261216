using System;
using System.Collections;
using System.ComponentModel;
using System.Data;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading;
using System.Windows.Forms;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x020001CC RID: 460
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class OoO
	{
		// Token: 0x0600158C RID: 5516 RVA: 0x0008DB6C File Offset: 0x0008BD6C
		internal OoO(object A_0, UdpClient A_1, IPEndPoint A_2, string A_3, string A_4, string A_5, SendTypeEnum A_6)
		{
			this.OO_._0o_Oo0. = 8;
			this.o.O0oOo00o. = 1024;
			this.O00_00O_.Oo. = RuntimeHelpers.GetObjectValue(A_0);
			this.o_O.OOOoO. = A_1;
			this.OO_._0o_Oo0. = A_2;
			this.OO_._0o_Oo0. = A_3;
			this.OO_._0o_Oo0. = A_6;
			this.O.oo_o0. = Path.GetTempFileName();
			this.OO_._0o_Oo0. = new FileStream(this.O.oo_o0., FileMode.Create);
			this.OoOo.O. = A_4;
			this.o.oOo0. = A_5;
			if (A_2.Address.ToString().StartsWith("192.168."))
			{
				this.o.O0oOo00o. = 10240;
			}
			if (A_0 is IMClient)
			{
				IMClient imclient = (IMClient)this.O00_00O_.Oo.;
				if (imclient.oOo_o____o.o. != null && !imclient.oOo_o____o.o..IsDisposed)
				{
					try
					{
						foreach (object obj in imclient.oOo_o____o.o..Controls)
						{
							Control control = (Control)obj;
							if (control is oO0oooOo && Operators.CompareString(((oO0oooOo)control).o0o_.__0_O., A_5, true) == 0)
							{
								this.O00_00O_.Oo. = (oO0oooOo)control;
								break;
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
		}

		// Token: 0x0600158D RID: 5517 RVA: 0x0008DCB0 File Offset: 0x0008BEB0
		internal string <<EMPTY_NAME>>()
		{
			return this.o.oOo0.;
		}

		// Token: 0x0600158E RID: 5518 RVA: 0x0008DCB8 File Offset: 0x0008BEB8
		internal string <<EMPTY_NAME>>()
		{
			return this.OoOo.O.;
		}

		// Token: 0x0600158F RID: 5519 RVA: 0x0008DCC0 File Offset: 0x0008BEC0
		internal SendTypeEnum <<EMPTY_NAME>>()
		{
			return this.OO_._0o_Oo0.;
		}

		// Token: 0x06001590 RID: 5520 RVA: 0x0008DCC8 File Offset: 0x0008BEC8
		internal void <<EMPTY_NAME>>(SendTypeEnum A_0)
		{
			this.OO_._0o_Oo0. = A_0;
		}

		// Token: 0x06001591 RID: 5521 RVA: 0x0008DCD1 File Offset: 0x0008BED1
		internal bool <<EMPTY_NAME>>()
		{
			return this.OO_._0o_Oo0.;
		}

		// Token: 0x06001592 RID: 5522 RVA: 0x0008DCD9 File Offset: 0x0008BED9
		private void <<EMPTY_NAME>>(bool A_0)
		{
			this.OO_._0o_Oo0. = A_0;
		}

		// Token: 0x06001593 RID: 5523 RVA: 0x0008DCE2 File Offset: 0x0008BEE2
		internal bool <<EMPTY_NAME>>()
		{
			return this.O0_.Oo0OOO.;
		}

		// Token: 0x06001594 RID: 5524 RVA: 0x0008DCEA File Offset: 0x0008BEEA
		private void <<EMPTY_NAME>>(bool A_0)
		{
			this.O0_.Oo0OOO. = true;
		}

		// Token: 0x06001595 RID: 5525 RVA: 0x0008DCF3 File Offset: 0x0008BEF3
		internal DataRow <<EMPTY_NAME>>()
		{
			return this.o0__ooOOo__O.o.;
		}

		// Token: 0x06001596 RID: 5526 RVA: 0x0008DCFB File Offset: 0x0008BEFB
		internal void <<EMPTY_NAME>>(DataRow A_0)
		{
			this.o0__ooOOo__O.o. = A_0;
		}

		// Token: 0x06001597 RID: 5527 RVA: 0x0008DD04 File Offset: 0x0008BF04
		internal void <<EMPTY_NAME>>()
		{
			try
			{
				DateTime now = DateTime.Now;
				IPEndPoint ipendPoint = null;
				IMClient imclient = null;
				if (this.O00_00O_.Oo. is IMClient)
				{
					imclient = (IMClient)this.O00_00O_.Oo.;
				}
				bool flag;
				while (DateTime.Compare(DateTime.Now, now.AddSeconds(5.0)) < 0 && !this.O.oo_o0.)
				{
					if (this.o_O.OOOoO..Available > 0)
					{
						now = DateTime.Now;
						IPEndPoint ipendPoint2 = new IPEndPoint(IPAddress.Any, 0);
						byte[] array = this.o_O.OOOoO..Receive(ref ipendPoint2);
						string @string = Encoding.Unicode.GetString(array);
						if (imclient != null && Operators.CompareString(imclient.O0o0__0__OO._..ToString(), ipendPoint2.ToString(), true) == 0 && @string.StartsWith("%02\v") && ipendPoint == null)
						{
							string[] array2 = @string.Split(new char[]
							{
								'\v'
							});
							if (array2.Length == 3 && Operators.CompareString(array2[1], this.O_OO0.0.(), true) == 0)
							{
								string ipString = array2[2].Substring(0, array2[2].IndexOf(":"));
								string value = array2[2].Substring(array2[2].IndexOf(":") + 1);
								ipendPoint = new IPEndPoint(IPAddress.Parse(ipString), Conversions.ToInteger(value));
								array = Encoding.Unicode.GetBytes("Ping");
								this.o_O.OOOoO..Send(array, array.Length, ipendPoint);
								continue;
							}
						}
						if (Operators.CompareString(this.OO_._0o_Oo0..ToString(), ipendPoint2.ToString(), true) == 0 || (ipendPoint != null && Operators.CompareString(ipendPoint.ToString(), ipendPoint2.ToString(), true) == 0))
						{
							string[] array3 = @string.Split(new char[]
							{
								':'
							});
							if (array3.Length == 3 && Versioned.IsNumeric(array3[0]) && Versioned.IsNumeric(array3[1]))
							{
								int val = Conversions.ToInteger(array3[0]);
								int val2 = Conversions.ToInteger(array3[1]);
								long num = Conversions.ToLong(array3[2]);
								this.OoOo.O. = num;
								this.OO_._0o_Oo0. = Math.Min(this.OO_._0o_Oo0., val);
								this.o.O0oOo00o. = Math.Min(this.o.O0oOo00o., val2);
								this.O00_00O_.Oo. = new object[(int)Math.Ceiling((double)num / (double)this.o.O0oOo00o.) - 1 + 1];
								this.OO_._0o_Oo0. = new int[(int)Math.Ceiling((double)this.O00_00O_.Oo..Length / (double)this.OO_._0o_Oo0.) - 1 + 1];
								this.OO_._0o_Oo0..SetLength(num);
								this.OO_._0o_Oo0. = ipendPoint2;
								flag = true;
								break;
							}
						}
					}
				}
				if (!flag || this.OO_._0o_Oo0..Length == 0)
				{
					this.OO_._0o_Oo0..Close();
					this.o_O.OOOoO..Close();
					if (OO_00oOO.FileSys.FileExists(this.O.oo_o0.))
					{
						OO_00oOO.FileSys.DeleteFile(this.O.oo_o0.);
					}
					if (!flag)
					{
						this.o.OO0O00o. = true;
					}
					this.o0__ooOOo__O.o.(true);
				}
				else
				{
					byte[] bytes = Encoding.Unicode.GetBytes(Conversions.ToString(this.OO_._0o_Oo0.) + ":" + Conversions.ToString(this.o.O0oOo00o.));
					this.o_O.OOOoO..Send(bytes, bytes.Length, this.OO_._0o_Oo0.);
					Encoding.Unicode.GetBytes(string.Concat(new string[]
					{
						"@",
						Conversions.ToString(this.OO_._0o_Oo0.),
						":",
						Conversions.ToString(this.o.O0oOo00o.),
						"@"
					}));
					this.o_O.OOOoO..Send(bytes, bytes.Length, this.OO_._0o_Oo0.);
					this.O00_00O_.Oo. = DateTime.Now;
					this.o.O0oOo00o. = DateTime.Now;
					now = DateTime.Now;
					int[] array4 = new int[this.OO_._0o_Oo0..Length - 1 + 1];
					int num2;
					if (this.oooo0__.o.() == SendTypeEnum.Capture)
					{
						num2 = 5;
					}
					else
					{
						num2 = 20;
					}
					bool flag2;
					while (DateTime.Compare(DateTime.Now, now.AddSeconds((double)num2)) < 0 && (!(this.O00_00O_.Oo. is IMClient) || !((IMClient)this.O00_00O_.Oo.).O0o0_0oO._.) && (!(this.O00_00O_.Oo. is IMServer) || !((IMServer)this.O00_00O_.Oo.).o0.o0_O.) && !this.O.oo_o0.)
					{
						if (this.o_O.OOOoO..Available > 0)
						{
							now = DateTime.Now;
							IPEndPoint ipendPoint3 = new IPEndPoint(IPAddress.Any, 0);
							byte[] array5 = this.o_O.OOOoO..Receive(ref ipendPoint3);
							if (Operators.CompareString(ipendPoint3.ToString(), this.OO_._0o_Oo0..ToString(), true) == 0)
							{
								if (array5.Length == 4)
								{
									int num3 = BitConverter.ToInt32(array5, 0);
									if (this.OO_._0o_Oo0.[num3] == -1)
									{
										array4[num3]++;
										bytes = Encoding.Unicode.GetBytes(num3.ToString());
										this.o_O.OOOoO..Send(bytes, bytes.Length, this.OO_._0o_Oo0.);
										bytes = Encoding.Unicode.GetBytes((-num3).ToString());
										this.o_O.OOOoO..Send(bytes, bytes.Length, this.OO_._0o_Oo0.);
									}
								}
								else if (array5.Length > 4)
								{
									int num4 = Math.Abs(BitConverter.ToInt32(array5, 0));
									if (num4 >= 0 && num4 <= this.O00_00O_.Oo..Length - 1)
									{
										int num5 = num4 / this.OO_._0o_Oo0.;
										if (this.OO_._0o_Oo0.[num5] == -1)
										{
											if (num4 == num5 * this.OO_._0o_Oo0.)
											{
												bytes = Encoding.Unicode.GetBytes(num5.ToString());
												this.o_O.OOOoO..Send(bytes, bytes.Length, this.OO_._0o_Oo0.);
												bytes = Encoding.Unicode.GetBytes((-num5).ToString());
												this.o_O.OOOoO..Send(bytes, bytes.Length, this.OO_._0o_Oo0.);
											}
										}
										else if (this.OO_._0o_Oo0.[num5] != -1 && this.O00_00O_.Oo.[num4] == null)
										{
											this.O00_00O_.Oo.[num4] = array5;
											this.OO_._0o_Oo0.[num5] = this.OO_._0o_Oo0.[num5] + 1;
											if (this.OO_._0o_Oo0.[num5] == this.OO_._0o_Oo0. || (num5 == this.OO_._0o_Oo0..Length - 1 && this.OO_._0o_Oo0.[num5] == this.O00_00O_.Oo..Length % this.OO_._0o_Oo0.))
											{
												this.OO_._0o_Oo0.[num5] = -1;
												this.o0__ooOOo__O.o.(num5);
												this.O.oo_o0.++;
												bytes = Encoding.Unicode.GetBytes(num5.ToString());
												this.o_O.OOOoO..Send(bytes, bytes.Length, this.OO_._0o_Oo0.);
												bytes = Encoding.Unicode.GetBytes((-num5).ToString());
												this.o_O.OOOoO..Send(bytes, bytes.Length, this.OO_._0o_Oo0.);
											}
										}
										if (this.O.oo_o0. == this.OO_._0o_Oo0..Length)
										{
											bytes = Encoding.Unicode.GetBytes(int.MaxValue.ToString());
											this.o_O.OOOoO..Send(bytes, bytes.Length, this.OO_._0o_Oo0.);
											Thread.Sleep(10);
											bytes = Encoding.Unicode.GetBytes(int.MinValue.ToString());
											this.o_O.OOOoO..Send(bytes, bytes.Length, this.OO_._0o_Oo0.);
											flag2 = true;
											break;
										}
									}
								}
							}
						}
					}
					this.o_O.OOOoO..Close();
					this.OO_._0o_Oo0..Close();
					if (this.O00_00O_.Oo. is IMClient && !this.O.oo_o0. && !flag2)
					{
						this.o.OO0O00o. = true;
					}
					object o0o0__0__OO._. = OO_00oOO.IMClients.O0o0__0__OO._.;
					ObjectFlowControl.CheckForSyncLockOnValueType(o0o0__0__OO._.);
					lock (o0o0__0__OO._.)
					{
						if (flag2)
						{
							if (Operators.CompareString(OO_00oOO.FileSys.GetParentPath(this.OO_._0o_Oo0.), "", true) == 0)
							{
								string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(this.OO_._0o_Oo0.);
								string extension = Path.GetExtension(this.OO_._0o_Oo0.);
								string text = OO_00oOO.ProjectPath + "QQClient\\ReceivedFiles\\" + Strings.Format(DateTime.Today, "yyyyMM") + "\\";
								if (!OO_00oOO.FileSys.DirectoryExists(text))
								{
									OO_00oOO.FileSys.CreateDirectory(text);
								}
								if (!OO_00oOO.FileSys.FileExists(text + fileNameWithoutExtension + extension))
								{
									this.OO_._0o_Oo0. = text + fileNameWithoutExtension + extension;
								}
								else
								{
									int num6 = 1;
									while (OO_00oOO.FileSys.FileExists(string.Concat(new string[]
									{
										text,
										fileNameWithoutExtension,
										"(",
										Conversions.ToString(num6),
										")",
										extension
									})))
									{
										num6++;
									}
									this.OO_._0o_Oo0. = string.Concat(new string[]
									{
										text,
										fileNameWithoutExtension,
										"(",
										Conversions.ToString(num6),
										")",
										extension
									});
								}
							}
							File.Move(this.O.oo_o0., this.OO_._0o_Oo0.);
							this.O0_.Oo0OOO.(true);
						}
						else if (OO_00oOO.FileSys.FileExists(this.O.oo_o0.))
						{
							OO_00oOO.FileSys.DeleteFile(this.O.oo_o0.);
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
				this.o0__ooOOo__O.o.(true);
				if (this.oooo0__.o.() != null && this.oooo0__.o.() == SendTypeEnum.Capture)
				{
					IMClient imclient2 = (IMClient)this.O00_00O_.Oo.;
					object oOo_o____o.o. = imclient2.oOo_o____o.o.;
					ObjectFlowControl.CheckForSyncLockOnValueType(oOo_o____o.o.);
					lock (oOo_o____o.o.)
					{
						imclient2.O__.0OO____.--;
					}
				}
			}
		}

		// Token: 0x06001598 RID: 5528 RVA: 0x0008E71C File Offset: 0x0008C91C
		private void <<EMPTY_NAME>>(int A_0)
		{
			long offset = (long)A_0 * (long)this.OO_._0o_Oo0. * (long)this.o.O0oOo00o.;
			int num = A_0 * this.OO_._0o_Oo0.;
			int num2 = Math.Min(num + this.OO_._0o_Oo0. - 1, this.O00_00O_.Oo..Length - 1);
			this.OO_._0o_Oo0..Seek(offset, SeekOrigin.Begin);
			int num3 = num2;
			for (int i = num; i <= num3; i++)
			{
				byte[] array = (byte[])this.O00_00O_.Oo.[i];
				this.OO_._0o_Oo0..Write(array, 4, array.Length - 4);
				this.OO_._0o_Oo0. = this.OO_._0o_Oo0. + (long)array.Length - 4L;
				this.O00_00O_.Oo.[i] = null;
			}
			if (this.O00_00O_.Oo. != null && this.O00_00O_.Oo..FindForm() != null && (DateTime.Now - this.o.O0oOo00o.).TotalSeconds >= 0.5 && OO_00oOO.BaseMainForm != null && OO_00oOO.BaseMainForm.IsHandleCreated)
			{
				OO_00oOO.BaseMainForm.Invoke(new OoO.o__0o0(this.o0__ooOOo__O.o.));
			}
		}

		// Token: 0x06001599 RID: 5529 RVA: 0x0008E820 File Offset: 0x0008CA20
		private void <<EMPTY_NAME>>()
		{
			TimeSpan timeSpan = DateTime.Now - this.O00_00O_.Oo.;
			double num = (double)this.OO_._0o_Oo0. / 1024.0 / timeSpan.TotalSeconds;
			if (num < 1000.0)
			{
				this.O00_00O_.Oo..o_O.OOOoO.().Text = Strings.Format(num, "0.0") + "K/S";
			}
			else
			{
				num /= 1024.0;
				this.O00_00O_.Oo..o_O.OOOoO.().Text = Strings.Format(num, "0.00") + "M/S";
			}
			long num2 = this.OO_._0o_Oo0. / 1024L;
			string str;
			if (num2 < 1000L)
			{
				str = num2.ToString() + "K";
			}
			else
			{
				str = Strings.Format((double)this.OO_._0o_Oo0. / 1024.0 / 1024.0, "0.00") + "M";
			}
			num2 = this.OoOo.O. / 1014L;
			string str2;
			if (num2 < 1000L)
			{
				str2 = num2.ToString() + "K";
			}
			else
			{
				str2 = Strings.Format((double)this.OoOo.O. / 1024.0 / 1024.0, "0.00") + "M";
			}
			this.O00_00O_.Oo..oO.oo00_o0_o_.().Text = str + "/" + str2;
			this.O00_00O_.Oo..o_O.OOOoO.().Value = Math.Min(100, (int)Math.Round((double)this.OO_._0o_Oo0. / (double)this.OoOo.O. * 100.0));
			this.o.O0oOo00o. = DateTime.Now;
		}

		// Token: 0x040008BA RID: 2234
		private object <<EMPTY_NAME>>;

		// Token: 0x040008BB RID: 2235
		private UdpClient <<EMPTY_NAME>>;

		// Token: 0x040008BC RID: 2236
		private IPEndPoint <<EMPTY_NAME>>;

		// Token: 0x040008BD RID: 2237
		internal string <<EMPTY_NAME>>;

		// Token: 0x040008BE RID: 2238
		private FileStream <<EMPTY_NAME>>;

		// Token: 0x040008BF RID: 2239
		private int <<EMPTY_NAME>>;

		// Token: 0x040008C0 RID: 2240
		private int <<EMPTY_NAME>>;

		// Token: 0x040008C1 RID: 2241
		private object[] <<EMPTY_NAME>>;

		// Token: 0x040008C2 RID: 2242
		private int[] <<EMPTY_NAME>>;

		// Token: 0x040008C3 RID: 2243
		private int <<EMPTY_NAME>>;

		// Token: 0x040008C4 RID: 2244
		private string <<EMPTY_NAME>>;

		// Token: 0x040008C5 RID: 2245
		private string <<EMPTY_NAME>>;

		// Token: 0x040008C6 RID: 2246
		private SendTypeEnum <<EMPTY_NAME>>;

		// Token: 0x040008C7 RID: 2247
		private bool <<EMPTY_NAME>>;

		// Token: 0x040008C8 RID: 2248
		private bool <<EMPTY_NAME>>;

		// Token: 0x040008C9 RID: 2249
		private string <<EMPTY_NAME>>;

		// Token: 0x040008CA RID: 2250
		private DataRow <<EMPTY_NAME>>;

		// Token: 0x040008CB RID: 2251
		internal oO0oooOo <<EMPTY_NAME>>;

		// Token: 0x040008CC RID: 2252
		private long <<EMPTY_NAME>>;

		// Token: 0x040008CD RID: 2253
		internal long <<EMPTY_NAME>>;

		// Token: 0x040008CE RID: 2254
		private DateTime <<EMPTY_NAME>>;

		// Token: 0x040008CF RID: 2255
		private DateTime <<EMPTY_NAME>>;

		// Token: 0x040008D0 RID: 2256
		internal bool <<EMPTY_NAME>>;

		// Token: 0x040008D1 RID: 2257
		internal bool <<EMPTY_NAME>>;

		// Token: 0x020001CD RID: 461
		// (Invoke) Token: 0x0600159D RID: 5533
		public delegate void o__0o0();
	}
}
