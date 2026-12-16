using System;
using System.Drawing;
using C1.C1Excel;

namespace Foxtable.XLS
{
	// Token: 0x02000500 RID: 1280
	public class Style
	{
		// Token: 0x060053AF RID: 21423 RVA: 0x00256A50 File Offset: 0x00254C50
		internal Style(XLStyle A_0)
		{
			this.o.o0__O_0oO. = A_0;
		}

		/// <summary>
		/// 设置水平对齐方式
		/// </summary>
		// Token: 0x1700124D RID: 4685
		// (get) Token: 0x060053B0 RID: 21424 RVA: 0x00256A5F File Offset: 0x00254C5F
		// (set) Token: 0x060053B1 RID: 21425 RVA: 0x00256A6C File Offset: 0x00254C6C
		[o_00__("1161")]
		public AlignHorzEnum AlignHorz
		{
			get
			{
				return (AlignHorzEnum)this.o.o0__O_0oO..AlignHorz;
			}
			set
			{
				this.o.o0__O_0oO..AlignHorz = (XLAlignHorzEnum)value;
			}
		}

		/// <summary>
		/// 设置垂直对齐方式
		/// </summary>
		// Token: 0x1700124E RID: 4686
		// (get) Token: 0x060053B2 RID: 21426 RVA: 0x00256A7A File Offset: 0x00254C7A
		// (set) Token: 0x060053B3 RID: 21427 RVA: 0x00256A87 File Offset: 0x00254C87
		[o_00__("1161")]
		public AlignVertEnum AlignVert
		{
			get
			{
				return (AlignVertEnum)this.o.o0__O_0oO..AlignVert;
			}
			set
			{
				this.o.o0__O_0oO..AlignVert = (XLAlignVertEnum)value;
			}
		}

		/// <summary>
		/// 背景颜色
		/// </summary>
		// Token: 0x1700124F RID: 4687
		// (get) Token: 0x060053B4 RID: 21428 RVA: 0x00256A95 File Offset: 0x00254C95
		// (set) Token: 0x060053B5 RID: 21429 RVA: 0x00256AA2 File Offset: 0x00254CA2
		public Color BackColor
		{
			get
			{
				return this.o.o0__O_0oO..BackColor;
			}
			set
			{
				this.o.o0__O_0oO..BackColor = value;
			}
		}

		/// <summary>
		/// 返回或设置下边框的类型
		/// </summary>
		// Token: 0x17001250 RID: 4688
		// (get) Token: 0x060053B6 RID: 21430 RVA: 0x00256AB0 File Offset: 0x00254CB0
		// (set) Token: 0x060053B7 RID: 21431 RVA: 0x00256ABD File Offset: 0x00254CBD
		[o_00__("1163")]
		public LineStyleEnum BorderBottom
		{
			get
			{
				return (LineStyleEnum)this.o.o0__O_0oO..BorderBottom;
			}
			set
			{
				this.o.o0__O_0oO..BorderBottom = (XLLineStyleEnum)value;
			}
		}

		/// <summary>
		/// 返回或设置下边框的颜色
		/// </summary>
		// Token: 0x17001251 RID: 4689
		// (get) Token: 0x060053B8 RID: 21432 RVA: 0x00256ACC File Offset: 0x00254CCC
		// (set) Token: 0x060053B9 RID: 21433 RVA: 0x00256AD9 File Offset: 0x00254CD9
		[o_00__("1163")]
		public Color BorderColorBottom
		{
			get
			{
				return this.o.o0__O_0oO..BorderColorBottom;
			}
			set
			{
				this.o.o0__O_0oO..BorderColorBottom = value;
			}
		}

		/// <summary>
		/// 返回或设置左边框的类型
		/// </summary>
		// Token: 0x17001252 RID: 4690
		// (get) Token: 0x060053BA RID: 21434 RVA: 0x00256AE7 File Offset: 0x00254CE7
		// (set) Token: 0x060053BB RID: 21435 RVA: 0x00256AF4 File Offset: 0x00254CF4
		[o_00__("1163")]
		public LineStyleEnum BorderLeft
		{
			get
			{
				return (LineStyleEnum)this.o.o0__O_0oO..BorderLeft;
			}
			set
			{
				this.o.o0__O_0oO..BorderLeft = (XLLineStyleEnum)value;
			}
		}

