using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using C1.Win.Interop;
using C1.Win.Map;
using Foxtable.WinForm;

namespace Foxtable
{
	// Token: 0x02000146 RID: 326
	public class GetVirtualItemsEventArgs : ControlEventArgs
	{
		// Token: 0x170002AC RID: 684
		// (get) Token: 0x06001038 RID: 4152 RVA: 0x0007D4E1 File Offset: 0x0007B6E1
		// (set) Token: 0x06001039 RID: 4153 RVA: 0x0007D4E9 File Offset: 0x0007B6E9
		private Point lowerLeft { get; set; }

		// Token: 0x170002AD RID: 685
		// (get) Token: 0x0600103A RID: 4154 RVA: 0x0007D4F2 File Offset: 0x0007B6F2
		// (set) Token: 0x0600103B RID: 4155 RVA: 0x0007D4FA File Offset: 0x0007B6FA
		private Point upperRight { get; set; }

		// Token: 0x170002AE RID: 686
		// (get) Token: 0x0600103C RID: 4156 RVA: 0x0007D503 File Offset: 0x0007B703
		public List<VectorItem> Items { get; }

		// Token: 0x170002AF RID: 687
		// (get) Token: 0x0600103D RID: 4157 RVA: 0x0007D50B File Offset: 0x0007B70B
		public VirtualLayer Layer { get; }

		// Token: 0x0600103E RID: 4158 RVA: 0x0007D514 File Offset: 0x0007B714
		internal GetVirtualItemsEventArgs(Map A_0, VirtualLayer A_1, Form A_2, Point A_3, Point A_4) : base(A_0.BaseControl, A_2)
		{
			this.Items = new List<VectorItem>();
			this.Layer = A_1;
			this.oOo.0ooo0OO. = (GeoMap)A_0.BaseControl;
			this.lowerLeft = A_3;
			this.upperRight = A_4;
		}

		// Token: 0x170002B0 RID: 688
		// (get) Token: 0x0600103F RID: 4159 RVA: 0x0007D561 File Offset: 0x0007B761
		public GeoMap GeoMap
		{
			get
			{
				return this.oOo.0ooo0OO.;
			}
		}

		// Token: 0x170002B1 RID: 689
		// (get) Token: 0x06001040 RID: 4160 RVA: 0x0007D56C File Offset: 0x0007B76C
		public double X1
		{
			get
			{
				return this.lowerLeft.X;
			}
		}

		// Token: 0x170002B2 RID: 690
		// (get) Token: 0x06001041 RID: 4161 RVA: 0x0007D588 File Offset: 0x0007B788
		public double X2
		{
			get
			{
				return this.upperRight.X;
			}
		}

		// Token: 0x170002B3 RID: 691
		// (get) Token: 0x06001042 RID: 4162 RVA: 0x0007D5A4 File Offset: 0x0007B7A4
		public double Y1
		{
			get
			{
				return this.lowerLeft.Y;
			}
		}

		// Token: 0x170002B4 RID: 692
		// (get) Token: 0x06001043 RID: 4163 RVA: 0x0007D5C0 File Offset: 0x0007B7C0
		public double Y2
		{
			get
			{
				return this.upperRight.Y;
			}
		}

		// Token: 0x0400064C RID: 1612
		private GeoMap <<EMPTY_NAME>>;

		// Token: 0x0400064D RID: 1613
		[CompilerGenerated]
		private Point <<EMPTY_NAME>>;

		// Token: 0x0400064E RID: 1614
		[CompilerGenerated]
		private Point <<EMPTY_NAME>>;

		// Token: 0x0400064F RID: 1615
		[CompilerGenerated]
		private List<VectorItem> <<EMPTY_NAME>>;

		// Token: 0x04000650 RID: 1616
		[CompilerGenerated]
		private VirtualLayer <<EMPTY_NAME>>;
	}
}
