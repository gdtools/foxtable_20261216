using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x02000216 RID: 534
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class wPage : wElement, O__O__OoO_
	{
		// Token: 0x06001911 RID: 6417 RVA: 0x000A2CAC File Offset: 0x000A0EAC
		internal wPage(string A_0, string A_1) : base(A_0, A_1)
		{
			this.O0.o0O_. = true;
		}

		// Token: 0x06001912 RID: 6418 RVA: 0x000A2CBD File Offset: 0x000A0EBD
		internal wPage(string A_0, string A_1, bool A_2) : base(A_0, A_1)
		{
			this.O0.o0O_. = true;
			this.O0.o0O_. = A_2;
		}

		// Token: 0x06001913 RID: 6419 RVA: 0x000A2CD8 File Offset: 0x000A0ED8
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void <<EMPTY_NAME>>(StringBuilder A_0, wui A_1)
		{
			A_0.Append(string.Concat(new string[]
			{
				"<div  id='",
				base.ID,
				"' name='",
				base.ID,
				"'"
			}));
			if (Operators.CompareString(base.Attribute, "", true) > 0)
			{
				A_0.Append(" " + base.Attribute);
			}
			if (Operators.CompareString(base.Class, "", true) > 0)
			{
				A_0.Append(" class='fox_page" + base.Class + "'");
			}
			else
			{
				A_0.Append(" class='fox_page'");
			}
			if (!this.O0.o0O_.)
			{
				A_0.Append(" style='display:none'");
			}
			A_0.AppendLine(">");
			try
			{
				foreach (wElement wElement in A_1.OoOOO_.o..Values)
				{
					if (Operators.CompareString(wElement.PID, base.ID, true) == 0)
					{
						((O__O__OoO_)wElement).O.O_oO__00_OO.(A_0, A_1);
					}
				}
			}
			finally
			{
				Dictionary<string, wElement>.ValueCollection.Enumerator enumerator;
				((IDisposable)enumerator).Dispose();
			}
			A_0.AppendLine("</div>");
		}

		// Token: 0x04000A89 RID: 2697
		private bool <<EMPTY_NAME>>;
	}
}
