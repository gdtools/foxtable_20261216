using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x0200022D RID: 557
	[o_00__("A0054")]
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class wUploader : wElement, O__O__OoO_
	{
		// Token: 0x060019F6 RID: 6646 RVA: 0x000A7B9C File Offset: 0x000A5D9C
		internal wUploader(string A_0, string A_1, string A_2, bool A_3, string A_4) : base(A_0, A_1)
		{
			this.OO___oO.O. = new Dictionary<string, string>();
			this.OO___oO.O. = new List<string>();
			this.O00O_.O__. = new List<string>();
			this.O0o0_O_.0oO_o. = 1;
			this.o00_o00O_0.o. = true;
			this.O_0O.o. = false;
			this.O00O_.O__. = -1;
			this.O_0O.o. = -1;
			this.o00O0___.Ooo0. = 0;
			this.OO___oO.O. = A_2;
			this.OO___oO.O. = A_3;
			this.oooo.0o_oooOo0. = A_4;
		}

		// Token: 0x060019F7 RID: 6647 RVA: 0x000A7C13 File Offset: 0x000A5E13
		public void AddImage(string image)
		{
			this.OO___oO.O..Add(image, image);
			this.O00O_.O__..Add(image);
		}

		// Token: 0x060019F8 RID: 6648 RVA: 0x000A7C2E File Offset: 0x000A5E2E
		[o_00__("A0093")]
		public void AddImage(string thumbnail, string image)
		{
			this.OO___oO.O..Add(thumbnail, image);
			this.O00O_.O__..Add(thumbnail);
		}

		// Token: 0x170005C9 RID: 1481
		// (get) Token: 0x060019F9 RID: 6649 RVA: 0x000A7C49 File Offset: 0x000A5E49
		// (set) Token: 0x060019FA RID: 6650 RVA: 0x000A7C51 File Offset: 0x000A5E51
		public string Label
		{
			get
			{
				return this.OO___oO.O.;
			}
			set
			{
				this.OO___oO.O. = value;
			}
		}

		// Token: 0x170005CA RID: 1482
		// (get) Token: 0x060019FB RID: 6651 RVA: 0x000A7C5A File Offset: 0x000A5E5A
		// (set) Token: 0x060019FC RID: 6652 RVA: 0x000A7C62 File Offset: 0x000A5E62
		[o_00__("A0092")]
		public bool AllowDelete
		{
			get
			{
				return this.O_0O.o.;
			}
			set
			{
				this.O_0O.o. = value;
			}
		}

		// Token: 0x170005CB RID: 1483
		// (get) Token: 0x060019FD RID: 6653 RVA: 0x000A7C6B File Offset: 0x000A5E6B
		// (set) Token: 0x060019FE RID: 6654 RVA: 0x000A7C73 File Offset: 0x000A5E73
		[o_00__("A0091")]
		public bool AllowAdd
		{
			get
			{
				return this.o00_o00O_0.o.;
			}
			set
			{
				this.o00_o00O_0.o. = value;
			}
		}

		// Token: 0x170005CC RID: 1484
		// (get) Token: 0x060019FF RID: 6655 RVA: 0x000A7C7C File Offset: 0x000A5E7C
		// (set) Token: 0x06001A00 RID: 6656 RVA: 0x000A7C84 File Offset: 0x000A5E84
		[o_00__("A0089")]
		public int TextPosition
		{
			get
			{
				return this.O0o0_O_.0oO_o.;
			}
			set
			{
				this.O0o0_O_.0oO_o. = value;
			}
		}

		// Token: 0x170005CD RID: 1485
		// (get) Token: 0x06001A01 RID: 6657 RVA: 0x000A7C8D File Offset: 0x000A5E8D
		// (set) Token: 0x06001A02 RID: 6658 RVA: 0x000A7C95 File Offset: 0x000A5E95
		[o_00__("A0106")]
		public bool Incremental
		{
			get
			{
				return this.o00O0___.Ooo0.;
			}
			set
			{
				this.o00O0___.Ooo0. = value;
			}
		}

		// Token: 0x170005CE RID: 1486
		// (get) Token: 0x06001A03 RID: 6659 RVA: 0x000A7C9E File Offset: 0x000A5E9E
		// (set) Token: 0x06001A04 RID: 6660 RVA: 0x000A7CA6 File Offset: 0x000A5EA6
		[o_00__("A0251")]
		public int ScaleWidth
		{
			get
			{
				return this.O00O_.O__.;
			}
			set
			{
				this.O00O_.O__. = value;
			}
		}

		// Token: 0x170005CF RID: 1487
		// (get) Token: 0x06001A05 RID: 6661 RVA: 0x000A7CAF File Offset: 0x000A5EAF
		// (set) Token: 0x06001A06 RID: 6662 RVA: 0x000A7CB7 File Offset: 0x000A5EB7
		[o_00__("A0251")]
		public int ScaleHeight
		{
			get
			{
				return this.O_0O.o.;
			}
			set
			{
				this.O_0O.o. = value;
			}
		}

		// Token: 0x170005D0 RID: 1488
		// (get) Token: 0x06001A07 RID: 6663 RVA: 0x000A7CC0 File Offset: 0x000A5EC0
		// (set) Token: 0x06001A08 RID: 6664 RVA: 0x000A7CC8 File Offset: 0x000A5EC8
		[o_00__("0257")]
		public int Rotate
		{
			get
			{
				return this.o00O0___.Ooo0.;
			}
			set
			{
				this.o00O0___.Ooo0. = value;
			}
		}

		// Token: 0x170005D1 RID: 1489
		// (get) Token: 0x06001A09 RID: 6665 RVA: 0x000A7CD1 File Offset: 0x000A5ED1
		// (set) Token: 0x06001A0A RID: 6666 RVA: 0x000A7CD9 File Offset: 0x000A5ED9
		public string Capture
		{
			get
			{
				return this.o00_o00O_0.o.;
			}
			set
			{
				this.o00_o00O_0.o. = value;
			}
		}

		// Token: 0x170005D2 RID: 1490
		// (get) Token: 0x06001A0B RID: 6667 RVA: 0x000A7CE2 File Offset: 0x000A5EE2
		// (set) Token: 0x06001A0C RID: 6668 RVA: 0x000A7CEA File Offset: 0x000A5EEA
		public string Accept
		{
			get
			{
				return this.oooo.0o_oooOo0.;
			}
			set
			{
				this.oooo.0o_oooOo0. = value;
			}
		}

		// Token: 0x06001A0D RID: 6669 RVA: 0x000A7CF4 File Offset: 0x000A5EF4
		[EditorBrowsable(EditorBrowsableState.Never)]
		public void BuildHtml(StringBuilder sb, wui wui)
		{
			sb.AppendLine("  <div class='weui_cell'>");
			if (Operators.CompareString(this.OO___oO.O., "", true) > 0 && this.O0o0_O_.0oO_o. == 0)
			{
				sb.AppendLine("<div class='weui_cell_hd'><label class='weui_label'>" + this.OO___oO.O. + "</label></div>");
			}
			sb.AppendLine("<div class='weui_cell_bd weui_cell_primary'>");
			sb.AppendLine(" <div class='weui_uploader'>");
			if (Operators.CompareString(this.OO___oO.O., "", true) > 0 && this.O0o0_O_.0oO_o. == 1)
			{
				sb.AppendLine("<div class='weui_uploader_hd weui_cell'>");
				if (this.OO___oO.O..IndexOf('\v') == -1)
				{
					sb.AppendLine("<div class='weui_cell_bd weui_cell_primary'>" + this.OO___oO.O. + "</div>");
				}
				else
				{
					string[] array = this.OO___oO.O..Split(new char[]
					{
						'\v'
					});
					sb.AppendLine("<div class='weui_cell_bd weui_cell_primary'>" + array[0] + "</div>");
					sb.AppendLine("<div class='weui_cell_ft'>" + array[1] + "</div>");
				}
				sb.AppendLine("</div>");
			}
			sb.AppendLine(" <div class='weui_uploader_bd'>");
			sb.AppendLine("<ul class='weui_uploader_files' id='" + base.ID + "_thumbnails'>");
			if (this.OO___oO.O..Count > 0)
			{
				try
				{
					foreach (string text in this.O00O_.O__.)
					{
						sb.AppendLine(string.Concat(new string[]
						{
							"<li data-gid='",
							base.ID,
							"_gallery' data-image='",
							this.OO___oO.O.[text],
							"' class='weui_uploader_file' style='background-image:url(",
							text,
							")'></li>"
						}));
					}
				}
				finally
				{
					List<string>.Enumerator enumerator;
					((IDisposable)enumerator).Dispose();
				}
			}
			sb.AppendLine("</ul>");
			if (this.o00_o00O_0.o.)
			{
				sb.AppendLine("<div class='weui_uploader_input_wrp'>");
				sb.AppendLine("<div id='" + base.ID + "_counter' class='fox_uploader_Counter'></div>");
				sb.AppendLine(string.Concat(new string[]
				{
					"<input class='weui_uploader_input' type='file' id='",
					base.ID,
					"' name='",
					base.ID,
					"'",
					Interaction.IIf(this.OO___oO.O., " multiple ", "").ToString(),
					Interaction.IIf(this.o00O0___.Ooo0., " data-incremental", "").ToString(),
					Interaction.IIf(Operators.CompareString(this.oooo.0o_oooOo0., "", true) > 0, " accept='" + this.oooo.0o_oooOo0. + "'", "").ToString(),
					Interaction.IIf(Operators.CompareString(this.o00_o00O_0.o., "", true) > 0, " capture='" + this.o00_o00O_0.o. + "'", "").ToString(),
					Interaction.IIf(this.O00O_.O__. > 0, " data-scalewidth=" + Conversions.ToString(this.O00O_.O__.), "").ToString(),
					Interaction.IIf(this.O_0O.o. > 0, " data-scaleheight=" + Conversions.ToString(this.O_0O.o.), "").ToString(),
					Interaction.IIf(this.o00O0___.Ooo0. > 0, " data-rotate=" + Conversions.ToString(this.o00O0___.Ooo0.), "").ToString(),
					" />"
				}));
				sb.AppendLine("</div>");
			}
			sb.AppendLine("</div>");
			sb.AppendLine("</div>");
			sb.AppendLine("</div>");
			sb.AppendLine("</div>");
			if (this.O_0O.o. && this.OO___oO.O..Count > 0)
			{
				string text2 = base.ID + "_deleted";
				sb.Append(string.Concat(new string[]
				{
					"<input name='",
					text2,
					"' id='",
					text2,
					"' hidden>"
				}));
			}
			wGallery wGallery = new wGallery("", base.ID + "_gallery", false, true);
			wGallery.Delete = this.O_0O.o.;
			wGallery.OO_o._OoO0. = base.ID;
			try
			{
				foreach (string text3 in this.OO___oO.O..Values)
				{
					wGallery.AddImage(new string[]
					{
						text3
					});
				}
			}
			finally
			{
				Dictionary<string, string>.ValueCollection.Enumerator enumerator2;
				((IDisposable)enumerator2).Dispose();
			}
			wui.OO.OO_oO0oO0_O..Add(base.ID + "_gallery", wGallery);
		}

		// Token: 0x04000AEC RID: 2796
		private string <<EMPTY_NAME>>;

		// Token: 0x04000AED RID: 2797
		private bool <<EMPTY_NAME>>;

		// Token: 0x04000AEE RID: 2798
		private Dictionary<string, string> <<EMPTY_NAME>>;

		// Token: 0x04000AEF RID: 2799
		private List<string> <<EMPTY_NAME>>;

		// Token: 0x04000AF0 RID: 2800
		private List<string> <<EMPTY_NAME>>;

		// Token: 0x04000AF1 RID: 2801
		private int <<EMPTY_NAME>>;

		// Token: 0x04000AF2 RID: 2802
		private bool <<EMPTY_NAME>>;

		// Token: 0x04000AF3 RID: 2803
		private bool <<EMPTY_NAME>>;

		// Token: 0x04000AF4 RID: 2804
		private bool <<EMPTY_NAME>>;

		// Token: 0x04000AF5 RID: 2805
		private int <<EMPTY_NAME>>;

		// Token: 0x04000AF6 RID: 2806
		private int <<EMPTY_NAME>>;

		// Token: 0x04000AF7 RID: 2807
		private int <<EMPTY_NAME>>;

		// Token: 0x04000AF8 RID: 2808
		public string <<EMPTY_NAME>>;

		// Token: 0x04000AF9 RID: 2809
		private string <<EMPTY_NAME>>;
	}
}
