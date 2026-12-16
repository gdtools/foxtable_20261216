using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using C1.Win.C1Input;
using Foxtable.WinForm;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x02000272 RID: 626
	internal class OoOO_O__oo : C1DropDownControl, O_OoO
	{
		// Token: 0x06001E5E RID: 7774 RVA: 0x000D09E4 File Offset: 0x000CEBE4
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

		// Token: 0x06001E5F RID: 7775 RVA: 0x000D0B27 File Offset: 0x000CED27
		public BooleanEnum <<EMPTY_NAME>>()
		{
			return this.O_o0oOO.___0.;
		}

		// Token: 0x06001E60 RID: 7776 RVA: 0x000D0B2F File Offset: 0x000CED2F
		public void <<EMPTY_NAME>>(BooleanEnum A_0)
		{
			this.O_o0oOO.___0. = A_0;
			oooO0.O_0.Oo_00.(this, this.O_.0_0OoO0_.());
			base.ReadOnly = base.ReadOnly;
		}

		// Token: 0x06001E61 RID: 7777 RVA: 0x000D0B50 File Offset: 0x000CED50
		public bool <<EMPTY_NAME>>()
		{
			return this.O_o0oOO.___0.;
		}

		// Token: 0x06001E62 RID: 7778 RVA: 0x000D0B58 File Offset: 0x000CED58
		public void <<EMPTY_NAME>>(bool A_0)
		{
			this.O_o0oOO.___0. = A_0;
		}

		// Token: 0x06001E63 RID: 7779 RVA: 0x000D0B61 File Offset: 0x000CED61
		public bool <<EMPTY_NAME>>()
		{
			return this.o.0_O_o.;
		}

		// Token: 0x06001E64 RID: 7780 RVA: 0x000D0B69 File Offset: 0x000CED69
		public void <<EMPTY_NAME>>(bool A_0)
		{
			this.o.0_O_o. = A_0;
		}

		// Token: 0x06001E65 RID: 7781 RVA: 0x000D0B74 File Offset: 0x000CED74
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

		// Token: 0x06001E66 RID: 7782 RVA: 0x000D0C48 File Offset: 0x000CEE48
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

		// Token: 0x06001E67 RID: 7783 RVA: 0x000D0CD0 File Offset: 0x000CEED0
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			if (this.DropDownForm.Controls.Count > 0 && Operators.CompareString(this.O_.0_0OoO0_.(), this.o.0_O_o., true) != 0)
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
				this.o.0_O_o. = this.O_.0_0OoO0_.();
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

		// Token: 0x06001E68 RID: 7784 RVA: 0x000D0F98 File Offset: 0x000CF198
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

		// Token: 0x17000687 RID: 1671
		// (get) Token: 0x06001E69 RID: 7785 RVA: 0x000D109C File Offset: 0x000CF29C
		// (set) Token: 0x06001E6A RID: 7786 RVA: 0x000D10C2 File Offset: 0x000CF2C2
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

		// Token: 0x06001E6B RID: 7787 RVA: 0x000D10D0 File Offset: 0x000CF2D0
		public void <<EMPTY_NAME>>()
		{
			oooO0.O_0.Oo_00.(this, this.O_.0_0OoO0_.());
			base.ReadOnly = base.ReadOnly;
		}

		// Token: 0x06001E6C RID: 7788 RVA: 0x000D10EA File Offset: 0x000CF2EA
		internal string <<EMPTY_NAME>>()
		{
			return this.O_o0oOO.___0.;
		}

		// Token: 0x06001E6D RID: 7789 RVA: 0x000D10F4 File Offset: 0x000CF2F4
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

		// Token: 0x06001E6E RID: 7790 RVA: 0x000D1194 File Offset: 0x000CF394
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

		// Token: 0x06001E6F RID: 7791 RVA: 0x000D11E8 File Offset: 0x000CF3E8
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

		// Token: 0x06001E70 RID: 7792 RVA: 0x000D12AA File Offset: 0x000CF4AA
		private void <<EMPTY_NAME>>(object A_0, KeyPressEventArgs A_1)
		{
			if (!this.o.0O.())
			{
				A_1.Handled = true;
				A_1.KeyChar = '\0';
			}
		}

		// Token: 0x06001E71 RID: 7793 RVA: 0x000D12C4 File Offset: 0x000CF4C4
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

		// Token: 0x17000688 RID: 1672
		// (get) Token: 0x06001E72 RID: 7794 RVA: 0x000D132F File Offset: 0x000CF52F
		// (set) Token: 0x06001E73 RID: 7795 RVA: 0x000D1337 File Offset: 0x000CF537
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

		// Token: 0x06001E74 RID: 7796 RVA: 0x000D1345 File Offset: 0x000CF545
		public bool <<EMPTY_NAME>>()
		{
			return this.OoO_o0._.;
		}

		// Token: 0x06001E75 RID: 7797 RVA: 0x000D134D File Offset: 0x000CF54D
		public void <<EMPTY_NAME>>(bool A_0)
		{
			this.OoO_o0._. = A_0;
		}

		// Token: 0x04000CCB RID: 3275
		private BooleanEnum <<EMPTY_NAME>>;

		// Token: 0x04000CCC RID: 3276
		private bool <<EMPTY_NAME>>;

		// Token: 0x04000CCD RID: 3277
		private string <<EMPTY_NAME>>;

		// Token: 0x04000CCE RID: 3278
		private bool <<EMPTY_NAME>>;

		// Token: 0x04000CCF RID: 3279
		private bool <<EMPTY_NAME>>;

		// Token: 0x04000CD0 RID: 3280
		private string <<EMPTY_NAME>>;
	}
}
