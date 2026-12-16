using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Windows.Forms;
using C1.Win.C1Input;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x020000E7 RID: 231
	[DesignerGenerated]
	[EditorBrowsable(EditorBrowsableState.Never)]
	public partial class O\u3000\u3000\u3000\u3002\u3000\u3002 : Form
	{
		// Token: 0x06000D4A RID: 3402 RVA: 0x0006E787 File Offset: 0x0006C987
		[DebuggerNonUserCode]
		protected virtual void <<EMPTY_NAME>>(bool A_0)
		{
			if (A_0 && this.OO___O_OO.0o0o. != null)
			{
				this.OO___O_OO.0o0o..Dispose();
			}
			base.Dispose(A_0);
		}

		// Token: 0x06000D4B RID: 3403 RVA: 0x0006E7A8 File Offset: 0x0006C9A8
		[DebuggerStepThrough]
		private void <<EMPTY_NAME>>()
		{
			this.oO0.0_OoooO.(new C1TextBox());
			this.OOo.Ooo__O0o.(new C1Button());
			this.oO0.0_OoooO.(new C1Button());
			this.oO0.0_OoooO.(new Label());
			base.SuspendLayout();
			this.oO0.0_OoooO.().Anchor = (AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right);
			this.oO0.0_OoooO.().Location = new Point(12, 77);
			this.oO0.0_OoooO.().Name = "TextBox1";
			this.oO0.0_OoooO.().Size = new Size(399, 21);
			this.oO0.0_OoooO.().TabIndex = 1;
			this.OO___.0.().Anchor = (AnchorStyles.Top | AnchorStyles.Right);
			this.OO___.0.().Location = new Point(336, 13);
			this.OO___.0.().Name = "btnAccept";
			this.OO___.0.().Size = new Size(75, 23);
			this.OO___.0.().TabIndex = 2;
			this.OO___.0.().Text = "确定";
			this.OO___.0.().UseVisualStyleBackColor = true;
			this.oo_O.O.().Anchor = (AnchorStyles.Top | AnchorStyles.Right);
			this.oo_O.O.().DialogResult = DialogResult.Cancel;
			this.oo_O.O.().Location = new Point(336, 42);
			this.oo_O.O.().Name = "btnCancel";
			this.oo_O.O.().Size = new Size(75, 23);
			this.oo_O.O.().TabIndex = 3;
			this.oo_O.O.().Text = "取消";
			this.oo_O.O.().UseVisualStyleBackColor = true;
			this.OO___.0.().AutoSize = true;
			this.OO___.0.().Location = new Point(12, 23);
			this.OO___.0.().Name = "Label1";
			this.OO___.0.().Size = new Size(41, 12);
			this.OO___.0.().TabIndex = 4;
			this.OO___.0.().Text = "Label1";
			base.AutoScaleDimensions = new SizeF(6f, 12f);
			base.AutoScaleMode = AutoScaleMode.Font;
			base.CancelButton = this.oo_O.O.();
			base.ClientSize = new Size(424, 110);
			base.Controls.Add(this.OO___.0.());
			base.Controls.Add(this.oo_O.O.());
			base.Controls.Add(this.OO___.0.());
			base.Controls.Add(this.oO0.0_OoooO.());
			base.FormBorderStyle = FormBorderStyle.FixedDialog;
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = "Tables";
			base.StartPosition = FormStartPosition.CenterScreen;
			this.Text = "frmInputText";
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		// Token: 0x06000D4C RID: 3404 RVA: 0x0006EA44 File Offset: 0x0006CC44
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.OO___O_OO.0o0o.;
		}

		// Token: 0x06000D4D RID: 3405 RVA: 0x0006EA4C File Offset: 0x0006CC4C
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.OO___.0.);
			C1Button oo___O_OO.0o0o. = this.OO___O_OO.0o0o.;
			if (oo___O_OO.0o0o. != null)
			{
				oo___O_OO.0o0o..Click -= value;
			}
			this.OO___O_OO.0o0o. = A_0;
			oo___O_OO.0o0o. = this.OO___O_OO.0o0o.;
			if (oo___O_OO.0o0o. != null)
			{
				oo___O_OO.0o0o..Click += value;
			}
		}

		// Token: 0x06000D4E RID: 3406 RVA: 0x0006EA8F File Offset: 0x0006CC8F
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.O_0.O0Oo0Ooo.;
		}

		// Token: 0x06000D4F RID: 3407 RVA: 0x0006EA97 File Offset: 0x0006CC97
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			this.O_0.O0Oo0Ooo. = A_0;
		}

		// Token: 0x06000D50 RID: 3408 RVA: 0x0006EAA0 File Offset: 0x0006CCA0
		[CompilerGenerated]
		internal virtual Label <<EMPTY_NAME>>()
		{
			return this.OO___O_OO.0o0o.;
		}

		// Token: 0x06000D51 RID: 3409 RVA: 0x0006EAA8 File Offset: 0x0006CCA8
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(Label A_0)
		{
			this.OO___O_OO.0o0o. = A_0;
		}

		// Token: 0x06000D52 RID: 3410 RVA: 0x0006EAB1 File Offset: 0x0006CCB1
		[CompilerGenerated]
		public virtual C1TextBox <<EMPTY_NAME>>()
		{
			return this.OO___O_OO.0o0o.;
		}

		// Token: 0x06000D53 RID: 3411 RVA: 0x0006EAB9 File Offset: 0x0006CCB9
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		public virtual void <<EMPTY_NAME>>(C1TextBox A_0)
		{
			this.OO___O_OO.0o0o. = A_0;
		}

		// Token: 0x06000D54 RID: 3412 RVA: 0x0006EAC4 File Offset: 0x0006CCC4
		[CompilerGenerated]
		public void <<EMPTY_NAME>>(O\u3000\u3000\u3000\u3002\u3000\u3002.oooOO A_0)
		{
			O\u3000\u3000\u3000\u3002\u3000\u3002.oooOO oooOO = this.OO___O_OO.0o0o.;
			O\u3000\u3000\u3000\u3002\u3000\u3002.oooOO oooOO2;
			do
			{
				oooOO2 = oooOO;
				O\u3000\u3000\u3000\u3002\u3000\u3002.oooOO value = (O\u3000\u3000\u3000\u3002\u3000\u3002.oooOO)Delegate.Combine(oooOO2, A_0);
				oooOO = Interlocked.CompareExchange<O\u3000\u3000\u3000\u3002\u3000\u3002.oooOO>(ref this.OO___O_OO.0o0o., value, oooOO2);
			}
			while (oooOO != oooOO2);
		}

		// Token: 0x06000D55 RID: 3413 RVA: 0x0006EAFC File Offset: 0x0006CCFC
		[CompilerGenerated]
		public void <<EMPTY_NAME>>(O\u3000\u3000\u3000\u3002\u3000\u3002.oooOO A_0)
		{
			O\u3000\u3000\u3000\u3002\u3000\u3002.oooOO oooOO = this.OO___O_OO.0o0o.;
			O\u3000\u3000\u3000\u3002\u3000\u3002.oooOO oooOO2;
			do
			{
				oooOO2 = oooOO;
				O\u3000\u3000\u3000\u3002\u3000\u3002.oooOO value = (O\u3000\u3000\u3000\u3002\u3000\u3002.oooOO)Delegate.Remove(oooOO2, A_0);
				oooOO = Interlocked.CompareExchange<O\u3000\u3000\u3000\u3002\u3000\u3002.oooOO>(ref this.OO___O_OO.0o0o., value, oooOO2);
			}
			while (oooOO != oooOO2);
		}

		// Token: 0x06000D56 RID: 3414 RVA: 0x0006EB34 File Offset: 0x0006CD34
		public O\u3000\u3000\u3000\u3002\u3000\u3002(string A_0, string A_1, string A_2)
		{
			base.FormClosed += this.OO___.0.;
			this.oO0.0_OoooO.();
			Main.O0.oOO00..O_00_ooO_o_.O.(base.Controls, "(default)");
			this.Text = A_0;
			this.OO___.0.().Text = A_1;
			this.oO0.0_OoooO.().Value = A_2;
			this.OO___O_OO.0o0o. = A_2;
		}

		// Token: 0x06000D57 RID: 3415 RVA: 0x0006EB9C File Offset: 0x0006CD9C
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			ValidateInputTextEventArgs validateInputTextEventArgs = new ValidateInputTextEventArgs(this, this.oO0.0_OoooO.().Text.Trim(), this.oO0.0_OoooO.());
			validateInputTextEventArgs.parentNode = this.OO___O_OO.0o0o.;
			O\u3000\u3000\u3000\u3002\u3000\u3002.oooOO oo___O_OO.0o0o. = this.OO___O_OO.0o0o.;
			if (oo___O_OO.0o0o. != null)
			{
				oo___O_OO.0o0o.(this, validateInputTextEventArgs);
			}
			if (validateInputTextEventArgs.Cancel)
			{
				this.oO0.0_OoooO.().Focus();
				return;
			}
			base.DialogResult = DialogResult.OK;
		}

		// Token: 0x06000D58 RID: 3416 RVA: 0x0006EC00 File Offset: 0x0006CE00
		private void <<EMPTY_NAME>>(object A_0, FormClosedEventArgs A_1)
		{
			Main.O0.oOO00..O.O_____00.(base.Controls);
		}

		// Token: 0x06000D59 RID: 3417 RVA: 0x0006EC12 File Offset: 0x0006CE12
		public string <<EMPTY_NAME>>()
		{
			return this.OO___O_OO.0o0o.;
		}

		// Token: 0x1700020D RID: 525
		// (get) Token: 0x06000D5A RID: 3418 RVA: 0x0006EC1A File Offset: 0x0006CE1A
		// (set) Token: 0x06000D5B RID: 3419 RVA: 0x0006EC27 File Offset: 0x0006CE27
		public string Value
		{
			get
			{
				return this.oO0.0_OoooO.().Text;
			}
			set
			{
				this.oO0.0_OoooO.().Value = this.Text;
			}
		}

		// Token: 0x04000529 RID: 1321
		private IContainer <<EMPTY_NAME>>;

		// Token: 0x0400052A RID: 1322
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x0400052B RID: 1323
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x0400052C RID: 1324
		[CompilerGenerated]
		private Label <<EMPTY_NAME>>;

		// Token: 0x0400052D RID: 1325
		[CompilerGenerated]
		private C1TextBox <<EMPTY_NAME>>;

		// Token: 0x0400052E RID: 1326
		[CompilerGenerated]
		private O\u3000\u3000\u3000\u3002\u3000\u3002.oooOO <<EMPTY_NAME>>;

		// Token: 0x0400052F RID: 1327
		private string <<EMPTY_NAME>>;

		// Token: 0x04000530 RID: 1328
		internal TreeNode <<EMPTY_NAME>>;

		// Token: 0x020000E8 RID: 232
		// (Invoke) Token: 0x06000D5F RID: 3423
		public delegate void oooOO(O\u3000\u3000\u3000\u3002\u3000\u3002 A_0, ValidateInputTextEventArgs A_1);
	}
}
