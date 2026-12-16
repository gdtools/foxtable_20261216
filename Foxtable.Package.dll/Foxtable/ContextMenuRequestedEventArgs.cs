using System;
using System.Collections.Generic;
using System.Drawing;
using Foxtable.WinForm;
using Microsoft.Web.WebView2.Core;

namespace Foxtable
{
	// Token: 0x020000E5 RID: 229
	public class ContextMenuRequestedEventArgs : ControlEventArgs
	{
		// Token: 0x06000CBD RID: 3261 RVA: 0x0005CA0A File Offset: 0x0005AC0A
		public ContextMenuRequestedEventArgs(WebViewer A_0, Form A_1, CoreWebView2ContextMenuRequestedEventArgs A_2) : base(A_0, A_1)
		{
			this.ooo0.O0o. = A_2;
			this.ooo0.O0o. = A_0;
		}

		// Token: 0x17000217 RID: 535
		// (get) Token: 0x06000CBE RID: 3262 RVA: 0x0005CA22 File Offset: 0x0005AC22
		public CoreWebView2ContextMenuTarget ContextMenuTarget
		{
			get
			{
				return this.ooo0.O0o..ContextMenuTarget;
			}
		}

		// Token: 0x06000CBF RID: 3263 RVA: 0x0005CA30 File Offset: 0x0005AC30
		public object GetElementInfo()
		{
			return this.ooo0.O0o..GetElementInfoFromPoint(this.Location.X, this.Location.Y);
		}

		// Token: 0x17000218 RID: 536
		// (get) Token: 0x06000CC0 RID: 3264 RVA: 0x0005CA64 File Offset: 0x0005AC64
		// (set) Token: 0x06000CC1 RID: 3265 RVA: 0x0005CA71 File Offset: 0x0005AC71
		public bool Handled
		{
			get
			{
				return this.ooo0.O0o..Handled;
			}
			set
			{
				this.ooo0.O0o..Handled = value;
			}
		}

		// Token: 0x17000219 RID: 537
		// (get) Token: 0x06000CC2 RID: 3266 RVA: 0x0005CA7F File Offset: 0x0005AC7F
		public Point Location
		{
			get
			{
				return this.ooo0.O0o..Location;
			}
		}

		// Token: 0x1700021A RID: 538
		// (get) Token: 0x06000CC3 RID: 3267 RVA: 0x0005CA8C File Offset: 0x0005AC8C
		public IList<CoreWebView2ContextMenuItem> MenuItems
		{
			get
			{
				return this.ooo0.O0o..MenuItems;
			}
		}

		// Token: 0x1700021B RID: 539
		// (get) Token: 0x06000CC4 RID: 3268 RVA: 0x0005CA99 File Offset: 0x0005AC99
		// (set) Token: 0x06000CC5 RID: 3269 RVA: 0x0005CAA6 File Offset: 0x0005ACA6
		public int SelectedCommandId
		{
			get
			{
				return this.ooo0.O0o..SelectedCommandId;
			}
			set
			{
				this.ooo0.O0o..SelectedCommandId = value;
			}
		}

		// Token: 0x06000CC6 RID: 3270 RVA: 0x0005CAB4 File Offset: 0x0005ACB4
		public CoreWebView2Deferral GetDeferral()
		{
			return this.ooo0.O0o..GetDeferral();
		}

		// Token: 0x040004E5 RID: 1253
		private CoreWebView2ContextMenuRequestedEventArgs <<EMPTY_NAME>>;

		// Token: 0x040004E6 RID: 1254
		private WebViewer <<EMPTY_NAME>>;
	}
}
