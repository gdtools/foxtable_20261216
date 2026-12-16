using System;
using System.ComponentModel;
using System.Windows.Forms;
using Foxtable.WinForm;

namespace Foxtable
{
	// Token: 0x02000148 RID: 328
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class ControlMouseEventArgs : MouseEventArgs
	{
		// Token: 0x06000F73 RID: 3955 RVA: 0x00068BFC File Offset: 0x00066DFC
		public ControlMouseEventArgs(System.Windows.Forms.Control A_0, MouseButtons A_1, int A_2, int A_3, int A_4, int A_5, Foxtable.WinForm.Form A_6) : base(A_1, A_2, A_3, A_4, A_5)
		{
			if (A_0 is System.Windows.Forms.PictureBox && A_0.Parent is CustomPictureBox)
			{
				A_0 = A_0.Parent;
			}
			this.OOO._o___0o. = A_0;
			this.OOO._o___0o. = A_6;
		}

		// Token: 0x170002BE RID: 702
		// (get) Token: 0x06000F74 RID: 3956 RVA: 0x00068C38 File Offset: 0x00066E38
		public object Sender
		{
			get
			{
				if (this.OOO._o___0o. == null)
				{
					this.OOO._o___0o. = oooO0.O_0.Oo_00.(this.OOO._o___0o.);
					this.OOO._o___0o..O0_.__0o. = this.Form;
				}
				return this.OOO._o___0o.;
			}
		}

		// Token: 0x170002BF RID: 703
		// (get) Token: 0x06000F75 RID: 3957 RVA: 0x00068C6A File Offset: 0x00066E6A
		public Foxtable.WinForm.Form Form
		{
			get
			{
				return this.OOO._o___0o.;
			}
		}

		// Token: 0x170002C0 RID: 704
		// (get) Token: 0x06000F76 RID: 3958 RVA: 0x00068C72 File Offset: 0x00066E72
		public new int X
		{
			get
			{
				return base.X;
			}
		}

		// Token: 0x170002C1 RID: 705
		// (get) Token: 0x06000F77 RID: 3959 RVA: 0x00068C7A File Offset: 0x00066E7A
		public new int Y
		{
			get
			{
				return base.Y;
			}
		}

		// Token: 0x170002C2 RID: 706
		// (get) Token: 0x06000F78 RID: 3960 RVA: 0x00068C82 File Offset: 0x00066E82
		public new MouseButtons Button
		{
			get
			{
				return base.Button;
			}
		}

		// Token: 0x170002C3 RID: 707
		// (get) Token: 0x06000F79 RID: 3961 RVA: 0x00068C8A File Offset: 0x00066E8A
		// (set) Token: 0x06000F7A RID: 3962 RVA: 0x00068C92 File Offset: 0x00066E92
		public virtual bool Cancel
		{
			get
			{
				return this.OOO._o___0o.;
			}
			set
			{
				this.OOO._o___0o. = value;
			}
		}

		// Token: 0x040005EE RID: 1518
		private System.Windows.Forms.Control <<EMPTY_NAME>>;

		// Token: 0x040005EF RID: 1519
		private Foxtable.WinForm.Form <<EMPTY_NAME>>;

		// Token: 0x040005F0 RID: 1520
		private bool <<EMPTY_NAME>>;

		// Token: 0x040005F1 RID: 1521
		private Foxtable.WinForm.Control <<EMPTY_NAME>>;
	}
}
