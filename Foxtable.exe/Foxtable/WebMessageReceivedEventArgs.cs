using System;
using System.Collections.Generic;
using Foxtable.WinForm;
using Microsoft.Web.WebView2.Core;

namespace Foxtable
{
	// Token: 0x02000133 RID: 307
	public class WebMessageReceivedEventArgs : ControlEventArgs
	{
		// Token: 0x06000F60 RID: 3936 RVA: 0x00076ACE File Offset: 0x00074CCE
		public WebMessageReceivedEventArgs(WebViewer A_0, Form A_1, CoreWebView2WebMessageReceivedEventArgs A_2) : base(A_0, A_1)
		{
			this.o___O00._0___o. = A_2;
		}

		// Token: 0x17000288 RID: 648
		// (get) Token: 0x06000F61 RID: 3937 RVA: 0x00076ADF File Offset: 0x00074CDF
		public string Source
		{
			get
			{
				return this.o___O00._0___o..Source;
			}
		}

		// Token: 0x17000289 RID: 649
		// (get) Token: 0x06000F62 RID: 3938 RVA: 0x00076AEC File Offset: 0x00074CEC
		public string WebMessageAsJson
		{
			get
			{
				return this.o___O00._0___o..WebMessageAsJson;
			}
		}

		// Token: 0x1700028A RID: 650
		// (get) Token: 0x06000F63 RID: 3939 RVA: 0x00076AF9 File Offset: 0x00074CF9
		public IReadOnlyList<object> AdditionalObjects
		{
			get
			{
				return this.o___O00._0___o..AdditionalObjects;
			}
		}

		// Token: 0x06000F64 RID: 3940 RVA: 0x00076B06 File Offset: 0x00074D06
		public string TryGetWebMessageAsString()
		{
			return this.o___O00._0___o..TryGetWebMessageAsString();
		}

		// Token: 0x04000607 RID: 1543
		private CoreWebView2WebMessageReceivedEventArgs <<EMPTY_NAME>>;
	}
}
