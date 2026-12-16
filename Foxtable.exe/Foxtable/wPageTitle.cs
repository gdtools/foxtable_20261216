using System;
using System.ComponentModel;
using System.Text;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x02000224 RID: 548
	[EditorBrowsable(EditorBrowsableState.Never)]
	[o_00__("A0075")]
	public class wPageTitle : wElement, O__O__OoO_
	{
		// Token: 0x06001A63 RID: 6755 RVA: 0x000BB244 File Offset: 0x000B9444
		internal wPageTitle(string A_0, string A_1, string A_2, string A_3) : base(A_0, A_1)
		{
			this.O0.o0O_. = A_2;
			this.oO._O0OOo_. = A_3;
		}

		// Token: 0x06001A64 RID: 6756 RVA: 0x000BB260 File Offset: 0x000B9460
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

		// Token: 0x04000B17 RID: 2839
		private string <<EMPTY_NAME>>;

		// Token: 0x04000B18 RID: 2840
		private string <<EMPTY_NAME>>;
	}
}
