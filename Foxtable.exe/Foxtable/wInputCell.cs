using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x0200022A RID: 554
	[EditorBrowsable(EditorBrowsableState.Never)]
	[o_00__("A0051")]
	public class wInputCell : wElement, O__O__OoO_
	{
		// Token: 0x06001A81 RID: 6785 RVA: 0x000BC0B4 File Offset: 0x000BA2B4
		internal wInputCell(string A_0, string A_1, int A_2) : base(A_0, A_1)
		{
			this.ooO0o.o_0o. = new List<wElement>[3];
			this.ooO0o.o_0o. = 1;
			this.OoO_.0. = A_2;
			this.ooO0o.o_0o.[0] = new List<wElement>();
			this.ooO0o.o_0o.[1] = new List<wElement>();
			this.ooO0o.o_0o.[2] = new List<wElement>();
			if (this.OoO_.0. == 2)
			{
				this.AddImage(A_1 + "_wicon", "weui_icon_warn", 2);
			}
		}

		/// <summary>
		/// 增加输入框
		/// </summary>
		/// <param name="id">输入框ID</param>
		/// <param name="type">输入框类型 
		/// 文本为"text"
		/// 密码为"password"
		/// 数值为"number"
		/// 日期为"date"
		/// 时间为"time"
		/// 日期时间为"datetime-local"</param>
		/// <param name="position">输入框位置，0靠左显示，1居中显示，2靠右显示</param>
		// Token: 0x06001A82 RID: 6786 RVA: 0x000BC12C File Offset: 0x000BA32C
		public wInput AddInput(string id, string type, int position)
		{
			wInput result;
			if (position >= 0 && position <= 2)
			{
				wInput wInput = new wInput(base.ID, id, "", type);
				this.ooO0o.o_0o.[position].Add(wInput);
				result = wInput;
			}
			else
			{
				result = null;
			}
			return result;
		}

		/// <summary>
		/// 增加列表框
		/// </summary>
		/// <param name="id">列表输入框ID</param>
		/// <param name="options">列表项目，用符号"|"隔开，例如"大专|本科|硕士|博士"</param>
		/// <param name="position">标签位置，0靠左显示，1居中显示，2靠右显示</param>
		// Token: 0x06001A83 RID: 6787 RVA: 0x000BC16C File Offset: 0x000BA36C
		public wSelect AddSelect(string id, string options, int position)
		{
			wSelect result;
			if (position >= 0 && position <= 2)
			{
				wSelect wSelect = new wSelect(base.ID, id, "", options);
				this.ooO0o.o_0o.[position].Add(wSelect);
				this.ooO0o.o_0o. = true;
				if (position == 0)
				{
					this.OoO_.0. = true;
				}
				result = wSelect;
			}
			else
			{
				result = null;
			}
			return result;
		}

		/// <summary>
		/// 增加标签
		/// </summary>
		/// <param name="id">标签ID</param>
		/// <param name="text">标签内容</param>
		/// <param name="position">标签位置，0靠左显示，1居中显示，2靠右显示</param>
		// Token: 0x06001A84 RID: 6788 RVA: 0x000BC1BC File Offset: 0x000BA3BC
		public wLabel AddLabel(string id, string text, int position)
		{
			wLabel result;
			if (position >= 0 && position <= 2)
			{
				wLabel wLabel = new wLabel(base.ID, id, text);
				this.ooO0o.o_0o.[position].Add(wLabel);
				result = wLabel;
			}
			else
			{
				result = null;
			}
			return result;
		}

		/// <summary>
		/// 增加图片
		/// </summary>
		/// <param name="id">图片ID</param>
		/// <param name="image">图片文件，包括路径</param>
		/// <param name="position">图片位置，0靠左显示，1居中显示，2靠右显示</param>
		// Token: 0x06001A85 RID: 6789 RVA: 0x000BC1F4 File Offset: 0x000BA3F4
		public wImage AddImage(string id, string image, int position)
		{
			wImage result;
			if (position >= 0 && position <= 2)
			{
				wImage wImage = new wImage(base.ID, id, image);
				this.ooO0o.o_0o.[position].Add(wImage);
				result = wImage;
			}
			else
			{
				result = null;
			}
			return result;
		}

		/// <summary>
		/// 增加类似"获取验证码"的按钮
		/// </summary>
		/// <param name="id">按钮ID</param>
		/// <param name="text">按钮标题</param>
		/// <param name="position">按钮位置，0靠左显示，1居中显示，2靠右显示</param>
		// Token: 0x06001A86 RID: 6790 RVA: 0x000BC22C File Offset: 0x000BA42C
		public wVcodeButton AddVcodeButton(string id, string text, int position)
		{
			wVcodeButton result;
			if (position >= 0 && position <= 2)
			{
				wVcodeButton wVcodeButton = new wVcodeButton(base.ID, id, text);
				this.ooO0o.o_0o.[position].Add(wVcodeButton);
				result = wVcodeButton;
			}
			else
			{
				result = null;
			}
			return result;
		}

		// Token: 0x06001A87 RID: 6791 RVA: 0x000BC264 File Offset: 0x000BA464
		private string <<EMPTY_NAME>>()
		{
			string text = "weui_cell";
			if (this.ooO0o.o_0o.)
			{
				text += " weui_cell_select";
			}
			if (this.OoO_.0.)
			{
				text += " weui_select_before";
			}
			else
			{
				text += " weui_select_after";
			}
			int num = 0;
			bool flag;
			do
			{
				try
				{
					foreach (wElement wElement in this.ooO0o.o_0o.[num])
					{
						if (wElement is wImage && !((wImage)wElement).Image.StartsWith("weui_icon"))
						{
							flag = true;
						}
						if (wElement is wVcodeButton)
						{
							flag = true;
						}
					}
				}
				finally
				{
					List<wElement>.Enumerator enumerator;
					((IDisposable)enumerator).Dispose();
				}
				num++;
			}
			while (num <= 2);
			if (this.OoO_.0. == 1 || this.OoO_.0. == 2)
			{
				text += " weui_cell_warn";
			}
			if (flag)
			{
				text += " weui_vcode";
			}
			return text;
		}

		// Token: 0x06001A88 RID: 6792 RVA: 0x000BC358 File Offset: 0x000BA558
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void BuildHtml(StringBuilder sb, wui wui)
		{
			sb.Append("<div class='" + this.ooO0o.o_0o.());
			if (Operators.CompareString(base.Class, "", true) > 0)
			{
				sb.Append(" " + base.Class);
			}
			sb.Append("'");
			sb.Append(string.Concat(new string[]
			{
				" id='",
				base.ID,
				"' name='",
				base.ID,
				"'"
			}));
			if (Operators.CompareString(base.Attribute, "", true) > 0)
			{
				sb.Append(" " + base.Attribute);
			}
			sb.AppendLine(">");
			string[] array = new string[]
			{
				"weui_cell_hd",
				"weui_cell_bd",
				"weui_cell_ft"
			};
			int num = 0;
			do
			{
				if (this.ooO0o.o_0o.[num].Count > 0)
				{
					sb.Append("<div class='" + array[num]);
					if (this.ooO0o.o_0o. == num)
					{
						sb.AppendLine(" weui_cell_primary'>");
					}
					else
					{
						sb.AppendLine("'>");
					}
					try
					{
						foreach (wElement wElement in this.ooO0o.o_0o.[num])
						{
							if (wElement is wInput)
							{
								((wInput)wElement).oo00o0O.o.(sb, wui);
							}
							else if (wElement is wSelect)
							{
								((wSelect)wElement).o_o0_.o_00oO.(sb, wui);
							}
							else
							{
								((O__O__OoO_)wElement).O.O_oO__00_OO.(sb, wui);
							}
						}
					}
					finally
					{
						List<wElement>.Enumerator enumerator;
						((IDisposable)enumerator).Dispose();
					}
					sb.AppendLine("</div>");
				}
				num++;
			}
			while (num <= 2);
			sb.AppendLine("</div>");
		}

		// Token: 0x04000B2C RID: 2860
		private List<wElement>[] <<EMPTY_NAME>>;

		// Token: 0x04000B2D RID: 2861
		private int <<EMPTY_NAME>>;

		// Token: 0x04000B2E RID: 2862
		private bool <<EMPTY_NAME>>;

		// Token: 0x04000B2F RID: 2863
		private int <<EMPTY_NAME>>;

		// Token: 0x04000B30 RID: 2864
		private bool <<EMPTY_NAME>>;
	}
}
