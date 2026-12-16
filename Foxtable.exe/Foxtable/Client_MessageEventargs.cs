using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace Foxtable
{
	// Token: 0x020001BD RID: 445
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class Client_MessageEventargs
	{
		// Token: 0x17000444 RID: 1092
		// (get) Token: 0x060015B3 RID: 5555 RVA: 0x00099353 File Offset: 0x00097553
		// (set) Token: 0x060015B4 RID: 5556 RVA: 0x0009935B File Offset: 0x0009755B
		public DateTime SendTime { get; set; }

		// Token: 0x060015B5 RID: 5557 RVA: 0x00099364 File Offset: 0x00097564
		public Client_MessageEventargs(IMClient A_0, string A_1, string A_2)
		{
			this.SendTime = DateTime.MinValue;
			this.O.Oo_O0O0O_. = A_1;
			this.oo.__oO__O0oo. = A_2;
			this.O.Oo_O0O0O_. = A_0;
		}

		/// <summary>
		/// 字符型，返回好友名称，如果是服务端(QQServer)发来的信息，则返回空
		/// </summary>
		// Token: 0x17000445 RID: 1093
		// (get) Token: 0x060015B6 RID: 5558 RVA: 0x0009938C File Offset: 0x0009758C
		public string UserName
		{
			get
			{
				return this.O.Oo_O0O0O_.;
			}
		}

		/// <summary>
		/// 字符型，收到的消息
		/// </summary>
		// Token: 0x17000446 RID: 1094
		// (get) Token: 0x060015B7 RID: 5559 RVA: 0x00099394 File Offset: 0x00097594
		public string Message
		{
			get
			{
				return this.oo.__oO__O0oo.;
			}
		}

		// Token: 0x17000447 RID: 1095
		// (get) Token: 0x060015B8 RID: 5560 RVA: 0x0009939C File Offset: 0x0009759C
		[EditorBrowsable(EditorBrowsableState.Never)]
		public IMClient Client
		{
			get
			{
				return this.O.Oo_O0O0O_.;
			}
		}

		// Token: 0x04000876 RID: 2166
		private IMClient <<EMPTY_NAME>>;

		// Token: 0x04000877 RID: 2167
		private string <<EMPTY_NAME>>;

		// Token: 0x04000878 RID: 2168
		private string <<EMPTY_NAME>>;

		// Token: 0x04000879 RID: 2169
		[CompilerGenerated]
		private DateTime <<EMPTY_NAME>>;
	}
}
