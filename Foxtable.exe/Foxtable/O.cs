using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using C1.Win.C1Input;
using Foxtable.My;
using Microsoft.VisualBasic.CompilerServices;
using Microsoft.VisualBasic.FileIO;

namespace Foxtable
{
	// Token: 0x020000EB RID: 235
	[EditorBrowsable(EditorBrowsableState.Never)]
	[DesignerGenerated]
	public partial class O\u3000\u3000\u3000\u3000\u3000\u3000\u3000\u3000 : Form
	{
		// Token: 0x06000D7B RID: 3451 RVA: 0x0006F540 File Offset: 0x0006D740
		[DebuggerNonUserCode]
		protected virtual void <<EMPTY_NAME>>(bool A_0)
		{
			try
			{
				if (A_0 && this.o0O.00. != null)
				{
					this.o0O.00..Dispose();
				}
			}
			finally
			{
				base.Dispose(A_0);
			}
		}

		// Token: 0x06000D7C RID: 3452 RVA: 0x0006F580 File Offset: 0x0006D780
		[DebuggerStepThrough]
		private void <<EMPTY_NAME>>()
		{
			this.o00_.0.(new C1ComboBox());
			this.o00_.0.(new C1TextBox());
			this.o00_.0.(new RadioButton());
			this.o.o0__o0OO.(new RadioButton());
			this.O.oo__O00o0.(new C1Button());
			this.o.o0__o0OO.(new C1Button());
			this.o00_.0.(new CheckBox());
			base.SuspendLayout();
			this.O.oo__O00o0.().DropDownStyle = DropDownStyle.DropDownList;
			this.O.oo__O00o0.().Location = new Point(15, 36);
			this.O.oo__O00o0.().Name = "ComboBox1";
			this.O.oo__O00o0.().Size = new Size(218, 20);
			this.O.oo__O00o0.().TabIndex = 0;
			this.O.oo__O00o0.().Enabled = false;
			this.O.oo__O00o0.().Location = new Point(15, 96);
			this.O.oo__O00o0.().Name = "TextBox1";
			this.O.oo__O00o0.().Size = new Size(218, 21);
			this.O.oo__O00o0.().TabIndex = 3;
			this.Oo_0.0_0oO.().AutoSize = true;
			this.Oo_0.0_0oO.().Checked = true;
			this.Oo_0.0_0oO.().Location = new Point(15, 14);
			this.Oo_0.0_0oO.().Name = "rdoCurrent";
			this.Oo_0.0_0oO.().Size = new Size(95, 16);
			this.Oo_0.0_0oO.().TabIndex = 4;
			this.Oo_0.0_0oO.().TabStop = true;
			this.Oo_0.0_0oO.().Text = "选择现有目录";
			this.Oo_0.0_0oO.().UseVisualStyleBackColor = true;
			this.O.oo__O00o0.().AutoSize = true;
			this.O.oo__O00o0.().Location = new Point(15, 74);
			this.O.oo__O00o0.().Name = "rdoCreate";
			this.O.oo__O00o0.().Size = new Size(95, 16);
			this.O.oo__O00o0.().TabIndex = 5;
			this.O.oo__O00o0.().TabStop = true;
			this.O.oo__O00o0.().Text = "创建新的目录";
			this.O.oo__O00o0.().UseVisualStyleBackColor = true;
			this.o_Oo0O_.__o_.().Location = new Point(42, 174);
			this.o_Oo0O_.__o_.().Name = "Button1";
			this.o_Oo0O_.__o_.().Size = new Size(75, 23);
			this.o_Oo0O_.__o_.().TabIndex = 6;
			this.o_Oo0O_.__o_.().Text = "确定";
			this.o_Oo0O_.__o_.().UseVisualStyleBackColor = true;
			this.O.oo__O00o0.().DialogResult = DialogResult.Cancel;
			this.O.oo__O00o0.().Location = new Point(132, 174);
			this.O.oo__O00o0.().Name = "Button2";
			this.O.oo__O00o0.().Size = new Size(75, 23);
			this.O.oo__O00o0.().TabIndex = 7;
			this.O.oo__O00o0.().Text = "取消";
			this.O.oo__O00o0.().UseVisualStyleBackColor = true;
			this.O.oo__O00o0.().AutoSize = true;
			this.O.oo__O00o0.().Location = new Point(15, 134);
			this.O.oo__O00o0.().Name = "CheckBox1";
			this.O.oo__O00o0.().Size = new Size(108, 16);
			this.O.oo__O00o0.().TabIndex = 8;
			this.O.oo__O00o0.().Text = "不再显示此窗口";
			this.O.oo__O00o0.().UseVisualStyleBackColor = true;
			base.AutoScaleDimensions = new SizeF(6f, 12f);
			base.AutoScaleMode = AutoScaleMode.Font;
			base.ClientSize = new Size(249, 209);
			base.Controls.Add(this.O.oo__O00o0.());
			base.Controls.Add(this.O.oo__O00o0.());
			base.Controls.Add(this.o_Oo0O_.__o_.());
			base.Controls.Add(this.O.oo__O00o0.());
			base.Controls.Add(this.Oo_0.0_0oO.());
			base.Controls.Add(this.O.oo__O00o0.());
			base.Controls.Add(this.O.oo__O00o0.());
			base.FormBorderStyle = FormBorderStyle.FixedDialog;
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = "ooo..O.O.";
			base.ShowIcon = false;
			base.ShowInTaskbar = false;
			base.StartPosition = FormStartPosition.CenterScreen;
			this.Text = "选择目录";
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		// Token: 0x06000D7D RID: 3453 RVA: 0x0006F9BB File Offset: 0x0006DBBB
		[CompilerGenerated]
		internal virtual C1ComboBox <<EMPTY_NAME>>()
		{
			return this.o00_.0.;
		}

		// Token: 0x06000D7E RID: 3454 RVA: 0x0006F9C3 File Offset: 0x0006DBC3
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1ComboBox A_0)
		{
			this.o00_.0. = A_0;
		}

