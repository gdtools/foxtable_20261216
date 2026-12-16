using System;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using C1.Win.C1Input;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x0200026B RID: 619
	internal class Ooo_0ooo_ : C1TextBox, O_OoO
	{
		// Token: 0x06001D82 RID: 7554 RVA: 0x000BB678 File Offset: 0x000B9878
		public Ooo_0ooo_()
		{
			base.Enter += this.o0OOo_.o.;
			base.GotFocus += this.o.0000OOoo_oo.;
			base.Validated += this.Oo0.O___o.;
			base.MultilineChanged += this.ooo0.oo_.;
			base.KeyDown += this.ooo0.oo_.;
			this.O__O_.0ooooOO0. = BooleanEnum.Default;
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
		}

		// Token: 0x06001D83 RID: 7555 RVA: 0x000BB777 File Offset: 0x000B9977
		public BooleanEnum <<EMPTY_NAME>>()
		{
			return this.O__O_.0ooooOO0.;
		}

		// Token: 0x06001D84 RID: 7556 RVA: 0x000BB77F File Offset: 0x000B997F
		public void <<EMPTY_NAME>>(BooleanEnum A_0)
		{
			base.UpdateValueWithCurrentText();
			this.O__O_.0ooooOO0. = A_0;
			oooO0.O_0.Oo_00.(this, this.ooo0.oo_.());
			base.ReadOnly = base.ReadOnly;
		}

		// Token: 0x06001D85 RID: 7557 RVA: 0x000BB7A8 File Offset: 0x000B99A8
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			oooO0.O_0.Oo_00.(this, this.ooo0.oo_.());
			base.ReadOnly = base.ReadOnly;
			if (base.ReadOnly)
			{
				if (Operators.CompareString(base.DisplayFormat.CustomFormat, "", true) > 0 && this.DataType == typeof(DateTime))
				{
					base.DisplayFormat.FormatType = FormatTypeEnum.CustomFormat;
					return;
				}
				base.DisplayFormat.FormatType = FormatTypeEnum.DefaultFormat;
				return;
			}
			else
			{
				if (Operators.CompareString(base.DisplayFormat.CustomFormat, "", true) > 0 && this.DataType == typeof(DateTime))
				{
					base.EditFormat.FormatType = FormatTypeEnum.CustomFormat;
					base.EditFormat.CustomFormat = base.DisplayFormat.CustomFormat;
					return;
				}
				base.EditFormat.FormatType = FormatTypeEnum.DefaultFormat;
				base.EditFormat.CustomFormat = "";
				return;
			}
		}

		// Token: 0x170006A1 RID: 1697
		// (get) Token: 0x06001D86 RID: 7558 RVA: 0x000BB884 File Offset: 0x000B9A84
		// (set) Token: 0x06001D87 RID: 7559 RVA: 0x000BB8AA File Offset: 0x000B9AAA
		public new object Value
		{
			get
			{
				object result;
				if (base.Value == DBNull.Value)
				{
					result = null;
				}
				else
				{
					result = base.Value;
				}
				return result;
			}
			set
			{
				base.Value = RuntimeHelpers.GetObjectValue(value);
			}
		}

		// Token: 0x06001D88 RID: 7560 RVA: 0x000BB8B8 File Offset: 0x000B9AB8
		public void <<EMPTY_NAME>>()
		{
			oooO0.O_0.Oo_00.(this, this.ooo0.oo_.());
			base.ReadOnly = base.ReadOnly;
		}

		// Token: 0x06001D89 RID: 7561 RVA: 0x000BB8D4 File Offset: 0x000B9AD4
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			if (base.DataBindings.Count > 0 && base.DataBindings[0].BindingManagerBase.Count == 0)
			{
				base.ReadOnly = true;
				return;
			}
			oooO0.O_0.Oo_00.(this, this.ooo0.oo_.());
			base.ReadOnly = base.ReadOnly;
		}

		// Token: 0x06001D8A RID: 7562 RVA: 0x000BB928 File Offset: 0x000B9B28
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			string a_ = "DataFormat_" + Conversions.ToString(base.Tag);
			if (O_0_OoOoO.O__o0O__oO._.(this, a_))
			{
				base.DisplayFormat.FormatType = FormatTypeEnum.UseEvent;
				return;
			}
			if (Operators.CompareString(base.DisplayFormat.CustomFormat, "", true) > 0)
			{
				base.DisplayFormat.FormatType = FormatTypeEnum.CustomFormat;
				return;
			}
			base.DisplayFormat.FormatType = FormatTypeEnum.DefaultFormat;
		}

		// Token: 0x06001D8B RID: 7563 RVA: 0x000BB993 File Offset: 0x000B9B93
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			if (this.Multiline)
			{
				base.VerticalAlign = VerticalAlignEnum.Top;
				return;
			}
			base.VerticalAlign = VerticalAlignEnum.Middle;
		}

		// Token: 0x06001D8C RID: 7564 RVA: 0x000BB9AC File Offset: 0x000B9BAC
		private void <<EMPTY_NAME>>(object A_0, KeyEventArgs A_1)
		{
			if (base.FindForm() != null && base.FindForm().GetType() == typeof(DropDownForm) && this.Multiline && A_1.KeyCode == Keys.Return)
			{
				this.SelectedText = "\r\n";
				A_1.Handled = true;
				A_1.SuppressKeyPress = true;
			}
		}

		// Token: 0x170006A2 RID: 1698
		// (get) Token: 0x06001D8D RID: 7565 RVA: 0x000BBA03 File Offset: 0x000B9C03
		// (set) Token: 0x06001D8E RID: 7566 RVA: 0x000BBA0B File Offset: 0x000B9C0B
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

		// Token: 0x06001D8F RID: 7567 RVA: 0x000BBA19 File Offset: 0x000B9C19
		public bool <<EMPTY_NAME>>()
		{
			return this.O__O_.0ooooOO0.;
		}

		// Token: 0x06001D90 RID: 7568 RVA: 0x000BBA21 File Offset: 0x000B9C21
		public void <<EMPTY_NAME>>(bool A_0)
		{
			this.O__O_.0ooooOO0. = A_0;
		}

		// Token: 0x04000C6C RID: 3180
		private BooleanEnum <<EMPTY_NAME>>;

		// Token: 0x04000C6D RID: 3181
		private bool <<EMPTY_NAME>>;
	}
}
