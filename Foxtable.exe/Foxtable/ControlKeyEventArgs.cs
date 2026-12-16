using System;
using System.ComponentModel;
using System.Windows.Forms;
using Foxtable.WinForm;

namespace Foxtable
{
	// Token: 0x020003EE RID: 1006
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class ControlKeyEventArgs : KeyEventArgs
	{
		// Token: 0x06004175 RID: 16757 RVA: 0x001D8DFD File Offset: 0x001D6FFD
		public ControlKeyEventArgs(System.Windows.Forms.Control A_0, Foxtable.WinForm.Form A_1, Keys A_2) : base(A_2)
		{
			if (A_0 is System.Windows.Forms.PictureBox && A_0.Parent is CustomPictureBox)
			{
				A_0 = A_0.Parent;
			}
			this.oOo.oo. = A_0;
			this.oOo.oo. = A_1;
		}

		/// <summary>
		/// 返回触发事件的控件
		/// </summary>
		// Token: 0x17000DB7 RID: 3511
		// (get) Token: 0x06004176 RID: 16758 RVA: 0x001D8E31 File Offset: 0x001D7031
		public object Sender
		{
			get
			{
				if (this.oOo.oo. == null)
				{
					this.oOo.oo. = oooO0.O_0.Oo_00.(this.oOo.oo.);
					this.oOo.oo..O0_.__0o. = this.Form;
				}
				return this.oOo.oo.;
			}
		}

		/// <summary>
		/// 返回控件所在的窗口
		/// </summary>
		// Token: 0x17000DB8 RID: 3512
		// (get) Token: 0x06004177 RID: 16759 RVA: 0x001D8E63 File Offset: 0x001D7063
		public Foxtable.WinForm.Form Form
		{
			get
			{
				return this.oOo.oo.;
			}
		}

		/// <summary>
		/// Keys枚举型，表示按键的代码
		/// </summary>
		// Token: 0x17000DB9 RID: 3513
		// (get) Token: 0x06004178 RID: 16760 RVA: 0x001D8E6B File Offset: 0x001D706B
		public new Keys KeyCode
		{
			get
			{
				return base.KeyCode;
			}
		}

		/// <summary>
		/// 是否同时按下了Alt键
		/// </summary>
		// Token: 0x17000DBA RID: 3514
		// (get) Token: 0x06004179 RID: 16761 RVA: 0x001D8E73 File Offset: 0x001D7073
		public new bool Alt
		{
			get
			{
				return base.Alt;
			}
		}

		/// <summary>
		/// 是否同时按下了Control键
		/// </summary>
		// Token: 0x17000DBB RID: 3515
		// (get) Token: 0x0600417A RID: 16762 RVA: 0x001D8E7B File Offset: 0x001D707B
		public new bool Control
		{
			get
			{
				return base.Control;
			}
		}

		/// <summary>
		/// 是否同时按下了Shift键
		/// </summary>
		// Token: 0x17000DBC RID: 3516
		// (get) Token: 0x0600417B RID: 16763 RVA: 0x001D8E83 File Offset: 0x001D7083
		public new bool Shift
		{
			get
			{
				return base.Shift;
			}
		}

		/// <summary>
		/// 是否取消本次操作
		/// </summary>
		// Token: 0x17000DBD RID: 3517
		// (get) Token: 0x0600417C RID: 16764 RVA: 0x001D8E8B File Offset: 0x001D708B
		// (set) Token: 0x0600417D RID: 16765 RVA: 0x001D8E93 File Offset: 0x001D7093
		public bool Cancel
		{
			get
			{
				return base.Handled;
			}
			set
			{
				base.Handled = value;
				base.SuppressKeyPress = value;
			}
		}

		// Token: 0x04001A66 RID: 6758
		private System.Windows.Forms.Control <<EMPTY_NAME>>;

		// Token: 0x04001A67 RID: 6759
		private Foxtable.WinForm.Form <<EMPTY_NAME>>;

		// Token: 0x04001A68 RID: 6760
		private Foxtable.WinForm.Control <<EMPTY_NAME>>;
	}
}
