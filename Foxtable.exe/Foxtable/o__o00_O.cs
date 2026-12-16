using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x02000144 RID: 324
	[DesignerGenerated]
	public class o__o00_O : UserControl
	{
		// Token: 0x06001026 RID: 4134 RVA: 0x0007CFE4 File Offset: 0x0007B1E4
		[DebuggerNonUserCode]
		protected override void Dispose(bool disposing)
		{
			try
			{
				if (disposing && this.O__O.OO__0O0O_. != null)
				{
					this.O__O.OO__0O0O_..Dispose();
				}
			}
			finally
			{
				base.Dispose(disposing);
			}
		}

		// Token: 0x06001027 RID: 4135 RVA: 0x0007D024 File Offset: 0x0007B224
		[DebuggerStepThrough]
		private void <<EMPTY_NAME>>()
		{
			this.O__O.OO__0O0O_. = new Container();
			base.AutoScaleMode = AutoScaleMode.Font;
		}

		// Token: 0x06001028 RID: 4136 RVA: 0x0007D038 File Offset: 0x0007B238
		protected override void OnPaint(PaintEventArgs e)
		{
			StringFormat stringFormat = new StringFormat();
			stringFormat.Alignment = StringAlignment.Center;
			stringFormat.LineAlignment = StringAlignment.Center;
			e.Graphics.DrawString("PDFViewer", this.Font, Brushes.Black, (float)(base.ClientSize.Width / 2), (float)(base.ClientSize.Height / 2), stringFormat);
			base.OnPaint(e);
		}

		// Token: 0x06001029 RID: 4137 RVA: 0x0007D09E File Offset: 0x0007B29E
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			base.Invalidate();
		}

		// Token: 0x0600102A RID: 4138 RVA: 0x0007D0A6 File Offset: 0x0007B2A6
		public o__o00_O()
		{
			base.Resize += this.O__O.OO__0O0O_.;
			this.O__O.OO__0O0O_.();
			this.BackColor = Color.White;
		}

		// Token: 0x04000647 RID: 1607
		private IContainer <<EMPTY_NAME>>;
	}
}
