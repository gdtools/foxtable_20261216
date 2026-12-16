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
	// Token: 0x020004C6 RID: 1222
	[DesignerGenerated]
	internal partial class o\u3002\u3002\u3002\u3000\u3000\u3000\u3002\u3002 : Form
	{
		// Token: 0x0600507C RID: 20604 RVA: 0x00239B48 File Offset: 0x00237D48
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

		// Token: 0x0600507D RID: 20605 RVA: 0x00239B88 File Offset: 0x00237D88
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

		// Token: 0x0600507E RID: 20606 RVA: 0x00239E30 File Offset: 0x00238030
		[CompilerGenerated]
		internal virtual Label <<EMPTY_NAME>>()
		{
			return this.O.0OOo0_.;
		}

		// Token: 0x0600507F RID: 20607 RVA: 0x00239E38 File Offset: 0x00238038
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(Label A_0)
		{
			this.O.0OOo0_. = A_0;
		}

		// Token: 0x06005080 RID: 20608 RVA: 0x00239E41 File Offset: 0x00238041
		[CompilerGenerated]
		internal virtual C1CheckBox <<EMPTY_NAME>>()
		{
			return this.O.0OOo0_.;
		}

		// Token: 0x06005081 RID: 20609 RVA: 0x00239E49 File Offset: 0x00238049
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1CheckBox A_0)
		{
			this.O.0OOo0_. = A_0;
		}

		// Token: 0x06005082 RID: 20610 RVA: 0x00239E52 File Offset: 0x00238052
		[CompilerGenerated]
		internal virtual Label <<EMPTY_NAME>>()
		{
			return this.o._ooo.;
		}

		// Token: 0x06005083 RID: 20611 RVA: 0x00239E5A File Offset: 0x0023805A
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(Label A_0)
		{
			this.o._ooo. = A_0;
		}

		// Token: 0x06005084 RID: 20612 RVA: 0x00239E63 File Offset: 0x00238063
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.O.0OOo0_.;
		}

		// Token: 0x06005085 RID: 20613 RVA: 0x00239E6C File Offset: 0x0023806C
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

		// Token: 0x06005086 RID: 20614 RVA: 0x00239EAF File Offset: 0x002380AF
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			if (this.OO.OOo0.().Checked)
			{
				base.DialogResult = DialogResult.OK;
				return;
			}
			base.DialogResult = DialogResult.Cancel;
		}

		// Token: 0x06005087 RID: 20615 RVA: 0x00239ECD File Offset: 0x002380CD
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			if (OO_00oOO.User.Type != UserTypeEnum.Developer)
			{
				this.OO.OOo0.().Enabled = false;
			}
		}

		// Token: 0x06005088 RID: 20616 RVA: 0x00239EE8 File Offset: 0x002380E8
		internal o\u3002\u3002\u3002\u3000\u3000\u3000\u3002\u3002(string A_0)
		{
			base.Load += this.OO.OOo0.;
			base.FormClosed += this.OO.OOo0.;
			this.OO.OOo0.();
			Main.O0.oOO00..O_00_ooO_o_.O.(base.Controls, "(default)");
			this.OO.OOo0.().Text = this.OO.OOo0.().Text.Replace("NameValue", A_0);
			this.OO.OOo0.().Text = this.OO.OOo0.().Text.Replace("NameValue", A_0);
		}

		// Token: 0x06005089 RID: 20617 RVA: 0x00239F7C File Offset: 0x0023817C
		private void <<EMPTY_NAME>>(object A_0, FormClosedEventArgs A_1)
		{
			Main.O0.oOO00..O.O_____00.(base.Controls);
		}

		// Token: 0x0400211E RID: 8478
		private IContainer <<EMPTY_NAME>>;

		// Token: 0x0400211F RID: 8479
		[CompilerGenerated]
		private Label <<EMPTY_NAME>>;

		// Token: 0x04002120 RID: 8480
		[CompilerGenerated]
		private C1CheckBox <<EMPTY_NAME>>;

		// Token: 0x04002121 RID: 8481
		[CompilerGenerated]
		private Label <<EMPTY_NAME>>;

		// Token: 0x04002122 RID: 8482
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;
	}
}
