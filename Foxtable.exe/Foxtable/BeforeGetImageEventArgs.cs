using System;
using System.ComponentModel;
using System.Windows.Forms;
using Foxtable.WinForm;

namespace Foxtable
{
	// Token: 0x020002B7 RID: 695
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class BeforeGetImageEventArgs
	{
		// Token: 0x06002621 RID: 9761 RVA: 0x0011A5E1 File Offset: 0x001187E1
		public BeforeGetImageEventArgs(System.Windows.Forms.Control A_0, Foxtable.WinForm.Form A_1, string A_2)
		{
			if (A_0 is System.Windows.Forms.PictureBox && A_0.Parent is CustomPictureBox)
			{
				A_0 = A_0.Parent;
			}
			this.OoOOoO0o__.O. = A_0;
			this.OoOOoO0o__.O. = A_2;
			this.OoOOoO0o__.O. = A_1;
		}

		/// <summary>
		/// 返回触发事件的控件
		/// </summary>
		// Token: 0x17000840 RID: 2112
		// (get) Token: 0x06002622 RID: 9762 RVA: 0x0011A61B File Offset: 0x0011881B
		public object Sender
		{
			get
			{
				if (this.OoOOoO0o__.O. == null)
				{
					this.OoOOoO0o__.O. = oooO0.O_0.Oo_00.(this.OoOOoO0o__.O.);
					this.OoOOoO0o__.O..O0_.__0o. = this.Form;
				}
				return this.OoOOoO0o__.O.;
			}
		}

		/// <summary>
		/// 返回控件所在的窗口
		/// </summary>
		// Token: 0x17000841 RID: 2113
		// (get) Token: 0x06002623 RID: 9763 RVA: 0x0011A64D File Offset: 0x0011884D
		public Foxtable.WinForm.Form Form
		{
			get
			{
				return this.OoOOoO0o__.O.;
			}
		}

		/// <summary>
		/// 返回或设置即将显示的图片文件名称
		/// </summary>
		// Token: 0x17000842 RID: 2114
		// (get) Token: 0x06002624 RID: 9764 RVA: 0x0011A655 File Offset: 0x00118855
		// (set) Token: 0x06002625 RID: 9765 RVA: 0x0011A65D File Offset: 0x0011885D
		public string File
		{
			get
			{
				return this.OoOOoO0o__.O.;
			}
			set
			{
				this.OoOOoO0o__.O. = value;
			}
		}

		// Token: 0x04000FCC RID: 4044
		private System.Windows.Forms.Control <<EMPTY_NAME>>;

		// Token: 0x04000FCD RID: 4045
		private string <<EMPTY_NAME>>;

		// Token: 0x04000FCE RID: 4046
		private Foxtable.WinForm.Form <<EMPTY_NAME>>;

		// Token: 0x04000FCF RID: 4047
		private Foxtable.WinForm.Control <<EMPTY_NAME>>;
	}
}
