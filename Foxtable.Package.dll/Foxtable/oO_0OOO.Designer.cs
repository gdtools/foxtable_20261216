using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x0200039C RID: 924
	[DesignerGenerated]
	internal class oO_0OOO : UserControl
	{
		// Token: 0x06003AE1 RID: 15073 RVA: 0x00197AAD File Offset: 0x00195CAD
		public oO_0OOO()
		{
			this.o0__.o0OOO0.();
		}

		// Token: 0x06003AE2 RID: 15074 RVA: 0x00197ABC File Offset: 0x00195CBC
		[DebuggerNonUserCode]
		protected override void Dispose(bool disposing)
		{
			try
			{
				if (disposing && this.o0__.o0OOO0. != null)
				{
					this.o0__.o0OOO0..Dispose();
				}
			}
			finally
			{
				base.Dispose(disposing);
			}
		}

		// Token: 0x06003AE3 RID: 15075 RVA: 0x00197AFC File Offset: 0x00195CFC
		[DebuggerStepThrough]
		private void <<EMPTY_NAME>>()
		{
			base.SuspendLayout();
			base.AutoScaleDimensions = new SizeF(6f, 12f);
			base.AutoScaleMode = AutoScaleMode.Font;
			base.BorderStyle = BorderStyle.Fixed3D;
			base.Name = "o..OO..o";
			base.Size = new Size(197, 145);
			base.ResumeLayout(false);
		}

		// Token: 0x06003AE4 RID: 15076 RVA: 0x00197B59 File Offset: 0x00195D59
		public string <<EMPTY_NAME>>()
		{
			return this.o0__.o0OOO0.;
		}

		// Token: 0x06003AE5 RID: 15077 RVA: 0x00197B61 File Offset: 0x00195D61
		public void <<EMPTY_NAME>>(string A_0)
		{
			this.o0__.o0OOO0. = A_0;
			base.Invalidate();
		}

		// Token: 0x06003AE6 RID: 15078 RVA: 0x00197B70 File Offset: 0x00195D70
		protected override void OnPaint(PaintEventArgs e)
		{
			StringFormat stringFormat = new StringFormat();
			string s;
			if (Operators.CompareString(this.o0__.o0OOO0.(), "", true) == 0)
			{
				s = "表";
			}
			else
			{
				s = "表(" + this.o0__.o0OOO0.() + ")";
			}
			stringFormat.Alignment = StringAlignment.Center;
			stringFormat.LineAlignment = StringAlignment.Center;
			e.Graphics.DrawString(s, this.Font, Brushes.Black, (float)(base.ClientSize.Width / 2), (float)(base.ClientSize.Height / 2), stringFormat);
			base.OnPaint(e);
		}

		// Token: 0x0400184B RID: 6219
		private IContainer <<EMPTY_NAME>>;

		// Token: 0x0400184C RID: 6220
		private string <<EMPTY_NAME>>;
	}
}
