using System;
using Foxtable.WinForm;
using Microsoft.Web.WebView2.Core;

namespace Foxtable
{
	// Token: 0x02000100 RID: 256
	public class ScriptDialogOpeningEventArgs : ControlEventArgs
	{
		// Token: 0x06000D87 RID: 3463 RVA: 0x0005F74E File Offset: 0x0005D94E
		public ScriptDialogOpeningEventArgs(WebViewer A_0, Form A_1, CoreWebView2ScriptDialogOpeningEventArgs A_2) : base(A_0, A_1)
		{
			this.OO__O_.ooO0_O. = A_2;
			this.oooo0.ooOo00. = A_0;
		}

		// Token: 0x06000D88 RID: 3464 RVA: 0x0005F766 File Offset: 0x0005D966
		public void Accept()
		{
			this.OO__O_.ooO0_O..Accept();
		}

		// Token: 0x06000D89 RID: 3465 RVA: 0x0005F773 File Offset: 0x0005D973
		public CoreWebView2Deferral GetDeferral()
		{
			return this.OO__O_.ooO0_O..GetDeferral();
		}

		// Token: 0x1700024A RID: 586
		// (get) Token: 0x06000D8A RID: 3466 RVA: 0x0005F780 File Offset: 0x0005D980
		public string DefaultText
		{
			get
			{
				return this.OO__O_.ooO0_O..DefaultText;
			}
		}

		// Token: 0x1700024B RID: 587
		// (get) Token: 0x06000D8B RID: 3467 RVA: 0x0005F78D File Offset: 0x0005D98D
		public CoreWebView2ScriptDialogKind Kind
		{
			get
			{
				return this.OO__O_.ooO0_O..Kind;
			}
		}

		// Token: 0x1700024C RID: 588
		// (get) Token: 0x06000D8C RID: 3468 RVA: 0x0005F79A File Offset: 0x0005D99A
		public string Message
		{
			get
			{
				return this.OO__O_.ooO0_O..Message;
			}
		}

		// Token: 0x1700024D RID: 589
		// (get) Token: 0x06000D8D RID: 3469 RVA: 0x0005F7A7 File Offset: 0x0005D9A7
		// (set) Token: 0x06000D8E RID: 3470 RVA: 0x0005F7B4 File Offset: 0x0005D9B4
		public string ResultText
		{
			get
			{
				return this.OO__O_.ooO0_O..ResultText;
			}
			set
			{
				this.OO__O_.ooO0_O..ResultText = value;
			}
		}

		// Token: 0x1700024E RID: 590
		// (get) Token: 0x06000D8F RID: 3471 RVA: 0x0005F7C2 File Offset: 0x0005D9C2
		public string Uri
		{
			get
			{
				return this.OO__O_.ooO0_O..Uri;
			}
		}

		// Token: 0x0400052D RID: 1325
		private CoreWebView2ScriptDialogOpeningEventArgs <<EMPTY_NAME>>;

		// Token: 0x0400052E RID: 1326
		private WebViewer <<EMPTY_NAME>>;
	}
}
