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
	// Token: 0x02000343 RID: 835
	[DesignerGenerated]
	internal partial class O\u30020\u3000 : Form
	{
		// Token: 0x0600322B RID: 12843 RVA: 0x001461EC File Offset: 0x001443EC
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

		// Token: 0x0600322C RID: 12844 RVA: 0x0014622C File Offset: 0x0014442C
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

		// Token: 0x0600322D RID: 12845 RVA: 0x00146611 File Offset: 0x00144811
		[CompilerGenerated]
		internal virtual Label <<EMPTY_NAME>>()
		{
			return this.OO000Oo.O0.;
		}

		// Token: 0x0600322E RID: 12846 RVA: 0x00146619 File Offset: 0x00144819
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(Label A_0)
		{
			this.OO000Oo.O0. = A_0;
		}

		// Token: 0x0600322F RID: 12847 RVA: 0x00146622 File Offset: 0x00144822
		[CompilerGenerated]
		internal virtual C1CheckBox <<EMPTY_NAME>>()
		{
			return this.OO000Oo.O0.;
		}

		// Token: 0x06003230 RID: 12848 RVA: 0x0014662A File Offset: 0x0014482A
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1CheckBox A_0)
		{
			this.OO000Oo.O0. = A_0;
		}

		// Token: 0x06003231 RID: 12849 RVA: 0x00146633 File Offset: 0x00144833
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.OO000Oo.O0.;
		}

		// Token: 0x06003232 RID: 12850 RVA: 0x0014663B File Offset: 0x0014483B
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			this.OO000Oo.O0. = A_0;
		}

		// Token: 0x06003233 RID: 12851 RVA: 0x00146644 File Offset: 0x00144844
		[CompilerGenerated]
		internal virtual RadioButton <<EMPTY_NAME>>()
		{
			return this.OO000Oo.O0.;
		}

		// Token: 0x06003234 RID: 12852 RVA: 0x0014664C File Offset: 0x0014484C
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(RadioButton A_0)
		{
			this.OO000Oo.O0. = A_0;
		}

		// Token: 0x06003235 RID: 12853 RVA: 0x00146655 File Offset: 0x00144855
		[CompilerGenerated]
		internal virtual RadioButton <<EMPTY_NAME>>()
		{
			return this.oO0oOo0.O__o_.;
		}

		// Token: 0x06003236 RID: 12854 RVA: 0x0014665D File Offset: 0x0014485D
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(RadioButton A_0)
		{
			this.oO0oOo0.O__o_. = A_0;
		}

		// Token: 0x06003237 RID: 12855 RVA: 0x00146666 File Offset: 0x00144866
		[CompilerGenerated]
		internal virtual Label <<EMPTY_NAME>>()
		{
			return this.oO0oOo0.O__o_.;
		}

		// Token: 0x06003238 RID: 12856 RVA: 0x0014666E File Offset: 0x0014486E
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(Label A_0)
		{
			this.oO0oOo0.O__o_. = A_0;
		}

		// Token: 0x06003239 RID: 12857 RVA: 0x00146677 File Offset: 0x00144877
		public O\u30020\u3000()
		{
			base.FormClosed += this.O__0.0_O00___0.;
			this.o___oO0o0.O_.();
			Main.O0.oOO00..O_00_ooO_o_.O.(base.Controls, "(default)");
		}

		// Token: 0x0600323A RID: 12858 RVA: 0x001466AC File Offset: 0x001448AC
		private void <<EMPTY_NAME>>(object A_0, FormClosedEventArgs A_1)
		{
			Main.O0.oOO00..O.O_____00.(base.Controls);
		}

		// Token: 0x04001431 RID: 5169
		private IContainer <<EMPTY_NAME>>;

		// Token: 0x04001432 RID: 5170
		[CompilerGenerated]
		private Label <<EMPTY_NAME>>;

		// Token: 0x04001433 RID: 5171
		[CompilerGenerated]
		private C1CheckBox <<EMPTY_NAME>>;

		// Token: 0x04001434 RID: 5172
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x04001435 RID: 5173
		[CompilerGenerated]
		private RadioButton <<EMPTY_NAME>>;

		// Token: 0x04001436 RID: 5174
		[CompilerGenerated]
		private RadioButton <<EMPTY_NAME>>;

		// Token: 0x04001437 RID: 5175
		[CompilerGenerated]
		private Label <<EMPTY_NAME>>;
	}
}
