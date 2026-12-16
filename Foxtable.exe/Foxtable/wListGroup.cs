using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x02000217 RID: 535
	[o_00__("A0076")]
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class wListGroup : wElement, O__O__OoO_
	{
		// Token: 0x06001A01 RID: 6657 RVA: 0x000B9695 File Offset: 0x000B7895
		internal wListGroup(string A_0, string A_1, string A_2) : base(A_0, A_1)
		{
			this.oO0O.0_o0o_0. = new List<wListIem>();
			this.oO0O.0_o0o_0. = A_2;
		}

		// Token: 0x17000570 RID: 1392
		// (get) Token: 0x06001A02 RID: 6658 RVA: 0x000B96B4 File Offset: 0x000B78B4
		private string BaseClass
		{
			get
			{
				string result;
				if (this.Link)
				{
					result = "weui_cells weui_cells_access";
				}
				else
				{
					result = "weui_cells";
				}
				return result;
			}
		}

		// Token: 0x17000571 RID: 1393
		// (get) Token: 0x06001A03 RID: 6659 RVA: 0x000B96D8 File Offset: 0x000B78D8
		private bool Link
		{
			get
			{
				try
				{
					List<wListIem>.Enumerator enumerator = this.oO0O.0_o0o_0..GetEnumerator();
					while (enumerator.MoveNext())
					{
						if (Operators.CompareString(enumerator.Current.Href, "", true) > 0)
						{
							return true;
						}
					}
				}
				finally
				{
					List<wListIem>.Enumerator enumerator;
					((IDisposable)enumerator).Dispose();
				}
				return false;
			}
		}

		/// <summary>
		/// 增加列表项
		/// </summary>
		/// <param name="ID">列表ID</param>
		/// <param name="Content">列表内容</param>
		/// <param name="Description">列表说明</param>
		/// <param name="href">链接地址</param>
		/// <param name="image">图表</param>
		// Token: 0x06001A04 RID: 6660 RVA: 0x000B9740 File Offset: 0x000B7940
		public wListIem Add(string ID, string Content, string Description = "", string href = "", string image = "")
		{
			wListIem wListIem = new wListIem(base.ID, ID, Content, Description, href, image);
			this.oO0O.0_o0o_0..Add(wListIem);
			return wListIem;
		}

		// Token: 0x06001A05 RID: 6661 RVA: 0x000B9770 File Offset: 0x000B7970
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void BuildHtml(StringBuilder sb, wui wui)
		{
			if (Operators.CompareString(this.oO0O.0_o0o_0., "", true) > 0)
			{
				sb.AppendLine("<div class='fox_group'>");
				new wGroupTitle(base.ID, "", this.oO0O.0_o0o_0.).o.oo_O00oOo0.(sb, wui);
			}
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
			sb.AppendLine(text);
			try
			{
				foreach (wListIem wListIem in this.oO0O.0_o0o_0.)
				{
					wListIem.oO0O.0_o0o_0.(sb, wui);
				}
			}
			finally
			{
				List<wListIem>.Enumerator enumerator;
				((IDisposable)enumerator).Dispose();
			}
			sb.AppendLine("</div>");
			if (Operators.CompareString(this.oO0O.0_o0o_0., "", true) > 0)
			{
				sb.AppendLine("</div>");
			}
		}

		// Token: 0x04000AEF RID: 2799
		private string <<EMPTY_NAME>>;

		// Token: 0x04000AF0 RID: 2800
		private List<wListIem> <<EMPTY_NAME>>;
	}
}
