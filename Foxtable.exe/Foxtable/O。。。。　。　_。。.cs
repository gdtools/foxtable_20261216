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
	// Token: 0x02000467 RID: 1127
	[DesignerGenerated]
	internal partial class O\u3002\u3002\u3002\u3002\u3000\u3002\u3000_\u3002\u3002 : Form
	{
		// Token: 0x06004CA4 RID: 19620 RVA: 0x002298BC File Offset: 0x00227ABC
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

		// Token: 0x06004CA5 RID: 19621 RVA: 0x002298FC File Offset: 0x00227AFC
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

		// Token: 0x06004CA6 RID: 19622 RVA: 0x00229AAB File Offset: 0x00227CAB
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.o00o.oOo0__.;
		}

		// Token: 0x06004CA7 RID: 19623 RVA: 0x00229AB4 File Offset: 0x00227CB4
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

		// Token: 0x06004CA8 RID: 19624 RVA: 0x00229AF7 File Offset: 0x00227CF7
		[CompilerGenerated]
		internal virtual Label <<EMPTY_NAME>>()
		{
			return this.o00o.oOo0__.;
		}

		// Token: 0x06004CA9 RID: 19625 RVA: 0x00229AFF File Offset: 0x00227CFF
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(Label A_0)
		{
			this.o00o.oOo0__. = A_0;
		}

		// Token: 0x06004CAA RID: 19626 RVA: 0x00229B08 File Offset: 0x00227D08
		public O\u3002\u3002\u3002\u3002\u3000\u3002\u3000_\u3002\u3002()
		{
			base.FormClosed += this.OOoOoO_O._.;
			this.OOoOoO_O._.();
			Main.O0.oOO00..O_00_ooO_o_.O.(base.Controls, "(default)");
		}

		// Token: 0x06004CAB RID: 19627 RVA: 0x00229B3D File Offset: 0x00227D3D
		public bool <<EMPTY_NAME>>()
		{
			return this.o00o.oOo0__.;
		}

		// Token: 0x06004CAC RID: 19628 RVA: 0x00229B45 File Offset: 0x00227D45
		public void <<EMPTY_NAME>>(bool A_0)
		{
			this.o00o.oOo0__. = A_0;
		}

		// Token: 0x06004CAD RID: 19629 RVA: 0x00229B4E File Offset: 0x00227D4E
		internal void <<EMPTY_NAME>>(string A_0)
		{
			this.OOoOoO_O._.().Text = A_0;
		}

		// Token: 0x06004CAE RID: 19630 RVA: 0x00229B5C File Offset: 0x00227D5C
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			this.OOoOoO_O._.().Enabled = false;
			this.o_o0o._o000.(true);
		}

		// Token: 0x06004CAF RID: 19631 RVA: 0x00229B71 File Offset: 0x00227D71
		private void <<EMPTY_NAME>>(object A_0, FormClosedEventArgs A_1)
		{
			Main.O0.oOO00..O.O_____00.(base.Controls);
		}

		// Token: 0x04001F3E RID: 7998
		private IContainer <<EMPTY_NAME>>;

		// Token: 0x04001F3F RID: 7999
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x04001F40 RID: 8000
		[CompilerGenerated]
		private Label <<EMPTY_NAME>>;

		// Token: 0x04001F41 RID: 8001
		private bool <<EMPTY_NAME>>;
	}
}
