using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x02000213 RID: 531
	[o_00__("A0045")]
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class wInputGroup : wElement, O__O__OoO_
	{
		// Token: 0x060018FB RID: 6395 RVA: 0x000A24A5 File Offset: 0x000A06A5
		public wInputGroup(string A_0, string A_1) : base(A_0, A_1)
		{
			this.ooO0o.o_0o. = new List<wElement>();
		}

		// Token: 0x060018FC RID: 6396 RVA: 0x000A24BA File Offset: 0x000A06BA
		public wInputGroup(string A_0, string A_1, string A_2) : base(A_0, A_1)
		{
			this.ooO0o.o_0o. = new List<wElement>();
			this.ooO0o.o_0o. = A_2;
		}

		// Token: 0x17000588 RID: 1416
		// (get) Token: 0x060018FD RID: 6397 RVA: 0x000A24D6 File Offset: 0x000A06D6
		private string BaseClass
		{
			get
			{
				return "weui_cells weui_cells_form";
			}
		}

		// Token: 0x060018FE RID: 6398 RVA: 0x000A24E0 File Offset: 0x000A06E0
		[o_00__("A0045")]
		public wInput AddInput(string id, string label, string type)
		{
			wInput wInput = new wInput(base.ID, id, label, type);
			this.ooO0o.o_0o..Add(wInput);
			return wInput;
		}

		// Token: 0x060018FF RID: 6399 RVA: 0x000A250C File Offset: 0x000A070C
		[o_00__("A0048")]
		public wSelect AddSelect(string id, string label, string options)
		{
			wSelect wSelect = new wSelect(base.ID, id, label, options);
			this.ooO0o.o_0o..Add(wSelect);
			return wSelect;
		}

		// Token: 0x06001900 RID: 6400 RVA: 0x000A2538 File Offset: 0x000A0738
		[o_00__("A0049")]
		public wSwitch AddSwitch(string id, string label, bool @checked = false)
		{
			wSwitch wSwitch = new wSwitch(base.ID, id, label, @checked);
			this.ooO0o.o_0o..Add(wSwitch);
			return wSwitch;
		}

		// Token: 0x06001901 RID: 6401 RVA: 0x000A2564 File Offset: 0x000A0764
		[o_00__("A0050")]
		public wTextArea AddTextArea(string id, int rows = 3)
		{
			wTextArea wTextArea = new wTextArea(base.ID, id, rows);
			this.ooO0o.o_0o..Add(wTextArea);
			return wTextArea;
		}

		// Token: 0x06001902 RID: 6402 RVA: 0x000A258C File Offset: 0x000A078C
		[EditorBrowsable(EditorBrowsableState.Never)]
		public wDataList AddDataList(string id, string Options)
		{
			wDataList wDataList = new wDataList(base.ID, id, Options);
			this.ooO0o.o_0o..Add(wDataList);
			return wDataList;
		}

		// Token: 0x06001903 RID: 6403 RVA: 0x000A25B4 File Offset: 0x000A07B4
		[o_00__("A0054")]
		public wUploader AddUploader(string id, string text, bool multiple = false)
		{
			wUploader wUploader = new wUploader(base.ID, id, text, multiple, "");
			this.ooO0o.o_0o..Add(wUploader);
			return wUploader;
		}

		// Token: 0x06001904 RID: 6404 RVA: 0x000A25E4 File Offset: 0x000A07E4
		[o_00__("A0051")]
		public wInputCell AddInputCell(string ID, int Warn = 0)
		{
			wInputCell wInputCell = new wInputCell(base.ID, ID, Warn);
			this.ooO0o.o_0o..Add(wInputCell);
			return wInputCell;
		}

		// Token: 0x06001905 RID: 6405 RVA: 0x000A260C File Offset: 0x000A080C
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void AddHidenValue(string id, string Value)
		{
			this.AddHiddenValue(id, Value);
		}

		// Token: 0x06001906 RID: 6406 RVA: 0x000A2618 File Offset: 0x000A0818
		[o_00__("A0127")]
		public void AddHiddenValue(string id, string value)
		{
			string a_ = string.Concat(new string[]
			{
				"<input name='",
				id,
				"' id='",
				id,
				"' value='",
				value,
				"' hidden>"
			});
			wRawHtml item = new wRawHtml(base.ID, id, a_);
			this.ooO0o.o_0o..Add(item);
		}

		// Token: 0x06001907 RID: 6407 RVA: 0x000A2678 File Offset: 0x000A0878
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void <<EMPTY_NAME>>(StringBuilder A_0, wui A_1)
		{
			if (Operators.CompareString(this.ooO0o.o_0o., "", true) > 0)
			{
				A_0.AppendLine("<div class='fox_group'>");
				new wGroupTitle(base.ID, "", this.ooO0o.o_0o.).o.oo_O00oOo0.(A_0, A_1);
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
				foreach (wElement wElement in this.ooO0o.o_0o.)
				{
					if (Operators.CompareString(wElement.PID, base.ID, true) == 0)
					{
						((O__O__OoO_)wElement).O.O_oO__00_OO.(A_0, A_1);
					}
				}
			}
			finally
			{
				List<wElement>.Enumerator enumerator;
				((IDisposable)enumerator).Dispose();
			}
			A_0.AppendLine("</div>");
			if (Operators.CompareString(this.ooO0o.o_0o., "", true) > 0)
			{
				A_0.AppendLine("</div>");
			}
		}

		// Token: 0x04000A81 RID: 2689
		private string <<EMPTY_NAME>>;

		// Token: 0x04000A82 RID: 2690
		private List<wElement> <<EMPTY_NAME>>;
	}
}
