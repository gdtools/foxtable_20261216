using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using C1.Win.C1Input;
using Foxtable.My;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x020000EA RID: 234
	[EditorBrowsable(EditorBrowsableState.Never)]
	[DesignerGenerated]
	public partial class O\u3002\u3000\u3002\u3000\u3000\u3000\u3000\u3002\u3000\u3002\u3000 : Form
	{
		// Token: 0x06000D69 RID: 3433 RVA: 0x0006EEF4 File Offset: 0x0006D0F4
		[DebuggerNonUserCode]
		protected virtual void <<EMPTY_NAME>>(bool A_0)
		{
			try
			{
				if (A_0 && this.o0.o0. != null)
				{
					this.o0.o0..Dispose();
				}
			}
			finally
			{
				base.Dispose(A_0);
			}
		}

		// Token: 0x06000D6A RID: 3434 RVA: 0x0006EF34 File Offset: 0x0006D134
		[DebuggerStepThrough]
		private void <<EMPTY_NAME>>()
		{
			this.O0oo0.O_0Oo_o.(new Label());
			this.O_OOO0O.0_.(new RadioButton());
			this.O0oo0.O_0Oo_o.(new RadioButton());
			this.O0oo0.O_0Oo_o.(new C1TextBox());
			this.O0oo0.O_0Oo_o.(new C1Button());
			this.O_OOO0O.0_.(new C1Button());
			base.SuspendLayout();
			this.OO0_0_.oO0.().AutoSize = true;
			this.OO0_0_.oO0.().Location = new Point(13, 18);
			this.OO0_0_.oO0.().Name = "Label1";
			this.OO0_0_.oO0.().Size = new Size(119, 12);
			this.OO0_0_.oO0.().TabIndex = 0;
			this.OO0_0_.oO0.().Text = "文件已存在，请选择:";
			this.OO0_0_.oO0.().AutoSize = true;
			this.OO0_0_.oO0.().Checked = true;
			this.OO0_0_.oO0.().Location = new Point(31, 42);
			this.OO0_0_.oO0.().Name = "rdoOverWrite";
			this.OO0_0_.oO0.().Size = new Size(95, 16);
			this.OO0_0_.oO0.().TabIndex = 1;
			this.OO0_0_.oO0.().TabStop = true;
			this.OO0_0_.oO0.().Text = "覆盖现有文件";
			this.OO0_0_.oO0.().UseVisualStyleBackColor = true;
			this.oO_OoOo0o.0o_0.().AutoSize = true;
			this.oO_OoOo0o.0o_0.().Location = new Point(31, 65);
			this.oO_OoOo0o.0o_0.().Name = "rdoRename";
			this.oO_OoOo0o.0o_0.().Size = new Size(113, 16);
			this.oO_OoOo0o.0o_0.().TabIndex = 2;
			this.oO_OoOo0o.0o_0.().Text = "将文件重命名为:";
			this.oO_OoOo0o.0o_0.().UseVisualStyleBackColor = true;
			this.OO0_0_.oO0.().Enabled = false;
			this.OO0_0_.oO0.().Location = new Point(31, 87);
			this.OO0_0_.oO0.().Name = "TextBox1";
			this.OO0_0_.oO0.().Size = new Size(245, 21);
			this.OO0_0_.oO0.().TabIndex = 4;
			this.oO_OoOo0o.0o_0.().Location = new Point(69, 126);
			this.oO_OoOo0o.0o_0.().Name = "Button1";
			this.oO_OoOo0o.0o_0.().Size = new Size(75, 23);
			this.oO_OoOo0o.0o_0.().TabIndex = 5;
			this.oO_OoOo0o.0o_0.().Text = "确定";
			this.oO_OoOo0o.0o_0.().UseVisualStyleBackColor = true;
			this.OO0_0_.oO0.().DialogResult = DialogResult.Cancel;
			this.OO0_0_.oO0.().Location = new Point(159, 126);
			this.OO0_0_.oO0.().Name = "Button2";
			this.OO0_0_.oO0.().Size = new Size(75, 23);
			this.OO0_0_.oO0.().TabIndex = 6;
			this.OO0_0_.oO0.().Text = "取消";
			this.OO0_0_.oO0.().UseVisualStyleBackColor = true;
			base.AutoScaleDimensions = new SizeF(6f, 12f);
			base.AutoScaleMode = AutoScaleMode.Font;
			base.ClientSize = new Size(304, 169);
			base.Controls.Add(this.OO0_0_.oO0.());
			base.Controls.Add(this.oO_OoOo0o.0o_0.());
			base.Controls.Add(this.OO0_0_.oO0.());
			base.Controls.Add(this.oO_OoOo0o.0o_0.());
			base.Controls.Add(this.OO0_0_.oO0.());
			base.Controls.Add(this.OO0_0_.oO0.());
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = "MainTable";
			base.ShowIcon = false;
			base.ShowInTaskbar = false;
			base.StartPosition = FormStartPosition.CenterScreen;
			this.Text = "提示";
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		// Token: 0x06000D6B RID: 3435 RVA: 0x0006F2D8 File Offset: 0x0006D4D8
		[CompilerGenerated]
		internal virtual Label <<EMPTY_NAME>>()
		{
			return this.O0oo0.O_0Oo_o.;
		}

		// Token: 0x06000D6C RID: 3436 RVA: 0x0006F2E0 File Offset: 0x0006D4E0
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(Label A_0)
		{
			this.O0oo0.O_0Oo_o. = A_0;
		}

		// Token: 0x06000D6D RID: 3437 RVA: 0x0006F2E9 File Offset: 0x0006D4E9
		[CompilerGenerated]
		internal virtual C1TextBox <<EMPTY_NAME>>()
		{
			return this.o0.o0.;
		}

		// Token: 0x06000D6E RID: 3438 RVA: 0x0006F2F1 File Offset: 0x0006D4F1
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1TextBox A_0)
		{
			this.o0.o0. = A_0;
		}

		// Token: 0x06000D6F RID: 3439 RVA: 0x0006F2FA File Offset: 0x0006D4FA
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.O0oo0.O_0Oo_o.;
		}

		// Token: 0x06000D70 RID: 3440 RVA: 0x0006F304 File Offset: 0x0006D504
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.oO_OoOo0o.0o_0.);
			C1Button o0oo0.O_0Oo_o. = this.O0oo0.O_0Oo_o.;
			if (o0oo0.O_0Oo_o. != null)
			{
				o0oo0.O_0Oo_o..Click -= value;
			}
			this.O0oo0.O_0Oo_o. = A_0;
			o0oo0.O_0Oo_o. = this.O0oo0.O_0Oo_o.;
			if (o0oo0.O_0Oo_o. != null)
			{
				o0oo0.O_0Oo_o..Click += value;
			}
		}

		// Token: 0x06000D71 RID: 3441 RVA: 0x0006F347 File Offset: 0x0006D547
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.O_OOO0O.0_.;
		}

		// Token: 0x06000D72 RID: 3442 RVA: 0x0006F34F File Offset: 0x0006D54F
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			this.O_OOO0O.0_. = A_0;
		}

		// Token: 0x06000D73 RID: 3443 RVA: 0x0006F358 File Offset: 0x0006D558
		[CompilerGenerated]
		public virtual RadioButton <<EMPTY_NAME>>()
		{
			return this.o0.o0.;
		}

		// Token: 0x06000D74 RID: 3444 RVA: 0x0006F360 File Offset: 0x0006D560
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		public virtual void <<EMPTY_NAME>>(RadioButton A_0)
		{
			this.o0.o0. = A_0;
		}

		// Token: 0x06000D75 RID: 3445 RVA: 0x0006F369 File Offset: 0x0006D569
		[CompilerGenerated]
		public virtual RadioButton <<EMPTY_NAME>>()
		{
			return this.o_0__.oOo__o0.;
		}

		// Token: 0x06000D76 RID: 3446 RVA: 0x0006F374 File Offset: 0x0006D574
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		public virtual void <<EMPTY_NAME>>(RadioButton A_0)
		{
			EventHandler value = new EventHandler(this.O0oo0.O_0Oo_o.);
			RadioButton radioButton = this.o_0__.oOo__o0.;
			if (radioButton != null)
			{
				radioButton.CheckedChanged -= value;
			}
			this.o_0__.oOo__o0. = A_0;
			radioButton = this.o_0__.oOo__o0.;
			if (radioButton != null)
			{
				radioButton.CheckedChanged += value;
			}
		}

		// Token: 0x06000D77 RID: 3447 RVA: 0x0006F3B8 File Offset: 0x0006D5B8
		public O\u3002\u3000\u3002\u3000\u3000\u3000\u3000\u3002\u3000\u3002\u3000(string A_0)
		{
			base.FormClosed += this.OO0_0_.oO0.;
			this.OO0_0_.oO0.();
			Main.O0.oOO00..O_00_ooO_o_.O.(base.Controls, "(default)");
			this.OO0_0_.oO0.().Value = c.oo0o__o00O._.().FileSystem.GetName(A_0);
			this.o_0__.oOo__o0. = A_0;
			this.o0.o0. = c.oo0o__o00O._.().FileSystem.GetParentPath(A_0);
		}

		// Token: 0x06000D78 RID: 3448 RVA: 0x0006F430 File Offset: 0x0006D630
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			if (this.oO_OoOo0o.0o_0.().Checked)
			{
				if (Operators.CompareString(this.OO0_0_.oO0.().Text.Trim(), "", true) == 0)
				{
					return;
				}
				if (c.oo0o__o00O._.().FileSystem.FileExists(this.o0.o0. + "\\" + this.OO0_0_.oO0.().Text.Trim()))
				{
					MessageBox.Show("文件已经存在，请输入新的文件名！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
					return;
				}
			}
			else
			{
				try
				{
					c.oo0o__o00O._.().FileSystem.DeleteFile(this.o_0__.oOo__o0.);
				}
				catch (Exception ex)
				{
					return;
				}
			}
			this.o_0__.oOo__o0. = this.o0.o0. + "\\" + this.OO0_0_.oO0.().Text.Trim();
			base.DialogResult = DialogResult.OK;
		}

		// Token: 0x06000D79 RID: 3449 RVA: 0x0006F514 File Offset: 0x0006D714
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			this.OO0_0_.oO0.().Enabled = this.oO_OoOo0o.0o_0.().Checked;
		}

		// Token: 0x06000D7A RID: 3450 RVA: 0x0006F52C File Offset: 0x0006D72C
		private void <<EMPTY_NAME>>(object A_0, FormClosedEventArgs A_1)
		{
			Main.O0.oOO00..O.O_____00.(base.Controls);
		}

		// Token: 0x04000535 RID: 1333
		private IContainer <<EMPTY_NAME>>;

		// Token: 0x04000536 RID: 1334
		[CompilerGenerated]
		private Label <<EMPTY_NAME>>;

		// Token: 0x04000537 RID: 1335
		[CompilerGenerated]
		private C1TextBox <<EMPTY_NAME>>;

		// Token: 0x04000538 RID: 1336
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x04000539 RID: 1337
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x0400053A RID: 1338
		[CompilerGenerated]
		private RadioButton <<EMPTY_NAME>>;

		// Token: 0x0400053B RID: 1339
		[CompilerGenerated]
		private RadioButton <<EMPTY_NAME>>;

		// Token: 0x0400053C RID: 1340
		private string <<EMPTY_NAME>>;

		// Token: 0x0400053D RID: 1341
		public string <<EMPTY_NAME>>;
	}
}
