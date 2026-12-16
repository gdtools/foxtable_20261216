using System;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable.WinForm
{
	// Token: 0x020004F4 RID: 1268
	public class LayersTree : Control
	{
		// Token: 0x06005123 RID: 20771 RVA: 0x0021A4D5 File Offset: 0x002186D5
		internal LayersTree(O00_0o0 A_0) : base(A_0, ControlTypeEnum.LayersTree)
		{
			this.oO_o0oO0O.oO. = A_0;
			A_0.O_0o___0Oo._O. = true;
		}

		// Token: 0x06005124 RID: 20772 RVA: 0x0021A4EE File Offset: 0x002186EE
		[o_00__("3373")]
		public void BuildBOMTree(Table Table, LayerTreeSetting Setting)
		{
			Setting.Unique = true;
			this.oO_o0oO0O.oO.(Table, Setting, OO_OOo_00.O.O_oO__00_OO.);
		}

		// Token: 0x06005125 RID: 20773 RVA: 0x0021A500 File Offset: 0x00218700
		[o_00__("3374")]
		public void BuildFilterTree(Table Table, LayerTreeSetting Setting)
		{
			this.oO_o0oO0O.oO.(Table, Setting, OO_OOo_00.Oo.Oo0O_O_o_O.);
		}

		// Token: 0x06005126 RID: 20774 RVA: 0x0021A50C File Offset: 0x0021870C
		private void <<EMPTY_NAME>>(Table A_0, LayerTreeSetting A_1, OO_OOo_00 A_2)
		{
			this.oO_o0oO0O.oO..O.Oo0O_OOOo. = A_0;
			this.oO_o0oO0O.oO..O_O_.oooO_. = A_2;
			this.oO_o0oO0O.oO..O.Oo0O_OOOo. = A_1.PathCol;
			this.oO_o0oO0O.oO..O__OO.oO. = A_1.TextCol;
			this.oO_o0oO0O.oO..o_Oo_oo__o0._. = A_1.ValueCol;
			this.oO_o0oO0O.oO..O.Oo0O_OOOo. = A_1.Subtotal;
			this.oO_o0oO0O.oO..OoO.o. = A_1.IncludeSub;
			this.oO_o0oO0O.oO..O.Oo0O_OOOo. = A_1.Separator2;
			this.oO_o0oO0O.oO..O0O.0O_0O0Oo. = A_1.Lengths2;
			this.oO_o0oO0O.oO..O0O.0O_0O0Oo. = A_1.ExpandTo;
			this.oO_o0oO0O.oO..O00.__oo. = A_1.GridTree;
			this.oO_o0oO0O.oO..Oo_._o__. = A_1.SortCol;
			this.oO_o0oO0O.oO..o.OOO_O_oO_. = A_1.SortDesc;
			this.oO_o0oO0O.oO..o_OOOoo.o. = A_1.Unique;
			this.oO_o0oO0O.oO..o_OO0o_o.oO. = A_1.MergeTotal;
			if (Operators.CompareString(this.oO_o0oO0O.oO..O.Oo0O_OOOo., "", true) > 0)
			{
				this.oO_o0oO0O.oO..oOO._0.();
				this.oO_o0oO0O.oO..O_0o0_oO.O0o.();
			}
		}

		// Token: 0x040021C2 RID: 8642
		private O00_0o0 <<EMPTY_NAME>>;
	}
}
