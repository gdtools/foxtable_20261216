using System;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable.WinForm
{
	// Token: 0x020004F3 RID: 1267
	public class InlineTree : Control
	{
		// Token: 0x0600511F RID: 20767 RVA: 0x0021A33D File Offset: 0x0021853D
		internal InlineTree(o__OO__O0_ooO A_0) : base(A_0, ControlTypeEnum.InlineTree)
		{
			this.oO_o0oO0O.oO. = A_0;
			A_0.O_0Oo._Ooo_. = true;
		}

		// Token: 0x06005120 RID: 20768 RVA: 0x0021A356 File Offset: 0x00218556
		[o_00__("3371")]
		public void BuildBOMTree(Table Table, InlineTreeSetting Setting)
		{
			Setting.Unique = true;
			this.oO_o0oO0O.oO.(Table, Setting, OO_OOo_00.O.O_oO__00_OO.);
		}

		// Token: 0x06005121 RID: 20769 RVA: 0x0021A368 File Offset: 0x00218568
		[o_00__("3372")]
		public void BuildFilterTree(Table Table, InlineTreeSetting Setting)
		{
			this.oO_o0oO0O.oO.(Table, Setting, OO_OOo_00.Oo.Oo0O_O_o_O.);
		}

		// Token: 0x06005122 RID: 20770 RVA: 0x0021A374 File Offset: 0x00218574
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

		// Token: 0x040021C1 RID: 8641
		private o__OO__O0_ooO <<EMPTY_NAME>>;
	}
}
