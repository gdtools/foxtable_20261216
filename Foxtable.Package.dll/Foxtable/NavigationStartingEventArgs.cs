using System;
using Foxtable.WinForm;
using Microsoft.Web.WebView2.Core;

namespace Foxtable
{
	// Token: 0x02000123 RID: 291
	public class NavigationStartingEventArgs : ControlEventArgs
	{
		// Token: 0x06000E42 RID: 3650 RVA: 0x00061552 File Offset: 0x0005F752
		public NavigationStartingEventArgs(WebViewer A_0, Form A_1, CoreWebView2NavigationStartingEventArgs A_2) : base(A_0, A_1)
		{
			this.OO.0_OOO_o. = A_2;
		}

		// Token: 0x17000277 RID: 631
		// (get) Token: 0x06000E43 RID: 3651 RVA: 0x00061563 File Offset: 0x0005F763
		// (set) Token: 0x06000E44 RID: 3652 RVA: 0x00061570 File Offset: 0x0005F770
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

		// Token: 0x17000278 RID: 632
		// (get) Token: 0x06000E45 RID: 3653 RVA: 0x0006157E File Offset: 0x0005F77E
		public bool IsRedirected
		{
			get
			{
				return this.OO.0_OOO_o..IsRedirected;
			}
		}

		// Token: 0x17000279 RID: 633
		// (get) Token: 0x06000E46 RID: 3654 RVA: 0x0006158B File Offset: 0x0005F78B
		public bool IsUserInitiated
		{
			get
			{
				return this.OO.0_OOO_o..IsUserInitiated;
			}
		}

		// Token: 0x1700027A RID: 634
		// (get) Token: 0x06000E47 RID: 3655 RVA: 0x00061598 File Offset: 0x0005F798
		public ulong NavigationId
		{
			get
			{
				return this.OO.0_OOO_o..NavigationId;
			}
		}

		// Token: 0x1700027B RID: 635
		// (get) Token: 0x06000E48 RID: 3656 RVA: 0x000615A5 File Offset: 0x0005F7A5
		public CoreWebView2HttpRequestHeaders RequestHeaders
		{
			get
			{
				return this.OO.0_OOO_o..RequestHeaders;
			}
		}

		// Token: 0x1700027C RID: 636
		// (get) Token: 0x06000E49 RID: 3657 RVA: 0x000615B2 File Offset: 0x0005F7B2
		public string Uri
		{
			get
			{
				return this.OO.0_OOO_o..Uri;
			}
		}

		// Token: 0x1700027D RID: 637
		// (get) Token: 0x06000E4A RID: 3658 RVA: 0x000615BF File Offset: 0x0005F7BF
		// (set) Token: 0x06000E4B RID: 3659 RVA: 0x000615CC File Offset: 0x0005F7CC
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

		// Token: 0x1700027E RID: 638
		// (get) Token: 0x06000E4C RID: 3660 RVA: 0x000615DA File Offset: 0x0005F7DA
		public CoreWebView2NavigationKind NavigationKind
		{
			get
			{
				return this.OO.0_OOO_o..NavigationKind;
			}
		}

		// Token: 0x04000590 RID: 1424
		private CoreWebView2NavigationStartingEventArgs <<EMPTY_NAME>>;
	}
}
