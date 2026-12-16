using System;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Windows.Forms;

namespace Foxtable
{
	// Token: 0x020003A2 RID: 930
	internal class O_O : Label
	{
		// Token: 0x06003B30 RID: 15152 RVA: 0x00199134 File Offset: 0x00197334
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

		// Token: 0x06003B31 RID: 15153 RVA: 0x0019916C File Offset: 0x0019736C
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

		// Token: 0x06003B32 RID: 15154 RVA: 0x001991A4 File Offset: 0x001973A4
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

		// Token: 0x06003B33 RID: 15155 RVA: 0x0019920F File Offset: 0x0019740F
		private O0__O00o0o <<EMPTY_NAME>>()
		{
			return this.O__._oOo0OOOoo.;
		}

		// Token: 0x06003B34 RID: 15156 RVA: 0x00199217 File Offset: 0x00197417
		private void <<EMPTY_NAME>>(O0__O00o0o A_0)
		{
			this.O__._oOo0OOOoo. = A_0;
		}

		// Token: 0x06003B35 RID: 15157 RVA: 0x00199220 File Offset: 0x00197420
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

		// Token: 0x06003B36 RID: 15158 RVA: 0x001994E0 File Offset: 0x001976E0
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

		// Token: 0x06003B37 RID: 15159 RVA: 0x00199570 File Offset: 0x00197770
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

		// Token: 0x06003B38 RID: 15160 RVA: 0x0019967C File Offset: 0x0019787C
		protected override void OnMouseUp(MouseEventArgs e)
		{
			this.O0_O.0. = false;
			if (this.O0_O.0. != base.Parent.Size && this.O0_O.0. != null)
			{
				((o\u3002\u3002\u3002\u3002\u3000\u3002)base.FindForm()).oooOOO.o..Add(this.O0_O.0.);
				this.O0_O.0. = null;
			}
		}

		// Token: 0x06003B39 RID: 15161 RVA: 0x001996D2 File Offset: 0x001978D2
		public void <<EMPTY_NAME>>(ControlHolder A_0)
		{
			if (((ControlHolder)base.Parent).Activated)
			{
				this.BackColor = SystemColors.Highlight;
				return;
			}
			this.BackColor = SystemColors.ControlLightLight;
		}

		// Token: 0x06003B3A RID: 15162 RVA: 0x00199700 File Offset: 0x00197900
		public void <<EMPTY_NAME>>(ControlHolder A_0)
		{
			ControlHolder controlHolder = (ControlHolder)base.Parent;
			base.Visible = (controlHolder.Selected & !controlHolder.Locked & this.O.Oo_0oOo00o.());
		}

		// Token: 0x06003B3B RID: 15163 RVA: 0x00199738 File Offset: 0x00197938
		public void <<EMPTY_NAME>>(ControlHolder A_0)
		{
			ControlHolder controlHolder = (ControlHolder)base.Parent;
			base.Visible = (controlHolder.Selected & !controlHolder.Locked & this.O.Oo_0oOo00o.());
		}

		// Token: 0x06003B3C RID: 15164 RVA: 0x00199770 File Offset: 0x00197970
		public void <<EMPTY_NAME>>(ControlHolder A_0)
		{
			ControlHolder controlHolder = (ControlHolder)base.Parent;
			base.Visible = (controlHolder.Selected & !controlHolder.Locked & this.O.Oo_0oOo00o.());
		}

		// Token: 0x06003B3D RID: 15165 RVA: 0x001997A8 File Offset: 0x001979A8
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

		// Token: 0x06003B3E RID: 15166 RVA: 0x00199814 File Offset: 0x00197A14
		private bool <<EMPTY_NAME>>()
		{
			base.BringToFront();
			ControlHolder controlHolder = (ControlHolder)base.Parent;
			bool flag = controlHolder.IsFixedWidth;
			bool flag2 = controlHolder.IsFixedHeight;
			return !(flag & this.Oo0o.0o_O.() != O0__O00o0o.OO.o_O_. & this.Oo0o.0o_O.() != O0__O00o0o.o_o_._O.) && !(flag2 & this.Oo0o.0o_O.() > O0__O00o0o.O0_O.0. & this.Oo0o.0o_O.() != O0__O00o0o.O_o_O_o0oO0.O_.);
		}

		// Token: 0x04001867 RID: 6247
		private Point <<EMPTY_NAME>>;

		// Token: 0x04001868 RID: 6248
		private Point <<EMPTY_NAME>>;

		// Token: 0x04001869 RID: 6249
		private O0__O00o0o <<EMPTY_NAME>>;

		// Token: 0x0400186A RID: 6250
		[CompilerGenerated]
		private O_O.oooOo__o0O <<EMPTY_NAME>>;

		// Token: 0x0400186B RID: 6251
		private ooOOoOO0__O <<EMPTY_NAME>>;

		// Token: 0x0400186C RID: 6252
		private Size <<EMPTY_NAME>>;

		// Token: 0x0400186D RID: 6253
		private bool <<EMPTY_NAME>>;

		// Token: 0x020003A3 RID: 931
		// (Invoke) Token: 0x06003B42 RID: 15170
		public delegate void oooOo__o0O(Control.ControlCollection A_0, O0__O00o0o A_1, int A_2, int A_3);
	}
}
