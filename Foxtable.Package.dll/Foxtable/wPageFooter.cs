using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x02000202 RID: 514
	[o_00__("A0086")]
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class wPageFooter : wElement, O__O__OoO_
	{
		// Token: 0x0600187A RID: 6266 RVA: 0x0009FE6E File Offset: 0x0009E06E
		internal wPageFooter(string A_0, string A_1, string A_2, int A_3) : base(A_0, A_1)
		{
			this.O0.o0O_. = new List<string>();
			this.O0.o0O_. = A_2;
			this.O0.o0O_. = A_3;
		}

		// Token: 0x0600187B RID: 6267 RVA: 0x0009FE94 File Offset: 0x0009E094
		public void AddLink(string Text, string Href, string Attribute = "")
		{
			StringBuilder stringBuilder = new StringBuilder();
			if (Operators.CompareString(Attribute, "", true) > 0)
			{
				Attribute = " " + Attribute;
			}
			stringBuilder.AppendLine(string.Concat(new string[]
			{
				" <a href='",
				Href,
				"' class='weui-footer__link'",
				Attribute,
				">",
				Text,
				"</a>"
			}));
			this.O0.o0O_..Add(stringBuilder.ToString());
		}

		// Token: 0x0600187C RID: 6268 RVA: 0x0009FF14 File Offset: 0x0009E114
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void <<EMPTY_NAME>>(StringBuilder A_0, wui A_1)
		{
			A_0.Append("<div class='weui-footer");
			if (this.O0.o0O_. == 1)
			{
				A_0.Append(" weui-footer_fixed-bottom");
			}
			if (Operators.CompareString(base.Class, "", true) > 0)
			{
				A_0.Append(" " + base.Class);
			}
			A_0.Append("'");
			if (Operators.CompareString(base.Attribute, "", true) > 0)
			{
				A_0.Append(" " + base.Attribute);
			}
			A_0.AppendLine(">");
			if (this.O0.o0O_..Count > 0)
			{
				A_0.AppendLine("<p class='weui-footer__links'" + base.Attribute + ">");
				try
				{
					foreach (string value in this.O0.o0O_.)
					{
						A_0.Append(value);
					}
				}
				finally
				{
					List<string>.Enumerator enumerator;
					((IDisposable)enumerator).Dispose();
				}
				A_0.AppendLine("</p>");
			}
			if (Operators.CompareString(this.O0.o0O_., "", true) > 0)
			{
				A_0.Append("<p class='weui-footer__text'>");
				A_0.Append(this.O0.o0O_.);
				A_0.AppendLine("</p>");
			}
			A_0.AppendLine("</div>");
		}

		// Token: 0x04000A42 RID: 2626
		private string <<EMPTY_NAME>>;

		// Token: 0x04000A43 RID: 2627
		private List<string> <<EMPTY_NAME>>;

		// Token: 0x04000A44 RID: 2628
		private int <<EMPTY_NAME>>;
	}
}
