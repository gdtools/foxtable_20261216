using System;
using System.Runtime.InteropServices;

namespace Foxtable.WinForm
{
	// Token: 0x02000502 RID: 1282
	[ComVisible(true)]
	public class WebViewer : Control
	{
		// Token: 0x060053E6 RID: 21478 RVA: 0x00256E9D File Offset: 0x0025509D
		internal WebViewer(WebViewer A_0) : base(A_0, ControlTypeEnum.WebViewer)
		{
			this.oo00o0O.o. = A_0;
		}

		// Token: 0x17001268 RID: 4712
		// (get) Token: 0x060053E7 RID: 21479 RVA: 0x00256EAF File Offset: 0x002550AF
		public WebViewer WebViewer
		{
			get
			{
				return this.oo00o0O.o.;
			}
		}

		// Token: 0x17001269 RID: 4713
		// (get) Token: 0x060053E8 RID: 21480 RVA: 0x00256EB7 File Offset: 0x002550B7
		// (set) Token: 0x060053E9 RID: 21481 RVA: 0x00256EC4 File Offset: 0x002550C4
		public bool AreDevToolsEnabled
		{
			get
			{
				return this.oo00o0O.o..AreDevToolsEnabled;
			}
			set
			{
				this.oo00o0O.o..AreDevToolsEnabled = value;
			}
		}

		// Token: 0x1700126A RID: 4714
		// (get) Token: 0x060053EA RID: 21482 RVA: 0x00256ED2 File Offset: 0x002550D2
		// (set) Token: 0x060053EB RID: 21483 RVA: 0x00256EDF File Offset: 0x002550DF
		public bool AreSaveAsEnabled
		{
			get
			{
				return this.oo00o0O.o..AreSaveAsEnabled;
			}
			set
			{
				this.oo00o0O.o..AreSaveAsEnabled = value;
			}
		}

		// Token: 0x1700126B RID: 4715
		// (get) Token: 0x060053EC RID: 21484 RVA: 0x00256EED File Offset: 0x002550ED
		// (set) Token: 0x060053ED RID: 21485 RVA: 0x00256EFA File Offset: 0x002550FA
		public bool AreDefaultContextMenusEnabled
		{
			get
			{
				return this.oo00o0O.o..AreDefaultContextMenusEnabled;
			}
			set
			{
				this.oo00o0O.o..AreDefaultContextMenusEnabled = value;
			}
		}

		// Token: 0x1700126C RID: 4716
		// (get) Token: 0x060053EE RID: 21486 RVA: 0x00256F08 File Offset: 0x00255108
		// (set) Token: 0x060053EF RID: 21487 RVA: 0x00256F15 File Offset: 0x00255115
		public bool AreBrowserAcceleratorKeysEnabled
		{
			get
			{
				return this.oo00o0O.o..AreBrowserAcceleratorKeysEnabled;
			}
			set
			{
				this.oo00o0O.o..AreBrowserAcceleratorKeysEnabled = value;
			}
		}

		// Token: 0x040022AF RID: 8879
		private WebViewer <<EMPTY_NAME>>;
	}
}
