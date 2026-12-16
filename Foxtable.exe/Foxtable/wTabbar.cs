using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x0200022E RID: 558
	[o_00__("A0081")]
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class wTabbar : wElement, O__O__OoO_
	{
		// Token: 0x06001AA8 RID: 6824 RVA: 0x000BCBED File Offset: 0x000BADED
		internal wTabbar(string A_0, string A_1, int A_2) : base(A_0, A_1)
		{
			this.o.00O_O. = new List<wTabButton>();
			this.o.00O_O. = new List<wPage>();
			this.ooOO.o0. = A_2;
		}

		/// <summary>
		/// 增加页面
		/// </summary>
		/// <param name="id">页面ID</param>
		/// <param name="text">页面按钮标题</param>
		/// <param name="image">可选参数，页面按钮图片</param>
		/// <returns></returns>
		// Token: 0x06001AA9 RID: 6825 RVA: 0x000BCC14 File Offset: 0x000BAE14
		public wPage AddPage(string id, string text, string image = "")
		{
			wTabButton item = new wTabButton(base.ID, id + "_btn", text, id, image, "");
			this.o.00O_O..Add(item);
			wPage wPage = new wPage(base.ID, id, this.o.00O_O..Count == 0);
			this.o.00O_O..Add(wPage);
			return wPage;
		}

		/// <summary>
		/// 添加按钮
		/// </summary>
		/// <param name="id">按钮ID</param>
		/// <param name="text">按钮标题</param>
		/// <param name="image">按钮图片</param>
		/// <param name="href">可选参数，指定单击按钮之后跳转的目标网页的URL</param>
		/// <returns></returns>
		// Token: 0x06001AAA RID: 6826 RVA: 0x000BCC74 File Offset: 0x000BAE74
		public wTabButton AddButton(string id, string text, string image = "", string href = "")
		{
			wTabButton wTabButton = new wTabButton(base.ID, id, text, "", image, href);
			this.o.00O_O..Add(wTabButton);
			return wTabButton;
		}

		// Token: 0x06001AAB RID: 6827 RVA: 0x000BCCA4 File Offset: 0x000BAEA4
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

		// Token: 0x04000B3D RID: 2877
		private int <<EMPTY_NAME>>;

		// Token: 0x04000B3E RID: 2878
		private List<wTabButton> <<EMPTY_NAME>>;

		// Token: 0x04000B3F RID: 2879
		private List<wPage> <<EMPTY_NAME>>;
	}
}
