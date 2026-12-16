using System;
using System.ComponentModel;
using System.Text;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x0200022C RID: 556
	[o_00__("A0052")]
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class wRadion : wElement, O__O__OoO_
	{
		/// <summary>
		/// 标题
		/// </summary>
		// Token: 0x17000594 RID: 1428
		// (get) Token: 0x06001A8B RID: 6795 RVA: 0x000BC554 File Offset: 0x000BA754
		// (set) Token: 0x06001A8C RID: 6796 RVA: 0x000BC55C File Offset: 0x000BA75C
		public string Text
		{
			get
			{
				return this.oO._o_O_.;
			}
			set
			{
				this.oO._o_O_. = value;
			}
		}

		/// <summary>
		/// 默认是否勾选
		/// </summary>
		// Token: 0x17000595 RID: 1429
		// (get) Token: 0x06001A8D RID: 6797 RVA: 0x000BC565 File Offset: 0x000BA765
		// (set) Token: 0x06001A8E RID: 6798 RVA: 0x000BC56D File Offset: 0x000BA76D
		public bool Checked
		{
			get
			{
				return this.oo.O0o_oo.;
			}
			set
			{
				this.oo.O0o_oo. = value;
			}
		}

		// Token: 0x06001A8F RID: 6799 RVA: 0x000BC576 File Offset: 0x000BA776
		internal wRadion(string A_0, string A_1, string A_2) : base(A_0, A_1)
		{
			this.O.00000___o. = true;
			this.Text = A_2;
		}

		// Token: 0x06001A90 RID: 6800 RVA: 0x000BC58E File Offset: 0x000BA78E
		internal wRadion(string A_0, string A_1, string A_2, bool A_3) : base(A_0, A_1)
		{
			this.O.00000___o. = true;
			this.Checked = A_3;
			this.Text = A_2;
		}

		/// <summary>
		/// 逻辑型，设置为False，将无法勾选此列表项
		/// </summary>
		/// <returns></returns>
		// Token: 0x17000596 RID: 1430
		// (get) Token: 0x06001A91 RID: 6801 RVA: 0x000BC5AE File Offset: 0x000BA7AE
		// (set) Token: 0x06001A92 RID: 6802 RVA: 0x000BC5B6 File Offset: 0x000BA7B6
		public bool Enabled
		{
			get
			{
				return this.O.00000___o.;
			}
			set
			{
				this.O.00000___o. = value;
			}
		}

		// Token: 0x17000597 RID: 1431
		// (get) Token: 0x06001A93 RID: 6803 RVA: 0x000BC5BF File Offset: 0x000BA7BF
		// (set) Token: 0x06001A94 RID: 6804 RVA: 0x000BC5C7 File Offset: 0x000BA7C7
		[EditorBrowsable(EditorBrowsableState.Never)]
		public string HID
		{
			get
			{
				return this.ooOoOo__o_._.;
			}
			set
			{
				this.ooOoOo__o_._. = value;
			}
		}

		/// <summary>
		/// 字符型，勾选后传递给服务端的值，如果不设置，将传递ID值给服务端
		/// </summary>
		// Token: 0x17000598 RID: 1432
		// (get) Token: 0x06001A95 RID: 6805 RVA: 0x000BC5D0 File Offset: 0x000BA7D0
		// (set) Token: 0x06001A96 RID: 6806 RVA: 0x000BC5D8 File Offset: 0x000BA7D8
		public string Value
		{
			get
			{
				return this.O.00000___o.;
			}
			set
			{
				this.O.00000___o. = value;
			}
		}

		// Token: 0x17000599 RID: 1433
		// (get) Token: 0x06001A97 RID: 6807 RVA: 0x000BC5E1 File Offset: 0x000BA7E1
		private string baseclass
		{
			get
			{
				return "weui_check";
			}
		}

		// Token: 0x06001A98 RID: 6808 RVA: 0x000BC5E8 File Offset: 0x000BA7E8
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
			A_0.AppendLine("<div class='weui_cell_bd weui_cell_primary'>");
			A_0.AppendLine(" <p>" + this.Text + "</p>");
			A_0.AppendLine("</div>");
			A_0.AppendLine("<div class='weui_cell_ft'>");
			string text;
			if (Operators.CompareString(base.Class, "", true) == 0)
			{
				text = "<input type='radio' class='" + this.baseclass + "'";
			}
			else
			{
				text = string.Concat(new string[]
				{
					"<input type='radio' class='",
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
				base.PID,
				"' id='",
				base.ID,
				"' value = '",
				Interaction.IIf(Operators.CompareString(this.O.00000___o., "", true) > 0, this.O.00000___o., base.ID).ToString(),
				"'"
			});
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
			A_0.AppendLine(" <span class='weui_icon_checked'></span>");
			A_0.AppendLine("</div>");
			A_0.AppendLine("</label>");
		}

		// Token: 0x04000B32 RID: 2866
		private string <<EMPTY_NAME>>;

		// Token: 0x04000B33 RID: 2867
		private bool <<EMPTY_NAME>>;

		// Token: 0x04000B34 RID: 2868
		private bool <<EMPTY_NAME>>;

		// Token: 0x04000B35 RID: 2869
		private string <<EMPTY_NAME>>;

		// Token: 0x04000B36 RID: 2870
		private string <<EMPTY_NAME>>;
	}
}
