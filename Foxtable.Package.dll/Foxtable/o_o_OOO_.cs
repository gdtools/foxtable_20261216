using System;
using System.Windows.Forms;
using C1.Win.C1Input;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x02000075 RID: 117
	internal class o_o_OOO_ : C1TextBox
	{
		// Token: 0x06000406 RID: 1030 RVA: 0x0000E188 File Offset: 0x0000C388
		public o_o_OOO_()
		{
			base.KeyDown += this.o_o__o_0.0.;
			base.PreviewKeyDown += this.o_o__o_0.0.;
			base.VisualStyle = VisualStyle.System;
			this.DataType = typeof(DateTime);
			base.FormatType = FormatTypeEnum.CustomFormat;
			base.CustomFormat = "HH:mm:ss";
			base.EmptyAsNull = true;
			this.DateTimeInput = false;
			base.MaskInfo.ShowLiterals = ShowLiteralsEnum.WhenPrevFilled;
			base.MaskInfo.EmptyAsNull = true;
			base.MaskInfo.EditMask = "00:00:00";
			base.ErrorInfo.ShowErrorMessage = false;
			base.ImeMode = ImeMode.Close;
		}

		// Token: 0x06000407 RID: 1031 RVA: 0x0000E234 File Offset: 0x0000C434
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
			else if (A_1.KeyCode == Keys.Up)
			{
				if (base.Parent is oO0__0Oo0 && ((oO0__0Oo0)base.Parent).FinishEditing())
				{
					SendKeys.Send("{UP}");
					return;
				}
			}
			else if (A_1.KeyCode == Keys.Space && Operators.CompareString(this.Text, "", true) == 0)
			{
				base.Value = DateTime.Now;
				base.SelectionStart = this.Text.Length;
			}
		}

		// Token: 0x06000408 RID: 1032 RVA: 0x0000E2EC File Offset: 0x0000C4EC
		private void <<EMPTY_NAME>>(object A_0, PreviewKeyDownEventArgs A_1)
		{
			DateTime dateTime;
			if ((A_1.KeyCode == Keys.Return || A_1.KeyCode == Keys.Tab) && Operators.CompareString(this.Text, "", true) > 0 && this.Text.Length < 10 && DateTime.TryParse(this.Text, out dateTime))
			{
				base.Value = dateTime;
			}
		}
	}
}
