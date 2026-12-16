using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.Common;
using System.Data.OleDb;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using C1.Win.C1Input;
using Foxtable.My.Resources;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x020000CE RID: 206
	[EditorBrowsable(EditorBrowsableState.Never)]
	[DesignerGenerated]
	internal partial class o\u3002\u3002\u3002\u3000\u3002\u3002\u3000\u3002\u3002\u3002\u3002 : Form
	{
		// Token: 0x06000982 RID: 2434 RVA: 0x00042768 File Offset: 0x00040968
		[DebuggerNonUserCode]
		protected virtual void <<EMPTY_NAME>>(bool A_0)
		{
			try
			{
				if (A_0 && this.o_00Oo00._O. != null)
				{
					this.o_00Oo00._O..Dispose();
				}
			}
			finally
			{
				base.Dispose(A_0);
			}
		}

		// Token: 0x06000983 RID: 2435 RVA: 0x000427A8 File Offset: 0x000409A8
		[DebuggerStepThrough]
		private void <<EMPTY_NAME>>()
		{
			this.o_00Oo00._O. = new Container();
			this.oOOo0_oOOoo.o_.(new C1CheckBox());
			this.o_00Oo00._O.(new Label());
			this.O__O0._.(new C1Button());
			this.oOOo0_oOOoo.o_.(new C1Button());
			this.o_00Oo00._O.(new TreeView());
			this.oOOo0_oOOoo.o_.(new ImageList(this.o_00Oo00._O.));
			((ISupportInitialize)this.oOOo0_oOOoo.o_.()).BeginInit();
			((ISupportInitialize)this.O.o_o_oOoOo_0.()).BeginInit();
			((ISupportInitialize)this.O.OO0oo_O0Oo.()).BeginInit();
			base.SuspendLayout();
			this.oOOo0_oOOoo.o_.().AutoSize = true;
			this.oOOo0_oOOoo.o_.().BorderStyle = BorderStyle.None;
			this.oOOo0_oOOoo.o_.().Location = new Point(248, 19);
			this.oOOo0_oOOoo.o_.().Name = "CheckBox1";
			this.oOOo0_oOOoo.o_.().Size = new Size(96, 16);
			this.oOOo0_oOOoo.o_.().TabIndex = 6;
			this.oOOo0_oOOoo.o_.().Text = "选择所有函数";
			this.oOOo0_oOOoo.o_.().UseVisualStyleBackColor = true;
			this.oOOo0_oOOoo.o_.().Value = null;
			this.oOOo0_oOOoo.o_.().AutoSize = true;
			this.oOOo0_oOOoo.o_.().Location = new Point(12, 19);
			this.oOOo0_oOOoo.o_.().Name = "Label1";
			this.oOOo0_oOOoo.o_.().Size = new Size(107, 12);
			this.oOOo0_oOOoo.o_.().TabIndex = 9;
			this.oOOo0_oOOoo.o_.().Text = "选择要导入的函数:";
			this.O.o_o_oOoOo_0.().Location = new Point(189, 483);
			this.O.o_o_oOoOo_0.().Name = "Button2";
			this.O.o_o_oOoOo_0.().Size = new Size(75, 23);
			this.O.o_o_oOoOo_0.().TabIndex = 8;
			this.O.o_o_oOoOo_0.().Text = "取消";
			this.O.o_o_oOoOo_0.().UseVisualStyleBackColor = true;
			this.O.OO0oo_O0Oo.().Location = new Point(97, 483);
			this.O.OO0oo_O0Oo.().Name = "Button1";
			this.O.OO0oo_O0Oo.().Size = new Size(75, 23);
			this.O.OO0oo_O0Oo.().TabIndex = 7;
			this.O.OO0oo_O0Oo.().Text = "确定";
			this.O.OO0oo_O0Oo.().UseVisualStyleBackColor = true;
			this.oOOo0_oOOoo.o_.().Location = new Point(15, 50);
			this.oOOo0_oOOoo.o_.().Name = "TreeView1";
			this.oOOo0_oOOoo.o_.().Size = new Size(330, 417);
			this.oOOo0_oOOoo.o_.().TabIndex = 10;
			this.oOOo0_oOOoo.o_.().ColorDepth = ColorDepth.Depth8Bit;
			this.oOOo0_oOOoo.o_.().ImageSize = new Size(16, 16);
			this.oOOo0_oOOoo.o_.().TransparentColor = Color.Transparent;
			base.AutoScaleDimensions = new SizeF(6f, 12f);
			base.AutoScaleMode = AutoScaleMode.Font;
			base.ClientSize = new Size(361, 517);
			base.Controls.Add(this.oOOo0_oOOoo.o_.());
			base.Controls.Add(this.oOOo0_oOOoo.o_.());
			base.Controls.Add(this.oOOo0_oOOoo.o_.());
			base.Controls.Add(this.O.o_o_oOoOo_0.());
			base.Controls.Add(this.O.OO0oo_O0Oo.());
			base.FormBorderStyle = FormBorderStyle.FixedDialog;
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = "O.o0..0_0..";
			base.ShowIcon = false;
			base.ShowInTaskbar = false;
			base.StartPosition = FormStartPosition.CenterScreen;
			this.Text = "导入函数";
			((ISupportInitialize)this.oOOo0_oOOoo.o_.()).EndInit();
			((ISupportInitialize)this.O.o_o_oOoOo_0.()).EndInit();
			((ISupportInitialize)this.O.OO0oo_O0Oo.()).EndInit();
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		// Token: 0x06000984 RID: 2436 RVA: 0x00042B4F File Offset: 0x00040D4F
		[CompilerGenerated]
		internal virtual C1CheckBox <<EMPTY_NAME>>()
		{
			return this.o_00Oo00._O.;
		}

		// Token: 0x06000985 RID: 2437 RVA: 0x00042B57 File Offset: 0x00040D57
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1CheckBox A_0)
		{
			this.o_00Oo00._O. = A_0;
		}

		// Token: 0x06000986 RID: 2438 RVA: 0x00042B60 File Offset: 0x00040D60
		[CompilerGenerated]
		internal virtual Label <<EMPTY_NAME>>()
		{
			return this.o_00Oo00._O.;
		}

		// Token: 0x06000987 RID: 2439 RVA: 0x00042B68 File Offset: 0x00040D68
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(Label A_0)
		{
			this.o_00Oo00._O. = A_0;
		}

		// Token: 0x06000988 RID: 2440 RVA: 0x00042B71 File Offset: 0x00040D71
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.o_00Oo00._O.;
		}

		// Token: 0x06000989 RID: 2441 RVA: 0x00042B79 File Offset: 0x00040D79
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			this.o_00Oo00._O. = A_0;
		}

		// Token: 0x0600098A RID: 2442 RVA: 0x00042B82 File Offset: 0x00040D82
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.oo._oO_O.;
		}

		// Token: 0x0600098B RID: 2443 RVA: 0x00042B8A File Offset: 0x00040D8A
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			this.oo._oO_O. = A_0;
		}

		// Token: 0x0600098C RID: 2444 RVA: 0x00042B93 File Offset: 0x00040D93
		[CompilerGenerated]
		internal virtual TreeView <<EMPTY_NAME>>()
		{
			return this.o_00Oo00._O.;
		}

		// Token: 0x0600098D RID: 2445 RVA: 0x00042B9B File Offset: 0x00040D9B
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(TreeView A_0)
		{
			this.o_00Oo00._O. = A_0;
		}

		// Token: 0x0600098E RID: 2446 RVA: 0x00042BA4 File Offset: 0x00040DA4
		[CompilerGenerated]
		internal virtual ImageList <<EMPTY_NAME>>()
		{
			return this.o_00Oo00._O.;
		}

		// Token: 0x0600098F RID: 2447 RVA: 0x00042BAC File Offset: 0x00040DAC
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(ImageList A_0)
		{
			this.o_00Oo00._O. = A_0;
		}

		// Token: 0x06000990 RID: 2448 RVA: 0x00042BB8 File Offset: 0x00040DB8
		public o\u3002\u3002\u3002\u3000\u3002\u3002\u3000\u3002\u3002\u3002\u3002(string A_0)
		{
			this.o___Oo_o.oO00_. = new HashSet<TreeNode>();
			this.O__O0._.();
			this.o___Oo_o.oO00_. = A_0;
			Main.O0.oOO00..O_00_ooO_o_.O.(base.Controls, "(default)");
			OleDbConnection selectConnection = new OleDbConnection(OooOOoOOo.o00OOO0.o_.(this.o___Oo_o.oO00_.));
			DbDataAdapter dbDataAdapter = new OleDbDataAdapter("Select * From [Functions]", selectConnection);
			this.o___Oo_o.oO00_. = new DataTable();
			dbDataAdapter.Fill(this.o___Oo_o.oO00_.);
			this.oOOo0_oOOoo.o_.().PathSeparator = "\t";
			this.oOOo0_oOOoo.o_.().Images.Add(a.ooO_O_._.());
			this.oOOo0_oOOoo.o_.().Images.Add(a.OO0__0._0.());
			this.oOOo0_oOOoo.o_.().ImageList = this.oOOo0_oOOoo.o_.();
			this.oOOo0_oOOoo.o_.().CheckBoxes = true;
		}

		// Token: 0x04000365 RID: 869
		private IContainer <<EMPTY_NAME>>;

		// Token: 0x04000366 RID: 870
		[CompilerGenerated]
		private C1CheckBox <<EMPTY_NAME>>;

		// Token: 0x04000367 RID: 871
		[CompilerGenerated]
		private Label <<EMPTY_NAME>>;

		// Token: 0x04000368 RID: 872
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x04000369 RID: 873
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x0400036A RID: 874
		[CompilerGenerated]
		private TreeView <<EMPTY_NAME>>;

		// Token: 0x0400036B RID: 875
		[CompilerGenerated]
		private ImageList <<EMPTY_NAME>>;

		// Token: 0x0400036C RID: 876
		private DataTable <<EMPTY_NAME>>;

		// Token: 0x0400036D RID: 877
		private string <<EMPTY_NAME>>;

		// Token: 0x0400036E RID: 878
		private HashSet<TreeNode> <<EMPTY_NAME>>;
	}
}
