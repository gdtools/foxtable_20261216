using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x02000137 RID: 311
	[DesignerGenerated]
	public class o__o00_O : UserControl
	{
		// Token: 0x06000F20 RID: 3872 RVA: 0x00067BB0 File Offset: 0x00065DB0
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

		// Token: 0x06000F21 RID: 3873 RVA: 0x00067BF0 File Offset: 0x00065DF0
		[DebuggerStepThrough]
		private void <<EMPTY_NAME>>()
		{
			this.O__O.OO__0O0O_. = new Container();
			base.AutoScaleMode = AutoScaleMode.Font;
		}

		// Token: 0x06000F22 RID: 3874 RVA: 0x00067C04 File Offset: 0x00065E04
		protected override void OnPaint(PaintEventArgs e)
		{
			StringFormat stringFormat = new StringFormat();
			stringFormat.Alignment = StringAlignment.Center;
			stringFormat.LineAlignment = StringAlignment.Center;
			e.Graphics.DrawString("PDFViewer", this.Font, Brushes.Black, (float)(base.ClientSize.Width / 2), (float)(base.ClientSize.Height / 2), stringFormat);
			base.OnPaint(e);
		}

		// Token: 0x06000F23 RID: 3875 RVA: 0x00067C6A File Offset: 0x00065E6A
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			base.Invalidate();
		}

		// Token: 0x06000F24 RID: 3876 RVA: 0x00067C72 File Offset: 0x00065E72
		public o__o00_O()
		{
			base.Resize += this.O__O.OO__0O0O_.;
			this.O__O.OO__0O0O_.();
			this.BackColor = Color.White;
		}

		// Token: 0x040005D3 RID: 1491
		private IContainer <<EMPTY_NAME>>;
	}
}
