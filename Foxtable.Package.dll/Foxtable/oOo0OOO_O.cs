using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x020001C2 RID: 450
	internal class oOo0OOO_O
	{
		// Token: 0x060014F3 RID: 5363 RVA: 0x000820C4 File Offset: 0x000802C4
		public oOo0OOO_O(IMServer A_0, IPEndPoint A_1, string A_2)
		{
			this.o.0O_oO000. = 8;
			this.oOo0O._0o. = 8;
			this.OoO00.o0. = 500;
			this.oo0__o.oo0O00O. = new AutoResetEvent(false);
			this.O.O0o0_oOOoOOO. = new ReaderWriterLock();
			this.o.0O_oO000. = new List<int>();
			this.oOo0O._0o. = new List<int>();
			this.O__.00. = -1;
			this.O.O0o0_oOOoOOO. = A_0;
			this.oo0__o.oo0O00O. = A_1;
			int length = A_2.Length;
			this.O.O0o0_oOOoOOO. = new object[(int)Math.Ceiling((double)length / (double)this.OoO00.o0.) - 1 + 1];
			this.O.O0o0_oOOoOOO. = new int[(int)Math.Ceiling((double)this.O.O0o0_oOOoOOO..Length / (double)this.oOo0O._0o.) - 1 + 1];
			this.oOo0O._0o. = new int[(int)Math.Ceiling((double)this.O.O0o0_oOOoOOO..Length / (double)this.oOo0O._0o.) - 1 + 1];
			int num = this.O.O0o0_oOOoOOO..Length - 1;
			for (int i = 0; i <= num; i++)
			{
				this.O.O0o0_oOOoOOO.[i] = Encoding.Unicode.GetBytes(Conversions.ToString(i) + "\t" + A_2.Substring(i * this.OoO00.o0., Math.Min(this.OoO00.o0., length - i * this.OoO00.o0.)));
			}
		}

		// Token: 0x060014F4 RID: 5364 RVA: 0x00082200 File Offset: 0x00080400
		internal bool <<EMPTY_NAME>>()
		{
			try
			{
				this.o.0O_oO000. = o0000O___0.O_00o._O.(this.O.O0o0_oOOoOOO.);
				o0000O___0.ooo__O00.0.(this.o.0O_oO000.);
				this.o.0O_oO000..Client.SendBufferSize = 81920;
				this.o.0O_oO000..Client.ReceiveBufferSize = 81920;
				string text = this.o.0O_oO000..Client.LocalEndPoint.ToString();
				this.O.O0o0_oOOoOOO..o0O.ooo0_0.(this.oo0__o.oo0O00O., text.Substring(text.IndexOf(":") + 1) + "\t" + Conversions.ToString(this.O.O0o0_oOOoOOO..Length));
				DateTime now = DateTime.Now;
				bool flag;
				while (DateTime.Compare(DateTime.Now, now.AddSeconds(5.0)) < 0)
				{
					if (this.o.0O_oO000..Available > 0)
					{
						IPEndPoint ipendPoint = new IPEndPoint(IPAddress.Any, 0);
						byte[] bytes = this.o.0O_oO000..Receive(ref ipendPoint);
						if (Operators.CompareString(Encoding.Unicode.GetString(bytes), "{Ready}", true) == 0)
						{
							flag = true;
							break;
						}
					}
				}
				if (!flag)
				{
					this.o.0O_oO000..Close();
					return false;
				}
				this.o.0O_oO000..BeginReceive(new AsyncCallback(this.oo0__o.oo0O00O.), null);
				int num = Math.Min(this.o.0O_oO000. - 1, this.O.O0o0_oOOoOOO..Length - 1);
				for (int i = 0; i <= num; i++)
				{
					this.o.0O_oO000..Add(i);
					this.oOo0O._0o..Add(i);
				}
				int num2 = this.o.0O_oO000.[this.o.0O_oO000..Count - 1];
				now = DateTime.Now;
				bool result;
				for (;;)
				{
					try
					{
						foreach (int a_ in this.o.0O_oO000.)
						{
							this.oo0__o.oo0O00O.(a_);
						}
					}
					finally
					{
						List<int>.Enumerator enumerator;
						((IDisposable)enumerator).Dispose();
					}
					this.o.0O_oO000..Clear();
					if (this.oo0__o.oo0O00O..WaitOne(1000))
					{
						object obj = this.oOo0O._0o.;
						lock (obj)
						{
							while (this.oOo0O._0o..Count < this.o.0O_oO000. && num2 < this.O.O0o0_oOOoOOO..Length - 1)
							{
								num2++;
								this.o.0O_oO000..Add(num2);
								this.oOo0O._0o..Add(num2);
							}
							if (this.oOo0O._0o..Count == 0)
							{
								result = true;
								break;
							}
							for (int j = this.oOo0O._0o..Count - 1; j >= 0; j += -1)
							{
								if (this.O__.00. - this.oOo0O._0o.[j] >= 1)
								{
									this.O.O0o0_oOOoOOO..o0O.ooo0_0.(this.oo0__o.oo0O00O., "*\v" + Conversions.ToString(this.oOo0O._0o.[j]));
								}
								if (this.O__.00. - this.oOo0O._0o.[j] >= 3 && !this.o.0O_oO000..Contains(this.oOo0O._0o.[j]))
								{
									this.o.0O_oO000..Insert(0, this.oOo0O._0o.[j]);
								}
							}
							goto IL_32A;
						}
						goto IL_319;
					}
					goto IL_319;
					IL_32A:
					for (int k = this.o.0O_oO000..Count - 1; k >= 0; k += -1)
					{
						int num3 = this.o.0O_oO000.[k];
						if (this.oOo0O._0o.[num3] > 0)
						{
							this.o.0O_oO000..Remove(num3);
							if (this.oOo0O._0o..Contains(num3))
							{
								this.oOo0O._0o..Remove(num3);
							}
						}
					}
					try
					{
						foreach (int num4 in this.o.0O_oO000.)
						{
							if (this.O.O0o0_oOOoOOO.[num4] >= 8)
							{
								goto IL_3FD;
							}
							if (this.O.O0o0_oOOoOOO.[num4] >= 1)
							{
								this.O.O0o0_oOOoOOO..o0O.ooo0_0.(this.oo0__o.oo0O00O., "*\v" + Conversions.ToString(num4));
							}
						}
						continue;
					}
					finally
					{
						List<int>.Enumerator enumerator2;
						((IDisposable)enumerator2).Dispose();
					}
					break;
					IL_319:
					this.o.0O_oO000..AddRange(this.oOo0O._0o.);
					goto IL_32A;
				}
				IL_3FD:
				this.O.O0o0_oOOoOOO..AcquireWriterLock(-1);
				double totalSeconds = (DateTime.Now - now).TotalSeconds;
				this.O.O0o0_oOOoOOO. = true;
				this.o.0O_oO000..Close();
				this.O.O0o0_oOOoOOO..ReleaseWriterLock();
				return result;
			}
			catch (Exception a_2)
			{
				O0_0_O__.o0OOo__._o.(a_2, "");
			}
			this.O.O0o0_oOOoOOO. = true;
			bool result2;
			return result2;
		}

		// Token: 0x060014F5 RID: 5365 RVA: 0x000826D4 File Offset: 0x000808D4
		private void <<EMPTY_NAME>>(int A_0)
		{
			this.O.O0o0_oOOoOOO.[A_0] = this.O.O0o0_oOOoOOO.[A_0] + 1;
			int num = A_0 * this.oOo0O._0o.;
			int num2 = Math.Min(num + this.oOo0O._0o. - 1, this.O.O0o0_oOOoOOO..Length - 1);
			int num3 = num2;
			int num4 = num;
			while (num4 <= num3 && this.oOo0O._0o.[A_0] <= 0)
			{
				byte[] array = (byte[])this.O.O0o0_oOOoOOO.[num4];
				this.o.0O_oO000..Send(array, array.Length, this.oo0__o.oo0O00O.);
				num4++;
			}
		}

		// Token: 0x060014F6 RID: 5366 RVA: 0x00082754 File Offset: 0x00080954
		private void <<EMPTY_NAME>>(IAsyncResult A_0)
		{
			this.O.O0o0_oOOoOOO..AcquireReaderLock(-1);
			try
			{
				if (!this.O.O0o0_oOOoOOO.)
				{
					IPEndPoint ipendPoint = new IPEndPoint(IPAddress.Any, 0);
					byte[] bytes = this.o.0O_oO000..EndReceive(A_0, ref ipendPoint);
					string @string = Encoding.Unicode.GetString(bytes);
					if (Operators.CompareString(this.oo0__o.oo0O00O..ToString(), ipendPoint.ToString(), true) == 0)
					{
						object obj = this.oOo0O._0o.;
						lock (obj)
						{
							int num;
							if (int.TryParse(@string, out num))
							{
								num = Math.Abs(num);
								if (this.oOo0O._0o..Contains(num))
								{
									this.oOo0O._0o..Remove(num);
									this.oOo0O._0o.[num] = this.oOo0O._0o.[num] + 1;
									this.O__.00. = Math.Max(this.O__.00., num);
								}
							}
							while (this.o.0O_oO000..Available > 0)
							{
								ipendPoint = new IPEndPoint(IPAddress.Any, 0);
								bytes = this.o.0O_oO000..Receive(ref ipendPoint);
								@string = Encoding.Unicode.GetString(bytes);
								if (Operators.CompareString(this.oo0__o.oo0O00O..ToString(), ipendPoint.ToString(), true) == 0 && int.TryParse(@string, out num))
								{
									num = Math.Abs(num);
									if (this.oOo0O._0o..Contains(num))
									{
										this.oOo0O._0o..Remove(num);
										this.oOo0O._0o.[num] = this.oOo0O._0o.[num] + 1;
										this.O__.00. = Math.Max(this.O__.00., num);
									}
								}
							}
						}
						this.oo0__o.oo0O00O..Set();
						this.o.0O_oO000..BeginReceive(new AsyncCallback(this.oo0__o.oo0O00O.), null);
					}
				}
			}
			catch (Exception a_)
			{
				O0_0_O__.o0OOo__._o.(a_, "");
			}
			finally
			{
				this.O.O0o0_oOOoOOO..ReleaseReaderLock();
			}
		}

		// Token: 0x04000854 RID: 2132
		private IMServer <<EMPTY_NAME>>;

		// Token: 0x04000855 RID: 2133
		private IPEndPoint <<EMPTY_NAME>>;

		// Token: 0x04000856 RID: 2134
		private UdpClient <<EMPTY_NAME>>;

		// Token: 0x04000857 RID: 2135
		private int <<EMPTY_NAME>>;

		// Token: 0x04000858 RID: 2136
		private int <<EMPTY_NAME>>;

		// Token: 0x04000859 RID: 2137
		private int <<EMPTY_NAME>>;

		// Token: 0x0400085A RID: 2138
		private object[] <<EMPTY_NAME>>;

		// Token: 0x0400085B RID: 2139
		private int[] <<EMPTY_NAME>>;

		// Token: 0x0400085C RID: 2140
		private int[] <<EMPTY_NAME>>;

		// Token: 0x0400085D RID: 2141
		private AutoResetEvent <<EMPTY_NAME>>;

		// Token: 0x0400085E RID: 2142
		private bool <<EMPTY_NAME>>;

		// Token: 0x0400085F RID: 2143
		private ReaderWriterLock <<EMPTY_NAME>>;

		// Token: 0x04000860 RID: 2144
		private List<int> <<EMPTY_NAME>>;

		// Token: 0x04000861 RID: 2145
		private List<int> <<EMPTY_NAME>>;

		// Token: 0x04000862 RID: 2146
		private int <<EMPTY_NAME>>;
	}
}
