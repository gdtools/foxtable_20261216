using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using C1.Win.C1Input;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x02000386 RID: 902
	[DesignerGenerated]
	internal partial class o\u3000\u3002\u3002\u3002\u3000\u3000\u3000\u3000\u3002\u3002\u3000\u3002 : Form
	{
		// Token: 0x060039E4 RID: 14820 RVA: 0x00190A14 File Offset: 0x0018EC14
		[DebuggerNonUserCode]
		protected virtual void <<EMPTY_NAME>>(bool A_0)
		{
			try
			{
				if (A_0 && this.O_0oo.0o. != null)
				{
					this.O_0oo.0o..Dispose();
				}
			}
			finally
			{
				base.Dispose(A_0);
			}
		}

		// Token: 0x060039E5 RID: 14821 RVA: 0x00190A54 File Offset: 0x0018EC54
		[DebuggerStepThrough]
		private void <<EMPTY_NAME>>()
		{
			this.OOO.0_Oo0oO.(new C1Button());
			this.oo0OO000OO._.(new C1Button());
			this.oo0OO000OO._.(new Label());
			this.oo0OO000OO._.(new C1TextBox());
			this.OOO.0_Oo0oO.(new C1TextBox());
			this.OOO.0_Oo0oO.(new Label());
			this.O.0_O0.(new Label());
			base.SuspendLayout();
			this.OOO_.o.().DialogResult = DialogResult.Cancel;
			this.OOO_.o.().Location = new Point(205, 166);
			this.OOO_.o.().Name = "btnCancel";
			this.OOO_.o.().Size = new Size(75, 23);
			this.OOO_.o.().TabIndex = 10;
			this.OOO_.o.().Text = "取消";
			this.OOO_.o.().UseVisualStyleBackColor = true;
			this.o0.o0.().Location = new Point(124, 166);
			this.o0.o0.().Name = "btnAccept";
			this.o0.o0.().Size = new Size(75, 23);
			this.o0.o0.().TabIndex = 9;
			this.o0.o0.().Text = "确定";
			this.o0.o0.().UseVisualStyleBackColor = true;
			this.O._0O0O.().Location = new Point(14, 106);
			this.O._0O0O.().Name = "Label3";
			this.O._0O0O.().Size = new Size(388, 37);
			this.O._0O0O.().TabIndex = 11;
			this.O._0O0O.().Text = "提示:标题是表名更具描述性的表示，可以不输入，直接用表名作为标题。";
			this.o__O_.0.().Location = new Point(12, 78);
			this.o__O_.0.().Name = "txtCaption";
			this.o__O_.0.().Size = new Size(390, 21);
			this.o__O_.0.().TabIndex = 8;
			this.OOO_.o.().Location = new Point(12, 24);
			this.OOO_.o.().Name = "txtName";
			this.OOO_.o.().Size = new Size(390, 21);
			this.OOO_.o.().TabIndex = 5;
			this.OOO_.o.().AutoSize = true;
			this.OOO_.o.().Location = new Point(12, 63);
			this.OOO_.o.().Name = "Label2";
			this.OOO_.o.().Size = new Size(95, 12);
			this.OOO_.o.().TabIndex = 7;
			this.OOO_.o.().Text = "请输入新的标题:";
			this.o__O_.0.().AutoSize = true;
			this.o__O_.0.().Location = new Point(12, 9);
			this.o__O_.0.().Name = "Label1";
			this.o__O_.0.().Size = new Size(95, 12);
			this.o__O_.0.().TabIndex = 6;
			this.o__O_.0.().Text = "请输入新的表名:";
			base.AutoScaleDimensions = new SizeF(6f, 12f);
			base.AutoScaleMode = AutoScaleMode.Font;
			base.ClientSize = new Size(416, 201);
			base.Controls.Add(this.OOO_.o.());
			base.Controls.Add(this.o0.o0.());
			base.Controls.Add(this.O._0O0O.());
			base.Controls.Add(this.o__O_.0.());
			base.Controls.Add(this.OOO_.o.());
			base.Controls.Add(this.OOO_.o.());
			base.Controls.Add(this.o__O_.0.());
			base.FormBorderStyle = FormBorderStyle.FixedDialog;
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = "O.0..0..";
			base.ShowIcon = false;
			base.ShowInTaskbar = false;
			base.StartPosition = FormStartPosition.CenterScreen;
			this.Text = "重命名表";
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		// Token: 0x060039E6 RID: 14822 RVA: 0x00190E26 File Offset: 0x0018F026
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.O_0oo.0o.;
		}

		// Token: 0x060039E7 RID: 14823 RVA: 0x00190E2E File Offset: 0x0018F02E
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			this.O_0oo.0o. = A_0;
		}

		// Token: 0x060039E8 RID: 14824 RVA: 0x00190E37 File Offset: 0x0018F037
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.oo0OO000OO._.;
		}

		// Token: 0x060039E9 RID: 14825 RVA: 0x00190E40 File Offset: 0x0018F040
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.o0.o0.);
			C1Button c1Button = this.oo0OO000OO._.;
			if (c1Button != null)
			{
				c1Button.Click -= value;
			}
			this.oo0OO000OO._. = A_0;
			c1Button = this.oo0OO000OO._.;
			if (c1Button != null)
			{
				c1Button.Click += value;
			}
		}

		// Token: 0x060039EA RID: 14826 RVA: 0x00190E83 File Offset: 0x0018F083
		[CompilerGenerated]
		internal virtual Label <<EMPTY_NAME>>()
		{
			return this.O_0oo.0o.;
		}

		// Token: 0x060039EB RID: 14827 RVA: 0x00190E8B File Offset: 0x0018F08B
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(Label A_0)
		{
			this.O_0oo.0o. = A_0;
		}

		// Token: 0x060039EC RID: 14828 RVA: 0x00190E94 File Offset: 0x0018F094
		[CompilerGenerated]
		internal virtual C1TextBox <<EMPTY_NAME>>()
		{
			return this.O_0oo.0o.;
		}

		// Token: 0x060039ED RID: 14829 RVA: 0x00190E9C File Offset: 0x0018F09C
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1TextBox A_0)
		{
			this.O_0oo.0o. = A_0;
		}

		// Token: 0x060039EE RID: 14830 RVA: 0x00190EA5 File Offset: 0x0018F0A5
		[CompilerGenerated]
		internal virtual C1TextBox <<EMPTY_NAME>>()
		{
			return this.OOO_Oo0o.oOO0.;
		}

		// Token: 0x060039EF RID: 14831 RVA: 0x00190EAD File Offset: 0x0018F0AD
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1TextBox A_0)
		{
			this.OOO_Oo0o.oOO0. = A_0;
		}

		// Token: 0x060039F0 RID: 14832 RVA: 0x00190EB6 File Offset: 0x0018F0B6
		[CompilerGenerated]
		internal virtual Label <<EMPTY_NAME>>()
		{
			return this.OOO_Oo0o.oOO0.;
		}

		// Token: 0x060039F1 RID: 14833 RVA: 0x00190EBE File Offset: 0x0018F0BE
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(Label A_0)
		{
			this.OOO_Oo0o.oOO0. = A_0;
		}

		// Token: 0x060039F2 RID: 14834 RVA: 0x00190EC7 File Offset: 0x0018F0C7
		[CompilerGenerated]
		internal virtual Label <<EMPTY_NAME>>()
		{
			return this.O0_O_O0o.__0.;
		}

		// Token: 0x060039F3 RID: 14835 RVA: 0x00190ECF File Offset: 0x0018F0CF
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(Label A_0)
		{
			this.O0_O_O0o.__0. = A_0;
		}

		// Token: 0x060039F4 RID: 14836 RVA: 0x00190ED8 File Offset: 0x0018F0D8
		private bool <<EMPTY_NAME>>()
		{
			string text = this.OOO_.o.().Text.Trim();
			if (this.O_0oo.0o. == null)
			{
				if (this.OOO_.o.() || Operators.CompareString(text, this.O_0oo.0o., true) != 0 || Operators.CompareString(text, "", true) == 0)
				{
					return OooOOoOOo.oOoo0.0_O_.(text);
				}
			}
			else if (Operators.CompareString(text, this.O_0oo.0o., true) != 0 || Operators.CompareString(text, "", true) == 0)
			{
				if (this.O_0oo.0o..Contains(text))
				{
					MessageBox.Show("已经存在同名表！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
					return false;
				}
				return O__OO0__O.O0O0.o_.(text);
			}
			return true;
		}

		// Token: 0x060039F5 RID: 14837 RVA: 0x00190F7A File Offset: 0x0018F17A
		public bool <<EMPTY_NAME>>()
		{
			return this.O_0oo.0o.;
		}

		// Token: 0x060039F6 RID: 14838 RVA: 0x00190F82 File Offset: 0x0018F182
		public void <<EMPTY_NAME>>(bool A_0)
		{
			this.O_0oo.0o. = A_0;
			if (A_0)
			{
				this.Text = "增加表";
				this.o__O_.0.().Text = "请输入表名:";
				this.OOO_.o.().Text = "请输入标题:";
			}
		}

		// Token: 0x060039F7 RID: 14839 RVA: 0x00190FB9 File Offset: 0x0018F1B9
		internal string <<EMPTY_NAME>>()
		{
			return this.OOO_.o.().Text.Trim();
		}

		// Token: 0x060039F8 RID: 14840 RVA: 0x00190FCB File Offset: 0x0018F1CB
		internal string <<EMPTY_NAME>>()
		{
			return this.o__O_.0.().Text.Trim();
		}

		// Token: 0x060039F9 RID: 14841 RVA: 0x00190FDD File Offset: 0x0018F1DD
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			if (this.OOO.0_Oo0oO.())
			{
				base.DialogResult = DialogResult.OK;
			}
		}

		// Token: 0x060039FA RID: 14842 RVA: 0x00190FF0 File Offset: 0x0018F1F0
		public o\u3000\u3002\u3002\u3002\u3000\u3000\u3000\u3000\u3002\u3002\u3000\u3002(string A_0, string A_1)
		{
			base.FormClosed += this.o0.o0.;
			this.o__O_.0.();
			Main.O0.oOO00..O_00_ooO_o_.O.(base.Controls, "(default)");
			this.O_0oo.0o. = A_0;
			this.OOO_.o.().Value = A_0;
			this.o__O_.0.().Value = A_1;
		}

		// Token: 0x060039FB RID: 14843 RVA: 0x0019104F File Offset: 0x0018F24F
		private void <<EMPTY_NAME>>(object A_0, FormClosedEventArgs A_1)
		{
			Main.O0.oOO00..O.O_____00.(base.Controls);
		}

		// Token: 0x040017F9 RID: 6137
		private IContainer <<EMPTY_NAME>>;

		// Token: 0x040017FA RID: 6138
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x040017FB RID: 6139
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x040017FC RID: 6140
		[CompilerGenerated]
		private Label <<EMPTY_NAME>>;

		// Token: 0x040017FD RID: 6141
		[CompilerGenerated]
		private C1TextBox <<EMPTY_NAME>>;

		// Token: 0x040017FE RID: 6142
		[CompilerGenerated]
		private C1TextBox <<EMPTY_NAME>>;

		// Token: 0x040017FF RID: 6143
		[CompilerGenerated]
		private Label <<EMPTY_NAME>>;

		// Token: 0x04001800 RID: 6144
		[CompilerGenerated]
		private Label <<EMPTY_NAME>>;

		// Token: 0x04001801 RID: 6145
		internal bool <<EMPTY_NAME>>;

		// Token: 0x04001802 RID: 6146
		private string <<EMPTY_NAME>>;

		// Token: 0x04001803 RID: 6147
		internal List<string> <<EMPTY_NAME>>;
	}
}
