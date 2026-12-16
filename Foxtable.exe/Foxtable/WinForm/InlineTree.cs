using System;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable.WinForm
{
	/// <summary>
	/// 内联树
	/// </summary>
	// Token: 0x02000506 RID: 1286
	public class InlineTree : Control
	{
		// Token: 0x06005409 RID: 21513 RVA: 0x002571F5 File Offset: 0x002553F5
		internal InlineTree(o__OO__O0_ooO A_0) : base(A_0, ControlTypeEnum.InlineTree)
		{
			this.oO_o0oO0O.oO. = A_0;
			A_0.O_0Oo._Ooo_. = true;
		}

		/// <summary>
		/// 生成内联BOM树
		/// </summary>
		/// <param name="Table">基于此Table生成内联BOM树</param>
		/// <param name="Setting">InlineTreeSetting类型，用于设置BOM树</param>
		// Token: 0x0600540A RID: 21514 RVA: 0x0025720E File Offset: 0x0025540E
		[o_00__("3371")]
		public void BuildBOMTree(Table Table, InlineTreeSetting Setting)
		{
			Setting.Unique = true;
			this.oO_o0oO0O.oO.(Table, Setting, OO_OOo_00.O.O_oO__00_OO.);
		}

		/// <summary>
		/// 生成内联筛选树
		/// </summary>
		/// <param name="Table">基于此Table生成内联筛选树</param>
		/// <param name="Setting">InlineTreeSetting类型，用于设置筛选树</param>
		// Token: 0x0600540B RID: 21515 RVA: 0x00257220 File Offset: 0x00255420
		[o_00__("3372")]
		public void BuildFilterTree(Table Table, InlineTreeSetting Setting)
		{
			this.oO_o0oO0O.oO.(Table, Setting, OO_OOo_00.Oo.Oo0O_O_o_O.);
		}

		// Token: 0x0600540C RID: 21516 RVA: 0x0025722C File Offset: 0x0025542C
		private void <<EMPTY_NAME>>(Table A_0, InlineTreeSetting A_1, OO_OOo_00 A_2)
		{
			this.oO_o0oO0O.oO..o._O0o0o. = A_0;
			this.oO_o0oO0O.oO..o._O0o0o. = A_2;
			this.oO_o0oO0O.oO..o._O0o0o. = A_1.ParentCol;
			this.oO_o0oO0O.oO..OO.0ooo_oO. = A_1.ChildCol;
			this.oO_o0oO0O.oO..o0.__o0Ooo. = A_1.ValueCol;
			if (Operators.CompareString(A_1.TextCol, "", true) > 0)
			{
				this.oO_o0oO0O.oO..o._o_0_0_ooOO. = A_1.TextCol;
			}
			else
			{
				this.oO_o0oO0O.oO..o._o_0_0_ooOO. = A_1.ChildCol;
			}
			this.oO_o0oO0O.oO..OO.0ooo_oO. = A_1.IncludeSub;
			this.oO_o0oO0O.oO..O0_0o00.00oO. = A_1.Subtotal;
			this.oO_o0oO0O.oO..oo.o0_. = A_1.GridTree;
			this.oO_o0oO0O.oO..O_0_.oOo00. = A_1.ExpandTo;
			this.oO_o0oO0O.oO..o00.o_. = A_1.SortCol;
			this.oO_o0oO0O.oO..o._O0o0o. = A_1.SortDesc;
			this.oO_o0oO0O.oO..o0.__o0Ooo. = A_1.Unique;
			this.oO_o0oO0O.oO..o00.o_. = A_1.MergeTotal;
			if (Operators.CompareString(this.oO_o0oO0O.oO..o._O0o0o., "", true) > 0 && Operators.CompareString(this.oO_o0oO0O.oO..OO.0ooo_oO., "", true) > 0)
			{
				this.oO_o0oO0O.oO..O_.oOoO.();
				this.oO_o0oO0O.oO..o_Oo.oO000.();
			}
		}

		// Token: 0x040022B3 RID: 8883
		private o__OO__O0_ooO <<EMPTY_NAME>>;
	}
}
