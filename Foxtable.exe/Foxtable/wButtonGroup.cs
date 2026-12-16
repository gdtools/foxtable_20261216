using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x02000214 RID: 532
	[EditorBrowsable(EditorBrowsableState.Never)]
	[o_00__("A0008")]
	public class wButtonGroup : wElement, O__O__OoO_
	{
		// Token: 0x060019ED RID: 6637 RVA: 0x000B902A File Offset: 0x000B722A
		internal wButtonGroup(string A_0, string A_1, bool A_2) : base(A_0, A_1)
		{
			this.oO00.O_. = new List<wButton>();
			this.oO00.O_. = A_2;
		}

		/// <summary>
		/// 增加按钮
		/// </summary>
		/// <param name="ID">按钮ID</param>
		/// <param name="Text">按钮标题</param>
		// Token: 0x060019EE RID: 6638 RVA: 0x000B9048 File Offset: 0x000B7248
		public wButton Add(string ID, string Text)
		{
			wButton wButton = new wButton(base.ID, ID, Text);
			this.oO00.O_..Add(wButton);
			return wButton;
		}

		/// <summary>
		/// 增加按钮
		/// </summary>
		/// <param name="ID">按钮ID</param>
		/// <param name="Text">按钮标题</param>
		/// <param name="Type">可选参数，字符型，用于指定按钮类型，可用值有"submit"、"reset"、"button"</param>
		// Token: 0x060019EF RID: 6639 RVA: 0x000B9070 File Offset: 0x000B7270
		public wButton Add(string ID, string Text, string Type)
		{
			wButton wButton = new wButton(base.ID, ID, Text, Type);
			this.oO00.O_..Add(wButton);
			return wButton;
		}

		/// <summary>
		/// 增加按钮
		/// </summary>
		/// <param name="ID">按钮ID</param>
		/// <param name="Text">按钮标题</param>
		/// <param name="Type">可选参数，字符型，用于指定按钮类型，可用值有"submit"、"reset"、"button"</param>
		/// <param name="Href">可选参数，字符型，指定单击按钮之后跳转的目标网页的URL</param>
		// Token: 0x060019F0 RID: 6640 RVA: 0x000B909C File Offset: 0x000B729C
		public wButton Add(string ID, string Text, string Type, string Href)
		{
			wButton wButton = new wButton(base.ID, ID, Text, Type, Href);
			this.oO00.O_..Add(wButton);
			return wButton;
		}

		// Token: 0x060019F1 RID: 6641 RVA: 0x000B90C8 File Offset: 0x000B72C8
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void <<EMPTY_NAME>>(StringBuilder A_0, wui A_1)
		{
			if (this.oO00.O_.)
			{
				if (Operators.CompareString(base.Class, "", true) == 0)
				{
					A_0.AppendLine("<div class='fox_v_button_group'>");
				}
				else
				{
					A_0.AppendLine("<div class='fox_v_button_group " + base.Class + "'>");
				}
				try
				{
					foreach (wButton wButton in this.oO00.O_.)
					{
						A_0.AppendLine("<div class = 'fox_v_button'>");
						wButton.Oo0.0O__0o0o00.(A_0, A_1);
						A_0.AppendLine("</div>");
					}
				}
				finally
				{
					List<wButton>.Enumerator enumerator;
					((IDisposable)enumerator).Dispose();
				}
				A_0.AppendLine("</div>");
				return;
			}
			if (Operators.CompareString(base.Class, "", true) == 0)
			{
				A_0.AppendLine("<div class='fox_h_button_group'>");
			}
			else
			{
				A_0.AppendLine("<div class='fox_h_button_group " + base.Class + "'>");
			}
			try
			{
				foreach (wButton wButton2 in this.oO00.O_.)
				{
					A_0.AppendLine("<div class = 'fox_h_button'>");
					wButton2.Oo0.0O__0o0o00.(A_0, A_1);
					A_0.AppendLine("</div>");
				}
			}
			finally
			{
				List<wButton>.Enumerator enumerator2;
				((IDisposable)enumerator2).Dispose();
			}
			A_0.AppendLine("</div>");
		}

		// Token: 0x04000AE5 RID: 2789
		private List<wButton> <<EMPTY_NAME>>;

		// Token: 0x04000AE6 RID: 2790
		private bool <<EMPTY_NAME>>;
	}
}
