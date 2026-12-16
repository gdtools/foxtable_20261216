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
	// Token: 0x020001C4 RID: 452
	[ComVisible(true)]
	[EditorBrowsable(EditorBrowsableState.Never)]
	[o_00__("3000")]
	public class UDPClient
	{
		// Token: 0x060014FC RID: 5372 RVA: 0x00082A06 File Offset: 0x00080C06
		public UDPClient(string A_0)
		{
			this.O.ooo_O. = true;
			this.O.ooo_O. = new Queue<UDPClient.OOO_O_OO>();
			this.O.ooo_O. = new ReaderWriterLock();
			this.o.0O_oO000. = Encoding.Unicode;
			this.O.Oo_00. = A_0;
		}

		// Token: 0x1700047E RID: 1150
		// (get) Token: 0x060014FD RID: 5373 RVA: 0x00082A3D File Offset: 0x00080C3D
		public string Name
		{
			get
			{
				return this.O.Oo_00.;
			}
		}

		// Token: 0x1700047F RID: 1151
		// (get) Token: 0x060014FE RID: 5374 RVA: 0x00082A45 File Offset: 0x00080C45
		// (set) Token: 0x060014FF RID: 5375 RVA: 0x00082A4D File Offset: 0x00080C4D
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

		// Token: 0x17000480 RID: 1152
		// (get) Token: 0x06001500 RID: 5376 RVA: 0x00082A56 File Offset: 0x00080C56
		// (set) Token: 0x06001501 RID: 5377 RVA: 0x00082A5E File Offset: 0x00080C5E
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

		// Token: 0x17000481 RID: 1153
		// (get) Token: 0x06001502 RID: 5378 RVA: 0x00082A67 File Offset: 0x00080C67
		// (set) Token: 0x06001503 RID: 5379 RVA: 0x00082A6F File Offset: 0x00080C6F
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

		// Token: 0x17000482 RID: 1154
		// (get) Token: 0x06001504 RID: 5380 RVA: 0x00082A78 File Offset: 0x00080C78
		public bool Ready
		{
			get
			{
				return !this.O.ooo_O.;
			}
		}

		// Token: 0x06001505 RID: 5381 RVA: 0x00082A84 File Offset: 0x00080C84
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

		// Token: 0x06001506 RID: 5382 RVA: 0x00082C64 File Offset: 0x00080E64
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

		// Token: 0x06001507 RID: 5383 RVA: 0x00082D38 File Offset: 0x00080F38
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

		// Token: 0x06001508 RID: 5384 RVA: 0x00082DBC File Offset: 0x00080FBC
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

		// Token: 0x06001509 RID: 5385 RVA: 0x00082E9C File Offset: 0x0008109C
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

		// Token: 0x0600150A RID: 5386 RVA: 0x00082EEC File Offset: 0x000810EC
		public void Send(string ip, int port, string msg)
		{
			byte[] bytes = this.o.0O_oO000..GetBytes(msg);
			this.Send(ip, port, bytes);
		}

		// Token: 0x04000864 RID: 2148
		private string <<EMPTY_NAME>>;

		// Token: 0x04000865 RID: 2149
		private int <<EMPTY_NAME>>;

		// Token: 0x04000866 RID: 2150
		internal UdpClient <<EMPTY_NAME>>;

		// Token: 0x04000867 RID: 2151
		internal UdpClient <<EMPTY_NAME>>;

		// Token: 0x04000868 RID: 2152
		internal bool <<EMPTY_NAME>>;

		// Token: 0x04000869 RID: 2153
		internal Queue<UDPClient.OOO_O_OO> <<EMPTY_NAME>>;

		// Token: 0x0400086A RID: 2154
		private ReaderWriterLock <<EMPTY_NAME>>;

		// Token: 0x0400086B RID: 2155
		private string <<EMPTY_NAME>>;

		// Token: 0x0400086C RID: 2156
		private string <<EMPTY_NAME>>;

		// Token: 0x0400086D RID: 2157
		internal Encoding <<EMPTY_NAME>>;

		// Token: 0x020001CB RID: 459
		internal class OOO_O_OO
		{
			// Token: 0x06001589 RID: 5513 RVA: 0x0008DB44 File Offset: 0x0008BD44
			internal OOO_O_OO(IPEndPoint A_0, byte[] A_1)
			{
				this.O.ooo_O. = A_0;
				this.O.ooo_O. = A_1;
			}

			// Token: 0x0600158A RID: 5514 RVA: 0x0008DB5A File Offset: 0x0008BD5A
			internal IPEndPoint <<EMPTY_NAME>>()
			{
				return this.O.ooo_O.;
			}

			// Token: 0x0600158B RID: 5515 RVA: 0x0008DB62 File Offset: 0x0008BD62
			internal byte[] <<EMPTY_NAME>>()
			{
				return this.O.ooo_O.;
			}

			// Token: 0x040008B8 RID: 2232
			private IPEndPoint <<EMPTY_NAME>>;

			// Token: 0x040008B9 RID: 2233
			private byte[] <<EMPTY_NAME>>;
		}
	}
}
