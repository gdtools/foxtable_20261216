using System;
using System.Collections.Generic;
using Foxtable.WinForm;
using Microsoft.Web.WebView2.Core;

namespace Foxtable
{
	// Token: 0x02000126 RID: 294
	public class WebMessageReceivedEventArgs : ControlEventArgs
	{
		// Token: 0x06000E5A RID: 3674 RVA: 0x0006169A File Offset: 0x0005F89A
		public WebMessageReceivedEventArgs(WebViewer A_0, Form A_1, CoreWebView2WebMessageReceivedEventArgs A_2) : base(A_0, A_1)
		{
			this.o___O00._0___o. = A_2;
		}

		// Token: 0x17000287 RID: 647
		// (get) Token: 0x06000E5B RID: 3675 RVA: 0x000616AB File Offset: 0x0005F8AB
		public string Source
		{
			get
			{
				return this.o___O00._0___o..Source;
			}
		}

		// Token: 0x17000288 RID: 648
		// (get) Token: 0x06000E5C RID: 3676 RVA: 0x000616B8 File Offset: 0x0005F8B8
		public string WebMessageAsJson
		{
			get
			{
				return this.o___O00._0___o..WebMessageAsJson;
			}
		}

		// Token: 0x17000289 RID: 649
		// (get) Token: 0x06000E5D RID: 3677 RVA: 0x000616C5 File Offset: 0x0005F8C5
		public IReadOnlyList<object> AdditionalObjects
		{
			get
			{
				return this.o___O00._0___o..AdditionalObjects;
			}
		}

		// Token: 0x06000E5E RID: 3678 RVA: 0x000616D2 File Offset: 0x0005F8D2
		public string TryGetWebMessageAsString()
		{
			return this.o___O00._0___o..TryGetWebMessageAsString();
		}

		// Token: 0x04000593 RID: 1427
		private CoreWebView2WebMessageReceivedEventArgs <<EMPTY_NAME>>;
	}
}
