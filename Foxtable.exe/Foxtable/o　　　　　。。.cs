using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using C1.Win.C1Input;
using Foxtable.Syscmd;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x02000360 RID: 864
	[DesignerGenerated]
	internal partial class o\u3000\u3000\u3000\u3000\u3000\u3002\u3002\u3000 : Form
	{
		// Token: 0x060035F4 RID: 13812 RVA: 0x00176814 File Offset: 0x00174A14
		[DebuggerNonUserCode]
		protected virtual void <<EMPTY_NAME>>(bool A_0)
		{
			try
			{
				if (A_0 && this.oo0o_0_0._0. != null)
				{
					this.oo0o_0_0._0..Dispose();
				}
			}
			finally
			{
				base.Dispose(A_0);
			}
		}

		// Token: 0x060035F5 RID: 13813 RVA: 0x00176854 File Offset: 0x00174A54
		[DebuggerStepThrough]
		private void <<EMPTY_NAME>>()
		{
			this.o_.o0Oo.(new TextBox());
			this.o_.o0Oo.(new Label());
			this.OO.__o00O_.(new C1Button());
			this.O0_o.0o0.(new C1Button());
			this.oO__.O.(new C1Button());
			this.ooOoooo0_0.oo.(new C1Button());
			this.oOO00O.000_0.(new C1Button());
			this.Ooo_.___OO.(new C1Button());
			this.o0ooO_._0o__.(new C1Button());
			this.o_00O.0OoOO__.(new C1Button());
			this.Oo0oo0_O.O00O.(new C1Button());
			this.O_O_O0O0_.O_o.(new C1Button());
			this.OO__0o.0.(new C1Button());
			this.OO.____0O.(new C1Button());
			this.oOOo._O00__.(new C1Button());
			this.o.OoOO0o.(new C1Button());
			this.O_.OOO.(new C1Button());
			this.o._oo00.(new C1Button());
			this.O_.0_ooO00__0.(new C1Button());
			this.Oo_oOoO.OO.(new C1Button());
			this.O0Oo_oO0.0.(new C1Button());
			this.oO0O_oooO0.0__.(new C1Button());
			this.o0_.OooO0.(new C1Button());
			this.o_0o.O_o.(new C1Button());
			this.OOoOO.O.(new C1Button());
			this.OO.0Ooo_oo.(new C1Button());
			this.O0o.Ooo___Oo_.(new ListBox());
			this.o_.o0Oo.(new ListBox());
			((ISupportInitialize)this.oo.0_.()).BeginInit();
			((ISupportInitialize)this.OO.o_0o.()).BeginInit();
			((ISupportInitialize)this.O__o0_O.OO.()).BeginInit();
			((ISupportInitialize)this.O._O0oOo0o_0_o.()).BeginInit();
			((ISupportInitialize)this.o0_._oOooO__.()).BeginInit();
			((ISupportInitialize)this.oo__o_.ooo__O.()).BeginInit();
			((ISupportInitialize)this.OoOOo_.oo_ooO.()).BeginInit();
			((ISupportInitialize)this.o0oOOo_O.0O0.()).BeginInit();
			((ISupportInitialize)this.O0_o.00ooO.()).BeginInit();
			((ISupportInitialize)this.o0__.O0.()).BeginInit();
			((ISupportInitialize)this.OoO0_.Ooo_0_0o.()).BeginInit();
			((ISupportInitialize)this.o_00_.O0o.()).BeginInit();
			((ISupportInitialize)this.O__oo_Oo.o_oO0.()).BeginInit();
			((ISupportInitialize)this.OO_0O_Ooo.O0.()).BeginInit();
			((ISupportInitialize)this.o__0_o_o_0._0o.()).BeginInit();
			((ISupportInitialize)this.OO.__o00O_.()).BeginInit();
			((ISupportInitialize)this.O_o0.00O.()).BeginInit();
			((ISupportInitialize)this.oo0_.o__.()).BeginInit();
			((ISupportInitialize)this.OO_OO0O_.0o.()).BeginInit();
			((ISupportInitialize)this.oO__0O.o.()).BeginInit();
			((ISupportInitialize)this.O0.O_o0.()).BeginInit();
			((ISupportInitialize)this.o0oO_o_.oO_O00.()).BeginInit();
			((ISupportInitialize)this.o.o_OO000o_oO.()).BeginInit();
			((ISupportInitialize)this.o0OOO.oOo.()).BeginInit();
			base.SuspendLayout();
			this.o.OoOO0o.().Location = new Point(13, 33);
			this.o.OoOO0o.().Multiline = true;
			this.o.OoOO0o.().Name = "txtExpression";
			this.o.OoOO0o.().Size = new Size(567, 73);
			this.o.OoOO0o.().TabIndex = 0;
			this.o.OoOO0o.().AutoSize = true;
			this.o.OoOO0o.().Location = new Point(13, 13);
			this.o.OoOO0o.().Name = "Label1";
			this.o.OoOO0o.().Size = new Size(131, 12);
			this.o.OoOO0o.().TabIndex = 1;
			this.o.OoOO0o.().Text = "请输入筛选条件表达式:";
			this.oo.0_.().DialogResult = DialogResult.OK;
			this.oo.0_.().Location = new Point(424, 349);
			this.oo.0_.().Name = "Button1";
			this.oo.0_.().Size = new Size(75, 23);
			this.oo.0_.().TabIndex = 3;
			this.oo.0_.().Text = "确定";
			this.oo.0_.().UseVisualStyleBackColor = true;
			this.OO.o_0o.().DialogResult = DialogResult.Cancel;
			this.OO.o_0o.().Location = new Point(505, 349);
			this.OO.o_0o.().Name = "Button2";
			this.OO.o_0o.().Size = new Size(75, 23);
			this.OO.o_0o.().TabIndex = 4;
			this.OO.o_0o.().Text = "取消";
			this.OO.o_0o.().UseVisualStyleBackColor = true;
			this.O__o0_O.OO.().Location = new Point(393, 112);
			this.O__o0_O.OO.().Name = "Button20";
			this.O__o0_O.OO.().Size = new Size(22, 23);
			this.O__o0_O.OO.().TabIndex = 21;
			this.O__o0_O.OO.().Text = "'";
			this.O__o0_O.OO.().UseVisualStyleBackColor = true;
			this.O._O0oOo0o_0_o.().Location = new Point(324, 112);
			this.O._O0oOo0o_0_o.().Name = "Button19";
			this.O._O0oOo0o_0_o.().Size = new Size(22, 23);
			this.O._O0oOo0o_0_o.().TabIndex = 18;
			this.O._O0oOo0o_0_o.().Text = "[";
			this.O._O0oOo0o_0_o.().UseVisualStyleBackColor = true;
			this.o0_._oOooO__.().Location = new Point(347, 112);
			this.o0_._oOooO__.().Name = "Button18";
			this.o0_._oOooO__.().Size = new Size(22, 23);
			this.o0_._oOooO__.().TabIndex = 19;
			this.o0_._oOooO__.().Text = "]";
			this.o0_._oOooO__.().UseVisualStyleBackColor = true;
			this.oo__o_.ooo__O.().Location = new Point(301, 112);
			this.oo__o_.ooo__O.().Name = "Button3";
			this.oo__o_.ooo__O.().Size = new Size(22, 23);
			this.oo__o_.ooo__O.().TabIndex = 17;
			this.oo__o_.ooo__O.().Text = ")";
			this.oo__o_.ooo__O.().UseVisualStyleBackColor = true;
			this.OoOOo_.oo_ooO.().Location = new Point(278, 112);
			this.OoOOo_.oo_ooO.().Name = "Button17";
			this.OoOOo_.oo_ooO.().Size = new Size(22, 23);
			this.OoOOo_.oo_ooO.().TabIndex = 16;
			this.OoOOo_.oo_ooO.().Text = "(";
			this.OoOOo_.oo_ooO.().UseVisualStyleBackColor = true;
			this.o0oOOo_O.0O0.().Location = new Point(370, 112);
			this.o0oOOo_O.0O0.().Name = "Button16";
			this.o0oOOo_O.0O0.().Size = new Size(22, 23);
			this.o0oOOo_O.0O0.().TabIndex = 20;
			this.o0oOOo_O.0O0.().Text = "#";
			this.o0oOOo_O.0O0.().UseVisualStyleBackColor = true;
			this.O0_o.00ooO.().Location = new Point(416, 112);
			this.O0_o.00ooO.().Name = "Button15";
			this.O0_o.00ooO.().Size = new Size(41, 23);
			this.O0_o.00ooO.().TabIndex = 22;
			this.O0_o.00ooO.().Text = "Like";
			this.O0_o.00ooO.().UseVisualStyleBackColor = true;
			this.o0__.O0.().Location = new Point(458, 112);
			this.o0__.O0.().Name = "Button14";
			this.o0__.O0.().Size = new Size(25, 23);
			this.o0__.O0.().TabIndex = 23;
			this.o0__.O0.().Text = "In";
			this.o0__.O0.().UseVisualStyleBackColor = true;
			this.OoO0_.Ooo_0_0o.().Location = new Point(543, 112);
			this.OoO0_.Ooo_0_0o.().Name = "Button13";
			this.OoO0_.Ooo_0_0o.().Size = new Size(37, 23);
			this.OoO0_.Ooo_0_0o.().TabIndex = 26;
			this.OoO0_.Ooo_0_0o.().Text = "Null";
			this.OoO0_.Ooo_0_0o.().UseVisualStyleBackColor = true;
			this.o_00_.O0o.().Location = new Point(128, 112);
			this.o_00_.O0o.().Name = "Button12";
			this.o_00_.O0o.().Size = new Size(22, 23);
			this.o_00_.O0o.().TabIndex = 10;
			this.o_00_.O0o.().Text = "=";
			this.o_00_.O0o.().UseVisualStyleBackColor = true;
			this.O__oo_Oo.o_oO0.().Location = new Point(251, 112);
			this.O__oo_Oo.o_oO0.().Name = "Button11";
			this.O__oo_Oo.o_oO0.().Size = new Size(26, 23);
			this.O__oo_Oo.o_oO0.().TabIndex = 15;
			this.O__oo_Oo.o_oO0.().Text = "<>";
			this.O__oo_Oo.o_oO0.().UseVisualStyleBackColor = true;
			this.OO_0O_Ooo.O0.().Location = new Point(224, 112);
			this.OO_0O_Ooo.O0.().Name = "Button10";
			this.OO_0O_Ooo.O0.().Size = new Size(26, 23);
			this.OO_0O_Ooo.O0.().TabIndex = 14;
			this.OO_0O_Ooo.O0.().Text = ">=";
			this.OO_0O_Ooo.O0.().UseVisualStyleBackColor = true;
			this.o__0_o_o_0._0o.().Location = new Point(197, 112);
			this.o__0_o_o_0._0o.().Name = "Button9";
			this.o__0_o_o_0._0o.().Size = new Size(26, 23);
			this.o__0_o_o_0._0o.().TabIndex = 13;
			this.o__0_o_o_0._0o.().Text = "<=";
			this.o__0_o_o_0._0o.().UseVisualStyleBackColor = true;
			this.OO.__o00O_.().Location = new Point(174, 112);
			this.OO.__o00O_.().Name = "Button8";
			this.OO.__o00O_.().Size = new Size(22, 23);
			this.OO.__o00O_.().TabIndex = 12;
			this.OO.__o00O_.().Text = ">";
			this.OO.__o00O_.().UseVisualStyleBackColor = true;
			this.O_o0.00O.().Location = new Point(151, 112);
			this.O_o0.00O.().Name = "Button7";
			this.O_o0.00O.().Size = new Size(22, 23);
			this.O_o0.00O.().TabIndex = 11;
			this.O_o0.00O.().Text = "<";
			this.O_o0.00O.().UseVisualStyleBackColor = true;
			this.oo0_.o__.().Location = new Point(105, 112);
			this.oo0_.o__.().Name = "Button6";
			this.oo0_.o__.().Size = new Size(22, 23);
			this.oo0_.o__.().TabIndex = 9;
			this.oo0_.o__.().Text = "%";
			this.oo0_.o__.().UseVisualStyleBackColor = true;
			this.OO_OO0O_.0o.().Location = new Point(82, 112);
			this.OO_OO0O_.0o.().Name = "Button5";
			this.OO_OO0O_.0o.().Size = new Size(22, 23);
			this.OO_OO0O_.0o.().TabIndex = 8;
			this.OO_OO0O_.0o.().Text = "/";
			this.OO_OO0O_.0o.().UseVisualStyleBackColor = true;
			this.oO__0O.o.().Location = new Point(59, 112);
			this.oO__0O.o.().Name = "Button4";
			this.oO__0O.o.().Size = new Size(22, 23);
			this.oO__0O.o.().TabIndex = 7;
			this.oO__0O.o.().Text = "*";
			this.oO__0O.o.().UseVisualStyleBackColor = true;
			this.O0.O_o0.().Location = new Point(36, 112);
			this.O0.O_o0.().Name = "Button21";
			this.O0.O_o0.().Size = new Size(22, 23);
			this.O0.O_o0.().TabIndex = 6;
			this.O0.O_o0.().Text = "-";
			this.O0.O_o0.().UseVisualStyleBackColor = true;
			this.o0oO_o_.oO_O00.().Location = new Point(13, 112);
			this.o0oO_o_.oO_O00.().Name = "Button22";
			this.o0oO_o_.oO_O00.().Size = new Size(22, 23);
			this.o0oO_o_.oO_O00.().TabIndex = 5;
			this.o0oO_o_.oO_O00.().Text = "+";
			this.o0oO_o_.oO_O00.().UseVisualStyleBackColor = true;
			this.o.o_OO000o_oO.().Location = new Point(484, 112);
			this.o.o_OO000o_oO.().Name = "Button23";
			this.o.o_OO000o_oO.().Size = new Size(30, 23);
			this.o.o_OO000o_oO.().TabIndex = 24;
			this.o.o_OO000o_oO.().Text = "And";
			this.o.o_OO000o_oO.().UseVisualStyleBackColor = true;
			this.o0OOO.oOo.().Location = new Point(515, 112);
			this.o0OOO.oOo.().Name = "Button24";
			this.o0OOO.oOo.().Size = new Size(27, 23);
			this.o0OOO.oOo.().TabIndex = 25;
			this.o0OOO.oOo.().Text = "Or";
			this.o0OOO.oOo.().UseVisualStyleBackColor = true;
			this.O00.OO.().FormattingEnabled = true;
			this.O00.OO.().IntegralHeight = false;
			this.O00.OO.().ItemHeight = 12;
			this.O00.OO.().Location = new Point(226, 153);
			this.O00.OO.().Name = "ColumnList";
			this.O00.OO.().Size = new Size(354, 181);
			this.O00.OO.().TabIndex = 2;
			this.o.OoOO0o.().FormattingEnabled = true;
			this.o.OoOO0o.().IntegralHeight = false;
			this.o.OoOO0o.().ItemHeight = 12;
			this.o.OoOO0o.().Items.AddRange(new object[]
			{
				"Convert",
				"Len",
				"IsNull",
				"IIF",
				"Trim",
				"SubString"
			});
			this.o.OoOO0o.().Location = new Point(13, 153);
			this.o.OoOO0o.().Name = "FunctionList";
			this.o.OoOO0o.().Size = new Size(207, 181);
			this.o.OoOO0o.().TabIndex = 1;
			base.AutoScaleDimensions = new SizeF(6f, 12f);
			base.AutoScaleMode = AutoScaleMode.Font;
			base.ClientSize = new Size(593, 384);
			base.Controls.Add(this.O00.OO.());
			base.Controls.Add(this.o.OoOO0o.());
			base.Controls.Add(this.o0OOO.oOo.());
			base.Controls.Add(this.o.o_OO000o_oO.());
			base.Controls.Add(this.O__o0_O.OO.());
			base.Controls.Add(this.O._O0oOo0o_0_o.());
			base.Controls.Add(this.o0_._oOooO__.());
			base.Controls.Add(this.oo__o_.ooo__O.());
			base.Controls.Add(this.OoOOo_.oo_ooO.());
			base.Controls.Add(this.o0oOOo_O.0O0.());
			base.Controls.Add(this.O0_o.00ooO.());
			base.Controls.Add(this.o0__.O0.());
			base.Controls.Add(this.OoO0_.Ooo_0_0o.());
			base.Controls.Add(this.o_00_.O0o.());
			base.Controls.Add(this.O__oo_Oo.o_oO0.());
			base.Controls.Add(this.OO_0O_Ooo.O0.());
			base.Controls.Add(this.o__0_o_o_0._0o.());
			base.Controls.Add(this.OO.__o00O_.());
			base.Controls.Add(this.O_o0.00O.());
			base.Controls.Add(this.oo0_.o__.());
			base.Controls.Add(this.OO_OO0O_.0o.());
			base.Controls.Add(this.oO__0O.o.());
			base.Controls.Add(this.O0.O_o0.());
			base.Controls.Add(this.o0oO_o_.oO_O00.());
			base.Controls.Add(this.OO.o_0o.());
			base.Controls.Add(this.oo.0_.());
			base.Controls.Add(this.o.OoOO0o.());
			base.Controls.Add(this.o.OoOO0o.());
			base.FormBorderStyle = FormBorderStyle.FixedDialog;
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = "o1O.o0..0.";
			base.ShowIcon = false;
			base.ShowInTaskbar = false;
			base.StartPosition = FormStartPosition.CenterParent;
			this.Text = "编辑筛选表达式";
			((ISupportInitialize)this.oo.0_.()).EndInit();
			((ISupportInitialize)this.OO.o_0o.()).EndInit();
			((ISupportInitialize)this.O__o0_O.OO.()).EndInit();
			((ISupportInitialize)this.O._O0oOo0o_0_o.()).EndInit();
			((ISupportInitialize)this.o0_._oOooO__.()).EndInit();
			((ISupportInitialize)this.oo__o_.ooo__O.()).EndInit();
			((ISupportInitialize)this.OoOOo_.oo_ooO.()).EndInit();
			((ISupportInitialize)this.o0oOOo_O.0O0.()).EndInit();
			((ISupportInitialize)this.O0_o.00ooO.()).EndInit();
			((ISupportInitialize)this.o0__.O0.()).EndInit();
			((ISupportInitialize)this.OoO0_.Ooo_0_0o.()).EndInit();
			((ISupportInitialize)this.o_00_.O0o.()).EndInit();
			((ISupportInitialize)this.O__oo_Oo.o_oO0.()).EndInit();
			((ISupportInitialize)this.OO_0O_Ooo.O0.()).EndInit();
			((ISupportInitialize)this.o__0_o_o_0._0o.()).EndInit();
			((ISupportInitialize)this.OO.__o00O_.()).EndInit();
			((ISupportInitialize)this.O_o0.00O.()).EndInit();
			((ISupportInitialize)this.oo0_.o__.()).EndInit();
			((ISupportInitialize)this.OO_OO0O_.0o.()).EndInit();
			((ISupportInitialize)this.oO__0O.o.()).EndInit();
			((ISupportInitialize)this.O0.O_o0.()).EndInit();
			((ISupportInitialize)this.o0oO_o_.oO_O00.()).EndInit();
			((ISupportInitialize)this.o.o_OO000o_oO.()).EndInit();
			((ISupportInitialize)this.o0OOO.oOo.()).EndInit();
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		// Token: 0x060035F6 RID: 13814 RVA: 0x00177951 File Offset: 0x00175B51
		[CompilerGenerated]
		internal virtual TextBox <<EMPTY_NAME>>()
		{
			return this.oo0o_0_0._0.;
		}

		// Token: 0x060035F7 RID: 13815 RVA: 0x00177959 File Offset: 0x00175B59
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(TextBox A_0)
		{
			this.oo0o_0_0._0. = A_0;
		}

		// Token: 0x060035F8 RID: 13816 RVA: 0x00177962 File Offset: 0x00175B62
		[CompilerGenerated]
		internal virtual Label <<EMPTY_NAME>>()
		{
			return this.oo0o_0_0._0.;
		}

		// Token: 0x060035F9 RID: 13817 RVA: 0x0017796A File Offset: 0x00175B6A
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(Label A_0)
		{
			this.oo0o_0_0._0. = A_0;
		}

		// Token: 0x060035FA RID: 13818 RVA: 0x00177973 File Offset: 0x00175B73
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.o_.o0Oo.;
		}

		// Token: 0x060035FB RID: 13819 RVA: 0x0017797C File Offset: 0x00175B7C
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.o__.0.);
			C1Button c1Button = this.o_.o0Oo.;
			if (c1Button != null)
			{
				c1Button.Click -= value;
			}
			this.o_.o0Oo. = A_0;
			c1Button = this.o_.o0Oo.;
			if (c1Button != null)
			{
				c1Button.Click += value;
			}
		}

		// Token: 0x060035FC RID: 13820 RVA: 0x001779BF File Offset: 0x00175BBF
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.o_0.o0ooOoo__.;
		}

		// Token: 0x060035FD RID: 13821 RVA: 0x001779C8 File Offset: 0x00175BC8
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.oooo0.o.);
			C1Button c1Button = this.o_0.o0ooOoo__.;
			if (c1Button != null)
			{
				c1Button.Click -= value;
			}
			this.o_0.o0ooOoo__. = A_0;
			c1Button = this.o_0.o0ooOoo__.;
			if (c1Button != null)
			{
				c1Button.Click += value;
			}
		}

		// Token: 0x060035FE RID: 13822 RVA: 0x00177A0B File Offset: 0x00175C0B
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.o_0.0O__OO_o__.;
		}

		// Token: 0x060035FF RID: 13823 RVA: 0x00177A14 File Offset: 0x00175C14
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.oooo0.o.);
			C1Button c1Button = this.o_0.0O__OO_o__.;
			if (c1Button != null)
			{
				c1Button.Click -= value;
			}
			this.o_0.0O__OO_o__. = A_0;
			c1Button = this.o_0.0O__OO_o__.;
			if (c1Button != null)
			{
				c1Button.Click += value;
			}
		}

		// Token: 0x06003600 RID: 13824 RVA: 0x00177A57 File Offset: 0x00175C57
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.O_000.oOo_.;
		}

		// Token: 0x06003601 RID: 13825 RVA: 0x00177A60 File Offset: 0x00175C60
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.oooo0.o.);
			C1Button o_000.oOo_. = this.O_000.oOo_.;
			if (o_000.oOo_. != null)
			{
				o_000.oOo_..Click -= value;
			}
			this.O_000.oOo_. = A_0;
			o_000.oOo_. = this.O_000.oOo_.;
			if (o_000.oOo_. != null)
			{
				o_000.oOo_..Click += value;
			}
		}

		// Token: 0x06003602 RID: 13826 RVA: 0x00177AA3 File Offset: 0x00175CA3
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.o0OO0._0O0.;
		}

		// Token: 0x06003603 RID: 13827 RVA: 0x00177AAC File Offset: 0x00175CAC
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.oooo0.o.);
			C1Button c1Button = this.o0OO0._0O0.;
			if (c1Button != null)
			{
				c1Button.Click -= value;
			}
			this.o0OO0._0O0. = A_0;
			c1Button = this.o0OO0._0O0.;
			if (c1Button != null)
			{
				c1Button.Click += value;
			}
		}

		// Token: 0x06003604 RID: 13828 RVA: 0x00177AEF File Offset: 0x00175CEF
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.O0o_.o.;
		}

		// Token: 0x06003605 RID: 13829 RVA: 0x00177AF8 File Offset: 0x00175CF8
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.oooo0.o.);
			C1Button o0o_.o. = this.O0o_.o.;
			if (o0o_.o. != null)
			{
				o0o_.o..Click -= value;
			}
			this.O0o_.o. = A_0;
			o0o_.o. = this.O0o_.o.;
			if (o0o_.o. != null)
			{
				o0o_.o..Click += value;
			}
		}

		// Token: 0x06003606 RID: 13830 RVA: 0x00177B3B File Offset: 0x00175D3B
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.O__o_.o.;
		}

		// Token: 0x06003607 RID: 13831 RVA: 0x00177B44 File Offset: 0x00175D44
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.oooo0.o.);
			C1Button o__o_.o. = this.O__o_.o.;
			if (o__o_.o. != null)
			{
				o__o_.o..Click -= value;
			}
			this.O__o_.o. = A_0;
			o__o_.o. = this.O__o_.o.;
			if (o__o_.o. != null)
			{
				o__o_.o..Click += value;
			}
		}

		// Token: 0x06003608 RID: 13832 RVA: 0x00177B87 File Offset: 0x00175D87
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.oO.0_oO0.;
		}

		// Token: 0x06003609 RID: 13833 RVA: 0x00177B90 File Offset: 0x00175D90
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.oooo0.o.);
			C1Button c1Button = this.oO.0_oO0.;
			if (c1Button != null)
			{
				c1Button.Click -= value;
			}
			this.oO.0_oO0. = A_0;
			c1Button = this.oO.0_oO0.;
			if (c1Button != null)
			{
				c1Button.Click += value;
			}
		}

		// Token: 0x0600360A RID: 13834 RVA: 0x00177BD3 File Offset: 0x00175DD3
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.o_0__0.o.;
		}

		// Token: 0x0600360B RID: 13835 RVA: 0x00177BDC File Offset: 0x00175DDC
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.oooo0.o.);
			C1Button c1Button = this.o_0__0.o.;
			if (c1Button != null)
			{
				c1Button.Click -= value;
			}
			this.o_0__0.o. = A_0;
			c1Button = this.o_0__0.o.;
			if (c1Button != null)
			{
				c1Button.Click += value;
			}
		}

		// Token: 0x0600360C RID: 13836 RVA: 0x00177C1F File Offset: 0x00175E1F
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.Oo_ooOo_0__0.0.;
		}

		// Token: 0x0600360D RID: 13837 RVA: 0x00177C28 File Offset: 0x00175E28
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.oooo0.o.);
			C1Button oo_ooOo_0__0.0. = this.Oo_ooOo_0__0.0.;
			if (oo_ooOo_0__0.0. != null)
			{
				oo_ooOo_0__0.0..Click -= value;
			}
			this.Oo_ooOo_0__0.0. = A_0;
			oo_ooOo_0__0.0. = this.Oo_ooOo_0__0.0.;
			if (oo_ooOo_0__0.0. != null)
			{
				oo_ooOo_0__0.0..Click += value;
			}
		}

		// Token: 0x0600360E RID: 13838 RVA: 0x00177C6B File Offset: 0x00175E6B
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.OO_00_.0.;
		}

		// Token: 0x0600360F RID: 13839 RVA: 0x00177C74 File Offset: 0x00175E74
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.oooo0.o.);
			C1Button oo_00_.0. = this.OO_00_.0.;
			if (oo_00_.0. != null)
			{
				oo_00_.0..Click -= value;
			}
			this.OO_00_.0. = A_0;
			oo_00_.0. = this.OO_00_.0.;
			if (oo_00_.0. != null)
			{
				oo_00_.0..Click += value;
			}
		}

		// Token: 0x06003610 RID: 13840 RVA: 0x00177CB7 File Offset: 0x00175EB7
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.ooooo.Oo.;
		}

		// Token: 0x06003611 RID: 13841 RVA: 0x00177CC0 File Offset: 0x00175EC0
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.oooo0.o.);
			C1Button c1Button = this.ooooo.Oo.;
			if (c1Button != null)
			{
				c1Button.Click -= value;
			}
			this.ooooo.Oo. = A_0;
			c1Button = this.ooooo.Oo.;
			if (c1Button != null)
			{
				c1Button.Click += value;
			}
		}

		// Token: 0x06003612 RID: 13842 RVA: 0x00177D03 File Offset: 0x00175F03
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.oo0OoO._.;
		}

		// Token: 0x06003613 RID: 13843 RVA: 0x00177D0C File Offset: 0x00175F0C
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.oooo0.o.);
			C1Button c1Button = this.oo0OoO._.;
			if (c1Button != null)
			{
				c1Button.Click -= value;
			}
			this.oo0OoO._. = A_0;
			c1Button = this.oo0OoO._.;
			if (c1Button != null)
			{
				c1Button.Click += value;
			}
		}

		// Token: 0x06003614 RID: 13844 RVA: 0x00177D4F File Offset: 0x00175F4F
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.o0_.00_OO.;
		}

		// Token: 0x06003615 RID: 13845 RVA: 0x00177D58 File Offset: 0x00175F58
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.oooo0.o.);
			C1Button c1Button = this.o0_.00_OO.;
			if (c1Button != null)
			{
				c1Button.Click -= value;
			}
			this.o0_.00_OO. = A_0;
			c1Button = this.o0_.00_OO.;
			if (c1Button != null)
			{
				c1Button.Click += value;
			}
		}

		// Token: 0x06003616 RID: 13846 RVA: 0x00177D9B File Offset: 0x00175F9B
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.oOO00oOOO.0_.;
		}

		// Token: 0x06003617 RID: 13847 RVA: 0x00177DA4 File Offset: 0x00175FA4
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.oooo0.o.);
			C1Button c1Button = this.oOO00oOOO.0_.;
			if (c1Button != null)
			{
				c1Button.Click -= value;
			}
			this.oOO00oOOO.0_. = A_0;
			c1Button = this.oOO00oOOO.0_.;
			if (c1Button != null)
			{
				c1Button.Click += value;
			}
		}

		// Token: 0x06003618 RID: 13848 RVA: 0x00177DE7 File Offset: 0x00175FE7
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.O0._oO.;
		}

		// Token: 0x06003619 RID: 13849 RVA: 0x00177DF0 File Offset: 0x00175FF0
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.oooo0.o.);
			C1Button o0._oO. = this.O0._oO.;
			if (o0._oO. != null)
			{
				o0._oO..Click -= value;
			}
			this.O0._oO. = A_0;
			o0._oO. = this.O0._oO.;
			if (o0._oO. != null)
			{
				o0._oO..Click += value;
			}
		}

		// Token: 0x0600361A RID: 13850 RVA: 0x00177E33 File Offset: 0x00176033
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.O0O.___.;
		}

		// Token: 0x0600361B RID: 13851 RVA: 0x00177E3C File Offset: 0x0017603C
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.oooo0.o.);
			C1Button o0O.___. = this.O0O.___.;
			if (o0O.___. != null)
			{
				o0O.___..Click -= value;
			}
			this.O0O.___. = A_0;
			o0O.___. = this.O0O.___.;
			if (o0O.___. != null)
			{
				o0O.___..Click += value;
			}
		}

		// Token: 0x0600361C RID: 13852 RVA: 0x00177E7F File Offset: 0x0017607F
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.Oo0O_0_.O.;
		}

		// Token: 0x0600361D RID: 13853 RVA: 0x00177E88 File Offset: 0x00176088
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.oooo0.o.);
			C1Button oo0O_0_.O. = this.Oo0O_0_.O.;
			if (oo0O_0_.O. != null)
			{
				oo0O_0_.O..Click -= value;
			}
			this.Oo0O_0_.O. = A_0;
			oo0O_0_.O. = this.Oo0O_0_.O.;
			if (oo0O_0_.O. != null)
			{
				oo0O_0_.O..Click += value;
			}
		}

		// Token: 0x0600361E RID: 13854 RVA: 0x00177ECB File Offset: 0x001760CB
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.oo__o._O0OOo.;
		}

		// Token: 0x0600361F RID: 13855 RVA: 0x00177ED4 File Offset: 0x001760D4
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.oooo0.o.);
			C1Button c1Button = this.oo__o._O0OOo.;
			if (c1Button != null)
			{
				c1Button.Click -= value;
			}
			this.oo__o._O0OOo. = A_0;
			c1Button = this.oo__o._O0OOo.;
			if (c1Button != null)
			{
				c1Button.Click += value;
			}
		}

		// Token: 0x06003620 RID: 13856 RVA: 0x00177F17 File Offset: 0x00176117
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.Oo.00OO0.;
		}

		// Token: 0x06003621 RID: 13857 RVA: 0x00177F20 File Offset: 0x00176120
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.oooo0.o.);
			C1Button oo.00OO0. = this.Oo.00OO0.;
			if (oo.00OO0. != null)
			{
				oo.00OO0..Click -= value;
			}
			this.Oo.00OO0. = A_0;
			oo.00OO0. = this.Oo.00OO0.;
			if (oo.00OO0. != null)
			{
				oo.00OO0..Click += value;
			}
		}

		// Token: 0x06003622 RID: 13858 RVA: 0x00177F63 File Offset: 0x00176163
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.oO0O0._o.;
		}

		// Token: 0x06003623 RID: 13859 RVA: 0x00177F6C File Offset: 0x0017616C
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.oooo0.o.);
			C1Button c1Button = this.oO0O0._o.;
			if (c1Button != null)
			{
				c1Button.Click -= value;
			}
			this.oO0O0._o. = A_0;
			c1Button = this.oO0O0._o.;
			if (c1Button != null)
			{
				c1Button.Click += value;
			}
		}

		// Token: 0x06003624 RID: 13860 RVA: 0x00177FAF File Offset: 0x001761AF
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.O._oo0.;
		}

		// Token: 0x06003625 RID: 13861 RVA: 0x00177FB8 File Offset: 0x001761B8
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.oooo0.o.);
			C1Button o._oo0. = this.O._oo0.;
			if (o._oo0. != null)
			{
				o._oo0..Click -= value;
			}
			this.O._oo0. = A_0;
			o._oo0. = this.O._oo0.;
			if (o._oo0. != null)
			{
				o._oo0..Click += value;
			}
		}

		// Token: 0x06003626 RID: 13862 RVA: 0x00177FFB File Offset: 0x001761FB
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.O.__o_o.;
		}

		// Token: 0x06003627 RID: 13863 RVA: 0x00178004 File Offset: 0x00176204
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.oooo0.o.);
			C1Button o.__o_o. = this.O.__o_o.;
			if (o.__o_o. != null)
			{
				o.__o_o..Click -= value;
			}
			this.O.__o_o. = A_0;
			o.__o_o. = this.O.__o_o.;
			if (o.__o_o. != null)
			{
				o.__o_o..Click += value;
			}
		}

		// Token: 0x06003628 RID: 13864 RVA: 0x00178047 File Offset: 0x00176247
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.OOoO0o.O.;
		}

		// Token: 0x06003629 RID: 13865 RVA: 0x00178050 File Offset: 0x00176250
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.oooo0.o.);
			C1Button oooO0o.O. = this.OOoO0o.O.;
			if (oooO0o.O. != null)
			{
				oooO0o.O..Click -= value;
			}
			this.OOoO0o.O. = A_0;
			oooO0o.O. = this.OOoO0o.O.;
			if (oooO0o.O. != null)
			{
				oooO0o.O..Click += value;
			}
		}

		// Token: 0x0600362A RID: 13866 RVA: 0x00178093 File Offset: 0x00176293
		[CompilerGenerated]
		internal virtual ListBox <<EMPTY_NAME>>()
		{
			return this.oo0o_0_0._0.;
		}

		// Token: 0x0600362B RID: 13867 RVA: 0x0017809C File Offset: 0x0017629C
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(ListBox A_0)
		{
			MouseEventHandler value = new MouseEventHandler(this.O_o_0.Ooo.);
			ListBox listBox = this.oo0o_0_0._0.;
			if (listBox != null)
			{
				listBox.MouseDoubleClick -= value;
			}
			this.oo0o_0_0._0. = A_0;
			listBox = this.oo0o_0_0._0.;
			if (listBox != null)
			{
				listBox.MouseDoubleClick += value;
			}
		}

		// Token: 0x0600362C RID: 13868 RVA: 0x001780DF File Offset: 0x001762DF
		[CompilerGenerated]
		internal virtual ListBox <<EMPTY_NAME>>()
		{
			return this.oO.oO00.;
		}

		// Token: 0x0600362D RID: 13869 RVA: 0x001780E8 File Offset: 0x001762E8
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(ListBox A_0)
		{
			MouseEventHandler value = new MouseEventHandler(this.o__.0.);
			ListBox listBox = this.oO.oO00.;
			if (listBox != null)
			{
				listBox.MouseDoubleClick -= value;
			}
			this.oO.oO00. = A_0;
			listBox = this.oO.oO00.;
			if (listBox != null)
			{
				listBox.MouseDoubleClick += value;
			}
		}

		// Token: 0x0600362E RID: 13870 RVA: 0x0017812C File Offset: 0x0017632C
		public o\u3000\u3000\u3000\u3000\u3000\u3002\u3002\u3000(Table A_0)
		{
			base.Load += this.O_o_0.Ooo.;
			base.FormClosed += this.O_o_0.Ooo.;
			this.o.OoOO0o.();
			Main.O0.oOO00..O_00_ooO_o_.O.(base.Controls, "(default)");
			this.oo0o_0_0._0. = A_0;
			if (!OooOOoOOo.Oo._oOo0Oo__oo.(A_0))
			{
				this.o.OoOO0o.().Text = A_0.View.o._0OO_OoO_o_o.();
			}
		}

		// Token: 0x0600362F RID: 13871 RVA: 0x001781A4 File Offset: 0x001763A4
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			string text = ((Button)A_0).Text;
			if ("[]()#'".IndexOf(text) < 0 || Operators.CompareString(text, "And", true) == 0 || Operators.CompareString(text, "Or", true) == 0)
			{
				text = " " + text + " ";
			}
			this.o.OoOO0o.().SelectedText = text;
			this.o.OoOO0o.().SelectionStart = this.o.OoOO0o.().SelectionStart + this.o.OoOO0o.().SelectionLength;
			this.o.OoOO0o.().Focus();
		}

		// Token: 0x06003630 RID: 13872 RVA: 0x00178234 File Offset: 0x00176434
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			string text = this.o.OoOO0o.().Text.Trim();
			if (Operators.CompareString(text, "", true) != 0)
			{
				Filter.OoO.ooo0Oo_00.(this.oo0o_0_0._0., text, false);
				if (OooOOoOOo.Oo._oOo0Oo__oo.(this.oo0o_0_0._0.) && this.oo0o_0_0._0..OO_OoOO.O0o_. != null && this.oo0o_0_0._0..OO_OoOO.O0o_..FindForm() != null)
				{
					this.oo0o_0_0._0..OO_OoOO.O0o_..oO_.o__o__0.();
				}
			}
		}

		// Token: 0x06003631 RID: 13873 RVA: 0x001782AC File Offset: 0x001764AC
		private void <<EMPTY_NAME>>(object A_0, MouseEventArgs A_1)
		{
			this.o.OoOO0o.().SelectedText = this.o.OoOO0o.().SelectedItem.ToString() + "()";
			this.o.OoOO0o.().SelectionStart = this.o.OoOO0o.().SelectionStart + this.o.OoOO0o.().SelectionLength - 1;
			this.o.OoOO0o.().Focus();
		}

		// Token: 0x06003632 RID: 13874 RVA: 0x00178310 File Offset: 0x00176510
		private void <<EMPTY_NAME>>(object A_0, MouseEventArgs A_1)
		{
			this.o.OoOO0o.().SelectedText = this.O00.OO.().SelectedItem.ToString();
			this.o.OoOO0o.().SelectionStart = this.o.OoOO0o.().SelectionStart + this.o.OoOO0o.().SelectionLength;
			this.o.OoOO0o.().Focus();
		}

		// Token: 0x06003633 RID: 13875 RVA: 0x00178368 File Offset: 0x00176568
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			List<string> list = new List<string>();
			try
			{
				foreach (object obj in this.oo0o_0_0._0..DataTable.BaseTable.Columns)
				{
					DataColumn dataColumn = (DataColumn)obj;
					if (!O__OO0__O.oO0.o0O..Contains(dataColumn.ColumnName))
					{
						list.Add(dataColumn.ColumnName);
					}
				}
			}
			finally
			{
				IEnumerator enumerator;
				if (enumerator is IDisposable)
				{
					(enumerator as IDisposable).Dispose();
				}
			}
			try
			{
				foreach (string str in list)
				{
					this.O00.OO.().Items.Add("[" + str + "]");
				}
			}
			finally
			{
				List<string>.Enumerator enumerator2;
				((IDisposable)enumerator2).Dispose();
			}
			this.O00.OO.().Items.Add("[_Locked]");
		}

		// Token: 0x06003634 RID: 13876 RVA: 0x00178460 File Offset: 0x00176660
		private void <<EMPTY_NAME>>(object A_0, FormClosedEventArgs A_1)
		{
			Main.O0.oOO00..O.O_____00.(base.Controls);
		}

		// Token: 0x040015C9 RID: 5577
		private IContainer <<EMPTY_NAME>>;

		// Token: 0x040015CA RID: 5578
		[CompilerGenerated]
		private TextBox <<EMPTY_NAME>>;

		// Token: 0x040015CB RID: 5579
		[CompilerGenerated]
		private Label <<EMPTY_NAME>>;

		// Token: 0x040015CC RID: 5580
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x040015CD RID: 5581
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x040015CE RID: 5582
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x040015CF RID: 5583
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x040015D0 RID: 5584
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x040015D1 RID: 5585
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x040015D2 RID: 5586
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x040015D3 RID: 5587
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x040015D4 RID: 5588
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x040015D5 RID: 5589
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x040015D6 RID: 5590
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x040015D7 RID: 5591
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x040015D8 RID: 5592
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x040015D9 RID: 5593
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x040015DA RID: 5594
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x040015DB RID: 5595
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x040015DC RID: 5596
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x040015DD RID: 5597
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x040015DE RID: 5598
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x040015DF RID: 5599
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x040015E0 RID: 5600
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x040015E1 RID: 5601
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x040015E2 RID: 5602
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x040015E3 RID: 5603
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x040015E4 RID: 5604
		[CompilerGenerated]
		private ListBox <<EMPTY_NAME>>;

		// Token: 0x040015E5 RID: 5605
		[CompilerGenerated]
		private ListBox <<EMPTY_NAME>>;

		// Token: 0x040015E6 RID: 5606
		private Table <<EMPTY_NAME>>;
	}
}
