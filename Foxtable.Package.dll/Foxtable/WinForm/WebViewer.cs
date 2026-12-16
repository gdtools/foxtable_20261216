using System;
using System.Runtime.InteropServices;

namespace Foxtable.WinForm
{
	// Token: 0x020004EF RID: 1263
	[ComVisible(true)]
	public class WebViewer : Control
	{
		// Token: 0x060050FC RID: 20732 RVA: 0x00219FE5 File Offset: 0x002181E5
		internal WebViewer(WebViewer A_0) : base(A_0, ControlTypeEnum.WebViewer)
		{
			this.oo00o0O.o. = A_0;
		}

		// Token: 0x17001263 RID: 4707
		// (get) Token: 0x060050FD RID: 20733 RVA: 0x00219FF7 File Offset: 0x002181F7
		public WebViewer WebViewer
		{
			get
			{
				return this.oo00o0O.o.;
			}
		}

		// Token: 0x17001264 RID: 4708
		// (get) Token: 0x060050FE RID: 20734 RVA: 0x00219FFF File Offset: 0x002181FF
		// (set) Token: 0x060050FF RID: 20735 RVA: 0x0021A00C File Offset: 0x0021820C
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

		// Token: 0x17001265 RID: 4709
		// (get) Token: 0x06005100 RID: 20736 RVA: 0x0021A01A File Offset: 0x0021821A
		// (set) Token: 0x06005101 RID: 20737 RVA: 0x0021A027 File Offset: 0x00218227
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

		// Token: 0x17001266 RID: 4710
		// (get) Token: 0x06005102 RID: 20738 RVA: 0x0021A035 File Offset: 0x00218235
		// (set) Token: 0x06005103 RID: 20739 RVA: 0x0021A042 File Offset: 0x00218242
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

		// Token: 0x17001267 RID: 4711
		// (get) Token: 0x06005104 RID: 20740 RVA: 0x0021A050 File Offset: 0x00218250
		// (set) Token: 0x06005105 RID: 20741 RVA: 0x0021A05D File Offset: 0x0021825D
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

		// Token: 0x040021BD RID: 8637
		private WebViewer <<EMPTY_NAME>>;
	}
}
