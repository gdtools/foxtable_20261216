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
	// Token: 0x020004B4 RID: 1204
	[DesignerGenerated]
	internal partial class o\u3002\u3002\u3002\u3000\u3000\u3000\u3002\u3002 : Form
	{
		// Token: 0x06004DC3 RID: 19907 RVA: 0x00202B70 File Offset: 0x00200D70
		[DebuggerNonUserCode]
		protected virtual void <<EMPTY_NAME>>(bool A_0)
		{
			try
			{
				if (A_0 && this.O.0OOo0_. != null)
				{
					this.O.0OOo0_..Dispose();
				}
			}
			finally
			{
				base.Dispose(A_0);
			}
		}

		// Token: 0x06004DC4 RID: 19908 RVA: 0x00202BB0 File Offset: 0x00200DB0
		[DebuggerStepThrough]
		private void <<EMPTY_NAME>>()
		{
			this.o._ooo.(new Label());
			this.O.0OOo0_.(new C1CheckBox());
			this.O.0OOo0_.(new Label());
			this.O.0OOo0_.(new C1Button());
			base.SuspendLayout();
			this.OO.OOo0.().AutoSize = true;
			this.OO.OOo0.().Location = new Point(24, 24);
			this.OO.OOo0.().Name = "Label1";
			this.OO.OOo0.().Size = new Size(257, 12);
			this.OO.OOo0.().TabIndex = 0;
			this.OO.OOo0.().Text = "其他人正在编辑NameValue,请等对方结束编辑。";
			this.OO.OOo0.().TextAlign = ContentAlignment.TopCenter;
			this.OO.OOo0.().AutoSize = true;
			this.OO.OOo0.().Location = new Point(67, 94);
			this.OO.OOo0.().Name = "CheckBox1";
			this.OO.OOo0.().Size = new Size(216, 16);
			this.OO.OOo0.().TabIndex = 1;
			this.OO.OOo0.().Text = "强行编辑NameValue(仅开发者可选!)";
			this.OO.OOo0.().UseVisualStyleBackColor = true;
			this.O.OO_.().AutoSize = true;
			this.O.OO_.().Location = new Point(38, 58);
			this.O.OO_.().Name = "Label2";
			this.O.OO_.().Size = new Size(191, 12);
			this.O.OO_.().TabIndex = 4;
			this.O.OO_.().Text = "若要解决异常导致的死锁，可选择:";
			this.OO.OOo0.().Location = new Point(129, 143);
			this.OO.OOo0.().Name = "Button1";
			this.OO.OOo0.().Size = new Size(75, 23);
			this.OO.OOo0.().TabIndex = 5;
			this.OO.OOo0.().Text = "确定";
			this.OO.OOo0.().UseVisualStyleBackColor = true;
			base.AutoScaleDimensions = new SizeF(6f, 12f);
			base.AutoScaleMode = AutoScaleMode.Font;
			base.ClientSize = new Size(333, 187);
			base.Controls.Add(this.OO.OOo0.());
			base.Controls.Add(this.O.OO_.());
			base.Controls.Add(this.OO.OOo0.());
			base.Controls.Add(this.OO.OOo0.());
			base.FormBorderStyle = FormBorderStyle.FixedDialog;
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = "o0O.....";
			base.ShowIcon = false;
			base.ShowInTaskbar = false;
			base.StartPosition = FormStartPosition.CenterScreen;
			this.Text = "提示";
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		// Token: 0x06004DC5 RID: 19909 RVA: 0x00202E58 File Offset: 0x00201058
		[CompilerGenerated]
		internal virtual Label <<EMPTY_NAME>>()
		{
			return this.O.0OOo0_.;
		}

		// Token: 0x06004DC6 RID: 19910 RVA: 0x00202E60 File Offset: 0x00201060
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(Label A_0)
		{
			this.O.0OOo0_. = A_0;
		}

		// Token: 0x06004DC7 RID: 19911 RVA: 0x00202E69 File Offset: 0x00201069
		[CompilerGenerated]
		internal virtual C1CheckBox <<EMPTY_NAME>>()
		{
			return this.O.0OOo0_.;
		}

		// Token: 0x06004DC8 RID: 19912 RVA: 0x00202E71 File Offset: 0x00201071
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1CheckBox A_0)
		{
			this.O.0OOo0_. = A_0;
		}

		// Token: 0x06004DC9 RID: 19913 RVA: 0x00202E7A File Offset: 0x0020107A
		[CompilerGenerated]
		internal virtual Label <<EMPTY_NAME>>()
		{
			return this.o._ooo.;
		}

		// Token: 0x06004DCA RID: 19914 RVA: 0x00202E82 File Offset: 0x00201082
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(Label A_0)
		{
			this.o._ooo. = A_0;
		}

		// Token: 0x06004DCB RID: 19915 RVA: 0x00202E8B File Offset: 0x0020108B
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.O.0OOo0_.;
		}

		// Token: 0x06004DCC RID: 19916 RVA: 0x00202E94 File Offset: 0x00201094
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.O.OO_.);
			C1Button o.0OOo0_. = this.O.0OOo0_.;
			if (o.0OOo0_. != null)
			{
				o.0OOo0_..Click -= value;
			}
			this.O.0OOo0_. = A_0;
			o.0OOo0_. = this.O.0OOo0_.;
			if (o.0OOo0_. != null)
			{
				o.0OOo0_..Click += value;
			}
		}

		// Token: 0x06004DCD RID: 19917 RVA: 0x00202ED7 File Offset: 0x002010D7
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			if (this.OO.OOo0.().Checked)
			{
				base.DialogResult = DialogResult.OK;
				return;
			}
			base.DialogResult = DialogResult.Cancel;
		}

		// Token: 0x06004DCE RID: 19918 RVA: 0x00202EF5 File Offset: 0x002010F5
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			if (OO_00oOO.User.Type != UserTypeEnum.Developer)
			{
				this.OO.OOo0.().Enabled = false;
			}
		}

		// Token: 0x06004DCF RID: 19919 RVA: 0x00202F10 File Offset: 0x00201110
		internal o\u3002\u3002\u3002\u3000\u3000\u3000\u3002\u3002(string A_0)
		{
			base.Load += this.OO.OOo0.;
			base.FormClosed += this.OO.OOo0.;
			this.OO.OOo0.();
			Main.O0.oOO00..O_00_ooO_o_.O.(base.Controls, "(default)");
			this.OO.OOo0.().Text = this.OO.OOo0.().Text.Replace("NameValue", A_0);
			this.OO.OOo0.().Text = this.OO.OOo0.().Text.Replace("NameValue", A_0);
		}

		// Token: 0x06004DD0 RID: 19920 RVA: 0x00202FA4 File Offset: 0x002011A4
		private void <<EMPTY_NAME>>(object A_0, FormClosedEventArgs A_1)
		{
			Main.O0.oOO00..O.O_____00.(base.Controls);
		}

		// Token: 0x0400202E RID: 8238
		private IContainer <<EMPTY_NAME>>;

		// Token: 0x0400202F RID: 8239
		[CompilerGenerated]
		private Label <<EMPTY_NAME>>;

		// Token: 0x04002030 RID: 8240
		[CompilerGenerated]
		private C1CheckBox <<EMPTY_NAME>>;

		// Token: 0x04002031 RID: 8241
		[CompilerGenerated]
		private Label <<EMPTY_NAME>>;

		// Token: 0x04002032 RID: 8242
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;
	}
}
