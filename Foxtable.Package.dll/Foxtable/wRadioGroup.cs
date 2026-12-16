using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x0200021C RID: 540
	[o_00__("A0052")]
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class wRadioGroup : wElement, O__O__OoO_
	{
		// Token: 0x0600192D RID: 6445 RVA: 0x000A3A8E File Offset: 0x000A1C8E
		internal wRadioGroup(string A_0, string A_1) : base(A_0, A_1)
		{
			this.oo.O0o_oo. = new List<wRadion>();
		}

		// Token: 0x17000592 RID: 1426
		// (get) Token: 0x0600192E RID: 6446 RVA: 0x000A3AA3 File Offset: 0x000A1CA3
		private string BaseClass
		{
			get
			{
				return "weui_cells weui_cells_radio";
			}
		}

		// Token: 0x0600192F RID: 6447 RVA: 0x000A3AAA File Offset: 0x000A1CAA
		internal wRadioGroup(string A_0, string A_1, string A_2) : base(A_0, A_1)
		{
			this.oo.O0o_oo. = new List<wRadion>();
			this.oo.O0o_oo. = A_2;
		}

		// Token: 0x06001930 RID: 6448 RVA: 0x000A3AC8 File Offset: 0x000A1CC8
		public wRadion Add(string ID, string Text, bool Checked = false)
		{
			wRadion wRadion = new wRadion(base.ID, ID, Text, Checked);
			this.oo.O0o_oo..Add(wRadion);
			return wRadion;
		}

		// Token: 0x06001931 RID: 6449 RVA: 0x000A3AF4 File Offset: 0x000A1CF4
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void <<EMPTY_NAME>>(StringBuilder A_0, wui A_1)
		{
			if (Operators.CompareString(this.oo.O0o_oo., "", true) > 0)
			{
				A_0.AppendLine("<div class='fox_group'>");
				new wGroupTitle(base.ID, "", this.oo.O0o_oo.).o.oo_O00oOo0.(A_0, A_1);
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
			A_0.AppendLine(text);
			try
			{
				foreach (wRadion wRadion in this.oo.O0o_oo.)
				{
					wRadion.oo.O0o_oo.(A_0, A_1);
				}
			}
			finally
			{
				List<wRadion>.Enumerator enumerator;
				((IDisposable)enumerator).Dispose();
			}
			A_0.AppendLine("</div>");
			if (Operators.CompareString(this.oo.O0o_oo., "", true) > 0)
			{
				A_0.AppendLine("</div>");
			}
		}

		// Token: 0x04000A9D RID: 2717
		private string <<EMPTY_NAME>>;

		// Token: 0x04000A9E RID: 2718
		private List<wRadion> <<EMPTY_NAME>>;
	}
}
