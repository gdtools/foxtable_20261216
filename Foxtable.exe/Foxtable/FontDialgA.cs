using System;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using System.Windows.Forms;
using o0_0Oo_0O.0o_O;

namespace Foxtable
{
	// Token: 0x02000114 RID: 276
	public class FontDialgA : FontDialog
	{
		// Token: 0x06000EB3 RID: 3763 RVA: 0x0007516C File Offset: 0x0007336C
		public new Task<DialogResult> ShowDialog()
		{
			FontDialgA.oO_o oO_o = default(FontDialgA.oO_o);
			oO_o.OO__00.o0o_00O. = this;
			oO_o.o0.Ooo00o_0O_. = -1;
			oO_o.o0.Ooo00o_0O_. = AsyncTaskMethodBuilder<DialogResult>.Create();
			oO_o.o0.Ooo00o_0O_..Start<FontDialgA.oO_o>(ref oO_o);
			return oO_o.o0.Ooo00o_0O_..Task;
		}

		// Token: 0x06000EB4 RID: 3764 RVA: 0x000751B8 File Offset: 0x000733B8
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

		// Token: 0x02000115 RID: 277
		[CompilerGenerated]
		internal sealed class o_o0
		{
			// Token: 0x06000EB6 RID: 3766 RVA: 0x00075205 File Offset: 0x00073405
			internal void <<EMPTY_NAME>>()
			{
				this.o0.Ooo00o_0O_. = this.o0.Ooo00o_0O_..ShowDialog();
			}

			// Token: 0x040005B6 RID: 1462
			public DialogResult <<EMPTY_NAME>>;

			// Token: 0x040005B7 RID: 1463
			public FontDialgA <<EMPTY_NAME>>;
		}
	}
}
