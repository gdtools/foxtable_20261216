using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x02000393 RID: 915
	[DesignerGenerated]
	internal class O0oo_0Oo_o0 : UserControl
	{
		// Token: 0x06003A9F RID: 15007 RVA: 0x001973B6 File Offset: 0x001955B6
		public O0oo_0Oo_o0()
		{
			base.Resize += this.oo0o0.OoO.;
			this.o_0.__oOoo_o_O.();
		}

		// Token: 0x06003AA0 RID: 15008 RVA: 0x001973D8 File Offset: 0x001955D8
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

		// Token: 0x06003AA1 RID: 15009 RVA: 0x00197418 File Offset: 0x00195618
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

		// Token: 0x06003AA2 RID: 15010 RVA: 0x00197478 File Offset: 0x00195678
		protected override void OnPaint(PaintEventArgs e)
		{
			StringFormat stringFormat = new StringFormat();
			stringFormat.Alignment = StringAlignment.Center;
			stringFormat.LineAlignment = StringAlignment.Center;
			e.Graphics.DrawString("图表", this.Font, Brushes.Black, (float)(base.ClientSize.Width / 2), (float)(base.ClientSize.Height / 2), stringFormat);
			base.OnPaint(e);
		}

		// Token: 0x06003AA3 RID: 15011 RVA: 0x001974DE File Offset: 0x001956DE
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			base.Invalidate();
		}

		// Token: 0x04001839 RID: 6201
		private IContainer <<EMPTY_NAME>>;
	}
}
