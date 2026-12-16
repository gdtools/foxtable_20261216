using System;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using System.Windows.Forms;
using o0_0Oo_0O.0o_O;

namespace Foxtable
{
	// Token: 0x02000106 RID: 262
	public class ColorDialogA : ColorDialog
	{
		// Token: 0x06000E7A RID: 3706 RVA: 0x0007471C File Offset: 0x0007291C
		public new Task<DialogResult> ShowDialog()
		{
			ColorDialogA.Oo0O0o oo0O0o = default(ColorDialogA.Oo0O0o);
			oo0O0o.Oo_O0.0_0O0. = this;
			oo0O0o.O00o0O.OO0o. = -1;
			oo0O0o.O00o0O.OO0o. = AsyncTaskMethodBuilder<DialogResult>.Create();
			oo0O0o.O00o0O.OO0o..Start<ColorDialogA.Oo0O0o>(ref oo0O0o);
			return oo0O0o.O00o0O.OO0o..Task;
		}

		// Token: 0x06000E7B RID: 3707 RVA: 0x00074768 File Offset: 0x00072968
		[CompilerGenerated]
		private DialogResult <<EMPTY_NAME>>()
		{
			ColorDialogA.OO00 oo = new ColorDialogA.OO00();
			oo.O00o0O.OO0o. = this;
			oo.O00o0O.OO0o. = DialogResult.Cancel;
			if (OO_00oOO.BaseMainForm != null)
			{
				OO_00oOO.BaseMainForm.Invoke(new $UNNAMED_TYPE$(oo.O00o0O.OO0o.));
			}
			return oo.O00o0O.OO0o.;
		}

		// Token: 0x02000107 RID: 263
		[CompilerGenerated]
		internal sealed class OO00
		{
			// Token: 0x06000E7D RID: 3709 RVA: 0x000747B5 File Offset: 0x000729B5
			internal void <<EMPTY_NAME>>()
			{
				this.O00o0O.OO0o. = this.O00o0O.OO0o..ShowDialog();
			}

			// Token: 0x04000590 RID: 1424
			public DialogResult <<EMPTY_NAME>>;

			// Token: 0x04000591 RID: 1425
			public ColorDialogA <<EMPTY_NAME>>;
		}
	}
}
