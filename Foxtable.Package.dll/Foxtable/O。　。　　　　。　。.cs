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
	// Token: 0x020000DD RID: 221
	[EditorBrowsable(EditorBrowsableState.Never)]
	[DesignerGenerated]
	public partial class O\u3002\u3000\u3002\u3000\u3000\u3000\u3000\u3002\u3000\u3002\u3000 : Form
	{
		// Token: 0x06000C63 RID: 3171 RVA: 0x00059AC0 File Offset: 0x00057CC0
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

		// Token: 0x06000C64 RID: 3172 RVA: 0x00059B00 File Offset: 0x00057D00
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

		// Token: 0x06000C65 RID: 3173 RVA: 0x00059EA4 File Offset: 0x000580A4
		[CompilerGenerated]
		internal virtual Label <<EMPTY_NAME>>()
		{
			return this.O0oo0.O_0Oo_o.;
		}

		// Token: 0x06000C66 RID: 3174 RVA: 0x00059EAC File Offset: 0x000580AC
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(Label A_0)
		{
			this.O0oo0.O_0Oo_o. = A_0;
		}

		// Token: 0x06000C67 RID: 3175 RVA: 0x00059EB5 File Offset: 0x000580B5
		[CompilerGenerated]
		internal virtual C1TextBox <<EMPTY_NAME>>()
		{
			return this.o0.o0.;
		}

		// Token: 0x06000C68 RID: 3176 RVA: 0x00059EBD File Offset: 0x000580BD
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1TextBox A_0)
		{
			this.o0.o0. = A_0;
		}

		// Token: 0x06000C69 RID: 3177 RVA: 0x00059EC6 File Offset: 0x000580C6
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.O0oo0.O_0Oo_o.;
		}

		// Token: 0x06000C6A RID: 3178 RVA: 0x00059ED0 File Offset: 0x000580D0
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

		// Token: 0x06000C6B RID: 3179 RVA: 0x00059F13 File Offset: 0x00058113
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.O_OOO0O.0_.;
		}

		// Token: 0x06000C6C RID: 3180 RVA: 0x00059F1B File Offset: 0x0005811B
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			this.O_OOO0O.0_. = A_0;
		}

		// Token: 0x06000C6D RID: 3181 RVA: 0x00059F24 File Offset: 0x00058124
		[CompilerGenerated]
		public virtual RadioButton <<EMPTY_NAME>>()
		{
			return this.o0.o0.;
		}

		// Token: 0x06000C6E RID: 3182 RVA: 0x00059F2C File Offset: 0x0005812C
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		public virtual void <<EMPTY_NAME>>(RadioButton A_0)
		{
			this.o0.o0. = A_0;
		}

		// Token: 0x06000C6F RID: 3183 RVA: 0x00059F35 File Offset: 0x00058135
		[CompilerGenerated]
		public virtual RadioButton <<EMPTY_NAME>>()
		{
			return this.o_0__.oOo__o0.;
		}

		// Token: 0x06000C70 RID: 3184 RVA: 0x00059F40 File Offset: 0x00058140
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

		// Token: 0x06000C71 RID: 3185 RVA: 0x00059F84 File Offset: 0x00058184
		public O\u3002\u3000\u3002\u3000\u3000\u3000\u3000\u3002\u3000\u3002\u3000(string A_0)
		{
			base.FormClosed += this.OO0_0_.oO0.;
			this.OO0_0_.oO0.();
			Main.O0.oOO00..O_00_ooO_o_.O.(base.Controls, "(default)");
			this.OO0_0_.oO0.().Value = c.oo0o__o00O._.().FileSystem.GetName(A_0);
			this.o_0__.oOo__o0. = A_0;
			this.o0.o0. = c.oo0o__o00O._.().FileSystem.GetParentPath(A_0);
		}

		// Token: 0x06000C72 RID: 3186 RVA: 0x00059FFC File Offset: 0x000581FC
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

		// Token: 0x06000C73 RID: 3187 RVA: 0x0005A0E0 File Offset: 0x000582E0
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			this.OO0_0_.oO0.().Enabled = this.oO_OoOo0o.0o_0.().Checked;
		}

		// Token: 0x06000C74 RID: 3188 RVA: 0x0005A0F8 File Offset: 0x000582F8
		private void <<EMPTY_NAME>>(object A_0, FormClosedEventArgs A_1)
		{
			Main.O0.oOO00..O.O_____00.(base.Controls);
		}

		// Token: 0x040004C1 RID: 1217
		private IContainer <<EMPTY_NAME>>;

		// Token: 0x040004C2 RID: 1218
		[CompilerGenerated]
		private Label <<EMPTY_NAME>>;

		// Token: 0x040004C3 RID: 1219
		[CompilerGenerated]
		private C1TextBox <<EMPTY_NAME>>;

		// Token: 0x040004C4 RID: 1220
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x040004C5 RID: 1221
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x040004C6 RID: 1222
		[CompilerGenerated]
		private RadioButton <<EMPTY_NAME>>;

		// Token: 0x040004C7 RID: 1223
		[CompilerGenerated]
		private RadioButton <<EMPTY_NAME>>;

		// Token: 0x040004C8 RID: 1224
		private string <<EMPTY_NAME>>;

		// Token: 0x040004C9 RID: 1225
		public string <<EMPTY_NAME>>;
	}
}
