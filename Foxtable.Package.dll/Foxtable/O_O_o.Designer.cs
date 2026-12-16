using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x02000262 RID: 610
	[DesignerGenerated]
	internal class O_O_o : UserControl
	{
		// Token: 0x06001CFB RID: 7419 RVA: 0x000B8404 File Offset: 0x000B6604
		public O_O_o()
		{
			this.o0.0o000o.();
		}

		// Token: 0x06001CFC RID: 7420 RVA: 0x000B8414 File Offset: 0x000B6614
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

		// Token: 0x06001CFD RID: 7421 RVA: 0x000B8454 File Offset: 0x000B6654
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

		// Token: 0x06001CFE RID: 7422 RVA: 0x000B84B1 File Offset: 0x000B66B1
		public string <<EMPTY_NAME>>()
		{
			return this.O_00oOOOo.oO0.;
		}

		// Token: 0x06001CFF RID: 7423 RVA: 0x000B84B9 File Offset: 0x000B66B9
		public void <<EMPTY_NAME>>(string A_0)
		{
			this.O_00oOOOo.oO0. = A_0;
			base.Invalidate();
		}

		// Token: 0x06001D00 RID: 7424 RVA: 0x000B84C8 File Offset: 0x000B66C8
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

		// Token: 0x04000C36 RID: 3126
		private IContainer <<EMPTY_NAME>>;

		// Token: 0x04000C37 RID: 3127
		private string <<EMPTY_NAME>>;
	}
}
