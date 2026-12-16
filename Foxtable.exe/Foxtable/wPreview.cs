using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x02000227 RID: 551
	[EditorBrowsable(EditorBrowsableState.Never)]
	[o_00__("A0085")]
	public class wPreview : wElement, O__O__OoO_
	{
		// Token: 0x06001A73 RID: 6771 RVA: 0x000BB95C File Offset: 0x000B9B5C
		internal wPreview(string A_0, string A_1, string A_2 = "", string A_3 = "") : base(A_0, A_1)
		{
			this.o0_._o_o. = new List<string>();
			this.oOo00oO_o0_O._. = new List<string>();
			this.o0_._o_o. = A_2;
			this.oOo00oO_o0_O._. = A_3;
		}

		/// <summary>
		/// 增加项目
		/// </summary>
		/// <param name="Label">项目标题</param>
		/// <param name="Value">项目值</param>
		/// <param name="Attribute">可选参数，项目属性</param>
		// Token: 0x06001A74 RID: 6772 RVA: 0x000BB98C File Offset: 0x000B9B8C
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

		/// <summary>
		/// 在Preview底部增加操作按钮
		/// </summary>
		/// <param name="Text">按钮标题</param>
		/// <param name="Href">单击按钮后要跳转到的目标URL</param>
		/// <param name="Type">可选参数，设置为0按钮文字为灰色，设为1按钮文字为绿色</param>
		/// <param name="Attribute">可选参数，按钮属性</param>
		// Token: 0x06001A75 RID: 6773 RVA: 0x000BBA20 File Offset: 0x000B9C20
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

		// Token: 0x06001A76 RID: 6774 RVA: 0x000BBB18 File Offset: 0x000B9D18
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

		// Token: 0x04000B23 RID: 2851
		private string <<EMPTY_NAME>>;

		// Token: 0x04000B24 RID: 2852
		private string <<EMPTY_NAME>>;

		// Token: 0x04000B25 RID: 2853
		private List<string> <<EMPTY_NAME>>;

		// Token: 0x04000B26 RID: 2854
		private List<string> <<EMPTY_NAME>>;
	}
}
