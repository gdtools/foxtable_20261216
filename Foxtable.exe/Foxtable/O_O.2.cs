using System;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Windows.Forms;

namespace Foxtable
{
	// Token: 0x020003B2 RID: 946
	internal class O_O : Label
	{
		// Token: 0x06003D9E RID: 15774 RVA: 0x001BEB08 File Offset: 0x001BCD08
		[CompilerGenerated]
		public void <<EMPTY_NAME>>(O_O.oooOo__o0O A_0)
		{
			O_O.oooOo__o0O oooOo__o0O = this.O0_O.0.;
			O_O.oooOo__o0O oooOo__o0O2;
			do
			{
				oooOo__o0O2 = oooOo__o0O;
				O_O.oooOo__o0O value = (O_O.oooOo__o0O)Delegate.Combine(oooOo__o0O2, A_0);
				oooOo__o0O = Interlocked.CompareExchange<O_O.oooOo__o0O>(ref this.O0_O.0., value, oooOo__o0O2);
			}
			while (oooOo__o0O != oooOo__o0O2);
		}

		// Token: 0x06003D9F RID: 15775 RVA: 0x001BEB40 File Offset: 0x001BCD40
		[CompilerGenerated]
		public void <<EMPTY_NAME>>(O_O.oooOo__o0O A_0)
		{
			O_O.oooOo__o0O oooOo__o0O = this.O0_O.0.;
			O_O.oooOo__o0O oooOo__o0O2;
			do
			{
				oooOo__o0O2 = oooOo__o0O;
				O_O.oooOo__o0O value = (O_O.oooOo__o0O)Delegate.Remove(oooOo__o0O2, A_0);
				oooOo__o0O = Interlocked.CompareExchange<O_O.oooOo__o0O>(ref this.O0_O.0., value, oooOo__o0O2);
			}
			while (oooOo__o0O != oooOo__o0O2);
		}

		// Token: 0x06003DA0 RID: 15776 RVA: 0x001BEB78 File Offset: 0x001BCD78
		internal O_O(O0__O00o0o A_0)
		{
			this.Text = "";
			this.BackColor = SystemColors.ControlLightLight;
			this.BorderStyle = BorderStyle.FixedSingle;
			base.FlatStyle = FlatStyle.Flat;
			base.Size = new Size(6, 6);
			this.O__._oOo0OOOoo.(A_0);
			base.TabStop = false;
			base.Visible = false;
			this.oOo.0_0ooooOoO.(new O_O.oooOo__o0O(O_0_OoOoO.O__o0O__oO._.));
		}

		// Token: 0x06003DA1 RID: 15777 RVA: 0x001BEBE3 File Offset: 0x001BCDE3
		private O0__O00o0o <<EMPTY_NAME>>()
		{
			return this.O__._oOo0OOOoo.;
		}

		// Token: 0x06003DA2 RID: 15778 RVA: 0x001BEBEB File Offset: 0x001BCDEB
		private void <<EMPTY_NAME>>(O0__O00o0o A_0)
		{
			this.O__._oOo0OOOoo. = A_0;
		}

