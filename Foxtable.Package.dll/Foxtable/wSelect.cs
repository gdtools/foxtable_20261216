using System;
using System.ComponentModel;
using System.Text;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x02000220 RID: 544
	[EditorBrowsable(EditorBrowsableState.Never)]
	[o_00__("A0048")]
	public class wSelect : wElement, O__O__OoO_
	{
		// Token: 0x0600194A RID: 6474 RVA: 0x000A43E1 File Offset: 0x000A25E1
		internal wSelect(string A_0, string A_1, string A_2) : base(A_0, A_1)
		{
			this.o_o0_.o_00oO. = true;
			this.O00ooo.oo__oo. = true;
			this.o_o0_.o_00oO. = A_2;
		}

		// Token: 0x0600194B RID: 6475 RVA: 0x000A4400 File Offset: 0x000A2600
		internal wSelect(string A_0, string A_1, string A_2, string A_3) : base(A_0, A_1)
		{
			this.o_o0_.o_00oO. = true;
			this.O00ooo.oo__oo. = true;
			this.o_o0_.o_00oO. = A_2;
			this.O_.__0o. = A_3;
		}

		// Token: 0x17000599 RID: 1433
		// (get) Token: 0x0600194C RID: 6476 RVA: 0x000A4427 File Offset: 0x000A2627
		// (set) Token: 0x0600194D RID: 6477 RVA: 0x000A442F File Offset: 0x000A262F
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

		// Token: 0x1700059A RID: 1434
		// (get) Token: 0x0600194E RID: 6478 RVA: 0x000A4438 File Offset: 0x000A2638
		// (set) Token: 0x0600194F RID: 6479 RVA: 0x000A4440 File Offset: 0x000A2640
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

		// Token: 0x1700059B RID: 1435
		// (get) Token: 0x06001950 RID: 6480 RVA: 0x000A4449 File Offset: 0x000A2649
		// (set) Token: 0x06001951 RID: 6481 RVA: 0x000A4451 File Offset: 0x000A2651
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

		// Token: 0x1700059C RID: 1436
		// (get) Token: 0x06001952 RID: 6482 RVA: 0x000A445A File Offset: 0x000A265A
		// (set) Token: 0x06001953 RID: 6483 RVA: 0x000A4462 File Offset: 0x000A2662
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

		// Token: 0x1700059D RID: 1437
		// (get) Token: 0x06001954 RID: 6484 RVA: 0x000A446B File Offset: 0x000A266B
		// (set) Token: 0x06001955 RID: 6485 RVA: 0x000A4473 File Offset: 0x000A2673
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

		// Token: 0x1700059E RID: 1438
		// (get) Token: 0x06001956 RID: 6486 RVA: 0x000A447C File Offset: 0x000A267C
		private string baseClass
		{
			get
			{
				return "weui_select";
			}
		}

		// Token: 0x06001957 RID: 6487 RVA: 0x000A4484 File Offset: 0x000A2684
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

		// Token: 0x06001958 RID: 6488 RVA: 0x000A454C File Offset: 0x000A274C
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

		// Token: 0x04000AAA RID: 2730
		private string <<EMPTY_NAME>>;

		// Token: 0x04000AAB RID: 2731
		private string <<EMPTY_NAME>>;

		// Token: 0x04000AAC RID: 2732
		private bool <<EMPTY_NAME>>;

		// Token: 0x04000AAD RID: 2733
		private bool <<EMPTY_NAME>>;

		// Token: 0x04000AAE RID: 2734
		private string <<EMPTY_NAME>>;

		// Token: 0x04000AAF RID: 2735
		private bool <<EMPTY_NAME>>;
	}
}
