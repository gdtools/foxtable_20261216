using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Net;
using System.Net.Sockets;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Windows.Forms;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x020001D1 RID: 465
	[EditorBrowsable(EditorBrowsableState.Never)]
	[ComVisible(true)]
	[o_00__("3000")]
	public class UDPClient
	{
		// Token: 0x0600164B RID: 5707 RVA: 0x0009AE2E File Offset: 0x0009902E
		public UDPClient(string A_0)
		{
			this.O.ooo_O. = true;
			this.O.ooo_O. = new Queue<UDPClient.OOO_O_OO>();
			this.O.ooo_O. = new ReaderWriterLock();
			this.o.0O_oO000. = Encoding.Unicode;
			this.O.Oo_00. = A_0;
		}

		/// <summary>
		/// 名称
		/// </summary>
		// Token: 0x1700047F RID: 1151
		// (get) Token: 0x0600164C RID: 5708 RVA: 0x0009AE65 File Offset: 0x00099065
		public string Name
		{
			get
			{
				return this.O.Oo_00.;
			}
		}

		/// <summary>
		/// IP地址
		/// </summary>
		// Token: 0x17000480 RID: 1152
		// (get) Token: 0x0600164D RID: 5709 RVA: 0x0009AE6D File Offset: 0x0009906D
		// (set) Token: 0x0600164E RID: 5710 RVA: 0x0009AE75 File Offset: 0x00099075
		public string IP
		{
			get
			{
				return this.o.0O_oO000.;
			}
			set
			{
				this.o.0O_oO000. = value;
			}
		}

		/// <summary>
		/// 端口
		/// </summary>
		// Token: 0x17000481 RID: 1153
		// (get) Token: 0x0600164F RID: 5711 RVA: 0x0009AE7E File Offset: 0x0009907E
		// (set) Token: 0x06001650 RID: 5712 RVA: 0x0009AE86 File Offset: 0x00099086
		public int Port
		{
			get
			{
				return this.o.0O_oO000.;
			}
			set
			{
				this.o.0O_oO000. = value;
			}
		}

		/// <summary>
		/// 字符型，用于指定UDPClient使用的编码方式。
		/// </summary>
		// Token: 0x17000482 RID: 1154
		// (get) Token: 0x06001651 RID: 5713 RVA: 0x0009AE8F File Offset: 0x0009908F
		// (set) Token: 0x06001652 RID: 5714 RVA: 0x0009AE97 File Offset: 0x00099097
		public string EncodingName
		{
			get
			{
				return this.oO0O.O0OO0Oo0.;
			}
			set
			{
				this.oO0O.O0OO0Oo0. = value;
			}
		}

		/// <summary>
		/// 逻辑型，用于判断UDPClient是否已经启动
		/// </summary>
		// Token: 0x17000483 RID: 1155
		// (get) Token: 0x06001653 RID: 5715 RVA: 0x0009AEA0 File Offset: 0x000990A0
		public bool Ready
		{
			get
			{
				return !this.O.ooo_O.;
			}
		}

		/// <summary>
		/// 启动UDPClient
		/// </summary>
		// Token: 0x06001654 RID: 5716 RVA: 0x0009AEAC File Offset: 0x000990AC
		[o_00__("3001")]
		public bool Start()
		{
			bool result;
			if (this.O.ooo_O. != null)
			{
				MessageBox.Show("此UDPClient已经启动，请先停止，才能重新启动！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
				result = false;
			}
			else if (this.o.0O_oO000. == 0 || Operators.CompareString(this.o.0O_oO000., "", true) == 0)
			{
				MessageBox.Show("必须同时指定端口,才能启动UDPClient!", "提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
				result = false;
			}
			else
			{
				this.O.ooo_O..Clear();
				this.O.ooo_O. = true;
				if (Operators.CompareString(this.EncodingName, "", true) == 0)
				{
					this.o.0O_oO000. = Encoding.Unicode;
				}
				else
				{
					this.o.0O_oO000. = Encoding.GetEncoding(this.EncodingName);
				}
				try
				{
					IPEndPoint localEP;
					if (Operators.CompareString(this.o.0O_oO000., "", true) == 0)
					{
						localEP = new IPEndPoint(IPAddress.Any, this.o.0O_oO000.);
					}
					else
					{
						localEP = new IPEndPoint(IPAddress.Parse(this.o.0O_oO000.), this.o.0O_oO000.);
					}
					this.O.ooo_O. = new UdpClient(localEP);
					this.OOoOO._O00. = new UdpClient(0);
					o0000O___0.ooo__O00.0.(this.O.ooo_O.);
					o0000O___0.ooo__O00.0.(this.OOoOO._O00.);
					this.O.ooo_O..Client.SendBufferSize = 81920;
					this.O.ooo_O..Client.ReceiveBufferSize = 81920;
					this.OOoOO._O00..Client.SendBufferSize = 81920;
					this.OOoOO._O00..Client.ReceiveBufferSize = 81920;
					this.O.ooo_O. = false;
					this.o.0O_oO000.();
					result = true;
				}
				catch (Exception a_)
				{
					this.O.ooo_O. = true;
					if (this.O.ooo_O. != null)
					{
						this.O.ooo_O..Close();
						this.O.ooo_O. = null;
					}
					if (this.OOoOO._O00. != null)
					{
						this.OOoOO._O00..Close();
						this.OOoOO._O00. = null;
					}
					O0_0_O__.o0OOo__._o.(a_, "启动UDPClient");
					result = false;
				}
			}
			return result;
		}

		/// <summary>
		/// 停止UDPClient
		/// </summary>
		// Token: 0x06001655 RID: 5717 RVA: 0x0009B08C File Offset: 0x0009928C
		public void Stop()
		{
			this.O.ooo_O. = true;
			this.O.ooo_O..AcquireWriterLock(-1);
			Exception ex = null;
			try
			{
				object o.ooo_O. = this.O.ooo_O.;
				lock (o.ooo_O.)
				{
					this.O.ooo_O..Clear();
				}
				if (this.O.ooo_O. != null)
				{
					this.O.ooo_O..Close();
					this.O.ooo_O. = null;
				}
				if (this.OOoOO._O00. != null)
				{
					this.OOoOO._O00..Close();
					this.OOoOO._O00. = null;
				}
			}
			catch (Exception ex2)
			{
				ex = ex2;
			}
			finally
			{
				this.O.ooo_O..ReleaseWriterLock();
			}
			if (ex != null)
			{
				O0_0_O__.o0OOo__._o.(ex, "关闭UDPClient");
			}
		}

		// Token: 0x06001656 RID: 5718 RVA: 0x0009B160 File Offset: 0x00099360
		private void <<EMPTY_NAME>>()
		{
			this.O.ooo_O..AcquireReaderLock(-1);
			Exception ex = null;
			try
			{
				this.O.ooo_O..BeginReceive(new AsyncCallback(this.o.0O_oO000.), null);
			}
			catch (Exception ex2)
			{
				ex = ex2;
			}
			finally
			{
				this.O.ooo_O..ReleaseReaderLock();
			}
			if (ex != null)
			{
				this.Stop();
				O0_0_O__.o0OOo__._o.(ex, "UDPClient异步接收");
			}
		}

		// Token: 0x06001657 RID: 5719 RVA: 0x0009B1E4 File Offset: 0x000993E4
		private void <<EMPTY_NAME>>(IAsyncResult A_0)
		{
			if (!this.O.ooo_O.)
			{
				this.O.ooo_O..AcquireReaderLock(-1);
				Exception ex = null;
				try
				{
					IPEndPoint a_ = new IPEndPoint(IPAddress.Any, 0);
					byte[] a_2 = this.O.ooo_O..EndReceive(A_0, ref a_);
					object o.ooo_O. = this.O.ooo_O.;
					lock (o.ooo_O.)
					{
						this.O.ooo_O..Enqueue(new UDPClient.OOO_O_OO(a_, a_2));
					}
				}
				catch (Exception ex2)
				{
					ex = ex2;
				}
				finally
				{
					this.O.ooo_O..ReleaseReaderLock();
				}
				if (ex == null)
				{
					if (!this.O.ooo_O.)
					{
						this.o.0O_oO000.();
						return;
					}
				}
				else
				{
					this.Stop();
					O0_0_O__.o0OOo__._o.(ex, "UDPClient异步接收回调过程");
				}
			}
		}

		/// <summary>
		/// 发送字节信息
		/// </summary>
		/// <param name="ip">对方IP地址</param>
		/// <param name="port">对方端口</param>
		/// <param name="bytes">要发送的字节数组</param>
		// Token: 0x06001658 RID: 5720 RVA: 0x0009B2C4 File Offset: 0x000994C4
		public void Send(string ip, int port, byte[] bytes)
		{
			if (!this.O.ooo_O.)
			{
				IPEndPoint endPoint;
				if (Operators.CompareString(ip, "", true) == 0)
				{
					endPoint = new IPEndPoint(IPAddress.Any, port);
				}
				else
				{
					endPoint = new IPEndPoint(IPAddress.Parse(ip), port);
				}
				this.O.ooo_O..Send(bytes, bytes.Length, endPoint);
			}
		}

		/// <summary>
		/// 发送字符信息
		/// </summary>
		/// <param name="ip">对方IP地址</param>
		/// <param name="port">对方端口</param>
		/// <param name="msg">要发送的信息</param>
		// Token: 0x06001659 RID: 5721 RVA: 0x0009B314 File Offset: 0x00099514
		public void Send(string ip, int port, string msg)
		{
			byte[] bytes = this.o.0O_oO000..GetBytes(msg);
			this.Send(ip, port, bytes);
		}

		// Token: 0x040008F1 RID: 2289
		private string <<EMPTY_NAME>>;

		// Token: 0x040008F2 RID: 2290
		private int <<EMPTY_NAME>>;

		// Token: 0x040008F3 RID: 2291
		internal UdpClient <<EMPTY_NAME>>;

		// Token: 0x040008F4 RID: 2292
		internal UdpClient <<EMPTY_NAME>>;

		// Token: 0x040008F5 RID: 2293
		internal bool <<EMPTY_NAME>>;

		// Token: 0x040008F6 RID: 2294
		internal Queue<UDPClient.OOO_O_OO> <<EMPTY_NAME>>;

		// Token: 0x040008F7 RID: 2295
		private ReaderWriterLock <<EMPTY_NAME>>;

		// Token: 0x040008F8 RID: 2296
		private string <<EMPTY_NAME>>;

		// Token: 0x040008F9 RID: 2297
		private string <<EMPTY_NAME>>;

		// Token: 0x040008FA RID: 2298
		internal Encoding <<EMPTY_NAME>>;

		// Token: 0x020001D8 RID: 472
		internal class OOO_O_OO
		{
			// Token: 0x060016D8 RID: 5848 RVA: 0x000A5F6C File Offset: 0x000A416C
			internal OOO_O_OO(IPEndPoint A_0, byte[] A_1)
			{
				this.O.ooo_O. = A_0;
				this.O.ooo_O. = A_1;
			}

			// Token: 0x060016D9 RID: 5849 RVA: 0x000A5F82 File Offset: 0x000A4182
			internal IPEndPoint <<EMPTY_NAME>>()
			{
				return this.O.ooo_O.;
			}

			// Token: 0x060016DA RID: 5850 RVA: 0x000A5F8A File Offset: 0x000A418A
			internal byte[] <<EMPTY_NAME>>()
			{
				return this.O.ooo_O.;
			}

			// Token: 0x04000945 RID: 2373
			private IPEndPoint <<EMPTY_NAME>>;

			// Token: 0x04000946 RID: 2374
			private byte[] <<EMPTY_NAME>>;
		}
	}
}
