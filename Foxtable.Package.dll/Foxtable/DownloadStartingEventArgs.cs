using System;
using Foxtable.WinForm;
using Microsoft.Web.WebView2.Core;

namespace Foxtable
{
	// Token: 0x020000F4 RID: 244
	public class DownloadStartingEventArgs : ControlEventArgs
	{
		// Token: 0x06000D3F RID: 3391 RVA: 0x0005EFFE File Offset: 0x0005D1FE
		public DownloadStartingEventArgs(WebViewer A_0, Form A_1, CoreWebView2DownloadStartingEventArgs A_2) : base(A_0, A_1)
		{
			this.o_o000.O_. = A_2;
		}

		// Token: 0x17000237 RID: 567
		// (get) Token: 0x06000D40 RID: 3392 RVA: 0x0005F00F File Offset: 0x0005D20F
		// (set) Token: 0x06000D41 RID: 3393 RVA: 0x0005F01C File Offset: 0x0005D21C
		public virtual bool Cancel
		{
			get
			{
				return this.o_o000.O_..Cancel;
			}
			set
			{
				this.o_o000.O_..Cancel = value;
			}
		}

		// Token: 0x17000238 RID: 568
		// (get) Token: 0x06000D42 RID: 3394 RVA: 0x0005F02A File Offset: 0x0005D22A
		// (set) Token: 0x06000D43 RID: 3395 RVA: 0x0005F037 File Offset: 0x0005D237
		public bool Handled
		{
			get
			{
				return this.o_o000.O_..Handled;
			}
			set
			{
				this.o_o000.O_..Handled = true;
			}
		}

		// Token: 0x17000239 RID: 569
		// (get) Token: 0x06000D44 RID: 3396 RVA: 0x0005F045 File Offset: 0x0005D245
		// (set) Token: 0x06000D45 RID: 3397 RVA: 0x0005F052 File Offset: 0x0005D252
		public string ResultFilePath
		{
			get
			{
				return this.o_o000.O_..ResultFilePath;
			}
			set
			{
				this.o_o000.O_..ResultFilePath = value;
			}
		}

		// Token: 0x1700023A RID: 570
		// (get) Token: 0x06000D46 RID: 3398 RVA: 0x0005F060 File Offset: 0x0005D260
		public CoreWebView2DownloadOperation DownloadOperation
		{
			get
			{
				return this.o_o000.O_..DownloadOperation;
			}
		}

		// Token: 0x1700023B RID: 571
		// (get) Token: 0x06000D47 RID: 3399 RVA: 0x0005F06D File Offset: 0x0005D26D
		public string Uri
		{
			get
			{
				return this.o_o000.O_..DownloadOperation.Uri;
			}
		}

		// Token: 0x1700023C RID: 572
		// (get) Token: 0x06000D48 RID: 3400 RVA: 0x0005F080 File Offset: 0x0005D280
		public ulong TotalBytesToReceive
		{
			get
			{
				ulong result;
				if (this.o_o000.O_..DownloadOperation.TotalBytesToReceive != null)
				{
					result = this.o_o000.O_..DownloadOperation.TotalBytesToReceive.Value;
				}
				else
				{
					result = ulong.MaxValue;
				}
				return result;
			}
		}

		// Token: 0x1700023D RID: 573
		// (get) Token: 0x06000D49 RID: 3401 RVA: 0x0005F0C6 File Offset: 0x0005D2C6
		public string MimeType
		{
			get
			{
				return this.o_o000.O_..DownloadOperation.MimeType;
			}
		}

		// Token: 0x06000D4A RID: 3402 RVA: 0x0005F0D8 File Offset: 0x0005D2D8
		public CoreWebView2Deferral GetDeferral()
		{
			return this.o_o000.O_..GetDeferral();
		}

		// Token: 0x04000519 RID: 1305
		private CoreWebView2DownloadStartingEventArgs <<EMPTY_NAME>>;
	}
}
