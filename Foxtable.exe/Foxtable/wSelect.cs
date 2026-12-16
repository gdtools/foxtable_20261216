using System;
using System.ComponentModel;
using System.Text;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x0200022D RID: 557
	[EditorBrowsable(EditorBrowsableState.Never)]
	[o_00__("A0048")]
	public class wSelect : wElement, O__O__OoO_
	{
		// Token: 0x06001A99 RID: 6809 RVA: 0x000BC809 File Offset: 0x000BAA09
		internal wSelect(string A_0, string A_1, string A_2) : base(A_0, A_1)
		{
			this.o_o0_.o_00oO. = true;
			this.O00ooo.oo__oo. = true;
			this.o_o0_.o_00oO. = A_2;
		}

		// Token: 0x06001A9A RID: 6810 RVA: 0x000BC828 File Offset: 0x000BAA28
		internal wSelect(string A_0, string A_1, string A_2, string A_3) : base(A_0, A_1)
		{
			this.o_o0_.o_00oO. = true;
			this.O00ooo.oo__oo. = true;
			this.o_o0_.o_00oO. = A_2;
			this.O_.__0o. = A_3;
		}

		/// <summary>
		/// 在输入框左侧显示的标签
		/// </summary>
		/// <returns></returns>
		// Token: 0x1700059A RID: 1434
		// (get) Token: 0x06001A9B RID: 6811 RVA: 0x000BC84F File Offset: 0x000BAA4F
		// (set) Token: 0x06001A9C RID: 6812 RVA: 0x000BC857 File Offset: 0x000BAA57
		public string Label
		{
			get
			{
				return this.o_o0_.o_00oO.;
			}
			set
			{
				this.o_o0_.o_00oO. = value;
			}
		}

		/// <summary>
		/// 是否允许用户选择这个项目
		/// </summary>
		/// <returns></returns>
		// Token: 0x1700059B RID: 1435
		// (get) Token: 0x06001A9D RID: 6813 RVA: 0x000BC860 File Offset: 0x000BAA60
		// (set) Token: 0x06001A9E RID: 6814 RVA: 0x000BC868 File Offset: 0x000BAA68
		public bool Enabled
		{
			get
			{
				return this.o_o0_.o_00oO.;
			}
			set
			{
				this.o_o0_.o_00oO. = value;
			}
		}

		/// <summary>
		/// 逻辑型，提示表单数据时是否包括此输入框的值，默认为True
		/// </summary>
		/// <returns></returns>
		// Token: 0x1700059C RID: 1436
		// (get) Token: 0x06001A9F RID: 6815 RVA: 0x000BC871 File Offset: 0x000BAA71
		// (set) Token: 0x06001AA0 RID: 6816 RVA: 0x000BC879 File Offset: 0x000BAA79
		public bool Post
		{
			get
			{
				return this.O00ooo.oo__oo.;
			}
			set
			{
				this.O00ooo.oo__oo. = value;
			}
		}

		// Token: 0x1700059D RID: 1437
		// (get) Token: 0x06001AA1 RID: 6817 RVA: 0x000BC882 File Offset: 0x000BAA82
		// (set) Token: 0x06001AA2 RID: 6818 RVA: 0x000BC88A File Offset: 0x000BAA8A
		[EditorBrowsable(EditorBrowsableState.Never)]
		public bool required
		{
			get
			{
				return this.O_.__0o.;
			}
			set
			{
				this.O_.__0o. = value;
			}
		}

		// Token: 0x1700059E RID: 1438
		// (get) Token: 0x06001AA3 RID: 6819 RVA: 0x000BC893 File Offset: 0x000BAA93
		// (set) Token: 0x06001AA4 RID: 6820 RVA: 0x000BC89B File Offset: 0x000BAA9B
		[EditorBrowsable(EditorBrowsableState.Never)]
		public string HID
		{
			get
			{
				return this.O00ooo.oo__oo.;
			}
			set
			{
				this.O00ooo.oo__oo. = value;
			}
		}

		// Token: 0x1700059F RID: 1439
		// (get) Token: 0x06001AA5 RID: 6821 RVA: 0x000BC8A4 File Offset: 0x000BAAA4
		private string baseClass
		{
			get
			{
				return "weui_select";
			}
		}

		// Token: 0x06001AA6 RID: 6822 RVA: 0x000BC8AC File Offset: 0x000BAAAC
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void <<EMPTY_NAME>>(StringBuilder A_0, wui A_1)
		{
			if (Operators.CompareString(this.HID, "", true) == 0)
			{
				A_0.AppendLine("<div class='weui_cell weui_cell_select weui_select_after'>");
			}
			else
			{
				A_0.AppendLine(string.Concat(new string[]
				{
					"<div class='weui_cell weui_cell_select weui_select_after' id='",
					this.HID,
					"' name='",
					this.HID,
					"'>"
				}));
			}
			if (Operators.CompareString(this.Label, "", true) > 0)
			{
				A_0.AppendLine("<div class='weui_cell_hd'><label class='weui_label'>" + this.Label + "</label></div>");
			}
			A_0.AppendLine("<div class='weui_cell_bd weui_cell_primary'>");
			this.o_o0_.o_00oO.(A_0, A_1);
			A_0.AppendLine("</div>");
			A_0.AppendLine("</div>");
		}

		// Token: 0x06001AA7 RID: 6823 RVA: 0x000BC974 File Offset: 0x000BAB74
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void <<EMPTY_NAME>>(StringBuilder A_0, wui A_1)
		{
			string text = "<select id='" + base.ID + "'";
			if (this.Post)
			{
				text = text + " name='" + base.ID + "'";
			}
			if (!this.Enabled)
			{
				text += " disabled";
			}
			if (Operators.CompareString(base.Attribute, "", true) > 0)
			{
				text = text + " " + base.Attribute;
			}
			if (this.required)
			{
				text += " required";
			}
			if (Operators.CompareString(base.Class, "", true) == 0)
			{
				text = text + " class='" + this.baseClass + "'";
			}
			else
			{
				text = string.Concat(new string[]
				{
					text,
					" class='",
					this.baseClass,
					" ",
					base.Class,
					"'"
				});
			}
			A_0.AppendLine(text + ">");
			if (Operators.CompareString(this.O_.__0o., "", true) > 0)
			{
				A_0.AppendLine("<option style='display: none'></option>");
				foreach (string text2 in this.O_.__0o..Split(new char[]
				{
					'|'
				}))
				{
					bool flag;
					if (text2.StartsWith("[") && text2.EndsWith("]"))
					{
						flag = true;
						text2 = text2.Trim(new char[]
						{
							'['
						}).Trim(new char[]
						{
							']'
						});
					}
					else
					{
						flag = false;
					}
					string[] array2 = text2.Split(new char[]
					{
						':'
					});
					if (flag)
					{
						if (array2.Length > 1)
						{
							A_0.AppendLine(string.Concat(new string[]
							{
								" <option  value='",
								array2[0],
								"' selected>",
								array2[1],
								"</option>"
							}));
						}
						else
						{
							A_0.AppendLine(" <option selected>" + array2[0] + "</option>");
						}
					}
					else if (array2.Length > 1)
					{
						A_0.AppendLine(string.Concat(new string[]
						{
							" <option value='",
							array2[0],
							"'>",
							array2[1],
							"</option>"
						}));
					}
					else
					{
						A_0.AppendLine(" <option>" + array2[0] + "</option>");
					}
				}
			}
			A_0.AppendLine("</select>");
		}

		// Token: 0x04000B37 RID: 2871
		private string <<EMPTY_NAME>>;

		// Token: 0x04000B38 RID: 2872
		private string <<EMPTY_NAME>>;

		// Token: 0x04000B39 RID: 2873
		private bool <<EMPTY_NAME>>;

		// Token: 0x04000B3A RID: 2874
		private bool <<EMPTY_NAME>>;

		// Token: 0x04000B3B RID: 2875
		private string <<EMPTY_NAME>>;

		// Token: 0x04000B3C RID: 2876
		private bool <<EMPTY_NAME>>;
	}
}
