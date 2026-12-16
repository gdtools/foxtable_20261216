using System;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable.WinForm
{
	/// <summary>
	/// 层级树
	/// </summary>
	// Token: 0x02000507 RID: 1287
	public class LayersTree : Control
	{
		// Token: 0x0600540D RID: 21517 RVA: 0x0025738D File Offset: 0x0025558D
		internal LayersTree(O00_0o0 A_0) : base(A_0, ControlTypeEnum.LayersTree)
		{
			this.oO_o0oO0O.oO. = A_0;
			A_0.O_0o___0Oo._O. = true;
		}

		/// <summary>
		/// 生成层级BOM树
		/// </summary>
		/// <param name="Table">基于此Table生成层级BOM树</param>
		/// <param name="Setting">LayerTreeSetting类型，用于设置层级BOM树</param>
		// Token: 0x0600540E RID: 21518 RVA: 0x002573A6 File Offset: 0x002555A6
		[o_00__("3373")]
		public void BuildBOMTree(Table Table, LayerTreeSetting Setting)
		{
			Setting.Unique = true;
			this.oO_o0oO0O.oO.(Table, Setting, OO_OOo_00.O.O_oO__00_OO.);
		}

		/// <summary>
		/// 生成层级筛选树
		/// </summary>
		/// <param name="Table">基于此Table生成层级筛选树</param>
		/// <param name="Setting">LayerTreeSetting类型，用于设置层级筛选树</param>
		// Token: 0x0600540F RID: 21519 RVA: 0x002573B8 File Offset: 0x002555B8
		[o_00__("3374")]
		public void BuildFilterTree(Table Table, LayerTreeSetting Setting)
		{
			this.oO_o0oO0O.oO.(Table, Setting, OO_OOo_00.Oo.Oo0O_O_o_O.);
		}

		// Token: 0x06005410 RID: 21520 RVA: 0x002573C4 File Offset: 0x002555C4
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

		// Token: 0x040022B4 RID: 8884
		private O00_0o0 <<EMPTY_NAME>>;
	}
}
