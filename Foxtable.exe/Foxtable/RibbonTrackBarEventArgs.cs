using System;
using System.ComponentModel;
using Foxtable.RibbonMenu;

namespace Foxtable
{
	// Token: 0x020004C5 RID: 1221
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class RibbonTrackBarEventArgs
	{
		// Token: 0x0600507A RID: 20602 RVA: 0x00239B2E File Offset: 0x00237D2E
		public RibbonTrackBarEventArgs(TrackBar A_0)
		{
			this.OO_O_0o0.O0_0_. = A_0;
		}

		/// <summary>
		/// 返回触发事件的滑动条
		/// </summary>
		// Token: 0x170011B8 RID: 4536
		// (get) Token: 0x0600507B RID: 20603 RVA: 0x00239B3D File Offset: 0x00237D3D
		public TrackBar TrackBar
		{
			get
			{
				return this.OO_O_0o0.O0_0_.;
			}
		}

		// Token: 0x0400211D RID: 8477
		private TrackBar <<EMPTY_NAME>>;
	}
}
