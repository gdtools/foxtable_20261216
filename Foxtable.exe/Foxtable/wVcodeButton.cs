using System;
using System.ComponentModel;
using System.Text;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x0200023B RID: 571
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class wVcodeButton : wElement, O__O__OoO_
	{
		// Token: 0x06001B5D RID: 7005 RVA: 0x000C0600 File Offset: 0x000BE800
		internal wVcodeButton(string A_0, string A_1, string A_2) : base(A_0, A_1)
		{
			this.O0o0_O_.0oO_o. = A_2;
		}

		// Token: 0x170005D4 RID: 1492
		// (get) Token: 0x06001B5E RID: 7006 RVA: 0x000C0611 File Offset: 0x000BE811
		private string BaseClass
		{
			get
			{
				return "weui-vcode-btn";
			}
		}

		// Token: 0x06001B5F RID: 7007 RVA: 0x000C0618 File Offset: 0x000BE818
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

		// Token: 0x04000B87 RID: 2951
		private string <<EMPTY_NAME>>;
	}
}
