using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x0200026F RID: 623
	[DesignerGenerated]
	internal class O_O_o : UserControl
	{
		// Token: 0x06001E4A RID: 7754 RVA: 0x000D0814 File Offset: 0x000CEA14
		public O_O_o()
		{
			this.o0.0o000o.();
		}

		// Token: 0x06001E4B RID: 7755 RVA: 0x000D0824 File Offset: 0x000CEA24
		[DebuggerNonUserCode]
		protected override void Dispose(bool disposing)
		{
			try
			{
				if (disposing && this.O_00oOOOo.oO0. != null)
				{
					this.O_00oOOOo.oO0..Dispose();
				}
			}
			finally
			{
				base.Dispose(disposing);
			}
		}

		// Token: 0x06001E4C RID: 7756 RVA: 0x000D0864 File Offset: 0x000CEA64
		[DebuggerStepThrough]
		private void <<EMPTY_NAME>>()
		{
			base.SuspendLayout();
			base.AutoScaleDimensions = new SizeF(6f, 12f);
			base.AutoScaleMode = AutoScaleMode.Font;
			base.BorderStyle = BorderStyle.Fixed3D;
			base.Name = "o...o.O.";
			base.Size = new Size(154, 203);
			base.ResumeLayout(false);
		}

		// Token: 0x06001E4D RID: 7757 RVA: 0x000D08C1 File Offset: 0x000CEAC1
		public string <<EMPTY_NAME>>()
		{
			return this.O_00oOOOo.oO0.;
		}

		// Token: 0x06001E4E RID: 7758 RVA: 0x000D08C9 File Offset: 0x000CEAC9
		public void <<EMPTY_NAME>>(string A_0)
		{
			this.O_00oOOOo.oO0. = A_0;
			base.Invalidate();
		}

		// Token: 0x06001E4F RID: 7759 RVA: 0x000D08D8 File Offset: 0x000CEAD8
		protected override void OnPaint(PaintEventArgs e)
		{
			StringFormat stringFormat = new StringFormat();
			string s;
			if (Operators.CompareString(this.o0.0o000o.(), "", true) == 0)
			{
				s = "记录窗口";
			}
			else
			{
				s = "记录窗口(" + this.o0.0o000o.() + ")";
			}
			stringFormat.Alignment = StringAlignment.Center;
			stringFormat.LineAlignment = StringAlignment.Center;
			e.Graphics.DrawString(s, this.Font, Brushes.Black, (float)(base.ClientSize.Width / 2), (float)(base.ClientSize.Height / 2), stringFormat);
			base.OnPaint(e);
		}

		// Token: 0x04000CC3 RID: 3267
		private IContainer <<EMPTY_NAME>>;

		// Token: 0x04000CC4 RID: 3268
		private string <<EMPTY_NAME>>;
	}
}
