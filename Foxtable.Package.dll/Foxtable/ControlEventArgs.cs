using System;
using System.ComponentModel;
using System.Windows.Forms;
using Foxtable.WinForm;

namespace Foxtable
{
	// Token: 0x020000E4 RID: 228
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class ControlEventArgs
	{
		// Token: 0x06000CB8 RID: 3256 RVA: 0x0005C984 File Offset: 0x0005AB84
		public ControlEventArgs(System.Windows.Forms.Control A_0, Foxtable.WinForm.Form A_1)
		{
			if (A_0 is System.Windows.Forms.PictureBox && A_0.Parent is CustomPictureBox)
			{
				A_0 = A_0.Parent;
			}
			this.o_O.0. = A_0;
			this.o_O.0. = A_1;
		}

		// Token: 0x17000214 RID: 532
		// (get) Token: 0x06000CB9 RID: 3257 RVA: 0x0005C9B7 File Offset: 0x0005ABB7
		public object Sender
		{
			get
			{
				if (this.o_O.0. == null)
				{
					this.o_O.0. = oooO0.O_0.Oo_00.(this.o_O.0.);
					if (this.o_O.0. != null)
					{
						this.o_O.0..O0_.__0o. = this.Form;
					}
				}
				return this.o_O.0.;
			}
		}

		// Token: 0x17000215 RID: 533
		// (get) Token: 0x06000CBA RID: 3258 RVA: 0x0005C9F1 File Offset: 0x0005ABF1
		public Foxtable.WinForm.Form Form
		{
			get
			{
				return this.o_O.0.;
			}
		}

		// Token: 0x17000216 RID: 534
		// (get) Token: 0x06000CBB RID: 3259 RVA: 0x0005C9F9 File Offset: 0x0005ABF9
		// (set) Token: 0x06000CBC RID: 3260 RVA: 0x0005CA01 File Offset: 0x0005AC01
		public virtual bool Cancel
		{
			get
			{
				return this.o_O.0.;
			}
			set
			{
				this.o_O.0. = value;
			}
		}

		// Token: 0x040004E1 RID: 1249
		private System.Windows.Forms.Control <<EMPTY_NAME>>;

		// Token: 0x040004E2 RID: 1250
		private bool <<EMPTY_NAME>>;

		// Token: 0x040004E3 RID: 1251
		private Foxtable.WinForm.Form <<EMPTY_NAME>>;

		// Token: 0x040004E4 RID: 1252
		private Foxtable.WinForm.Control <<EMPTY_NAME>>;
	}
}
