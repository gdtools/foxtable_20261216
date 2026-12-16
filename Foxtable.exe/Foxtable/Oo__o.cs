using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x020001A5 RID: 421
	[DesignerGenerated]
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class Oo__o : UserControl
	{
		// Token: 0x060014CE RID: 5326 RVA: 0x00097070 File Offset: 0x00095270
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

		// Token: 0x060014CF RID: 5327 RVA: 0x000970B0 File Offset: 0x000952B0
		[DebuggerStepThrough]
		private void <<EMPTY_NAME>>()
		{
			this.o_O.OoO_. = new Container();
			base.AutoScaleMode = AutoScaleMode.Font;
		}

		// Token: 0x060014D0 RID: 5328 RVA: 0x000970C4 File Offset: 0x000952C4
		protected override void OnPaint(PaintEventArgs e)
		{
			StringFormat stringFormat = new StringFormat();
			stringFormat.Alignment = StringAlignment.Center;
			stringFormat.LineAlignment = StringAlignment.Center;
			e.Graphics.DrawString("ListView", this.Font, Brushes.Black, (float)(base.ClientSize.Width / 2), (float)(base.ClientSize.Height / 2), stringFormat);
			base.OnPaint(e);
		}

		// Token: 0x060014D1 RID: 5329 RVA: 0x0009712A File Offset: 0x0009532A
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			base.Invalidate();
		}

		// Token: 0x060014D2 RID: 5330 RVA: 0x00097132 File Offset: 0x00095332
		public Oo__o()
		{
			base.Resize += this.o_O.OoO_.;
			this.o_O.OoO_.();
			this.BackColor = Color.White;
		}

		// Token: 0x0400083C RID: 2108
		private IContainer <<EMPTY_NAME>>;
	}
}
