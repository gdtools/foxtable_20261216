using System;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using C1.Win.C1Input;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x02000278 RID: 632
	internal class Ooo_0ooo_ : C1TextBox, O_OoO
	{
		// Token: 0x06001ED1 RID: 7889 RVA: 0x000D3A88 File Offset: 0x000D1C88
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

		// Token: 0x06001ED2 RID: 7890 RVA: 0x000D3B87 File Offset: 0x000D1D87
		public BooleanEnum <<EMPTY_NAME>>()
		{
			return this.O__O_.0ooooOO0.;
		}

		// Token: 0x06001ED3 RID: 7891 RVA: 0x000D3B8F File Offset: 0x000D1D8F
		public void <<EMPTY_NAME>>(BooleanEnum A_0)
		{
			base.UpdateValueWithCurrentText();
			this.O__O_.0ooooOO0. = A_0;
			oooO0.O_0.Oo_00.(this, this.ooo0.oo_.());
			base.ReadOnly = base.ReadOnly;
		}

		// Token: 0x06001ED4 RID: 7892 RVA: 0x000D3BB8 File Offset: 0x000D1DB8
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

		// Token: 0x170006A2 RID: 1698
		// (get) Token: 0x06001ED5 RID: 7893 RVA: 0x000D3C94 File Offset: 0x000D1E94
		// (set) Token: 0x06001ED6 RID: 7894 RVA: 0x000D3CBA File Offset: 0x000D1EBA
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

		// Token: 0x06001ED7 RID: 7895 RVA: 0x000D3CC8 File Offset: 0x000D1EC8
		public void <<EMPTY_NAME>>()
		{
			oooO0.O_0.Oo_00.(this, this.ooo0.oo_.());
			base.ReadOnly = base.ReadOnly;
		}

		// Token: 0x06001ED8 RID: 7896 RVA: 0x000D3CE4 File Offset: 0x000D1EE4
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

		// Token: 0x06001ED9 RID: 7897 RVA: 0x000D3D38 File Offset: 0x000D1F38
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

		// Token: 0x06001EDA RID: 7898 RVA: 0x000D3DA3 File Offset: 0x000D1FA3
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			if (this.Multiline)
			{
				base.VerticalAlign = VerticalAlignEnum.Top;
				return;
			}
			base.VerticalAlign = VerticalAlignEnum.Middle;
		}

		// Token: 0x06001EDB RID: 7899 RVA: 0x000D3DBC File Offset: 0x000D1FBC
		private void <<EMPTY_NAME>>(object A_0, KeyEventArgs A_1)
		{
			if (base.FindForm() != null && base.FindForm().GetType() == typeof(DropDownForm) && this.Multiline && A_1.KeyCode == Keys.Return)
			{
				this.SelectedText = "\r\n";
				A_1.Handled = true;
				A_1.SuppressKeyPress = true;
			}
		}

		// Token: 0x170006A3 RID: 1699
		// (get) Token: 0x06001EDC RID: 7900 RVA: 0x000D3E13 File Offset: 0x000D2013
		// (set) Token: 0x06001EDD RID: 7901 RVA: 0x000D3E1B File Offset: 0x000D201B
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

		// Token: 0x06001EDE RID: 7902 RVA: 0x000D3E29 File Offset: 0x000D2029
		public bool <<EMPTY_NAME>>()
		{
			return this.O__O_.0ooooOO0.;
		}

		// Token: 0x06001EDF RID: 7903 RVA: 0x000D3E31 File Offset: 0x000D2031
		public void <<EMPTY_NAME>>(bool A_0)
		{
			this.O__O_.0ooooOO0. = A_0;
		}

		// Token: 0x04000CF9 RID: 3321
		private BooleanEnum <<EMPTY_NAME>>;

		// Token: 0x04000CFA RID: 3322
		private bool <<EMPTY_NAME>>;
	}
}
