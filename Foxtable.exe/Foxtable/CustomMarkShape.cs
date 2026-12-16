using System;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using C1.Win.Map;
using Foxtable.WinForm;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x0200016A RID: 362
	public class CustomMarkShape : CustomShape
	{
		// Token: 0x170002FC RID: 764
		// (get) Token: 0x060010E2 RID: 4322 RVA: 0x0007EAFE File Offset: 0x0007CCFE
		// (set) Token: 0x060010E3 RID: 4323 RVA: 0x0007EB06 File Offset: 0x0007CD06
		internal GeoMap Map { get; set; }

		// Token: 0x060010E4 RID: 4324 RVA: 0x0007EB0F File Offset: 0x0007CD0F
		internal CustomMarkShape(GeoMap A_0, object A_1)
		{
			this.Map = A_0;
			this.ShapeTag = RuntimeHelpers.GetObjectValue(A_1);
		}

		// Token: 0x060010E5 RID: 4325 RVA: 0x0007EB2C File Offset: 0x0007CD2C
		public override void Draw(Graphics g, RectangleF bounds, Style style)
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
			OwerDrawMarkEventArgs owerDrawMarkEventArgs = new OwerDrawMarkEventArgs(a_, form, g, bounds, style, RuntimeHelpers.GetObjectValue(this.ShapeTag));
			string a_2 = "OwerDrawMark_" + Conversions.ToString(this.Map.Tag);
			O00O0_oo_.OOoo0_00.O0o_O.(form.O0_o_O.oOo., a_2, new object[]
			{
				owerDrawMarkEventArgs
			}, false, form.mmname + "," + this.Map.Name, false);
		}

		// Token: 0x060010E6 RID: 4326 RVA: 0x0007EBDC File Offset: 0x0007CDDC
		public override RectangleF GetDrawingBounds(Graphics g, RectangleF bounds, Style style)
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
			OwerDrawMarkEventArgs owerDrawMarkEventArgs = new OwerDrawMarkEventArgs(a_, form, g, bounds, style, RuntimeHelpers.GetObjectValue(this.ShapeTag));
			string a_2 = "GetDrawingBounds_" + Conversions.ToString(this.Map.Tag);
			O00O0_oo_.OOoo0_00.O0o_O.(form.O0_o_O.oOo., a_2, new object[]
			{
				owerDrawMarkEventArgs
			}, false, form.mmname + "," + this.Map.Name, false);
			return owerDrawMarkEventArgs.Bounds;
		}

		// Token: 0x04000687 RID: 1671
		[CompilerGenerated]
		private GeoMap <<EMPTY_NAME>>;

		// Token: 0x04000688 RID: 1672
		internal object ShapeTag;
	}
}
