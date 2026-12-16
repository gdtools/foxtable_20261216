using System;
using Foxtable.WinForm;
using Microsoft.Web.WebView2.Core;

namespace Foxtable
{
	// Token: 0x02000135 RID: 309
	public class WebResourceResponseReceivedEventArgs : ControlEventArgs
	{
		// Token: 0x06000F6C RID: 3948 RVA: 0x00076B73 File Offset: 0x00074D73
		public WebResourceResponseReceivedEventArgs(WebViewer A_0, Form A_1, CoreWebView2WebResourceResponseReceivedEventArgs A_2) : base(A_0, A_1)
		{
			this.oOOo0___._. = A_2;
		}

		// Token: 0x1700028F RID: 655
		// (get) Token: 0x06000F6D RID: 3949 RVA: 0x00076B84 File Offset: 0x00074D84
		public CoreWebView2WebResourceRequest Request
		{
			get
			{
				return this.oOOo0___._..Request;
			}
		}

		// Token: 0x17000290 RID: 656
		// (get) Token: 0x06000F6E RID: 3950 RVA: 0x00076B91 File Offset: 0x00074D91
		public CoreWebView2WebResourceResponseView Response
		{
			get
			{
				return this.oOOo0___._..Response;
			}
		}

		// Token: 0x04000609 RID: 1545
		private CoreWebView2WebResourceResponseReceivedEventArgs <<EMPTY_NAME>>;
	}
}
