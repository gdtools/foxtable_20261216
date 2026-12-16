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
	// Token: 0x020000DA RID: 218
	[EditorBrowsable(EditorBrowsableState.Never)]
	[DesignerGenerated]
	public partial class O\u3000\u3000\u3000\u3002\u3000\u3002 : Form
	{
		// Token: 0x06000C44 RID: 3140 RVA: 0x00059353 File Offset: 0x00057553
		[DebuggerNonUserCode]
		protected virtual void <<EMPTY_NAME>>(bool A_0)
		{
			if (A_0 && this.OO___O_OO.0o0o. != null)
			{
				this.OO___O_OO.0o0o..Dispose();
			}
			base.Dispose(A_0);
		}

		// Token: 0x06000C45 RID: 3141 RVA: 0x00059374 File Offset: 0x00057574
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

		// Token: 0x06000C46 RID: 3142 RVA: 0x00059610 File Offset: 0x00057810
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.OO___O_OO.0o0o.;
		}

		// Token: 0x06000C47 RID: 3143 RVA: 0x00059618 File Offset: 0x00057818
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

		// Token: 0x06000C48 RID: 3144 RVA: 0x0005965B File Offset: 0x0005785B
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.O_0.O0Oo0Ooo.;
		}

		// Token: 0x06000C49 RID: 3145 RVA: 0x00059663 File Offset: 0x00057863
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			this.O_0.O0Oo0Ooo. = A_0;
		}

		// Token: 0x06000C4A RID: 3146 RVA: 0x0005966C File Offset: 0x0005786C
		[CompilerGenerated]
		internal virtual Label <<EMPTY_NAME>>()
		{
			return this.OO___O_OO.0o0o.;
		}

		// Token: 0x06000C4B RID: 3147 RVA: 0x00059674 File Offset: 0x00057874
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(Label A_0)
		{
			this.OO___O_OO.0o0o. = A_0;
		}

		// Token: 0x06000C4C RID: 3148 RVA: 0x0005967D File Offset: 0x0005787D
		[CompilerGenerated]
		public virtual C1TextBox <<EMPTY_NAME>>()
		{
			return this.OO___O_OO.0o0o.;
		}

		// Token: 0x06000C4D RID: 3149 RVA: 0x00059685 File Offset: 0x00057885
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		public virtual void <<EMPTY_NAME>>(C1TextBox A_0)
		{
			this.OO___O_OO.0o0o. = A_0;
		}

		// Token: 0x06000C4E RID: 3150 RVA: 0x00059690 File Offset: 0x00057890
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

		// Token: 0x06000C4F RID: 3151 RVA: 0x000596C8 File Offset: 0x000578C8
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

		// Token: 0x06000C50 RID: 3152 RVA: 0x00059700 File Offset: 0x00057900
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

		// Token: 0x06000C51 RID: 3153 RVA: 0x00059768 File Offset: 0x00057968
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

		// Token: 0x06000C52 RID: 3154 RVA: 0x000597CC File Offset: 0x000579CC
		private void <<EMPTY_NAME>>(object A_0, FormClosedEventArgs A_1)
		{
			Main.O0.oOO00..O.O_____00.(base.Controls);
		}

		// Token: 0x06000C53 RID: 3155 RVA: 0x000597DE File Offset: 0x000579DE
		public string <<EMPTY_NAME>>()
		{
			return this.OO___O_OO.0o0o.;
		}

		// Token: 0x1700020C RID: 524
		// (get) Token: 0x06000C54 RID: 3156 RVA: 0x000597E6 File Offset: 0x000579E6
		// (set) Token: 0x06000C55 RID: 3157 RVA: 0x000597F3 File Offset: 0x000579F3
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

		// Token: 0x040004B5 RID: 1205
		private IContainer <<EMPTY_NAME>>;

		// Token: 0x040004B6 RID: 1206
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x040004B7 RID: 1207
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x040004B8 RID: 1208
		[CompilerGenerated]
		private Label <<EMPTY_NAME>>;

		// Token: 0x040004B9 RID: 1209
		[CompilerGenerated]
		private C1TextBox <<EMPTY_NAME>>;

		// Token: 0x040004BA RID: 1210
		[CompilerGenerated]
		private O\u3000\u3000\u3000\u3002\u3000\u3002.oooOO <<EMPTY_NAME>>;

		// Token: 0x040004BB RID: 1211
		private string <<EMPTY_NAME>>;

		// Token: 0x040004BC RID: 1212
		internal TreeNode <<EMPTY_NAME>>;

		// Token: 0x020000DB RID: 219
		// (Invoke) Token: 0x06000C59 RID: 3161
		public delegate void oooOO(O\u3000\u3000\u3000\u3002\u3000\u3002 A_0, ValidateInputTextEventArgs A_1);
	}
}
