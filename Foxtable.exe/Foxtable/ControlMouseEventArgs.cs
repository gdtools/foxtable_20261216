using System;
using System.ComponentModel;
using System.Windows.Forms;
using Foxtable.WinForm;

namespace Foxtable
{
	// Token: 0x02000155 RID: 341
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class ControlMouseEventArgs : MouseEventArgs
	{
		// Token: 0x06001079 RID: 4217 RVA: 0x0007E030 File Offset: 0x0007C230
		public ControlMouseEventArgs(System.Windows.Forms.Control A_0, MouseButtons A_1, int A_2, int A_3, int A_4, int A_5, Foxtable.WinForm.Form A_6) : base(A_1, A_2, A_3, A_4, A_5)
		{
			if (A_0 is System.Windows.Forms.PictureBox && A_0.Parent is CustomPictureBox)
			{
				A_0 = A_0.Parent;
			}
			this.OOO._o___0o. = A_0;
			this.OOO._o___0o. = A_6;
		}

		/// <summary>
		/// 返回触发事件的控件
		/// </summary>
		// Token: 0x170002BF RID: 703
		// (get) Token: 0x0600107A RID: 4218 RVA: 0x0007E06C File Offset: 0x0007C26C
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

		/// <summary>
		/// 返回控件所在的窗口
		/// </summary>
		// Token: 0x170002C0 RID: 704
		// (get) Token: 0x0600107B RID: 4219 RVA: 0x0007E09E File Offset: 0x0007C29E
		public Foxtable.WinForm.Form Form
		{
			get
			{
				return this.OOO._o___0o.;
			}
		}

		/// <summary>
		/// 返回鼠标的水平位置
		/// </summary>
		// Token: 0x170002C1 RID: 705
		// (get) Token: 0x0600107C RID: 4220 RVA: 0x0007E0A6 File Offset: 0x0007C2A6
		public new int X
		{
			get
			{
				return base.X;
			}
		}

		/// <summary>
		/// 返回鼠标的垂直位置
		/// </summary>
		// Token: 0x170002C2 RID: 706
		// (get) Token: 0x0600107D RID: 4221 RVA: 0x0007E0AE File Offset: 0x0007C2AE
		public new int Y
		{
			get
			{
				return base.Y;
			}
		}

		/// <summary>
		/// 判断按下的是哪一个鼠标按钮
		/// </summary>
		// Token: 0x170002C3 RID: 707
		// (get) Token: 0x0600107E RID: 4222 RVA: 0x0007E0B6 File Offset: 0x0007C2B6
		public new MouseButtons Button
		{
			get
			{
				return base.Button;
			}
		}

		// Token: 0x170002C4 RID: 708
		// (get) Token: 0x0600107F RID: 4223 RVA: 0x0007E0BE File Offset: 0x0007C2BE
		// (set) Token: 0x06001080 RID: 4224 RVA: 0x0007E0C6 File Offset: 0x0007C2C6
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

		// Token: 0x04000662 RID: 1634
		private System.Windows.Forms.Control <<EMPTY_NAME>>;

		// Token: 0x04000663 RID: 1635
		private Foxtable.WinForm.Form <<EMPTY_NAME>>;

		// Token: 0x04000664 RID: 1636
		private bool <<EMPTY_NAME>>;

		// Token: 0x04000665 RID: 1637
		private Foxtable.WinForm.Control <<EMPTY_NAME>>;
	}
}
