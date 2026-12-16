using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x020003A3 RID: 931
	[DesignerGenerated]
	internal class O0oo_0Oo_o0 : UserControl
	{
		// Token: 0x06003D0D RID: 15629 RVA: 0x001BCD8A File Offset: 0x001BAF8A
		public O0oo_0Oo_o0()
		{
			base.Resize += this.oo0o0.OoO.;
			this.o_0.__oOoo_o_O.();
		}

		// Token: 0x06003D0E RID: 15630 RVA: 0x001BCDAC File Offset: 0x001BAFAC
		[DebuggerNonUserCode]
		protected override void Dispose(bool disposing)
		{
			try
			{
				if (disposing && this.o_0.__oOoo_o_O. != null)
				{
					this.o_0.__oOoo_o_O..Dispose();
				}
			}
			finally
			{
				base.Dispose(disposing);
			}
		}

		// Token: 0x06003D0F RID: 15631 RVA: 0x001BCDEC File Offset: 0x001BAFEC
		[DebuggerStepThrough]
		private void <<EMPTY_NAME>>()
		{
			base.SuspendLayout();
			base.AutoScaleDimensions = new SizeF(6f, 12f);
			base.AutoScaleMode = AutoScaleMode.Font;
			base.BorderStyle = BorderStyle.FixedSingle;
			base.Name = "O.......";
			base.Size = new Size(148, 148);
			base.ResumeLayout(false);
		}

		// Token: 0x06003D10 RID: 15632 RVA: 0x001BCE4C File Offset: 0x001BB04C
		protected override void OnPaint(PaintEventArgs e)
		{
			StringFormat stringFormat = new StringFormat();
			stringFormat.Alignment = StringAlignment.Center;
			stringFormat.LineAlignment = StringAlignment.Center;
			e.Graphics.DrawString("图表", this.Font, Brushes.Black, (float)(base.ClientSize.Width / 2), (float)(base.ClientSize.Height / 2), stringFormat);
			base.OnPaint(e);
		}

		// Token: 0x06003D11 RID: 15633 RVA: 0x001BCEB2 File Offset: 0x001BB0B2
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			base.Invalidate();
		}

		// Token: 0x04001913 RID: 6419
		private IContainer <<EMPTY_NAME>>;
	}
}
