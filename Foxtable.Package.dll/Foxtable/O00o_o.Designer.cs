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
	// Token: 0x02000088 RID: 136
	[DesignerGenerated]
	internal class O00o_o : UserControl
	{
		// Token: 0x060004ED RID: 1261 RVA: 0x0001C360 File Offset: 0x0001A560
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

		// Token: 0x060004EE RID: 1262 RVA: 0x0001C3A0 File Offset: 0x0001A5A0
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

		// Token: 0x060004EF RID: 1263 RVA: 0x0001C640 File Offset: 0x0001A840
		[CompilerGenerated]
		internal virtual Label <<EMPTY_NAME>>()
		{
			return this.OoO_00Oo__o.OO.;
		}

		// Token: 0x060004F0 RID: 1264 RVA: 0x0001C648 File Offset: 0x0001A848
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

		// Token: 0x060004F1 RID: 1265 RVA: 0x0001C68B File Offset: 0x0001A88B
		[CompilerGenerated]
		internal virtual Label <<EMPTY_NAME>>()
		{
			return this.O0.__00oo_oo.;
		}

		// Token: 0x060004F2 RID: 1266 RVA: 0x0001C694 File Offset: 0x0001A894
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

		// Token: 0x060004F3 RID: 1267 RVA: 0x0001C6D7 File Offset: 0x0001A8D7
		[CompilerGenerated]
		internal virtual TextBox <<EMPTY_NAME>>()
		{
			return this.OoO_00Oo__o.OO.;
		}

		// Token: 0x060004F4 RID: 1268 RVA: 0x0001C6E0 File Offset: 0x0001A8E0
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

		// Token: 0x060004F5 RID: 1269 RVA: 0x0001C759 File Offset: 0x0001A959
		[CompilerGenerated]
		internal virtual System.Windows.Forms.Timer <<EMPTY_NAME>>()
		{
			return this.OoO_00Oo__o.OO.;
		}

		// Token: 0x060004F6 RID: 1270 RVA: 0x0001C764 File Offset: 0x0001A964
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

		// Token: 0x060004F7 RID: 1271 RVA: 0x0001C7A7 File Offset: 0x0001A9A7
		[CompilerGenerated]
		internal virtual Label <<EMPTY_NAME>>()
		{
			return this.O_0O0__0O.0.;
		}

		// Token: 0x060004F8 RID: 1272 RVA: 0x0001C7B0 File Offset: 0x0001A9B0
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

		// Token: 0x060004F9 RID: 1273 RVA: 0x0001C7F3 File Offset: 0x0001A9F3
		public O00o_o()
		{
			this.o0O_O._.();
			this.o0O_O._.().Image = OO_00oOO.GetImage("findn.ico");
			this.o_OO.Ooo0o_oO0.().Image = OO_00oOO.GetImage("deleten.ico");
		}

		// Token: 0x060004FA RID: 1274 RVA: 0x0001C82C File Offset: 0x0001AA2C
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

		// Token: 0x060004FB RID: 1275 RVA: 0x0001C864 File Offset: 0x0001AA64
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

		// Token: 0x060004FC RID: 1276 RVA: 0x0001C89C File Offset: 0x0001AA9C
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

		// Token: 0x060004FD RID: 1277 RVA: 0x0001C8D4 File Offset: 0x0001AAD4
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

		// Token: 0x060004FE RID: 1278 RVA: 0x0001C90C File Offset: 0x0001AB0C
		public virtual void <<EMPTY_NAME>>(EventArgs A_0)
		{
			EventHandler ooO_00Oo__o.OO. = this.OoO_00Oo__o.OO.;
			if (ooO_00Oo__o.OO. != null)
			{
				ooO_00Oo__o.OO.(this, A_0);
			}
		}

		// Token: 0x060004FF RID: 1279 RVA: 0x0001C92C File Offset: 0x0001AB2C
		public virtual void <<EMPTY_NAME>>(EventArgs A_0)
		{
			EventHandler o0.__00oo_oo. = this.O0.__00oo_oo.;
			if (o0.__00oo_oo. != null)
			{
				o0.__00oo_oo.(this, A_0);
			}
		}

		// Token: 0x17000139 RID: 313
		// (get) Token: 0x06000500 RID: 1280 RVA: 0x0001C94B File Offset: 0x0001AB4B
		// (set) Token: 0x06000501 RID: 1281 RVA: 0x0001C958 File Offset: 0x0001AB58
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

		// Token: 0x06000502 RID: 1282 RVA: 0x0001C966 File Offset: 0x0001AB66
		public int <<EMPTY_NAME>>()
		{
			return this.o0O_O._.().Interval;
		}

		// Token: 0x06000503 RID: 1283 RVA: 0x0001C973 File Offset: 0x0001AB73
		public void <<EMPTY_NAME>>(int A_0)
		{
			this.o0O_O._.().Interval = A_0;
		}

		// Token: 0x06000504 RID: 1284 RVA: 0x0001C984 File Offset: 0x0001AB84
		protected override void OnPaintBackground(PaintEventArgs e)
		{
			base.OnPaintBackground(e);
			Rectangle clientRectangle = base.ClientRectangle;
			clientRectangle.Inflate(-1, -1);
			e.Graphics.SmoothingMode = SmoothingMode.HighQuality;
			O00o_o.o0O_O._.(e.Graphics, SystemPens.ControlDark, SystemBrushes.Window, clientRectangle);
		}

		// Token: 0x06000505 RID: 1285 RVA: 0x0001C9CC File Offset: 0x0001ABCC
		protected override void OnLayout(LayoutEventArgs e)
		{
			base.OnLayout(e);
			int height = base.ClientSize.Height;
			int width = base.ClientSize.Width - this.o0O_O._.().Width - this.o_OO.Ooo0o_oO0.().Width;
			this.o_o.o_Oo0__.().Bounds = new Rectangle(this.o0O_O._.().Width, (int)Math.Round((double)(height - this.o_o.o_Oo0__.().Height) / 2.0 + 2.0), width, this.o_o.o_Oo0__.().Height);
			this.o0O_O._.().Bounds = new Rectangle(this.o0O_O._.().Width, (int)Math.Round((double)(height - this.o0O_O._.().Height) / 2.0 + 1.0), width, this.o0O_O._.().Height);
		}

		// Token: 0x06000506 RID: 1286 RVA: 0x0001CAB4 File Offset: 0x0001ACB4
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			this.o_OO.Ooo0o_oO0.().Visible = (this.o0O_O._.().Text.Length > 0);
			this.o0O_O._.().Stop();
			this.o0O_O._.().Start();
		}

		// Token: 0x06000507 RID: 1287 RVA: 0x0001CAEA File Offset: 0x0001ACEA
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			this.o0O_O._.().Stop();
			this.OO0o0O.0oO.(EventArgs.Empty);
		}

		// Token: 0x06000508 RID: 1288 RVA: 0x0001CB02 File Offset: 0x0001AD02
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			this.o0O_O._.().Text = string.Empty;
			this.o0O_O._.().Stop();
			this.OO0o0O.0oO.(EventArgs.Empty);
		}

		// Token: 0x06000509 RID: 1289 RVA: 0x0001CB2A File Offset: 0x0001AD2A
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			this.o0O_O._.().Focus();
		}

		// Token: 0x0600050A RID: 1290 RVA: 0x0001CB38 File Offset: 0x0001AD38
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			this.o_o.o_Oo0__.().Visible = false;
		}

		// Token: 0x0600050B RID: 1291 RVA: 0x0001CB46 File Offset: 0x0001AD46
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			this.o_o.o_Oo0__.().Visible = (this.o0O_O._.().Text.Length == 0);
		}

		// Token: 0x0600050C RID: 1292 RVA: 0x0001CB68 File Offset: 0x0001AD68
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

		// Token: 0x0600050D RID: 1293 RVA: 0x0001CC76 File Offset: 0x0001AE76
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			this.o0O_O._.(EventArgs.Empty);
		}

		// Token: 0x0400010D RID: 269
		private IContainer <<EMPTY_NAME>>;

		// Token: 0x0400010E RID: 270
		[CompilerGenerated]
		private Label <<EMPTY_NAME>>;

		// Token: 0x0400010F RID: 271
		[CompilerGenerated]
		private Label <<EMPTY_NAME>>;

		// Token: 0x04000110 RID: 272
		[CompilerGenerated]
		private TextBox <<EMPTY_NAME>>;

		// Token: 0x04000111 RID: 273
		[CompilerGenerated]
		private System.Windows.Forms.Timer <<EMPTY_NAME>>;

		// Token: 0x04000112 RID: 274
		[CompilerGenerated]
		private Label <<EMPTY_NAME>>;

		// Token: 0x04000113 RID: 275
		[CompilerGenerated]
		private EventHandler <<EMPTY_NAME>>;

		// Token: 0x04000114 RID: 276
		[CompilerGenerated]
		private EventHandler <<EMPTY_NAME>>;
	}
}