		// Token: 0x06003DA3 RID: 15779 RVA: 0x001BEBF4 File Offset: 0x001BCDF4
		protected virtual void <<EMPTY_NAME>>(EventArgs A_0)
		{
			switch (this.Oo0o.0o_O.())
			{
			case O0__O00o0o.O0_O.0.:
				this.Cursor = Cursors.SizeWE;
				base.Location = new Point(0, Convert.ToInt32((double)(base.Parent.Height - base.Height) / 2.0));
				this.Anchor = AnchorStyles.Left;
				break;
			case O0__O00o0o.OO.o_O_.:
				this.Cursor = Cursors.SizeNS;
				base.Location = new Point(Convert.ToInt32((double)(base.Parent.Width - base.Width) / 2.0), 0);
				this.Anchor = AnchorStyles.Top;
				break;
			case O0__O00o0o.O_o_O_o0oO0.O_.:
				this.Cursor = Cursors.SizeWE;
				base.Location = new Point(base.Parent.Width - base.Width, Convert.ToInt32((double)(base.Parent.Height - base.Height) / 2.0));
				this.Anchor = AnchorStyles.Right;
				break;
			case O0__O00o0o.o_o_._O.:
				this.Cursor = Cursors.SizeNS;
				base.Location = new Point(Convert.ToInt32((double)(base.Parent.Width - base.Width) / 2.0), base.Parent.Height - base.Height);
				this.Anchor = AnchorStyles.Bottom;
				break;
			case O0__O00o0o.o_0_00_._00.:
				this.Cursor = Cursors.SizeNWSE;
				base.Location = new Point(0, 0);
				this.Anchor = (AnchorStyles.Top | AnchorStyles.Left);
				break;
			case O0__O00o0o.OO_.OoOOO___O0.:
				this.Cursor = Cursors.SizeNESW;
				base.Location = new Point(base.Parent.Width - base.Width, 0);
				this.Anchor = (AnchorStyles.Top | AnchorStyles.Right);
				break;
			case O0__O00o0o.oo__oOO0_o.0.:
				this.Cursor = Cursors.SizeNESW;
				base.Location = new Point(0, base.Parent.Height - base.Height);
				this.Anchor = (AnchorStyles.Bottom | AnchorStyles.Left);
				break;
			case O0__O00o0o.OO._O0.:
				this.Cursor = Cursors.SizeNWSE;
				base.Location = new Point(base.Parent.Width - base.Width, base.Parent.Height - base.Height);
				this.Anchor = (AnchorStyles.Bottom | AnchorStyles.Right);
				break;
			}
			((ControlHolder)base.Parent).ActivatedChanged += this.O.Oo_0oOo00o.;
			((ControlHolder)base.Parent).SelectedChanged += this.O.__0ooO_Ooo__.;
			((ControlHolder)base.Parent).LockedChanged += this.O__._oOo0OOOoo.;
			((ControlHolder)base.Parent).DockStyleChanged += this.o._o__o.;
			base.OnParentChanged(A_0);
			base.BringToFront();
		}

		// Token: 0x06003DA4 RID: 15780 RVA: 0x001BEEB4 File Offset: 0x001BD0B4
		protected override void OnMouseDown(MouseEventArgs e)
		{
			this.O0_O.0. = base.Parent.Size;
			if (e.Button == MouseButtons.Left & this.Oo0o.0o_O.())
			{
				this.O0_O.0. = true;
				this.O0_O.0. = new Point(e.X, e.Y);
				((ControlHolder)base.Parent).Activated = true;
				this.O0_O.0. = ((o\u3002\u3002\u3002\u3002\u3000\u3002)base.FindForm()).o_.0_oo_.("Size");
				return;
			}
			this.O0_O.0. = false;
			this.O0_O.0. = null;
		}

		// Token: 0x06003DA5 RID: 15781 RVA: 0x001BEF44 File Offset: 0x001BD144
		protected override void OnMouseMove(MouseEventArgs e)
		{
			if (this.O0_O.0. & e.Button == MouseButtons.Left)
			{
				this.O.Oo_0oOo00o. = new Point(e.X, e.Y);
				O_O.oooOo__o0O o0_O.0. = this.O0_O.0.;
				if (o0_O.0. != null)
				{
					o0_O.0.(base.FindForm().Controls, this.Oo0o.0o_O.(), this.O.Oo_0oOo00o..X - this.O0_O.0..X, this.O.Oo_0oOo00o..Y - this.O0_O.0..Y);
				}
				this.O.Oo_0oOo00o. = this.O0_O.0.;
				((O\u3000\u3002\u3000\u3000\u3000o\u3002\u3002\u3002)base.FindForm().MdiParent).Oo_.Oo_OO_0__O.().Refresh();
				if (((ControlHolder)base.Parent).ParentHolder != null && ((ControlHolder)base.Parent).ParentHolder.ControlType == ControlTypeEnum.PictureBox)
				{
					((CustomPictureBox)((ControlHolder)base.Parent).ParentHolder.ChildControl).PictureBox1.Refresh();
					return;
				}
			}
			else
			{
				this.O0_O.0. = false;
			}
		}

		// Token: 0x06003DA6 RID: 15782 RVA: 0x001BF050 File Offset: 0x001BD250
		protected override void OnMouseUp(MouseEventArgs e)
		{
			this.O0_O.0. = false;
			if (this.O0_O.0. != base.Parent.Size && this.O0_O.0. != null)
			{
				((o\u3002\u3002\u3002\u3002\u3000\u3002)base.FindForm()).oooOOO.o..Add(this.O0_O.0.);
				this.O0_O.0. = null;
			}
		}

