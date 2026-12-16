using System;
using System.ComponentModel;
using System.Text;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x02000213 RID: 531
	[o_00__("A0008")]
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class wButton : wElement, O__O__OoO_
	{
		// Token: 0x060019DD RID: 6621 RVA: 0x000B8C6C File Offset: 0x000B6E6C
		internal wButton(string A_0, string A_1, string A_2) : base(A_0, A_1)
		{
			this.Oo0.0O__0o0o00. = true;
			this.O0._00. = A_2;
		}

		// Token: 0x060019DE RID: 6622 RVA: 0x000B8C84 File Offset: 0x000B6E84
		internal wButton(string A_0, string A_1, string A_2, string A_3) : base(A_0, A_1)
		{
			this.Oo0.0O__0o0o00. = true;
			this.O0._00. = A_2;
			this.O_O0_oO.OO. = A_3;
		}

		// Token: 0x060019DF RID: 6623 RVA: 0x000B8CA4 File Offset: 0x000B6EA4
		internal wButton(string A_0, string A_1, string A_2, string A_3, string A_4) : base(A_0, A_1)
		{
			this.Oo0.0O__0o0o00. = true;
			this.O0._00. = A_2;
			this.O_O0_oO.OO. = A_3;
			this.Oo0.0O__0o0o00. = A_4;
		}

		// Token: 0x17000563 RID: 1379
		// (get) Token: 0x060019E0 RID: 6624 RVA: 0x000B8CCC File Offset: 0x000B6ECC
		private string TagName
		{
			get
			{
				string result;
				if (Operators.CompareString(this.Oo0.0O__0o0o00., "", true) > 0 || this.O_0oO_._oO0_0.)
				{
					result = "a";
				}
				else
				{
					result = "button";
				}
				return result;
			}
		}

		/// <summary>
		/// 逻辑型，按钮是否可用
		/// </summary>
		/// <returns></returns>
		// Token: 0x17000564 RID: 1380
		// (get) Token: 0x060019E1 RID: 6625 RVA: 0x000B8D04 File Offset: 0x000B6F04
		// (set) Token: 0x060019E2 RID: 6626 RVA: 0x000B8D0C File Offset: 0x000B6F0C
		public bool Enabled
		{
			get
			{
				return this.Oo0.0O__0o0o00.;
			}
			set
			{
				this.Oo0.0O__0o0o00. = value;
			}
		}

		/// <summary>
		/// 用于设置按钮的颜色，默认为0，表示绿色，1表示灰色，2表示红色
		/// </summary>
		// Token: 0x17000565 RID: 1381
		// (get) Token: 0x060019E3 RID: 6627 RVA: 0x000B8D15 File Offset: 0x000B6F15
		// (set) Token: 0x060019E4 RID: 6628 RVA: 0x000B8D1D File Offset: 0x000B6F1D
		[o_00__("A0008")]
		public int Kind
		{
			get
			{
				return this.Oo0.0O__0o0o00.;
			}
			set
			{
				this.Oo0.0O__0o0o00. = value;
			}
		}

		/// <summary>
		/// 逻辑型，设置为True，将使用小尺寸按钮
		/// </summary>
		// Token: 0x17000566 RID: 1382
		// (get) Token: 0x060019E5 RID: 6629 RVA: 0x000B8D26 File Offset: 0x000B6F26
		// (set) Token: 0x060019E6 RID: 6630 RVA: 0x000B8D2E File Offset: 0x000B6F2E
		public bool Mini
		{
			get
			{
				return this.O0._00.;
			}
			set
			{
				this.O0._00. = value;
			}
		}

		/// <summary>
		/// 当按钮的类型为submit时，可以给按钮的Value设置一个值，此值将作为表单数据的一部分提交到服务器
		/// </summary>
		// Token: 0x17000567 RID: 1383
		// (get) Token: 0x060019E7 RID: 6631 RVA: 0x000B8D37 File Offset: 0x000B6F37
		// (set) Token: 0x060019E8 RID: 6632 RVA: 0x000B8D3F File Offset: 0x000B6F3F
		[o_00__("A0122")]
		public string Value
		{
			get
			{
				return this.o._OOo_0O0.;
			}
			set
			{
				this.o._OOo_0O0. = value;
			}
		}

		/// <summary>
		/// 当按钮的类型为submit时，可通过此属性设置接收表单数据的目标网页地址
		/// </summary>
		// Token: 0x17000568 RID: 1384
		// (get) Token: 0x060019E9 RID: 6633 RVA: 0x000B8D48 File Offset: 0x000B6F48
		// (set) Token: 0x060019EA RID: 6634 RVA: 0x000B8D50 File Offset: 0x000B6F50
		[o_00__("A0122")]
		public string FormAction
		{
			get
			{
				return this.O_.o_0O_0.;
			}
			set
			{
				this.O_.o_0O_0. = value;
			}
		}

		// Token: 0x17000569 RID: 1385
		// (get) Token: 0x060019EB RID: 6635 RVA: 0x000B8D5C File Offset: 0x000B6F5C
		public string baseClass
		{
			get
			{
				string text = Interaction.IIf(this.O_0oO_._oO0_0., "weui_btn_dialog", "weui_btn").ToString();
				if (!this.Enabled)
				{
					text += "  weui_btn_disabled";
				}
				switch (this.Kind)
				{
				case 0:
					if (this.O_0oO_._oO0_0.)
					{
						text += " primary";
					}
					else
					{
						text += " weui_btn_primary";
					}
					break;
				case 1:
					if (this.O_0oO_._oO0_0.)
					{
						text += " default";
					}
					else
					{
						text += " weui_btn_default";
					}
					break;
				case 2:
					text += " weui_btn_warn";
					break;
				}
				if (this.Mini)
				{
					text += " weui_btn_mini";
				}
				return text;
			}
		}

		// Token: 0x060019EC RID: 6636 RVA: 0x000B8E1C File Offset: 0x000B701C
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void <<EMPTY_NAME>>(StringBuilder A_0, wui A_1)
		{
			A_0.Append(string.Concat(new string[]
			{
				"<",
				this.TagName,
				" id='",
				base.ID,
				"' name='",
				base.ID,
				"'"
			}));
			if (Operators.CompareString(this.O_O0_oO.OO., "", true) > 0)
			{
				A_0.Append(" type='" + this.O_O0_oO.OO. + "'");
			}
			if (Operators.CompareString(base.Class, "", true) > 0)
			{
				A_0.Append(string.Concat(new string[]
				{
					" class='",
					this.baseClass,
					" ",
					base.Class,
					"'"
				}));
			}
			else
			{
				A_0.Append(" class='" + this.baseClass + "'");
			}
			if (Operators.CompareString(this.Oo0.0O__0o0o00., "", true) > 0 || this.O_0oO_._oO0_0.)
			{
				if (Operators.CompareString(this.Oo0.0O__0o0o00., "", true) == 0)
				{
					this.Oo0.0O__0o0o00. = "javascript:;";
				}
				A_0.Append(" href='" + this.Oo0.0O__0o0o00. + "'");
			}
			if (Operators.CompareString(this.o._OOo_0O0., "", true) > 0)
			{
				A_0.Append(" value='" + this.o._OOo_0O0. + "'");
			}
			if (Operators.CompareString(this.O_.o_0O_0., "", true) > 0)
			{
				A_0.Append(" formaction='" + this.O_.o_0O_0. + "'");
			}
			if (Operators.CompareString(base.Attribute, "", true) > 0)
			{
				A_0.Append(" " + base.Attribute);
			}
			A_0.Append(">");
			A_0.Append(this.O0._00.);
			A_0.AppendLine("</" + this.TagName + ">");
		}

		// Token: 0x04000ADC RID: 2780
		private string <<EMPTY_NAME>>;

		// Token: 0x04000ADD RID: 2781
		private int <<EMPTY_NAME>>;

		// Token: 0x04000ADE RID: 2782
		private bool <<EMPTY_NAME>>;

		// Token: 0x04000ADF RID: 2783
		private bool <<EMPTY_NAME>>;

		// Token: 0x04000AE0 RID: 2784
		private string <<EMPTY_NAME>>;

		// Token: 0x04000AE1 RID: 2785
		private string <<EMPTY_NAME>>;

		// Token: 0x04000AE2 RID: 2786
		private string <<EMPTY_NAME>>;

		// Token: 0x04000AE3 RID: 2787
		private string <<EMPTY_NAME>>;

		// Token: 0x04000AE4 RID: 2788
		internal bool <<EMPTY_NAME>>;
	}
}
