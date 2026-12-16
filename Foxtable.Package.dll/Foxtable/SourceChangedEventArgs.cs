using System;
using Foxtable.WinForm;
using Microsoft.Web.WebView2.Core;

namespace Foxtable
{
	// Token: 0x02000125 RID: 293
	public class SourceChangedEventArgs : ControlEventArgs
	{
		// Token: 0x06000E58 RID: 3672 RVA: 0x0006167C File Offset: 0x0005F87C
		public SourceChangedEventArgs(WebViewer A_0, Form A_1, CoreWebView2SourceChangedEventArgs A_2) : base(A_0, A_1)
		{
			this.OO.__o_O_o0. = A_2;
		}

		// Token: 0x17000286 RID: 646
		// (get) Token: 0x06000E59 RID: 3673 RVA: 0x0006168D File Offset: 0x0005F88D
		public bool IsNewDocument
		{
			get
			{
				return this.OO.__o_O_o0..IsNewDocument;
			}
		}

		// Token: 0x04000592 RID: 1426
		private CoreWebView2SourceChangedEventArgs <<EMPTY_NAME>>;
	}
}
