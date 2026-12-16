using System;
using System.ComponentModel;
using System.Text;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x02000218 RID: 536
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class wCheck : wElement, O__O__OoO_
	{
		/// <summary>
		/// 复选框标题
		/// </summary>
		// Token: 0x17000572 RID: 1394
		// (get) Token: 0x06001A06 RID: 6662 RVA: 0x000B9908 File Offset: 0x000B7B08
		// (set) Token: 0x06001A07 RID: 6663 RVA: 0x000B9910 File Offset: 0x000B7B10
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
		/// 复选框默认是否勾选
		/// </summary>
		/// <returns></returns>
		// Token: 0x17000573 RID: 1395
		// (get) Token: 0x06001A08 RID: 6664 RVA: 0x000B9919 File Offset: 0x000B7B19
		// (set) Token: 0x06001A09 RID: 6665 RVA: 0x000B9921 File Offset: 0x000B7B21
		public bool Checked
		{
			get
			{
				return this.oO00.O_.;
			}
			set
			{
				this.oO00.O_. = value;
			}
		}

		// Token: 0x06001A0A RID: 6666 RVA: 0x000B992A File Offset: 0x000B7B2A
		internal wCheck(string A_0, string A_1, string A_2) : base(A_0, A_1)
		{
			this.Ooo0OOo0O.00_. = true;
			this.Text = A_2;
		}

		// Token: 0x06001A0B RID: 6667 RVA: 0x000B9942 File Offset: 0x000B7B42
		internal wCheck(string A_0, string A_1, string A_2, bool A_3) : base(A_0, A_1)
		{
			this.Ooo0OOo0O.00_. = true;
			this.Checked = A_3;
			this.Text = A_2;
		}

		/// <summary>
		/// 逻辑型，设置为False，将无法勾选此列表项。
		/// </summary>
		/// <returns></returns>
		// Token: 0x17000574 RID: 1396
		// (get) Token: 0x06001A0C RID: 6668 RVA: 0x000B9962 File Offset: 0x000B7B62
		// (set) Token: 0x06001A0D RID: 6669 RVA: 0x000B996A File Offset: 0x000B7B6A
		public bool Enabled
		{
			get
			{
				return this.Ooo0OOo0O.00_.;
			}
			set
			{
				this.Ooo0OOo0O.00_. = value;
			}
		}

		// Token: 0x17000575 RID: 1397
		// (get) Token: 0x06001A0E RID: 6670 RVA: 0x000B9973 File Offset: 0x000B7B73
		// (set) Token: 0x06001A0F RID: 6671 RVA: 0x000B997B File Offset: 0x000B7B7B
		[EditorBrowsable(EditorBrowsableState.Never)]
		public string HID
		{
			get
			{
				return this.O_0oO_._oO0_0.;
			}
			set
			{
				this.O_0oO_._oO0_0. = value;
			}
		}

		// Token: 0x17000576 RID: 1398
		// (get) Token: 0x06001A10 RID: 6672 RVA: 0x000B9984 File Offset: 0x000B7B84
		private string baseclass
		{
			get
			{
				return "weui_check";
			}
		}

		/// <summary>
		/// 字符型，勾选后传递给服务端的值，如果不设置，将传递"on"值给服务端
		/// </summary>
		// Token: 0x17000577 RID: 1399
		// (get) Token: 0x06001A11 RID: 6673 RVA: 0x000B998B File Offset: 0x000B7B8B
		// (set) Token: 0x06001A12 RID: 6674 RVA: 0x000B9993 File Offset: 0x000B7B93
		public string Value
		{
			get
			{
				return this.OoO0OOo_00.0O.;
			}
			set
			{
				this.OoO0OOo_00.0O. = value;
			}
		}

		// Token: 0x06001A13 RID: 6675 RVA: 0x000B999C File Offset: 0x000B7B9C
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void <<EMPTY_NAME>>(StringBuilder A_0, wui A_1)
		{
			if (Operators.CompareString(this.HID, "", true) == 0)
			{
				A_0.AppendLine("<label class='weui_cell weui_check_label' for='" + base.ID + "'>");
			}
			else
			{
				A_0.AppendLine(string.Concat(new string[]
				{
					"<label id='",
					this.HID,
					"' name='",
					this.HID,
					"' class='weui_cell weui_check_label' for='",
					base.ID,
					"'>"
				}));
			}
			A_0.AppendLine("<div class='weui_cell_hd'>");
			string text;
			if (Operators.CompareString(base.Class, "", true) == 0)
			{
				text = "<input type='checkbox' class='" + this.baseclass + "'";
			}
			else
			{
				text = string.Concat(new string[]
				{
					"<input type='checkbox' class='",
					this.baseclass,
					" ",
					base.Class,
					"'"
				});
			}
			text = string.Concat(new string[]
			{
				text,
				" name='",
				base.ID,
				"' id='",
				base.ID,
				"'"
			});
			if (Operators.CompareString(this.OoO0OOo_00.0O., "", true) > 0)
			{
				text = text + " value='" + this.OoO0OOo_00.0O. + "'";
			}
			if (Operators.CompareString(base.Attribute, "", true) > 0)
			{
				text = text + " " + base.Attribute;
			}
			if (this.Checked)
			{
				text += " checked";
			}
			if (!this.Enabled)
			{
				text += " disabled";
			}
			text += "/>";
			A_0.AppendLine(text);
			A_0.AppendLine("<i class='weui_icon_checked'></i>");
			A_0.AppendLine("</div>");
			A_0.AppendLine("<div class='weui_cell_bd weui_cell_primary'>");
			A_0.AppendLine("<p>" + this.Text + "</p>");
			A_0.AppendLine("</div>");
			A_0.AppendLine("</label>");
		}

		// Token: 0x04000AF1 RID: 2801
		private string <<EMPTY_NAME>>;

		// Token: 0x04000AF2 RID: 2802
		private bool <<EMPTY_NAME>>;

		// Token: 0x04000AF3 RID: 2803
		private bool <<EMPTY_NAME>>;

		// Token: 0x04000AF4 RID: 2804
		private string <<EMPTY_NAME>>;

		// Token: 0x04000AF5 RID: 2805
		private string <<EMPTY_NAME>>;
	}
}
