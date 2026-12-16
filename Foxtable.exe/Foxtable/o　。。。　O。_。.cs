using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using C1.Win.C1Input;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x02000064 RID: 100
	[DesignerGenerated]
	internal partial class o\u3000\u3002\u3002\u3002\u3000O\u3002_\u3002\u3000 : Form
	{
		// Token: 0x0600036B RID: 875 RVA: 0x0000C5E0 File Offset: 0x0000A7E0
		[DebuggerNonUserCode]
		protected virtual void <<EMPTY_NAME>>(bool A_0)
		{
			try
			{
				if (A_0 && this.oOO.00_00. != null)
				{
					this.oOO.00_00..Dispose();
				}
			}
			finally
			{
				base.Dispose(A_0);
			}
		}

		// Token: 0x0600036C RID: 876 RVA: 0x0000C620 File Offset: 0x0000A820
		[DebuggerStepThrough]
		private void <<EMPTY_NAME>>()
		{
			this.oOO.00_00.(new C1Button());
			this.O.O_O0.(new C1Button());
			this.oOO.00_00.(new O__OO_OOO_());
			((ISupportInitialize)this.O.O_O0.()).BeginInit();
			((ISupportInitialize)this.ooooo_o.oO.()).BeginInit();
			base.SuspendLayout();
			this.O.O_O0.().Anchor = AnchorStyles.Bottom;
			this.O.O_O0.().DialogResult = DialogResult.Cancel;
			this.O.O_O0.().Location = new Point(259, 244);
			this.O.O_O0.().Name = "btnCancel";
			this.O.O_O0.().Size = new Size(75, 24);
			this.O.O_O0.().TabIndex = 2;
			this.O.O_O0.().Text = "取消";
			this.O.O_O0.().UseVisualStyleBackColor = true;
			this.ooooo_o.oO.().Anchor = AnchorStyles.Bottom;
			this.ooooo_o.oO.().DialogResult = DialogResult.OK;
			this.ooooo_o.oO.().Location = new Point(167, 244);
			this.ooooo_o.oO.().Name = "btnAccept";
			this.ooooo_o.oO.().Size = new Size(75, 24);
			this.ooooo_o.oO.().TabIndex = 1;
			this.ooooo_o.oO.().Text = "确定";
			this.ooooo_o.oO.().UseVisualStyleBackColor = true;
			this.ooooo_o.oO.().Anchor = (AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right);
			this.ooooo_o.oO.().Location = new Point(12, 12);
			this.ooooo_o.oO.().Name = "txtSQL";
			this.ooooo_o.oO.().Size = new Size(477, 214);
			this.ooooo_o.oO.().TabIndex = 0;
			base.AutoScaleDimensions = new SizeF(6f, 12f);
			base.AutoScaleMode = AutoScaleMode.Font;
			base.ClientSize = new Size(501, 281);
			base.Controls.Add(this.ooooo_o.oO.());
			base.Controls.Add(this.O.O_O0.());
			base.Controls.Add(this.ooooo_o.oO.());
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = "o.....O0.";
			base.ShowIcon = false;
			base.ShowInTaskbar = false;
			base.StartPosition = FormStartPosition.CenterParent;
			this.Text = "属性";
			((ISupportInitialize)this.O.O_O0.()).EndInit();
			((ISupportInitialize)this.ooooo_o.oO.()).EndInit();
			base.ResumeLayout(false);
		}

		// Token: 0x0600036D RID: 877 RVA: 0x0000C877 File Offset: 0x0000AA77
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.oOO.00_00.;
		}

		// Token: 0x0600036E RID: 878 RVA: 0x0000C87F File Offset: 0x0000AA7F
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			this.oOO.00_00. = A_0;
		}

		// Token: 0x0600036F RID: 879 RVA: 0x0000C888 File Offset: 0x0000AA88
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.OO0_oO_o.o.;
		}

		// Token: 0x06000370 RID: 880 RVA: 0x0000C890 File Offset: 0x0000AA90
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			this.OO0_oO_o.o. = A_0;
		}

		// Token: 0x06000371 RID: 881 RVA: 0x0000C899 File Offset: 0x0000AA99
		[CompilerGenerated]
		internal virtual O__OO_OOO_ <<EMPTY_NAME>>()
		{
			return this.oOO.00_00.;
		}

		// Token: 0x06000372 RID: 882 RVA: 0x0000C8A1 File Offset: 0x0000AAA1
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(O__OO_OOO_ A_0)
		{
			this.oOO.00_00. = A_0;
		}

		// Token: 0x06000373 RID: 883 RVA: 0x0000C8AA File Offset: 0x0000AAAA
		public o\u3000\u3002\u3002\u3002\u3000O\u3002_\u3002\u3000()
		{
			base.Closed += this.ooooo_o.oO.;
			this.ooooo_o.oO.();
			this.ooooo_o.oO.().O0o_.00_.();
			Main.O0.oOO00..O_00_ooO_o_.O.(base.Controls, "(default)");
		}

		// Token: 0x06000374 RID: 884 RVA: 0x0000C8EA File Offset: 0x0000AAEA
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			Main.O0.oOO00..O.O_____00.(base.Controls);
		}

		// Token: 0x040000AE RID: 174
		private IContainer <<EMPTY_NAME>>;

		// Token: 0x040000AF RID: 175
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x040000B0 RID: 176
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x040000B1 RID: 177
		[CompilerGenerated]
		private O__OO_OOO_ <<EMPTY_NAME>>;
	}
}
