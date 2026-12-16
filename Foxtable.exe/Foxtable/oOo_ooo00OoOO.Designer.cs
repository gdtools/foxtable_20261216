using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x020003A6 RID: 934
	[DesignerGenerated]
	internal class oOo_ooo00OoOO : UserControl
	{
		// Token: 0x06003D24 RID: 15652 RVA: 0x001BCFA2 File Offset: 0x001BB1A2
		public oOo_ooo00OoOO()
		{
			base.Resize += this.o_O.OoO_.;
			this.o_O.OoO_.();
		}

		// Token: 0x06003D25 RID: 15653 RVA: 0x001BCFC4 File Offset: 0x001BB1C4
		[DebuggerNonUserCode]
		protected override void Dispose(bool disposing)
		{
			try
			{
				if (disposing && this.o_O.OoO_. != null)
				{
					this.o_O.OoO_..Dispose();
				}
			}
			finally
			{
				base.Dispose(disposing);
			}
		}

		// Token: 0x06003D26 RID: 15654 RVA: 0x001BD004 File Offset: 0x001BB204
		[DebuggerStepThrough]
		private void <<EMPTY_NAME>>()
		{
			base.SuspendLayout();
			base.AutoScaleDimensions = new SizeF(6f, 12f);
			base.AutoScaleMode = AutoScaleMode.Font;
			base.BorderStyle = BorderStyle.Fixed3D;
			base.Name = "o.....o0";
			base.Size = new Size(146, 146);
			base.ResumeLayout(false);
		}

		// Token: 0x06003D27 RID: 15655 RVA: 0x001BD064 File Offset: 0x001BB264
		protected override void OnPaint(PaintEventArgs e)
		{
			StringFormat stringFormat = new StringFormat();
			stringFormat.Alignment = StringAlignment.Center;
			stringFormat.LineAlignment = StringAlignment.Center;
			e.Graphics.DrawString("主表", this.Font, Brushes.Black, (float)(base.ClientSize.Width / 2), (float)(base.ClientSize.Height / 2), stringFormat);
			base.OnPaint(e);
		}

		// Token: 0x06003D28 RID: 15656 RVA: 0x001BD0CA File Offset: 0x001BB2CA
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			base.Invalidate();
		}

		// Token: 0x04001919 RID: 6425
		private IContainer <<EMPTY_NAME>>;
	}
}
