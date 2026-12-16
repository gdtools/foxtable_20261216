using System;
using Foxtable.WinForm;
using Microsoft.Web.WebView2.Core;

namespace Foxtable
{
	// Token: 0x02000132 RID: 306
	public class SourceChangedEventArgs : ControlEventArgs
	{
		// Token: 0x06000F5E RID: 3934 RVA: 0x00076AB0 File Offset: 0x00074CB0
		public SourceChangedEventArgs(WebViewer A_0, Form A_1, CoreWebView2SourceChangedEventArgs A_2) : base(A_0, A_1)
		{
			this.OO.__o_O_o0. = A_2;
		}

		// Token: 0x17000287 RID: 647
		// (get) Token: 0x06000F5F RID: 3935 RVA: 0x00076AC1 File Offset: 0x00074CC1
		public bool IsNewDocument
		{
			get
			{
				return this.OO.__o_O_o0..IsNewDocument;
			}
		}

		// Token: 0x04000606 RID: 1542
		private CoreWebView2SourceChangedEventArgs <<EMPTY_NAME>>;
	}
}
