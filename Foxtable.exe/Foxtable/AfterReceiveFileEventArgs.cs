using System;
using System.ComponentModel;

namespace Foxtable
{
	// Token: 0x0200018E RID: 398
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class AfterReceiveFileEventArgs
	{
		// Token: 0x06001312 RID: 4882 RVA: 0x00083D17 File Offset: 0x00081F17
		public AfterReceiveFileEventArgs(string A_0, string A_1, bool A_2)
		{
			this.o.o_. = A_0;
			this.oOO_.O_. = A_1;
			this.o.o_. = A_2;
		}

		/// <summary>
		/// 逻辑型，如果接收成功，返回True，否则返回False
		/// </summary>
		// Token: 0x170003D7 RID: 983
		// (get) Token: 0x06001313 RID: 4883 RVA: 0x00083D34 File Offset: 0x00081F34
		public bool Success
		{
			get
			{
				return this.o.o_.;
			}
		}

		/// <summary>
		/// 返回发送方名称，如果是服务器发来文件，则返回空
		/// </summary>
		// Token: 0x170003D8 RID: 984
		// (get) Token: 0x06001314 RID: 4884 RVA: 0x00083D3C File Offset: 0x00081F3C
		public string UserName
		{
			get
			{
				return this.o.o_.;
			}
		}

		/// <summary>
		/// 返回收到的文件名，含路径
		/// </summary>
		// Token: 0x170003D9 RID: 985
		// (get) Token: 0x06001315 RID: 4885 RVA: 0x00083D44 File Offset: 0x00081F44
		public string FileName
		{
			get
			{
				return this.oOO_.O_.;
			}
		}

		// Token: 0x04000760 RID: 1888
		private string <<EMPTY_NAME>>;

		// Token: 0x04000761 RID: 1889
		private string <<EMPTY_NAME>>;

		// Token: 0x04000762 RID: 1890
		private bool <<EMPTY_NAME>>;
	}
}
