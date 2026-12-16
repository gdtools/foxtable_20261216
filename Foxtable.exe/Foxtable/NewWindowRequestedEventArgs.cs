using System;
using Foxtable.WinForm;
using Microsoft.Web.WebView2.Core;

namespace Foxtable
{
	// Token: 0x02000131 RID: 305
	public class NewWindowRequestedEventArgs : ControlEventArgs
	{
		// Token: 0x06000F53 RID: 3923 RVA: 0x00076A1B File Offset: 0x00074C1B
		public NewWindowRequestedEventArgs(WebViewer A_0, Form A_1, CoreWebView2NewWindowRequestedEventArgs A_2) : base(A_0, A_1)
		{
			this.O_.oo. = A_2;
		}

		// Token: 0x17000280 RID: 640
		// (get) Token: 0x06000F54 RID: 3924 RVA: 0x00076A2C File Offset: 0x00074C2C
		// (set) Token: 0x06000F55 RID: 3925 RVA: 0x00076A39 File Offset: 0x00074C39
		public bool Handled
		{
			get
			{
				return this.O_.oo..Handled;
			}
			set
			{
				this.O_.oo..Handled = value;
			}
		}

		// Token: 0x17000281 RID: 641
		// (get) Token: 0x06000F56 RID: 3926 RVA: 0x00076A47 File Offset: 0x00074C47
		public bool IsUserInitiated
		{
			get
			{
				return this.O_.oo..IsUserInitiated;
			}
		}

		// Token: 0x17000282 RID: 642
		// (get) Token: 0x06000F57 RID: 3927 RVA: 0x00076A54 File Offset: 0x00074C54
		// (set) Token: 0x06000F58 RID: 3928 RVA: 0x00076A61 File Offset: 0x00074C61
		public CoreWebView2 NewWindow
		{
			get
			{
				return this.O_.oo..NewWindow;
			}
			set
			{
				this.O_.oo..NewWindow = value;
			}
		}

		// Token: 0x17000283 RID: 643
		// (get) Token: 0x06000F59 RID: 3929 RVA: 0x00076A6F File Offset: 0x00074C6F
		public string Uri
		{
			get
			{
				return this.O_.oo..Uri;
			}
		}

		// Token: 0x17000284 RID: 644
		// (get) Token: 0x06000F5A RID: 3930 RVA: 0x00076A7C File Offset: 0x00074C7C
		public CoreWebView2WindowFeatures WindowFeatures
		{
			get
			{
				return this.O_.oo..WindowFeatures;
			}
		}

		// Token: 0x17000285 RID: 645
		// (get) Token: 0x06000F5B RID: 3931 RVA: 0x00076A89 File Offset: 0x00074C89
		public string Name
		{
			get
			{
				return this.O_.oo..Name;
			}
		}

		// Token: 0x17000286 RID: 646
		// (get) Token: 0x06000F5C RID: 3932 RVA: 0x00076A96 File Offset: 0x00074C96
		public CoreWebView2FrameInfo OriginalSourceFrameInfo
		{
			get
			{
				return this.O_.oo..OriginalSourceFrameInfo;
			}
		}

		// Token: 0x06000F5D RID: 3933 RVA: 0x00076AA3 File Offset: 0x00074CA3
		public CoreWebView2Deferral GetDeferral()
		{
			return this.O_.oo..GetDeferral();
		}

		// Token: 0x04000605 RID: 1541
		private CoreWebView2NewWindowRequestedEventArgs <<EMPTY_NAME>>;
	}
}
