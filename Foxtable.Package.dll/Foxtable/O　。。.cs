using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using C1.Win.C1FlexGrid;
using C1.Win.C1Input;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x0200033F RID: 831
	[DesignerGenerated]
	internal partial class O\u3000\u3002\u3002\u3000\u3000 : Form
	{
		// Token: 0x060031D1 RID: 12753 RVA: 0x00143B68 File Offset: 0x00141D68
		[DebuggerNonUserCode]
		protected virtual void <<EMPTY_NAME>>(bool A_0)
		{
			try
			{
				if (A_0 && this.Oo_oo.o. != null)
				{
					this.Oo_oo.o..Dispose();
				}
			}
			finally
			{
				base.Dispose(A_0);
			}
		}

		// Token: 0x060031D2 RID: 12754 RVA: 0x00143BA8 File Offset: 0x00141DA8
		[DebuggerStepThrough]
		private void <<EMPTY_NAME>>()
		{
			this.oO.O0oo__0oo.(new C1Button());
			this.oO0._o_0.(new C1Button());
			this.o_O.o.(new C1TextBox());
			this.o0O.o_0o.(new Label());
			this.o_O.o.(new Label());
			this.o0O_OOo0._0_o.(new C1Button());
			((ISupportInitialize)this.oO.O0oo__0oo.()).BeginInit();
			((ISupportInitialize)this.o0O_OOo0._0_o.()).BeginInit();
			((ISupportInitialize)this.oO.O0oo__0oo.()).BeginInit();
			((ISupportInitialize)this.O._oooooo0o.()).BeginInit();
			base.SuspendLayout();
			this.oO.O0oo__0oo.().DialogResult = DialogResult.OK;
			this.oO.O0oo__0oo.().Location = new Point(273, 24);
			this.oO.O0oo__0oo.().Margin = new Padding(4, 4, 4, 4);
			this.oO.O0oo__0oo.().Name = "btnOK";
			this.oO.O0oo__0oo.().Size = new Size(112, 34);
			this.oO.O0oo__0oo.().TabIndex = 5;
			this.oO.O0oo__0oo.().Text = "确定";
			this.oO.O0oo__0oo.().UseVisualStyleBackColor = true;
			this.o0O_OOo0._0_o.().DialogResult = DialogResult.Cancel;
			this.o0O_OOo0._0_o.().Location = new Point(273, 63);
			this.o0O_OOo0._0_o.().Margin = new Padding(4, 4, 4, 4);
			this.o0O_OOo0._0_o.().Name = "Button2";
			this.o0O_OOo0._0_o.().Size = new Size(112, 34);
			this.o0O_OOo0._0_o.().TabIndex = 6;
			this.o0O_OOo0._0_o.().Text = "取消";
			this.o0O_OOo0._0_o.().UseVisualStyleBackColor = true;
			this.oO.O0oo__0oo.().DataType = typeof(int);
			this.oO.O0oo__0oo.().Location = new Point(28, 72);
			this.oO.O0oo__0oo.().Margin = new Padding(4, 4, 4, 4);
			this.oO.O0oo__0oo.().Name = "txtColWidth";
			this.oO.O0oo__0oo.().Size = new Size(150, 26);
			this.oO.O0oo__0oo.().TabIndex = 2;
			this.oO.O0oo__0oo.().Tag = null;
			this.oO.O0oo__0oo.().AutoSize = true;
			this.oO.O0oo__0oo.().Location = new Point(26, 32);
			this.oO.O0oo__0oo.().Margin = new Padding(4, 0, 4, 0);
			this.oO.O0oo__0oo.().Name = "Label1";
			this.oO.O0oo__0oo.().Size = new Size(53, 18);
			this.oO.O0oo__0oo.().TabIndex = 7;
			this.oO.O0oo__0oo.().Text = "列宽:";
			this.o0O_OOo0._0_o.().AutoSize = true;
			this.o0O_OOo0._0_o.().Location = new Point(188, 76);
			this.o0O_OOo0._0_o.().Margin = new Padding(4, 0, 4, 0);
			this.o0O_OOo0._0_o.().Name = "Label2";
			this.o0O_OOo0._0_o.().Size = new Size(62, 18);
			this.o0O_OOo0._0_o.().TabIndex = 8;
			this.o0O_OOo0._0_o.().Text = "(像素)";
			this.O._oooooo0o.().DialogResult = DialogResult.OK;
			this.O._oooooo0o.().Location = new Point(273, 102);
			this.O._oooooo0o.().Margin = new Padding(4, 4, 4, 4);
			this.O._oooooo0o.().Name = "Button1";
			this.O._oooooo0o.().Size = new Size(112, 34);
			this.O._oooooo0o.().TabIndex = 9;
			this.O._oooooo0o.().Text = "最佳列宽";
			this.O._oooooo0o.().UseVisualStyleBackColor = true;
			base.AutoScaleDimensions = new SizeF(9f, 18f);
			base.AutoScaleMode = AutoScaleMode.Font;
			base.ClientSize = new Size(412, 159);
			base.Controls.Add(this.O._oooooo0o.());
			base.Controls.Add(this.o0O_OOo0._0_o.());
			base.Controls.Add(this.oO.O0oo__0oo.());
			base.Controls.Add(this.oO.O0oo__0oo.());
			base.Controls.Add(this.o0O_OOo0._0_o.());
			base.Controls.Add(this.oO.O0oo__0oo.());
			base.FormBorderStyle = FormBorderStyle.FixedDialog;
			base.Margin = new Padding(4, 4, 4, 4);
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = "oI0.0.l.";
			base.ShowInTaskbar = false;
			base.StartPosition = FormStartPosition.CenterScreen;
			this.Text = "列宽";
			((ISupportInitialize)this.oO.O0oo__0oo.()).EndInit();
			((ISupportInitialize)this.o0O_OOo0._0_o.()).EndInit();
			((ISupportInitialize)this.oO.O0oo__0oo.()).EndInit();
			((ISupportInitialize)this.O._oooooo0o.()).EndInit();
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		// Token: 0x060031D3 RID: 12755 RVA: 0x00144032 File Offset: 0x00142232
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.o_O.o.;
		}

		// Token: 0x060031D4 RID: 12756 RVA: 0x0014403C File Offset: 0x0014223C
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.OOO_.oO_0o0.);
			C1Button c1Button = this.o_O.o.;
			if (c1Button != null)
			{
				c1Button.Click -= value;
			}
			this.o_O.o. = A_0;
			c1Button = this.o_O.o.;
			if (c1Button != null)
			{
				c1Button.Click += value;
			}
		}

		// Token: 0x060031D5 RID: 12757 RVA: 0x0014407F File Offset: 0x0014227F
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.o0O.o_0o.;
		}

		// Token: 0x060031D6 RID: 12758 RVA: 0x00144087 File Offset: 0x00142287
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			this.o0O.o_0o. = A_0;
		}

		// Token: 0x060031D7 RID: 12759 RVA: 0x00144090 File Offset: 0x00142290
		[CompilerGenerated]
		internal virtual C1TextBox <<EMPTY_NAME>>()
		{
			return this.o_O.o.;
		}

		// Token: 0x060031D8 RID: 12760 RVA: 0x00144098 File Offset: 0x00142298
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1TextBox A_0)
		{
			this.o_O.o. = A_0;
		}

		// Token: 0x060031D9 RID: 12761 RVA: 0x001440A1 File Offset: 0x001422A1
		[CompilerGenerated]
		internal virtual Label <<EMPTY_NAME>>()
		{
			return this.o_O.o.;
		}

		// Token: 0x060031DA RID: 12762 RVA: 0x001440A9 File Offset: 0x001422A9
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(Label A_0)
		{
			this.o_O.o. = A_0;
		}

		// Token: 0x060031DB RID: 12763 RVA: 0x001440B2 File Offset: 0x001422B2
		[CompilerGenerated]
		internal virtual Label <<EMPTY_NAME>>()
		{
			return this.o0O.o_0o.;
		}

		// Token: 0x060031DC RID: 12764 RVA: 0x001440BA File Offset: 0x001422BA
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(Label A_0)
		{
			this.o0O.o_0o. = A_0;
		}

		// Token: 0x060031DD RID: 12765 RVA: 0x001440C3 File Offset: 0x001422C3
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.oO0._o_0.;
		}

		// Token: 0x060031DE RID: 12766 RVA: 0x001440CC File Offset: 0x001422CC
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.oO_00_O.0oo0_o.);
			C1Button c1Button = this.oO0._o_0.;
			if (c1Button != null)
			{
				c1Button.Click -= value;
			}
			this.oO0._o_0. = A_0;
			c1Button = this.oO0._o_0.;
			if (c1Button != null)
			{
				c1Button.Click += value;
			}
		}

		// Token: 0x060031DF RID: 12767 RVA: 0x00144110 File Offset: 0x00142310
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			this.oO.O0oo__0oo.().Value = this.Oo_oo.o..Cols[this.Oo_oo.o..Col].WidthDisplay.ToString();
		}

		// Token: 0x060031E0 RID: 12768 RVA: 0x00144150 File Offset: 0x00142350
		public O\u3000\u3002\u3002\u3000\u3000(Table A_0)
		{
			base.Load += this.O0O0O0_000.__o.;
			base.FormClosed += this.oO.O0oo__0oo.;
			this.oO.O0oo__0oo.();
			this.Oo_oo.o. = A_0.foxGrid;
			this.Oo_oo.o. = A_0;
			Main.O0.oOO00..O_00_ooO_o_.O.(base.Controls, "(default)");
		}

		// Token: 0x060031E1 RID: 12769 RVA: 0x001441B8 File Offset: 0x001423B8
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			int leftCol = this.Oo_oo.o..Selection.LeftCol;
			int rightCol = this.Oo_oo.o..Selection.RightCol;
			this.Oo_oo.o..O00O00oO.Oo0..oOoo0oOOo_._Oo.(new O0ooOO_0_0__(this.Oo_oo.o.));
			int num = (int)Math.Round(Conversion.Val(this.oO.O0oo__0oo.().Text));
			if (num > 0)
			{
				int num2 = leftCol;
				int num3 = rightCol;
				for (int i = num2; i <= num3; i++)
				{
					if (this.Oo_oo.o..Cols[i].Visible)
					{
						this.Oo_oo.o..Cols[i].Width = num;
					}
				}
			}
			this.Oo_oo.o..NeedSaveSetting = true;
		}

		// Token: 0x060031E2 RID: 12770 RVA: 0x00144274 File Offset: 0x00142474
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			int leftCol = this.Oo_oo.o..Selection.LeftCol;
			int rightCol = this.Oo_oo.o..Selection.RightCol;
			this.Oo_oo.o..O00O00oO.Oo0..oOoo0oOOo_._Oo.(new O0ooOO_0_0__(this.Oo_oo.o.));
			int num = rightCol;
			for (int i = leftCol; i <= num; i++)
			{
				if (this.Oo_oo.o..Cols[i].Visible)
				{
					this.Oo_oo.o..AutoSizeCol(i, 2);
				}
			}
			this.Oo_oo.o..NeedSaveSetting = true;
		}

		// Token: 0x060031E3 RID: 12771 RVA: 0x00144301 File Offset: 0x00142501
		private void <<EMPTY_NAME>>(object A_0, FormClosedEventArgs A_1)
		{
			Main.O0.oOO00..O.O_____00.(base.Controls);
		}

		// Token: 0x0400140B RID: 5131
		private IContainer <<EMPTY_NAME>>;

		// Token: 0x0400140C RID: 5132
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x0400140D RID: 5133
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x0400140E RID: 5134
		[CompilerGenerated]
		private C1TextBox <<EMPTY_NAME>>;

		// Token: 0x0400140F RID: 5135
		[CompilerGenerated]
		private Label <<EMPTY_NAME>>;

		// Token: 0x04001410 RID: 5136
		[CompilerGenerated]
		private Label <<EMPTY_NAME>>;

		// Token: 0x04001411 RID: 5137
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x04001412 RID: 5138
		private C1FlexGrid <<EMPTY_NAME>>;

		// Token: 0x04001413 RID: 5139
		private Table <<EMPTY_NAME>>;
	}
}
