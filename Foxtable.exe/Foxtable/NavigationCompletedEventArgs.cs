using System;
using Foxtable.WinForm;
using Microsoft.Web.WebView2.Core;

namespace Foxtable
{
	// Token: 0x0200012F RID: 303
	public class NavigationCompletedEventArgs : ControlEventArgs
	{
		// Token: 0x06000F43 RID: 3907 RVA: 0x00076941 File Offset: 0x00074B41
		public NavigationCompletedEventArgs(WebViewer A_0, Form A_1, CoreWebView2NavigationCompletedEventArgs A_2) : base(A_0, A_1)
		{
			this.O_0_O0._o. = A_2;
		}

		// Token: 0x17000274 RID: 628
		// (get) Token: 0x06000F44 RID: 3908 RVA: 0x00076952 File Offset: 0x00074B52
		public bool IsSuccess
		{
			get
			{
				return this.O_0_O0._o..IsSuccess;
			}
		}

		// Token: 0x17000275 RID: 629
		// (get) Token: 0x06000F45 RID: 3909 RVA: 0x0007695F File Offset: 0x00074B5F
		public ulong NavigationId
		{
			get
			{
				return this.O_0_O0._o..NavigationId;
			}
		}

		// Token: 0x17000276 RID: 630
		// (get) Token: 0x06000F46 RID: 3910 RVA: 0x0007696C File Offset: 0x00074B6C
		public CoreWebView2WebErrorStatus WebErrorStatus
		{
			get
			{
				return this.O_0_O0._o..WebErrorStatus;
			}
		}

		// Token: 0x17000277 RID: 631
		// (get) Token: 0x06000F47 RID: 3911 RVA: 0x00076979 File Offset: 0x00074B79
		public int HttpStatusCode
		{
			get
			{
				return this.O_0_O0._o..HttpStatusCode;
			}
		}

		// Token: 0x04000603 RID: 1539
		private CoreWebView2NavigationCompletedEventArgs <<EMPTY_NAME>>;
	}
}