		// Token: 0x06000D7F RID: 3455 RVA: 0x0006F9CC File Offset: 0x0006DBCC
		[CompilerGenerated]
		internal virtual C1TextBox <<EMPTY_NAME>>()
		{
			return this.o0O.00.;
		}

		// Token: 0x06000D80 RID: 3456 RVA: 0x0006F9D4 File Offset: 0x0006DBD4
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1TextBox A_0)
		{
			this.o0O.00. = A_0;
		}

		// Token: 0x06000D81 RID: 3457 RVA: 0x0006F9DD File Offset: 0x0006DBDD
		[CompilerGenerated]
		internal virtual RadioButton <<EMPTY_NAME>>()
		{
			return this.o0O.00.;
		}

		// Token: 0x06000D82 RID: 3458 RVA: 0x0006F9E8 File Offset: 0x0006DBE8
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(RadioButton A_0)
		{
			EventHandler value = new EventHandler(this.o0___.o0_0.);
			RadioButton radioButton = this.o0O.00.;
			if (radioButton != null)
			{
				radioButton.CheckedChanged -= value;
			}
			this.o0O.00. = A_0;
			radioButton = this.o0O.00.;
			if (radioButton != null)
			{
				radioButton.CheckedChanged += value;
			}
		}

		// Token: 0x06000D83 RID: 3459 RVA: 0x0006FA2B File Offset: 0x0006DC2B
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.o00_.0.;
		}

		// Token: 0x06000D84 RID: 3460 RVA: 0x0006FA34 File Offset: 0x0006DC34
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.oo0O0___O.Oo.);
			C1Button c1Button = this.o00_.0.;
			if (c1Button != null)
			{
				c1Button.Click -= value;
			}
			this.o00_.0. = A_0;
			c1Button = this.o00_.0.;
			if (c1Button != null)
			{
				c1Button.Click += value;
			}
		}

		// Token: 0x06000D85 RID: 3461 RVA: 0x0006FA77 File Offset: 0x0006DC77
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.o.o0__o0OO.;
		}

		// Token: 0x06000D86 RID: 3462 RVA: 0x0006FA7F File Offset: 0x0006DC7F
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			this.o.o0__o0OO. = A_0;
		}

		// Token: 0x06000D87 RID: 3463 RVA: 0x0006FA88 File Offset: 0x0006DC88
		[CompilerGenerated]
		public virtual CheckBox <<EMPTY_NAME>>()
		{
			return this.o00_.0.;
		}

		// Token: 0x06000D88 RID: 3464 RVA: 0x0006FA90 File Offset: 0x0006DC90
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		public virtual void <<EMPTY_NAME>>(CheckBox A_0)
		{
			this.o00_.0. = A_0;
		}

		// Token: 0x06000D89 RID: 3465 RVA: 0x0006FA99 File Offset: 0x0006DC99
		[CompilerGenerated]
		public virtual RadioButton <<EMPTY_NAME>>()
		{
			return this.ooooO0_.o.;
		}

		// Token: 0x06000D8A RID: 3466 RVA: 0x0006FAA4 File Offset: 0x0006DCA4
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		public virtual void <<EMPTY_NAME>>(RadioButton A_0)
		{
			EventHandler value = new EventHandler(this.OoOO.o0.);
			RadioButton radioButton = this.ooooO0_.o.;
			if (radioButton != null)
			{
				radioButton.CheckedChanged -= value;
			}
			this.ooooO0_.o. = A_0;
			radioButton = this.ooooO0_.o.;
			if (radioButton != null)
			{
				radioButton.CheckedChanged += value;
			}
		}

		// Token: 0x06000D8B RID: 3467 RVA: 0x0006FAE7 File Offset: 0x0006DCE7
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			this.O.oo__O00o0.().Enabled = this.Oo_0.0_0oO.().Checked;
		}

		// Token: 0x06000D8C RID: 3468 RVA: 0x0006FAFF File Offset: 0x0006DCFF
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			this.O.oo__O00o0.().Enabled = this.O.oo__O00o0.().Checked;
		}

		// Token: 0x06000D8D RID: 3469 RVA: 0x0006FB18 File Offset: 0x0006DD18
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			this.O.oo__O00o0.().Items.Add("\\");
			this.O.oo__O00o0.().SelectedIndex = 0;
			try
			{
				foreach (string path in c.oo0o__o00O._.().FileSystem.GetDirectories(this.o0O.00., SearchOption.SearchTopLevelOnly, new string[0]))
				{
					this.O.oo__O00o0.().Items.Add(c.oo0o__o00O._.().FileSystem.GetName(path));
					if (Operators.CompareString(c.oo0o__o00O._.().FileSystem.GetName(path), this.Oo_0o_0oo.0O., true) == 0)
					{
						this.O.oo__O00o0.().SelectedIndex = this.O.oo__O00o0.().Items.Count - 1;
					}
				}
			}
			finally
			{
				IEnumerator<string> enumerator;
				if (enumerator != null)
				{
					enumerator.Dispose();
				}
			}
		}

		// Token: 0x06000D8E RID: 3470 RVA: 0x0006FBF4 File Offset: 0x0006DDF4
		public O\u3000\u3000\u3000\u3000\u3000\u3000\u3000\u3000(string A_0, string A_1)
		{
			base.Load += this.o_Oo0O_.__o_.;
			base.FormClosed += this.oo0O0___O.Oo.;
			this.O.oo__O00o0.();
			Main.O0.oOO00..O_00_ooO_o_.O.(base.Controls, "(default)");
			this.o0O.00. = A_0;
			this.Oo_0o_0oo.0O. = A_1;
			this.O.oo__O00o0.().Value = A_1;
		}

		// Token: 0x06000D8F RID: 3471 RVA: 0x0006FC60 File Offset: 0x0006DE60
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			if (this.O.oo__O00o0.().Checked)
			{
				if (Operators.CompareString(this.O.oo__O00o0.().Text.Trim(), "", true) == 0)
				{
					return;
				}
				if (c.oo0o__o00O._.().FileSystem.DirectoryExists(this.o0O.00. + this.O.oo__O00o0.().Text))
				{
					MessageBox.Show("目录" + this.O.oo__O00o0.().Text + "已经存在！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
					return;
				}
				c.oo0o__o00O._.().FileSystem.CreateDirectory(this.o0O.00. + this.O.oo__O00o0.().Text);
				this.ooooO0_.o. = this.o0O.00. + this.O.oo__O00o0.().Text + "\\";
			}
			else if (this.O.oo__O00o0.().SelectedIndex == 0)
			{
				this.ooooO0_.o. = this.o0O.00.;
			}
			else
			{
				this.ooooO0_.o. = this.o0O.00. + this.O.oo__O00o0.().SelectedItem.ToString() + "\\";
			}
			base.DialogResult = DialogResult.OK;
		}

		// Token: 0x06000D90 RID: 3472 RVA: 0x0006FD7D File Offset: 0x0006DF7D
		private void <<EMPTY_NAME>>(object A_0, FormClosedEventArgs A_1)
		{
			Main.O0.oOO00..O.O_____00.(base.Controls);
		}

		// Token: 0x0400053E RID: 1342
		private IContainer <<EMPTY_NAME>>;

		// Token: 0x0400053F RID: 1343
		[CompilerGenerated]
		private C1ComboBox <<EMPTY_NAME>>;

		// Token: 0x04000540 RID: 1344
		[CompilerGenerated]
		private C1TextBox <<EMPTY_NAME>>;

		// Token: 0x04000541 RID: 1345
		[CompilerGenerated]
		private RadioButton <<EMPTY_NAME>>;

		// Token: 0x04000542 RID: 1346
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x04000543 RID: 1347
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x04000544 RID: 1348
		[CompilerGenerated]
		private CheckBox <<EMPTY_NAME>>;

		// Token: 0x04000545 RID: 1349
		[CompilerGenerated]
		private RadioButton <<EMPTY_NAME>>;

		// Token: 0x04000546 RID: 1350
		private string <<EMPTY_NAME>>;

		// Token: 0x04000547 RID: 1351
		public string <<EMPTY_NAME>>;

		// Token: 0x04000548 RID: 1352
		private string <<EMPTY_NAME>>;
	}
}
