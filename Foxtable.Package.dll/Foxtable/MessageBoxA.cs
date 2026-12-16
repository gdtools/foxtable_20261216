using System;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.VisualBasic.CompilerServices;
using o0_0Oo_0O.0o_O;

namespace Foxtable
{
	// Token: 0x0200010D RID: 269
	public class MessageBoxA
	{
		// Token: 0x06000DBF RID: 3519 RVA: 0x00060230 File Offset: 0x0005E430
		public static Task<DialogResult> Show(params object[] args)
		{
			MessageBoxA.O0OO o0OO = default(MessageBoxA.O0OO);
			o0OO.oO_o0_.o_. = args;
			o0OO.oO_o0_.o_. = -1;
			o0OO.oO_o0_.o_. = AsyncTaskMethodBuilder<DialogResult>.Create();
			o0OO.oO_o0_.o_..Start<MessageBoxA.O0OO>(ref o0OO);
			return o0OO.oO_o0_.o_..Task;
		}

		// Token: 0x06000DC0 RID: 3520 RVA: 0x0006027C File Offset: 0x0005E47C
		private static DialogResult <<EMPTY_NAME>>(params object[] A_0)
		{
			DialogResult result;
			if (A_0.Length == 1)
			{
				result = MessageBox.Show(Conversions.ToString(A_0[0]));
			}
			else if (A_0.Length == 2)
			{
				result = MessageBox.Show(Conversions.ToString(A_0[0]), Conversions.ToString(A_0[1]));
			}
			else if (A_0.Length == 3)
			{
				MessageBoxButtons buttons = (MessageBoxButtons)Conversions.ToInteger(A_0[2]);
				result = MessageBox.Show(Conversions.ToString(A_0[0]), Conversions.ToString(A_0[1]), buttons);
			}
			else if (A_0.Length == 4)
			{
				MessageBoxButtons buttons2 = (MessageBoxButtons)Conversions.ToInteger(A_0[2]);
				MessageBoxIcon icon = (MessageBoxIcon)Conversions.ToInteger(A_0[3]);
				result = MessageBox.Show(Conversions.ToString(A_0[0]), Conversions.ToString(A_0[1]), buttons2, icon);
			}
			return result;
		}

		// Token: 0x0200010E RID: 270
		[CompilerGenerated]
		internal sealed class OoOO0_o0OO0OO
		{
			// Token: 0x06000DC2 RID: 3522 RVA: 0x0006031E File Offset: 0x0005E51E
			internal void <<EMPTY_NAME>>()
			{
				this.oo00OOOooo_.o. = MessageBoxA.oo00OOOooo_.o.(this.oo00OOOooo_.o..oo00OOOooo_.o.);
			}

			// Token: 0x04000552 RID: 1362
			public DialogResult <<EMPTY_NAME>>;

			// Token: 0x04000553 RID: 1363
			public MessageBoxA.O__0OOoO0o_O <<EMPTY_NAME>>;
		}

		// Token: 0x0200010F RID: 271
		[CompilerGenerated]
		internal sealed class O__0OOoO0o_O
		{
			// Token: 0x06000DC4 RID: 3524 RVA: 0x00060340 File Offset: 0x0005E540
			internal DialogResult <<EMPTY_NAME>>()
			{
				MessageBoxA.OoOO0_o0OO0OO ooOO0_o0OO0OO = new MessageBoxA.OoOO0_o0OO0OO();
				ooOO0_o0OO0OO.oo00OOOooo_.o. = this;
				ooOO0_o0OO0OO.oo00OOOooo_.o. = DialogResult.Cancel;
				if (OO_00oOO.BaseMainForm != null)
				{
					OO_00oOO.BaseMainForm.Invoke(new $UNNAMED_TYPE$(ooOO0_o0OO0OO.oo00OOOooo_.o.));
				}
				return ooOO0_o0OO0OO.oo00OOOooo_.o.;
			}

			// Token: 0x04000554 RID: 1364
			public object[] <<EMPTY_NAME>>;
		}
	}
}
