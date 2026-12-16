using System;
using System.ComponentModel;
using System.Net;
using System.Net.Sockets;
using System.Text;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x020001C1 RID: 449
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class o00o_0OOO0oO0
	{
		// Token: 0x060014F0 RID: 5360 RVA: 0x00081C1C File Offset: 0x0007FE1C
		public o00o_0OOO0oO0(UdpClient A_0, IPEndPoint A_1)
		{
			this.oo0__o.oo0O00O. = 8;
			this.oo000.0oOo0o_. = 500;
			this.O.o0O__OOoOo0. = A_0;
			this.oo0__o.oo0O00O. = A_1;
		}

		// Token: 0x060014F1 RID: 5361 RVA: 0x00081C44 File Offset: 0x0007FE44
		public bool <<EMPTY_NAME>>()
		{
			DateTime now = DateTime.Now;
			bool flag;
			while (DateTime.Compare(DateTime.Now, now.AddSeconds(4.0)) < 0)
			{
				if (this.O.o0O__OOoOo0..Available > 0)
				{
					now = DateTime.Now;
					IPEndPoint ipendPoint = new IPEndPoint(IPAddress.Any, 0);
					byte[] bytes = this.O.o0O__OOoOo0..Receive(ref ipendPoint);
					if (Operators.CompareString(this.oo0__o.oo0O00O..ToString(), ipendPoint.ToString(), true) == 0)
					{
						string @string = Encoding.Unicode.GetString(bytes);
						if (Operators.CompareString(@string, "None", true) == 0)
						{
							this.O.o0O__OOoOo0..Close();
							return true;
						}
						string[] array = @string.Split(new char[]
						{
							'\t'
						});
						if (array.Length == 2 && Versioned.IsNumeric(array[0]) && Versioned.IsNumeric(array[1]))
						{
							this.oo0__o.oo0O00O. = new IPEndPoint(this.oo0__o.oo0O00O..Address, Conversions.ToInteger(array[0]));
							this.oo0__o.oo0O00O. = new string[Conversions.ToInteger(array[1]) - 1 + 1];
							this.O.o0O__OOoOo0. = new int[(int)Math.Ceiling((double)this.oo0__o.oo0O00O..Length / (double)this.oo0__o.oo0O00O.) - 1 + 1];
							flag = true;
							break;
						}
					}
				}
			}
			if (!flag)
			{
				this.O.o0O__OOoOo0..Close();
				return false;
			}
			if (this.O.o0O__OOoOo0..Length == 0)
			{
				this.O.o0O__OOoOo0..Close();
				return true;
			}
			byte[] bytes2 = Encoding.Unicode.GetBytes("{Ready}");
			this.O.o0O__OOoOo0..Send(bytes2, bytes2.Length, this.oo0__o.oo0O00O.);
			now = DateAndTime.Now;
			bool result;
			while (DateTime.Compare(DateTime.Now, now.AddSeconds(4.0)) < 0)
			{
				if (this.O.o0O__OOoOo0..Available > 0)
				{
					now = DateTime.Now;
					IPEndPoint ipendPoint2 = new IPEndPoint(IPAddress.Any, 0);
					byte[] bytes3 = this.O.o0O__OOoOo0..Receive(ref ipendPoint2);
					if (Operators.CompareString(ipendPoint2.ToString(), this.oo0__o.oo0O00O..ToString(), true) == 0)
					{
						string text = Encoding.Unicode.GetString(bytes3);
						if (text.StartsWith("*\v"))
						{
							text = text.Substring(2);
							int num;
							if (int.TryParse(text, out num) && this.O.o0O__OOoOo0.[num] == -1)
							{
								bytes2 = Encoding.Unicode.GetBytes(num.ToString());
								this.O.o0O__OOoOo0..Send(bytes2, bytes2.Length, this.oo0__o.oo0O00O.);
								bytes2 = Encoding.Unicode.GetBytes((-num).ToString());
								this.O.o0O__OOoOo0..Send(bytes2, bytes2.Length, this.oo0__o.oo0O00O.);
							}
						}
						else if (text.IndexOf("\t") >= 1)
						{
							string s = text.Substring(0, text.IndexOf("\t"));
							string text2 = text.Substring(text.IndexOf("\t") + 1);
							int num2;
							if (int.TryParse(s, out num2) && num2 >= 0 && num2 <= this.oo0__o.oo0O00O..Length - 1)
							{
								int num3 = num2 / this.oo0__o.oo0O00O.;
								if (Operators.CompareString(this.oo0__o.oo0O00O.[num2], "", true) == 0)
								{
									this.oo0__o.oo0O00O.[num2] = text2;
									this.O.o0O__OOoOo0.[num3] = this.O.o0O__OOoOo0.[num3] + 1;
									if (this.O.o0O__OOoOo0.[num3] == this.oo0__o.oo0O00O. || (num3 == this.O.o0O__OOoOo0..Length - 1 && this.O.o0O__OOoOo0.[num3] == this.oo0__o.oo0O00O..Length % this.oo0__o.oo0O00O.))
									{
										this.O.o0O__OOoOo0.[num3] = -1;
										this.o_o.0_o.++;
										bytes2 = Encoding.Unicode.GetBytes(num3.ToString());
										this.O.o0O__OOoOo0..Send(bytes2, bytes2.Length, this.oo0__o.oo0O00O.);
										bytes2 = Encoding.Unicode.GetBytes((-num3).ToString());
										this.O.o0O__OOoOo0..Send(bytes2, bytes2.Length, this.oo0__o.oo0O00O.);
									}
								}
								if (this.o_o.0_o. == this.O.o0O__OOoOo0..Length)
								{
									result = true;
									break;
								}
							}
						}
					}
				}
			}
			this.O.o0O__OOoOo0..Close();
			return result;
		}

		// Token: 0x060014F2 RID: 5362 RVA: 0x00082074 File Offset: 0x00080274
		internal string <<EMPTY_NAME>>()
		{
			string result;
			if (this.oo0__o.oo0O00O. == null)
			{
				result = "";
			}
			else
			{
				StringBuilder stringBuilder = new StringBuilder();
				foreach (string value in this.oo0__o.oo0O00O.)
				{
					stringBuilder.Append(value);
				}
				result = stringBuilder.ToString();
			}
			return result;
		}

		// Token: 0x0400084D RID: 2125
		private int <<EMPTY_NAME>>;

		// Token: 0x0400084E RID: 2126
		private int <<EMPTY_NAME>>;

		// Token: 0x0400084F RID: 2127
		private string[] <<EMPTY_NAME>>;

		// Token: 0x04000850 RID: 2128
		private int[] <<EMPTY_NAME>>;

		// Token: 0x04000851 RID: 2129
		private int <<EMPTY_NAME>>;

		// Token: 0x04000852 RID: 2130
		private UdpClient <<EMPTY_NAME>>;

		// Token: 0x04000853 RID: 2131
		private IPEndPoint <<EMPTY_NAME>>;
	}
}
