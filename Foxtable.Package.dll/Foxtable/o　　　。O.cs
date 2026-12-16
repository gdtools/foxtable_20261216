using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using C1.Win.C1Input;
using Foxtable.My.Resources;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x020000CA RID: 202
	[DesignerGenerated]
	[EditorBrowsable(EditorBrowsableState.Never)]
	internal partial class o\u3000\u3000\u3000\u3002O : Form
	{
		// Token: 0x0600091D RID: 2333 RVA: 0x0003F5B4 File Offset: 0x0003D7B4
		[DebuggerNonUserCode]
		protected virtual void <<EMPTY_NAME>>(bool A_0)
		{
			try
			{
				if (A_0 && this.O0.0o0O___0O_. != null)
				{
					this.O0.0o0O___0O_..Dispose();
				}
			}
			finally
			{
				base.Dispose(A_0);
			}
		}

		// Token: 0x0600091E RID: 2334 RVA: 0x0003F5F4 File Offset: 0x0003D7F4
		[DebuggerStepThrough]
		private void <<EMPTY_NAME>>()
		{
			this.O0.0o0O___0O_. = new Container();
			this.ooOo0_oO0.0oO_.(new C1Button());
			this.ooOo0_oO0.0oO_.(new Label());
			this.ooOo0_oO0.0oO_.(new TreeView());
			this.ooOo0_oO0.0oO_.(new ImageList(this.O0.0o0O___0O_.));
			((ISupportInitialize)this.O_o0.o_0O_.()).BeginInit();
			base.SuspendLayout();
			this.O_o0.o_0O_.().Location = new Point(337, 594);
			this.O_o0.o_0O_.().Name = "btnEncrypt";
			this.O_o0.o_0O_.().Size = new Size(95, 24);
			this.O_o0.o_0O_.().TabIndex = 1;
			this.O_o0.o_0O_.().Text = "开始加密";
			this.O_o0.o_0O_.().UseVisualStyleBackColor = true;
			this.O_o0.o_0O_.().AutoSize = true;
			this.O_o0.o_0O_.().Location = new Point(15, 13);
			this.O_o0.o_0O_.().Name = "Label1";
			this.O_o0.o_0O_.().Size = new Size(119, 12);
			this.O_o0.o_0O_.().TabIndex = 4;
			this.O_o0.o_0O_.().Text = "请选择要加密的函数:";
			this.O_o0.o_0O_.().Location = new Point(17, 41);
			this.O_o0.o_0O_.().Name = "TreeView1";
			this.O_o0.o_0O_.().Size = new Size(415, 533);
			this.O_o0.o_0O_.().TabIndex = 6;
			this.O_o0.o_0O_.().ColorDepth = ColorDepth.Depth8Bit;
			this.O_o0.o_0O_.().ImageSize = new Size(16, 16);
			this.O_o0.o_0O_.().TransparentColor = Color.Transparent;
			base.AutoScaleDimensions = new SizeF(6f, 12f);
			base.AutoScaleMode = AutoScaleMode.Font;
			base.ClientSize = new Size(446, 631);
			base.Controls.Add(this.O_o0.o_0O_.());
			base.Controls.Add(this.O_o0.o_0O_.());
			base.Controls.Add(this.O_o0.o_0O_.());
			base.FormBorderStyle = FormBorderStyle.FixedDialog;
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = "o0.0o...0o";
			base.StartPosition = FormStartPosition.CenterScreen;
			this.Text = "自定义函数加密";
			((ISupportInitialize)this.O_o0.o_0O_.()).EndInit();
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		// Token: 0x0600091F RID: 2335 RVA: 0x0003F83D File Offset: 0x0003DA3D
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.ooOo0_oO0.0oO_.;
		}

		// Token: 0x06000920 RID: 2336 RVA: 0x0003F845 File Offset: 0x0003DA45
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			this.ooOo0_oO0.0oO_. = A_0;
		}

		// Token: 0x06000921 RID: 2337 RVA: 0x0003F84E File Offset: 0x0003DA4E
		[CompilerGenerated]
		internal virtual Label <<EMPTY_NAME>>()
		{
			return this.ooOo0_oO0.0oO_.;
		}

		// Token: 0x06000922 RID: 2338 RVA: 0x0003F856 File Offset: 0x0003DA56
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(Label A_0)
		{
			this.ooOo0_oO0.0oO_. = A_0;
		}

		// Token: 0x06000923 RID: 2339 RVA: 0x0003F85F File Offset: 0x0003DA5F
		[CompilerGenerated]
		internal virtual TreeView <<EMPTY_NAME>>()
		{
			return this.ooOo0_oO0.0oO_.;
		}

		// Token: 0x06000924 RID: 2340 RVA: 0x0003F867 File Offset: 0x0003DA67
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(TreeView A_0)
		{
			this.ooOo0_oO0.0oO_. = A_0;
		}

		// Token: 0x06000925 RID: 2341 RVA: 0x0003F870 File Offset: 0x0003DA70
		[CompilerGenerated]
		internal virtual ImageList <<EMPTY_NAME>>()
		{
			return this.ooOo0_oO0.0oO_.;
		}

		// Token: 0x06000926 RID: 2342 RVA: 0x0003F878 File Offset: 0x0003DA78
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(ImageList A_0)
		{
			this.ooOo0_oO0.0oO_. = A_0;
		}

		// Token: 0x06000927 RID: 2343 RVA: 0x0003F884 File Offset: 0x0003DA84
		public o\u3000\u3000\u3000\u3002O()
		{
			this.ooOo0_oO0.0oO_.();
			Main.O0.oOO00..O_00_ooO_o_.O.(base.Controls, "(default)");
			this.O_o0.o_0O_.().PathSeparator = "\t";
			this.O_o0.o_0O_.().Images.Add(a.ooO_O_._.());
			this.O_o0.o_0O_.().Images.Add(a.OO0__0._0.());
			this.O_o0.o_0O_.().ImageList = this.O_o0.o_0O_.();
			this.O_o0.o_0O_.().CheckBoxes = true;
		}

		// Token: 0x04000338 RID: 824
		private IContainer <<EMPTY_NAME>>;

		// Token: 0x04000339 RID: 825
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x0400033A RID: 826
		[CompilerGenerated]
		private Label <<EMPTY_NAME>>;

		// Token: 0x0400033B RID: 827
		[CompilerGenerated]
		private TreeView <<EMPTY_NAME>>;

		// Token: 0x0400033C RID: 828
		[CompilerGenerated]
		private ImageList <<EMPTY_NAME>>;
	}
}
