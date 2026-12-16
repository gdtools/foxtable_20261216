using System;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using C1.Win.C1Input;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x020003E4 RID: 996
	internal class ooOo_ : C1NumericEdit, O_OoO
	{
		// Token: 0x06004101 RID: 16641 RVA: 0x001D6984 File Offset: 0x001D4B84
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

		// Token: 0x06004102 RID: 16642 RVA: 0x001D6A7D File Offset: 0x001D4C7D
		public BooleanEnum <<EMPTY_NAME>>()
		{
			return this.O0_.oOO0.;
		}

		// Token: 0x06004103 RID: 16643 RVA: 0x001D6A85 File Offset: 0x001D4C85
		public void <<EMPTY_NAME>>(BooleanEnum A_0)
		{
			this.O0_.oOO0. = A_0;
			oooO0.O_0.Oo_00.(this, this.OO0o_.o__O_0.());
			base.ReadOnly = base.ReadOnly;
		}

		// Token: 0x06004104 RID: 16644 RVA: 0x001D6AA6 File Offset: 0x001D4CA6
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			this.DropDownForm.Owner = null;
		}

		// Token: 0x06004105 RID: 16645 RVA: 0x001D6AB4 File Offset: 0x001D4CB4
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

		// Token: 0x17000DA5 RID: 3493
		// (get) Token: 0x06004106 RID: 16646 RVA: 0x001D6B0C File Offset: 0x001D4D0C
		// (set) Token: 0x06004107 RID: 16647 RVA: 0x001D6B32 File Offset: 0x001D4D32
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

		// Token: 0x06004108 RID: 16648 RVA: 0x001D6B40 File Offset: 0x001D4D40
		public void <<EMPTY_NAME>>()
		{
			oooO0.O_0.Oo_00.(this, this.OO0o_.o__O_0.());
			base.ReadOnly = base.ReadOnly;
		}

		// Token: 0x06004109 RID: 16649 RVA: 0x001D6B5C File Offset: 0x001D4D5C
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

		// Token: 0x0600410A RID: 16650 RVA: 0x001D6BB0 File Offset: 0x001D4DB0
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

		// Token: 0x0600410B RID: 16651 RVA: 0x001D6C0C File Offset: 0x001D4E0C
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

		// Token: 0x17000DA6 RID: 3494
		// (get) Token: 0x0600410C RID: 16652 RVA: 0x001D6C77 File Offset: 0x001D4E77
		// (set) Token: 0x0600410D RID: 16653 RVA: 0x001D6C7F File Offset: 0x001D4E7F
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

		// Token: 0x0600410E RID: 16654 RVA: 0x001D6C8D File Offset: 0x001D4E8D
		public bool <<EMPTY_NAME>>()
		{
			return this.O0_.oOO0.;
		}

		// Token: 0x0600410F RID: 16655 RVA: 0x001D6C95 File Offset: 0x001D4E95
		public void <<EMPTY_NAME>>(bool A_0)
		{
			this.O0_.oOO0. = A_0;
		}

		// Token: 0x04001A39 RID: 6713
		private BooleanEnum <<EMPTY_NAME>>;

		// Token: 0x04001A3A RID: 6714
		private bool <<EMPTY_NAME>>;
	}
}
