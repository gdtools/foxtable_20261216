using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x020003D2 RID: 978
	[DesignerGenerated]
	internal class Oo0oO : UserControl
	{
		// Token: 0x06003E82 RID: 16002 RVA: 0x001B0E4C File Offset: 0x001AF04C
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

		// Token: 0x06003E83 RID: 16003 RVA: 0x001B0E8C File Offset: 0x001AF08C
		[DebuggerStepThrough]
		private void <<EMPTY_NAME>>()
		{
			this.OO_ooo.O__O0. = new Container();
			base.AutoScaleMode = AutoScaleMode.Font;
		}

		// Token: 0x06003E84 RID: 16004 RVA: 0x001B0EA0 File Offset: 0x001AF0A0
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

		// Token: 0x06003E85 RID: 16005 RVA: 0x001B0EC6 File Offset: 0x001AF0C6
		public Bitmap <<EMPTY_NAME>>()
		{
			return this.OO_ooo.O__O0.;
		}

		// Token: 0x06003E86 RID: 16006 RVA: 0x001B0ECE File Offset: 0x001AF0CE
		public void <<EMPTY_NAME>>(Bitmap A_0)
		{
			this.OO_ooo.O__O0. = A_0;
		}

		// Token: 0x06003E87 RID: 16007 RVA: 0x001B0ED7 File Offset: 0x001AF0D7
		public Oo0oO()
		{
			base.SizeChanged += this.o0O__.0__0.;
			this.o0O__.0__0.();
			this.DoubleBuffered = true;
			this.BackgroundImageLayout = ImageLayout.None;
		}

		// Token: 0x06003E88 RID: 16008 RVA: 0x001B0F08 File Offset: 0x001AF108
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

		// Token: 0x04001963 RID: 6499
		private IContainer <<EMPTY_NAME>>;

		// Token: 0x04001964 RID: 6500
		private Bitmap <<EMPTY_NAME>>;
	}
}
