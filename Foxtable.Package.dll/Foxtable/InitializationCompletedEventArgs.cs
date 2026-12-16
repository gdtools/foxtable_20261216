using System;
using Foxtable.WinForm;
using Microsoft.Web.WebView2.Core;

namespace Foxtable
{
	// Token: 0x020000F6 RID: 246
	public class InitializationCompletedEventArgs : ControlEventArgs
	{
		// Token: 0x06000D54 RID: 3412 RVA: 0x0005F188 File Offset: 0x0005D388
		public InitializationCompletedEventArgs(WebViewer A_0, Form A_1, CoreWebView2InitializationCompletedEventArgs A_2) : base(A_0, A_1)
		{
			this.oO.O00. = A_2;
		}

		// Token: 0x17000246 RID: 582
		// (get) Token: 0x06000D55 RID: 3413 RVA: 0x0005F199 File Offset: 0x0005D399
		public bool IsSuccess
		{
			get
			{
				return this.oO.O00..IsSuccess;
			}
		}

		// Token: 0x17000247 RID: 583
		// (get) Token: 0x06000D56 RID: 3414 RVA: 0x0005F1A6 File Offset: 0x0005D3A6
		public Exception InitializationException
		{
			get
			{
				return this.oO.O00..InitializationException;
			}
		}

		// Token: 0x0400051B RID: 1307
		private CoreWebView2InitializationCompletedEventArgs <<EMPTY_NAME>>;
	}
}
