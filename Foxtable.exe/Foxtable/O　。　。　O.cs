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
	// Token: 0x02000094 RID: 148
	[DesignerGenerated]
	internal partial class O\u3000\u3002\u3000\u3002\u3000O\u3000 : Form
	{
		// Token: 0x060005AE RID: 1454 RVA: 0x0002E67C File Offset: 0x0002C87C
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

		// Token: 0x060005AF RID: 1455 RVA: 0x0002E6BC File Offset: 0x0002C8BC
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

		// Token: 0x060005B0 RID: 1456 RVA: 0x0002EB0F File Offset: 0x0002CD0F
		[CompilerGenerated]
		internal virtual C1ComboBox <<EMPTY_NAME>>()
		{
			return this.o0o.00O0.;
		}

		// Token: 0x060005B1 RID: 1457 RVA: 0x0002EB17 File Offset: 0x0002CD17
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1ComboBox A_0)
		{
			this.o0o.00O0. = A_0;
		}

		// Token: 0x060005B2 RID: 1458 RVA: 0x0002EB20 File Offset: 0x0002CD20
		[CompilerGenerated]
		internal virtual C1TextBox <<EMPTY_NAME>>()
		{
			return this.oO0_00o.O.;
		}

		// Token: 0x060005B3 RID: 1459 RVA: 0x0002EB28 File Offset: 0x0002CD28
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1TextBox A_0)
		{
			this.oO0_00o.O. = A_0;
		}

		// Token: 0x060005B4 RID: 1460 RVA: 0x0002EB31 File Offset: 0x0002CD31
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.o0o.00O0.;
		}

		// Token: 0x060005B5 RID: 1461 RVA: 0x0002EB3C File Offset: 0x0002CD3C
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

		// Token: 0x060005B6 RID: 1462 RVA: 0x0002EB7F File Offset: 0x0002CD7F
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.O0O0O0.OOo0_o.;
		}

		// Token: 0x060005B7 RID: 1463 RVA: 0x0002EB88 File Offset: 0x0002CD88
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

		// Token: 0x060005B8 RID: 1464 RVA: 0x0002EBCB File Offset: 0x0002CDCB
		[CompilerGenerated]
		internal virtual Label <<EMPTY_NAME>>()
		{
			return this.o0o.00O0.;
		}

		// Token: 0x060005B9 RID: 1465 RVA: 0x0002EBD3 File Offset: 0x0002CDD3
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(Label A_0)
		{
			this.o0o.00O0. = A_0;
		}

		// Token: 0x060005BA RID: 1466 RVA: 0x0002EBDC File Offset: 0x0002CDDC
		[CompilerGenerated]
		internal virtual Label <<EMPTY_NAME>>()
		{
			return this.O0O0O0.OOo0_o.;
		}

		// Token: 0x060005BB RID: 1467 RVA: 0x0002EBE4 File Offset: 0x0002CDE4
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(Label A_0)
		{
			this.O0O0O0.OOo0_o. = A_0;
		}

		// Token: 0x060005BC RID: 1468 RVA: 0x0002EBED File Offset: 0x0002CDED
		[CompilerGenerated]
		internal virtual Label <<EMPTY_NAME>>()
		{
			return this.OoOoo_._o0.;
		}

		// Token: 0x060005BD RID: 1469 RVA: 0x0002EBF5 File Offset: 0x0002CDF5
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(Label A_0)
		{
			this.OoOoo_._o0. = A_0;
		}

		// Token: 0x060005BE RID: 1470 RVA: 0x0002EBFE File Offset: 0x0002CDFE
		[CompilerGenerated]
		internal virtual C1TextBox <<EMPTY_NAME>>()
		{
			return this.o_0o_o_0.O.;
		}

		// Token: 0x060005BF RID: 1471 RVA: 0x0002EC06 File Offset: 0x0002CE06
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1TextBox A_0)
		{
			this.o_0o_o_0.O. = A_0;
		}

		// Token: 0x060005C0 RID: 1472 RVA: 0x0002EC10 File Offset: 0x0002CE10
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

		// Token: 0x060005C1 RID: 1473 RVA: 0x0002ED10 File Offset: 0x0002CF10
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			base.DialogResult = DialogResult.Cancel;
		}

		// Token: 0x060005C2 RID: 1474 RVA: 0x0002ED1C File Offset: 0x0002CF1C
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

		// Token: 0x060005C3 RID: 1475 RVA: 0x0002EE39 File Offset: 0x0002D039
		private void <<EMPTY_NAME>>(object A_0, FormClosedEventArgs A_1)
		{
			Main.O0.oOO00..O.O_____00.(base.Controls);
		}

		// Token: 0x0400016E RID: 366
		private IContainer <<EMPTY_NAME>>;

		// Token: 0x0400016F RID: 367
		[CompilerGenerated]
		private C1ComboBox <<EMPTY_NAME>>;

		// Token: 0x04000170 RID: 368
		[CompilerGenerated]
		private C1TextBox <<EMPTY_NAME>>;

		// Token: 0x04000171 RID: 369
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x04000172 RID: 370
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x04000173 RID: 371
		[CompilerGenerated]
		private Label <<EMPTY_NAME>>;

		// Token: 0x04000174 RID: 372
		[CompilerGenerated]
		private Label <<EMPTY_NAME>>;

		// Token: 0x04000175 RID: 373
		[CompilerGenerated]
		private Label <<EMPTY_NAME>>;

		// Token: 0x04000176 RID: 374
		[CompilerGenerated]
		private C1TextBox <<EMPTY_NAME>>;

		// Token: 0x04000177 RID: 375
		private DataRow <<EMPTY_NAME>>;
	}
}
