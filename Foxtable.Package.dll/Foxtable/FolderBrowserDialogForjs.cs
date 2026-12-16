using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using Microsoft.VisualBasic.CompilerServices;
using Newtonsoft.Json;
using o0_0Oo_0O.0o_O;

namespace Foxtable
{
	// Token: 0x02000104 RID: 260
	[EditorBrowsable(EditorBrowsableState.Never)]
	[ComVisible(true)]
	public class FolderBrowserDialogForjs
	{
		// Token: 0x06000D9D RID: 3485 RVA: 0x0005F9CA File Offset: 0x0005DBCA
		public FolderBrowserDialogForjs(WebViewer A_0)
		{
			this.OOo.00Oooo. = null;
			this.OOo.00Oooo. = null;
			this.OOo.00Oooo. = A_0;
		}

		// Token: 0x17000252 RID: 594
		// (get) Token: 0x06000D9E RID: 3486 RVA: 0x0005F9E7 File Offset: 0x0005DBE7
		// (set) Token: 0x06000D9F RID: 3487 RVA: 0x0005F9EF File Offset: 0x0005DBEF
		public string CallBack { get; set; }

		// Token: 0x06000DA0 RID: 3488 RVA: 0x0005F9F8 File Offset: 0x0005DBF8
		public void ShowDialog()
		{
			FolderBrowserDialogForjs.o0oO o0oO = default(FolderBrowserDialogForjs.o0oO);
			o0oO.o0.Ooo00o_0O_. = this;
			o0oO.OOo.00Oooo. = -1;
			o0oO.OOo.00Oooo. = AsyncVoidMethodBuilder.Create();
			o0oO.OOo.00Oooo..Start<FolderBrowserDialogForjs.o0oO>(ref o0oO);
		}

		// Token: 0x17000253 RID: 595
		// (get) Token: 0x06000DA1 RID: 3489 RVA: 0x0005FA37 File Offset: 0x0005DC37
		// (set) Token: 0x06000DA2 RID: 3490 RVA: 0x0005FA3F File Offset: 0x0005DC3F
		public string Description
		{
			get
			{
				return this.o0oO.O.;
			}
			set
			{
				this.o0oO.O. = value;
			}
		}

		// Token: 0x17000254 RID: 596
		// (get) Token: 0x06000DA3 RID: 3491 RVA: 0x0005FA48 File Offset: 0x0005DC48
		// (set) Token: 0x06000DA4 RID: 3492 RVA: 0x0005FA50 File Offset: 0x0005DC50
		public string SelectedPath
		{
			get
			{
				return this.oo0o.0O_O_O0o.;
			}
			set
			{
				this.oo0o.0O_O_O0o. = value;
			}
		}

		// Token: 0x17000255 RID: 597
		// (get) Token: 0x06000DA5 RID: 3493 RVA: 0x0005FA59 File Offset: 0x0005DC59
		// (set) Token: 0x06000DA6 RID: 3494 RVA: 0x0005FA61 File Offset: 0x0005DC61
		public bool ShowNewFolderButton
		{
			get
			{
				return this.O_._000o.;
			}
			set
			{
				this.O_._000o. = value;
			}
		}

		// Token: 0x06000DA7 RID: 3495 RVA: 0x0005FA6C File Offset: 0x0005DC6C
		[CompilerGenerated]
		private void <<EMPTY_NAME>>()
		{
			FolderBrowserDialogForjs.oooOo__o0 oooOo__o = new FolderBrowserDialogForjs.oooOo__o0();
			oooOo__o.OOo.00Oooo. = this;
			oooOo__o.OOo.00Oooo. = DialogResult.Cancel;
			if (OO_00oOO.BaseMainForm != null)
			{
				OO_00oOO.BaseMainForm.Invoke(new $UNNAMED_TYPE$(oooOo__o.OOo.00Oooo.));
			}
		}

		// Token: 0x04000536 RID: 1334
		private FolderBrowserDialog <<EMPTY_NAME>>;

		// Token: 0x04000537 RID: 1335
		private WebViewer <<EMPTY_NAME>>;

		// Token: 0x04000538 RID: 1336
		[CompilerGenerated]
		private string <<EMPTY_NAME>>;

		// Token: 0x04000539 RID: 1337
		private string <<EMPTY_NAME>>;

		// Token: 0x0400053A RID: 1338
		private string <<EMPTY_NAME>>;

		// Token: 0x0400053B RID: 1339
		private bool <<EMPTY_NAME>>;

		// Token: 0x02000105 RID: 261
		[CompilerGenerated]
		internal sealed class oooOo__o0
		{
			// Token: 0x06000DA9 RID: 3497 RVA: 0x0005FAB4 File Offset: 0x0005DCB4
			internal void <<EMPTY_NAME>>()
			{
				this.OOo.00Oooo..OOo.00Oooo. = new FolderBrowserDialog();
				if (!string.IsNullOrEmpty(this.OOo.00Oooo..Description))
				{
					this.OOo.00Oooo..OOo.00Oooo..Description = this.OOo.00Oooo..Description;
				}
				if (!string.IsNullOrEmpty(this.OOo.00Oooo..SelectedPath))
				{
					this.OOo.00Oooo..OOo.00Oooo..SelectedPath = this.OOo.00Oooo..SelectedPath;
				}
				this.OOo.00Oooo..OOo.00Oooo..ShowNewFolderButton = this.OOo.00Oooo..ShowNewFolderButton;
				this.OOo.00Oooo. = this.OOo.00Oooo..OOo.00Oooo..ShowDialog(OO_00oOO.BaseMainForm);
				if (this.OOo.00Oooo. == DialogResult.OK && Operators.CompareString(this.OOo.00Oooo..CallBack, "", true) > 0)
				{
					this.OOo.00Oooo..SelectedPath = JsonConvert.ToString(this.OOo.00Oooo..OOo.00Oooo..SelectedPath);
					string script = string.Format("{0}({1})", this.OOo.00Oooo..CallBack, this.OOo.00Oooo..SelectedPath);
					this.OOo.00Oooo..OOo.00Oooo..ExecuteScriptAsync(script);
				}
				else if (Operators.CompareString(this.OOo.00Oooo..CallBack, "", true) > 0)
				{
					string script2 = string.Format("{0}()", this.OOo.00Oooo..CallBack);
					this.OOo.00Oooo..OOo.00Oooo..ExecuteScriptAsync(script2);
				}
				this.OOo.00Oooo..OOo.00Oooo..Dispose();
			}

			// Token: 0x0400053C RID: 1340
			public DialogResult <<EMPTY_NAME>>;

			// Token: 0x0400053D RID: 1341
			public FolderBrowserDialogForjs <<EMPTY_NAME>>;
		}
	}
}
