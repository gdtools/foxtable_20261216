using System;
using System.Net;
using System.Net.Sockets;
using System.Text;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x0200018E RID: 398
	internal class oO_o0O_0
	{
		// Token: 0x06001264 RID: 4708 RVA: 0x0006FCF0 File Offset: 0x0006DEF0
		public void <<EMPTY_NAME>>()
		{
			this.o00o_o._Oo. = o0000O___0.O_00o._O.(this.o00o_o._Oo.);
			o0000O___0.ooo__O00.0.(this.o00o_o._Oo.);
			this.o00o_o._Oo..Client.SendBufferSize = 81920;
			this.o00o_o._Oo..Client.ReceiveBufferSize = 91920;
			string text = "\v";
			string text2 = this.o00o_o._Oo..Client.LocalEndPoint.ToString();
			string a_ = string.Concat(new string[]
			{
				"%10",
				text,
				this.o0OOo.O_00o_O..Name,
				text,
				this.o0OOo.O_00o_O.,
				text,
				text2.Substring(text2.IndexOf(":") + 1),
				text,
				this.oOoO0oO0o._.
			});
			this.o00o_o._Oo..O0_OoO00_0.0.(this.oOoO0oO0o._..Name, a_);
			DateTime now = DateTime.Now;
			do
			{
				if (this.o00o_o._Oo..Available > 0)
				{
					now = DateTime.Now;
					IPEndPoint ipendPoint = new IPEndPoint(IPAddress.Any, 0);
					byte[] bytes = this.o00o_o._Oo..Receive(ref ipendPoint);
					if (Operators.CompareString(Encoding.Unicode.GetString(bytes), "Ping", true) == 0)
					{
						this.oOoO0oO0o._. = ipendPoint;
					}
				}
			}
			while ((DateTime.Now - now).TotalSeconds < 3.0);
			if (this.oOoO0oO0o._. != null)
			{
				byte[] bytes2 = Encoding.Unicode.GetBytes(text2.Substring(text2.IndexOf(":") + 1) + "\t" + this.oOoO0oO0o._.);
				this.o00o_o._Oo..o0OO.oo..Send(bytes2, bytes2.Length, this.o0OOo.O_00o_O.);
				now = DateTime.Now;
				while ((DateTime.Now - now).TotalSeconds < 5.0)
				{
					if (this.o00o_o._Oo..Available > 0)
					{
						now = DateTime.Now;
						IPEndPoint ipendPoint2 = new IPEndPoint(IPAddress.Any, 0);
						byte[] array = this.o00o_o._Oo..Receive(ref ipendPoint2);
						if (Operators.CompareString(ipendPoint2.ToString(), this.o0OOo.O_00o_O..ToString(), true) == 0)
						{
							this.o00o_o._Oo..Send(array, array.Length, this.oOoO0oO0o._.);
						}
						else if (Operators.CompareString(ipendPoint2.ToString(), this.oOoO0oO0o._..ToString(), true) == 0)
						{
							this.o00o_o._Oo..Send(array, array.Length, this.o0OOo.O_00o_O.);
						}
					}
				}
			}
		}

		// Token: 0x04000738 RID: 1848
		internal IMServer <<EMPTY_NAME>>;

		// Token: 0x04000739 RID: 1849
		internal IMUser <<EMPTY_NAME>>;

		// Token: 0x0400073A RID: 1850
		internal IMUser <<EMPTY_NAME>>;

		// Token: 0x0400073B RID: 1851
		internal IPEndPoint <<EMPTY_NAME>>;

		// Token: 0x0400073C RID: 1852
		internal IPEndPoint <<EMPTY_NAME>>;

		// Token: 0x0400073D RID: 1853
		internal string <<EMPTY_NAME>>;

		// Token: 0x0400073E RID: 1854
		internal string <<EMPTY_NAME>>;

		// Token: 0x0400073F RID: 1855
		private UdpClient <<EMPTY_NAME>>;
	}
}
