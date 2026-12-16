using System;
using System.Collections;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using C1.Win.C1Input;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x0200037E RID: 894
	[DesignerGenerated]
	internal partial class OOO\u3002\u3002\u3000o\u3002_\u3002\u3002 : Form
	{
		// Token: 0x060039A0 RID: 14752 RVA: 0x0019C060 File Offset: 0x0019A260
		[DebuggerNonUserCode]
		protected virtual void <<EMPTY_NAME>>(bool A_0)
		{
			try
			{
				if (A_0 && this.o.0O_O_0. != null)
				{
					this.o.0O_O_0..Dispose();
				}
			}
			finally
			{
				base.Dispose(A_0);
			}
		}

		// Token: 0x060039A1 RID: 14753 RVA: 0x0019C0A0 File Offset: 0x0019A2A0
		[DebuggerStepThrough]
		private void <<EMPTY_NAME>>()
		{
			this.O0.O_0o__.(new Label());
			this.O._O_0O_.(new C1TextBox());
			this.O._O_0O_.(new Label());
			this.oOo_oOO.o.(new Label());
			this.o_ooO.o_O00O_0.(new C1TextBox());
			this.OO0__o0._0Oo_o.(new Label());
			this.oOo_oOO.o.(new C1TextBox());
			this.O_o.o0O.(new Label());
			this.Ooo.oOoO0o0O_.(new C1ComboBox());
			this.oO0o.0O_oO0_O.(new C1Button());
			this.oOO0oOo._0.(new C1Button());
			this.Oo.oo_o.(new Label());
			this.Ooo.oOoO0o0O_.(new O_0Oo_00o());
			this.Ooo.oOoO0o0O_.(new C1Button());
			this.Oo.oo_o.(new C1TextBox());
			this.o_ooO.o_O00O_0.(new Label());
			((ISupportInitialize)this.oO.0OO0o_O.()).BeginInit();
			base.SuspendLayout();
			this.O0.ooo0O_OO_0o.().AutoSize = true;
			this.O0.ooo0O_OO_0o.().Location = new Point(13, 10);
			this.O0.ooo0O_OO_0o.().Name = "Label1";
			this.O0.ooo0O_OO_0o.().Size = new Size(47, 12);
			this.O0.ooo0O_OO_0o.().TabIndex = 0;
			this.O0.ooo0O_OO_0o.().Text = "用户名:";
			this.O0O__0o_.0.().Location = new Point(13, 28);
			this.O0O__0o_.0.().Name = "txtName";
			this.O0O__0o_.0.().Size = new Size(316, 21);
			this.O0O__0o_.0.().TabIndex = 0;
			this.oOO.Oo0O000oO.().AutoSize = true;
			this.oOO.Oo0O000oO.().Location = new Point(13, 55);
			this.oOO.Oo0O000oO.().Name = "Label2";
			this.oOO.Oo0O000oO.().Size = new Size(59, 12);
			this.oOO.Oo0O000oO.().TabIndex = 2;
			this.oOO.Oo0O000oO.().Text = "用户分组:";
			this.Oo.Oo.().AutoSize = true;
			this.Oo.Oo.().Location = new Point(13, 228);
			this.Oo.Oo.().Name = "Label3";
			this.Oo.Oo.().Size = new Size(71, 12);
			this.Oo.Oo.().TabIndex = 4;
			this.Oo.Oo.().Text = "输入新密码:";
			this.Ooo.oOoO0o0O_.().Location = new Point(13, 247);
			this.Ooo.oOoO0o0O_.().Name = "txtPassword1";
			this.Ooo.oOoO0o0O_.().PasswordChar = '*';
			this.Ooo.oOoO0o0O_.().Size = new Size(316, 21);
			this.Ooo.oOoO0o0O_.().TabIndex = 3;
			this.oO.0OO0o_O.().AutoSize = true;
			this.oO.0OO0o_O.().Location = new Point(13, 275);
			this.oO.0OO0o_O.().Name = "Label4";
			this.oO.0OO0o_O.().Size = new Size(71, 12);
			this.oO.0OO0o_O.().TabIndex = 6;
			this.oO.0OO0o_O.().Text = "重输新密码:";
			this.oO0o.0O_oO0_O.().Location = new Point(13, 294);
			this.oO0o.0O_oO0_O.().Name = "txtPassword2";
			this.oO0o.0O_oO0_O.().PasswordChar = '*';
			this.oO0o.0O_oO0_O.().Size = new Size(316, 21);
			this.oO0o.0O_oO0_O.().TabIndex = 4;
			this.OOO0_0oO.oOO.().AutoSize = true;
			this.OOO0_0oO.oOO.().Location = new Point(13, 203);
			this.OOO0_0oO.oOO.().Name = "Label5";
			this.OOO0_0oO.oOO.().Size = new Size(209, 12);
			this.OOO0_0oO.oOO.().TabIndex = 8;
			this.OOO0_0oO.oOO.().Text = "提示:如果无需修改密码，以下请留空:";
			this.oO.0OO0o_O.().Location = new Point(13, 73);
			this.oO.0OO0o_O.().Name = "cmbGroups";
			this.oO.0OO0o_O.().Size = new Size(316, 20);
			this.oO.0OO0o_O.().TabIndex = 1;
			this.O_00o_o_.o.().Location = new Point(87, 330);
			this.O_00o_o_.o.().Name = "btnOk";
			this.O_00o_o_.o.().Size = new Size(75, 23);
			this.O_00o_o_.o.().TabIndex = 5;
			this.O_00o_o_.o.().Text = "确定";
			this.O_00o_o_.o.().UseVisualStyleBackColor = true;
			this.o_oOoO.0_0_Oo.().DialogResult = DialogResult.Cancel;
			this.o_oOoO.0_0_Oo.().Location = new Point(168, 330);
			this.o_oOoO.0_0_Oo.().Name = "btnCancel";
			this.o_oOoO.0_0_Oo.().Size = new Size(75, 23);
			this.o_oOoO.0_0_Oo.().TabIndex = 6;
			this.o_oOoO.0_0_Oo.().Text = "取消";
			this.o_oOoO.0_0_Oo.().UseVisualStyleBackColor = true;
			this.O0O__0o_.0.().AutoSize = true;
			this.O0O__0o_.0.().Location = new Point(13, 99);
			this.O0O__0o_.0.().Name = "Label6";
			this.O0O__0o_.0.().Size = new Size(59, 12);
			this.O0O__0o_.0.().TabIndex = 9;
			this.O0O__0o_.0.().Text = "用户角色:";
			this.oO.0OO0o_O.().oO_OO._.(true);
			this.oO.0OO0o_O.().oO__O_0.O.(true);
			this.oO.0OO0o_O.().Oo0.O00Oo0O_0o.(0);
			this.oO.0OO0o_O.().Oo0.O00Oo0O_0o.("");
			this.oO.0OO0o_O.().oO_OO._.(0);
			this.oO.0OO0o_O.().o.0o.(0);
			this.oO.0OO0o_O.().ErrorInfo.ShowErrorMessage = false;
			this.oO.0OO0o_O.().oOOo.o.(true);
			this.oO.0OO0o_O.().Location = new Point(13, 117);
			this.oO.0OO0o_O.().O_Oo0.O.(11);
			this.oO.0OO0o_O.().OO_oo.0.(false);
			this.oO.0OO0o_O.().Name = "cmbRoles";
			this.oO.0OO0o_O.().O_Oo0.O.(BooleanEnum.Default);
			this.oO.0OO0o_O.().o_o.oOOOO0Oo_.(-1);
			this.oO.0OO0o_O.().oOO0OOoo_._0__.(null);
			this.oO.0OO0o_O.().O_Oo0.O.(null);
			this.oO.0OO0o_O.().O_Oo0.O.(',');
			this.oO.0OO0o_O.().Size = new Size(316, 21);
			this.oO.0OO0o_O.().TabIndex = 10;
			this.oO.0OO0o_O.().Tag = null;
			this.oO.0OO0o_O.().O_Oo0.O.("");
			this.oO.0OO0o_O.().VisibleButtons = DropDownControlButtonFlags.DropDown;
			this.oO.0OO0o_O.().VisualStyle = VisualStyle.System;
			this.o__0oO0.___.().Location = new Point(303, 160);
			this.o__0oO0.___.().Name = "btnTag";
			this.o__0oO0.___.().Size = new Size(28, 23);
			this.o__0oO0.___.().TabIndex = 11;
			this.o__0oO0.___.().Text = ">>";
			this.o__0oO0.___.().UseVisualStyleBackColor = true;
			this.oOO0oOo._0.().Location = new Point(13, 162);
			this.oOO0oOo._0.().Name = "txtTag";
			this.oOO0oOo._0.().Size = new Size(286, 21);
			this.oOO0oOo._0.().TabIndex = 13;
			this.o00o0.O.().AutoSize = true;
			this.o00o0.O.().Location = new Point(13, 144);
			this.o00o0.O.().Name = "Label7";
			this.o00o0.O.().Size = new Size(29, 12);
			this.o00o0.O.().TabIndex = 12;
			this.o00o0.O.().Text = "Tag:";
			base.AutoScaleDimensions = new SizeF(6f, 12f);
			base.AutoScaleMode = AutoScaleMode.Font;
			base.ClientSize = new Size(343, 365);
			base.Controls.Add(this.oOO0oOo._0.());
			base.Controls.Add(this.o00o0.O.());
			base.Controls.Add(this.o__0oO0.___.());
			base.Controls.Add(this.oO.0OO0o_O.());
			base.Controls.Add(this.O0O__0o_.0.());
			base.Controls.Add(this.o_oOoO.0_0_Oo.());
			base.Controls.Add(this.O_00o_o_.o.());
			base.Controls.Add(this.oO.0OO0o_O.());
			base.Controls.Add(this.OOO0_0oO.oOO.());
			base.Controls.Add(this.oO0o.0O_oO0_O.());
			base.Controls.Add(this.oO.0OO0o_O.());
			base.Controls.Add(this.Ooo.oOoO0o0O_.());
			base.Controls.Add(this.Oo.Oo.());
			base.Controls.Add(this.oOO.Oo0O000oO.());
			base.Controls.Add(this.O0O__0o_.0.());
			base.Controls.Add(this.O0.ooo0O_OO_0o.());
			base.FormBorderStyle = FormBorderStyle.FixedDialog;
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = "o.o..o.o";
			base.ShowIcon = false;
			base.ShowInTaskbar = false;
			base.StartPosition = FormStartPosition.CenterScreen;
			this.Text = "用户属性";
			((ISupportInitialize)this.oO.0OO0o_O.()).EndInit();
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		// Token: 0x060039A2 RID: 14754 RVA: 0x0019C9B6 File Offset: 0x0019ABB6
		[CompilerGenerated]
		internal virtual Label <<EMPTY_NAME>>()
		{
			return this.OO_o._00oOOO.;
		}

		// Token: 0x060039A3 RID: 14755 RVA: 0x0019C9BE File Offset: 0x0019ABBE
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(Label A_0)
		{
			this.OO_o._00oOOO. = A_0;
		}

		// Token: 0x060039A4 RID: 14756 RVA: 0x0019C9C7 File Offset: 0x0019ABC7
		[CompilerGenerated]
		internal virtual C1TextBox <<EMPTY_NAME>>()
		{
			return this.o.0O_O_0.;
		}

		// Token: 0x060039A5 RID: 14757 RVA: 0x0019C9CF File Offset: 0x0019ABCF
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1TextBox A_0)
		{
			this.o.0O_O_0. = A_0;
		}

		// Token: 0x060039A6 RID: 14758 RVA: 0x0019C9D8 File Offset: 0x0019ABD8
		[CompilerGenerated]
		internal virtual Label <<EMPTY_NAME>>()
		{
			return this.O_o_oOoo.Oo0_0.;
		}

		// Token: 0x060039A7 RID: 14759 RVA: 0x0019C9E0 File Offset: 0x0019ABE0
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(Label A_0)
		{
			this.O_o_oOoo.Oo0_0. = A_0;
		}

		// Token: 0x060039A8 RID: 14760 RVA: 0x0019C9E9 File Offset: 0x0019ABE9
		[CompilerGenerated]
		internal virtual Label <<EMPTY_NAME>>()
		{
			return this.o0oO00.0Oooo.;
		}

		// Token: 0x060039A9 RID: 14761 RVA: 0x0019C9F1 File Offset: 0x0019ABF1
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(Label A_0)
		{
			this.o0oO00.0Oooo. = A_0;
		}

		// Token: 0x060039AA RID: 14762 RVA: 0x0019C9FA File Offset: 0x0019ABFA
		[CompilerGenerated]
		internal virtual C1TextBox <<EMPTY_NAME>>()
		{
			return this.o_ooo0o_0.O_00.;
		}

		// Token: 0x060039AB RID: 14763 RVA: 0x0019CA02 File Offset: 0x0019AC02
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1TextBox A_0)
		{
			this.o_ooo0o_0.O_00. = A_0;
		}

		// Token: 0x060039AC RID: 14764 RVA: 0x0019CA0B File Offset: 0x0019AC0B
		[CompilerGenerated]
		internal virtual Label <<EMPTY_NAME>>()
		{
			return this.O0oo.o_.;
		}

		// Token: 0x060039AD RID: 14765 RVA: 0x0019CA13 File Offset: 0x0019AC13
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(Label A_0)
		{
			this.O0oo.o_. = A_0;
		}

		// Token: 0x060039AE RID: 14766 RVA: 0x0019CA1C File Offset: 0x0019AC1C
		[CompilerGenerated]
		internal virtual C1TextBox <<EMPTY_NAME>>()
		{
			return this.ooO_0O00oo.0.;
		}

		// Token: 0x060039AF RID: 14767 RVA: 0x0019CA24 File Offset: 0x0019AC24
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1TextBox A_0)
		{
			this.ooO_0O00oo.0. = A_0;
		}

		// Token: 0x060039B0 RID: 14768 RVA: 0x0019CA2D File Offset: 0x0019AC2D
		[CompilerGenerated]
		internal virtual Label <<EMPTY_NAME>>()
		{
			return this.O._Ooo0OO_O_Oo.;
		}

		// Token: 0x060039B1 RID: 14769 RVA: 0x0019CA35 File Offset: 0x0019AC35
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(Label A_0)
		{
			this.O._Ooo0OO_O_Oo. = A_0;
		}

		// Token: 0x060039B2 RID: 14770 RVA: 0x0019CA3E File Offset: 0x0019AC3E
		[CompilerGenerated]
		internal virtual C1ComboBox <<EMPTY_NAME>>()
		{
			return this.OO_o._00oOOO.;
		}

		// Token: 0x060039B3 RID: 14771 RVA: 0x0019CA46 File Offset: 0x0019AC46
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1ComboBox A_0)
		{
			this.OO_o._00oOOO. = A_0;
		}

		// Token: 0x060039B4 RID: 14772 RVA: 0x0019CA4F File Offset: 0x0019AC4F
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.OO_o._00oOOO.;
		}

		// Token: 0x060039B5 RID: 14773 RVA: 0x0019CA58 File Offset: 0x0019AC58
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.o_oOoO.0_0_Oo.);
			C1Button oo_o._00oOOO. = this.OO_o._00oOOO.;
			if (oo_o._00oOOO. != null)
			{
				oo_o._00oOOO..Click -= value;
			}
			this.OO_o._00oOOO. = A_0;
			oo_o._00oOOO. = this.OO_o._00oOOO.;
			if (oo_o._00oOOO. != null)
			{
				oo_o._00oOOO..Click += value;
			}
		}

		// Token: 0x060039B6 RID: 14774 RVA: 0x0019CA9B File Offset: 0x0019AC9B
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.O_o_oOoo.Oo0_0.;
		}

		// Token: 0x060039B7 RID: 14775 RVA: 0x0019CAA3 File Offset: 0x0019ACA3
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			this.O_o_oOoo.Oo0_0. = A_0;
		}

		// Token: 0x060039B8 RID: 14776 RVA: 0x0019CAAC File Offset: 0x0019ACAC
		[CompilerGenerated]
		internal virtual Label <<EMPTY_NAME>>()
		{
			return this.O0___._.;
		}

		// Token: 0x060039B9 RID: 14777 RVA: 0x0019CAB4 File Offset: 0x0019ACB4
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(Label A_0)
		{
			this.O0___._. = A_0;
		}

		// Token: 0x060039BA RID: 14778 RVA: 0x0019CABD File Offset: 0x0019ACBD
		[CompilerGenerated]
		internal virtual O_0Oo_00o <<EMPTY_NAME>>()
		{
			return this.OO_o._00oOOO.;
		}

		// Token: 0x060039BB RID: 14779 RVA: 0x0019CAC5 File Offset: 0x0019ACC5
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(O_0Oo_00o A_0)
		{
			this.OO_o._00oOOO. = A_0;
		}

		// Token: 0x060039BC RID: 14780 RVA: 0x0019CACE File Offset: 0x0019ACCE
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.o0oO00.0Oooo.;
		}

		// Token: 0x060039BD RID: 14781 RVA: 0x0019CAD8 File Offset: 0x0019ACD8
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.o__0oO0.___.);
			C1Button c1Button = this.o0oO00.0Oooo.;
			if (c1Button != null)
			{
				c1Button.Click -= value;
			}
			this.o0oO00.0Oooo. = A_0;
			c1Button = this.o0oO00.0Oooo.;
			if (c1Button != null)
			{
				c1Button.Click += value;
			}
		}

		// Token: 0x060039BE RID: 14782 RVA: 0x0019CB1B File Offset: 0x0019AD1B
		[CompilerGenerated]
		internal virtual C1TextBox <<EMPTY_NAME>>()
		{
			return this.o_o__.o_0o_.;
		}

		// Token: 0x060039BF RID: 14783 RVA: 0x0019CB23 File Offset: 0x0019AD23
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1TextBox A_0)
		{
			this.o_o__.o_0o_. = A_0;
		}

		// Token: 0x060039C0 RID: 14784 RVA: 0x0019CB2C File Offset: 0x0019AD2C
		[CompilerGenerated]
		internal virtual Label <<EMPTY_NAME>>()
		{
			return this.oo_.oO.;
		}

		// Token: 0x060039C1 RID: 14785 RVA: 0x0019CB34 File Offset: 0x0019AD34
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(Label A_0)
		{
			this.oo_.oO. = A_0;
		}

		// Token: 0x060039C2 RID: 14786 RVA: 0x0019CB40 File Offset: 0x0019AD40
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			int num;
			int num4;
			object obj3;
			try
			{
				IL_00:
				ProjectData.ClearProjectError();
				num = 1;
				IL_07:
				int num2 = 2;
				DataRow dataRow = null;
				IL_0B:
				num2 = 3;
				IEnumerator enumerator = this.o.0O_O_0..Rows.GetEnumerator();
				while (enumerator.MoveNext())
				{
					object obj = enumerator.Current;
					DataRow dataRow2 = (DataRow)obj;
					IL_2F:
					num2 = 4;
					if (!dataRow2.IsNull("Type") && Conversions.ToInteger(dataRow2["Type"]) == 5)
					{
						IL_53:
						num2 = 5;
						dataRow = dataRow2;
						break;
					}
					IL_5A:
					num2 = 7;
				}
				IL_65:
				num2 = 8;
				if (enumerator is IDisposable)
				{
					(enumerator as IDisposable).Dispose();
				}
				IL_7C:
				num2 = 9;
				if (dataRow == null || dataRow.IsNull("Config"))
				{
					goto IL_CF;
				}
				IL_8F:
				num2 = 10;
				string[] collection = Conversions.ToString(dataRow["Config"]).Split(new char[]
				{
					'\n',
					'\r'
				}, StringSplitOptions.RemoveEmptyEntries);
				IL_BA:
				num2 = 11;
				this.oO.0OO0o_O.().Items.AddRange(collection);
				IL_CF:
				num2 = 12;
				dataRow = null;
				IL_D4:
				num2 = 13;
				IEnumerator enumerator2 = this.o.0O_O_0..Rows.GetEnumerator();
				while (enumerator2.MoveNext())
				{
					object obj2 = enumerator2.Current;
					DataRow dataRow3 = (DataRow)obj2;
					IL_F9:
					num2 = 14;
					if (!dataRow3.IsNull("Type") && Conversions.ToInteger(dataRow3["Type"]) == 6)
					{
						IL_11E:
						num2 = 15;
						dataRow = dataRow3;
						break;
					}
					IL_126:
					num2 = 17;
				}
				IL_132:
				num2 = 18;
				if (enumerator2 is IDisposable)
				{
					(enumerator2 as IDisposable).Dispose();
				}
				IL_14A:
				num2 = 19;
				if (dataRow == null || dataRow.IsNull("Config"))
				{
					goto IL_1A7;
				}
				IL_15D:
				num2 = 20;
				string[] array = Conversions.ToString(dataRow["Config"]).Split(new char[]
				{
					'\n',
					'\r'
				}, StringSplitOptions.RemoveEmptyEntries);
				IL_188:
				num2 = 21;
				if (array.Length <= 0)
				{
					goto IL_1A7;
				}
				IL_192:
				num2 = 22;
				this.oO.0OO0o_O.().oo_oOO_._.().AddRange(array);
				IL_1A7:
				num2 = 23;
				if (OO_00oOO.User.Type != UserTypeEnum.User && OO_00oOO.User.Type != UserTypeEnum.Default)
				{
					goto IL_20F;
				}
				IL_1C4:
				num2 = 24;
				this.O0O__0o_.0.().Enabled = false;
				IL_1D3:
				num2 = 25;
				this.oO.0OO0o_O.().Enabled = false;
				IL_1E2:
				num2 = 26;
				this.oO.0OO0o_O.().Enabled = false;
				IL_1F1:
				num2 = 27;
				this.o__0oO0.___.().Enabled = false;
				IL_200:
				num2 = 28;
				this.oOO0oOo._0.().Enabled = false;
				IL_20F:
				goto IL_2D5;
				IL_214:
				int num3 = num4 + 1;
				num4 = 0;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num3);
				IL_296:
				goto IL_2CA;
				IL_298:
				num4 = num2;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num);
				IL_2A8:;
			}
			catch when (endfilter(obj3 is Exception & num != 0 & num4 == 0))
			{
				Exception ex = (Exception)obj4;
				goto IL_298;
			}
			IL_2CA:
			throw ProjectData.CreateProjectError(-2146828237);
			IL_2D5:
			if (num4 != 0)
			{
				ProjectData.ClearProjectError();
			}
		}

		// Token: 0x060039C3 RID: 14787 RVA: 0x0019CE48 File Offset: 0x0019B048
		public OOO\u3002\u3002\u3000o\u3002_\u3002\u3002(DataRow A_0, DataTable A_1)
		{
			base.Load += this.O_00o_o_.o.;
			base.FormClosed += this.o__0oO0.___.;
			this.o.0O_O_0. = new UserProperty();
			this.Ooo.oOoO0o0O_.();
			Main.O0.oOO00..O_00_ooO_o_.O.(base.Controls, "(default)");
			this.o.0O_O_0. = A_0;
			this.o.0O_O_0. = A_1;
			if (A_0 != null)
			{
				this.O0O__0o_.0.().Value = Conversions.ToString(A_0["Name"]);
				if (!A_0.IsNull("Config"))
				{
					O__OO0__O.oO_OO0.OOoOO.(this.o.0O_O_0., Conversions.ToString(A_0["Config"]), '\v');
				}
				this.oO.0OO0o_O.().Value = this.o.0O_O_0..Group;
				this.oO.0OO0o_O.().Value = this.o.0O_O_0..Role;
				this.oOO0oOo._0.().Value = this.o.0O_O_0..Tag;
			}
			this.Ooo.oOoO0o0O_.().TrimEnd = false;
			this.oO0o.0O_oO0_O.().TrimEnd = false;
			this.Ooo.oOoO0o0O_.().TrimStart = false;
			this.oO0o.0O_oO0_O.().TrimStart = false;
		}

		// Token: 0x060039C4 RID: 14788 RVA: 0x0019CF70 File Offset: 0x0019B170
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			int num;
			int num4;
			object obj;
			try
			{
				IL_00:
				ProjectData.ClearProjectError();
				num = 1;
				IL_07:
				int num2 = 2;
				if (this.o.0O_O_0. != null && Operators.CompareString(Conversions.ToString(this.o.0O_O_0.["Name"]).Trim(), this.O0O__0o_.0.().Text.Trim(), true) == 0)
				{
					goto IL_86;
				}
				IL_43:
				num2 = 3;
				if (!O__OO0__O.Oo_.o_00oo.(this.o.0O_O_0..Columns["Name"], this.O0O__0o_.0.().Text))
				{
					goto IL_86;
				}
				IL_6C:
				num2 = 4;
				MessageBox.Show("已经存在同名用户！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
				goto IL_5E1;
				IL_86:
				num2 = 6;
				if (this.o.0O_O_0. != null)
				{
					goto IL_E4;
				}
				IL_90:
				num2 = 7;
				this.o.0O_O_0. = this.o.0O_O_0..NewRow();
				IL_A3:
				num2 = 8;
				this.o.0O_O_0.["Type"] = UserTypeEnum.User;
				IL_BB:
				num2 = 9;
				this.o.0O_O_0..Type = UserTypeEnum.User;
				IL_CA:
				num2 = 10;
				this.o.0O_O_0..PassWord = o__Oo__OOO0_.MD5Encrypt("888");
				goto IL_110;
				IL_E4:
				num2 = 12;
				bool flag = Operators.CompareString(this.o.0O_O_0.["Name"].ToString(), OO_00oOO.User.Name, true) == 0;
				IL_110:
				num2 = 13;
				this.o.0O_O_0.["Name"] = this.O0O__0o_.0.().Text.Trim();
				IL_133:
				num2 = 14;
				this.o.0O_O_0..Group = this.oO.0OO0o_O.().Text.Trim();
				IL_151:
				num2 = 15;
				this.o.0O_O_0..Role = this.oO.0OO0o_O.().Text.Trim();
				IL_16F:
				num2 = 16;
				this.o.0O_O_0..Tag = this.oOO0oOo._0.().Text.Trim();
				IL_18D:
				num2 = 17;
				if (Operators.CompareString(this.Ooo.oOoO0o0O_.().Text, this.oO0o.0O_oO0_O.().Text, true) != 0 || Operators.CompareString(this.Ooo.oOoO0o0O_.().Text, "", true) <= 0)
				{
					goto IL_252;
				}
				IL_1CD:
				num2 = 18;
				if (this.o.0O_O_0..Type != UserTypeEnum.Developer && this.o.0O_O_0..Type != UserTypeEnum.Administrator)
				{
					goto IL_232;
				}
				IL_1EB:
				num2 = 19;
				this.o.0O_O_0..PassWord = o__Oo__OOO0_.MD5Encrypt(o__Oo__OOO0_.o__0__.o0o0O_.(this.Ooo.oOoO0o0O_.().Text, O00O0_oo_.O.oO__o.().Substring(0, 8), O00O0_oo_.O.oO__o.().Substring(O00O0_oo_.O.oO__o.().Length - 8)));
				goto IL_28E;
				IL_232:
				num2 = 21;
				this.o.0O_O_0..PassWord = o__Oo__OOO0_.MD5Encrypt(this.Ooo.oOoO0o0O_.().Text);
				goto IL_28E;
				IL_252:
				num2 = 23;
				if (Operators.CompareString(this.Ooo.oOoO0o0O_.().Text, this.oO0o.0O_oO0_O.().Text, true) == 0)
				{
					goto IL_28E;
				}
				IL_273:
				num2 = 24;
				MessageBox.Show("两次输入的密码不一致！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
				goto IL_5E1;
				IL_28E:
				num2 = 26;
				this.o.0O_O_0.["Config"] = O__OO0__O.O.__.(this.o.0O_O_0., false, '\v', false);
				IL_2B0:
				num2 = 27;
				if (!flag)
				{
					goto IL_33B;
				}
				IL_2B9:
				num2 = 28;
				OO_00oOO.User.Password = this.o.0O_O_0..PassWord;
				IL_2D1:
				num2 = 29;
				OO_00oOO.User.Group = this.o.0O_O_0..Group;
				IL_2E9:
				num2 = 30;
				OO_00oOO.User.Roles = this.o.0O_O_0..Role;
				IL_301:
				num2 = 31;
				OO_00oOO.User.Tag = this.o.0O_O_0..Tag;
				IL_319:
				num2 = 32;
				OO_00oOO.User.Name = this.o.0O_O_0.["Name"].ToString();
				IL_33B:
				num2 = 33;
				if (this.o.0O_O_0..RowState != DataRowState.Detached)
				{
					goto IL_365;
				}
				IL_34C:
				num2 = 34;
				this.o.0O_O_0..Rows.Add(this.o.0O_O_0.);
				IL_365:
				num2 = 35;
				O00O0_oo_.O__o00o0.Ooo..HasUsers = true;
				IL_373:
				num2 = 36;
				O00O0_oo_.O__o00o0.Ooo..o0.O_Ooo_O_.(true, false);
				IL_382:
				num2 = 37;
				if (this.o.0O_O_0. == O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.O0o.oOooOO___O.()])
				{
					goto IL_46F;
				}
				IL_3A4:
				num2 = 38;
				if (!this.o.0O_O_0..Table.Columns.Contains("Row") || this.o.0O_O_0..IsNull("Row"))
				{
					goto IL_46F;
				}
				IL_3DB:
				num2 = 39;
				DataRow dataRow = (DataRow)this.o.0O_O_0.["Row"];
				IL_3F5:
				num2 = 40;
				dataRow["Name"] = RuntimeHelpers.GetObjectValue(this.o.0O_O_0.["Name"]);
				IL_419:
				num2 = 41;
				dataRow["Type"] = RuntimeHelpers.GetObjectValue(this.o.0O_O_0.["Type"]);
				IL_43D:
				num2 = 42;
				dataRow["Config"] = RuntimeHelpers.GetObjectValue(this.o.0O_O_0.["Config"]);
				IL_461:
				num2 = 43;
				this.o.0O_O_0..AcceptChanges();
				IL_46F:
				num2 = 44;
				OooOOoOOo.OoO_0_OoO_._.(O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.O0o.oOooOO___O.()], true);
				IL_48C:
				num2 = 45;
				if (O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.O0o.oOooOO___O.()] == this.o.0O_O_0. || this.o.0O_O_0. == null)
				{
					goto IL_4C2;
				}
				IL_4B3:
				num2 = 46;
				OooOOoOOo.OoO_0_OoO_._.(this.o.0O_O_0., true);
				IL_4C2:
				num2 = 47;
				DataTable dataTable = O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.O_Ooo_0.OOooO.()];
				IL_4DB:
				num2 = 48;
				UserTypeEnum userTypeEnum = (UserTypeEnum)Conversions.ToInteger(this.o.0O_O_0.["Type"]);
				IL_4F5:
				num2 = 49;
				if (userTypeEnum != UserTypeEnum.Administrator && userTypeEnum != UserTypeEnum.Developer)
				{
					goto IL_5D4;
				}
				IL_504:
				num2 = 50;
				if (userTypeEnum != UserTypeEnum.Administrator)
				{
					goto IL_514;
				}
				IL_50C:
				num2 = 51;
				oooOo oooOo = oooOo.oOo.00.;
				goto IL_51A;
				IL_514:
				num2 = 53;
				oooOo = oooOo.Oo0O.Oo.;
				IL_51A:
				num2 = 54;
				DataRow dataRow2 = dataTable.Rows.Find(new object[]
				{
					"Config",
					oooOo
				});
				IL_543:
				num2 = 55;
				if (dataRow2 != null)
				{
					goto IL_591;
				}
				IL_54A:
				num2 = 56;
				dataRow2 = dataTable.NewRow();
				IL_556:
				num2 = 57;
				dataRow2["Name"] = "Config";
				IL_56A:
				num2 = 58;
				dataRow2["Type"] = oooOo;
				IL_580:
				num2 = 59;
				dataTable.Rows.Add(dataRow2);
				IL_591:
				num2 = 60;
				dataRow2["Config"] = o__Oo__OOO0_.MD5Encrypt(this.o.0O_O_0..PassWord).Substring(0, 8);
				IL_5B7:
				num2 = 61;
				OooOOoOOo.OoO_0_OoO_._.(O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.O_Ooo_0.OOooO.()], true);
				IL_5D4:
				dataTable = null;
				IL_5D7:
				num2 = 63;
				base.DialogResult = DialogResult.OK;
				IL_5E1:
				goto IL_733;
				IL_5E6:
				int num3 = num4 + 1;
				num4 = 0;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num3);
				IL_6F4:
				goto IL_728;
				IL_6F6:
				num4 = num2;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num);
				IL_706:;
			}
			catch when (endfilter(obj is Exception & num != 0 & num4 == 0))
			{
				Exception ex = (Exception)obj2;
				goto IL_6F6;
			}
			IL_728:
			throw ProjectData.CreateProjectError(-2146828237);
			IL_733:
			if (num4 != 0)
			{
				ProjectData.ClearProjectError();
			}
		}

		// Token: 0x060039C5 RID: 14789 RVA: 0x0019D6D4 File Offset: 0x0019B8D4
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			O\u3000\u3002\u3002 o_u3000_u3002_u = new O\u3000\u3002\u3002();
			o_u3000_u3002_u.Text = "用户附加属性";
			o_u3000_u3002_u.OoO__00O.0_0_o.().Value = this.oOO0oOo._0.().Text;
			if (o_u3000_u3002_u.ShowDialog() == DialogResult.OK)
			{
				if (Operators.CompareString(o_u3000_u3002_u.OoO__00O.0_0_o.().Text, "", true) > 0)
				{
					o_u3000_u3002_u.OoO__00O.0_0_o.().Value = o_u3000_u3002_u.OoO__00O.0_0_o.().Text.Replace("\v", "");
				}
				this.oOO0oOo._0.().Value = o_u3000_u3002_u.OoO__00O.0_0_o.().Text;
			}
		}

		// Token: 0x060039C6 RID: 14790 RVA: 0x0019D765 File Offset: 0x0019B965
		private void <<EMPTY_NAME>>(object A_0, FormClosedEventArgs A_1)
		{
			Main.O0.oOO00..O.O_____00.(base.Controls);
		}

		// Token: 0x04001796 RID: 6038
		private IContainer <<EMPTY_NAME>>;

		// Token: 0x04001797 RID: 6039
		[CompilerGenerated]
		private Label <<EMPTY_NAME>>;

		// Token: 0x04001798 RID: 6040
		[CompilerGenerated]
		private C1TextBox <<EMPTY_NAME>>;

		// Token: 0x04001799 RID: 6041
		[CompilerGenerated]
		private Label <<EMPTY_NAME>>;

		// Token: 0x0400179A RID: 6042
		[CompilerGenerated]
		private Label <<EMPTY_NAME>>;

		// Token: 0x0400179B RID: 6043
		[CompilerGenerated]
		private C1TextBox <<EMPTY_NAME>>;

		// Token: 0x0400179C RID: 6044
		[CompilerGenerated]
		private Label <<EMPTY_NAME>>;

		// Token: 0x0400179D RID: 6045
		[CompilerGenerated]
		private C1TextBox <<EMPTY_NAME>>;

		// Token: 0x0400179E RID: 6046
		[CompilerGenerated]
		private Label <<EMPTY_NAME>>;

		// Token: 0x0400179F RID: 6047
		[CompilerGenerated]
		private C1ComboBox <<EMPTY_NAME>>;

		// Token: 0x040017A0 RID: 6048
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x040017A1 RID: 6049
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x040017A2 RID: 6050
		[CompilerGenerated]
		private Label <<EMPTY_NAME>>;

		// Token: 0x040017A3 RID: 6051
		[CompilerGenerated]
		private O_0Oo_00o <<EMPTY_NAME>>;

		// Token: 0x040017A4 RID: 6052
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x040017A5 RID: 6053
		[CompilerGenerated]
		private C1TextBox <<EMPTY_NAME>>;

		// Token: 0x040017A6 RID: 6054
		[CompilerGenerated]
		private Label <<EMPTY_NAME>>;

		// Token: 0x040017A7 RID: 6055
		private DataRow <<EMPTY_NAME>>;

		// Token: 0x040017A8 RID: 6056
		private UserProperty <<EMPTY_NAME>>;

		// Token: 0x040017A9 RID: 6057
		private DataTable <<EMPTY_NAME>>;
	}
}
