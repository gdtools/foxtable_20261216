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
	// Token: 0x02000455 RID: 1109
	[DesignerGenerated]
	internal partial class O\u3002\u3002\u3002\u3002\u3000\u3002\u3000_\u3002\u3002 : Form
	{
		// Token: 0x060049EB RID: 18923 RVA: 0x001F28F4 File Offset: 0x001F0AF4
		[DebuggerNonUserCode]
		protected virtual void <<EMPTY_NAME>>(bool A_0)
		{
			try
			{
				if (A_0 && this.o00o.oOo0__. != null)
				{
					this.o00o.oOo0__..Dispose();
				}
			}
			finally
			{
				base.Dispose(A_0);
			}
		}

		// Token: 0x060049EC RID: 18924 RVA: 0x001F2934 File Offset: 0x001F0B34
		[DebuggerStepThrough]
		private void <<EMPTY_NAME>>()
		{
			this.OOoOoO_O._.(new C1Button());
			this.OOoOoO_O._.(new Label());
			base.SuspendLayout();
			this.OOoOoO_O._.().DialogResult = DialogResult.Cancel;
			this.OOoOoO_O._.().Location = new Point(102, 65);
			this.OOoOoO_O._.().Name = "Button1";
			this.OOoOoO_O._.().Size = new Size(75, 23);
			this.OOoOoO_O._.().TabIndex = 0;
			this.OOoOoO_O._.().Text = "取消";
			this.OOoOoO_O._.().UseVisualStyleBackColor = true;
			this.OOoOoO_O._.().Location = new Point(12, 28);
			this.OOoOoO_O._.().Name = "Label1";
			this.OOoOoO_O._.().Size = new Size(264, 21);
			this.OOoOoO_O._.().TabIndex = 1;
			this.OOoOoO_O._.().Text = "打印准备中...";
			this.OOoOoO_O._.().TextAlign = ContentAlignment.MiddleCenter;
			base.AcceptButton = this.OOoOoO_O._.();
			base.AutoScaleDimensions = new SizeF(6f, 12f);
			base.AutoScaleMode = AutoScaleMode.Font;
			base.CancelButton = this.OOoOoO_O._.();
			base.ClientSize = new Size(288, 109);
			base.ControlBox = false;
			base.Controls.Add(this.OOoOoO_O._.());
			base.Controls.Add(this.OOoOoO_O._.());
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = "O.0....O";
			base.ShowIcon = false;
			base.ShowInTaskbar = false;
			base.StartPosition = FormStartPosition.CenterScreen;
			this.Text = "打印进程";
			base.TopMost = true;
			base.ResumeLayout(false);
		}

		// Token: 0x060049ED RID: 18925 RVA: 0x001F2AE3 File Offset: 0x001F0CE3
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.o00o.oOo0__.;
		}

		// Token: 0x060049EE RID: 18926 RVA: 0x001F2AEC File Offset: 0x001F0CEC
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.o0o._oooO.);
			C1Button c1Button = this.o00o.oOo0__.;
			if (c1Button != null)
			{
				c1Button.Click -= value;
			}
			this.o00o.oOo0__. = A_0;
			c1Button = this.o00o.oOo0__.;
			if (c1Button != null)
			{
				c1Button.Click += value;
			}
		}

		// Token: 0x060049EF RID: 18927 RVA: 0x001F2B2F File Offset: 0x001F0D2F
		[CompilerGenerated]
		internal virtual Label <<EMPTY_NAME>>()
		{
			return this.o00o.oOo0__.;
		}

		// Token: 0x060049F0 RID: 18928 RVA: 0x001F2B37 File Offset: 0x001F0D37
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(Label A_0)
		{
			this.o00o.oOo0__. = A_0;
		}

		// Token: 0x060049F1 RID: 18929 RVA: 0x001F2B40 File Offset: 0x001F0D40
		public O\u3002\u3002\u3002\u3002\u3000\u3002\u3000_\u3002\u3002()
		{
			base.FormClosed += this.OOoOoO_O._.;
			this.OOoOoO_O._.();
			Main.O0.oOO00..O_00_ooO_o_.O.(base.Controls, "(default)");
		}

		// Token: 0x060049F2 RID: 18930 RVA: 0x001F2B75 File Offset: 0x001F0D75
		public bool <<EMPTY_NAME>>()
		{
			return this.o00o.oOo0__.;
		}

		// Token: 0x060049F3 RID: 18931 RVA: 0x001F2B7D File Offset: 0x001F0D7D
		public void <<EMPTY_NAME>>(bool A_0)
		{
			this.o00o.oOo0__. = A_0;
		}

		// Token: 0x060049F4 RID: 18932 RVA: 0x001F2B86 File Offset: 0x001F0D86
		internal void <<EMPTY_NAME>>(string A_0)
		{
			this.OOoOoO_O._.().Text = A_0;
		}

		// Token: 0x060049F5 RID: 18933 RVA: 0x001F2B94 File Offset: 0x001F0D94
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			this.OOoOoO_O._.().Enabled = false;
			this.o_o0o._o000.(true);
		}

		// Token: 0x060049F6 RID: 18934 RVA: 0x001F2BA9 File Offset: 0x001F0DA9
		private void <<EMPTY_NAME>>(object A_0, FormClosedEventArgs A_1)
		{
			Main.O0.oOO00..O.O_____00.(base.Controls);
		}

		// Token: 0x04001E4E RID: 7758
		private IContainer <<EMPTY_NAME>>;

		// Token: 0x04001E4F RID: 7759
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x04001E50 RID: 7760
		[CompilerGenerated]
		private Label <<EMPTY_NAME>>;

		// Token: 0x04001E51 RID: 7761
		private bool <<EMPTY_NAME>>;
	}
}
