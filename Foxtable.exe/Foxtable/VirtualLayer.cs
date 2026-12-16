using System;
using System.Runtime.InteropServices;
using C1.Win.Map;

namespace Foxtable
{
	// Token: 0x0200016C RID: 364
	[ComVisible(true)]
	public class VirtualLayer : VirtualLayer
	{
		// Token: 0x060010EE RID: 4334 RVA: 0x0007ED00 File Offset: 0x0007CF00
		internal VirtualLayer(GeoMap A_0, double A_1)
		{
			base.MinZoom = A_1;
			base.Slices.Add(new MapSlice(0.0, 1, 1));
			base.Slices.Add(new MapSlice(base.MinZoom, 720, 720));
			base.ItemsSource = new VirtualTileSource(A_0, this);
		}

		// Token: 0x060010EF RID: 4335 RVA: 0x0007ED62 File Offset: 0x0007CF62
		internal VirtualLayer(GeoMap A_0, double A_1, double A_2) : this(A_0, A_1)
		{
			base.MaxZoom = A_2;
		}

		// Token: 0x060010F0 RID: 4336 RVA: 0x0007ED73 File Offset: 0x0007CF73
		public void SetSlices(int longSlices, int latSlices)
		{
			base.Slices.Clear();
			base.Slices.Add(new MapSlice(0.0, 1, 1));
			base.Slices.Add(new MapSlice(base.MinZoom, latSlices, longSlices));
		}
	}
}
