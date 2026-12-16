using System;
using C1.Win.C1Input;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x02000079 RID: 121
	internal class oOOoO0oO__0o : C1TextBox
	{
		// Token: 0x06000411 RID: 1041 RVA: 0x0000E8D8 File Offset: 0x0000CAD8
		public oOOoO0oO__0o()
		{
			base.Formatting += this.o_o__o_0.0.;
			base.Parsing += this.O_.__.;
			base.VisualStyle = VisualStyle.System;
			base.EmptyAsNull = true;
			base.ErrorInfo.ShowErrorMessage = false;
			this.Multiline = true;
			base.InitialSelection = InitialSelectionEnum.SelectAll;
			this.DataType = typeof(string);
			this.DateTimeInput = false;
			this.NumericInput = false;
			base.ParseInfo.FormatType = FormatTypeEnum.UseEvent;
			base.FormatType = FormatTypeEnum.UseEvent;
		}

		// Token: 0x06000412 RID: 1042 RVA: 0x0000E968 File Offset: 0x0000CB68
		private void <<EMPTY_NAME>>(object A_0, FormatEventArgs A_1)
		{
			if (A_1.Value != null)
			{
				string text = "";
				if (O00O0_oo_.Ooo_Oo.O0ooO.(Conversions.ToDouble(A_1.Value), ref text))
				{
					A_1.Text = text;
				}
			}
		}

		// Token: 0x06000413 RID: 1043 RVA: 0x0000E9A0 File Offset: 0x0000CBA0
		private void <<EMPTY_NAME>>(object A_0, ParseEventArgs A_1)
		{
			double num;
			if (A_1.Text != null && O00O0_oo_.O0_.O_00.(this.Text, ref num))
			{
				A_1.Value = num;
			}
		}
	}
}
