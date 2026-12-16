using System;
using System.ComponentModel;
using System.Windows.Forms;
using Foxtable.WinForm;

namespace Foxtable
{
	// Token: 0x020003DE RID: 990
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class ControlKeyEventArgs : KeyEventArgs
	{
		// Token: 0x06003F08 RID: 16136 RVA: 0x001B3871 File Offset: 0x001B1A71
		public ControlKeyEventArgs(System.Windows.Forms.Control A_0, Foxtable.WinForm.Form A_1, Keys A_2) : base(A_2)
		{
			if (A_0 is System.Windows.Forms.PictureBox && A_0.Parent is CustomPictureBox)
			{
				A_0 = A_0.Parent;
			}
			this.oOo.oo. = A_0;
			this.oOo.oo. = A_1;
		}

		// Token: 0x17000DB2 RID: 3506
		// (get) Token: 0x06003F09 RID: 16137 RVA: 0x001B38A5 File Offset: 0x001B1AA5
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

		// Token: 0x17000DB3 RID: 3507
		// (get) Token: 0x06003F0A RID: 16138 RVA: 0x001B38D7 File Offset: 0x001B1AD7
		public Foxtable.WinForm.Form Form
		{
			get
			{
				return this.oOo.oo.;
			}
		}

		// Token: 0x17000DB4 RID: 3508
		// (get) Token: 0x06003F0B RID: 16139 RVA: 0x001B38DF File Offset: 0x001B1ADF
		public new Keys KeyCode
		{
			get
			{
				return base.KeyCode;
			}
		}

		// Token: 0x17000DB5 RID: 3509
		// (get) Token: 0x06003F0C RID: 16140 RVA: 0x001B38E7 File Offset: 0x001B1AE7
		public new bool Alt
		{
			get
			{
				return base.Alt;
			}
		}

		// Token: 0x17000DB6 RID: 3510
		// (get) Token: 0x06003F0D RID: 16141 RVA: 0x001B38EF File Offset: 0x001B1AEF
		public new bool Control
		{
			get
			{
				return base.Control;
			}
		}

		// Token: 0x17000DB7 RID: 3511
		// (get) Token: 0x06003F0E RID: 16142 RVA: 0x001B38F7 File Offset: 0x001B1AF7
		public new bool Shift
		{
			get
			{
				return base.Shift;
			}
		}

		// Token: 0x17000DB8 RID: 3512
		// (get) Token: 0x06003F0F RID: 16143 RVA: 0x001B38FF File Offset: 0x001B1AFF
		// (set) Token: 0x06003F10 RID: 16144 RVA: 0x001B3907 File Offset: 0x001B1B07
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

		// Token: 0x04001996 RID: 6550
		private System.Windows.Forms.Control <<EMPTY_NAME>>;

		// Token: 0x04001997 RID: 6551
		private Foxtable.WinForm.Form <<EMPTY_NAME>>;

		// Token: 0x04001998 RID: 6552
		private Foxtable.WinForm.Control <<EMPTY_NAME>>;
	}
}
