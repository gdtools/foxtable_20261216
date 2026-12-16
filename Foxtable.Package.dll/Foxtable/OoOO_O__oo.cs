using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using C1.Win.C1Input;
using Foxtable.WinForm;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x02000265 RID: 613
	internal class OoOO_O__oo : C1DropDownControl, O_OoO
	{
		// Token: 0x06001D0F RID: 7439 RVA: 0x000B85D4 File Offset: 0x000B67D4
		internal OoOO_O__oo()
		{
			base.DropDownClosed += this.OO_ooo.O__O0.;
			base.DropDownOpened += this.o0__oO_oo.oo_.;
			base.DropDownOpening += this.O_.0O_0O.;
			base.Enter += this.OoOOo0OO.0_oO.;
			base.GotFocus += this.Oo0.OOo.;
			base.KeyDown += this.OO_ooo.O__O0.;
			base.KeyPress += this.OO_ooo.O__O0.;
			base.Validated += this.OO_ooo.O__O0.;
			this.O_o0oOO.___0. = BooleanEnum.Default;
			this.O_o0oOO.___0. = true;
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
			this.ShowUpDownButtons = false;
		}

		// Token: 0x06001D10 RID: 7440 RVA: 0x000B8717 File Offset: 0x000B6917
		public BooleanEnum <<EMPTY_NAME>>()
		{
			return this.O_o0oOO.___0.;
		}

		// Token: 0x06001D11 RID: 7441 RVA: 0x000B871F File Offset: 0x000B691F
		public void <<EMPTY_NAME>>(BooleanEnum A_0)
		{
			this.O_o0oOO.___0. = A_0;
			oooO0.O_0.Oo_00.(this, this.O_.0_0OoO0_.());
			base.ReadOnly = base.ReadOnly;
		}

		// Token: 0x06001D12 RID: 7442 RVA: 0x000B8740 File Offset: 0x000B6940
		public bool <<EMPTY_NAME>>()
		{
			return this.O_o0oOO.___0.;
		}

		// Token: 0x06001D13 RID: 7443 RVA: 0x000B8748 File Offset: 0x000B6948
		public void <<EMPTY_NAME>>(bool A_0)
		{
			this.O_o0oOO.___0. = A_0;
		}

		// Token: 0x06001D14 RID: 7444 RVA: 0x000B8751 File Offset: 0x000B6951
		public bool <<EMPTY_NAME>>()
		{
			return this.o.0_O_o.;
		}

		// Token: 0x06001D15 RID: 7445 RVA: 0x000B8759 File Offset: 0x000B6959
		public void <<EMPTY_NAME>>(bool A_0)
		{
			this.o.0_O_o. = A_0;
		}

		// Token: 0x06001D16 RID: 7446 RVA: 0x000B8764 File Offset: 0x000B6964
		private void <<EMPTY_NAME>>(object A_0, DropDownClosedEventArgs A_1)
		{
			Foxtable.WinForm.Form form = OO_00oOO.Forms[this.O_.0_0OoO0_.()];
			if (form.Pane.ActiveControl != null && form.Pane.ActiveControl is C1TextBox)
			{
				((C1TextBox)form.Pane.ActiveControl).UpdateValueWithCurrentText();
			}
			form.Pane.Enabled = false;
			if (this.OoOOo0OO.0_oO.())
			{
				this.DropDownForm.Controls.Clear();
			}
			DropDownClosedEventArgs dropDownClosedEventArgs = new DropDownClosedEventArgs(form, A_1.Selected);
			string a_ = "DropDownClosed_" + Conversions.ToString(form.oOOo0OOO_o_.O0.["Key"]);
			O00O0_oo_.OOoo0_00.O0o_O.(OO_00oOO.Forms[this.O_.0_0OoO0_.()].O0_o_O.oOo., a_, new object[]
			{
				dropDownClosedEventArgs
			}, true, base.Name, false);
		}

		// Token: 0x06001D17 RID: 7447 RVA: 0x000B8838 File Offset: 0x000B6A38
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			Foxtable.WinForm.Form form = OO_00oOO.Forms[this.O_.0_0OoO0_.()];
			FormEventArgs formEventArgs = new FormEventArgs(form);
			string a_ = "DropDownOpened_" + Conversions.ToString(form.oOOo0OOO_o_.O0.["Key"]);
			O00O0_oo_.OOoo0_00.O0o_O.(OO_00oOO.Forms[this.O_.0_0OoO0_.()].O0_o_O.oOo., a_, new object[]
			{
				formEventArgs
			}, true, base.Name, false);
			if (this.DropDownForm != null)
			{
				this.DropDownForm.Owner = null;
			}
		}

		// Token: 0x06001D18 RID: 7448 RVA: 0x000B88C0 File Offset: 0x000B6AC0
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			if (this.DropDownForm.Controls.Count > 0 && Operators.CompareString(this.O_.0_0OoO0_.(), this.a, true) != 0)
			{
				this.DropDownForm.Controls.Clear();
			}
			if (this.DropDownForm.Controls.Count == 0)
			{
				Foxtable.WinForm.Form form = OO_00oOO.Forms[this.O_.0_0OoO0_.()];
				if (form.Pane == null || form.Pane.IsDisposed)
				{
					form.Oo_0.o.();
				}
				else if (form.Pane.FindForm() != this.DropDownForm)
				{
					form.Close();
					form.Oo_0.o.();
				}
				form.Pane.oO0_o_._. = this;
				form.Pane.oO0_o_._. = null;
				form.Pane.oO0_o_._. = null;
				if (base.Parent is oO0__0Oo0)
				{
					oO0__0Oo0 oO0__0Oo = (oO0__0Oo0)base.Parent;
					form.Pane.oO0_o_._. = oO0__0Oo.o.OoO00OOo0O0o.;
					form.Pane.oO0_o_._. = oO0__0Oo.o.OoO00OOo0O0o..Cols[oO0__0Oo.Cols[oO0__0Oo.Col].Name];
				}
				if (base.Parent is O0_OooO_o__)
				{
					O0_OooO_o__ o0_OooO_o__ = (O0_OooO_o__)base.Parent;
					form.Pane.oO0_o_._. = o0_OooO_o__.o0O.0oo0.;
					string text = o0_OooO_o__.Rows[o0_OooO_o__.Row].UserData.ToString();
					if (o0_OooO_o__.o0O.0oo0..Cols.Contains(text))
					{
						form.Pane.oO0_o_._. = o0_OooO_o__.o0O.0oo0..Cols[text];
					}
				}
				this.DropDownForm.Size = form.Pane.Size;
				this.DropDownForm.Controls.Add(form.Pane);
				form.Pane.Dock = DockStyle.Fill;
				this.a = this.O_.0_0OoO0_.();
				FormEventArgs formEventArgs = new FormEventArgs(OO_00oOO.Forms[this.O_.0_0OoO0_.()]);
				string a_ = "AfterLoad_" + Conversions.ToString(form.oOOo0OOO_o_.O0.["Key"]);
				O00O0_oo_.OOoo0_00.O0o_O.(OO_00oOO.Forms[this.O_.0_0OoO0_.()].O0_o_O.oOo., a_, new object[]
				{
					formEventArgs
				}, true, base.Name, false);
			}
			Foxtable.WinForm.Form form2 = OO_00oOO.Forms[this.O_.0_0OoO0_.()];
			form2.Pane.Enabled = true;
			FormEventArgs formEventArgs2 = new FormEventArgs(form2);
			string a_2 = "DropDownOpening_" + Conversions.ToString(form2.oOOo0OOO_o_.O0.["Key"]);
			O00O0_oo_.OOoo0_00.O0o_O.(OO_00oOO.Forms[this.O_.0_0OoO0_.()].O0_o_O.oOo., a_2, new object[]
			{
				formEventArgs2
			}, true, base.Name, false);
		}

		// Token: 0x06001D19 RID: 7449 RVA: 0x000B8B88 File Offset: 0x000B6D88
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			oooO0.O_0.Oo_00.(this, this.O_.0_0OoO0_.());
			base.ReadOnly = base.ReadOnly;
			if (this.DropDownForm != null && this.DropDownForm.IsDisposed)
			{
				this.DropDownForm = null;
				this.O_.0_0OoO0_.(this.O_.0_0OoO0_.());
			}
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

		// Token: 0x17000686 RID: 1670
		// (get) Token: 0x06001D1A RID: 7450 RVA: 0x000B8C8C File Offset: 0x000B6E8C
		// (set) Token: 0x06001D1B RID: 7451 RVA: 0x000B8CB2 File Offset: 0x000B6EB2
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

		// Token: 0x06001D1C RID: 7452 RVA: 0x000B8CC0 File Offset: 0x000B6EC0
		public void <<EMPTY_NAME>>()
		{
			oooO0.O_0.Oo_00.(this, this.O_.0_0OoO0_.());
			base.ReadOnly = base.ReadOnly;
		}

		// Token: 0x06001D1D RID: 7453 RVA: 0x000B8CDA File Offset: 0x000B6EDA
		internal string <<EMPTY_NAME>>()
		{
			return this.O_o0oOO.___0.;
		}

		// Token: 0x06001D1E RID: 7454 RVA: 0x000B8CE4 File Offset: 0x000B6EE4
		internal void <<EMPTY_NAME>>(string A_0)
		{
			if (Operators.CompareString(A_0, this.O_o0oOO.___0., true) != 0 || this.DropDownForm == null)
			{
				if (this.DropDownForm != null && this.DropDownForm.Controls.Count > 0)
				{
					this.DropDownForm.Controls.Clear();
				}
				this.O_o0oOO.___0. = A_0;
				if (Operators.CompareString(A_0, "", true) > 0 && OO_00oOO.Forms.Contains(A_0))
				{
					if (this.DropDownForm == null)
					{
						this.DropDownForm = new DropDownForm();
						return;
					}
				}
				else if (this.DropDownForm != null)
				{
					Component dropDownForm = this.DropDownForm;
					this.DropDownForm = null;
					dropDownForm.Dispose();
				}
			}
		}

		// Token: 0x06001D1F RID: 7455 RVA: 0x000B8D84 File Offset: 0x000B6F84
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			if (base.DataBindings.Count > 0 && base.DataBindings[0].BindingManagerBase.Count == 0)
			{
				base.ReadOnly = true;
				return;
			}
			oooO0.O_0.Oo_00.(this, this.O_.0_0OoO0_.());
			base.ReadOnly = base.ReadOnly;
		}

		// Token: 0x06001D20 RID: 7456 RVA: 0x000B8DD8 File Offset: 0x000B6FD8
		private void <<EMPTY_NAME>>(object A_0, KeyEventArgs A_1)
		{
			if (A_1.KeyCode == Keys.Space && (Operators.CompareString(this.Text, "", true) == 0 || !this.o.0O.()))
			{
				A_1.Handled = true;
				A_1.SuppressKeyPress = true;
				this.OpenDropDown();
				return;
			}
			if (A_1.KeyCode == Keys.Down || A_1.KeyCode == Keys.Up)
			{
				if (base.Parent is oO0__0Oo0 && !base.DroppedDown && ((oO0__0Oo0)base.Parent).FinishEditing())
				{
					if (A_1.KeyCode == Keys.Down)
					{
						SendKeys.Send("{DOWN}");
						return;
					}
					SendKeys.Send("{UP}");
					return;
				}
			}
			else if (!this.o.0O.() && A_1.KeyCode == Keys.Delete)
			{
				A_1.Handled = true;
				A_1.SuppressKeyPress = true;
			}
		}

		// Token: 0x06001D21 RID: 7457 RVA: 0x000B8E9A File Offset: 0x000B709A
		private void <<EMPTY_NAME>>(object A_0, KeyPressEventArgs A_1)
		{
			if (!this.o.0O.())
			{
				A_1.Handled = true;
				A_1.KeyChar = '\0';
			}
		}

		// Token: 0x06001D22 RID: 7458 RVA: 0x000B8EB4 File Offset: 0x000B70B4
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

		// Token: 0x17000687 RID: 1671
		// (get) Token: 0x06001D23 RID: 7459 RVA: 0x000B8F1F File Offset: 0x000B711F
		// (set) Token: 0x06001D24 RID: 7460 RVA: 0x000B8F27 File Offset: 0x000B7127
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

		// Token: 0x06001D25 RID: 7461 RVA: 0x000B8F35 File Offset: 0x000B7135
		public bool <<EMPTY_NAME>>()
		{
			return this.OoO_o0._.;
		}

		// Token: 0x06001D26 RID: 7462 RVA: 0x000B8F3D File Offset: 0x000B713D
		public void <<EMPTY_NAME>>(bool A_0)
		{
			this.OoO_o0._. = A_0;
		}

		// Token: 0x04000C3E RID: 3134
		private BooleanEnum <<EMPTY_NAME>>;

		// Token: 0x04000C3F RID: 3135
		private bool <<EMPTY_NAME>>;

		// Token: 0x04000C40 RID: 3136
		private string <<EMPTY_NAME>>;

		// Token: 0x04000C41 RID: 3137
		private bool <<EMPTY_NAME>>;

		// Token: 0x04000C42 RID: 3138
		private bool <<EMPTY_NAME>>;

		// Token: 0x04000C43 RID: 3139
		private string a;
	}
}