		// Token: 0x06003DA7 RID: 15783 RVA: 0x001BF0A6 File Offset: 0x001BD2A6
		public void <<EMPTY_NAME>>(ControlHolder A_0)
		{
			if (((ControlHolder)base.Parent).Activated)
			{
				this.BackColor = SystemColors.Highlight;
				return;
			}
			this.BackColor = SystemColors.ControlLightLight;
		}

		// Token: 0x06003DA8 RID: 15784 RVA: 0x001BF0D4 File Offset: 0x001BD2D4
		public void <<EMPTY_NAME>>(ControlHolder A_0)
		{
			ControlHolder controlHolder = (ControlHolder)base.Parent;
			base.Visible = (controlHolder.Selected & !controlHolder.Locked & this.O.Oo_0oOo00o.());
		}

		// Token: 0x06003DA9 RID: 15785 RVA: 0x001BF10C File Offset: 0x001BD30C
		public void <<EMPTY_NAME>>(ControlHolder A_0)
		{
			ControlHolder controlHolder = (ControlHolder)base.Parent;
			base.Visible = (controlHolder.Selected & !controlHolder.Locked & this.O.Oo_0oOo00o.());
		}

		// Token: 0x06003DAA RID: 15786 RVA: 0x001BF144 File Offset: 0x001BD344
		public void <<EMPTY_NAME>>(ControlHolder A_0)
		{
			ControlHolder controlHolder = (ControlHolder)base.Parent;
			base.Visible = (controlHolder.Selected & !controlHolder.Locked & this.O.Oo_0oOo00o.());
		}

		// Token: 0x06003DAB RID: 15787 RVA: 0x001BF17C File Offset: 0x001BD37C
		public bool <<EMPTY_NAME>>()
		{
			DockStyle dock = ((ControlHolder)base.Parent).Dock;
			bool result;
			if (dock == DockStyle.None)
			{
				result = true;
			}
			else if (dock == DockStyle.Fill)
			{
				result = false;
			}
			else if (dock == DockStyle.Left)
			{
				result = (this.Oo0o.0o_O.() == O0__O00o0o.O_o_O_o0oO0.O_.);
			}
			else if (dock == DockStyle.Right)
			{
				result = (this.Oo0o.0o_O.() == O0__O00o0o.O0_O.0.);
			}
			else if (dock == DockStyle.Top)
			{
				result = (this.Oo0o.0o_O.() == O0__O00o0o.o_o_._O.);
			}
			else if (dock == DockStyle.Bottom)
			{
				result = (this.Oo0o.0o_O.() == O0__O00o0o.OO.o_O_.);
			}
			return result;
		}

		// Token: 0x06003DAC RID: 15788 RVA: 0x001BF1E8 File Offset: 0x001BD3E8
		private bool <<EMPTY_NAME>>()
		{
			base.BringToFront();
			ControlHolder controlHolder = (ControlHolder)base.Parent;
			bool flag = controlHolder.IsFixedWidth;
			bool flag2 = controlHolder.IsFixedHeight;
			return !(flag & this.Oo0o.0o_O.() != O0__O00o0o.OO.o_O_. & this.Oo0o.0o_O.() != O0__O00o0o.o_o_._O.) && !(flag2 & this.Oo0o.0o_O.() > O0__O00o0o.O0_O.0. & this.Oo0o.0o_O.() != O0__O00o0o.O_o_O_o0oO0.O_.);
		}

		// Token: 0x04001941 RID: 6465
		private Point <<EMPTY_NAME>>;

		// Token: 0x04001942 RID: 6466
		private Point <<EMPTY_NAME>>;

		// Token: 0x04001943 RID: 6467
		private O0__O00o0o <<EMPTY_NAME>>;

		// Token: 0x04001944 RID: 6468
		[CompilerGenerated]
		private O_O.oooOo__o0O <<EMPTY_NAME>>;

		// Token: 0x04001945 RID: 6469
		private ooOOoOO0__O <<EMPTY_NAME>>;

		// Token: 0x04001946 RID: 6470
		private Size <<EMPTY_NAME>>;

		// Token: 0x04001947 RID: 6471
		private bool <<EMPTY_NAME>>;

		// Token: 0x020003B3 RID: 947
		// (Invoke) Token: 0x06003DB0 RID: 15792
		public delegate void oooOo__o0O(Control.ControlCollection A_0, O0__O00o0o A_1, int A_2, int A_3);
	}
}
