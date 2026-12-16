using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x020000E2 RID: 226
	[DesignerGenerated]
	internal class OO_O0 : UserControl
	{
		// Token: 0x06000CB0 RID: 3248 RVA: 0x0005C86C File Offset: 0x0005AA6C
		[DebuggerNonUserCode]
		protected override void Dispose(bool disposing)
		{
			try
			{
				if (disposing && this.O0_o.0__o0O_. != null)
				{
					this.O0_o.0__o0O_..Dispose();
				}
			}
			finally
			{
				base.Dispose(disposing);
			}
		}

		// Token: 0x06000CB1 RID: 3249 RVA: 0x0005C8AC File Offset: 0x0005AAAC
		[DebuggerStepThrough]
		private void <<EMPTY_NAME>>()
		{
			this.O0_o.0__o0O_. = new Container();
			base.AutoScaleMode = AutoScaleMode.Font;
		}

		// Token: 0x06000CB2 RID: 3250 RVA: 0x0005C8C0 File Offset: 0x0005AAC0
		protected override void OnPaint(PaintEventArgs e)
		{
			StringFormat stringFormat = new StringFormat();
			stringFormat.Alignment = StringAlignment.Center;
			stringFormat.LineAlignment = StringAlignment.Center;
			e.Graphics.DrawString("WebViewer", this.Font, Brushes.Black, (float)(base.ClientSize.Width / 2), (float)(base.ClientSize.Height / 2), stringFormat);
			base.OnPaint(e);
		}

		// Token: 0x06000CB3 RID: 3251 RVA: 0x0005C926 File Offset: 0x0005AB26
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			base.Invalidate();
		}

		// Token: 0x06000CB4 RID: 3252 RVA: 0x0005C92E File Offset: 0x0005AB2E
		public OO_O0()
		{
			base.Resize += this.O0_o.0__o0O_.;
			this.O0_o.0__o0O_.();
			this.BackColor = Color.White;
		}

		// Token: 0x040004DF RID: 1247
		private IContainer <<EMPTY_NAME>>;
	}
}
