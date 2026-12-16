using System;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using System.Windows.Forms;
using o0_0Oo_0O.0o_O;

namespace Foxtable
{
	// Token: 0x0200010E RID: 270
	public class FolderBrowserDialogA
	{
		// Token: 0x06000E96 RID: 3734 RVA: 0x00074C03 File Offset: 0x00072E03
		public FolderBrowserDialogA()
		{
			this.oO.00Oo. = new FolderBrowserDialog();
		}

		// Token: 0x06000E97 RID: 3735 RVA: 0x00074C18 File Offset: 0x00072E18
		public Task<DialogResult> ShowDialog()
		{
			FolderBrowserDialogA.O_o0 o_o = default(FolderBrowserDialogA.O_o0);
			o_o.o._00o_OOO_. = this;
			o_o.o._00o_OOO_. = -1;
			o_o.o._00o_OOO_. = AsyncTaskMethodBuilder<DialogResult>.Create();
			o_o.o._00o_OOO_..Start<FolderBrowserDialogA.O_o0>(ref o_o);
			return o_o.o._00o_OOO_..Task;
		}

		// Token: 0x17000250 RID: 592
		// (get) Token: 0x06000E98 RID: 3736 RVA: 0x00074C63 File Offset: 0x00072E63
		// (set) Token: 0x06000E99 RID: 3737 RVA: 0x00074C70 File Offset: 0x00072E70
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

		// Token: 0x17000251 RID: 593
		// (get) Token: 0x06000E9A RID: 3738 RVA: 0x00074C7E File Offset: 0x00072E7E
		// (set) Token: 0x06000E9B RID: 3739 RVA: 0x00074C8B File Offset: 0x00072E8B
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

		// Token: 0x17000252 RID: 594
		// (get) Token: 0x06000E9C RID: 3740 RVA: 0x00074C99 File Offset: 0x00072E99
		// (set) Token: 0x06000E9D RID: 3741 RVA: 0x00074CA6 File Offset: 0x00072EA6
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

		// Token: 0x06000E9E RID: 3742 RVA: 0x00074CB4 File Offset: 0x00072EB4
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

		// Token: 0x040005A3 RID: 1443
		private FolderBrowserDialog <<EMPTY_NAME>>;

		// Token: 0x0200010F RID: 271
		[CompilerGenerated]
		internal sealed class o_0
		{
			// Token: 0x06000EA0 RID: 3744 RVA: 0x00074D01 File Offset: 0x00072F01
			internal void <<EMPTY_NAME>>()
			{
				this.oO.00Oo. = this.o._00o_OOO_..oO.00Oo..ShowDialog();
			}

			// Token: 0x040005A4 RID: 1444
			public DialogResult <<EMPTY_NAME>>;

			// Token: 0x040005A5 RID: 1445
			public FolderBrowserDialogA <<EMPTY_NAME>>;
		}
	}
}
