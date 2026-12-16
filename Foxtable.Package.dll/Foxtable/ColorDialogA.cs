using System;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using System.Windows.Forms;
using o0_0Oo_0O.0o_O;

namespace Foxtable
{
	// Token: 0x020000F9 RID: 249
	public class ColorDialogA : ColorDialog
	{
		// Token: 0x06000D74 RID: 3444 RVA: 0x0005F2E8 File Offset: 0x0005D4E8
		public new Task<DialogResult> ShowDialog()
		{
			ColorDialogA.Oo0O0o oo0O0o = default(ColorDialogA.Oo0O0o);
			oo0O0o.Oo_O0.0_0O0. = this;
			oo0O0o.O00o0O.OO0o. = -1;
			oo0O0o.O00o0O.OO0o. = AsyncTaskMethodBuilder<DialogResult>.Create();
			oo0O0o.O00o0O.OO0o..Start<ColorDialogA.Oo0O0o>(ref oo0O0o);
			return oo0O0o.O00o0O.OO0o..Task;
		}

		// Token: 0x06000D75 RID: 3445 RVA: 0x0005F334 File Offset: 0x0005D534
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

		// Token: 0x020000FA RID: 250
		[CompilerGenerated]
		internal sealed class OO00
		{
			// Token: 0x06000D77 RID: 3447 RVA: 0x0005F381 File Offset: 0x0005D581
			internal void <<EMPTY_NAME>>()
			{
				this.O00o0O.OO0o. = this.O00o0O.OO0o..ShowDialog();
			}

			// Token: 0x0400051C RID: 1308
			public DialogResult <<EMPTY_NAME>>;

			// Token: 0x0400051D RID: 1309
			public ColorDialogA <<EMPTY_NAME>>;
		}
	}
}