		/// <summary>
		/// 返回或设置左边框的颜色
		/// </summary>
		// Token: 0x17001253 RID: 4691
		// (get) Token: 0x060053BC RID: 21436 RVA: 0x00256B03 File Offset: 0x00254D03
		// (set) Token: 0x060053BD RID: 21437 RVA: 0x00256B10 File Offset: 0x00254D10
		[o_00__("1163")]
		public Color BorderColorLeft
		{
			get
			{
				return this.o.o0__O_0oO..BorderColorLeft;
			}
			set
			{
				this.o.o0__O_0oO..BorderColorLeft = value;
			}
		}

		/// <summary>
		/// 返回或设置上边框的类型
		/// </summary>
		// Token: 0x17001254 RID: 4692
		// (get) Token: 0x060053BE RID: 21438 RVA: 0x00256B1E File Offset: 0x00254D1E
		// (set) Token: 0x060053BF RID: 21439 RVA: 0x00256B2B File Offset: 0x00254D2B
		[o_00__("1163")]
		public LineStyleEnum BorderTop
		{
			get
			{
				return (LineStyleEnum)this.o.o0__O_0oO..BorderTop;
			}
			set
			{
				this.o.o0__O_0oO..BorderTop = (XLLineStyleEnum)value;
			}
		}

		/// <summary>
		/// 返回或设置上边框的颜色
		/// </summary>
		// Token: 0x17001255 RID: 4693
		// (get) Token: 0x060053C0 RID: 21440 RVA: 0x00256B3A File Offset: 0x00254D3A
		// (set) Token: 0x060053C1 RID: 21441 RVA: 0x00256B47 File Offset: 0x00254D47
		[o_00__("1163")]
		public Color BorderColorTop
		{
			get
			{
				return this.o.o0__O_0oO..BorderColorTop;
			}
			set
			{
				this.o.o0__O_0oO..BorderColorTop = value;
			}
		}

		/// <summary>
		/// 返回或设置右边框的类型
		/// </summary>
		// Token: 0x17001256 RID: 4694
		// (get) Token: 0x060053C2 RID: 21442 RVA: 0x00256B55 File Offset: 0x00254D55
		// (set) Token: 0x060053C3 RID: 21443 RVA: 0x00256B62 File Offset: 0x00254D62
		[o_00__("1163")]
		public LineStyleEnum BorderRight
		{
			get
			{
				return (LineStyleEnum)this.o.o0__O_0oO..BorderRight;
			}
			set
			{
				this.o.o0__O_0oO..BorderRight = (XLLineStyleEnum)value;
			}
		}

		/// <summary>
		/// 返回或设置右边框的颜色
		/// </summary>
		// Token: 0x17001257 RID: 4695
		// (get) Token: 0x060053C4 RID: 21444 RVA: 0x00256B71 File Offset: 0x00254D71
		// (set) Token: 0x060053C5 RID: 21445 RVA: 0x00256B7E File Offset: 0x00254D7E
		[o_00__("1163")]
		public Color BorderColorRight
		{
			get
			{
				return this.o.o0__O_0oO..BorderColorRight;
			}
			set
			{
				this.o.o0__O_0oO..BorderColorRight = value;
			}
		}

		/// <summary>
		/// 返回或设置斜线的方向
		/// </summary>
		// Token: 0x17001258 RID: 4696
		// (get) Token: 0x060053C6 RID: 21446 RVA: 0x00256B8C File Offset: 0x00254D8C
		// (set) Token: 0x060053C7 RID: 21447 RVA: 0x00256B99 File Offset: 0x00254D99
		[o_00__("1164")]
		public DiagonalEnum Diagonal
		{
			get
			{
				return (DiagonalEnum)this.o.o0__O_0oO..Diagonal;
			}
			set
			{
				this.o.o0__O_0oO..Diagonal = (XLDiagonalFlags)value;
			}
		}

		/// <summary>
		/// 返回或设置斜线的颜色
		/// </summary>
		// Token: 0x17001259 RID: 4697
		// (get) Token: 0x060053C8 RID: 21448 RVA: 0x00256BA8 File Offset: 0x00254DA8
		// (set) Token: 0x060053C9 RID: 21449 RVA: 0x00256BB5 File Offset: 0x00254DB5
		[o_00__("1164")]
		public Color DiagonalColor
		{
			get
			{
				return this.o.o0__O_0oO..DiagonalColor;
			}
			set
			{
				this.o.o0__O_0oO..DiagonalColor = value;
			}
		}

