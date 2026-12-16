using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x020003A6 RID: 934
	[DesignerGenerated]
	internal class Ooo0___ : UserControl
	{
		// Token: 0x06003B4C RID: 15180 RVA: 0x00199BCD File Offset: 0x00197DCD
		[DebuggerNonUserCode]
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.o.0_O_oO_O0O_. != null)
			{
				this.o.0_O_oO_O0O_..Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x06003B4D RID: 15181 RVA: 0x00199BEC File Offset: 0x00197DEC
		[DebuggerStepThrough]
		private void <<EMPTY_NAME>>()
		{
			base.SuspendLayout();
			base.AutoScaleDimensions = new SizeF(6f, 12f);
			base.AutoScaleMode = AutoScaleMode.Font;
			this.Cursor = Cursors.Hand;
			base.Name = "oooo....";
			base.Size = new Size(9, 9);
			base.ResumeLayout(false);
		}

		// Token: 0x06003B4E RID: 15182 RVA: 0x00199C48 File Offset: 0x00197E48
		public Ooo0___()
		{
			base.Click += this.o_0__0__._o.;
			base.ParentChanged += this.o.0_O_oO_O0O_.;
			this.o.0_O_oO_O0O_.();
			this.BackgroundImage = OO_00oOO.GetImage("Operator.ico");
			this.BackgroundImageLayout = ImageLayout.Center;
		}

		// Token: 0x06003B4F RID: 15183 RVA: 0x00199C9C File Offset: 0x00197E9C
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			new OO\u3000\u3002\u3000\u3000\u3002\u3002_\u3002\u3002\u3000O((TreeView)((ControlHolder)base.Parent).ChildControl).ShowDialog();
		}

		// Token: 0x06003B50 RID: 15184 RVA: 0x00199CC0 File Offset: 0x00197EC0
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			base.Location = new Point(base.Parent.Width - base.Width - 4, base.Parent.Height - base.Height - 4);
			this.Anchor = (AnchorStyles.Bottom | AnchorStyles.Right);
			this.BackColor = ((ControlHolder)base.Parent).ChildControl.BackColor;
			base.BringToFront();
		}

		// Token: 0x0400186F RID: 6255
		private IContainer <<EMPTY_NAME>>;
	}
}
