using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using C1.Win.C1Input;
using Foxtable.My.Resources;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x020000CB RID: 203
	[DesignerGenerated]
	internal partial class o\u3000\u3002\u3000\u3002 : Form
	{
		// Token: 0x06000928 RID: 2344 RVA: 0x0003F90C File Offset: 0x0003DB0C
		[DebuggerNonUserCode]
		protected virtual void <<EMPTY_NAME>>(bool A_0)
		{
			try
			{
				if (A_0 && this.o_.O___Oo0_. != null)
				{
					this.o_.O___Oo0_..Dispose();
				}
			}
			finally
			{
				base.Dispose(A_0);
			}
		}

		// Token: 0x06000929 RID: 2345 RVA: 0x0003F94C File Offset: 0x0003DB4C
		[DebuggerStepThrough]
		private void <<EMPTY_NAME>>()
		{
			this.o_.O___Oo0_. = new Container();
			this.O0_O._0O_0O.(new C1Button());
			this.o.0_oo0OO_O.(new C1Button());
			this.O0o__o_.Oo0_0.(new Label());
			this.O0o__o_.Oo0_0.(new TreeView());
			this.O0o__o_.Oo0_0.(new ImageList(this.o_.O___Oo0_.));
			this.O0_O._0O_0O.(new C1CheckBox());
			((ISupportInitialize)this.o.oooO__.()).BeginInit();
			((ISupportInitialize)this.O0_O._0O_0O.()).BeginInit();
			((ISupportInitialize)this.O0_O._0O_0O.()).BeginInit();
			base.SuspendLayout();
			this.o.oooO__.().Location = new Point(97, 483);
			this.o.oooO__.().Name = "Button1";
			this.o.oooO__.().Size = new Size(75, 23);
			this.o.oooO__.().TabIndex = 2;
			this.o.oooO__.().Text = "确定";
			this.o.oooO__.().UseVisualStyleBackColor = true;
			this.O0_O._0O_0O.().Location = new Point(189, 483);
			this.O0_O._0O_0O.().Name = "Button2";
			this.O0_O._0O_0O.().Size = new Size(75, 23);
			this.O0_O._0O_0O.().TabIndex = 3;
			this.O0_O._0O_0O.().Text = "取消";
			this.O0_O._0O_0O.().UseVisualStyleBackColor = true;
			this.O0_O._0O_0O.().AutoSize = true;
			this.O0_O._0O_0O.().Location = new Point(14, 18);
			this.O0_O._0O_0O.().Name = "Label1";
			this.O0_O._0O_0O.().Size = new Size(107, 12);
			this.O0_O._0O_0O.().TabIndex = 4;
			this.O0_O._0O_0O.().Text = "选择要导出的函数:";
			this.O0_O._0O_0O.().Location = new Point(15, 51);
			this.O0_O._0O_0O.().Name = "TreeView1";
			this.O0_O._0O_0O.().Size = new Size(330, 417);
			this.O0_O._0O_0O.().TabIndex = 5;
			this.O0_O._0O_0O.().ColorDepth = ColorDepth.Depth8Bit;
			this.O0_O._0O_0O.().ImageSize = new Size(16, 16);
			this.O0_O._0O_0O.().TransparentColor = Color.Transparent;
			this.O0_O._0O_0O.().AutoSize = true;
			this.O0_O._0O_0O.().BorderStyle = BorderStyle.None;
			this.O0_O._0O_0O.().Location = new Point(250, 18);
			this.O0_O._0O_0O.().Name = "CheckBox1";
			this.O0_O._0O_0O.().Size = new Size(96, 16);
			this.O0_O._0O_0O.().TabIndex = 1;
			this.O0_O._0O_0O.().Text = "选择所有函数";
			this.O0_O._0O_0O.().UseVisualStyleBackColor = true;
			this.O0_O._0O_0O.().Value = null;
			base.AutoScaleDimensions = new SizeF(6f, 12f);
			base.AutoScaleMode = AutoScaleMode.Font;
			base.ClientSize = new Size(361, 518);
			base.Controls.Add(this.O0_O._0O_0O.());
			base.Controls.Add(this.O0_O._0O_0O.());
			base.Controls.Add(this.O0_O._0O_0O.());
			base.Controls.Add(this.O0_O._0O_0O.());
			base.Controls.Add(this.o.oooO__.());
			base.FormBorderStyle = FormBorderStyle.FixedDialog;
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = "O.o_0..0.";
			base.ShowIcon = false;
			base.ShowInTaskbar = false;
			base.StartPosition = FormStartPosition.CenterScreen;
			this.Text = "导出函数";
			((ISupportInitialize)this.o.oooO__.()).EndInit();
			((ISupportInitialize)this.O0_O._0O_0O.()).EndInit();
			((ISupportInitialize)this.O0_O._0O_0O.()).EndInit();
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		// Token: 0x0600092A RID: 2346 RVA: 0x0003FCF1 File Offset: 0x0003DEF1
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.O0o__o_.Oo0_0.;
		}

		// Token: 0x0600092B RID: 2347 RVA: 0x0003FCF9 File Offset: 0x0003DEF9
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			this.O0o__o_.Oo0_0. = A_0;
		}

		// Token: 0x0600092C RID: 2348 RVA: 0x0003FD02 File Offset: 0x0003DF02
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.o.oO__.;
		}

		// Token: 0x0600092D RID: 2349 RVA: 0x0003FD0A File Offset: 0x0003DF0A
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			this.o.oO__. = A_0;
		}

		// Token: 0x0600092E RID: 2350 RVA: 0x0003FD13 File Offset: 0x0003DF13
		[CompilerGenerated]
		internal virtual Label <<EMPTY_NAME>>()
		{
			return this.O0o__o_.Oo0_0.;
		}

		// Token: 0x0600092F RID: 2351 RVA: 0x0003FD1B File Offset: 0x0003DF1B
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(Label A_0)
		{
			this.O0o__o_.Oo0_0. = A_0;
		}

		// Token: 0x06000930 RID: 2352 RVA: 0x0003FD24 File Offset: 0x0003DF24
		[CompilerGenerated]
		internal virtual TreeView <<EMPTY_NAME>>()
		{
			return this.O0o__o_.Oo0_0.;
		}

		// Token: 0x06000931 RID: 2353 RVA: 0x0003FD2C File Offset: 0x0003DF2C
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(TreeView A_0)
		{
			this.O0o__o_.Oo0_0. = A_0;
		}

		// Token: 0x06000932 RID: 2354 RVA: 0x0003FD35 File Offset: 0x0003DF35
		[CompilerGenerated]
		internal virtual ImageList <<EMPTY_NAME>>()
		{
			return this.O0o__o_.Oo0_0.;
		}

		// Token: 0x06000933 RID: 2355 RVA: 0x0003FD3D File Offset: 0x0003DF3D
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(ImageList A_0)
		{
			this.O0o__o_.Oo0_0. = A_0;
		}

		// Token: 0x06000934 RID: 2356 RVA: 0x0003FD46 File Offset: 0x0003DF46
		[CompilerGenerated]
		internal virtual C1CheckBox <<EMPTY_NAME>>()
		{
			return this.O0o__o_.Oo0_0.;
		}

		// Token: 0x06000935 RID: 2357 RVA: 0x0003FD4E File Offset: 0x0003DF4E
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1CheckBox A_0)
		{
			this.O0o__o_.Oo0_0. = A_0;
		}

		// Token: 0x06000936 RID: 2358 RVA: 0x0003FD58 File Offset: 0x0003DF58
		public o\u3000\u3002\u3000\u3002(string A_0)
		{
			this.o_.O___Oo0_. = new HashSet<TreeNode>();
			this.o.0_oo0OO_O.();
			this.o_.O___Oo0_. = A_0;
			Main.O0.oOO00..O_00_ooO_o_.O.(base.Controls, "(default)");
			this.O0_O._0O_0O.().PathSeparator = "\t";
			this.O0_O._0O_0O.().Images.Add(a.ooO_O_._.());
			this.O0_O._0O_0O.().Images.Add(a.OO0__0._0.());
			this.O0_O._0O_0O.().ImageList = this.O0_O._0O_0O.();
			this.O0_O._0O_0O.().CheckBoxes = true;
		}

		// Token: 0x0400033D RID: 829
		private IContainer <<EMPTY_NAME>>;

		// Token: 0x0400033E RID: 830
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x0400033F RID: 831
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x04000340 RID: 832
		[CompilerGenerated]
		private Label <<EMPTY_NAME>>;

		// Token: 0x04000341 RID: 833
		[CompilerGenerated]
		private TreeView <<EMPTY_NAME>>;

		// Token: 0x04000342 RID: 834
		[CompilerGenerated]
		private ImageList <<EMPTY_NAME>>;

		// Token: 0x04000343 RID: 835
		[CompilerGenerated]
		private C1CheckBox <<EMPTY_NAME>>;

		// Token: 0x04000344 RID: 836
		private DataView <<EMPTY_NAME>>;

		// Token: 0x04000345 RID: 837
		private string <<EMPTY_NAME>>;

		// Token: 0x04000346 RID: 838
		private HashSet<TreeNode> <<EMPTY_NAME>>;
	}
}
