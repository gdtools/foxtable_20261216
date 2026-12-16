using System;
using C1.Win.C1Input;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x02000086 RID: 134
	internal class oOOoO0oO__0o : C1TextBox
	{
		// Token: 0x060004E8 RID: 1256 RVA: 0x000213E8 File Offset: 0x0001F5E8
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

		// Token: 0x060004E9 RID: 1257 RVA: 0x00021478 File Offset: 0x0001F678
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

		// Token: 0x060004EA RID: 1258 RVA: 0x000214B0 File Offset: 0x0001F6B0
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
