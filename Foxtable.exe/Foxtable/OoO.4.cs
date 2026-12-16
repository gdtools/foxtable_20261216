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
	// Token: 0x020001D9 RID: 473
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class OoO
	{
		// Token: 0x060016DB RID: 5851 RVA: 0x000A5F94 File Offset: 0x000A4194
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

		// Token: 0x060016DC RID: 5852 RVA: 0x000A60D8 File Offset: 0x000A42D8
		internal string <<EMPTY_NAME>>()
		{
			return this.o.oOo0.;
		}

		// Token: 0x060016DD RID: 5853 RVA: 0x000A60E0 File Offset: 0x000A42E0
		internal string <<EMPTY_NAME>>()
		{
			return this.OoOo.O.;
		}

		// Token: 0x060016DE RID: 5854 RVA: 0x000A60E8 File Offset: 0x000A42E8
		internal SendTypeEnum <<EMPTY_NAME>>()
		{
			return this.OO_._0o_Oo0.;
		}

		// Token: 0x060016DF RID: 5855 RVA: 0x000A60F0 File Offset: 0x000A42F0
		internal void <<EMPTY_NAME>>(SendTypeEnum A_0)
		{
			this.OO_._0o_Oo0. = A_0;
		}

		// Token: 0x060016E0 RID: 5856 RVA: 0x000A60F9 File Offset: 0x000A42F9
		internal bool <<EMPTY_NAME>>()
		{
			return this.OO_._0o_Oo0.;
		}

		// Token: 0x060016E1 RID: 5857 RVA: 0x000A6101 File Offset: 0x000A4301
		private void <<EMPTY_NAME>>(bool A_0)
		{
			this.OO_._0o_Oo0. = A_0;
		}

		// Token: 0x060016E2 RID: 5858 RVA: 0x000A610A File Offset: 0x000A430A
		internal bool <<EMPTY_NAME>>()
		{
			return this.O0_.Oo0OOO.;
		}

		// Token: 0x060016E3 RID: 5859 RVA: 0x000A6112 File Offset: 0x000A4312
		private void <<EMPTY_NAME>>(bool A_0)
		{
			this.O0_.Oo0OOO. = true;
		}

		// Token: 0x060016E4 RID: 5860 RVA: 0x000A611B File Offset: 0x000A431B
		internal DataRow <<EMPTY_NAME>>()
		{
			return this.o0__ooOOo__O.o.;
		}

		// Token: 0x060016E5 RID: 5861 RVA: 0x000A6123 File Offset: 0x000A4323
		internal void <<EMPTY_NAME>>(DataRow A_0)
		{
			this.o0__ooOOo__O.o. = A_0;
		}

		// Token: 0x060016E6 RID: 5862 RVA: 0x000A612C File Offset: 0x000A432C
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

		// Token: 0x060016E7 RID: 5863 RVA: 0x000A6B44 File Offset: 0x000A4D44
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

		// Token: 0x060016E8 RID: 5864 RVA: 0x000A6C48 File Offset: 0x000A4E48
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

		// Token: 0x04000947 RID: 2375
		private object <<EMPTY_NAME>>;

		// Token: 0x04000948 RID: 2376
		private UdpClient <<EMPTY_NAME>>;

		// Token: 0x04000949 RID: 2377
		private IPEndPoint <<EMPTY_NAME>>;

		// Token: 0x0400094A RID: 2378
		internal string <<EMPTY_NAME>>;

		// Token: 0x0400094B RID: 2379
		private FileStream <<EMPTY_NAME>>;

		// Token: 0x0400094C RID: 2380
		private int <<EMPTY_NAME>>;

		// Token: 0x0400094D RID: 2381
		private int <<EMPTY_NAME>>;

		// Token: 0x0400094E RID: 2382
		private object[] <<EMPTY_NAME>>;

		// Token: 0x0400094F RID: 2383
		private int[] <<EMPTY_NAME>>;

		// Token: 0x04000950 RID: 2384
		private int <<EMPTY_NAME>>;

		// Token: 0x04000951 RID: 2385
		private string <<EMPTY_NAME>>;

		// Token: 0x04000952 RID: 2386
		private string <<EMPTY_NAME>>;

		// Token: 0x04000953 RID: 2387
		private SendTypeEnum <<EMPTY_NAME>>;

		// Token: 0x04000954 RID: 2388
		private bool <<EMPTY_NAME>>;

		// Token: 0x04000955 RID: 2389
		private bool <<EMPTY_NAME>>;

		// Token: 0x04000956 RID: 2390
		private string <<EMPTY_NAME>>;

		// Token: 0x04000957 RID: 2391
		private DataRow <<EMPTY_NAME>>;

		// Token: 0x04000958 RID: 2392
		internal oO0oooOo <<EMPTY_NAME>>;

		// Token: 0x04000959 RID: 2393
		private long <<EMPTY_NAME>>;

		// Token: 0x0400095A RID: 2394
		internal long <<EMPTY_NAME>>;

		// Token: 0x0400095B RID: 2395
		private DateTime <<EMPTY_NAME>>;

		// Token: 0x0400095C RID: 2396
		private DateTime <<EMPTY_NAME>>;

		// Token: 0x0400095D RID: 2397
		internal bool <<EMPTY_NAME>>;

		// Token: 0x0400095E RID: 2398
		internal bool <<EMPTY_NAME>>;

		// Token: 0x020001DA RID: 474
		// (Invoke) Token: 0x060016EC RID: 5868
		public delegate void o__0o0();
	}
}
