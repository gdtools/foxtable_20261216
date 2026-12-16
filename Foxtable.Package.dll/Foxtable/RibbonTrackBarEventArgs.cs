using System;
using System.ComponentModel;
using Foxtable.RibbonMenu;

namespace Foxtable
{
	// Token: 0x020004B3 RID: 1203
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class RibbonTrackBarEventArgs
	{
		// Token: 0x06004DC1 RID: 19905 RVA: 0x00202B56 File Offset: 0x00200D56
		public RibbonTrackBarEventArgs(TrackBar A_0)
		{
			this.OO_O_0o0.O0_0_. = A_0;
		}

		// Token: 0x170011B3 RID: 4531
		// (get) Token: 0x06004DC2 RID: 19906 RVA: 0x00202B65 File Offset: 0x00200D65
		public TrackBar TrackBar
		{
			get
			{
				return this.OO_O_0o0.O0_0_.;
			}
		}

		// Token: 0x0400202D RID: 8237
		private TrackBar <<EMPTY_NAME>>;
	}
}
