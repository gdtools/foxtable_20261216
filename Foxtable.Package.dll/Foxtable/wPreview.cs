using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x0200021A RID: 538
	[o_00__("A0085")]
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class wPreview : wElement, O__O__OoO_
	{
		// Token: 0x06001924 RID: 6436 RVA: 0x000A3534 File Offset: 0x000A1734
		internal wPreview(string A_0, string A_1, string A_2 = "", string A_3 = "") : base(A_0, A_1)
		{
			this.o0_._o_o. = new List<string>();
			this.oOo00oO_o0_O._. = new List<string>();
			this.o0_._o_o. = A_2;
			this.oOo00oO_o0_O._. = A_3;
		}

		// Token: 0x06001925 RID: 6437 RVA: 0x000A3564 File Offset: 0x000A1764
		public void AddItem(string Label, string Value, string Attribute = "")
		{
			if (Operators.CompareString(Attribute, "", true) > 0)
			{
				Attribute = " " + Attribute;
			}
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendLine("<div class='weui-form-preview__item'" + Attribute + ">");
			stringBuilder.AppendLine("<label class='weui-form-preview__label'>" + Label + "</label>");
			stringBuilder.AppendLine("<span class='weui-form-preview__value'>" + Value + "</span>");
			stringBuilder.AppendLine("</div>");
			this.o0_._o_o..Add(stringBuilder.ToString());
		}

		// Token: 0x06001926 RID: 6438 RVA: 0x000A35F8 File Offset: 0x000A17F8
		public void AddButton(string Text, string Href, int Type = 1, string Attribute = "")
		{
			StringBuilder stringBuilder = new StringBuilder();
			if (Operators.CompareString(Attribute, "", true) > 0)
			{
				Attribute = " " + Attribute;
			}
			if (Operators.CompareString(Href, "", true) > 0)
			{
				stringBuilder.Append("<a");
			}
			else
			{
				stringBuilder.Append("<button ");
			}
			stringBuilder.Append(" class='weui-form-preview__btn");
			if (Type == 0)
			{
				stringBuilder.Append(" weui-form-preview__btn_default'");
			}
			else
			{
				stringBuilder.Append(" weui-form-preview__btn_primary'");
			}
			stringBuilder.Append(Attribute);
			if (Operators.CompareString(Href, "", true) > 0)
			{
				stringBuilder.AppendLine(string.Concat(new string[]
				{
					" href='",
					Href,
					"'>",
					Text,
					"</a>"
				}));
			}
			else
			{
				stringBuilder.AppendLine(">" + Text + "</button>");
			}
			this.oOo00oO_o0_O._..Add(stringBuilder.ToString());
		}

		// Token: 0x06001927 RID: 6439 RVA: 0x000A36F0 File Offset: 0x000A18F0
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void <<EMPTY_NAME>>(StringBuilder A_0, wui A_1)
		{
			A_0.Append("<div class='weui-form-preview");
			if (Operators.CompareString(base.Class, "", true) > 0)
			{
				A_0.Append(" " + base.Class);
			}
			A_0.Append("'");
			if (Operators.CompareString(base.Attribute, "", true) > 0)
			{
				A_0.Append(" " + base.Attribute);
			}
			A_0.AppendLine(">");
			if (Operators.CompareString(this.o0_._o_o., "", true) > 0)
			{
				A_0.AppendLine("<div class='weui-form-preview__hd'>");
				A_0.AppendLine("<label class='weui-form-preview__label'>" + this.o0_._o_o. + "</label>");
				A_0.AppendLine("<em class='weui-form-preview__value'>" + this.oOo00oO_o0_O._. + "</em>");
				A_0.AppendLine("</div>");
			}
			if (this.o0_._o_o..Count > 0)
			{
				A_0.AppendLine("<div class='weui-form-preview__bd'>");
				try
				{
					foreach (string value in this.o0_._o_o.)
					{
						A_0.Append(value);
					}
				}
				finally
				{
					List<string>.Enumerator enumerator;
					((IDisposable)enumerator).Dispose();
				}
				A_0.AppendLine("</div>");
			}
			if (this.oOo00oO_o0_O._..Count > 0)
			{
				A_0.AppendLine("<div class='weui-form-preview__ft'>");
				try
				{
					foreach (string value2 in this.oOo00oO_o0_O._.)
					{
						A_0.Append(value2);
					}
				}
				finally
				{
					List<string>.Enumerator enumerator2;
					((IDisposable)enumerator2).Dispose();
				}
				A_0.AppendLine("</div>");
			}
			A_0.AppendLine("</div>");
		}

		// Token: 0x04000A96 RID: 2710
		private string <<EMPTY_NAME>>;

		// Token: 0x04000A97 RID: 2711
		private string <<EMPTY_NAME>>;

		// Token: 0x04000A98 RID: 2712
		private List<string> <<EMPTY_NAME>>;

		// Token: 0x04000A99 RID: 2713
		private List<string> <<EMPTY_NAME>>;
	}
}
