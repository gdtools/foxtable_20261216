using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x02000219 RID: 537
	[o_00__("A0078")]
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class wPanelGroup : wElement, O__O__OoO_
	{
		// Token: 0x0600191C RID: 6428 RVA: 0x000A32E8 File Offset: 0x000A14E8
		internal wPanelGroup(string A_0, string A_1, string A_2) : base(A_0, A_1)
		{
			this.o0_._o_o. = new List<wPanel>();
			this.o0_._o_o. = A_2;
		}

		// Token: 0x1700058D RID: 1421
		// (get) Token: 0x0600191D RID: 6429 RVA: 0x000A3304 File Offset: 0x000A1504
		private string BaseClass
		{
			get
			{
				return "weui_panel weui_panel_access";
			}
		}

		// Token: 0x1700058E RID: 1422
		// (get) Token: 0x0600191E RID: 6430 RVA: 0x000A330B File Offset: 0x000A150B
		// (set) Token: 0x0600191F RID: 6431 RVA: 0x000A3313 File Offset: 0x000A1513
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

		// Token: 0x1700058F RID: 1423
		// (get) Token: 0x06001920 RID: 6432 RVA: 0x000A331C File Offset: 0x000A151C
		// (set) Token: 0x06001921 RID: 6433 RVA: 0x000A3324 File Offset: 0x000A1524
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

		// Token: 0x06001922 RID: 6434 RVA: 0x000A3330 File Offset: 0x000A1530
		public wPanel Add(string ID, string Title, string Content, string image = "", string href = "")
		{
			wPanel wPanel = new wPanel(base.ID, ID, Title, Content, image, href);
			this.o0_._o_o..Add(wPanel);
			return wPanel;
		}

		// Token: 0x06001923 RID: 6435 RVA: 0x000A3360 File Offset: 0x000A1560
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

		// Token: 0x04000A92 RID: 2706
		private string <<EMPTY_NAME>>;

		// Token: 0x04000A93 RID: 2707
		private List<wPanel> <<EMPTY_NAME>>;

		// Token: 0x04000A94 RID: 2708
		private string <<EMPTY_NAME>>;

		// Token: 0x04000A95 RID: 2709
		private string <<EMPTY_NAME>>;
	}
}
