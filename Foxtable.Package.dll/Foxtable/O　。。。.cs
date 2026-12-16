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
	// Token: 0x020004B6 RID: 1206
	[EditorBrowsable(EditorBrowsableState.Never)]
	[DesignerGenerated]
	public partial class O\u3000\u3002\u3002\u3002 : Form
	{
		// Token: 0x06004DD6 RID: 19926 RVA: 0x00202FE8 File Offset: 0x002011E8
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

		// Token: 0x06004DD7 RID: 19927 RVA: 0x00203028 File Offset: 0x00201228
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

		// Token: 0x06004DD8 RID: 19928 RVA: 0x002031B2 File Offset: 0x002013B2
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.o0o._oooO.;
		}

		// Token: 0x06004DD9 RID: 19929 RVA: 0x002031BA File Offset: 0x002013BA
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			this.o0o._oooO. = A_0;
		}

		// Token: 0x06004DDA RID: 19930 RVA: 0x002031C3 File Offset: 0x002013C3
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.ooO0o00.o.;
		}

		// Token: 0x06004DDB RID: 19931 RVA: 0x002031CB File Offset: 0x002013CB
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			this.ooO0o00.o. = A_0;
		}

		// Token: 0x06004DDC RID: 19932 RVA: 0x002031D4 File Offset: 0x002013D4
		internal O\u3000\u3002\u3002\u3002(O\u3002\u3002\u3002\u3002\u3002\u3000\u3000\u3000\u3000 A_0)
		{
			this.o0o._oooO.();
			this.o0o._oooO. = A_0;
			O00O0_oo_.O00O0O_0.0_oo. = this;
			Main.O0.oOO00..O_00_ooO_o_.O.(base.Controls, "(default)");
		}

		// Token: 0x04002035 RID: 8245
		private IContainer <<EMPTY_NAME>>;

		// Token: 0x04002036 RID: 8246
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x04002037 RID: 8247
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x04002038 RID: 8248
		private O\u3002\u3002\u3002\u3002\u3002\u3000\u3000\u3000\u3000 <<EMPTY_NAME>>;
	}
}
