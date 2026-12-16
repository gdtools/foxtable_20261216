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
	// Token: 0x020000DE RID: 222
	[DesignerGenerated]
	[EditorBrowsable(EditorBrowsableState.Never)]
	public partial class O\u3000\u3000\u3000\u3000\u3000\u3000\u3000\u3000 : Form
	{
		// Token: 0x06000C75 RID: 3189 RVA: 0x0005A10C File Offset: 0x0005830C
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

		// Token: 0x06000C76 RID: 3190 RVA: 0x0005A14C File Offset: 0x0005834C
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

		// Token: 0x06000C77 RID: 3191 RVA: 0x0005A587 File Offset: 0x00058787
		[CompilerGenerated]
		internal virtual C1ComboBox <<EMPTY_NAME>>()
		{
			return this.o00_.0.;
		}

		// Token: 0x06000C78 RID: 3192 RVA: 0x0005A58F File Offset: 0x0005878F
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1ComboBox A_0)
		{
			this.o00_.0. = A_0;
		}

		// Token: 0x06000C79 RID: 3193 RVA: 0x0005A598 File Offset: 0x00058798
		[CompilerGenerated]
		internal virtual C1TextBox <<EMPTY_NAME>>()
		{
			return this.o0O.00.;
		}

		// Token: 0x06000C7A RID: 3194 RVA: 0x0005A5A0 File Offset: 0x000587A0
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1TextBox A_0)
		{
			this.o0O.00. = A_0;
		}

		// Token: 0x06000C7B RID: 3195 RVA: 0x0005A5A9 File Offset: 0x000587A9
		[CompilerGenerated]
		internal virtual RadioButton <<EMPTY_NAME>>()
		{
			return this.o0O.00.;
		}

		// Token: 0x06000C7C RID: 3196 RVA: 0x0005A5B4 File Offset: 0x000587B4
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

		// Token: 0x06000C7D RID: 3197 RVA: 0x0005A5F7 File Offset: 0x000587F7
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.o00_.0.;
		}

		// Token: 0x06000C7E RID: 3198 RVA: 0x0005A600 File Offset: 0x00058800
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

		// Token: 0x06000C7F RID: 3199 RVA: 0x0005A643 File Offset: 0x00058843
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.o.o0__o0OO.;
		}

		// Token: 0x06000C80 RID: 3200 RVA: 0x0005A64B File Offset: 0x0005884B
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			this.o.o0__o0OO. = A_0;
		}

		// Token: 0x06000C81 RID: 3201 RVA: 0x0005A654 File Offset: 0x00058854
		[CompilerGenerated]
		public virtual CheckBox <<EMPTY_NAME>>()
		{
			return this.o00_.0.;
		}

		// Token: 0x06000C82 RID: 3202 RVA: 0x0005A65C File Offset: 0x0005885C
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		public virtual void <<EMPTY_NAME>>(CheckBox A_0)
		{
			this.o00_.0. = A_0;
		}

		// Token: 0x06000C83 RID: 3203 RVA: 0x0005A665 File Offset: 0x00058865
		[CompilerGenerated]
		public virtual RadioButton <<EMPTY_NAME>>()
		{
			return this.ooooO0_.o.;
		}

		// Token: 0x06000C84 RID: 3204 RVA: 0x0005A670 File Offset: 0x00058870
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

		// Token: 0x06000C85 RID: 3205 RVA: 0x0005A6B3 File Offset: 0x000588B3
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			this.O.oo__O00o0.().Enabled = this.Oo_0.0_0oO.().Checked;
		}

		// Token: 0x06000C86 RID: 3206 RVA: 0x0005A6CB File Offset: 0x000588CB
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			this.O.oo__O00o0.().Enabled = this.O.oo__O00o0.().Checked;
		}

		// Token: 0x06000C87 RID: 3207 RVA: 0x0005A6E4 File Offset: 0x000588E4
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

		// Token: 0x06000C88 RID: 3208 RVA: 0x0005A7C0 File Offset: 0x000589C0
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

		// Token: 0x06000C89 RID: 3209 RVA: 0x0005A82C File Offset: 0x00058A2C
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

		// Token: 0x06000C8A RID: 3210 RVA: 0x0005A949 File Offset: 0x00058B49
		private void <<EMPTY_NAME>>(object A_0, FormClosedEventArgs A_1)
		{
			Main.O0.oOO00..O.O_____00.(base.Controls);
		}

		// Token: 0x040004CA RID: 1226
		private IContainer <<EMPTY_NAME>>;

		// Token: 0x040004CB RID: 1227
		[CompilerGenerated]
		private C1ComboBox <<EMPTY_NAME>>;

		// Token: 0x040004CC RID: 1228
		[CompilerGenerated]
		private C1TextBox <<EMPTY_NAME>>;

		// Token: 0x040004CD RID: 1229
		[CompilerGenerated]
		private RadioButton <<EMPTY_NAME>>;

		// Token: 0x040004CE RID: 1230
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x040004CF RID: 1231
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x040004D0 RID: 1232
		[CompilerGenerated]
		private CheckBox <<EMPTY_NAME>>;

		// Token: 0x040004D1 RID: 1233
		[CompilerGenerated]
		private RadioButton <<EMPTY_NAME>>;

		// Token: 0x040004D2 RID: 1234
		private string <<EMPTY_NAME>>;

		// Token: 0x040004D3 RID: 1235
		public string <<EMPTY_NAME>>;

		// Token: 0x040004D4 RID: 1236
		private string <<EMPTY_NAME>>;
	}
}
