using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x02000198 RID: 408
	[EditorBrowsable(EditorBrowsableState.Never)]
	[DesignerGenerated]
	public class Oo__o : UserControl
	{
		// Token: 0x0600137F RID: 4991 RVA: 0x0007EC48 File Offset: 0x0007CE48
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

		// Token: 0x06001380 RID: 4992 RVA: 0x0007EC88 File Offset: 0x0007CE88
		[DebuggerStepThrough]
		private void <<EMPTY_NAME>>()
		{
			this.o_O.OoO_. = new Container();
			base.AutoScaleMode = AutoScaleMode.Font;
		}

		// Token: 0x06001381 RID: 4993 RVA: 0x0007EC9C File Offset: 0x0007CE9C
		protected override void OnPaint(PaintEventArgs e)
		{
			StringFormat stringFormat = new StringFormat();
			stringFormat.Alignment = StringAlignment.Center;
			stringFormat.LineAlignment = StringAlignment.Center;
			e.Graphics.DrawString("ListView", this.Font, Brushes.Black, (float)(base.ClientSize.Width / 2), (float)(base.ClientSize.Height / 2), stringFormat);
			base.OnPaint(e);
		}

		// Token: 0x06001382 RID: 4994 RVA: 0x0007ED02 File Offset: 0x0007CF02
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			base.Invalidate();
		}

		// Token: 0x06001383 RID: 4995 RVA: 0x0007ED0A File Offset: 0x0007CF0A
		public Oo__o()
		{
			base.Resize += this.o_O.OoO_.;
			this.o_O.OoO_.();
			this.BackColor = Color.White;
		}

		// Token: 0x040007AF RID: 1967
		private IContainer <<EMPTY_NAME>>;
	}
}
