using System;
using Foxtable.WinForm;
using Microsoft.Web.WebView2.Core;

namespace Foxtable
{
	// Token: 0x02000127 RID: 295
	public class WebResourceRequestedEventArgs : ControlEventArgs
	{
		// Token: 0x06000E5F RID: 3679 RVA: 0x000616DF File Offset: 0x0005F8DF
		public WebResourceRequestedEventArgs(WebViewer A_0, Form A_1, CoreWebView2WebResourceRequestedEventArgs A_2) : base(A_0, A_1)
		{
			this.oOOo0___._. = A_2;
		}

		// Token: 0x1700028A RID: 650
		// (get) Token: 0x06000E60 RID: 3680 RVA: 0x000616F0 File Offset: 0x0005F8F0
		public CoreWebView2WebResourceRequest Request
		{
			get
			{
				return this.oOOo0___._..Request;
			}
		}

		// Token: 0x1700028B RID: 651
		// (get) Token: 0x06000E61 RID: 3681 RVA: 0x000616FD File Offset: 0x0005F8FD
		public CoreWebView2WebResourceContext ResourceContext
		{
			get
			{
				return this.oOOo0___._..ResourceContext;
			}
		}

		// Token: 0x1700028C RID: 652
		// (get) Token: 0x06000E62 RID: 3682 RVA: 0x0006170A File Offset: 0x0005F90A
		// (set) Token: 0x06000E63 RID: 3683 RVA: 0x00061717 File Offset: 0x0005F917
		public CoreWebView2WebResourceResponse Response
		{
			get
			{
				return this.oOOo0___._..Response;
			}
			set
			{
				this.oOOo0___._..Response = value;
			}
		}

		// Token: 0x1700028D RID: 653
		// (get) Token: 0x06000E64 RID: 3684 RVA: 0x00061725 File Offset: 0x0005F925
		public CoreWebView2WebResourceRequestSourceKinds RequestedSourceKind
		{
			get
			{
				return this.oOOo0___._..RequestedSourceKind;
			}
		}

		// Token: 0x06000E65 RID: 3685 RVA: 0x00061732 File Offset: 0x0005F932
		public CoreWebView2Deferral GetDeferral()
		{
			return this.oOOo0___._..GetDeferral();
		}

		// Token: 0x04000594 RID: 1428
		private CoreWebView2WebResourceRequestedEventArgs <<EMPTY_NAME>>;
	}
}
