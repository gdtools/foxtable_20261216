using System;
using Foxtable.WinForm;
using Microsoft.Web.WebView2.Core;

namespace Foxtable
{
	// Token: 0x020000F5 RID: 245
	public class DownloadStateChangedEventArgs : ControlEventArgs
	{
		// Token: 0x06000D4B RID: 3403 RVA: 0x0005F0E5 File Offset: 0x0005D2E5
		public DownloadStateChangedEventArgs(WebViewer A_0, Form A_1, CoreWebView2DownloadOperation A_2) : base(A_0, A_1)
		{
			this.oo_0Oo0.o0O. = A_2;
		}

		// Token: 0x1700023E RID: 574
		// (get) Token: 0x06000D4C RID: 3404 RVA: 0x0005F0F6 File Offset: 0x0005D2F6
		public string ResultFilePath
		{
			get
			{
				return this.oo_0Oo0.o0O..ResultFilePath;
			}
		}

		// Token: 0x1700023F RID: 575
		// (get) Token: 0x06000D4D RID: 3405 RVA: 0x0005F103 File Offset: 0x0005D303
		public string Uri
		{
			get
			{
				return this.oo_0Oo0.o0O..Uri;
			}
		}

		// Token: 0x17000240 RID: 576
		// (get) Token: 0x06000D4E RID: 3406 RVA: 0x0005F110 File Offset: 0x0005D310
		public string MimeType
		{
			get
			{
				return this.oo_0Oo0.o0O..MimeType;
			}
		}

		// Token: 0x17000241 RID: 577
		// (get) Token: 0x06000D4F RID: 3407 RVA: 0x0005F11D File Offset: 0x0005D31D
		public CoreWebView2DownloadState State
		{
			get
			{
				return this.oo_0Oo0.o0O..State;
			}
		}

		// Token: 0x17000242 RID: 578
		// (get) Token: 0x06000D50 RID: 3408 RVA: 0x0005F12A File Offset: 0x0005D32A
		public long BytesReceived
		{
			get
			{
				return this.oo_0Oo0.o0O..BytesReceived;
			}
		}

		// Token: 0x17000243 RID: 579
		// (get) Token: 0x06000D51 RID: 3409 RVA: 0x0005F137 File Offset: 0x0005D337
		public bool CanResume
		{
			get
			{
				return this.oo_0Oo0.o0O..CanResume;
			}
		}

		// Token: 0x17000244 RID: 580
		// (get) Token: 0x06000D52 RID: 3410 RVA: 0x0005F144 File Offset: 0x0005D344
		public ulong TotalBytesToReceive
		{
			get
			{
				ulong result;
				if (this.oo_0Oo0.o0O..TotalBytesToReceive != null)
				{
					result = this.oo_0Oo0.o0O..TotalBytesToReceive.Value;
				}
				else
				{
					result = ulong.MaxValue;
				}
				return result;
			}
		}

		// Token: 0x17000245 RID: 581
		// (get) Token: 0x06000D53 RID: 3411 RVA: 0x0005F180 File Offset: 0x0005D380
		public CoreWebView2DownloadOperation DownloadOperation
		{
			get
			{
				return this.oo_0Oo0.o0O.;
			}
		}

		// Token: 0x0400051A RID: 1306
		private CoreWebView2DownloadOperation <<EMPTY_NAME>>;
	}
}
