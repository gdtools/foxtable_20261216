using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x020003AC RID: 940
	[DesignerGenerated]
	internal class oO_0OOO : UserControl
	{
		// Token: 0x06003D4F RID: 15695 RVA: 0x001BD481 File Offset: 0x001BB681
		public oO_0OOO()
		{
			this.o0__.o0OOO0.();
		}

		// Token: 0x06003D50 RID: 15696 RVA: 0x001BD490 File Offset: 0x001BB690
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

		// Token: 0x06003D51 RID: 15697 RVA: 0x001BD4D0 File Offset: 0x001BB6D0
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

		// Token: 0x06003D52 RID: 15698 RVA: 0x001BD52D File Offset: 0x001BB72D
		public string <<EMPTY_NAME>>()
		{
			return this.o0__.o0OOO0.;
		}

		// Token: 0x06003D53 RID: 15699 RVA: 0x001BD535 File Offset: 0x001BB735
		public void <<EMPTY_NAME>>(string A_0)
		{
			this.o0__.o0OOO0. = A_0;
			base.Invalidate();
		}

		// Token: 0x06003D54 RID: 15700 RVA: 0x001BD544 File Offset: 0x001BB744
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

		// Token: 0x04001925 RID: 6437
		private IContainer <<EMPTY_NAME>>;

		// Token: 0x04001926 RID: 6438
		private string <<EMPTY_NAME>>;
	}
}
