using System;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using C1.Win.C1Input;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x02000274 RID: 628
	internal class o0_0 : C1TextBox, O_OoO
	{
		// Token: 0x06001E79 RID: 7801 RVA: 0x000D13EC File Offset: 0x000CF5EC
		public o0_0()
		{
			base.Enter += this.O.0_o.;
			base.PreviewKeyDown += this.o.OOo.;
			base.Formatting += this.O__O_.0ooooOO0.;
			base.Parsing += this.O__O_.0ooooOO0.;
			base.GotFocus += this.o.OOo.;
			this.o0_0.0_0O_o. = BooleanEnum.Default;
			base.VisualStyle = VisualStyle.Custom;
			Main.O0.oOO00..o_._OO.(new object[]
			{
				this
			});
			base.EmptyAsNull = true;
			base.MaskInfo.ShowLiterals = ShowLiteralsEnum.WhenPrevFilled;
			base.MaskInfo.AutoTabWhenFilled = true;
			base.MaskInfo.EmptyAsNull = true;
			base.ErrorInfo.ShowErrorMessage = false;
			base.AutoSize = false;
			base.VerticalAlign = VerticalAlignEnum.Middle;
			base.Padding = new Padding(1, 2, 1, 1);
			this.DateTimeInput = false;
			this.NumericInput = false;
			base.ExitOnLeftRightKey = ExitOnLeftRightKey.Both;
			base.ExitOnLastChar = true;
			this.DataType = typeof(string);
			base.ParseInfo.FormatType = FormatTypeEnum.UseEvent;
			base.FormatType = FormatTypeEnum.UseEvent;
		}

		// Token: 0x06001E7A RID: 7802 RVA: 0x000D150E File Offset: 0x000CF70E
		public BooleanEnum <<EMPTY_NAME>>()
		{
			return this.o0_0.0_0O_o.;
		}

		// Token: 0x06001E7B RID: 7803 RVA: 0x000D1516 File Offset: 0x000CF716
		public void <<EMPTY_NAME>>(BooleanEnum A_0)
		{
			this.o0_0.0_0O_o. = A_0;
			oooO0.O_0.Oo_00.(this, this.o.OOo.());
			base.ReadOnly = base.ReadOnly;
		}

		// Token: 0x06001E7C RID: 7804 RVA: 0x000D1537 File Offset: 0x000CF737
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			oooO0.O_0.Oo_00.(this, this.o.OOo.());
			base.ReadOnly = base.ReadOnly;
		}

		// Token: 0x1700068A RID: 1674
		// (get) Token: 0x06001E7D RID: 7805 RVA: 0x000D1554 File Offset: 0x000CF754
		// (set) Token: 0x06001E7E RID: 7806 RVA: 0x000D15B8 File Offset: 0x000CF7B8
		public new object Value
		{
			get
			{
				object result;
				double num;
				if (base.Value == DBNull.Value)
				{
					result = null;
				}
				else if (Versioned.IsNumeric(RuntimeHelpers.GetObjectValue(base.Value)))
				{
					result = Conversions.ToDouble(base.Value);
				}
				else if (O00O0_oo_.O0_.O_00.(base.Value.ToString(), ref num))
				{
					result = num;
				}
				else
				{
					result = null;
				}
				return result;
			}
			set
			{
				if (value == null || Versioned.IsNumeric(RuntimeHelpers.GetObjectValue(value)))
				{
					base.Value = RuntimeHelpers.GetObjectValue(value);
					return;
				}
				double num;
				if (O00O0_oo_.O0_.O_00.(value.ToString(), ref num))
				{
					base.Value = num;
				}
			}
		}

		// Token: 0x06001E7F RID: 7807 RVA: 0x000D15FD File Offset: 0x000CF7FD
		public void <<EMPTY_NAME>>()
		{
			oooO0.O_0.Oo_00.(this, this.o.OOo.());
			base.ReadOnly = base.ReadOnly;
		}

		// Token: 0x06001E80 RID: 7808 RVA: 0x000D1618 File Offset: 0x000CF818
		private void <<EMPTY_NAME>>(object A_0, PreviewKeyDownEventArgs A_1)
		{
			if (A_1.KeyCode == Keys.Right && base.SelectionStart == this.Text.Length)
			{
				SendKeys.Send("{TAB}");
				return;
			}
			if (A_1.KeyCode == Keys.Left && base.SelectionStart == 0 && this.SelectionLength == 0)
			{
				SendKeys.Send("+{TAB}");
			}
		}

		// Token: 0x06001E81 RID: 7809 RVA: 0x000D1674 File Offset: 0x000CF874
		private void <<EMPTY_NAME>>(object A_0, FormatEventArgs A_1)
		{
			if (A_1.Value != null)
			{
				string text = "";
				if (Versioned.IsNumeric(RuntimeHelpers.GetObjectValue(A_1.Value)) && O00O0_oo_.Ooo_Oo.O0ooO.(Conversions.ToDouble(A_1.Value), ref text))
				{
					A_1.Text = text;
					return;
				}
				double num;
				if (A_1.Value != null && A_1.Value is string && O00O0_oo_.O0_.O_00.(A_1.Value.ToString(), ref num))
				{
					A_1.Text = A_1.Value.ToString();
				}
			}
		}

		// Token: 0x06001E82 RID: 7810 RVA: 0x000D16F8 File Offset: 0x000CF8F8
		private void <<EMPTY_NAME>>(object A_0, ParseEventArgs A_1)
		{
			double num;
			if (A_1.Text != null && O00O0_oo_.O0_.O_00.(this.Text, ref num))
			{
				A_1.Value = num;
			}
		}

		// Token: 0x06001E83 RID: 7811 RVA: 0x000D1728 File Offset: 0x000CF928
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			if (base.DataBindings.Count > 0 && base.DataBindings[0].BindingManagerBase.Count == 0)
			{
				base.ReadOnly = true;
				return;
			}
			oooO0.O_0.Oo_00.(this, this.o.OOo.());
			base.ReadOnly = base.ReadOnly;
		}

		// Token: 0x1700068B RID: 1675
		// (get) Token: 0x06001E84 RID: 7812 RVA: 0x000D177B File Offset: 0x000CF97B
		// (set) Token: 0x06001E85 RID: 7813 RVA: 0x000D1783 File Offset: 0x000CF983
		public object Value2
		{
			get
			{
				return this.Value;
			}
			set
			{
				this.Value = RuntimeHelpers.GetObjectValue(value);
			}
		}

		// Token: 0x06001E86 RID: 7814 RVA: 0x000D1791 File Offset: 0x000CF991
		public bool <<EMPTY_NAME>>()
		{
			return this.o0_0.0_0O_o.;
		}

		// Token: 0x06001E87 RID: 7815 RVA: 0x000D1799 File Offset: 0x000CF999
		public void <<EMPTY_NAME>>(bool A_0)
		{
			this.o0_0.0_0O_o. = A_0;
		}

		// Token: 0x04000CD2 RID: 3282
		private BooleanEnum <<EMPTY_NAME>>;

		// Token: 0x04000CD3 RID: 3283
		private bool <<EMPTY_NAME>>;
	}
}
