using System;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using System.Windows.Forms;
using o0_0Oo_0O.0o_O;

namespace Foxtable
{
	// Token: 0x02000107 RID: 263
	public class FontDialgA : FontDialog
	{
		// Token: 0x06000DAD RID: 3501 RVA: 0x0005FD38 File Offset: 0x0005DF38
		public new Task<DialogResult> ShowDialog()
		{
			FontDialgA.oO_o oO_o = default(FontDialgA.oO_o);
			oO_o.OO__00.o0o_00O. = this;
			oO_o.o0.Ooo00o_0O_. = -1;
			oO_o.o0.Ooo00o_0O_. = AsyncTaskMethodBuilder<DialogResult>.Create();
			oO_o.o0.Ooo00o_0O_..Start<FontDialgA.oO_o>(ref oO_o);
			return oO_o.o0.Ooo00o_0O_..Task;
		}

		// Token: 0x06000DAE RID: 3502 RVA: 0x0005FD84 File Offset: 0x0005DF84
		[CompilerGenerated]
		private DialogResult <<EMPTY_NAME>>()
		{
			FontDialgA.o_o0 o_o = new FontDialgA.o_o0();
			o_o.o0.Ooo00o_0O_. = this;
			o_o.o0.Ooo00o_0O_. = DialogResult.Cancel;
			if (OO_00oOO.BaseMainForm != null)
			{
				OO_00oOO.BaseMainForm.Invoke(new $UNNAMED_TYPE$(o_o.o0.Ooo00o_0O_.));
			}
			return o_o.o0.Ooo00o_0O_.;
		}

		// Token: 0x02000108 RID: 264
		[CompilerGenerated]
		internal sealed class o_o0
		{
			// Token: 0x06000DB0 RID: 3504 RVA: 0x0005FDD1 File Offset: 0x0005DFD1
			internal void <<EMPTY_NAME>>()
			{
				this.o0.Ooo00o_0O_. = this.o0.Ooo00o_0O_..ShowDialog();
			}

			// Token: 0x04000542 RID: 1346
			public DialogResult <<EMPTY_NAME>>;

			// Token: 0x04000543 RID: 1347
			public FontDialgA <<EMPTY_NAME>>;
		}
	}
}
