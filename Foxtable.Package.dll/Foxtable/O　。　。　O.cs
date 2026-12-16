using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using C1.Win.C1Input;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x02000087 RID: 135
	[DesignerGenerated]
	internal partial class O\u3000\u3002\u3000\u3002\u3000O\u3000 : Form
	{
		// Token: 0x060004D7 RID: 1239 RVA: 0x0001BB90 File Offset: 0x00019D90
		[DebuggerNonUserCode]
		protected virtual void <<EMPTY_NAME>>(bool A_0)
		{
			try
			{
				if (A_0 && this.oO0_00o.O. != null)
				{
					this.oO0_00o.O..Dispose();
				}
			}
			finally
			{
				base.Dispose(A_0);
			}
		}

		// Token: 0x060004D8 RID: 1240 RVA: 0x0001BBD0 File Offset: 0x00019DD0
		[DebuggerStepThrough]
		private void <<EMPTY_NAME>>()
		{
			this.OO__.O__o_o0_o.(new C1ComboBox());
			this.O0O0O0.OOo0_o.(new C1TextBox());
			this.OO__.O__o_o0_o.(new C1Button());
			this.O.0_OOO0o0Oo_.(new C1Button());
			this.OoO__0o0.0oO.(new Label());
			this.o0o.00O0.(new Label());
			this.O0O0O0.OOo0_o.(new Label());
			this.o0o.00O0.(new C1TextBox());
			base.SuspendLayout();
			this.OO__.O__o_o0_o.().Location = new Point(12, 32);
			this.OO__.O__o_o0_o.().Name = "cmbCategory";
			this.OO__.O__o_o0_o.().Size = new Size(239, 20);
			this.OO__.O__o_o0_o.().TabIndex = 0;
			this.O.0_OOO0o0Oo_.().Location = new Point(12, 80);
			this.O.0_OOO0o0Oo_.().Multiline = true;
			this.O.0_OOO0o0Oo_.().Name = "txtCode";
			this.O.0_OOO0o0Oo_.().ScrollBars = ScrollBars.Vertical;
			this.O.0_OOO0o0Oo_.().Size = new Size(497, 280);
			this.O.0_OOO0o0Oo_.().TabIndex = 2;
			this.Ooo.0Oo0.().Location = new Point(178, 369);
			this.Ooo.0Oo0.().Name = "Button1";
			this.Ooo.0Oo0.().Size = new Size(75, 23);
			this.Ooo.0Oo0.().TabIndex = 3;
			this.Ooo.0Oo0.().Text = "确定";
			this.Ooo.0Oo0.().UseVisualStyleBackColor = true;
			this.oo.00o0oo.().Location = new Point(269, 369);
			this.oo.00o0oo.().Name = "Button2";
			this.oo.00o0oo.().Size = new Size(75, 23);
			this.oo.00o0oo.().TabIndex = 4;
			this.oo.00o0oo.().Text = "取消";
			this.oo.00o0oo.().UseVisualStyleBackColor = true;
			this.OO__.O__o_o0_o.().AutoSize = true;
			this.OO__.O__o_o0_o.().Location = new Point(12, 12);
			this.OO__.O__o_o0_o.().Name = "Label1";
			this.OO__.O__o_o0_o.().Size = new Size(35, 12);
			this.OO__.O__o_o0_o.().TabIndex = 4;
			this.OO__.O__o_o0_o.().Text = "目录:";
			this.O.0_OOO0o0Oo_.().AutoSize = true;
			this.O.0_OOO0o0Oo_.().Location = new Point(268, 12);
			this.O.0_OOO0o0Oo_.().Name = "Label2";
			this.O.0_OOO0o0Oo_.().Size = new Size(35, 12);
			this.O.0_OOO0o0Oo_.().TabIndex = 6;
			this.O.0_OOO0o0Oo_.().Text = "名称:";
			this.oo0_0O.OoO.().AutoSize = true;
			this.oo0_0O.OoO.().Location = new Point(12, 60);
			this.oo0_0O.OoO.().Name = "Label3";
			this.oo0_0O.OoO.().Size = new Size(35, 12);
			this.oo0_0O.OoO.().TabIndex = 7;
			this.oo0_0O.OoO.().Text = "代码:";
			this.OO__.O__o_o0_o.().Location = new Point(270, 32);
			this.OO__.O__o_o0_o.().Name = "txtName";
			this.OO__.O__o_o0_o.().Size = new Size(239, 21);
			this.OO__.O__o_o0_o.().TabIndex = 1;
			base.AutoScaleDimensions = new SizeF(6f, 12f);
			base.AutoScaleMode = AutoScaleMode.Font;
			base.ClientSize = new Size(522, 401);
			base.Controls.Add(this.OO__.O__o_o0_o.());
			base.Controls.Add(this.oo0_0O.OoO.());
			base.Controls.Add(this.O.0_OOO0o0Oo_.());
			base.Controls.Add(this.OO__.O__o_o0_o.());
			base.Controls.Add(this.oo.00o0oo.());
			base.Controls.Add(this.Ooo.0Oo0.());
			base.Controls.Add(this.O.0_OOO0o0Oo_.());
			base.Controls.Add(this.OO__.O__o_o0_o.());
			base.FormBorderStyle = FormBorderStyle.FixedDialog;
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = "O0...O..";
			base.ShowIcon = false;
			base.ShowInTaskbar = false;
			base.StartPosition = FormStartPosition.CenterScreen;
			this.Text = "代码管理";
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		// Token: 0x060004D9 RID: 1241 RVA: 0x0001C023 File Offset: 0x0001A223
		[CompilerGenerated]
		internal virtual C1ComboBox <<EMPTY_NAME>>()
		{
			return this.o0o.00O0.;
		}

		// Token: 0x060004DA RID: 1242 RVA: 0x0001C02B File Offset: 0x0001A22B
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1ComboBox A_0)
		{
			this.o0o.00O0. = A_0;
		}

		// Token: 0x060004DB RID: 1243 RVA: 0x0001C034 File Offset: 0x0001A234
		[CompilerGenerated]
		internal virtual C1TextBox <<EMPTY_NAME>>()
		{
			return this.oO0_00o.O.;
		}

		// Token: 0x060004DC RID: 1244 RVA: 0x0001C03C File Offset: 0x0001A23C
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1TextBox A_0)
		{
			this.oO0_00o.O. = A_0;
		}

		// Token: 0x060004DD RID: 1245 RVA: 0x0001C045 File Offset: 0x0001A245
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.o0o.00O0.;
		}

		// Token: 0x060004DE RID: 1246 RVA: 0x0001C050 File Offset: 0x0001A250
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.oo.00o0oo.);
			C1Button c1Button = this.o0o.00O0.;
			if (c1Button != null)
			{
				c1Button.Click -= value;
			}
			this.o0o.00O0. = A_0;
			c1Button = this.o0o.00O0.;
			if (c1Button != null)
			{
				c1Button.Click += value;
			}
		}

		// Token: 0x060004DF RID: 1247 RVA: 0x0001C093 File Offset: 0x0001A293
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.O0O0O0.OOo0_o.;
		}

		// Token: 0x060004E0 RID: 1248 RVA: 0x0001C09C File Offset: 0x0001A29C
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.Ooo.0Oo0.);
			C1Button o0O0O0.OOo0_o. = this.O0O0O0.OOo0_o.;
			if (o0O0O0.OOo0_o. != null)
			{
				o0O0O0.OOo0_o..Click -= value;
			}
			this.O0O0O0.OOo0_o. = A_0;
			o0O0O0.OOo0_o. = this.O0O0O0.OOo0_o.;
			if (o0O0O0.OOo0_o. != null)
			{
				o0O0O0.OOo0_o..Click += value;
			}
		}

		// Token: 0x060004E1 RID: 1249 RVA: 0x0001C0DF File Offset: 0x0001A2DF
		[CompilerGenerated]
		internal virtual Label <<EMPTY_NAME>>()
		{
			return this.o0o.00O0.;
		}

		// Token: 0x060004E2 RID: 1250 RVA: 0x0001C0E7 File Offset: 0x0001A2E7
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(Label A_0)
		{
			this.o0o.00O0. = A_0;
		}

		// Token: 0x060004E3 RID: 1251 RVA: 0x0001C0F0 File Offset: 0x0001A2F0
		[CompilerGenerated]
		internal virtual Label <<EMPTY_NAME>>()
		{
			return this.O0O0O0.OOo0_o.;
		}

		// Token: 0x060004E4 RID: 1252 RVA: 0x0001C0F8 File Offset: 0x0001A2F8
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(Label A_0)
		{
			this.O0O0O0.OOo0_o. = A_0;
		}

		// Token: 0x060004E5 RID: 1253 RVA: 0x0001C101 File Offset: 0x0001A301
		[CompilerGenerated]
		internal virtual Label <<EMPTY_NAME>>()
		{
			return this.OoOoo_._o0.;
		}

		// Token: 0x060004E6 RID: 1254 RVA: 0x0001C109 File Offset: 0x0001A309
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(Label A_0)
		{
			this.OoOoo_._o0. = A_0;
		}

		// Token: 0x060004E7 RID: 1255 RVA: 0x0001C112 File Offset: 0x0001A312
		[CompilerGenerated]
		internal virtual C1TextBox <<EMPTY_NAME>>()
		{
			return this.o_0o_o_0.O.;
		}

		// Token: 0x060004E8 RID: 1256 RVA: 0x0001C11A File Offset: 0x0001A31A
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1TextBox A_0)
		{
			this.o_0o_o_0.O. = A_0;
		}

		// Token: 0x060004E9 RID: 1257 RVA: 0x0001C124 File Offset: 0x0001A324
		public O\u3000\u3002\u3000\u3002\u3000O\u3000(DataRow A_0)
		{
			base.FormClosed += this.oo.00o0oo.;
			this.OO__.O__o_o0_o.();
			Main.O0.oOO00..O_00_ooO_o_.O.(base.Controls, "(default)");
			this.oO0_00o.O. = A_0;
			this.OO__.O__o_o0_o.().Value = A_0["Category"].ToString();
			this.OO__.O__o_o0_o.().Value = A_0["Name"].ToString();
			this.O.0_OOO0o0Oo_.().Value = A_0["Code"].ToString();
			List<string> list = OooOOoOOo.o0oo.0O00_o.(A_0.Table, "", "", "Category");
			try
			{
				foreach (string value in list)
				{
					this.OO__.O__o_o0_o.().Items.Add(value);
				}
			}
			finally
			{
				List<string>.Enumerator enumerator;
				((IDisposable)enumerator).Dispose();
			}
		}

		// Token: 0x060004EA RID: 1258 RVA: 0x0001C224 File Offset: 0x0001A424
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			base.DialogResult = DialogResult.Cancel;
		}

		// Token: 0x060004EB RID: 1259 RVA: 0x0001C230 File Offset: 0x0001A430
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			this.oO0_00o.O.["Category"] = this.OO__.O__o_o0_o.().Text.Trim();
			this.oO0_00o.O.["Name"] = this.OO__.O__o_o0_o.().Text.Trim();
			this.oO0_00o.O.["Code"] = this.O.0_OOO0o0Oo_.().Text;
			if (Operators.CompareString(this.oO0_00o.O.["Code"].ToString(), "", true) == 0 || Operators.CompareString(this.oO0_00o.O.["Name"].ToString(), "", true) == 0 || Operators.CompareString(this.oO0_00o.O.["Code"].ToString(), "", true) == 0)
			{
				MessageBox.Show("请输入分类、名称和代码！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
				return;
			}
			if (this.oO0_00o.O..RowState == DataRowState.Detached)
			{
				this.oO0_00o.O..Table.Rows.Add(this.oO0_00o.O.);
			}
			OooOOoOOo.oO.Oo_OO.(this.oO0_00o.O.);
			base.DialogResult = DialogResult.OK;
		}

		// Token: 0x060004EC RID: 1260 RVA: 0x0001C34D File Offset: 0x0001A54D
		private void <<EMPTY_NAME>>(object A_0, FormClosedEventArgs A_1)
		{
			Main.O0.oOO00..O.O_____00.(base.Controls);
		}

		// Token: 0x04000103 RID: 259
		private IContainer <<EMPTY_NAME>>;

		// Token: 0x04000104 RID: 260
		[CompilerGenerated]
		private C1ComboBox <<EMPTY_NAME>>;

		// Token: 0x04000105 RID: 261
		[CompilerGenerated]
		private C1TextBox <<EMPTY_NAME>>;

		// Token: 0x04000106 RID: 262
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x04000107 RID: 263
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x04000108 RID: 264
		[CompilerGenerated]
		private Label <<EMPTY_NAME>>;

		// Token: 0x04000109 RID: 265
		[CompilerGenerated]
		private Label <<EMPTY_NAME>>;

		// Token: 0x0400010A RID: 266
		[CompilerGenerated]
		private Label <<EMPTY_NAME>>;

		// Token: 0x0400010B RID: 267
		[CompilerGenerated]
		private C1TextBox <<EMPTY_NAME>>;

		// Token: 0x0400010C RID: 268
		private DataRow <<EMPTY_NAME>>;
	}
}
