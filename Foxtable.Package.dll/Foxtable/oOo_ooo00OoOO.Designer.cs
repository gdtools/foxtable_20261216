using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x02000396 RID: 918
	[DesignerGenerated]
	internal class oOo_ooo00OoOO : UserControl
	{
		// Token: 0x06003AB6 RID: 15030 RVA: 0x001975CE File Offset: 0x001957CE
		public oOo_ooo00OoOO()
		{
			base.Resize += this.o_O.OoO_.;
			this.o_O.OoO_.();
		}

		// Token: 0x06003AB7 RID: 15031 RVA: 0x001975F0 File Offset: 0x001957F0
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

		// Token: 0x06003AB8 RID: 15032 RVA: 0x00197630 File Offset: 0x00195830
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

		// Token: 0x06003AB9 RID: 15033 RVA: 0x00197690 File Offset: 0x00195890
		protected override void OnPaint(PaintEventArgs e)
		{
			StringFormat stringFormat = new StringFormat();
			stringFormat.Alignment = StringAlignment.Center;
			stringFormat.LineAlignment = StringAlignment.Center;
			e.Graphics.DrawString("主表", this.Font, Brushes.Black, (float)(base.ClientSize.Width / 2), (float)(base.ClientSize.Height / 2), stringFormat);
			base.OnPaint(e);
		}

		// Token: 0x06003ABA RID: 15034 RVA: 0x001976F6 File Offset: 0x001958F6
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			base.Invalidate();
		}

		// Token: 0x0400183F RID: 6207
		private IContainer <<EMPTY_NAME>>;
	}
}
