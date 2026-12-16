using System;
using System.ComponentModel;
using System.Text;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x02000221 RID: 545
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class wLabel : wElement, O__O__OoO_
	{
		// Token: 0x06001A57 RID: 6743 RVA: 0x000BAC54 File Offset: 0x000B8E54
		internal wLabel(string A_0, string A_1, string A_2) : base(A_0, A_1)
		{
			this.oO0O.0_o0o_0. = A_2;
		}

		// Token: 0x1700058A RID: 1418
		// (get) Token: 0x06001A58 RID: 6744 RVA: 0x000BAC65 File Offset: 0x000B8E65
		private string BaseClass
		{
			get
			{
				return "weui_label";
			}
		}

		// Token: 0x06001A59 RID: 6745 RVA: 0x000BAC6C File Offset: 0x000B8E6C
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void <<EMPTY_NAME>>(StringBuilder A_0, wui A_1)
		{
			string text = "<label";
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
			text = text + ">" + this.oO0O.0_o0o_0. + "</label>";
			A_0.AppendLine(text);
		}

		// Token: 0x04000B10 RID: 2832
		private string <<EMPTY_NAME>>;
	}
}
