using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x020003A8 RID: 936
	[DesignerGenerated]
	internal class OOoOO_0000o : UserControl
	{
		// Token: 0x06003D34 RID: 15668 RVA: 0x001BD15C File Offset: 0x001BB35C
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

		// Token: 0x06003D35 RID: 15669 RVA: 0x001BD19C File Offset: 0x001BB39C
		[DebuggerStepThrough]
		private void <<EMPTY_NAME>>()
		{
			this.O0_.oOO0. = new Container();
			base.AutoScaleMode = AutoScaleMode.Font;
		}

		// Token: 0x06003D36 RID: 15670 RVA: 0x001BD1B0 File Offset: 0x001BB3B0
		protected override void OnPaint(PaintEventArgs e)
		{
			StringFormat stringFormat = new StringFormat();
			stringFormat.Alignment = StringAlignment.Center;
			stringFormat.LineAlignment = StringAlignment.Center;
			e.Graphics.DrawString("绘图板", this.Font, Brushes.Black, (float)(base.ClientSize.Width / 2), (float)(base.ClientSize.Height / 2), stringFormat);
			base.OnPaint(e);
		}

		// Token: 0x06003D37 RID: 15671 RVA: 0x001BD216 File Offset: 0x001BB416
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			base.Invalidate();
		}

		// Token: 0x06003D38 RID: 15672 RVA: 0x001BD21E File Offset: 0x001BB41E
		public OOoOO_0000o()
		{
			base.Resize += this.O0_.oOO0.;
			this.O0_.oOO0.();
			this.BackColor = Color.White;
		}

		// Token: 0x0400191E RID: 6430
		private IContainer <<EMPTY_NAME>>;
	}
}
