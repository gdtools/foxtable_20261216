using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x020003B5 RID: 949
	[DesignerGenerated]
	internal class OOOo__0o : UserControl
	{
		// Token: 0x06003DB5 RID: 15797 RVA: 0x001BF384 File Offset: 0x001BD584
		[DebuggerNonUserCode]
		protected override void Dispose(bool disposing)
		{
			try
			{
				if (disposing && this.o00.oo_. != null)
				{
					this.o00.oo_..Dispose();
				}
			}
			finally
			{
				base.Dispose(disposing);
			}
		}

		// Token: 0x06003DB6 RID: 15798 RVA: 0x001BF3C4 File Offset: 0x001BD5C4
		[DebuggerStepThrough]
		private void <<EMPTY_NAME>>()
		{
			base.SuspendLayout();
			base.AutoScaleDimensions = new SizeF(6f, 12f);
			base.AutoScaleMode = AutoScaleMode.Font;
			this.BackColor = Color.Transparent;
			base.Name = "O.o..o..";
			base.Size = new Size(9, 9);
			base.ResumeLayout(false);
		}

		// Token: 0x06003DB7 RID: 15799 RVA: 0x001BF420 File Offset: 0x001BD620
		public OOOo__0o()
		{
			base.Click += this.o__.0O.;
			base.ParentChanged += this.o00.oo_.;
			this.o00.oo_.();
			this.BackgroundImage = OO_00oOO.GetImage("Operator.ico");
			this.BackgroundImageLayout = ImageLayout.Center;
		}

		// Token: 0x06003DB8 RID: 15800 RVA: 0x001BF474 File Offset: 0x001BD674
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			O_0_OoOoO.O__.0o_0.(base.FindForm().Controls);
			((ControlHolder)base.Parent).Selected = true;
			object obj = RuntimeHelpers.GetObjectValue(((O\u3000\u3002\u3000\u3000\u3000o\u3002\u3002\u3002)base.FindForm().MdiParent).Oo_.Oo_OO_0__O.().SelectedObject);
			if (obj is Oo0000O_oO0)
			{
				obj = (Oo0000O_oO0)obj;
				Oo0000O_oO0 oo0000O_oO = (Oo0000O_oO0)obj;
				if (oo0000O_oO.oOo0.0_O_oo_.() is TopicBarProperty)
				{
					O\u3002\u3002\u3000\u3000o\u3000\u3002\u3000\u3002\u3000 o_u3002_u3002_u3000_u3000o_u3000_u3002_u3000_u3002_u = new O\u3002\u3002\u3000\u3000o\u3000\u3002\u3000\u3002\u3000();
					o_u3002_u3002_u3000_u3000o_u3000_u3002_u3000_u3002_u.o0oO0__O._O__.(((TopicBarProperty)oo0000O_oO.oOo0.0_O_oo_.()).Setting);
					if (o_u3002_u3002_u3000_u3000o_u3000_u3002_u3000_u3002_u.ShowDialog() == DialogResult.OK)
					{
						((TopicBarProperty)oo0000O_oO.oOo0.0_O_oo_.()).Setting = o_u3002_u3002_u3000_u3000o_u3000_u3002_u3000_u3002_u.o0oo0oo0oOO._o.();
						((O\u3000\u3002\u3000\u3000\u3000o\u3002\u3002\u3002)base.FindForm().MdiParent).O0._0_. = true;
					}
				}
			}
		}

		// Token: 0x06003DB9 RID: 15801 RVA: 0x001BF538 File Offset: 0x001BD738
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			base.Location = new Point(base.Parent.Width - base.Width - 4, base.Parent.Height - base.Height - 4);
			this.Anchor = (AnchorStyles.Bottom | AnchorStyles.Right);
			this.BackColor = ((ControlHolder)base.Parent).ChildControl.BackColor;
			base.BringToFront();
		}

		// Token: 0x04001948 RID: 6472
		private IContainer <<EMPTY_NAME>>;
	}
}
