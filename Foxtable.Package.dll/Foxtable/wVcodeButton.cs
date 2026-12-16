using System;
using System.ComponentModel;
using System.Text;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x0200022E RID: 558
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class wVcodeButton : wElement, O__O__OoO_
	{
		// Token: 0x06001A0E RID: 6670 RVA: 0x000A81D8 File Offset: 0x000A63D8
		internal wVcodeButton(string A_0, string A_1, string A_2) : base(A_0, A_1)
		{
			this.O0o0_O_.0oO_o. = A_2;
		}

		// Token: 0x170005D3 RID: 1491
		// (get) Token: 0x06001A0F RID: 6671 RVA: 0x000A81E9 File Offset: 0x000A63E9
		private string BaseClass
		{
			get
			{
				return "weui-vcode-btn";
			}
		}

		// Token: 0x06001A10 RID: 6672 RVA: 0x000A81F0 File Offset: 0x000A63F0
		public void <<EMPTY_NAME>>(StringBuilder A_0, wui A_1)
		{
			string text = "<a href='javascript:;'";
			if (Operators.CompareString(base.Class, "", true) == 0)
			{
				text = text + " class='" + this.BaseClass + "'";
			}
			else
			{
				text = string.Concat(new string[]
				{
					text,
					" class='",
					this.BaseClass,
					" ",
					base.Class,
					"'"
				});
			}
			text = string.Concat(new string[]
			{
				text,
				" name='",
				base.ID,
				"' id='",
				base.ID,
				"'"
			});
			if (Operators.CompareString(base.Attribute, "", true) > 0)
			{
				text = text + " " + base.Attribute;
			}
			text = text + ">" + this.O0o0_O_.0oO_o. + "</a>";
			A_0.AppendLine(text);
		}

		// Token: 0x04000AFA RID: 2810
		private string <<EMPTY_NAME>>;
	}
}
