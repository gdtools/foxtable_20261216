using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x0200021D RID: 541
	[EditorBrowsable(EditorBrowsableState.Never)]
	[o_00__("A0051")]
	public class wInputCell : wElement, O__O__OoO_
	{
		// Token: 0x06001932 RID: 6450 RVA: 0x000A3C8C File Offset: 0x000A1E8C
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

		// Token: 0x06001933 RID: 6451 RVA: 0x000A3D04 File Offset: 0x000A1F04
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

		// Token: 0x06001934 RID: 6452 RVA: 0x000A3D44 File Offset: 0x000A1F44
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

		// Token: 0x06001935 RID: 6453 RVA: 0x000A3D94 File Offset: 0x000A1F94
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

		// Token: 0x06001936 RID: 6454 RVA: 0x000A3DCC File Offset: 0x000A1FCC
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

		// Token: 0x06001937 RID: 6455 RVA: 0x000A3E04 File Offset: 0x000A2004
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

		// Token: 0x06001938 RID: 6456 RVA: 0x000A3E3C File Offset: 0x000A203C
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

		// Token: 0x06001939 RID: 6457 RVA: 0x000A3F30 File Offset: 0x000A2130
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

		// Token: 0x04000A9F RID: 2719
		private List<wElement>[] <<EMPTY_NAME>>;

		// Token: 0x04000AA0 RID: 2720
		private int <<EMPTY_NAME>>;

		// Token: 0x04000AA1 RID: 2721
		private bool <<EMPTY_NAME>>;

		// Token: 0x04000AA2 RID: 2722
		private int <<EMPTY_NAME>>;

		// Token: 0x04000AA3 RID: 2723
		private bool <<EMPTY_NAME>>;
	}
}
