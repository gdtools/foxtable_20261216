using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x02000219 RID: 537
	[EditorBrowsable(EditorBrowsableState.Never)]
	[o_00__("A0053")]
	public class wCheckGroup : wElement, O__O__OoO_
	{
		// Token: 0x06001A14 RID: 6676 RVA: 0x000B9BB3 File Offset: 0x000B7DB3
		internal wCheckGroup(string A_0, string A_1) : base(A_0, A_1)
		{
			this.o_0.o_. = new List<wCheck>();
		}

		// Token: 0x06001A15 RID: 6677 RVA: 0x000B9BC8 File Offset: 0x000B7DC8
		internal wCheckGroup(string A_0, string A_1, string A_2) : base(A_0, A_1)
		{
			this.o_0.o_. = new List<wCheck>();
			this.o_0.o_. = A_2;
		}

		// Token: 0x17000578 RID: 1400
		// (get) Token: 0x06001A16 RID: 6678 RVA: 0x000B9BE4 File Offset: 0x000B7DE4
		private string BaseClass
		{
			get
			{
				return "weui_cells weui_cells_checkbox";
			}
		}

		/// <summary>
		/// 标题
		/// </summary>
		/// <returns></returns>
		// Token: 0x17000579 RID: 1401
		// (get) Token: 0x06001A17 RID: 6679 RVA: 0x000B9BEB File Offset: 0x000B7DEB
		// (set) Token: 0x06001A18 RID: 6680 RVA: 0x000B9BF3 File Offset: 0x000B7DF3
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

		/// <summary>
		/// 增加复选列表项
		/// </summary>
		/// <param name="ID">列表项ID</param>
		/// <param name="Text">复选列表项的文本内容</param>
		/// <param name="Checked">逻辑型，可选参数，复选列表项默认是否勾选</param>
		// Token: 0x06001A19 RID: 6681 RVA: 0x000B9BFC File Offset: 0x000B7DFC
		public wCheck Add(string ID, string Text, bool Checked = false)
		{
			wCheck wCheck = new wCheck(base.ID, ID, Text, Checked);
			this.o_0.o_..Add(wCheck);
			return wCheck;
		}

		// Token: 0x06001A1A RID: 6682 RVA: 0x000B9C28 File Offset: 0x000B7E28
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

		// Token: 0x04000AF6 RID: 2806
		private string <<EMPTY_NAME>>;

		// Token: 0x04000AF7 RID: 2807
		private List<wCheck> <<EMPTY_NAME>>;
	}
}
