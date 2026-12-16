using System;
using Foxtable.WinForm;
using Microsoft.Web.WebView2.Core;

namespace Foxtable
{
	// Token: 0x020000E3 RID: 227
	public class ContentLoadingEventArgs : ControlEventArgs
	{
		// Token: 0x06000CB5 RID: 3253 RVA: 0x0005C959 File Offset: 0x0005AB59
		public ContentLoadingEventArgs(WebViewer A_0, Form A_1, CoreWebView2ContentLoadingEventArgs A_2) : base(A_0, A_1)
		{
			this.OO.__o. = A_2;
		}

		// Token: 0x17000212 RID: 530
		// (get) Token: 0x06000CB6 RID: 3254 RVA: 0x0005C96A File Offset: 0x0005AB6A
		public bool IsErrorPage
		{
			get
			{
				return this.OO.__o..IsErrorPage;
			}
		}

		// Token: 0x17000213 RID: 531
		// (get) Token: 0x06000CB7 RID: 3255 RVA: 0x0005C977 File Offset: 0x0005AB77
		public ulong NavigationId
		{
			get
			{
				return this.OO.__o..NavigationId;
			}
		}

		// Token: 0x040004E0 RID: 1248
		private CoreWebView2ContentLoadingEventArgs <<EMPTY_NAME>>;
	}
}
