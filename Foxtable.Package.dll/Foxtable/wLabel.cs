using System;
using System.ComponentModel;
using System.Text;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x02000214 RID: 532
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class wLabel : wElement, O__O__OoO_
	{
		// Token: 0x06001908 RID: 6408 RVA: 0x000A282C File Offset: 0x000A0A2C
		internal wLabel(string A_0, string A_1, string A_2) : base(A_0, A_1)
		{
			this.oO0O.0_o0o_0. = A_2;
		}

		// Token: 0x17000589 RID: 1417
		// (get) Token: 0x06001909 RID: 6409 RVA: 0x000A283D File Offset: 0x000A0A3D
		private string BaseClass
		{
			get
			{
				return "weui_label";
			}
		}

		// Token: 0x0600190A RID: 6410 RVA: 0x000A2844 File Offset: 0x000A0A44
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

		// Token: 0x04000A83 RID: 2691
		private string <<EMPTY_NAME>>;
	}
}
