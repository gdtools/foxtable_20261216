using System;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using C1.FlexMap;
using Foxtable.WinForm;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x02000169 RID: 361
	public class CustomTileSource : ITileSource
	{
		// Token: 0x170002F9 RID: 761
		// (get) Token: 0x060010DC RID: 4316 RVA: 0x0007EA10 File Offset: 0x0007CC10
		// (set) Token: 0x060010DD RID: 4317 RVA: 0x0007EA18 File Offset: 0x0007CC18
		internal GeoMap Map { get; set; }

		// Token: 0x060010DE RID: 4318 RVA: 0x0007EA21 File Offset: 0x0007CC21
		internal CustomTileSource(GeoMap A_0)
		{
			this.Map = A_0;
		}

		// Token: 0x170002FA RID: 762
		// (get) Token: 0x060010DF RID: 4319 RVA: 0x0007EA30 File Offset: 0x0007CC30
		public int TileWidth
		{
			get
			{
				return 256;
			}
		}

		// Token: 0x170002FB RID: 763
		// (get) Token: 0x060010E0 RID: 4320 RVA: 0x0007EA37 File Offset: 0x0007CC37
		public int TileHeight
		{
			get
			{
				return 256;
			}
		}

		// Token: 0x060010E1 RID: 4321 RVA: 0x0007EA40 File Offset: 0x0007CC40
		public void GetTile(int level, int x, int y, ref string uri, ref object image)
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
			GetMapTileEventArgs getMapTileEventArgs = new GetMapTileEventArgs(a_, form, x, y, level, ref uri, ref image);
			string a_2 = "GetMapTile_" + Conversions.ToString(this.Map.Tag);
			O00O0_oo_.OOoo0_00.O0o_O.(form.O0_o_O.oOo., a_2, new object[]
			{
				getMapTileEventArgs
			}, false, form.mmname + "," + this.Map.Name, false);
			uri = getMapTileEventArgs.URI;
			image = RuntimeHelpers.GetObjectValue(getMapTileEventArgs.Image);
		}

		// Token: 0x04000686 RID: 1670
		[CompilerGenerated]
		private GeoMap <<EMPTY_NAME>>;
	}
}
