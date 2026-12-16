using System;
using Foxtable.WinForm;
using Microsoft.Web.WebView2.Core;

namespace Foxtable
{
	// Token: 0x02000130 RID: 304
	public class NavigationStartingEventArgs : ControlEventArgs
	{
		// Token: 0x06000F48 RID: 3912 RVA: 0x00076986 File Offset: 0x00074B86
		public NavigationStartingEventArgs(WebViewer A_0, Form A_1, CoreWebView2NavigationStartingEventArgs A_2) : base(A_0, A_1)
		{
			this.OO.0_OOO_o. = A_2;
		}

		// Token: 0x17000278 RID: 632
		// (get) Token: 0x06000F49 RID: 3913 RVA: 0x00076997 File Offset: 0x00074B97
		// (set) Token: 0x06000F4A RID: 3914 RVA: 0x000769A4 File Offset: 0x00074BA4
		public virtual bool Cancel
		{
			get
			{
				return this.OO.0_OOO_o..Cancel;
			}
			set
			{
				this.OO.0_OOO_o..Cancel = true;
			}
		}

		// Token: 0x17000279 RID: 633
		// (get) Token: 0x06000F4B RID: 3915 RVA: 0x000769B2 File Offset: 0x00074BB2
		public bool IsRedirected
		{
			get
			{
				return this.OO.0_OOO_o..IsRedirected;
			}
		}

		// Token: 0x1700027A RID: 634
		// (get) Token: 0x06000F4C RID: 3916 RVA: 0x000769BF File Offset: 0x00074BBF
		public bool IsUserInitiated
		{
			get
			{
				return this.OO.0_OOO_o..IsUserInitiated;
			}
		}

		// Token: 0x1700027B RID: 635
		// (get) Token: 0x06000F4D RID: 3917 RVA: 0x000769CC File Offset: 0x00074BCC
		public ulong NavigationId
		{
			get
			{
				return this.OO.0_OOO_o..NavigationId;
			}
		}

		// Token: 0x1700027C RID: 636
		// (get) Token: 0x06000F4E RID: 3918 RVA: 0x000769D9 File Offset: 0x00074BD9
		public CoreWebView2HttpRequestHeaders RequestHeaders
		{
			get
			{
				return this.OO.0_OOO_o..RequestHeaders;
			}
		}

		// Token: 0x1700027D RID: 637
		// (get) Token: 0x06000F4F RID: 3919 RVA: 0x000769E6 File Offset: 0x00074BE6
		public string Uri
		{
			get
			{
				return this.OO.0_OOO_o..Uri;
			}
		}

		// Token: 0x1700027E RID: 638
		// (get) Token: 0x06000F50 RID: 3920 RVA: 0x000769F3 File Offset: 0x00074BF3
		// (set) Token: 0x06000F51 RID: 3921 RVA: 0x00076A00 File Offset: 0x00074C00
		public string AdditionalAllowedFrameAncestors
		{
			get
			{
				return this.OO.0_OOO_o..AdditionalAllowedFrameAncestors;
			}
			set
			{
				this.OO.0_OOO_o..AdditionalAllowedFrameAncestors = value;
			}
		}

		// Token: 0x1700027F RID: 639
		// (get) Token: 0x06000F52 RID: 3922 RVA: 0x00076A0E File Offset: 0x00074C0E
		public CoreWebView2NavigationKind NavigationKind
		{
			get
			{
				return this.OO.0_OOO_o..NavigationKind;
			}
		}

		// Token: 0x04000604 RID: 1540
		private CoreWebView2NavigationStartingEventArgs <<EMPTY_NAME>>;
	}
}
