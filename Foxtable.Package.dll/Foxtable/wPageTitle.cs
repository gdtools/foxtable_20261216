using System;
using System.ComponentModel;
using System.Text;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x02000217 RID: 535
	[o_00__("A0075")]
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class wPageTitle : wElement, O__O__OoO_
	{
		// Token: 0x06001914 RID: 6420 RVA: 0x000A2E1C File Offset: 0x000A101C
		internal wPageTitle(string A_0, string A_1, string A_2, string A_3) : base(A_0, A_1)
		{
			this.O0.o0O_. = A_2;
			this.oO._O0OOo_. = A_3;
		}

		// Token: 0x06001915 RID: 6421 RVA: 0x000A2E38 File Offset: 0x000A1038
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void <<EMPTY_NAME>>(StringBuilder A_0, wui A_1)
		{
			A_0.AppendLine("<div class='fox_page_header'>");
			A_0.AppendLine("<h1 class='fox_page_title'>" + this.O0.o0O_. + "</h1>");
			if (Operators.CompareString(this.oO._O0OOo_., "", true) > 0)
			{
				A_0.AppendLine("<p class='fox_page_subtitle'>" + this.oO._O0OOo_. + "</p>");
			}
			A_0.AppendLine("</div>");
		}

		// Token: 0x04000A8A RID: 2698
		private string <<EMPTY_NAME>>;

		// Token: 0x04000A8B RID: 2699
		private string <<EMPTY_NAME>>;
	}
}
