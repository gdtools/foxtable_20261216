using System;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using C1.Win.C1Input;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x02000267 RID: 615
	internal class o0_0 : C1TextBox, O_OoO
	{
		// Token: 0x06001D2A RID: 7466 RVA: 0x000B8FDC File Offset: 0x000B71DC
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

		// Token: 0x06001D2B RID: 7467 RVA: 0x000B90FE File Offset: 0x000B72FE
		public BooleanEnum <<EMPTY_NAME>>()
		{
			return this.o0_0.0_0O_o.;
		}

		// Token: 0x06001D2C RID: 7468 RVA: 0x000B9106 File Offset: 0x000B7306
		public void <<EMPTY_NAME>>(BooleanEnum A_0)
		{
			this.o0_0.0_0O_o. = A_0;
			oooO0.O_0.Oo_00.(this, this.o.OOo.());
			base.ReadOnly = base.ReadOnly;
		}

		// Token: 0x06001D2D RID: 7469 RVA: 0x000B9127 File Offset: 0x000B7327
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			oooO0.O_0.Oo_00.(this, this.o.OOo.());
			base.ReadOnly = base.ReadOnly;
		}

		// Token: 0x17000689 RID: 1673
		// (get) Token: 0x06001D2E RID: 7470 RVA: 0x000B9144 File Offset: 0x000B7344
		// (set) Token: 0x06001D2F RID: 7471 RVA: 0x000B91A8 File Offset: 0x000B73A8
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

		// Token: 0x06001D30 RID: 7472 RVA: 0x000B91ED File Offset: 0x000B73ED
		public void <<EMPTY_NAME>>()
		{
			oooO0.O_0.Oo_00.(this, this.o.OOo.());
			base.ReadOnly = base.ReadOnly;
		}

		// Token: 0x06001D31 RID: 7473 RVA: 0x000B9208 File Offset: 0x000B7408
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

		// Token: 0x06001D32 RID: 7474 RVA: 0x000B9264 File Offset: 0x000B7464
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

		// Token: 0x06001D33 RID: 7475 RVA: 0x000B92E8 File Offset: 0x000B74E8
		private void <<EMPTY_NAME>>(object A_0, ParseEventArgs A_1)
		{
			double num;
			if (A_1.Text != null && O00O0_oo_.O0_.O_00.(this.Text, ref num))
			{
				A_1.Value = num;
			}
		}

		// Token: 0x06001D34 RID: 7476 RVA: 0x000B9318 File Offset: 0x000B7518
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

		// Token: 0x1700068A RID: 1674
		// (get) Token: 0x06001D35 RID: 7477 RVA: 0x000B936B File Offset: 0x000B756B
		// (set) Token: 0x06001D36 RID: 7478 RVA: 0x000B9373 File Offset: 0x000B7573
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

		// Token: 0x06001D37 RID: 7479 RVA: 0x000B9381 File Offset: 0x000B7581
		public bool <<EMPTY_NAME>>()
		{
			return this.o0_0.0_0O_o.;
		}

		// Token: 0x06001D38 RID: 7480 RVA: 0x000B9389 File Offset: 0x000B7589
		public void <<EMPTY_NAME>>(bool A_0)
		{
			this.o0_0.0_0O_o. = A_0;
		}

		// Token: 0x04000C45 RID: 3141
		private BooleanEnum <<EMPTY_NAME>>;

		// Token: 0x04000C46 RID: 3142
		private bool <<EMPTY_NAME>>;
	}
}
