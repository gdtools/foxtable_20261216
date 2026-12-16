using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x02000204 RID: 516
	[o_00__("A0084")]
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class wActionSheet : wElement, O__O__OoO_
	{
		// Token: 0x06001881 RID: 6273 RVA: 0x000A0204 File Offset: 0x0009E404
		internal wActionSheet(string A_0, string A_1) : base(A_0, A_1)
		{
			this.oOO_._0o0_o_. = new List<wActionMenu>();
		}

		// Token: 0x06001882 RID: 6274 RVA: 0x000A021C File Offset: 0x0009E41C
		public wActionMenu Add(string id, string text, string href = "", bool separator = false)
		{
			wActionMenu wActionMenu = new wActionMenu(base.ID, id, text, href, separator);
			this.oOO_._0o0_o_..Add(wActionMenu);
			return wActionMenu;
		}

		// Token: 0x06001883 RID: 6275 RVA: 0x000A0248 File Offset: 0x0009E448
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
				A_0.Append(" class='fox_actionsheet" + base.Class + "'");
			}
			else
			{
				A_0.Append(" class='fox_actionsheet'");
			}
			A_0.AppendLine(">");
			A_0.AppendLine("<div class='weui_mask_transition fox_mask_transition' style='display:none' id='" + base.ID + "_mask'></div>");
			A_0.AppendLine("<div class='weui_actionsheet' id='" + base.ID + "_sheet'>");
			A_0.AppendLine("<div class='weui_actionsheet_menu'>");
			try
			{
				foreach (wActionMenu wActionMenu in this.oOO_._0o0_o_.)
				{
					wActionMenu.O.o__0.(A_0, A_1);
				}
			}
			finally
			{
				List<wActionMenu>.Enumerator enumerator;
				((IDisposable)enumerator).Dispose();
			}
			A_0.AppendLine("</div>");
			A_0.AppendLine("</div>");
			A_0.AppendLine("</div>");
		}

		// Token: 0x04000A49 RID: 2633
		private List<wActionMenu> <<EMPTY_NAME>>;
	}
}
