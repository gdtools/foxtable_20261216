using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x0200036E RID: 878
	[DesignerGenerated]
	internal partial class o\u3002\u3002\u3000\u3000\u3000\u3002\u3000_\u3002\u3002 : Form
	{
		// Token: 0x060037E7 RID: 14311 RVA: 0x0018CEB0 File Offset: 0x0018B0B0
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

		// Token: 0x060037E8 RID: 14312 RVA: 0x0018CEF0 File Offset: 0x0018B0F0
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

		// Token: 0x060037E9 RID: 14313 RVA: 0x0018D006 File Offset: 0x0018B206
		[CompilerGenerated]
		internal virtual Label <<EMPTY_NAME>>()
		{
			return this.O0O.O_O000o0O.;
		}

		// Token: 0x060037EA RID: 14314 RVA: 0x0018D00E File Offset: 0x0018B20E
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(Label A_0)
		{
			this.O0O.O_O000o0O. = A_0;
		}

		// Token: 0x060037EB RID: 14315 RVA: 0x0018D018 File Offset: 0x0018B218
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

		// Token: 0x060037EC RID: 14316 RVA: 0x0018D079 File Offset: 0x0018B279
		internal string <<EMPTY_NAME>>()
		{
			return this.o00o.oOo0__.().Text;
		}

		// Token: 0x060037ED RID: 14317 RVA: 0x0018D086 File Offset: 0x0018B286
		internal void <<EMPTY_NAME>>(string A_0)
		{
			this.o00o.oOo0__.().Text = A_0;
		}

		// Token: 0x060037EE RID: 14318 RVA: 0x0018D094 File Offset: 0x0018B294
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

		// Token: 0x040016D4 RID: 5844
		private IContainer <<EMPTY_NAME>>;

		// Token: 0x040016D5 RID: 5845
		[CompilerGenerated]
		private Label <<EMPTY_NAME>>;
	}
}
