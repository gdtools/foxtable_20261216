using System;
using System.ComponentModel;

namespace Foxtable
{
	// Token: 0x020002FA RID: 762
	[o_00__("1615")]
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class BeforeOpenProjectEventArgs : CancelEventArgs
	{
		// Token: 0x06002996 RID: 10646 RVA: 0x0012B1AA File Offset: 0x001293AA
		public BeforeOpenProjectEventArgs(string A_0)
		{
			this.oO_O_O.0. = A_0;
		}

		/// <summary>
		/// 正在打开的项目文件名称
		/// </summary>
		// Token: 0x170008E7 RID: 2279
		// (get) Token: 0x06002997 RID: 10647 RVA: 0x0012B1B9 File Offset: 0x001293B9
		public string File
		{
			get
			{
				return this.oO_O_O.0.;
			}
		}

		/// <summary>
		/// 逻辑型，设为True，关闭Foxtable的启动封面
		/// </summary>
		// Token: 0x170008E8 RID: 2280
		// (set) Token: 0x06002998 RID: 10648 RVA: 0x0012B1C1 File Offset: 0x001293C1
		public bool HideSplashForm
		{
			set
			{
				if (value)
				{
					OO_00oOO.CloseSplashForm();
				}
			}
		}

		// Token: 0x0400112D RID: 4397
		private string <<EMPTY_NAME>>;
	}
}
