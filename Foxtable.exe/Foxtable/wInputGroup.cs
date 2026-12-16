using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x02000220 RID: 544
	[o_00__("A0045")]
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class wInputGroup : wElement, O__O__OoO_
	{
		// Token: 0x06001A4A RID: 6730 RVA: 0x000BA8CD File Offset: 0x000B8ACD
		public wInputGroup(string A_0, string A_1) : base(A_0, A_1)
		{
			this.ooO0o.o_0o. = new List<wElement>();
		}

		/// <param name="ParentID">父容器的ID,如果是顶层对象，设置为""即可</param>
		/// <param name="ID">分组ID</param>
		/// <param name="Text">可选参数，用于指定分组标题</param>
		// Token: 0x06001A4B RID: 6731 RVA: 0x000BA8E2 File Offset: 0x000B8AE2
		public wInputGroup(string A_0, string A_1, string A_2) : base(A_0, A_1)
		{
			this.ooO0o.o_0o. = new List<wElement>();
			this.ooO0o.o_0o. = A_2;
		}

		// Token: 0x17000589 RID: 1417
		// (get) Token: 0x06001A4C RID: 6732 RVA: 0x000BA8FE File Offset: 0x000B8AFE
		private string BaseClass
		{
			get
			{
				return "weui_cells weui_cells_form";
			}
		}

		/// <summary>
		/// 增加输入框
		/// </summary>
		/// <param name="id">输入框的id</param>
		/// <param name="label">输入框的标题</param>
		/// <param name="type">输入框类型:
		/// 文本为"text"
		/// 密码为"password"
		/// 数值为"number"
		/// 日期为"date"
		/// 时间为"time"
		/// 日期时间为"datetime-local"</param>
		// Token: 0x06001A4D RID: 6733 RVA: 0x000BA908 File Offset: 0x000B8B08
		[o_00__("A0045")]
		public wInput AddInput(string id, string label, string type)
		{
			wInput wInput = new wInput(base.ID, id, label, type);
			this.ooO0o.o_0o..Add(wInput);
			return wInput;
		}

		/// <summary>
		/// 增加列表输入框
		/// </summary>
		/// <param name="id">输入框ID</param>
		/// <param name="label">在输入框左侧显示的标签内容</param>
		/// <param name="options">列表项目，用符号"|"隔开，例如"大专|本科|硕士|博士"</param>
		// Token: 0x06001A4E RID: 6734 RVA: 0x000BA934 File Offset: 0x000B8B34
		[o_00__("A0048")]
		public wSelect AddSelect(string id, string label, string options)
		{
			wSelect wSelect = new wSelect(base.ID, id, label, options);
			this.ooO0o.o_0o..Add(wSelect);
			return wSelect;
		}

		/// <summary>
		/// 增加逻辑开关
		/// </summary>
		/// <param name="id">开关ID</param>
		/// <param name="label">在开关左侧显示的标签内容</param>
		/// <param name="checked">逻辑型，可选参数，开关默认是否处于开启状态</param>
		// Token: 0x06001A4F RID: 6735 RVA: 0x000BA960 File Offset: 0x000B8B60
		[o_00__("A0049")]
		public wSwitch AddSwitch(string id, string label, bool @checked = false)
		{
			wSwitch wSwitch = new wSwitch(base.ID, id, label, @checked);
			this.ooO0o.o_0o..Add(wSwitch);
			return wSwitch;
		}

		/// <summary>
		/// 增加多行文本框
		/// </summary>
		/// <param name="id">输入框ID</param>
		/// <param name="rows">整数型，可选参数，用于设置行数，默认为3行</param>
		// Token: 0x06001A50 RID: 6736 RVA: 0x000BA98C File Offset: 0x000B8B8C
		[o_00__("A0050")]
		public wTextArea AddTextArea(string id, int rows = 3)
		{
			wTextArea wTextArea = new wTextArea(base.ID, id, rows);
			this.ooO0o.o_0o..Add(wTextArea);
			return wTextArea;
		}

		// Token: 0x06001A51 RID: 6737 RVA: 0x000BA9B4 File Offset: 0x000B8BB4
		[EditorBrowsable(EditorBrowsableState.Never)]
		public wDataList AddDataList(string id, string Options)
		{
			wDataList wDataList = new wDataList(base.ID, id, Options);
			this.ooO0o.o_0o..Add(wDataList);
			return wDataList;
		}

		/// <summary>
		/// 增加文件和图片上传组件
		/// </summary>
		/// <param name="id">组件ID</param>
		/// <param name="text">组件标题</param>
		/// <param name="multiple">逻辑型，可选参数，手否允许选择多个文件上传</param>
		// Token: 0x06001A52 RID: 6738 RVA: 0x000BA9DC File Offset: 0x000B8BDC
		[o_00__("A0054")]
		public wUploader AddUploader(string id, string text, bool multiple = false)
		{
			wUploader wUploader = new wUploader(base.ID, id, text, multiple, "");
			this.ooO0o.o_0o..Add(wUploader);
			return wUploader;
		}

		/// <summary>
		/// 增加InputCell组件
		/// </summary>
		/// <param name="ID">组件的ID</param>
		/// <param name="Warn">可选参数，设为1左边标签会套红显示，设为2右边还会显示一个红色警示图标</param>
		// Token: 0x06001A53 RID: 6739 RVA: 0x000BAA0C File Offset: 0x000B8C0C
		[o_00__("A0051")]
		public wInputCell AddInputCell(string ID, int Warn = 0)
		{
			wInputCell wInputCell = new wInputCell(base.ID, ID, Warn);
			this.ooO0o.o_0o..Add(wInputCell);
			return wInputCell;
		}

		// Token: 0x06001A54 RID: 6740 RVA: 0x000BAA34 File Offset: 0x000B8C34
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void AddHidenValue(string id, string Value)
		{
			this.AddHiddenValue(id, Value);
		}

		/// <summary>
		/// 输入框组插入隐藏的标记数据
		/// </summary>
		/// <param name="id">标记的ID</param>
		/// <param name="value">标记的值</param>
		// Token: 0x06001A55 RID: 6741 RVA: 0x000BAA40 File Offset: 0x000B8C40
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

		// Token: 0x06001A56 RID: 6742 RVA: 0x000BAAA0 File Offset: 0x000B8CA0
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

		// Token: 0x04000B0E RID: 2830
		private string <<EMPTY_NAME>>;

		// Token: 0x04000B0F RID: 2831
		private List<wElement> <<EMPTY_NAME>>;
	}
}
