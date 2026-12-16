using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x0200035E RID: 862
	[DesignerGenerated]
	internal partial class o\u3002\u3002\u3000\u3000\u3000\u3002\u3000_\u3002\u3002 : Form
	{
		// Token: 0x06003595 RID: 13717 RVA: 0x00169B38 File Offset: 0x00167D38
		[DebuggerNonUserCode]
		protected virtual void <<EMPTY_NAME>>(bool A_0)
		{
			try
			{
				if (A_0 && this.O0O.O_O000o0O. != null)
				{
					this.O0O.O_O000o0O..Dispose();
				}
			}
			finally
			{
				base.Dispose(A_0);
			}
		}

		// Token: 0x06003596 RID: 13718 RVA: 0x00169B78 File Offset: 0x00167D78
		[DebuggerStepThrough]
		private void <<EMPTY_NAME>>()
		{
			this.o00o.oOo0__.(new Label());
			base.SuspendLayout();
			this.o00o.oOo0__.().Location = new Point(29, 24);
			this.o00o.oOo0__.().Name = "Label1";
			this.o00o.oOo0__.().Size = new Size(196, 16);
			this.o00o.oOo0__.().TabIndex = 0;
			this.o00o.oOo0__.().Text = "正在打开文件，请稍候...";
			this.o00o.oOo0__.().TextAlign = ContentAlignment.MiddleCenter;
			base.AutoScaleDimensions = new SizeF(6f, 12f);
			base.AutoScaleMode = AutoScaleMode.Font;
			this.BackColor = Color.Azure;
			base.ClientSize = new Size(254, 58);
			base.ControlBox = false;
			base.Controls.Add(this.o00o.oOo0__.());
			base.FormBorderStyle = FormBorderStyle.None;
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = "O....0..";
			base.ShowIcon = false;
			base.ShowInTaskbar = false;
			base.StartPosition = FormStartPosition.CenterScreen;
			base.TopMost = true;
			base.ResumeLayout(false);
		}

		// Token: 0x06003597 RID: 13719 RVA: 0x00169C8E File Offset: 0x00167E8E
		[CompilerGenerated]
		internal virtual Label <<EMPTY_NAME>>()
		{
			return this.O0O.O_O000o0O.;
		}

		// Token: 0x06003598 RID: 13720 RVA: 0x00169C96 File Offset: 0x00167E96
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(Label A_0)
		{
			this.O0O.O_O000o0O. = A_0;
		}

		// Token: 0x06003599 RID: 13721 RVA: 0x00169CA0 File Offset: 0x00167EA0
		public o\u3002\u3002\u3000\u3000\u3000\u3002\u3000_\u3002\u3002()
		{
			base.FormClosed += this.o00o.oOo0__.;
			this.o00o.oOo0__.();
			if (Main.O0.oOO00. != null)
			{
				Main.O0.oOO00..o_._OO.(new object[]
				{
					this
				});
				return;
			}
			this.BackColor = Color.FromArgb(207, 221, 208);
		}

		// Token: 0x0600359A RID: 13722 RVA: 0x00169D01 File Offset: 0x00167F01
		internal string <<EMPTY_NAME>>()
		{
			return this.o00o.oOo0__.().Text;
		}

		// Token: 0x0600359B RID: 13723 RVA: 0x00169D0E File Offset: 0x00167F0E
		internal void <<EMPTY_NAME>>(string A_0)
		{
			this.o00o.oOo0__.().Text = A_0;
		}

		// Token: 0x0600359C RID: 13724 RVA: 0x00169D1C File Offset: 0x00167F1C
		private void <<EMPTY_NAME>>(object A_0, FormClosedEventArgs A_1)
		{
			if (Main.O0.oOO00. != null)
			{
				Main.O0.oOO00..O.O_____00.(new object[]
				{
					this
				});
			}
		}

		// Token: 0x040015FB RID: 5627
		private IContainer <<EMPTY_NAME>>;

		// Token: 0x040015FC RID: 5628
		[CompilerGenerated]
		private Label <<EMPTY_NAME>>;
	}
}
