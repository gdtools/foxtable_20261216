using System;
using System.ComponentModel;
using System.Text;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x02000235 RID: 565
	[EditorBrowsable(EditorBrowsableState.Never)]
	[o_00__("A0049")]
	public class wSwitch : wElement, O__O__OoO_
	{
		// Token: 0x06001AFF RID: 6911 RVA: 0x000BE90F File Offset: 0x000BCB0F
		internal wSwitch(string A_0, string A_1, string A_2) : base(A_0, A_1)
		{
			this.OO00._00o_. = true;
			this.o0O0.o0. = true;
			this.o.00O_O. = A_2;
		}

		// Token: 0x06001B00 RID: 6912 RVA: 0x000BE92E File Offset: 0x000BCB2E
		internal wSwitch(string A_0, string A_1, string A_2, bool A_3) : base(A_0, A_1)
		{
			this.OO00._00o_. = true;
			this.o0O0.o0. = true;
			this.o.00O_O. = A_3;
			this.o.00O_O. = A_2;
		}

		/// <summary>
		/// 逻辑型，设置为False，将无法改变开关状态
		/// </summary>
		/// <returns></returns>
		// Token: 0x170005BC RID: 1468
		// (get) Token: 0x06001B01 RID: 6913 RVA: 0x000BE955 File Offset: 0x000BCB55
		// (set) Token: 0x06001B02 RID: 6914 RVA: 0x000BE95D File Offset: 0x000BCB5D
		public bool Enabled
		{
			get
			{
				return this.OO00._00o_.;
			}
			set
			{
				this.OO00._00o_. = value;
			}
		}

		// Token: 0x170005BD RID: 1469
		// (get) Token: 0x06001B03 RID: 6915 RVA: 0x000BE966 File Offset: 0x000BCB66
		// (set) Token: 0x06001B04 RID: 6916 RVA: 0x000BE96E File Offset: 0x000BCB6E
		[EditorBrowsable(EditorBrowsableState.Never)]
		public string HID
		{
			get
			{
				return this.o0O0.o0.;
			}
			set
			{
				this.o0O0.o0. = value;
			}
		}

		/// <summary>
		/// 字符型，开关开启后提交端到服务端的值，如果不设置，将传递"on"值给服务端
		/// </summary>
		// Token: 0x170005BE RID: 1470
		// (get) Token: 0x06001B05 RID: 6917 RVA: 0x000BE977 File Offset: 0x000BCB77
		// (set) Token: 0x06001B06 RID: 6918 RVA: 0x000BE97F File Offset: 0x000BCB7F
		public string Value
		{
			get
			{
				return this.OO00._00o_.;
			}
			set
			{
				this.OO00._00o_. = value;
			}
		}

		// Token: 0x170005BF RID: 1471
		// (get) Token: 0x06001B07 RID: 6919 RVA: 0x000BE988 File Offset: 0x000BCB88
		private string BaseClass
		{
			get
			{
				return "weui_switch";
			}
		}

		/// <summary>
		/// 逻辑型，提示表单数据时是否包括此开发的值，默认为True
		/// </summary>
		// Token: 0x170005C0 RID: 1472
		// (get) Token: 0x06001B08 RID: 6920 RVA: 0x000BE98F File Offset: 0x000BCB8F
		// (set) Token: 0x06001B09 RID: 6921 RVA: 0x000BE997 File Offset: 0x000BCB97
		public bool Post
		{
			get
			{
				return this.o0O0.o0.;
			}
			set
			{
				this.o0O0.o0. = value;
			}
		}

		// Token: 0x06001B0A RID: 6922 RVA: 0x000BE9A0 File Offset: 0x000BCBA0
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void <<EMPTY_NAME>>(StringBuilder A_0, wui A_1)
		{
			if (Operators.CompareString(this.HID, "", true) == 0)
			{
				A_0.AppendLine("<div class='weui_cell weui_cell_switch'>");
			}
			else
			{
				A_0.AppendLine(string.Concat(new string[]
				{
					"<div class='weui_cell weui_cell_switch' id='",
					this.HID,
					"' name='",
					this.HID,
					"'>"
				}));
			}
			A_0.AppendLine("<div class='weui_cell_hd weui_cell_primary'>" + this.o.00O_O. + "</div>");
			A_0.AppendLine("  <div class='weui_cell_ft'>");
			string text = "<input type='checkbox'";
			if (Operators.CompareString(base.Class, "", true) == 0)
			{
				text = text + " class='" + this.BaseClass + "'";
			}
			else
			{
				text = string.Concat(new string[]
				{
					text,
					" class='",
					this.BaseClass,
					" ",
					base.Class,
					"'"
				});
			}
			text = text + " id='" + base.ID + "'";
			if (this.Post)
			{
				text = text + " name='" + base.ID + "'";
			}
			if (Operators.CompareString(this.OO00._00o_., "", true) > 0)
			{
				text = text + " value='" + this.OO00._00o_. + "'";
			}
			if (Operators.CompareString(base.Attribute, "", true) > 0)
			{
				text = text + " " + base.Attribute;
			}
			if (this.o.00O_O.)
			{
				text += " checked";
			}
			if (!this.Enabled)
			{
				text += " disabled";
			}
			text += "/>";
			A_0.AppendLine(text);
			A_0.AppendLine("</div>");
			A_0.AppendLine("</div>");
		}

		// Token: 0x04000B61 RID: 2913
		private string <<EMPTY_NAME>>;

		// Token: 0x04000B62 RID: 2914
		private bool <<EMPTY_NAME>>;

		// Token: 0x04000B63 RID: 2915
		private bool <<EMPTY_NAME>>;

		// Token: 0x04000B64 RID: 2916
		private string <<EMPTY_NAME>>;

		// Token: 0x04000B65 RID: 2917
		private string <<EMPTY_NAME>>;

		// Token: 0x04000B66 RID: 2918
		private bool <<EMPTY_NAME>>;
	}
}
