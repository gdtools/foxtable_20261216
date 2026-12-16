using System;
using System.Drawing;
using System.Runtime.CompilerServices;
using C1.Win.Map;
using Foxtable.WinForm;

namespace Foxtable
{
	// Token: 0x0200015E RID: 350
	public class OwerDrawMarkEventArgs : ControlEventArgs
	{
		// Token: 0x170002FC RID: 764
		// (get) Token: 0x06000FE1 RID: 4065 RVA: 0x0006985C File Offset: 0x00067A5C
		public GeoMap GeoMap { get; }

		// Token: 0x170002FD RID: 765
		// (get) Token: 0x06000FE2 RID: 4066 RVA: 0x00069864 File Offset: 0x00067A64
		public Graphics Graphics { get; }

		// Token: 0x170002FE RID: 766
		// (get) Token: 0x06000FE3 RID: 4067 RVA: 0x0006986C File Offset: 0x00067A6C
		// (set) Token: 0x06000FE4 RID: 4068 RVA: 0x00069874 File Offset: 0x00067A74
		public RectangleF Bounds { get; set; }

		// Token: 0x170002FF RID: 767
		// (get) Token: 0x06000FE5 RID: 4069 RVA: 0x0006987D File Offset: 0x00067A7D
		public Style Style { get; }

		// Token: 0x17000300 RID: 768
		// (get) Token: 0x06000FE6 RID: 4070 RVA: 0x00069885 File Offset: 0x00067A85
		public object ShapeTag { get; }

		// Token: 0x06000FE7 RID: 4071 RVA: 0x0006988D File Offset: 0x00067A8D
		public OwerDrawMarkEventArgs(Map A_0, Form A_1, Graphics A_2, RectangleF A_3, Style A_4, object A_5) : base(A_0.BaseControl, A_1)
		{
			this.GeoMap = (GeoMap)A_0.BaseControl;
			this.Graphics = A_2;
			this.Bounds = A_3;
			this.Style = A_4;
			this.ShapeTag = A_5;
		}

		// Token: 0x04000615 RID: 1557
		[CompilerGenerated]
		private GeoMap <<EMPTY_NAME>>;

		// Token: 0x04000616 RID: 1558
		[CompilerGenerated]
		private Graphics <<EMPTY_NAME>>;

		// Token: 0x04000617 RID: 1559
		[CompilerGenerated]
		private RectangleF <<EMPTY_NAME>>;

		// Token: 0x04000618 RID: 1560
		[CompilerGenerated]
		private Style <<EMPTY_NAME>>;

		// Token: 0x04000619 RID: 1561
		[CompilerGenerated]
		private object <<EMPTY_NAME>>;
	}
}
