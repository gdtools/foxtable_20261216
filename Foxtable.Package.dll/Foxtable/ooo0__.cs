using System;
using System.Windows.Forms;
using C1.Win.C1Input;

namespace Foxtable
{
	// Token: 0x02000078 RID: 120
	internal class ooo0__ : C1TextBox
	{
		// Token: 0x0600040F RID: 1039 RVA: 0x0000E824 File Offset: 0x0000CA24
		public ooo0__()
		{
			base.KeyPress += this.o_o__o_0.0.;
			base.VisualStyle = VisualStyle.System;
			base.EmptyAsNull = true;
			base.MaskInfo.ShowLiterals = ShowLiteralsEnum.WhenPrevFilled;
			base.ErrorInfo.ShowErrorMessage = false;
			this.Multiline = true;
			base.InitialSelection = InitialSelectionEnum.SelectAll;
		}

		// Token: 0x06000410 RID: 1040 RVA: 0x0000E880 File Offset: 0x0000CA80
		private void <<EMPTY_NAME>>(object A_0, KeyPressEventArgs A_1)
		{
			if (A_1.KeyChar == '。' && (this.DataType == typeof(double) || this.DataType == typeof(float) || this.DataType == typeof(decimal)))
			{
				A_1.KeyChar = '.';
			}
		}
	}
}
