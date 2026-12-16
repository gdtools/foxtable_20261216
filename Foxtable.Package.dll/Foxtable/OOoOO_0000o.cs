using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x02000398 RID: 920
	[DesignerGenerated]
	internal class OOoOO_0000o : UserControl
	{
		// Token: 0x06003AC6 RID: 15046 RVA: 0x00197788 File Offset: 0x00195988
		[DebuggerNonUserCode]
		protected override void Dispose(bool disposing)
		{
			try
			{
				if (disposing && this.O0_.oOO0. != null)
				{
					this.O0_.oOO0..Dispose();
				}
			}
			finally
			{
				base.Dispose(disposing);
			}
		}

		// Token: 0x06003AC7 RID: 15047 RVA: 0x001977C8 File Offset: 0x001959C8
		[DebuggerStepThrough]
		private void <<EMPTY_NAME>>()
		{
			this.O0_.oOO0. = new Container();
			base.AutoScaleMode = AutoScaleMode.Font;
		}

		// Token: 0x06003AC8 RID: 15048 RVA: 0x001977DC File Offset: 0x001959DC
		protected override void OnPaint(PaintEventArgs e)
		{
			StringFormat stringFormat = new StringFormat();
			stringFormat.Alignment = StringAlignment.Center;
			stringFormat.LineAlignment = StringAlignment.Center;
			e.Graphics.DrawString("绘图板", this.Font, Brushes.Black, (float)(base.ClientSize.Width / 2), (float)(base.ClientSize.Height / 2), stringFormat);
			base.OnPaint(e);
		}

		// Token: 0x06003AC9 RID: 15049 RVA: 0x00197842 File Offset: 0x00195A42
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			base.Invalidate();
		}

		// Token: 0x06003ACA RID: 15050 RVA: 0x0019784A File Offset: 0x00195A4A
		public OOoOO_0000o()
		{
			base.Resize += this.O0_.oOO0.;
			this.O0_.oOO0.();
			this.BackColor = Color.White;
		}

		// Token: 0x04001844 RID: 6212
		private IContainer <<EMPTY_NAME>>;
	}
}
