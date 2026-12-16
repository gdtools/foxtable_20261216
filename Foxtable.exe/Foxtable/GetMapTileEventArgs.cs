using System;
using System.Runtime.CompilerServices;
using Foxtable.WinForm;

namespace Foxtable
{
	// Token: 0x0200015E RID: 350
	public class GetMapTileEventArgs : ControlEventArgs
	{
		// Token: 0x170002E2 RID: 738
		// (get) Token: 0x060010AA RID: 4266 RVA: 0x0007E3A7 File Offset: 0x0007C5A7
		// (set) Token: 0x060010AB RID: 4267 RVA: 0x0007E3AF File Offset: 0x0007C5AF
		public int Z { get; set; }

		// Token: 0x170002E3 RID: 739
		// (get) Token: 0x060010AC RID: 4268 RVA: 0x0007E3B8 File Offset: 0x0007C5B8
		// (set) Token: 0x060010AD RID: 4269 RVA: 0x0007E3C0 File Offset: 0x0007C5C0
		public int X { get; set; }

		// Token: 0x170002E4 RID: 740
		// (get) Token: 0x060010AE RID: 4270 RVA: 0x0007E3C9 File Offset: 0x0007C5C9
		// (set) Token: 0x060010AF RID: 4271 RVA: 0x0007E3D1 File Offset: 0x0007C5D1
		public int Y { get; set; }

		// Token: 0x170002E5 RID: 741
		// (get) Token: 0x060010B0 RID: 4272 RVA: 0x0007E3DA File Offset: 0x0007C5DA
		// (set) Token: 0x060010B1 RID: 4273 RVA: 0x0007E3E2 File Offset: 0x0007C5E2
		public string URI { get; set; }

		// Token: 0x170002E6 RID: 742
		// (get) Token: 0x060010B2 RID: 4274 RVA: 0x0007E3EB File Offset: 0x0007C5EB
		// (set) Token: 0x060010B3 RID: 4275 RVA: 0x0007E3F3 File Offset: 0x0007C5F3
		public object Image
		{
			[CompilerGenerated]
			get
			{
				return this.O_o.oOO.;
			}
			[CompilerGenerated]
			set
			{
				this.O_o.oOO. = RuntimeHelpers.GetObjectValue(value);
			}
		}

		// Token: 0x060010B4 RID: 4276 RVA: 0x0007E404 File Offset: 0x0007C604
		public GetMapTileEventArgs(Map A_0, Form A_1, int A_2, int A_3, int A_4, ref string A_5, ref object A_6) : base(A_0.BaseControl, A_1)
		{
			this.O_o.oOO. = (GeoMap)A_0.BaseControl;
			this.X = A_2;
			this.Y = A_3;
			this.Z = A_4;
			this.URI = A_5;
			this.Image = RuntimeHelpers.GetObjectValue(A_6);
		}

		// Token: 0x170002E7 RID: 743
		// (get) Token: 0x060010B5 RID: 4277 RVA: 0x0007E45D File Offset: 0x0007C65D
		public GeoMap GeoMap
		{
			get
			{
				return this.O_o.oOO.;
			}
		}

		// Token: 0x04000671 RID: 1649
		private GeoMap <<EMPTY_NAME>>;

		// Token: 0x04000672 RID: 1650
		[CompilerGenerated]
		private int <<EMPTY_NAME>>;

		// Token: 0x04000673 RID: 1651
		[CompilerGenerated]
		private int <<EMPTY_NAME>>;

		// Token: 0x04000674 RID: 1652
		[CompilerGenerated]
		private int <<EMPTY_NAME>>;

		// Token: 0x04000675 RID: 1653
		[CompilerGenerated]
		private string <<EMPTY_NAME>>;

		// Token: 0x04000676 RID: 1654
		[CompilerGenerated]
		private object <<EMPTY_NAME>>;
	}
}
