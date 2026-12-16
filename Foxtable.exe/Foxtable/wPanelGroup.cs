using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x02000226 RID: 550
	[o_00__("A0078")]
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class wPanelGroup : wElement, O__O__OoO_
	{
		// Token: 0x06001A6B RID: 6763 RVA: 0x000BB710 File Offset: 0x000B9910
		internal wPanelGroup(string A_0, string A_1, string A_2) : base(A_0, A_1)
		{
			this.o0_._o_o. = new List<wPanel>();
			this.o0_._o_o. = A_2;
		}

		// Token: 0x1700058E RID: 1422
		// (get) Token: 0x06001A6C RID: 6764 RVA: 0x000BB72C File Offset: 0x000B992C
		private string BaseClass
		{
			get
			{
				return "weui_panel weui_panel_access";
			}
		}

		/// <summary>
		/// 底部链接标题
		/// </summary>
		/// <returns></returns>
		// Token: 0x1700058F RID: 1423
		// (get) Token: 0x06001A6D RID: 6765 RVA: 0x000BB733 File Offset: 0x000B9933
		// (set) Token: 0x06001A6E RID: 6766 RVA: 0x000BB73B File Offset: 0x000B993B
		public string GroupFoot
		{
			get
			{
				return this.oOo00oO_o0_O._.;
			}
			set
			{
				this.oOo00oO_o0_O._. = value;
			}
		}

		/// <summary>
		/// 底部连接的目标地址
		/// </summary>
		/// <returns></returns>
		// Token: 0x17000590 RID: 1424
		// (get) Token: 0x06001A6F RID: 6767 RVA: 0x000BB744 File Offset: 0x000B9944
		// (set) Token: 0x06001A70 RID: 6768 RVA: 0x000BB74C File Offset: 0x000B994C
		public string GroupHref
		{
			get
			{
				return this.o.oOO_0o.;
			}
			set
			{
				this.o.oOO_0o. = value;
			}
		}

		/// <summary>
		/// 增加组合列表项
		/// </summary>
		/// <param name="ID">列表ID</param>
		/// <param name="Title">列表标题</param>
		/// <param name="Content">列表内容</param>
		/// <param name="image">可选参数，列表图片</param>
		/// <param name="href">可选参数，单击列表要跳转到的目标URL</param>
		// Token: 0x06001A71 RID: 6769 RVA: 0x000BB758 File Offset: 0x000B9958
		public wPanel Add(string ID, string Title, string Content, string image = "", string href = "")
		{
			wPanel wPanel = new wPanel(base.ID, ID, Title, Content, image, href);
			this.o0_._o_o..Add(wPanel);
			return wPanel;
		}

		// Token: 0x06001A72 RID: 6770 RVA: 0x000BB788 File Offset: 0x000B9988
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void <<EMPTY_NAME>>(StringBuilder A_0, wui A_1)
		{
			string text;
			if (Operators.CompareString(base.Class, "", true) == 0)
			{
				text = "<div class='" + this.BaseClass + "'";
			}
			else
			{
				text = string.Concat(new string[]
				{
					"<div class='",
					this.BaseClass,
					" ",
					base.Class,
					"'"
				});
			}
			text = string.Concat(new string[]
			{
				text,
				" id='",
				base.ID,
				"' name='",
				base.ID,
				"'"
			});
			if (Operators.CompareString(base.Attribute, "", true) > 0)
			{
				text = text + " " + base.Attribute;
			}
			text += ">";
			A_0.AppendLine(text);
			if (Operators.CompareString(this.o0_._o_o., "", true) > 0)
			{
				A_0.AppendLine("<div class='weui_panel_hd'>" + this.o0_._o_o. + "</div>");
			}
			A_0.AppendLine("<div class='weui_panel_bd'>");
			try
			{
				foreach (wPanel wPanel in this.o0_._o_o.)
				{
					wPanel.O0.o0O_.(A_0, A_1);
				}
			}
			finally
			{
				List<wPanel>.Enumerator enumerator;
				((IDisposable)enumerator).Dispose();
			}
			if (Operators.CompareString(this.GroupFoot, "", true) > 0)
			{
				A_0.AppendLine(string.Concat(new string[]
				{
					"<a class='weui_panel_ft' href='",
					this.o.oOO_0o.,
					"'>",
					this.GroupFoot,
					" </a>"
				}));
			}
			A_0.AppendLine("</div>");
			A_0.AppendLine("</div>");
		}

		// Token: 0x04000B1F RID: 2847
		private string <<EMPTY_NAME>>;

		// Token: 0x04000B20 RID: 2848
		private List<wPanel> <<EMPTY_NAME>>;

		// Token: 0x04000B21 RID: 2849
		private string <<EMPTY_NAME>>;

		// Token: 0x04000B22 RID: 2850
		private string <<EMPTY_NAME>>;
	}
}
