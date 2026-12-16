using System;
using Foxtable.WinForm;
using Microsoft.Web.WebView2.Core;

namespace Foxtable
{
	// Token: 0x02000122 RID: 290
	public class NavigationCompletedEventArgs : ControlEventArgs
	{
		// Token: 0x06000E3D RID: 3645 RVA: 0x0006150D File Offset: 0x0005F70D
		public NavigationCompletedEventArgs(WebViewer A_0, Form A_1, CoreWebView2NavigationCompletedEventArgs A_2) : base(A_0, A_1)
		{
			this.O_0_O0._o. = A_2;
		}

		// Token: 0x17000273 RID: 627
		// (get) Token: 0x06000E3E RID: 3646 RVA: 0x0006151E File Offset: 0x0005F71E
		public bool IsSuccess
		{
			get
			{
				return this.O_0_O0._o..IsSuccess;
			}
		}

		// Token: 0x17000274 RID: 628
		// (get) Token: 0x06000E3F RID: 3647 RVA: 0x0006152B File Offset: 0x0005F72B
		public ulong NavigationId
		{
			get
			{
				return this.O_0_O0._o..NavigationId;
			}
		}

		// Token: 0x17000275 RID: 629
		// (get) Token: 0x06000E40 RID: 3648 RVA: 0x00061538 File Offset: 0x0005F738
		public CoreWebView2WebErrorStatus WebErrorStatus
		{
			get
			{
				return this.O_0_O0._o..WebErrorStatus;
			}
		}

		// Token: 0x17000276 RID: 630
		// (get) Token: 0x06000E41 RID: 3649 RVA: 0x00061545 File Offset: 0x0005F745
		public int HttpStatusCode
		{
			get
			{
				return this.O_0_O0._o..HttpStatusCode;
			}
		}

		// Token: 0x0400058F RID: 1423
		private CoreWebView2NavigationCompletedEventArgs <<EMPTY_NAME>>;
	}
}
