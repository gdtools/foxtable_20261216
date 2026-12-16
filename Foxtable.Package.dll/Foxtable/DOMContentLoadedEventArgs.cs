using System;
using Foxtable.WinForm;
using Microsoft.Web.WebView2.Core;

namespace Foxtable
{
	// Token: 0x020000E6 RID: 230
	public class DOMContentLoadedEventArgs : ControlEventArgs
	{
		// Token: 0x06000CC7 RID: 3271 RVA: 0x0005CAC1 File Offset: 0x0005ACC1
		public DOMContentLoadedEventArgs(WebViewer A_0, Form A_1, CoreWebView2DOMContentLoadedEventArgs A_2) : base(A_0, A_1)
		{
			this.o_oOo0o.O00oO. = A_2;
		}

		// Token: 0x1700021C RID: 540
		// (get) Token: 0x06000CC8 RID: 3272 RVA: 0x0005CAD2 File Offset: 0x0005ACD2
		public ulong NavigationId
		{
			get
			{
				return this.o_oOo0o.O00oO..NavigationId;
			}
		}

		// Token: 0x040004E7 RID: 1255
		private CoreWebView2DOMContentLoadedEventArgs <<EMPTY_NAME>>;
	}
}
