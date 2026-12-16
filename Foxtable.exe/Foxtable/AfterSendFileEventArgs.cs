using System;
using System.ComponentModel;

namespace Foxtable
{
	// Token: 0x0200018F RID: 399
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class AfterSendFileEventArgs
	{
		// Token: 0x06001316 RID: 4886 RVA: 0x00083D4C File Offset: 0x00081F4C
		public AfterSendFileEventArgs(string A_0, string A_1, bool A_2)
		{
			this.o0.ooo_. = A_0;
			this.oOO_.O_. = A_1;
			this.o0.ooo_. = A_2;
		}

		/// <summary>
		/// 如果是向服务器发送，可以通过此属性获取此文件在服务器对应的文件名
		/// </summary>
		// Token: 0x170003DA RID: 986
		// (get) Token: 0x06001317 RID: 4887 RVA: 0x00083D69 File Offset: 0x00081F69
		// (set) Token: 0x06001318 RID: 4888 RVA: 0x00083D71 File Offset: 0x00081F71
		public string ServerFileName
		{
			get
			{
				return this.o0_.oo00OO0.;
			}
			internal set
			{
				this.o0_.oo00OO0. = value;
			}
		}

		/// <summary>
		/// 如果发送成功，返回True，否则返回False
		/// </summary>
		// Token: 0x170003DB RID: 987
		// (get) Token: 0x06001319 RID: 4889 RVA: 0x00083D7A File Offset: 0x00081F7A
		public bool Success
		{
			get
			{
				return this.o0.ooo_.;
			}
		}

		/// <summary>
		/// 返回接收方名称，如果是向服务器发送，则返回空
		/// </summary>
		// Token: 0x170003DC RID: 988
		// (get) Token: 0x0600131A RID: 4890 RVA: 0x00083D82 File Offset: 0x00081F82
		public string UserName
		{
			get
			{
				return this.o0.ooo_.;
			}
		}

		/// <summary>
		/// 返回发送的文件名，含路径
		/// </summary>
		// Token: 0x170003DD RID: 989
		// (get) Token: 0x0600131B RID: 4891 RVA: 0x00083D8A File Offset: 0x00081F8A
		public string FileName
		{
			get
			{
				return this.oOO_.O_.;
			}
		}

		// Token: 0x04000763 RID: 1891
		private string <<EMPTY_NAME>>;

		// Token: 0x04000764 RID: 1892
		private string <<EMPTY_NAME>>;

		// Token: 0x04000765 RID: 1893
		private bool <<EMPTY_NAME>>;

		// Token: 0x04000766 RID: 1894
		private string <<EMPTY_NAME>>;
	}
}
