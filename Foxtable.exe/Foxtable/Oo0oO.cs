using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x020003E2 RID: 994
	[DesignerGenerated]
	internal class Oo0oO : UserControl
	{
		// Token: 0x060040EF RID: 16623 RVA: 0x001D63D8 File Offset: 0x001D45D8
		[DebuggerNonUserCode]
		protected override void Dispose(bool disposing)
		{
			try
			{
				if (disposing && this.OO_ooo.O__O0. != null)
				{
					this.OO_ooo.O__O0..Dispose();
				}
			}
			finally
			{
				base.Dispose(disposing);
			}
		}

		// Token: 0x060040F0 RID: 16624 RVA: 0x001D6418 File Offset: 0x001D4618
		[DebuggerStepThrough]
		private void <<EMPTY_NAME>>()
		{
			this.OO_ooo.O__O0. = new Container();
			base.AutoScaleMode = AutoScaleMode.Font;
		}

		// Token: 0x060040F1 RID: 16625 RVA: 0x001D642C File Offset: 0x001D462C
		protected override void OnPaint(PaintEventArgs e)
		{
			if (this.OO_ooo.O__O0. != null)
			{
				this.BackgroundImage = this.OO_ooo.O__O0.;
			}
			else
			{
				this.BackgroundImage = null;
			}
			base.OnPaint(e);
		}

		// Token: 0x060040F2 RID: 16626 RVA: 0x001D6452 File Offset: 0x001D4652
		public Bitmap <<EMPTY_NAME>>()
		{
			return this.OO_ooo.O__O0.;
		}

		// Token: 0x060040F3 RID: 16627 RVA: 0x001D645A File Offset: 0x001D465A
		public void <<EMPTY_NAME>>(Bitmap A_0)
		{
			this.OO_ooo.O__O0. = A_0;
		}

		// Token: 0x060040F4 RID: 16628 RVA: 0x001D6463 File Offset: 0x001D4663
		public Oo0oO()
		{
			base.SizeChanged += this.o0O__.0__0.;
			this.o0O__.0__0.();
			this.DoubleBuffered = true;
			this.BackgroundImageLayout = ImageLayout.None;
		}

		// Token: 0x060040F5 RID: 16629 RVA: 0x001D6494 File Offset: 0x001D4694
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			if (this.OO_ooo.O__O0. != null)
			{
				Bitmap bitmap;
				if (base.AutoScrollMinSize.IsEmpty)
				{
					bitmap = new Bitmap(Math.Max(base.ClientSize.Width, 1), Math.Max(1, base.ClientSize.Height));
				}
				else
				{
					bitmap = new Bitmap(base.AutoScrollMinSize.Width, base.AutoScrollMinSize.Height);
				}
				Graphics graphics = Graphics.FromImage(bitmap);
				graphics.DrawImage(this.OO_ooo.O__O0., 0, 0);
				graphics.Dispose();
				this.OO_ooo.O__O0..Dispose();
				this.OO_ooo.O__O0. = bitmap;
				this.BackgroundImage = this.OO_ooo.O__O0.;
			}
		}

		// Token: 0x04001A33 RID: 6707
		private IContainer <<EMPTY_NAME>>;

		// Token: 0x04001A34 RID: 6708
		private Bitmap <<EMPTY_NAME>>;
	}
}
