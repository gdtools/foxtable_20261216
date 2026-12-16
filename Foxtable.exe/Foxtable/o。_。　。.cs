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
	// Token: 0x020000E9 RID: 233
	[EditorBrowsable(EditorBrowsableState.Never)]
	[DesignerGenerated]
	public partial class o\u3002_\u3002\u3000\u3002\u3000\u3000 : Form
	{
		// Token: 0x06000D60 RID: 3424 RVA: 0x0006EC3A File Offset: 0x0006CE3A
		public o\u3002_\u3002\u3000\u3002\u3000\u3000()
		{
			this.o__o_o.O.();
		}

		// Token: 0x06000D61 RID: 3425 RVA: 0x0006EC48 File Offset: 0x0006CE48
		[DebuggerNonUserCode]
		protected virtual void <<EMPTY_NAME>>(bool A_0)
		{
			try
			{
				if (A_0 && this.o__o_o.O. != null)
				{
					this.o__o_o.O..Dispose();
				}
			}
			finally
			{
				base.Dispose(A_0);
			}
		}

		// Token: 0x06000D62 RID: 3426 RVA: 0x0006EC88 File Offset: 0x0006CE88
		[DebuggerStepThrough]
		private void <<EMPTY_NAME>>()
		{
			this.o__o_o.O.(new Label());
			this.o__o_o.O.(new C1Button());
			this.o0_000o._Oo.(new C1Button());
			base.SuspendLayout();
			this.o__o_o.O.().AutoSize = true;
			this.o__o_o.O.().Location = new Point(12, 23);
			this.o__o_o.O.().Name = "Label1";
			this.o__o_o.O.().Size = new Size(65, 12);
			this.o__o_o.O.().TabIndex = 0;
			this.o__o_o.O.().Text = "请输入值：";
			this.O_0.O0Oo0Ooo.().DialogResult = DialogResult.OK;
			this.O_0.O0Oo0Ooo.().Location = new Point(336, 13);
			this.O_0.O0Oo0Ooo.().Name = "Button1";
			this.O_0.O0Oo0Ooo.().Size = new Size(75, 23);
			this.O_0.O0Oo0Ooo.().TabIndex = 2;
			this.O_0.O0Oo0Ooo.().Text = "确定";
			this.O_0.O0Oo0Ooo.().UseVisualStyleBackColor = true;
			this.o__o_o.O.().DialogResult = DialogResult.Abort;
			this.o__o_o.O.().Location = new Point(336, 42);
			this.o__o_o.O.().Name = "Button2";
			this.o__o_o.O.().Size = new Size(75, 23);
			this.o__o_o.O.().TabIndex = 3;
			this.o__o_o.O.().Text = "取消";
			this.o__o_o.O.().UseVisualStyleBackColor = true;
			base.AcceptButton = this.O_0.O0Oo0Ooo.();
			base.AutoScaleDimensions = new SizeF(6f, 12f);
			base.AutoScaleMode = AutoScaleMode.Font;
			base.CancelButton = this.o__o_o.O.();
			base.ClientSize = new Size(424, 110);
			base.Controls.Add(this.o__o_o.O.());
			base.Controls.Add(this.O_0.O0Oo0Ooo.());
			base.Controls.Add(this.o__o_o.O.());
			base.FormBorderStyle = FormBorderStyle.FixedDialog;
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = "o.oo.O.O.";
			base.ShowIcon = false;
			base.ShowInTaskbar = false;
			base.StartPosition = FormStartPosition.CenterScreen;
			this.Text = "输入";
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		// Token: 0x06000D63 RID: 3427 RVA: 0x0006EEC0 File Offset: 0x0006D0C0
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.o__o_o.O.;
		}

		// Token: 0x06000D64 RID: 3428 RVA: 0x0006EEC8 File Offset: 0x0006D0C8
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			this.o__o_o.O. = A_0;
		}

		// Token: 0x06000D65 RID: 3429 RVA: 0x0006EED1 File Offset: 0x0006D0D1
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.o0_000o._Oo.;
		}

		// Token: 0x06000D66 RID: 3430 RVA: 0x0006EED9 File Offset: 0x0006D0D9
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			this.o0_000o._Oo. = A_0;
		}

		// Token: 0x06000D67 RID: 3431 RVA: 0x0006EEE2 File Offset: 0x0006D0E2
		[CompilerGenerated]
		public virtual Label <<EMPTY_NAME>>()
		{
			return this.o__o_o.O.;
		}

		// Token: 0x06000D68 RID: 3432 RVA: 0x0006EEEA File Offset: 0x0006D0EA
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		public virtual void <<EMPTY_NAME>>(Label A_0)
		{
			this.o__o_o.O. = A_0;
		}

		// Token: 0x04000531 RID: 1329
		private IContainer <<EMPTY_NAME>>;

		// Token: 0x04000532 RID: 1330
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x04000533 RID: 1331
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x04000534 RID: 1332
		[CompilerGenerated]
		private Label <<EMPTY_NAME>>;
	}
}
