using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x02000221 RID: 545
	[o_00__("A0081")]
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class wTabbar : wElement, O__O__OoO_
	{
		// Token: 0x06001959 RID: 6489 RVA: 0x000A47C5 File Offset: 0x000A29C5
		internal wTabbar(string A_0, string A_1, int A_2) : base(A_0, A_1)
		{
			this.o.00O_O. = new List<wTabButton>();
			this.o.00O_O. = new List<wPage>();
			this.ooOO.o0. = A_2;
		}

		// Token: 0x0600195A RID: 6490 RVA: 0x000A47EC File Offset: 0x000A29EC
		public wPage AddPage(string id, string text, string image = "")
		{
			wTabButton item = new wTabButton(base.ID, id + "_btn", text, id, image, "");
			this.o.00O_O..Add(item);
			wPage wPage = new wPage(base.ID, id, this.o.00O_O..Count == 0);
			this.o.00O_O..Add(wPage);
			return wPage;
		}

		// Token: 0x0600195B RID: 6491 RVA: 0x000A484C File Offset: 0x000A2A4C
		public wTabButton AddButton(string id, string text, string image = "", string href = "")
		{
			wTabButton wTabButton = new wTabButton(base.ID, id, text, "", image, href);
			this.o.00O_O..Add(wTabButton);
			return wTabButton;
		}

		// Token: 0x0600195C RID: 6492 RVA: 0x000A487C File Offset: 0x000A2A7C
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
			A_0.Append(" class='weui_tab");
			if (Operators.CompareString(base.Class, "", true) > 0)
			{
				A_0.Append(" " + base.Class);
			}
			A_0.Append("'");
			if (Operators.CompareString(base.Attribute, "", true) > 0)
			{
				A_0.Append(" " + base.Attribute);
			}
			A_0.Append(">");
			if (this.ooOO.o0. == 0)
			{
				A_0.AppendLine("<div class='weui_tab_bd' id='" + base.ID + "_pages'>");
				try
				{
					foreach (wPage wPage in this.o.00O_O.)
					{
						wPage.O0.o0O_.(A_0, A_1);
					}
				}
				finally
				{
					List<wPage>.Enumerator enumerator;
					((IDisposable)enumerator).Dispose();
				}
				A_0.AppendLine("</div>");
				A_0.AppendLine(" <div class='weui_tabbar'>");
			}
			else
			{
				A_0.AppendLine("<div class='weui_navbar'>");
			}
			bool flag = true;
			try
			{
				foreach (wTabButton wTabButton in this.o.00O_O.)
				{
					if (flag)
					{
						wTabButton.ooOO.o0. = true;
						flag = false;
					}
					wTabButton.ooOO.o0.(A_0, A_1);
				}
			}
			finally
			{
				List<wTabButton>.Enumerator enumerator2;
				((IDisposable)enumerator2).Dispose();
			}
			A_0.AppendLine("</div>");
			if (this.ooOO.o0. == 1)
			{
				A_0.AppendLine("<div class='weui_tab_bd' id='" + base.ID + "_pages'>");
				try
				{
					foreach (wPage wPage2 in this.o.00O_O.)
					{
						wPage2.O0.o0O_.(A_0, A_1);
					}
				}
				finally
				{
					List<wPage>.Enumerator enumerator3;
					((IDisposable)enumerator3).Dispose();
				}
				A_0.AppendLine("</div>");
			}
			A_0.AppendLine("</div>");
		}

		// Token: 0x04000AB0 RID: 2736
		private int <<EMPTY_NAME>>;

		// Token: 0x04000AB1 RID: 2737
		private List<wTabButton> <<EMPTY_NAME>>;

		// Token: 0x04000AB2 RID: 2738
		private List<wPage> <<EMPTY_NAME>>;
	}
}
