using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x0200023A RID: 570
	[o_00__("A0054")]
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class wUploader : wElement, O__O__OoO_
	{
		// Token: 0x06001B45 RID: 6981 RVA: 0x000BFFC4 File Offset: 0x000BE1C4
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

		/// <summary>
		/// 增加图片
		/// </summary>
		/// <param name="image">图片文件，含路径</param>
		// Token: 0x06001B46 RID: 6982 RVA: 0x000C003B File Offset: 0x000BE23B
		public void AddImage(string image)
		{
			this.OO___oO.O..Add(image, image);
			this.O00O_.O__..Add(image);
		}

		/// <summary>
		/// 增加缩略图及对应的图片
		/// </summary>
		/// <param name="thumbnail">缩略图文件，含路径</param>
		/// <param name="image">图片文件，含路径</param>
		// Token: 0x06001B47 RID: 6983 RVA: 0x000C0056 File Offset: 0x000BE256
		[o_00__("A0093")]
		public void AddImage(string thumbnail, string image)
		{
			this.OO___oO.O..Add(thumbnail, image);
			this.O00O_.O__..Add(thumbnail);
		}

		/// <summary>
		/// 组件标题
		/// </summary>
		// Token: 0x170005CA RID: 1482
		// (get) Token: 0x06001B48 RID: 6984 RVA: 0x000C0071 File Offset: 0x000BE271
		// (set) Token: 0x06001B49 RID: 6985 RVA: 0x000C0079 File Offset: 0x000BE279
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

		/// <summary>
		/// 是否允许删除图片，默认为False
		/// </summary>
		// Token: 0x170005CB RID: 1483
		// (get) Token: 0x06001B4A RID: 6986 RVA: 0x000C0082 File Offset: 0x000BE282
		// (set) Token: 0x06001B4B RID: 6987 RVA: 0x000C008A File Offset: 0x000BE28A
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

		/// <summary>
		/// 是否允许增加图片，默认为True
		/// </summary>
		// Token: 0x170005CC RID: 1484
		// (get) Token: 0x06001B4C RID: 6988 RVA: 0x000C0093 File Offset: 0x000BE293
		// (set) Token: 0x06001B4D RID: 6989 RVA: 0x000C009B File Offset: 0x000BE29B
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

		/// <summary>
		/// 标题位置，0表示标题靠左，1表示标题靠上，默认为1
		/// </summary>
		// Token: 0x170005CD RID: 1485
		// (get) Token: 0x06001B4E RID: 6990 RVA: 0x000C00A4 File Offset: 0x000BE2A4
		// (set) Token: 0x06001B4F RID: 6991 RVA: 0x000C00AC File Offset: 0x000BE2AC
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

		/// <summary>
		/// 设置为True，可以逐个增加或删除文件
		/// </summary>
		// Token: 0x170005CE RID: 1486
		// (get) Token: 0x06001B50 RID: 6992 RVA: 0x000C00B5 File Offset: 0x000BE2B5
		// (set) Token: 0x06001B51 RID: 6993 RVA: 0x000C00BD File Offset: 0x000BE2BD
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

		/// <summary>
		/// 图片压缩后的宽度
		/// </summary>
		// Token: 0x170005CF RID: 1487
		// (get) Token: 0x06001B52 RID: 6994 RVA: 0x000C00C6 File Offset: 0x000BE2C6
		// (set) Token: 0x06001B53 RID: 6995 RVA: 0x000C00CE File Offset: 0x000BE2CE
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

		/// <summary>
		/// 图片压缩后的高度
		/// </summary>
		// Token: 0x170005D0 RID: 1488
		// (get) Token: 0x06001B54 RID: 6996 RVA: 0x000C00D7 File Offset: 0x000BE2D7
		// (set) Token: 0x06001B55 RID: 6997 RVA: 0x000C00DF File Offset: 0x000BE2DF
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

		/// <summary>
		/// 图片旋转角度,1旋转90度,2旋转180度,3旋转270度
		/// </summary>
		// Token: 0x170005D1 RID: 1489
		// (get) Token: 0x06001B56 RID: 6998 RVA: 0x000C00E8 File Offset: 0x000BE2E8
		// (set) Token: 0x06001B57 RID: 6999 RVA: 0x000C00F0 File Offset: 0x000BE2F0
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

		/// <summary>
		/// 如果希望不能从相册选择，而是直接拍照上传，可以将此属性设置为"camera"，
		/// </summary>
		/// <returns></returns>
		// Token: 0x170005D2 RID: 1490
		// (get) Token: 0x06001B58 RID: 7000 RVA: 0x000C00F9 File Offset: 0x000BE2F9
		// (set) Token: 0x06001B59 RID: 7001 RVA: 0x000C0101 File Offset: 0x000BE301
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

		/// <summary>
		/// 在安卓手机中使用微信浏览器，需要将此属性设置为"image/*"，才能使用摄像头拍照上传
		/// </summary>
		/// <returns></returns>
		// Token: 0x170005D3 RID: 1491
		// (get) Token: 0x06001B5A RID: 7002 RVA: 0x000C010A File Offset: 0x000BE30A
		// (set) Token: 0x06001B5B RID: 7003 RVA: 0x000C0112 File Offset: 0x000BE312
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

		// Token: 0x06001B5C RID: 7004 RVA: 0x000C011C File Offset: 0x000BE31C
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

		// Token: 0x04000B79 RID: 2937
		private string <<EMPTY_NAME>>;

		// Token: 0x04000B7A RID: 2938
		private bool <<EMPTY_NAME>>;

		// Token: 0x04000B7B RID: 2939
		private Dictionary<string, string> <<EMPTY_NAME>>;

		// Token: 0x04000B7C RID: 2940
		private List<string> <<EMPTY_NAME>>;

		// Token: 0x04000B7D RID: 2941
		private List<string> <<EMPTY_NAME>>;

		// Token: 0x04000B7E RID: 2942
		private int <<EMPTY_NAME>>;

		// Token: 0x04000B7F RID: 2943
		private bool <<EMPTY_NAME>>;

		// Token: 0x04000B80 RID: 2944
		private bool <<EMPTY_NAME>>;

		// Token: 0x04000B81 RID: 2945
		private bool <<EMPTY_NAME>>;

		// Token: 0x04000B82 RID: 2946
		private int <<EMPTY_NAME>>;

		// Token: 0x04000B83 RID: 2947
		private int <<EMPTY_NAME>>;

		// Token: 0x04000B84 RID: 2948
		private int <<EMPTY_NAME>>;

		// Token: 0x04000B85 RID: 2949
		public string <<EMPTY_NAME>>;

		// Token: 0x04000B86 RID: 2950
		private string <<EMPTY_NAME>>;
	}
}
