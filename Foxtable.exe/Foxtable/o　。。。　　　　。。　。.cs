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
	// Token: 0x02000396 RID: 918
	[DesignerGenerated]
	internal partial class o\u3000\u3002\u3002\u3002\u3000\u3000\u3000\u3000\u3002\u3002\u3000\u3002 : Form
	{
		// Token: 0x06003C52 RID: 15442 RVA: 0x001B6150 File Offset: 0x001B4350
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

		// Token: 0x06003C53 RID: 15443 RVA: 0x001B6190 File Offset: 0x001B4390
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

		// Token: 0x06003C54 RID: 15444 RVA: 0x001B6562 File Offset: 0x001B4762
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.O_0oo.0o.;
		}

		// Token: 0x06003C55 RID: 15445 RVA: 0x001B656A File Offset: 0x001B476A
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			this.O_0oo.0o. = A_0;
		}

		// Token: 0x06003C56 RID: 15446 RVA: 0x001B6573 File Offset: 0x001B4773
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.oo0OO000OO._.;
		}

		// Token: 0x06003C57 RID: 15447 RVA: 0x001B657C File Offset: 0x001B477C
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

		// Token: 0x06003C58 RID: 15448 RVA: 0x001B65BF File Offset: 0x001B47BF
		[CompilerGenerated]
		internal virtual Label <<EMPTY_NAME>>()
		{
			return this.O_0oo.0o.;
		}

		// Token: 0x06003C59 RID: 15449 RVA: 0x001B65C7 File Offset: 0x001B47C7
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(Label A_0)
		{
			this.O_0oo.0o. = A_0;
		}

		// Token: 0x06003C5A RID: 15450 RVA: 0x001B65D0 File Offset: 0x001B47D0
		[CompilerGenerated]
		internal virtual C1TextBox <<EMPTY_NAME>>()
		{
			return this.O_0oo.0o.;
		}

		// Token: 0x06003C5B RID: 15451 RVA: 0x001B65D8 File Offset: 0x001B47D8
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1TextBox A_0)
		{
			this.O_0oo.0o. = A_0;
		}

		// Token: 0x06003C5C RID: 15452 RVA: 0x001B65E1 File Offset: 0x001B47E1
		[CompilerGenerated]
		internal virtual C1TextBox <<EMPTY_NAME>>()
		{
			return this.OOO_Oo0o.oOO0.;
		}

		// Token: 0x06003C5D RID: 15453 RVA: 0x001B65E9 File Offset: 0x001B47E9
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1TextBox A_0)
		{
			this.OOO_Oo0o.oOO0. = A_0;
		}

		// Token: 0x06003C5E RID: 15454 RVA: 0x001B65F2 File Offset: 0x001B47F2
		[CompilerGenerated]
		internal virtual Label <<EMPTY_NAME>>()
		{
			return this.OOO_Oo0o.oOO0.;
		}

		// Token: 0x06003C5F RID: 15455 RVA: 0x001B65FA File Offset: 0x001B47FA
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(Label A_0)
		{
			this.OOO_Oo0o.oOO0. = A_0;
		}

		// Token: 0x06003C60 RID: 15456 RVA: 0x001B6603 File Offset: 0x001B4803
		[CompilerGenerated]
		internal virtual Label <<EMPTY_NAME>>()
		{
			return this.O0_O_O0o.__0.;
		}

		// Token: 0x06003C61 RID: 15457 RVA: 0x001B660B File Offset: 0x001B480B
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(Label A_0)
		{
			this.O0_O_O0o.__0. = A_0;
		}

		// Token: 0x06003C62 RID: 15458 RVA: 0x001B6614 File Offset: 0x001B4814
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

		// Token: 0x06003C63 RID: 15459 RVA: 0x001B66B6 File Offset: 0x001B48B6
		public bool <<EMPTY_NAME>>()
		{
			return this.O_0oo.0o.;
		}

		// Token: 0x06003C64 RID: 15460 RVA: 0x001B66BE File Offset: 0x001B48BE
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

		// Token: 0x06003C65 RID: 15461 RVA: 0x001B66F5 File Offset: 0x001B48F5
		internal string <<EMPTY_NAME>>()
		{
			return this.OOO_.o.().Text.Trim();
		}

		// Token: 0x06003C66 RID: 15462 RVA: 0x001B6707 File Offset: 0x001B4907
		internal string <<EMPTY_NAME>>()
		{
			return this.o__O_.0.().Text.Trim();
		}

		// Token: 0x06003C67 RID: 15463 RVA: 0x001B6719 File Offset: 0x001B4919
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			if (this.OOO.0_Oo0oO.())
			{
				base.DialogResult = DialogResult.OK;
			}
		}

		// Token: 0x06003C68 RID: 15464 RVA: 0x001B672C File Offset: 0x001B492C
		public o\u3000\u3002\u3002\u3002\u3000\u3000\u3000\u3000\u3002\u3002\u3000\u3002(string A_0, string A_1)
		{
			base.FormClosed += this.o0.o0.;
			this.o__O_.0.();
			Main.O0.oOO00..O_00_ooO_o_.O.(base.Controls, "(default)");
			this.O_0oo.0o. = A_0;
			this.OOO_.o.().Value = A_0;
			this.o__O_.0.().Value = A_1;
		}

		// Token: 0x06003C69 RID: 15465 RVA: 0x001B678B File Offset: 0x001B498B
		private void <<EMPTY_NAME>>(object A_0, FormClosedEventArgs A_1)
		{
			Main.O0.oOO00..O.O_____00.(base.Controls);
		}

		// Token: 0x040018D2 RID: 6354
		private IContainer <<EMPTY_NAME>>;

		// Token: 0x040018D3 RID: 6355
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x040018D4 RID: 6356
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x040018D5 RID: 6357
		[CompilerGenerated]
		private Label <<EMPTY_NAME>>;

		// Token: 0x040018D6 RID: 6358
		[CompilerGenerated]
		private C1TextBox <<EMPTY_NAME>>;

		// Token: 0x040018D7 RID: 6359
		[CompilerGenerated]
		private C1TextBox <<EMPTY_NAME>>;

		// Token: 0x040018D8 RID: 6360
		[CompilerGenerated]
		private Label <<EMPTY_NAME>>;

		// Token: 0x040018D9 RID: 6361
		[CompilerGenerated]
		private Label <<EMPTY_NAME>>;

		// Token: 0x040018DA RID: 6362
		internal bool <<EMPTY_NAME>>;

		// Token: 0x040018DB RID: 6363
		private string <<EMPTY_NAME>>;

		// Token: 0x040018DC RID: 6364
		internal List<string> <<EMPTY_NAME>>;
	}
}