		/// <summary>
		/// 返回或设置斜线的类型
		/// </summary>
		// Token: 0x1700125A RID: 4698
		// (get) Token: 0x060053CA RID: 21450 RVA: 0x00256BC3 File Offset: 0x00254DC3
		// (set) Token: 0x060053CB RID: 21451 RVA: 0x00256BD0 File Offset: 0x00254DD0
		[o_00__("1164")]
		public LineStyleEnum DiagonalStyle
		{
			get
			{
				return (LineStyleEnum)this.o.o0__O_0oO..DiagonalStyle;
			}
			set
			{
				this.o.o0__O_0oO..DiagonalStyle = (XLLineStyleEnum)value;
			}
		}

		/// <summary>
		/// 单元格字体
		/// </summary>
		// Token: 0x1700125B RID: 4699
		// (get) Token: 0x060053CC RID: 21452 RVA: 0x00256BE0 File Offset: 0x00254DE0
		// (set) Token: 0x060053CD RID: 21453 RVA: 0x00256C1A File Offset: 0x00254E1A
		public Font Font
		{
			get
			{
				Font result;
				if (this.o.o0__O_0oO..Font != null)
				{
					result = this.o.o0__O_0oO..Font;
				}
				else
				{
					result = new Font("宋体", 12f, FontStyle.Regular);
				}
				return result;
			}
			set
			{
				this.o.o0__O_0oO..Font = value;
			}
		}

		/// <summary>
		/// 单元格字体名
		/// </summary>
		// Token: 0x1700125C RID: 4700
		// (get) Token: 0x060053CE RID: 21454 RVA: 0x00256C28 File Offset: 0x00254E28
		// (set) Token: 0x060053CF RID: 21455 RVA: 0x00256C35 File Offset: 0x00254E35
		public string FontName
		{
			get
			{
				return this.Font.Name;
			}
			set
			{
				this.Font = new Font(value, this.Font.Size, this.Font.Style);
			}
		}

		/// <summary>
		/// 单元格字体大小
		/// </summary>
		// Token: 0x1700125D RID: 4701
		// (get) Token: 0x060053D0 RID: 21456 RVA: 0x00256C59 File Offset: 0x00254E59
		// (set) Token: 0x060053D1 RID: 21457 RVA: 0x00256C66 File Offset: 0x00254E66
		public float FontSize
		{
			get
			{
				return this.Font.Size;
			}
			set
			{
				this.Font = new Font(this.Font.Name, value, this.Font.Style);
			}
		}

		/// <summary>
		/// 单元格字体是否加粗
		/// </summary>
		// Token: 0x1700125E RID: 4702
		// (get) Token: 0x060053D2 RID: 21458 RVA: 0x00256C8A File Offset: 0x00254E8A
		// (set) Token: 0x060053D3 RID: 21459 RVA: 0x00256C98 File Offset: 0x00254E98
		public bool FontBold
		{
			get
			{
				return this.Font.Bold;
			}
			set
			{
				if (value)
				{
					this.Font = new Font(this.Font, this.Font.Style | FontStyle.Bold);
					return;
				}
				this.Font = new Font(this.Font, this.Font.Style ^ FontStyle.Bold);
			}
		}

		/// <summary>
		/// 单元格字体是否是斜体
		/// </summary>
		// Token: 0x1700125F RID: 4703
		// (get) Token: 0x060053D4 RID: 21460 RVA: 0x00256CE5 File Offset: 0x00254EE5
		// (set) Token: 0x060053D5 RID: 21461 RVA: 0x00256CF4 File Offset: 0x00254EF4
		public bool FontItalic
		{
			get
			{
				return this.Font.Italic;
			}
			set
			{
				if (value)
				{
					this.Font = new Font(this.Font, this.Font.Style | FontStyle.Italic);
					return;
				}
				this.Font = new Font(this.Font, this.Font.Style ^ FontStyle.Italic);
			}
		}

