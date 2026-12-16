using System;
using Foxtable.WinForm;
using Microsoft.Web.WebView2.Core;

namespace Foxtable
{
	// Token: 0x02000134 RID: 308
	public class WebResourceRequestedEventArgs : ControlEventArgs
	{
		// Token: 0x06000F65 RID: 3941 RVA: 0x00076B13 File Offset: 0x00074D13
		public WebResourceRequestedEventArgs(WebViewer A_0, Form A_1, CoreWebView2WebResourceRequestedEventArgs A_2) : base(A_0, A_1)
		{
			this.oOOo0___._. = A_2;
		}

		// Token: 0x1700028B RID: 651
		// (get) Token: 0x06000F66 RID: 3942 RVA: 0x00076B24 File Offset: 0x00074D24
		public CoreWebView2WebResourceRequest Request
		{
			get
			{
				return this.oOOo0___._..Request;
			}
		}

		// Token: 0x1700028C RID: 652
		// (get) Token: 0x06000F67 RID: 3943 RVA: 0x00076B31 File Offset: 0x00074D31
		public CoreWebView2WebResourceContext ResourceContext
		{
			get
			{
				return this.oOOo0___._..ResourceContext;
			}
		}

		// Token: 0x1700028D RID: 653
		// (get) Token: 0x06000F68 RID: 3944 RVA: 0x00076B3E File Offset: 0x00074D3E
		// (set) Token: 0x06000F69 RID: 3945 RVA: 0x00076B4B File Offset: 0x00074D4B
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

		// Token: 0x1700028E RID: 654
		// (get) Token: 0x06000F6A RID: 3946 RVA: 0x00076B59 File Offset: 0x00074D59
		public CoreWebView2WebResourceRequestSourceKinds RequestedSourceKind
		{
			get
			{
				return this.oOOo0___._..RequestedSourceKind;
			}
		}

		// Token: 0x06000F6B RID: 3947 RVA: 0x00076B66 File Offset: 0x00074D66
		public CoreWebView2Deferral GetDeferral()
		{
			return this.oOOo0___._..GetDeferral();
		}

		// Token: 0x04000608 RID: 1544
		private CoreWebView2WebResourceRequestedEventArgs <<EMPTY_NAME>>;
	}
}
