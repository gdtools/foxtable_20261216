using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x02000207 RID: 519
	[EditorBrowsable(EditorBrowsableState.Never)]
	[o_00__("A0008")]
	public class wButtonGroup : wElement, O__O__OoO_
	{
		// Token: 0x0600189E RID: 6302 RVA: 0x000A0C02 File Offset: 0x0009EE02
		internal wButtonGroup(string A_0, string A_1, bool A_2) : base(A_0, A_1)
		{
			this.oO00.O_. = new List<wButton>();
			this.oO00.O_. = A_2;
		}

		// Token: 0x0600189F RID: 6303 RVA: 0x000A0C20 File Offset: 0x0009EE20
		public wButton Add(string ID, string Text)
		{
			wButton wButton = new wButton(base.ID, ID, Text);
			this.oO00.O_..Add(wButton);
			return wButton;
		}

		// Token: 0x060018A0 RID: 6304 RVA: 0x000A0C48 File Offset: 0x0009EE48
		public wButton Add(string ID, string Text, string Type)
		{
			wButton wButton = new wButton(base.ID, ID, Text, Type);
			this.oO00.O_..Add(wButton);
			return wButton;
		}

		// Token: 0x060018A1 RID: 6305 RVA: 0x000A0C74 File Offset: 0x0009EE74
		public wButton Add(string ID, string Text, string Type, string Href)
		{
			wButton wButton = new wButton(base.ID, ID, Text, Type, Href);
			this.oO00.O_..Add(wButton);
			return wButton;
		}

		// Token: 0x060018A2 RID: 6306 RVA: 0x000A0CA0 File Offset: 0x0009EEA0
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

		// Token: 0x04000A58 RID: 2648
		private List<wButton> <<EMPTY_NAME>>;

		// Token: 0x04000A59 RID: 2649
		private bool <<EMPTY_NAME>>;
	}
}