		/// <summary>
		/// 单元格字体是否有删除线
		/// </summary>
		// Token: 0x17001260 RID: 4704
		// (get) Token: 0x060053D6 RID: 21462 RVA: 0x00256D41 File Offset: 0x00254F41
		// (set) Token: 0x060053D7 RID: 21463 RVA: 0x00256D50 File Offset: 0x00254F50
		public bool FontStrikeout
		{
			get
			{
				return this.Font.Strikeout;
			}
			set
			{
				if (value)
				{
					this.Font = new Font(this.Font, this.Font.Style | FontStyle.Strikeout);
					return;
				}
				this.Font = new Font(this.Font, this.Font.Style ^ FontStyle.Strikeout);
			}
		}

		/// <summary>
		/// 单元格字体是否有下划线
		/// </summary>
		// Token: 0x17001261 RID: 4705
		// (get) Token: 0x060053D8 RID: 21464 RVA: 0x00256D9D File Offset: 0x00254F9D
		// (set) Token: 0x060053D9 RID: 21465 RVA: 0x00256DAC File Offset: 0x00254FAC
		public bool FontUnderline
		{
			get
			{
				return this.Font.Underline;
			}
			set
			{
				if (value)
				{
					this.Font = new Font(this.Font, this.Font.Style | FontStyle.Underline);
					return;
				}
				this.Font = new Font(this.Font, this.Font.Style ^ FontStyle.Underline);
			}
		}

		/// <summary>
		/// 字体颜色
		/// </summary>
		// Token: 0x17001262 RID: 4706
		// (get) Token: 0x060053DA RID: 21466 RVA: 0x00256DF9 File Offset: 0x00254FF9
		// (set) Token: 0x060053DB RID: 21467 RVA: 0x00256E06 File Offset: 0x00255006
		public Color ForeColor
		{
			get
			{
				return this.o.o0__O_0oO..ForeColor;
			}
			set
			{
				this.o.o0__O_0oO..ForeColor = value;
			}
		}

		/// <summary>
		/// 单元格的显示格式字符
		/// </summary>
		// Token: 0x17001263 RID: 4707
		// (get) Token: 0x060053DC RID: 21468 RVA: 0x00256E14 File Offset: 0x00255014
		// (set) Token: 0x060053DD RID: 21469 RVA: 0x00256E26 File Offset: 0x00255026
		public string Format
		{
			get
			{
				return XLStyle.FormatXLToDotNet(this.o.o0__O_0oO..Format);
			}
			set
			{
				this.o.o0__O_0oO..Format = XLStyle.FormatDotNetToXL(value);
			}
		}

		/// <summary>
		/// 是否锁定单元格
		/// </summary>
		// Token: 0x17001264 RID: 4708
		// (get) Token: 0x060053DE RID: 21470 RVA: 0x00256E39 File Offset: 0x00255039
		// (set) Token: 0x060053DF RID: 21471 RVA: 0x00256E46 File Offset: 0x00255046
		public bool Locked
		{
			get
			{
				return this.o.o0__O_0oO..Locked;
			}
			set
			{
				this.o.o0__O_0oO..Locked = true;
			}
		}

		/// <summary>
		/// 单元格内容旋转的角度
		/// </summary>
		// Token: 0x17001265 RID: 4709
		// (get) Token: 0x060053E0 RID: 21472 RVA: 0x00256E54 File Offset: 0x00255054
		// (set) Token: 0x060053E1 RID: 21473 RVA: 0x00256E61 File Offset: 0x00255061
		public int Rotation
		{
			get
			{
				return this.o.o0__O_0oO..Rotation;
			}
			set
			{
				this.o.o0__O_0oO..Rotation = value;
			}
		}

		/// <summary>
		/// 单元格内容是否自动换行
		/// </summary>
		// Token: 0x17001266 RID: 4710
		// (get) Token: 0x060053E2 RID: 21474 RVA: 0x00256E6F File Offset: 0x0025506F
		// (set) Token: 0x060053E3 RID: 21475 RVA: 0x00256E7C File Offset: 0x0025507C
		public bool WordWrap
		{
			get
			{
				return this.o.o0__O_0oO..WordWrap;
			}
			set
			{
				this.o.o0__O_0oO..WordWrap = true;
			}
		}

		// Token: 0x040022AD RID: 8877
		internal readonly XLStyle <<EMPTY_NAME>>;
	}
}
