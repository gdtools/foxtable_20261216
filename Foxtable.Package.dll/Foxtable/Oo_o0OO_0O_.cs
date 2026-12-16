using System;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using C1.Win.C1Input;

namespace Foxtable
{
	// Token: 0x0200007A RID: 122
	internal class Oo_o0OO_0O_ : C1NumericEdit
	{
		// Token: 0x06000414 RID: 1044 RVA: 0x0000E9D0 File Offset: 0x0000CBD0
		[CompilerGenerated]
		private virtual DropDownCalculator <<EMPTY_NAME>>()
		{
			return this.O_.__.;
		}

		// Token: 0x06000415 RID: 1045 RVA: 0x0000E9D8 File Offset: 0x0000CBD8
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		private virtual void <<EMPTY_NAME>>(DropDownCalculator A_0)
		{
			this.O_.__. = A_0;
		}

		// Token: 0x06000416 RID: 1046 RVA: 0x0000E9E4 File Offset: 0x0000CBE4
		public Oo_o0OO_0O_()
		{
			base.DropDownOpened += this.O_.__.;
			base.KeyDown += this.O_.__.;
			this.O_.__.((DropDownCalculator)this.DropDownForm);
			base.VisualStyle = VisualStyle.System;
			base.EmptyAsNull = true;
			base.ErrorInfo.ShowErrorMessage = false;
			base.ImeMode = ImeMode.Close;
			base.InitialSelection = InitialSelectionEnum.SelectAll;
		}

		// Token: 0x06000417 RID: 1047 RVA: 0x0000EA55 File Offset: 0x0000CC55
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			this.DropDownForm.Owner = null;
		}

		// Token: 0x06000418 RID: 1048 RVA: 0x0000EA64 File Offset: 0x0000CC64
		private void <<EMPTY_NAME>>(object A_0, KeyEventArgs A_1)
		{
			if (A_1.KeyCode == Keys.Down)
			{
				if (base.Parent is oO0__0Oo0 && ((oO0__0Oo0)base.Parent).FinishEditing())
				{
					SendKeys.Send("{DOWN}");
					return;
				}
			}
			else if (A_1.KeyCode == Keys.Up && base.Parent is oO0__0Oo0 && ((oO0__0Oo0)base.Parent).FinishEditing())
			{
				SendKeys.Send("{UP}");
			}
		}

		// Token: 0x040000DB RID: 219
		[CompilerGenerated]
		private DropDownCalculator <<EMPTY_NAME>>;
	}
}
