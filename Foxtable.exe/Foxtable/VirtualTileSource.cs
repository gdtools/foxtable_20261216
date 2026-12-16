using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using C1.Win.Interop;
using C1.Win.Map;
using Foxtable.WinForm;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x0200016D RID: 365
	[ComVisible(true)]
	public class VirtualTileSource : IMapVirtualSource
	{
		// Token: 0x17000302 RID: 770
		// (get) Token: 0x060010F1 RID: 4337 RVA: 0x0007EDB3 File Offset: 0x0007CFB3
		// (set) Token: 0x060010F2 RID: 4338 RVA: 0x0007EDBB File Offset: 0x0007CFBB
		internal GeoMap Map { get; set; }

		// Token: 0x17000303 RID: 771
		// (get) Token: 0x060010F3 RID: 4339 RVA: 0x0007EDC4 File Offset: 0x0007CFC4
		// (set) Token: 0x060010F4 RID: 4340 RVA: 0x0007EDCC File Offset: 0x0007CFCC
		internal VirtualLayer layer { get; set; }

		// Token: 0x060010F5 RID: 4341 RVA: 0x0007EDD5 File Offset: 0x0007CFD5
		internal VirtualTileSource(GeoMap A_0, VirtualLayer A_1)
		{
			this.Map = A_0;
			this.layer = A_1;
		}

		// Token: 0x060010F6 RID: 4342 RVA: 0x0007EDEC File Offset: 0x0007CFEC
		public IEnumerable<VectorItem> Request(double minZoom, double maxZoom, Point lowerLeft, Point upperRight)
		{
			IEnumerable<VectorItem> result;
			if (this.Map.Viewport.Zoom < this.layer.MinZoom)
			{
				result = null;
			}
			else if (this.Map.Viewport.Zoom > this.layer.MaxZoom)
			{
				result = null;
			}
			else
			{
				Map a_ = new Map(this.Map);
				Foxtable.WinForm.Form form = null;
				System.Windows.Forms.Control parent = this.Map.Parent;
				while (parent != null)
				{
					if (parent is FormPanel)
					{
						form = OO_00oOO.Forms[parent.Name];
						break;
					}
				}
				GetVirtualItemsEventArgs getVirtualItemsEventArgs = new GetVirtualItemsEventArgs(a_, this.layer, form, lowerLeft, upperRight);
				string a_2 = "GetVirtualItems_" + Conversions.ToString(this.Map.Tag);
				O00O0_oo_.OOoo0_00.O0o_O.(form.O0_o_O.oOo., a_2, new object[]
				{
					getVirtualItemsEventArgs
				}, false, form.mmname + "," + this.Map.Name, false);
				result = getVirtualItemsEventArgs.Items;
			}
			return result;
		}

		// Token: 0x0400068E RID: 1678
		[CompilerGenerated]
		private GeoMap <<EMPTY_NAME>>;

		// Token: 0x0400068F RID: 1679
		[CompilerGenerated]
		private VirtualLayer <<EMPTY_NAME>>;
	}
}
