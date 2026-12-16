using System;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using C1.Win.C1Input;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x020003D4 RID: 980
	internal class ooOo_ : C1NumericEdit, O_OoO
	{
		// Token: 0x06003E94 RID: 16020 RVA: 0x001B13F8 File Offset: 0x001AF5F8
		internal ooOo_()
		{
			base.DropDownOpened += this.oo_OO0.o000o.;
			base.Enter += this.O__.O0.;
			base.GotFocus += this.oo0._.;
			base.PreviewKeyDown += this.OO0o_.o__O_0.;
			base.Validated += this.OO0o_.o__O_0.;
			this.O0_.oOO0. = BooleanEnum.Default;
			base.VisualStyle = VisualStyle.Custom;
			Main.O0.oOO00..o_._OO.(new object[]
			{
				this
			});
			base.AutoSize = false;
			base.EmptyAsNull = true;
			base.MaskInfo.ShowLiterals = ShowLiteralsEnum.WhenPrevFilled;
			base.MaskInfo.EmptyAsNull = true;
			base.MaskInfo.AutoTabWhenFilled = true;
			base.ErrorInfo.ShowErrorMessage = false;
			base.ExitOnLeftRightKey = ExitOnLeftRightKey.Both;
			base.ExitOnLastChar = true;
			base.VerticalAlign = VerticalAlignEnum.Middle;
			base.Padding = new Padding(1, 2, 1, 1);
			base.ImeMode = ImeMode.Close;
		}

		// Token: 0x06003E95 RID: 16021 RVA: 0x001B14F1 File Offset: 0x001AF6F1
		public BooleanEnum <<EMPTY_NAME>>()
		{
			return this.O0_.oOO0.;
		}

		// Token: 0x06003E96 RID: 16022 RVA: 0x001B14F9 File Offset: 0x001AF6F9
		public void <<EMPTY_NAME>>(BooleanEnum A_0)
		{
			this.O0_.oOO0. = A_0;
			oooO0.O_0.Oo_00.(this, this.OO0o_.o__O_0.());
			base.ReadOnly = base.ReadOnly;
		}

		// Token: 0x06003E97 RID: 16023 RVA: 0x001B151A File Offset: 0x001AF71A
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			this.DropDownForm.Owner = null;
		}

		// Token: 0x06003E98 RID: 16024 RVA: 0x001B1528 File Offset: 0x001AF728
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			oooO0.O_0.Oo_00.(this, this.OO0o_.o__O_0.());
			base.ReadOnly = base.ReadOnly;
			if (base.ReadOnly)
			{
				base.DisplayFormat.FormatType = FormatTypeEnum.DefaultFormat;
				return;
			}
			base.EditFormat.FormatType = FormatTypeEnum.DefaultFormat;
			base.EditFormat.CustomFormat = "";
		}

		// Token: 0x17000DA0 RID: 3488
		// (get) Token: 0x06003E99 RID: 16025 RVA: 0x001B1580 File Offset: 0x001AF780
		// (set) Token: 0x06003E9A RID: 16026 RVA: 0x001B15A6 File Offset: 0x001AF7A6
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

		// Token: 0x06003E9B RID: 16027 RVA: 0x001B15B4 File Offset: 0x001AF7B4
		public void <<EMPTY_NAME>>()
		{
			oooO0.O_0.Oo_00.(this, this.OO0o_.o__O_0.());
			base.ReadOnly = base.ReadOnly;
		}

		// Token: 0x06003E9C RID: 16028 RVA: 0x001B15D0 File Offset: 0x001AF7D0
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			if (base.DataBindings.Count > 0 && base.DataBindings[0].BindingManagerBase.Count == 0)
			{
				base.ReadOnly = true;
				return;
			}
			oooO0.O_0.Oo_00.(this, this.OO0o_.o__O_0.());
			base.ReadOnly = base.ReadOnly;
		}

		// Token: 0x06003E9D RID: 16029 RVA: 0x001B1624 File Offset: 0x001AF824
		private void <<EMPTY_NAME>>(object A_0, PreviewKeyDownEventArgs A_1)
		{
			if (A_1.KeyCode == Keys.Right && base.SelectionStart == base.Text.Length)
			{
				SendKeys.Send("{TAB}");
				return;
			}
			if (A_1.KeyCode == Keys.Left && base.SelectionStart == 0 && this.SelectionLength == 0)
			{
				SendKeys.Send("+{TAB}");
			}
		}

		// Token: 0x06003E9E RID: 16030 RVA: 0x001B1680 File Offset: 0x001AF880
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

		// Token: 0x17000DA1 RID: 3489
		// (get) Token: 0x06003E9F RID: 16031 RVA: 0x001B16EB File Offset: 0x001AF8EB
		// (set) Token: 0x06003EA0 RID: 16032 RVA: 0x001B16F3 File Offset: 0x001AF8F3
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

		// Token: 0x06003EA1 RID: 16033 RVA: 0x001B1701 File Offset: 0x001AF901
		public bool <<EMPTY_NAME>>()
		{
			return this.O0_.oOO0.;
		}

		// Token: 0x06003EA2 RID: 16034 RVA: 0x001B1709 File Offset: 0x001AF909
		public void <<EMPTY_NAME>>(bool A_0)
		{
			this.O0_.oOO0. = A_0;
		}

		// Token: 0x04001969 RID: 6505
		private BooleanEnum <<EMPTY_NAME>>;

		// Token: 0x0400196A RID: 6506
		private bool <<EMPTY_NAME>>;
	}
}
