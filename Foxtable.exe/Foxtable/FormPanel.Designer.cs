using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Foxtable.WinForm;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x020003EA RID: 1002
	[DesignerGenerated]
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class FormPanel : UserControl
	{
		// Token: 0x0600414B RID: 16715 RVA: 0x001D81D4 File Offset: 0x001D63D4
		[DebuggerNonUserCode]
		protected override void Dispose(bool disposing)
		{
			try
			{
				if (disposing && this.oO0_o_._. != null)
				{
					this.oO0_o_._..Dispose();
				}
			}
			finally
			{
				base.Dispose(disposing);
			}
		}

		// Token: 0x0600414C RID: 16716 RVA: 0x001D8214 File Offset: 0x001D6414
		[DebuggerStepThrough]
		private void <<EMPTY_NAME>>()
		{
			this.oO0_o_._. = new Container();
			this.ToolTip1 = new ToolTip(this.oO0_o_._.);
			this.PrintPropExtender1 = new OO_o();
			this.ErrorProvider1 = new ErrorProvider(this.oO0_o_._.);
			((ISupportInitialize)this.ErrorProvider1).BeginInit();
			base.SuspendLayout();
			this.ToolTip1.ToolTipIcon = ToolTipIcon.Info;
			this.ErrorProvider1.ContainerControl = this;
			base.AutoScaleDimensions = new SizeF(6f, 12f);
			base.AutoScaleMode = AutoScaleMode.Font;
			base.Name = "o..0.Oo.";
			base.Size = new Size(345, 311);
			((ISupportInitialize)this.ErrorProvider1).EndInit();
			base.ResumeLayout(false);
		}

		// Token: 0x17000DB3 RID: 3507
		// (get) Token: 0x0600414D RID: 16717 RVA: 0x001D82D0 File Offset: 0x001D64D0
		// (set) Token: 0x0600414E RID: 16718 RVA: 0x001D82D8 File Offset: 0x001D64D8
		internal virtual ToolTip ToolTip1 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x17000DB4 RID: 3508
		// (get) Token: 0x0600414F RID: 16719 RVA: 0x001D82E1 File Offset: 0x001D64E1
		// (set) Token: 0x06004150 RID: 16720 RVA: 0x001D82E9 File Offset: 0x001D64E9
		internal virtual OO_o PrintPropExtender1 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x17000DB5 RID: 3509
		// (get) Token: 0x06004151 RID: 16721 RVA: 0x001D82F2 File Offset: 0x001D64F2
		// (set) Token: 0x06004152 RID: 16722 RVA: 0x001D82FA File Offset: 0x001D64FA
		internal virtual ErrorProvider ErrorProvider1 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x06004153 RID: 16723 RVA: 0x001D8303 File Offset: 0x001D6503
		public FormPanel()
		{
			this.O_o00.0.();
			this.DoubleBuffered = true;
		}

		// Token: 0x04001A53 RID: 6739
		private IContainer <<EMPTY_NAME>>;

		// Token: 0x04001A54 RID: 6740
		[CompilerGenerated]
		[AccessedThroughProperty("ToolTip1")]
		private ToolTip <<EMPTY_NAME>>;

		// Token: 0x04001A55 RID: 6741
		[AccessedThroughProperty("PrintPropExtender1")]
		[CompilerGenerated]
		private OO_o <<EMPTY_NAME>>;

		// Token: 0x04001A56 RID: 6742
		[CompilerGenerated]
		[AccessedThroughProperty("ErrorProvider1")]
		private ErrorProvider <<EMPTY_NAME>>;

		// Token: 0x04001A57 RID: 6743
		internal OoOO_O__oo <<EMPTY_NAME>>;

		// Token: 0x04001A58 RID: 6744
		internal Table <<EMPTY_NAME>>;

		// Token: 0x04001A59 RID: 6745
		internal Col <<EMPTY_NAME>>;

		// Token: 0x04001A5A RID: 6746
		internal int <<EMPTY_NAME>>;

		// Token: 0x04001A5B RID: 6747
		internal System.Windows.Forms.Control <<EMPTY_NAME>>;

		// Token: 0x04001A5C RID: 6748
		internal string <<EMPTY_NAME>>;

		// Token: 0x020003EB RID: 1003
		// (Invoke) Token: 0x06004157 RID: 16727
		public delegate void ooO0o___(Foxtable.WinForm.Form A_0);
	}
}
