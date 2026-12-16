using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Windows.Forms;
using Foxtable.My.Resources;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x02000095 RID: 149
	[DesignerGenerated]
	internal class O00o_o : UserControl
	{
		// Token: 0x060005C4 RID: 1476 RVA: 0x0002EE4C File Offset: 0x0002D04C
		[DebuggerNonUserCode]
		protected override void Dispose(bool disposing)
		{
			try
			{
				if (disposing && this.OoO_00Oo__o.OO. != null)
				{
					this.OoO_00Oo__o.OO..Dispose();
				}
			}
			finally
			{
				base.Dispose(disposing);
			}
		}

		// Token: 0x060005C5 RID: 1477 RVA: 0x0002EE8C File Offset: 0x0002D08C
		[DebuggerStepThrough]
		private void <<EMPTY_NAME>>()
		{
			this.OoO_00Oo__o.OO. = new Container();
			this.OOOOO_0_.o__.(new Label());
			this.O0._00__OoOo_0.(new Label());
			this.OOOOO_0_.o__.(new TextBox());
			this.OOOOO_0_.o__.(new System.Windows.Forms.Timer(this.OoO_00Oo__o.OO.));
			this.OO0o0O.0oO.(new Label());
			base.SuspendLayout();
			this.o0O_O._.().BackColor = Color.Transparent;
			this.o0O_O._.().Dock = DockStyle.Left;
			this.o0O_O._.().Image = a.o__oo0__o00._.();
			this.o0O_O._.().Location = new Point(0, 0);
			this.o0O_O._.().Name = "_lblIcon";
			this.o0O_O._.().Size = new Size(24, 24);
			this.o0O_O._.().TabIndex = 1;
			this.o_OO.Ooo0o_oO0.().BackColor = Color.Transparent;
			this.o_OO.Ooo0o_oO0.().Dock = DockStyle.Right;
			this.o_OO.Ooo0o_oO0.().Image = a.oo.0_o00___.();
			this.o_OO.Ooo0o_oO0.().Location = new Point(106, 0);
			this.o_OO.Ooo0o_oO0.().Name = "_lblClear";
			this.o_OO.Ooo0o_oO0.().Size = new Size(22, 24);
			this.o_OO.Ooo0o_oO0.().TabIndex = 3;
			this.o0O_O._.().BorderStyle = BorderStyle.None;
			this.o0O_O._.().Location = new Point(27, 0);
			this.o0O_O._.().Name = "_txtSearch";
			this.o0O_O._.().Size = new Size(86, 14);
			this.o0O_O._.().TabIndex = 0;
			this.o0O_O._.().Interval = 500;
			this.o_o.o_Oo0__.().AutoSize = true;
			this.o_o.o_Oo0__.().BackColor = Color.Transparent;
			this.o_o.o_Oo0__.().ForeColor = SystemColors.ControlDark;
			this.o_o.o_Oo0__.().Location = new Point(44, 5);
			this.o_o.o_Oo0__.().Name = "_lblWatermark";
			this.o_o.o_Oo0__.().Size = new Size(47, 12);
			this.o_o.o_Oo0__.().TabIndex = 2;
			this.o_o.o_Oo0__.().Text = "查找...";
			base.AutoScaleDimensions = new SizeF(6f, 12f);
			base.AutoScaleMode = AutoScaleMode.Font;
			base.Controls.Add(this.o_o.o_Oo0__.());
			base.Controls.Add(this.o0O_O._.());
			base.Controls.Add(this.o_OO.Ooo0o_oO0.());
			base.Controls.Add(this.o0O_O._.());
			base.Name = "Search.Box";
			base.Size = new Size(128, 24);
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		// Token: 0x060005C6 RID: 1478 RVA: 0x0002F12C File Offset: 0x0002D32C
		[CompilerGenerated]
		internal virtual Label <<EMPTY_NAME>>()
		{
			return this.OoO_00Oo__o.OO.;
		}

		// Token: 0x060005C7 RID: 1479 RVA: 0x0002F134 File Offset: 0x0002D334
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(Label A_0)
		{
			EventHandler value = new EventHandler(this.oooo0.ooOo00.);
			Label ooO_00Oo__o.OO. = this.OoO_00Oo__o.OO.;
			if (ooO_00Oo__o.OO. != null)
			{
				ooO_00Oo__o.OO..Click -= value;
			}
			this.OoO_00Oo__o.OO. = A_0;
			ooO_00Oo__o.OO. = this.OoO_00Oo__o.OO.;
			if (ooO_00Oo__o.OO. != null)
			{
				ooO_00Oo__o.OO..Click += value;
			}
		}

		// Token: 0x060005C8 RID: 1480 RVA: 0x0002F177 File Offset: 0x0002D377
		[CompilerGenerated]
		internal virtual Label <<EMPTY_NAME>>()
		{
			return this.O0.__00oo_oo.;
		}

		// Token: 0x060005C9 RID: 1481 RVA: 0x0002F180 File Offset: 0x0002D380
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(Label A_0)
		{
			EventHandler value = new EventHandler(this.O.oO0_0_.);
			Label o0.__00oo_oo. = this.O0.__00oo_oo.;
			if (o0.__00oo_oo. != null)
			{
				o0.__00oo_oo..Click -= value;
			}
			this.O0.__00oo_oo. = A_0;
			o0.__00oo_oo. = this.O0.__00oo_oo.;
			if (o0.__00oo_oo. != null)
			{
				o0.__00oo_oo..Click += value;
			}
		}

		// Token: 0x060005CA RID: 1482 RVA: 0x0002F1C3 File Offset: 0x0002D3C3
		[CompilerGenerated]
		internal virtual TextBox <<EMPTY_NAME>>()
		{
			return this.OoO_00Oo__o.OO.;
		}

		// Token: 0x060005CB RID: 1483 RVA: 0x0002F1CC File Offset: 0x0002D3CC
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(TextBox A_0)
		{
			EventHandler value = new EventHandler(this.oo00oOo_o.o.);
			EventHandler value2 = new EventHandler(this.O.0o00O0_0OO0_.);
			EventHandler value3 = new EventHandler(this.o0O__O__OO.O0O.);
			TextBox ooO_00Oo__o.OO. = this.OoO_00Oo__o.OO.;
			if (ooO_00Oo__o.OO. != null)
			{
				ooO_00Oo__o.OO..TextChanged -= value;
				ooO_00Oo__o.OO..Enter -= value2;
				ooO_00Oo__o.OO..Leave -= value3;
			}
			this.OoO_00Oo__o.OO. = A_0;
			ooO_00Oo__o.OO. = this.OoO_00Oo__o.OO.;
			if (ooO_00Oo__o.OO. != null)
			{
				ooO_00Oo__o.OO..TextChanged += value;
				ooO_00Oo__o.OO..Enter += value2;
				ooO_00Oo__o.OO..Leave += value3;
			}
		}

		// Token: 0x060005CC RID: 1484 RVA: 0x0002F245 File Offset: 0x0002D445
		[CompilerGenerated]
		internal virtual System.Windows.Forms.Timer <<EMPTY_NAME>>()
		{
			return this.OoO_00Oo__o.OO.;
		}

		// Token: 0x060005CD RID: 1485 RVA: 0x0002F250 File Offset: 0x0002D450
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(System.Windows.Forms.Timer A_0)
		{
			EventHandler value = new EventHandler(this.o._OO___O_o.);
			System.Windows.Forms.Timer ooO_00Oo__o.OO. = this.OoO_00Oo__o.OO.;
			if (ooO_00Oo__o.OO. != null)
			{
				ooO_00Oo__o.OO..Tick -= value;
			}
			this.OoO_00Oo__o.OO. = A_0;
			ooO_00Oo__o.OO. = this.OoO_00Oo__o.OO.;
			if (ooO_00Oo__o.OO. != null)
			{
				ooO_00Oo__o.OO..Tick += value;
			}
		}

		// Token: 0x060005CE RID: 1486 RVA: 0x0002F293 File Offset: 0x0002D493
		[CompilerGenerated]
		internal virtual Label <<EMPTY_NAME>>()
		{
			return this.O_0O0__0O.0.;
		}

		// Token: 0x060005CF RID: 1487 RVA: 0x0002F29C File Offset: 0x0002D49C
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(Label A_0)
		{
			EventHandler value = new EventHandler(this.oo0o_oo.oo.);
			Label o_0O0__0O.0. = this.O_0O0__0O.0.;
			if (o_0O0__0O.0. != null)
			{
				o_0O0__0O.0..Click -= value;
			}
			this.O_0O0__0O.0. = A_0;
			o_0O0__0O.0. = this.O_0O0__0O.0.;
			if (o_0O0__0O.0. != null)
			{
				o_0O0__0O.0..Click += value;
			}
		}

		// Token: 0x060005D0 RID: 1488 RVA: 0x0002F2DF File Offset: 0x0002D4DF
		public O00o_o()
		{
			this.o0O_O._.();
			this.o0O_O._.().Image = OO_00oOO.GetImage("findn.ico");
			this.o_OO.Ooo0o_oO0.().Image = OO_00oOO.GetImage("deleten.ico");
		}

		// Token: 0x060005D1 RID: 1489 RVA: 0x0002F318 File Offset: 0x0002D518
		[CompilerGenerated]
		public void <<EMPTY_NAME>>(EventHandler A_0)
		{
			EventHandler eventHandler = this.OoO_00Oo__o.OO.;
			EventHandler eventHandler2;
			do
			{
				eventHandler2 = eventHandler;
				EventHandler value = (EventHandler)Delegate.Combine(eventHandler2, A_0);
				eventHandler = Interlocked.CompareExchange<EventHandler>(ref this.OoO_00Oo__o.OO., value, eventHandler2);
			}
			while (eventHandler != eventHandler2);
		}

		// Token: 0x060005D2 RID: 1490 RVA: 0x0002F350 File Offset: 0x0002D550
		[CompilerGenerated]
		public void <<EMPTY_NAME>>(EventHandler A_0)
		{
			EventHandler eventHandler = this.OoO_00Oo__o.OO.;
			EventHandler eventHandler2;
			do
			{
				eventHandler2 = eventHandler;
				EventHandler value = (EventHandler)Delegate.Remove(eventHandler2, A_0);
				eventHandler = Interlocked.CompareExchange<EventHandler>(ref this.OoO_00Oo__o.OO., value, eventHandler2);
			}
			while (eventHandler != eventHandler2);
		}

		// Token: 0x060005D3 RID: 1491 RVA: 0x0002F388 File Offset: 0x0002D588
		[CompilerGenerated]
		public void <<EMPTY_NAME>>(EventHandler A_0)
		{
			EventHandler eventHandler = this.O0.__00oo_oo.;
			EventHandler eventHandler2;
			do
			{
				eventHandler2 = eventHandler;
				EventHandler value = (EventHandler)Delegate.Combine(eventHandler2, A_0);
				eventHandler = Interlocked.CompareExchange<EventHandler>(ref this.O0.__00oo_oo., value, eventHandler2);
			}
			while (eventHandler != eventHandler2);
		}

		// Token: 0x060005D4 RID: 1492 RVA: 0x0002F3C0 File Offset: 0x0002D5C0
		[CompilerGenerated]
		public void <<EMPTY_NAME>>(EventHandler A_0)
		{
			EventHandler eventHandler = this.O0.__00oo_oo.;
			EventHandler eventHandler2;
			do
			{
				eventHandler2 = eventHandler;
				EventHandler value = (EventHandler)Delegate.Remove(eventHandler2, A_0);
				eventHandler = Interlocked.CompareExchange<EventHandler>(ref this.O0.__00oo_oo., value, eventHandler2);
			}
			while (eventHandler != eventHandler2);
		}

		// Token: 0x060005D5 RID: 1493 RVA: 0x0002F3F8 File Offset: 0x0002D5F8
		public virtual void <<EMPTY_NAME>>(EventArgs A_0)
		{
			EventHandler ooO_00Oo__o.OO. = this.OoO_00Oo__o.OO.;
			if (ooO_00Oo__o.OO. != null)
			{
				ooO_00Oo__o.OO.(this, A_0);
			}
		}

		// Token: 0x060005D6 RID: 1494 RVA: 0x0002F418 File Offset: 0x0002D618
		public virtual void <<EMPTY_NAME>>(EventArgs A_0)
		{
			EventHandler o0.__00oo_oo. = this.O0.__00oo_oo.;
			if (o0.__00oo_oo. != null)
			{
				o0.__00oo_oo.(this, A_0);
			}
		}

		// Token: 0x1700013A RID: 314
		// (get) Token: 0x060005D7 RID: 1495 RVA: 0x0002F437 File Offset: 0x0002D637
		// (set) Token: 0x060005D8 RID: 1496 RVA: 0x0002F444 File Offset: 0x0002D644
		public virtual string Text
		{
			get
			{
				return this.o0O_O._.().Text;
			}
			set
			{
				this.o0O_O._.().Text = value;
			}
		}

		// Token: 0x060005D9 RID: 1497 RVA: 0x0002F452 File Offset: 0x0002D652
		public int <<EMPTY_NAME>>()
		{
			return this.o0O_O._.().Interval;
		}

		// Token: 0x060005DA RID: 1498 RVA: 0x0002F45F File Offset: 0x0002D65F
		public void <<EMPTY_NAME>>(int A_0)
		{
			this.o0O_O._.().Interval = A_0;
		}

		// Token: 0x060005DB RID: 1499 RVA: 0x0002F470 File Offset: 0x0002D670
		protected override void OnPaintBackground(PaintEventArgs e)
		{
			base.OnPaintBackground(e);
			Rectangle clientRectangle = base.ClientRectangle;
			clientRectangle.Inflate(-1, -1);
			e.Graphics.SmoothingMode = SmoothingMode.HighQuality;
			O00o_o.o0O_O._.(e.Graphics, SystemPens.ControlDark, SystemBrushes.Window, clientRectangle);
		}

		// Token: 0x060005DC RID: 1500 RVA: 0x0002F4B8 File Offset: 0x0002D6B8
		protected override void OnLayout(LayoutEventArgs e)
		{
			base.OnLayout(e);
			int height = base.ClientSize.Height;
			int width = base.ClientSize.Width - this.o0O_O._.().Width - this.o_OO.Ooo0o_oO0.().Width;
			this.o_o.o_Oo0__.().Bounds = new Rectangle(this.o0O_O._.().Width, (int)Math.Round((double)(height - this.o_o.o_Oo0__.().Height) / 2.0 + 2.0), width, this.o_o.o_Oo0__.().Height);
			this.o0O_O._.().Bounds = new Rectangle(this.o0O_O._.().Width, (int)Math.Round((double)(height - this.o0O_O._.().Height) / 2.0 + 1.0), width, this.o0O_O._.().Height);
		}

		// Token: 0x060005DD RID: 1501 RVA: 0x0002F5A0 File Offset: 0x0002D7A0
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			this.o_OO.Ooo0o_oO0.().Visible = (this.o0O_O._.().Text.Length > 0);
			this.o0O_O._.().Stop();
			this.o0O_O._.().Start();
		}

		// Token: 0x060005DE RID: 1502 RVA: 0x0002F5D6 File Offset: 0x0002D7D6
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			this.o0O_O._.().Stop();
			this.OO0o0O.0oO.(EventArgs.Empty);
		}

		// Token: 0x060005DF RID: 1503 RVA: 0x0002F5EE File Offset: 0x0002D7EE
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			this.o0O_O._.().Text = string.Empty;
			this.o0O_O._.().Stop();
			this.OO0o0O.0oO.(EventArgs.Empty);
		}

		// Token: 0x060005E0 RID: 1504 RVA: 0x0002F616 File Offset: 0x0002D816
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			this.o0O_O._.().Focus();
		}

		// Token: 0x060005E1 RID: 1505 RVA: 0x0002F624 File Offset: 0x0002D824
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			this.o_o.o_Oo0__.().Visible = false;
		}

		// Token: 0x060005E2 RID: 1506 RVA: 0x0002F632 File Offset: 0x0002D832
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			this.o_o.o_Oo0__.().Visible = (this.o0O_O._.().Text.Length == 0);
		}

		// Token: 0x060005E3 RID: 1507 RVA: 0x0002F654 File Offset: 0x0002D854
		private static void <<EMPTY_NAME>>(Graphics A_0, Pen A_1, Brush A_2, Rectangle A_3)
		{
			Rectangle rectangle = A_3;
			rectangle.Width = Math.Min(A_3.Height, (int)Math.Round((double)A_3.Width / 3.0));
			Rectangle rect = rectangle;
			rect.X = A_3.Right - rectangle.Width;
			A_3.X += A_3.Height;
			A_3.Width -= 2 * A_3.Height;
			GraphicsPath graphicsPath = new GraphicsPath();
			graphicsPath.AddLine(A_3.X, A_3.Y, A_3.Right, A_3.Y);
			graphicsPath.AddArc(rect, 270f, 180f);
			graphicsPath.AddLine(A_3.Right, A_3.Bottom, A_3.X, A_3.Bottom);
			graphicsPath.AddArc(rectangle, 90f, 180f);
			graphicsPath.CloseFigure();
			if (A_2 != null)
			{
				A_0.FillPath(A_2, graphicsPath);
			}
			if (A_1 != null)
			{
				A_0.DrawPath(A_1, graphicsPath);
			}
			graphicsPath.Dispose();
		}

		// Token: 0x060005E4 RID: 1508 RVA: 0x0002F762 File Offset: 0x0002D962
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			this.o0O_O._.(EventArgs.Empty);
		}

		// Token: 0x04000178 RID: 376
		private IContainer <<EMPTY_NAME>>;

		// Token: 0x04000179 RID: 377
		[CompilerGenerated]
		private Label <<EMPTY_NAME>>;

		// Token: 0x0400017A RID: 378
		[CompilerGenerated]
		private Label <<EMPTY_NAME>>;

		// Token: 0x0400017B RID: 379
		[CompilerGenerated]
		private TextBox <<EMPTY_NAME>>;

		// Token: 0x0400017C RID: 380
		[CompilerGenerated]
		private System.Windows.Forms.Timer <<EMPTY_NAME>>;

		// Token: 0x0400017D RID: 381
		[CompilerGenerated]
		private Label <<EMPTY_NAME>>;

		// Token: 0x0400017E RID: 382
		[CompilerGenerated]
		private EventHandler <<EMPTY_NAME>>;

		// Token: 0x0400017F RID: 383
		[CompilerGenerated]
		private EventHandler <<EMPTY_NAME>>;
	}
}
