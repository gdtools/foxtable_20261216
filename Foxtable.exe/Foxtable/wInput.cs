using System;
using System.ComponentModel;
using System.Text;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x0200021F RID: 543
	[o_00__("A0045")]
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class wInput : wElement, O__O__OoO_
	{
		// Token: 0x06001A2F RID: 6703 RVA: 0x000BA4A3 File Offset: 0x000B86A3
		internal wInput(string A_0, string A_1, string A_2) : base(A_0, A_1)
		{
			this.oo00o0O.o. = true;
			this.oo_.00. = false;
			this.OO._000oo0_Oo_. = true;
			this.o0OOOO.o0o. = A_2;
		}

		/// <param name="ID">输入框的id</param>
		/// <param name="Label">输入框的标题</param>
		/// <param name="Type">输入框类型:
		/// 文本为"text"
		/// 密码为"password"
		/// 数值为"number"
		/// 日期为"date"
		/// 时间为"time"
		/// 日期时间为"datetime-local"</param>
		// Token: 0x06001A30 RID: 6704 RVA: 0x000BA4C9 File Offset: 0x000B86C9
		public wInput(string A_0, string A_1, string A_2, string A_3) : base(A_0, A_1)
		{
			this.oo00o0O.o. = true;
			this.oo_.00. = false;
			this.OO._000oo0_Oo_. = true;
			this.o0OOOO.o0o. = A_2;
			this.o.O00__o_. = A_3;
		}

		/// <summary>
		/// 逻辑型，输入框是否可用
		/// </summary>
		// Token: 0x1700057D RID: 1405
		// (get) Token: 0x06001A31 RID: 6705 RVA: 0x000BA4F7 File Offset: 0x000B86F7
		// (set) Token: 0x06001A32 RID: 6706 RVA: 0x000BA4FF File Offset: 0x000B86FF
		public bool Enabled
		{
			get
			{
				return this.oo00o0O.o.;
			}
			set
			{
				this.oo00o0O.o. = value;
			}
		}

		/// <summary>
		/// 逻辑型，输入框是否只读
		/// </summary>
		/// <returns></returns>
		// Token: 0x1700057E RID: 1406
		// (get) Token: 0x06001A33 RID: 6707 RVA: 0x000BA508 File Offset: 0x000B8708
		// (set) Token: 0x06001A34 RID: 6708 RVA: 0x000BA510 File Offset: 0x000B8710
		public bool Readonly
		{
			get
			{
				return this.oo_.00.;
			}
			set
			{
				this.oo_.00. = value;
			}
		}

		/// <summary>
		/// 字符型，对输入框预期值的提示
		/// </summary>
		// Token: 0x1700057F RID: 1407
		// (get) Token: 0x06001A35 RID: 6709 RVA: 0x000BA519 File Offset: 0x000B8719
		// (set) Token: 0x06001A36 RID: 6710 RVA: 0x000BA521 File Offset: 0x000B8721
		public string Placeholder
		{
			get
			{
				return this.O.0_ooOOO0_ooO.;
			}
			set
			{
				this.O.0_ooOOO0_ooO. = value;
			}
		}

		/// <summary>
		/// 字符型，输入框的初始值
		/// </summary>
		// Token: 0x17000580 RID: 1408
		// (get) Token: 0x06001A37 RID: 6711 RVA: 0x000BA52A File Offset: 0x000B872A
		// (set) Token: 0x06001A38 RID: 6712 RVA: 0x000BA532 File Offset: 0x000B8732
		public string Value
		{
			get
			{
				return this.O0O_o__Oo.0o0.;
			}
			set
			{
				this.O0O_o__Oo.0o0. = value;
			}
		}

		/// <summary>
		/// 字符型，设置允许输入的最大值，目前基于iOS的多数浏览器暂不支持这个属性
		/// </summary>
		// Token: 0x17000581 RID: 1409
		// (get) Token: 0x06001A39 RID: 6713 RVA: 0x000BA53B File Offset: 0x000B873B
		// (set) Token: 0x06001A3A RID: 6714 RVA: 0x000BA543 File Offset: 0x000B8743
		[o_00__("A0047")]
		public string Max
		{
			get
			{
				return this.OO._000oo0_Oo_.;
			}
			set
			{
				this.OO._000oo0_Oo_. = value;
			}
		}

		/// <summary>
		/// 字符型，设置允许输入的最小值，目前基于iOS的多数浏览器暂不支持这个属性。
		/// </summary>
		// Token: 0x17000582 RID: 1410
		// (get) Token: 0x06001A3B RID: 6715 RVA: 0x000BA54C File Offset: 0x000B874C
		// (set) Token: 0x06001A3C RID: 6716 RVA: 0x000BA554 File Offset: 0x000B8754
		[o_00__("A0047")]
		public string Min
		{
			get
			{
				return this.O_o.ooOoO00_0_.;
			}
			set
			{
				this.O_o.ooOoO00_0_. = value;
			}
		}

		/// <summary>
		/// 逻辑型，是否必须输入内容，目前基于iOS的多数浏览器暂不支持这个属性
		/// </summary>
		/// <returns></returns>
		// Token: 0x17000583 RID: 1411
		// (get) Token: 0x06001A3D RID: 6717 RVA: 0x000BA55D File Offset: 0x000B875D
		// (set) Token: 0x06001A3E RID: 6718 RVA: 0x000BA565 File Offset: 0x000B8765
		public bool Required
		{
			get
			{
				return this.o.O00__o_.;
			}
			set
			{
				this.o.O00__o_. = value;
			}
		}

		// Token: 0x17000584 RID: 1412
		// (get) Token: 0x06001A3F RID: 6719 RVA: 0x000BA56E File Offset: 0x000B876E
		private string baseClass
		{
			get
			{
				return "weui_input";
			}
		}

		// Token: 0x17000585 RID: 1413
		// (get) Token: 0x06001A40 RID: 6720 RVA: 0x000BA575 File Offset: 0x000B8775
		// (set) Token: 0x06001A41 RID: 6721 RVA: 0x000BA57D File Offset: 0x000B877D
		[EditorBrowsable(EditorBrowsableState.Never)]
		public string HID
		{
			get
			{
				return this.OoOO._O_oo__0_.;
			}
			set
			{
				this.OoOO._O_oo__0_. = value;
			}
		}

		// Token: 0x17000586 RID: 1414
		// (get) Token: 0x06001A42 RID: 6722 RVA: 0x000BA586 File Offset: 0x000B8786
		// (set) Token: 0x06001A43 RID: 6723 RVA: 0x000BA58E File Offset: 0x000B878E
		[EditorBrowsable(EditorBrowsableState.Never)]
		public string list
		{
			get
			{
				return this.oo_OO00O.o0o0o.;
			}
			set
			{
				this.oo_OO00O.o0o0o. = value;
			}
		}

		/// <summary>
		/// 字符型，指定输入精度，数值输入框默认只能输入整数，Step属性设置为"0.1"，可以输入一位小数，设置为"0.01"可以输入两位小数，依次类推
		/// </summary>
		// Token: 0x17000587 RID: 1415
		// (get) Token: 0x06001A44 RID: 6724 RVA: 0x000BA597 File Offset: 0x000B8797
		// (set) Token: 0x06001A45 RID: 6725 RVA: 0x000BA59F File Offset: 0x000B879F
		[o_00__("A0047")]
		public string Step
		{
			get
			{
				return this.o0OoOO0oo._O.;
			}
			set
			{
				this.o0OoOO0oo._O. = value;
			}
		}

		/// <summary>
		/// 逻辑型，提示表单数据时是否包括此输入框的值，默认为True
		/// </summary>
		/// <returns></returns>
		// Token: 0x17000588 RID: 1416
		// (get) Token: 0x06001A46 RID: 6726 RVA: 0x000BA5A8 File Offset: 0x000B87A8
		// (set) Token: 0x06001A47 RID: 6727 RVA: 0x000BA5B0 File Offset: 0x000B87B0
		public bool Post
		{
			get
			{
				return this.OO._000oo0_Oo_.;
			}
			set
			{
				this.OO._000oo0_Oo_. = value;
			}
		}

		// Token: 0x06001A48 RID: 6728 RVA: 0x000BA5BC File Offset: 0x000B87BC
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
			if (Operators.CompareString(this.o0OOOO.o0o., "", true) > 0)
			{
				A_0.AppendLine("<div class='weui_cell_hd'><label class='weui_label'>" + this.o0OOOO.o0o. + "</label></div>");
			}
			A_0.AppendLine("<div class='weui_cell_bd weui_cell_primary'>");
			this.oo00o0O.o.(A_0, A_1);
			A_0.AppendLine("</div>");
			A_0.AppendLine("</div>");
		}

		// Token: 0x06001A49 RID: 6729 RVA: 0x000BA684 File Offset: 0x000B8884
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void <<EMPTY_NAME>>(StringBuilder A_0, wui A_1)
		{
			string text = "<input id='" + base.ID + "'";
			if (this.Post)
			{
				text = text + " name='" + base.ID + "'";
			}
			if (Operators.CompareString(this.o.O00__o_., "", true) > 0)
			{
				text = text + " type='" + this.o.O00__o_. + "'";
			}
			if (Operators.CompareString(this.O.0_ooOOO0_ooO., "", true) > 0)
			{
				text = text + " placeholder='" + this.O.0_ooOOO0_ooO. + "'";
			}
			if (Operators.CompareString(this.OO._000oo0_Oo_., "", true) > 0)
			{
				text = text + " max='" + this.OO._000oo0_Oo_. + "'";
			}
			if (Operators.CompareString(this.O_o.ooOoO00_0_., "", true) > 0)
			{
				text = text + " min='" + this.O_o.ooOoO00_0_. + "'";
			}
			if (Operators.CompareString(this.o0OoOO0oo._O., "", true) > 0)
			{
				text = text + " step='" + this.o0OoOO0oo._O. + "'";
			}
			if (!this.oo00o0O.o.)
			{
				text += " disabled";
			}
			if (this.oo_.00.)
			{
				text += " readonly";
			}
			if (this.o.O00__o_.)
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
			if (Operators.CompareString(this.O0O_o__Oo.0o0., "", true) > 0)
			{
				text = text + " value='" + this.O0O_o__Oo.0o0. + "'";
			}
			if (Operators.CompareString(this.oo_OO00O.o0o0o., "", true) > 0)
			{
				text = text + " list='" + this.oo_OO00O.o0o0o. + "'";
			}
			A_0.AppendLine(text + "/>");
		}

		// Token: 0x04000B01 RID: 2817
		private bool <<EMPTY_NAME>>;

		// Token: 0x04000B02 RID: 2818
		private bool <<EMPTY_NAME>>;

		// Token: 0x04000B03 RID: 2819
		private bool <<EMPTY_NAME>>;

		// Token: 0x04000B04 RID: 2820
		private string <<EMPTY_NAME>>;

		// Token: 0x04000B05 RID: 2821
		private string <<EMPTY_NAME>>;

		// Token: 0x04000B06 RID: 2822
		private string <<EMPTY_NAME>>;

		// Token: 0x04000B07 RID: 2823
		private string <<EMPTY_NAME>>;

		// Token: 0x04000B08 RID: 2824
		private string <<EMPTY_NAME>>;

		// Token: 0x04000B09 RID: 2825
		private string <<EMPTY_NAME>>;

		// Token: 0x04000B0A RID: 2826
		private string <<EMPTY_NAME>>;

		// Token: 0x04000B0B RID: 2827
		private string <<EMPTY_NAME>>;

		// Token: 0x04000B0C RID: 2828
		private string <<EMPTY_NAME>>;

		// Token: 0x04000B0D RID: 2829
		private bool <<EMPTY_NAME>>;
	}
}
