using System;
using System.ComponentModel;
using Foxtable.WinForm;

namespace Foxtable
{
	// Token: 0x020003F0 RID: 1008
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class FormEventArgs
	{
		// Token: 0x06004181 RID: 16769 RVA: 0x001D8EC5 File Offset: 0x001D70C5
		public FormEventArgs(Form A_0)
		{
			this.o000o.0__0. = A_0;
		}

		/// <summary>
		/// 返回触发事件的窗口
		/// </summary>
		// Token: 0x17000DBF RID: 3519
		// (get) Token: 0x06004182 RID: 16770 RVA: 0x001D8ED4 File Offset: 0x001D70D4
		public Form Form
		{
			get
			{
				return this.o000o.0__0.;
			}
		}

		/// <summary>
		/// 是否取消本次操作
		/// </summary>
		// Token: 0x17000DC0 RID: 3520
		// (get) Token: 0x06004183 RID: 16771 RVA: 0x001D8EDC File Offset: 0x001D70DC
		// (set) Token: 0x06004184 RID: 16772 RVA: 0x001D8EE4 File Offset: 0x001D70E4
		public bool Cancel
		{
			get
			{
				return this.o000o.0__0.;
			}
			set
			{
				this.o000o.0__0. = value;
			}
		}

		/// <summary>
		/// 返回窗口关闭方式，仅对BeforeClose事件有效
		/// </summary>
		// Token: 0x17000DC1 RID: 3521
		// (get) Token: 0x06004185 RID: 16773 RVA: 0x001D8EED File Offset: 0x001D70ED
		public int CloseMode
		{
			get
			{
				return this.o000o.0__0..Pane.oO0_o_._.;
			}
		}

		// Token: 0x04001A6A RID: 6762
		private bool <<EMPTY_NAME>>;

		// Token: 0x04001A6B RID: 6763
		private Form <<EMPTY_NAME>>;
	}
}
