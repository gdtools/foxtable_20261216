using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using C1.Win.C1Input;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x020004C8 RID: 1224
	[EditorBrowsable(EditorBrowsableState.Never)]
	[DesignerGenerated]
	public partial class O\u3000\u3002\u3002\u3002 : Form
	{
		// Token: 0x0600508F RID: 20623 RVA: 0x00239FC0 File Offset: 0x002381C0
		[DebuggerNonUserCode]
		protected virtual void <<EMPTY_NAME>>(bool A_0)
		{
			try
			{
				if (A_0 && this.o0o._oooO. != null)
				{
					this.o0o._oooO..Dispose();
				}
			}
			finally
			{
				base.Dispose(A_0);
			}
		}

		// Token: 0x06005090 RID: 20624 RVA: 0x0023A000 File Offset: 0x00238200
		[DebuggerStepThrough]
		private void <<EMPTY_NAME>>()
		{
			this.ooO0o00.o.(new C1Button());
			this.o0o._oooO.(new C1Button());
			base.SuspendLayout();
			this.ooO0o00.o.().Location = new Point(6, 5);
			this.ooO0o00.o.().Name = "btnSave";
			this.ooO0o00.o.().Size = new Size(147, 24);
			this.ooO0o00.o.().TabIndex = 0;
			this.ooO0o00.o.().Text = "保存菜单";
			this.ooO0o00.o.().UseVisualStyleBackColor = true;
			this.o0o._oooO.().Location = new Point(6, 35);
			this.o0o._oooO.().Name = "btnModify";
			this.o0o._oooO.().Size = new Size(147, 24);
			this.o0o._oooO.().TabIndex = 1;
			this.o0o._oooO.().Text = "修改菜单";
			this.o0o._oooO.().UseVisualStyleBackColor = true;
			base.AutoScaleDimensions = new SizeF(6f, 12f);
			base.AutoScaleMode = AutoScaleMode.Font;
			base.ClientSize = new Size(158, 68);
			base.ControlBox = false;
			base.Controls.Add(this.o0o._oooO.());
			base.Controls.Add(this.ooO0o00.o.());
			base.Location = new Point(500, 300);
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = "CurrentTable";
			base.StartPosition = FormStartPosition.Manual;
			this.Text = "菜单预览";
			base.ResumeLayout(false);
		}

		// Token: 0x06005091 RID: 20625 RVA: 0x0023A18A File Offset: 0x0023838A
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.o0o._oooO.;
		}

		// Token: 0x06005092 RID: 20626 RVA: 0x0023A194 File Offset: 0x00238394
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.O0o_._000O_.);
			C1Button c1Button = this.o0o._oooO.;
			if (c1Button != null)
			{
				c1Button.Click -= value;
			}
			this.o0o._oooO. = A_0;
			c1Button = this.o0o._oooO.;
			if (c1Button != null)
			{
				c1Button.Click += value;
			}
		}

		// Token: 0x06005093 RID: 20627 RVA: 0x0023A1D7 File Offset: 0x002383D7
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.ooO0o00.o.;
		}

		// Token: 0x06005094 RID: 20628 RVA: 0x0023A1E0 File Offset: 0x002383E0
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.OOo000_O_o0._.);
			C1Button c1Button = this.ooO0o00.o.;
			if (c1Button != null)
			{
				c1Button.Click -= value;
			}
			this.ooO0o00.o. = A_0;
			c1Button = this.ooO0o00.o.;
			if (c1Button != null)
			{
				c1Button.Click += value;
			}
		}

		// Token: 0x06005095 RID: 20629 RVA: 0x0023A224 File Offset: 0x00238424
		internal O\u3000\u3002\u3002\u3002(O\u3002\u3002\u3002\u3002\u3002\u3000\u3000\u3000\u3000 A_0)
		{
			base.Click += this.o.o0oO.;
			base.FormClosed += this.o.o0oO.;
			this.o0o._oooO.();
			this.o0o._oooO. = A_0;
			O00O0_oo_.O00O0O_0.0_oo. = this;
			Main.O0.oOO00..O_00_ooO_o_.O.(base.Controls, "(default)");
		}

		// Token: 0x06005096 RID: 20630 RVA: 0x0023A284 File Offset: 0x00238484
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			O00O0_oo_.O00O0O_0.0_oo. = null;
			Stack<O\u3002\u3000\u3002\u3000\u3002\u3000o\u3002\u3000> stack = new Stack<O\u3002\u3000\u3002\u3000\u3002\u3000o\u3002\u3000>();
			for (O\u3002\u3000\u3002\u3000\u3002\u3000o\u3002\u3000 o_u3002_u3000_u3002_u3000_u3002_u3000o_u3002_u = (O\u3002\u3000\u3002\u3000\u3002\u3000o\u3002\u3000)this.o0o._oooO..oOo0O.OO.; o_u3002_u3000_u3002_u3000_u3002_u3000o_u3002_u != null; o_u3002_u3000_u3002_u3000_u3002_u3000o_u3002_u = (O\u3002\u3000\u3002\u3000\u3002\u3000o\u3002\u3000)o_u3002_u3000_u3002_u3000_u3002_u3000o_u3002_u.OO_O__o.O.)
			{
				stack.Push(o_u3002_u3000_u3002_u3000_u3002_u3000o_u3002_u);
				if (o_u3002_u3000_u3002_u3000_u3002_u3000o_u3002_u.OO_O__o.O. == null)
				{
					break;
				}
			}
			this.o0o._oooO..oOo0O.OO. = null;
			try
			{
				foreach (O\u3002\u3000\u3002\u3000\u3002\u3000o\u3002\u3000 o_u3002_u3000_u3002_u3000_u3002_u3000o_u3002_u in stack)
				{
					o_u3002_u3000_u3002_u3000_u3002_u3000o_u3002_u.OO.ooOoOO0O0. = null;
					o_u3002_u3000_u3002_u3000_u3002_u3000o_u3002_u.OO_O__o.O. = null;
				}
			}
			finally
			{
				Stack<O\u3002\u3000\u3002\u3000\u3002\u3000o\u3002\u3000>.Enumerator enumerator;
				((IDisposable)enumerator).Dispose();
			}
			while (stack.Count != 0)
			{
				O\u3002\u3000\u3002\u3000\u3002\u3000o\u3002\u3000 o_u3002_u3000_u3002_u3000_u3002_u3000o_u3002_u = stack.Pop();
				o_u3002_u3000_u3002_u3000_u3002_u3000o_u3002_u.ooo.oO.();
				o_u3002_u3000_u3002_u3000_u3002_u3000o_u3002_u.Dispose();
			}
			this.o0o._oooO..OOO._OoOoOo.();
			this.o0o._oooO..Dispose();
			this.o0o._oooO. = null;
			base.Close();
		}

		// Token: 0x06005097 RID: 20631 RVA: 0x0023A364 File Offset: 0x00238564
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			O00O0_oo_.O00O0O_0.0_oo. = null;
			base.Hide();
			Main.O0.oOO00..O_00_ooO_o_.O.(this.o0o._oooO..Controls, "(default)");
			Main.O0.oOO00..O_00_ooO_o_.O.("Office2016Green", new object[]
			{
				this.o0o._oooO..oOo_O._.()
			});
			this.o0o._oooO..O_O.o. = true;
			this.o0o._oooO..ShowDialog();
			this.o0o._oooO. = null;
			base.Close();
		}

		// Token: 0x06005098 RID: 20632 RVA: 0x0023A3DF File Offset: 0x002385DF
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
		}

		// Token: 0x06005099 RID: 20633 RVA: 0x0023A3E1 File Offset: 0x002385E1
		private void <<EMPTY_NAME>>(object A_0, FormClosedEventArgs A_1)
		{
			Main.O0.oOO00..O.O_____00.(base.Controls);
		}

		// Token: 0x04002125 RID: 8485
		private IContainer <<EMPTY_NAME>>;

		// Token: 0x04002126 RID: 8486
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x04002127 RID: 8487
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x04002128 RID: 8488
		private O\u3002\u3002\u3002\u3002\u3002\u3000\u3000\u3000\u3000 <<EMPTY_NAME>>;
	}
}
