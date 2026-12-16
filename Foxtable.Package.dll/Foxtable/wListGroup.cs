using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x0200020A RID: 522
	[o_00__("A0076")]
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class wListGroup : wElement, O__O__OoO_
	{
		// Token: 0x060018B2 RID: 6322 RVA: 0x000A126D File Offset: 0x0009F46D
		internal wListGroup(string A_0, string A_1, string A_2) : base(A_0, A_1)
		{
			this.oO0O.0_o0o_0. = new List<wListIem>();
			this.oO0O.0_o0o_0. = A_2;
		}

		// Token: 0x1700056F RID: 1391
		// (get) Token: 0x060018B3 RID: 6323 RVA: 0x000A128C File Offset: 0x0009F48C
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

		// Token: 0x17000570 RID: 1392
		// (get) Token: 0x060018B4 RID: 6324 RVA: 0x000A12B0 File Offset: 0x0009F4B0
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

		// Token: 0x060018B5 RID: 6325 RVA: 0x000A1318 File Offset: 0x0009F518
		public wListIem Add(string ID, string Content, string Description = "", string href = "", string image = "")
		{
			wListIem wListIem = new wListIem(base.ID, ID, Content, Description, href, image);
			this.oO0O.0_o0o_0..Add(wListIem);
			return wListIem;
		}

		// Token: 0x060018B6 RID: 6326 RVA: 0x000A1348 File Offset: 0x0009F548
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

		// Token: 0x04000A62 RID: 2658
		private string <<EMPTY_NAME>>;

		// Token: 0x04000A63 RID: 2659
		private List<wListIem> <<EMPTY_NAME>>;
	}
}
