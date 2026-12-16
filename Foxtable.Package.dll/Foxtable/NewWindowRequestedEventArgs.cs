using System;
using Foxtable.WinForm;
using Microsoft.Web.WebView2.Core;

namespace Foxtable
{
	// Token: 0x02000124 RID: 292
	public class NewWindowRequestedEventArgs : ControlEventArgs
	{
		// Token: 0x06000E4D RID: 3661 RVA: 0x000615E7 File Offset: 0x0005F7E7
		public NewWindowRequestedEventArgs(WebViewer A_0, Form A_1, CoreWebView2NewWindowRequestedEventArgs A_2) : base(A_0, A_1)
		{
			this.O_.oo. = A_2;
		}

		// Token: 0x1700027F RID: 639
		// (get) Token: 0x06000E4E RID: 3662 RVA: 0x000615F8 File Offset: 0x0005F7F8
		// (set) Token: 0x06000E4F RID: 3663 RVA: 0x00061605 File Offset: 0x0005F805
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

		// Token: 0x17000280 RID: 640
		// (get) Token: 0x06000E50 RID: 3664 RVA: 0x00061613 File Offset: 0x0005F813
		public bool IsUserInitiated
		{
			get
			{
				return this.O_.oo..IsUserInitiated;
			}
		}

		// Token: 0x17000281 RID: 641
		// (get) Token: 0x06000E51 RID: 3665 RVA: 0x00061620 File Offset: 0x0005F820
		// (set) Token: 0x06000E52 RID: 3666 RVA: 0x0006162D File Offset: 0x0005F82D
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

		// Token: 0x17000282 RID: 642
		// (get) Token: 0x06000E53 RID: 3667 RVA: 0x0006163B File Offset: 0x0005F83B
		public string Uri
		{
			get
			{
				return this.O_.oo..Uri;
			}
		}

		// Token: 0x17000283 RID: 643
		// (get) Token: 0x06000E54 RID: 3668 RVA: 0x00061648 File Offset: 0x0005F848
		public CoreWebView2WindowFeatures WindowFeatures
		{
			get
			{
				return this.O_.oo..WindowFeatures;
			}
		}

		// Token: 0x17000284 RID: 644
		// (get) Token: 0x06000E55 RID: 3669 RVA: 0x00061655 File Offset: 0x0005F855
		public string Name
		{
			get
			{
				return this.O_.oo..Name;
			}
		}

		// Token: 0x17000285 RID: 645
		// (get) Token: 0x06000E56 RID: 3670 RVA: 0x00061662 File Offset: 0x0005F862
		public CoreWebView2FrameInfo OriginalSourceFrameInfo
		{
			get
			{
				return this.O_.oo..OriginalSourceFrameInfo;
			}
		}

		// Token: 0x06000E57 RID: 3671 RVA: 0x0006166F File Offset: 0x0005F86F
		public CoreWebView2Deferral GetDeferral()
		{
			return this.O_.oo..GetDeferral();
		}

		// Token: 0x04000591 RID: 1425
		private CoreWebView2NewWindowRequestedEventArgs <<EMPTY_NAME>>;
	}
}
