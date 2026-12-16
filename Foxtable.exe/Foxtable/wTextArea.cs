using System;
using System.ComponentModel;
using System.Text;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x02000233 RID: 563
	[EditorBrowsable(EditorBrowsableState.Never)]
	[o_00__("A0050")]
	public class wTextArea : wElement, O__O__OoO_
	{
		// Token: 0x06001AE9 RID: 6889 RVA: 0x000BE555 File Offset: 0x000BC755
		internal wTextArea(string A_0, string A_1, int A_2) : base(A_0, A_1)
		{
			this.o0o._0O0o0. = true;
			this.ooOOo._0oO_o_. = false;
			this.O000Oooo0.____. = true;
			this.o0o._0O0o0. = A_2;
		}

		/// <summary>
		/// 是否可用
		/// </summary>
		// Token: 0x170005B2 RID: 1458
		// (get) Token: 0x06001AEA RID: 6890 RVA: 0x000BE57B File Offset: 0x000BC77B
		// (set) Token: 0x06001AEB RID: 6891 RVA: 0x000BE583 File Offset: 0x000BC783
		public bool Enabled
		{
			get
			{
				return this.o0o._0O0o0.;
			}
			set
			{
				this.o0o._0O0o0. = value;
			}
		}

		/// <summary>
		/// 是否只读
		/// </summary>
		// Token: 0x170005B3 RID: 1459
		// (get) Token: 0x06001AEC RID: 6892 RVA: 0x000BE58C File Offset: 0x000BC78C
		// (set) Token: 0x06001AED RID: 6893 RVA: 0x000BE594 File Offset: 0x000BC794
		public bool Readonly
		{
			get
			{
				return this.ooOOo._0oO_o_.;
			}
			set
			{
				this.ooOOo._0oO_o_. = value;
			}
		}

		/// <summary>
		/// 字符型，对输入框预期值的提示
		/// </summary>
		// Token: 0x170005B4 RID: 1460
		// (get) Token: 0x06001AEE RID: 6894 RVA: 0x000BE59D File Offset: 0x000BC79D
		// (set) Token: 0x06001AEF RID: 6895 RVA: 0x000BE5A5 File Offset: 0x000BC7A5
		public string Placeholder
		{
			get
			{
				return this.o0o._0O0o0.;
			}
			set
			{
				this.o0o._0O0o0. = value;
			}
		}

		/// <summary>
		/// 字符型，输入框的初始值
		/// </summary>
		// Token: 0x170005B5 RID: 1461
		// (get) Token: 0x06001AF0 RID: 6896 RVA: 0x000BE5AE File Offset: 0x000BC7AE
		// (set) Token: 0x06001AF1 RID: 6897 RVA: 0x000BE5B6 File Offset: 0x000BC7B6
		public string Value
		{
			get
			{
				return this.ooOOo._0oO_o_.;
			}
			set
			{
				this.ooOOo._0oO_o_. = value;
			}
		}

		/// <summary>
		/// 逻辑型，是否必须输入内容，目前基于iOS的多数浏览器暂不支持这个属性
		/// </summary>
		// Token: 0x170005B6 RID: 1462
		// (get) Token: 0x06001AF2 RID: 6898 RVA: 0x000BE5BF File Offset: 0x000BC7BF
		// (set) Token: 0x06001AF3 RID: 6899 RVA: 0x000BE5C7 File Offset: 0x000BC7C7
		public bool required
		{
			get
			{
				return this.o0O_0Ooo.0O0.;
			}
			set
			{
				this.o0O_0Ooo.0O0. = value;
			}
		}

		// Token: 0x170005B7 RID: 1463
		// (get) Token: 0x06001AF4 RID: 6900 RVA: 0x000BE5D0 File Offset: 0x000BC7D0
		internal string baseClass
		{
			get
			{
				return "weui_textarea";
			}
		}

		// Token: 0x170005B8 RID: 1464
		// (get) Token: 0x06001AF5 RID: 6901 RVA: 0x000BE5D7 File Offset: 0x000BC7D7
		// (set) Token: 0x06001AF6 RID: 6902 RVA: 0x000BE5DF File Offset: 0x000BC7DF
		[EditorBrowsable(EditorBrowsableState.Never)]
		public string HID
		{
			get
			{
				return this.o0O_0Ooo.0O0.;
			}
			set
			{
				this.o0O_0Ooo.0O0. = value;
			}
		}

		/// <summary>
		/// 逻辑型，提示表单数据时是否包括此输入框的值，默认为True
		/// </summary>
		/// <returns></returns>
		// Token: 0x170005B9 RID: 1465
		// (get) Token: 0x06001AF7 RID: 6903 RVA: 0x000BE5E8 File Offset: 0x000BC7E8
		// (set) Token: 0x06001AF8 RID: 6904 RVA: 0x000BE5F0 File Offset: 0x000BC7F0
		public bool Post
		{
			get
			{
				return this.O000Oooo0.____.;
			}
			set
			{
				this.O000Oooo0.____. = value;
			}
		}

		// Token: 0x06001AF9 RID: 6905 RVA: 0x000BE5FC File Offset: 0x000BC7FC
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void <<EMPTY_NAME>>(StringBuilder A_0, wui A_1)
		{
			if (Operators.CompareString(this.HID, "", true) == 0)
			{
				A_0.AppendLine("<div class='weui_cell'>");
			}
			else
			{
				A_0.AppendLine(string.Concat(new string[]
				{
					"<div class='weui_cell' id='",
					this.HID,
					"' name='",
					this.HID,
					"'>"
				}));
			}
			A_0.AppendLine("<div class='weui_cell_bd weui_cell_primary'>");
			string text = "<textarea id='" + base.ID + "'";
			if (this.Post)
			{
				text = text + " name='" + base.ID + "'";
			}
			if (Operators.CompareString(this.Placeholder, "", true) > 0)
			{
				text = text + " placeholder='" + this.Placeholder + "'";
			}
			if (!this.Enabled)
			{
				text += " disabled";
			}
			if (this.Readonly)
			{
				text += " readonly";
			}
			if (this.required)
			{
				text += " required";
			}
			if (Operators.CompareString(base.Attribute, "", true) > 0)
			{
				text = text + " " + base.Attribute;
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
			if (this.o0o._0O0o0. > 0)
			{
				text = text + " rows='" + Conversions.ToString(this.o0o._0O0o0.) + "'";
			}
			A_0.AppendLine(text + ">" + this.Value + "</textarea>");
			A_0.AppendLine("</div>");
			A_0.AppendLine("</div>");
		}

		// Token: 0x04000B58 RID: 2904
		private bool <<EMPTY_NAME>>;

		// Token: 0x04000B59 RID: 2905
		private bool <<EMPTY_NAME>>;

		// Token: 0x04000B5A RID: 2906
		private bool <<EMPTY_NAME>>;

		// Token: 0x04000B5B RID: 2907
		private string <<EMPTY_NAME>>;

		// Token: 0x04000B5C RID: 2908
		private string <<EMPTY_NAME>>;

		// Token: 0x04000B5D RID: 2909
		private int <<EMPTY_NAME>>;

		// Token: 0x04000B5E RID: 2910
		private string <<EMPTY_NAME>>;

		// Token: 0x04000B5F RID: 2911
		private bool <<EMPTY_NAME>>;
	}
}
