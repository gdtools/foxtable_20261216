using System;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using System.Windows.Forms;
using o0_0Oo_0O.0o_O;

namespace Foxtable
{
	// Token: 0x02000101 RID: 257
	public class FolderBrowserDialogA
	{
		// Token: 0x06000D90 RID: 3472 RVA: 0x0005F7CF File Offset: 0x0005D9CF
		public FolderBrowserDialogA()
		{
			this.oO.00Oo. = new FolderBrowserDialog();
		}

		// Token: 0x06000D91 RID: 3473 RVA: 0x0005F7E4 File Offset: 0x0005D9E4
		public Task<DialogResult> ShowDialog()
		{
			FolderBrowserDialogA.O_o0 o_o = default(FolderBrowserDialogA.O_o0);
			o_o.o._00o_OOO_. = this;
			o_o.o._00o_OOO_. = -1;
			o_o.o._00o_OOO_. = AsyncTaskMethodBuilder<DialogResult>.Create();
			o_o.o._00o_OOO_..Start<FolderBrowserDialogA.O_o0>(ref o_o);
			return o_o.o._00o_OOO_..Task;
		}

		// Token: 0x1700024F RID: 591
		// (get) Token: 0x06000D92 RID: 3474 RVA: 0x0005F82F File Offset: 0x0005DA2F
		// (set) Token: 0x06000D93 RID: 3475 RVA: 0x0005F83C File Offset: 0x0005DA3C
		public string Description
		{
			get
			{
				return this.oO.00Oo..Description;
			}
			set
			{
				this.oO.00Oo..Description = value;
			}
		}

		// Token: 0x17000250 RID: 592
		// (get) Token: 0x06000D94 RID: 3476 RVA: 0x0005F84A File Offset: 0x0005DA4A
		// (set) Token: 0x06000D95 RID: 3477 RVA: 0x0005F857 File Offset: 0x0005DA57
		public string SelectedPath
		{
			get
			{
				return this.oO.00Oo..SelectedPath;
			}
			set
			{
				this.oO.00Oo..SelectedPath = value;
			}
		}

		// Token: 0x17000251 RID: 593
		// (get) Token: 0x06000D96 RID: 3478 RVA: 0x0005F865 File Offset: 0x0005DA65
		// (set) Token: 0x06000D97 RID: 3479 RVA: 0x0005F872 File Offset: 0x0005DA72
		public bool ShowNewFolderButton
		{
			get
			{
				return this.oO.00Oo..ShowNewFolderButton;
			}
			set
			{
				this.oO.00Oo..ShowNewFolderButton = value;
			}
		}

		// Token: 0x06000D98 RID: 3480 RVA: 0x0005F880 File Offset: 0x0005DA80
		[CompilerGenerated]
		private DialogResult <<EMPTY_NAME>>()
		{
			FolderBrowserDialogA.o_0 o_ = new FolderBrowserDialogA.o_0();
			o_.o._00o_OOO_. = this;
			o_.oO.00Oo. = DialogResult.Cancel;
			if (OO_00oOO.BaseMainForm != null)
			{
				OO_00oOO.BaseMainForm.Invoke(new $UNNAMED_TYPE$(o_.oO.00Oo.));
			}
			return o_.oO.00Oo.;
		}

		// Token: 0x0400052F RID: 1327
		private FolderBrowserDialog <<EMPTY_NAME>>;

		// Token: 0x02000102 RID: 258
		[CompilerGenerated]
		internal sealed class o_0
		{
			// Token: 0x06000D9A RID: 3482 RVA: 0x0005F8CD File Offset: 0x0005DACD
			internal void <<EMPTY_NAME>>()
			{
				this.oO.00Oo. = this.o._00o_OOO_..oO.00Oo..ShowDialog();
			}

			// Token: 0x04000530 RID: 1328
			public DialogResult <<EMPTY_NAME>>;

			// Token: 0x04000531 RID: 1329
			public FolderBrowserDialogA <<EMPTY_NAME>>;
		}
	}
}
