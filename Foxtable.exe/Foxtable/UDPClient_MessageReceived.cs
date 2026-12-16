using System;
using System.ComponentModel;
using System.Net;

namespace Foxtable
{
	// Token: 0x020001C5 RID: 453
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class UDPClient_MessageReceived
	{
		// Token: 0x060015E5 RID: 5605 RVA: 0x00099804 File Offset: 0x00097A04
		internal UDPClient_MessageReceived(UDPClient A_0, UDPClient.OOO_O_OO A_1)
		{
			this.oooo0__.o. = A_0;
			this.O.ooo_O. = A_1;
		}

		// Token: 0x17000460 RID: 1120
		// (get) Token: 0x060015E6 RID: 5606 RVA: 0x0009981A File Offset: 0x00097A1A
		[EditorBrowsable(EditorBrowsableState.Never)]
		public UDPClient UDPclient
		{
			get
			{
				return this.oooo0__.o.;
			}
		}

		/// <summary>
		/// 字节数组，以字节数组形式返回收到的信息
		/// </summary>
		// Token: 0x17000461 RID: 1121
		// (get) Token: 0x060015E7 RID: 5607 RVA: 0x00099822 File Offset: 0x00097A22
		public byte[] Bytes
		{
			get
			{
				return this.O.ooo_O..O.ooo_O.();
			}
		}

		/// <summary>
		/// 字符型，以字符形式返回收到的信息，编码格式由EncodingName属性决定
		/// </summary>
		// Token: 0x17000462 RID: 1122
		// (get) Token: 0x060015E8 RID: 5608 RVA: 0x0009982F File Offset: 0x00097A2F
		public string Message
		{
			get
			{
				return this.UDPclient.o.0O_oO000..GetString(this.Bytes);
			}
		}

		/// <summary>
		/// 字符型，指定要返回给发送者的字符信息
		/// </summary>
		// Token: 0x17000463 RID: 1123
		// (get) Token: 0x060015E9 RID: 5609 RVA: 0x00099847 File Offset: 0x00097A47
		// (set) Token: 0x060015EA RID: 5610 RVA: 0x0009984F File Offset: 0x00097A4F
		public string ReturnValue
		{
			get
			{
				return this.oooo0__.o.;
			}
			set
			{
				this.oooo0__.o. = value;
			}
		}

		/// <summary>
		/// 字节数组，指定要返回给发送者的字节数组
		/// </summary>
		// Token: 0x17000464 RID: 1124
		// (get) Token: 0x060015EB RID: 5611 RVA: 0x00099858 File Offset: 0x00097A58
		// (set) Token: 0x060015EC RID: 5612 RVA: 0x00099860 File Offset: 0x00097A60
		public byte[] ReturnBytes
		{
			get
			{
				return this.oooo0__.o.;
			}
			set
			{
				this.oooo0__.o. = value;
			}
		}

		/// <summary>
		/// IPEndpoint型，返回对方的IPEndpoint
		/// </summary>
		// Token: 0x17000465 RID: 1125
		// (get) Token: 0x060015ED RID: 5613 RVA: 0x00099869 File Offset: 0x00097A69
		public IPEndPoint IPEndpoint
		{
			get
			{
				return this.O.ooo_O..O.ooo_O.();
			}
		}

		/// <summary>
		/// 字符型，返回对方IP
		/// </summary>
		// Token: 0x17000466 RID: 1126
		// (get) Token: 0x060015EE RID: 5614 RVA: 0x00099876 File Offset: 0x00097A76
		public string IP
		{
			get
			{
				return this.O.ooo_O..O.ooo_O.().Address.ToString();
			}
		}

		/// <summary>
		/// 返回对方端口
		/// </summary>
		// Token: 0x17000467 RID: 1127
		// (get) Token: 0x060015EF RID: 5615 RVA: 0x0009988D File Offset: 0x00097A8D
		public int Port
		{
			get
			{
				return this.O.ooo_O..O.ooo_O.().Port;
			}
		}

		// Token: 0x04000896 RID: 2198
		private UDPClient <<EMPTY_NAME>>;

		// Token: 0x04000897 RID: 2199
		private UDPClient.OOO_O_OO <<EMPTY_NAME>>;

		// Token: 0x04000898 RID: 2200
		private string <<EMPTY_NAME>>;

		// Token: 0x04000899 RID: 2201
		private byte[] <<EMPTY_NAME>>;
	}
}
