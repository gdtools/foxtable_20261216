using System;
using System.ComponentModel;

namespace Foxtable
{
	// Token: 0x02000190 RID: 400
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class OpenQQMenuEventArgs
	{
		// Token: 0x0600131C RID: 4892 RVA: 0x00083D92 File Offset: 0x00081F92
		public OpenQQMenuEventArgs(string A_0, string A_1, int A_2, string A_3, DateTime A_4)
		{
			this.OO0OO.____. = A_0;
			this.O._0_00oo. = A_1;
			this.OO0OO.____. = A_2;
			this.O__.__0_0Oo_0. = A_3;
			this.OO0OO.____. = A_4;
		}

		/// <summary>
		/// 字符型，返回内置聊天窗口当前选定用户名
		/// </summary>
		// Token: 0x170003DE RID: 990
		// (get) Token: 0x0600131D RID: 4893 RVA: 0x00083DBF File Offset: 0x00081FBF
		public string BuddyName
		{
			get
			{
				return this.OO0OO.____.;
			}
		}

		/// <summary>
		/// 字符型，返回内置聊天窗口当前选定的消息内容
		/// </summary>
		// Token: 0x170003DF RID: 991
		// (get) Token: 0x0600131E RID: 4894 RVA: 0x00083DC7 File Offset: 0x00081FC7
		public string Content
		{
			get
			{
				return this.O._0_00oo.;
			}
		}

		/// <summary>
		/// 整数型，返回内置聊天窗口单签选定的消息类型
		/// </summary>
		// Token: 0x170003E0 RID: 992
		// (get) Token: 0x0600131F RID: 4895 RVA: 0x00083DCF File Offset: 0x00081FCF
		public int ContentType
		{
			get
			{
				return this.OO0OO.____.;
			}
		}

		/// <summary>
		/// 返回内置聊天窗口当前选定消息的发送者的名称
		/// </summary>
		// Token: 0x170003E1 RID: 993
		// (get) Token: 0x06001320 RID: 4896 RVA: 0x00083DD7 File Offset: 0x00081FD7
		public string Sender
		{
			get
			{
				return this.O__.__0_0Oo_0.;
			}
		}

		/// <summary>
		/// 日期时间型，返回内置聊天窗口当前选定消息的发送时间
		/// </summary>
		// Token: 0x170003E2 RID: 994
		// (get) Token: 0x06001321 RID: 4897 RVA: 0x00083DDF File Offset: 0x00081FDF
		public DateTime Sendtime
		{
			get
			{
				return this.OO0OO.____.;
			}
		}

		// Token: 0x04000767 RID: 1895
		private string <<EMPTY_NAME>>;

		// Token: 0x04000768 RID: 1896
		private string <<EMPTY_NAME>>;

		// Token: 0x04000769 RID: 1897
		private int <<EMPTY_NAME>>;

		// Token: 0x0400076A RID: 1898
		private string <<EMPTY_NAME>>;

		// Token: 0x0400076B RID: 1899
		private DateTime <<EMPTY_NAME>>;
	}
}
