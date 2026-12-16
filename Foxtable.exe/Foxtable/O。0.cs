using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using C1.Win.C1Input;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x02000353 RID: 851
	[DesignerGenerated]
	internal partial class O\u30020\u3000 : Form
	{
		// Token: 0x0600345D RID: 13405 RVA: 0x001667C4 File Offset: 0x001649C4
		[DebuggerNonUserCode]
		protected virtual void <<EMPTY_NAME>>(bool A_0)
		{
			try
			{
				if (A_0 && this.OO000Oo.O0. != null)
				{
					this.OO000Oo.O0..Dispose();
				}
			}
			finally
			{
				base.Dispose(A_0);
			}
		}

		// Token: 0x0600345E RID: 13406 RVA: 0x00166804 File Offset: 0x00164A04
		[DebuggerStepThrough]
		private void <<EMPTY_NAME>>()
		{
			this.O0__0_o.O000.(new Label());
			this.o___oO0o0.O_.(new C1CheckBox());
			this.o___oO0o0.O_.(new C1Button());
			this.OO000Oo.O0.(new RadioButton());
			this.oO0oOo0.O__o_.(new RadioButton());
			this.o___oO0o0.O_.(new Label());
			base.SuspendLayout();
			this.o___oO0o0.O_.().AutoSize = true;
			this.o___oO0o0.O_.().Location = new Point(21, 18);
			this.o___oO0o0.O_.().Name = "Label1";
			this.o___oO0o0.O_.().Size = new Size(47, 12);
			this.o___oO0o0.O_.().TabIndex = 0;
			this.o___oO0o0.O_.().Text = "请选择:";
			this.o___oO0o0.O_.().AutoSize = true;
			this.o___oO0o0.O_.().Checked = true;
			this.o___oO0o0.O_.().CheckState = CheckState.Checked;
			this.o___oO0o0.O_.().Location = new Point(214, 69);
			this.o___oO0o0.O_.().Name = "chkAuto";
			this.o___oO0o0.O_.().Size = new Size(96, 16);
			this.o___oO0o0.O_.().TabIndex = 3;
			this.o___oO0o0.O_.().Text = "以后不再提示";
			this.o___oO0o0.O_.().UseVisualStyleBackColor = true;
			this.O__0.0_O00___0.().DialogResult = DialogResult.OK;
			this.O__0.0_O00___0.().Location = new Point(153, 132);
			this.O__0.0_O00___0.().Name = "Button1";
			this.O__0.0_O00___0.().Size = new Size(75, 23);
			this.O__0.0_O00___0.().TabIndex = 4;
			this.O__0.0_O00___0.().Text = "确定";
			this.O__0.0_O00___0.().UseVisualStyleBackColor = true;
			this.o___oO0o0.O_.().AutoSize = true;
			this.o___oO0o0.O_.().Checked = true;
			this.o___oO0o0.O_.().Location = new Point(21, 47);
			this.o___oO0o0.O_.().Name = "rdoCopy";
			this.o___oO0o0.O_.().Size = new Size(83, 16);
			this.o___oO0o0.O_.().TabIndex = 1;
			this.o___oO0o0.O_.().TabStop = true;
			this.o___oO0o0.O_.().Text = "复制到本地";
			this.o___oO0o0.O_.().UseVisualStyleBackColor = true;
			this.O0__0_o.O000.().AutoSize = true;
			this.O0__0_o.O000.().Location = new Point(21, 69);
			this.O0__0_o.O000.().Name = "rdoNotCopy";
			this.O0__0_o.O000.().Size = new Size(107, 16);
			this.O0__0_o.O000.().TabIndex = 2;
			this.O0__0_o.O000.().Text = "直接链接源文件";
			this.O0__0_o.O000.().UseVisualStyleBackColor = true;
			this.O0__0_o.O000.().AutoSize = true;
			this.O0__0_o.O000.().Location = new Point(21, 105);
			this.O0__0_o.O000.().Name = "Label2";
			this.O0__0_o.O000.().Size = new Size(191, 12);
			this.O0__0_o.O000.().TabIndex = 7;
			this.O0__0_o.O000.().Text = "提示:建议复制到本地，以便于管理";
			base.AutoScaleDimensions = new SizeF(6f, 12f);
			base.AutoScaleMode = AutoScaleMode.Font;
			base.ClientSize = new Size(380, 167);
			base.Controls.Add(this.O0__0_o.O000.());
			base.Controls.Add(this.O__0.0_O00___0.());
			base.Controls.Add(this.o___oO0o0.O_.());
			base.Controls.Add(this.O0__0_o.O000.());
			base.Controls.Add(this.o___oO0o0.O_.());
			base.Controls.Add(this.o___oO0o0.O_.());
			base.FormBorderStyle = FormBorderStyle.FixedDialog;
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = "O.Ooo..0";
			base.ShowIcon = false;
			base.ShowInTaskbar = false;
			base.StartPosition = FormStartPosition.CenterScreen;
			this.Text = "确认";
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		// Token: 0x0600345F RID: 13407 RVA: 0x00166BE9 File Offset: 0x00164DE9
		[CompilerGenerated]
		internal virtual Label <<EMPTY_NAME>>()
		{
			return this.OO000Oo.O0.;
		}

		// Token: 0x06003460 RID: 13408 RVA: 0x00166BF1 File Offset: 0x00164DF1
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(Label A_0)
		{
			this.OO000Oo.O0. = A_0;
		}

		// Token: 0x06003461 RID: 13409 RVA: 0x00166BFA File Offset: 0x00164DFA
		[CompilerGenerated]
		internal virtual C1CheckBox <<EMPTY_NAME>>()
		{
			return this.OO000Oo.O0.;
		}

		// Token: 0x06003462 RID: 13410 RVA: 0x00166C02 File Offset: 0x00164E02
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1CheckBox A_0)
		{
			this.OO000Oo.O0. = A_0;
		}

		// Token: 0x06003463 RID: 13411 RVA: 0x00166C0B File Offset: 0x00164E0B
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.OO000Oo.O0.;
		}

		// Token: 0x06003464 RID: 13412 RVA: 0x00166C13 File Offset: 0x00164E13
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			this.OO000Oo.O0. = A_0;
		}

		// Token: 0x06003465 RID: 13413 RVA: 0x00166C1C File Offset: 0x00164E1C
		[CompilerGenerated]
		internal virtual RadioButton <<EMPTY_NAME>>()
		{
			return this.OO000Oo.O0.;
		}

		// Token: 0x06003466 RID: 13414 RVA: 0x00166C24 File Offset: 0x00164E24
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(RadioButton A_0)
		{
			this.OO000Oo.O0. = A_0;
		}

		// Token: 0x06003467 RID: 13415 RVA: 0x00166C2D File Offset: 0x00164E2D
		[CompilerGenerated]
		internal virtual RadioButton <<EMPTY_NAME>>()
		{
			return this.oO0oOo0.O__o_.;
		}

		// Token: 0x06003468 RID: 13416 RVA: 0x00166C35 File Offset: 0x00164E35
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(RadioButton A_0)
		{
			this.oO0oOo0.O__o_. = A_0;
		}

		// Token: 0x06003469 RID: 13417 RVA: 0x00166C3E File Offset: 0x00164E3E
		[CompilerGenerated]
		internal virtual Label <<EMPTY_NAME>>()
		{
			return this.oO0oOo0.O__o_.;
		}

		// Token: 0x0600346A RID: 13418 RVA: 0x00166C46 File Offset: 0x00164E46
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(Label A_0)
		{
			this.oO0oOo0.O__o_. = A_0;
		}

		// Token: 0x0600346B RID: 13419 RVA: 0x00166C4F File Offset: 0x00164E4F
		public O\u30020\u3000()
		{
			base.FormClosed += this.O__0.0_O00___0.;
			this.o___oO0o0.O_.();
			Main.O0.oOO00..O_00_ooO_o_.O.(base.Controls, "(default)");
		}

		// Token: 0x0600346C RID: 13420 RVA: 0x00166C84 File Offset: 0x00164E84
		private void <<EMPTY_NAME>>(object A_0, FormClosedEventArgs A_1)
		{
			Main.O0.oOO00..O.O_____00.(base.Controls);
		}

		// Token: 0x04001509 RID: 5385
		private IContainer <<EMPTY_NAME>>;

		// Token: 0x0400150A RID: 5386
		[CompilerGenerated]
		private Label <<EMPTY_NAME>>;

		// Token: 0x0400150B RID: 5387
		[CompilerGenerated]
		private C1CheckBox <<EMPTY_NAME>>;

		// Token: 0x0400150C RID: 5388
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x0400150D RID: 5389
		[CompilerGenerated]
		private RadioButton <<EMPTY_NAME>>;

		// Token: 0x0400150E RID: 5390
		[CompilerGenerated]
		private RadioButton <<EMPTY_NAME>>;

		// Token: 0x0400150F RID: 5391
		[CompilerGenerated]
		private Label <<EMPTY_NAME>>;
	}
}
