using System;
using System.ComponentModel;

namespace Foxtable
{
	// Token: 0x02000256 RID: 598
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class ShowErrorMessageEventArgs
	{
		// Token: 0x06001C77 RID: 7287 RVA: 0x000C51ED File Offset: 0x000C33ED
		public ShowErrorMessageEventArgs(Exception A_0, string A_1)
		{
			this.Oo0o.0o_O. = A_0;
			this.Oo0o.0o_O. = A_1;
		}

		/// <summary>
		/// 设为True将禁止系统显示错误信息。
		/// </summary>
		// Token: 0x17000635 RID: 1589
		// (get) Token: 0x06001C78 RID: 7288 RVA: 0x000C5203 File Offset: 0x000C3403
		// (set) Token: 0x06001C79 RID: 7289 RVA: 0x000C520B File Offset: 0x000C340B
		public bool Cancel
		{
			get
			{
				return this.Oo0o.0o_O.;
			}
			set
			{
				this.Oo0o.0o_O. = value;
			}
		}

		/// <summary>
		/// 返回System.Exception
		/// </summary>
		// Token: 0x17000636 RID: 1590
		// (get) Token: 0x06001C7A RID: 7290 RVA: 0x000C5214 File Offset: 0x000C3414
		public Exception ex
		{
			get
			{
				return this.Oo0o.0o_O.;
			}
		}

		/// <summary>
		/// 返回发生错误的事件名称，如果错误发生在自定义函数中，则返回函数名
		/// </summary>
		// Token: 0x17000637 RID: 1591
		// (get) Token: 0x06001C7B RID: 7291 RVA: 0x000C521C File Offset: 0x000C341C
		public string Event
		{
			get
			{
				return this.Oo0o.0o_O.;
			}
		}

		/// <summary>
		/// 返回简明错误信息
		/// </summary>
		// Token: 0x17000638 RID: 1592
		// (get) Token: 0x06001C7C RID: 7292 RVA: 0x000C5224 File Offset: 0x000C3424
		public string Message1
		{
			get
			{
				return this.ex.Message;
			}
		}

		/// <summary>
		/// 返回详细错误信息
		/// </summary>
		// Token: 0x17000639 RID: 1593
		// (get) Token: 0x06001C7D RID: 7293 RVA: 0x000C5231 File Offset: 0x000C3431
		public string Message2
		{
			get
			{
				return this.ex.ToString();
			}
		}

		// Token: 0x04000C11 RID: 3089
		private Exception <<EMPTY_NAME>>;

		// Token: 0x04000C12 RID: 3090
		private string <<EMPTY_NAME>>;

		// Token: 0x04000C13 RID: 3091
		private bool <<EMPTY_NAME>>;
	}
}
