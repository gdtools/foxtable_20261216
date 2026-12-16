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
	// Token: 0x020003DA RID: 986
	[EditorBrowsable(EditorBrowsableState.Never)]
	[DesignerGenerated]
	public class FormPanel : UserControl
	{
		// Token: 0x06003EDE RID: 16094 RVA: 0x001B2C48 File Offset: 0x001B0E48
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

		// Token: 0x06003EDF RID: 16095 RVA: 0x001B2C88 File Offset: 0x001B0E88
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

		// Token: 0x17000DAE RID: 3502
		// (get) Token: 0x06003EE0 RID: 16096 RVA: 0x001B2D44 File Offset: 0x001B0F44
		// (set) Token: 0x06003EE1 RID: 16097 RVA: 0x001B2D4C File Offset: 0x001B0F4C
		internal virtual ToolTip ToolTip1 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x17000DAF RID: 3503
		// (get) Token: 0x06003EE2 RID: 16098 RVA: 0x001B2D55 File Offset: 0x001B0F55
		// (set) Token: 0x06003EE3 RID: 16099 RVA: 0x001B2D5D File Offset: 0x001B0F5D
		internal virtual OO_o PrintPropExtender1 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x17000DB0 RID: 3504
		// (get) Token: 0x06003EE4 RID: 16100 RVA: 0x001B2D66 File Offset: 0x001B0F66
		// (set) Token: 0x06003EE5 RID: 16101 RVA: 0x001B2D6E File Offset: 0x001B0F6E
		internal virtual ErrorProvider ErrorProvider1 { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x06003EE6 RID: 16102 RVA: 0x001B2D77 File Offset: 0x001B0F77
		public FormPanel()
		{
			this.O_o00.0.();
			this.DoubleBuffered = true;
		}

		// Token: 0x04001983 RID: 6531
		private IContainer <<EMPTY_NAME>>;

		// Token: 0x04001984 RID: 6532
		[CompilerGenerated]
		[AccessedThroughProperty("ToolTip1")]
		private ToolTip <<EMPTY_NAME>>;

		// Token: 0x04001985 RID: 6533
		[CompilerGenerated]
		[AccessedThroughProperty("PrintPropExtender1")]
		private OO_o <<EMPTY_NAME>>;

		// Token: 0x04001986 RID: 6534
		[CompilerGenerated]
		[AccessedThroughProperty("ErrorProvider1")]
		private ErrorProvider <<EMPTY_NAME>>;

		// Token: 0x04001987 RID: 6535
		internal OoOO_O__oo <<EMPTY_NAME>>;

		// Token: 0x04001988 RID: 6536
		internal Table <<EMPTY_NAME>>;

		// Token: 0x04001989 RID: 6537
		internal Col <<EMPTY_NAME>>;

		// Token: 0x0400198A RID: 6538
		internal int <<EMPTY_NAME>>;

		// Token: 0x0400198B RID: 6539
		internal System.Windows.Forms.Control <<EMPTY_NAME>>;

		// Token: 0x0400198C RID: 6540
		internal string <<EMPTY_NAME>>;

		// Token: 0x020003DB RID: 987
		// (Invoke) Token: 0x06003EEA RID: 16106
		public delegate void ooO0o___(Foxtable.WinForm.Form A_0);
	}
}
