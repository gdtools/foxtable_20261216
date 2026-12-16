using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x020003B6 RID: 950
	[DesignerGenerated]
	internal class Ooo0___ : UserControl
	{
		// Token: 0x06003DBA RID: 15802 RVA: 0x001BF5A1 File Offset: 0x001BD7A1
		[DebuggerNonUserCode]
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.o.0_O_oO_O0O_. != null)
			{
				this.o.0_O_oO_O0O_..Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x06003DBB RID: 15803 RVA: 0x001BF5C0 File Offset: 0x001BD7C0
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

		// Token: 0x06003DBC RID: 15804 RVA: 0x001BF61C File Offset: 0x001BD81C
		public Ooo0___()
		{
			base.Click += this.o_0__0__._o.;
			base.ParentChanged += this.o.0_O_oO_O0O_.;
			this.o.0_O_oO_O0O_.();
			this.BackgroundImage = OO_00oOO.GetImage("Operator.ico");
			this.BackgroundImageLayout = ImageLayout.Center;
		}

		// Token: 0x06003DBD RID: 15805 RVA: 0x001BF670 File Offset: 0x001BD870
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			new OO\u3000\u3002\u3000\u3000\u3002\u3002_\u3002\u3002\u3000O((TreeView)((ControlHolder)base.Parent).ChildControl).ShowDialog();
		}

		// Token: 0x06003DBE RID: 15806 RVA: 0x001BF694 File Offset: 0x001BD894
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			base.Location = new Point(base.Parent.Width - base.Width - 4, base.Parent.Height - base.Height - 4);
			this.Anchor = (AnchorStyles.Bottom | AnchorStyles.Right);
			this.BackColor = ((ControlHolder)base.Parent).ChildControl.BackColor;
			base.BringToFront();
		}

		// Token: 0x04001949 RID: 6473
		private IContainer <<EMPTY_NAME>>;
	}
}
