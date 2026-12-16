using System;
using Foxtable.WinForm;
using Microsoft.Web.WebView2.Core;

namespace Foxtable
{
	// Token: 0x02000128 RID: 296
	public class WebResourceResponseReceivedEventArgs : ControlEventArgs
	{
		// Token: 0x06000E66 RID: 3686 RVA: 0x0006173F File Offset: 0x0005F93F
		public WebResourceResponseReceivedEventArgs(WebViewer A_0, Form A_1, CoreWebView2WebResourceResponseReceivedEventArgs A_2) : base(A_0, A_1)
		{
			this.oOOo0___._. = A_2;
		}

		// Token: 0x1700028E RID: 654
		// (get) Token: 0x06000E67 RID: 3687 RVA: 0x00061750 File Offset: 0x0005F950
		public CoreWebView2WebResourceRequest Request
		{
			get
			{
				return this.oOOo0___._..Request;
			}
		}

		// Token: 0x1700028F RID: 655
		// (get) Token: 0x06000E68 RID: 3688 RVA: 0x0006175D File Offset: 0x0005F95D
		public CoreWebView2WebResourceResponseView Response
		{
			get
			{
				return this.oOOo0___._..Response;
			}
		}

		// Token: 0x04000595 RID: 1429
		private CoreWebView2WebResourceResponseReceivedEventArgs <<EMPTY_NAME>>;
	}
}
