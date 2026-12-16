using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x02000211 RID: 529
	[EditorBrowsable(EditorBrowsableState.Never)]
	[o_00__("A0084")]
	public class wActionSheet : wElement, O__O__OoO_
	{
		// Token: 0x060019D0 RID: 6608 RVA: 0x000B862C File Offset: 0x000B682C
		internal wActionSheet(string A_0, string A_1) : base(A_0, A_1)
		{
			this.oOO_._0o0_o_. = new List<wActionMenu>();
		}

		/// <summary>
		/// 增加菜单项
		/// </summary>
		/// <param name="id">菜单项的ID</param>
		/// <param name="text">菜单项的文本内容</param>
		/// <param name="href">可选参数，单击菜单项后要跳转到的目标URL</param>
		/// <param name="separator">可选参数，逻辑型，是否在此菜单项之前显示一个分割条</param>
		/// <returns></returns>
		// Token: 0x060019D1 RID: 6609 RVA: 0x000B8644 File Offset: 0x000B6844
		public wActionMenu Add(string id, string text, string href = "", bool separator = false)
		{
			wActionMenu wActionMenu = new wActionMenu(base.ID, id, text, href, separator);
			this.oOO_._0o0_o_..Add(wActionMenu);
			return wActionMenu;
		}

		// Token: 0x060019D2 RID: 6610 RVA: 0x000B8670 File Offset: 0x000B6870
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

		// Token: 0x04000AD6 RID: 2774
		private List<wActionMenu> <<EMPTY_NAME>>;
	}
}
