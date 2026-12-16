using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x0200020C RID: 524
	[o_00__("A0053")]
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class wCheckGroup : wElement, O__O__OoO_
	{
		// Token: 0x060018C5 RID: 6341 RVA: 0x000A178B File Offset: 0x0009F98B
		internal wCheckGroup(string A_0, string A_1) : base(A_0, A_1)
		{
			this.o_0.o_. = new List<wCheck>();
		}

		// Token: 0x060018C6 RID: 6342 RVA: 0x000A17A0 File Offset: 0x0009F9A0
		internal wCheckGroup(string A_0, string A_1, string A_2) : base(A_0, A_1)
		{
			this.o_0.o_. = new List<wCheck>();
			this.o_0.o_. = A_2;
		}

		// Token: 0x17000577 RID: 1399
		// (get) Token: 0x060018C7 RID: 6343 RVA: 0x000A17BC File Offset: 0x0009F9BC
		private string BaseClass
		{
			get
			{
				return "weui_cells weui_cells_checkbox";
			}
		}

		// Token: 0x17000578 RID: 1400
		// (get) Token: 0x060018C8 RID: 6344 RVA: 0x000A17C3 File Offset: 0x0009F9C3
		// (set) Token: 0x060018C9 RID: 6345 RVA: 0x000A17CB File Offset: 0x0009F9CB
		public string Text
		{
			get
			{
				return this.o_0.o_.;
			}
			set
			{
				this.o_0.o_. = value;
			}
		}

		// Token: 0x060018CA RID: 6346 RVA: 0x000A17D4 File Offset: 0x0009F9D4
		public wCheck Add(string ID, string Text, bool Checked = false)
		{
			wCheck wCheck = new wCheck(base.ID, ID, Text, Checked);
			this.o_0.o_..Add(wCheck);
			return wCheck;
		}

		// Token: 0x060018CB RID: 6347 RVA: 0x000A1800 File Offset: 0x0009FA00
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void <<EMPTY_NAME>>(StringBuilder A_0, wui A_1)
		{
			if (Operators.CompareString(this.Text, "", true) > 0)
			{
				A_0.AppendLine("<div class='fox_group'>");
				new wGroupTitle(base.ID, "", this.Text).o.oo_O00oOo0.(A_0, A_1);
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
				foreach (wCheck wCheck in this.o_0.o_.)
				{
					wCheck.oO00.O_.(A_0, A_1);
				}
			}
			finally
			{
				List<wCheck>.Enumerator enumerator;
				((IDisposable)enumerator).Dispose();
			}
			A_0.AppendLine("</div>");
			if (Operators.CompareString(this.Text, "", true) > 0)
			{
				A_0.AppendLine("</div>");
			}
		}

		// Token: 0x04000A69 RID: 2665
		private string <<EMPTY_NAME>>;

		// Token: 0x04000A6A RID: 2666
		private List<wCheck> <<EMPTY_NAME>>;
	}
}
