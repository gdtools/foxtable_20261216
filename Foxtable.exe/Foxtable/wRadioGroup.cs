using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x02000229 RID: 553
	[EditorBrowsable(EditorBrowsableState.Never)]
	[o_00__("A0052")]
	public class wRadioGroup : wElement, O__O__OoO_
	{
		// Token: 0x06001A7C RID: 6780 RVA: 0x000BBEB6 File Offset: 0x000BA0B6
		internal wRadioGroup(string A_0, string A_1) : base(A_0, A_1)
		{
			this.oo.O0o_oo. = new List<wRadion>();
		}

		// Token: 0x17000593 RID: 1427
		// (get) Token: 0x06001A7D RID: 6781 RVA: 0x000BBECB File Offset: 0x000BA0CB
		private string BaseClass
		{
			get
			{
				return "weui_cells weui_cells_radio";
			}
		}

		// Token: 0x06001A7E RID: 6782 RVA: 0x000BBED2 File Offset: 0x000BA0D2
		internal wRadioGroup(string A_0, string A_1, string A_2) : base(A_0, A_1)
		{
			this.oo.O0o_oo. = new List<wRadion>();
			this.oo.O0o_oo. = A_2;
		}

		/// <summary>
		/// 增加单选列表项
		/// </summary>
		/// <param name="ID">列表项ID</param>
		/// <param name="Text">单选列表项的文本内容</param>
		/// <param name="Checked">逻辑型，可选参数，单选列表项默认是否勾选</param>
		// Token: 0x06001A7F RID: 6783 RVA: 0x000BBEF0 File Offset: 0x000BA0F0
		public wRadion Add(string ID, string Text, bool Checked = false)
		{
			wRadion wRadion = new wRadion(base.ID, ID, Text, Checked);
			this.oo.O0o_oo..Add(wRadion);
			return wRadion;
		}

		// Token: 0x06001A80 RID: 6784 RVA: 0x000BBF1C File Offset: 0x000BA11C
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

		// Token: 0x04000B2A RID: 2858
		private string <<EMPTY_NAME>>;

		// Token: 0x04000B2B RID: 2859
		private List<wRadion> <<EMPTY_NAME>>;
	}
}
