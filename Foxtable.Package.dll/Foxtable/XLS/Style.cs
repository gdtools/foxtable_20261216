using System;
using System.Drawing;
using C1.C1Excel;

namespace Foxtable.XLS
{
	// Token: 0x020004ED RID: 1261
	public class Style
	{
		// Token: 0x060050C5 RID: 20677 RVA: 0x00219B98 File Offset: 0x00217D98
		internal Style(XLStyle A_0)
		{
			this.o.o0__O_0oO. = A_0;
		}

		// Token: 0x17001248 RID: 4680
		// (get) Token: 0x060050C6 RID: 20678 RVA: 0x00219BA7 File Offset: 0x00217DA7
		// (set) Token: 0x060050C7 RID: 20679 RVA: 0x00219BB4 File Offset: 0x00217DB4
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

		// Token: 0x17001249 RID: 4681
		// (get) Token: 0x060050C8 RID: 20680 RVA: 0x00219BC2 File Offset: 0x00217DC2
		// (set) Token: 0x060050C9 RID: 20681 RVA: 0x00219BCF File Offset: 0x00217DCF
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

		// Token: 0x1700124A RID: 4682
		// (get) Token: 0x060050CA RID: 20682 RVA: 0x00219BDD File Offset: 0x00217DDD
		// (set) Token: 0x060050CB RID: 20683 RVA: 0x00219BEA File Offset: 0x00217DEA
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

		// Token: 0x1700124B RID: 4683
		// (get) Token: 0x060050CC RID: 20684 RVA: 0x00219BF8 File Offset: 0x00217DF8
		// (set) Token: 0x060050CD RID: 20685 RVA: 0x00219C05 File Offset: 0x00217E05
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

		// Token: 0x1700124C RID: 4684
		// (get) Token: 0x060050CE RID: 20686 RVA: 0x00219C14 File Offset: 0x00217E14
		// (set) Token: 0x060050CF RID: 20687 RVA: 0x00219C21 File Offset: 0x00217E21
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

		// Token: 0x1700124D RID: 4685
		// (get) Token: 0x060050D0 RID: 20688 RVA: 0x00219C2F File Offset: 0x00217E2F
		// (set) Token: 0x060050D1 RID: 20689 RVA: 0x00219C3C File Offset: 0x00217E3C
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

		// Token: 0x1700124E RID: 4686
		// (get) Token: 0x060050D2 RID: 20690 RVA: 0x00219C4B File Offset: 0x00217E4B
		// (set) Token: 0x060050D3 RID: 20691 RVA: 0x00219C58 File Offset: 0x00217E58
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

		// Token: 0x1700124F RID: 4687
		// (get) Token: 0x060050D4 RID: 20692 RVA: 0x00219C66 File Offset: 0x00217E66
		// (set) Token: 0x060050D5 RID: 20693 RVA: 0x00219C73 File Offset: 0x00217E73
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

		// Token: 0x17001250 RID: 4688
		// (get) Token: 0x060050D6 RID: 20694 RVA: 0x00219C82 File Offset: 0x00217E82
		// (set) Token: 0x060050D7 RID: 20695 RVA: 0x00219C8F File Offset: 0x00217E8F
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

		// Token: 0x17001251 RID: 4689
		// (get) Token: 0x060050D8 RID: 20696 RVA: 0x00219C9D File Offset: 0x00217E9D
		// (set) Token: 0x060050D9 RID: 20697 RVA: 0x00219CAA File Offset: 0x00217EAA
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

		// Token: 0x17001252 RID: 4690
		// (get) Token: 0x060050DA RID: 20698 RVA: 0x00219CB9 File Offset: 0x00217EB9
		// (set) Token: 0x060050DB RID: 20699 RVA: 0x00219CC6 File Offset: 0x00217EC6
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

		// Token: 0x17001253 RID: 4691
		// (get) Token: 0x060050DC RID: 20700 RVA: 0x00219CD4 File Offset: 0x00217ED4
		// (set) Token: 0x060050DD RID: 20701 RVA: 0x00219CE1 File Offset: 0x00217EE1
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

		// Token: 0x17001254 RID: 4692
		// (get) Token: 0x060050DE RID: 20702 RVA: 0x00219CF0 File Offset: 0x00217EF0
		// (set) Token: 0x060050DF RID: 20703 RVA: 0x00219CFD File Offset: 0x00217EFD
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

		// Token: 0x17001255 RID: 4693
		// (get) Token: 0x060050E0 RID: 20704 RVA: 0x00219D0B File Offset: 0x00217F0B
		// (set) Token: 0x060050E1 RID: 20705 RVA: 0x00219D18 File Offset: 0x00217F18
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

		// Token: 0x17001256 RID: 4694
		// (get) Token: 0x060050E2 RID: 20706 RVA: 0x00219D28 File Offset: 0x00217F28
		// (set) Token: 0x060050E3 RID: 20707 RVA: 0x00219D62 File Offset: 0x00217F62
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

		// Token: 0x17001257 RID: 4695
		// (get) Token: 0x060050E4 RID: 20708 RVA: 0x00219D70 File Offset: 0x00217F70
		// (set) Token: 0x060050E5 RID: 20709 RVA: 0x00219D7D File Offset: 0x00217F7D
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

		// Token: 0x17001258 RID: 4696
		// (get) Token: 0x060050E6 RID: 20710 RVA: 0x00219DA1 File Offset: 0x00217FA1
		// (set) Token: 0x060050E7 RID: 20711 RVA: 0x00219DAE File Offset: 0x00217FAE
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

		// Token: 0x17001259 RID: 4697
		// (get) Token: 0x060050E8 RID: 20712 RVA: 0x00219DD2 File Offset: 0x00217FD2
		// (set) Token: 0x060050E9 RID: 20713 RVA: 0x00219DE0 File Offset: 0x00217FE0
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

		// Token: 0x1700125A RID: 4698
		// (get) Token: 0x060050EA RID: 20714 RVA: 0x00219E2D File Offset: 0x0021802D
		// (set) Token: 0x060050EB RID: 20715 RVA: 0x00219E3C File Offset: 0x0021803C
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

		// Token: 0x1700125B RID: 4699
		// (get) Token: 0x060050EC RID: 20716 RVA: 0x00219E89 File Offset: 0x00218089
		// (set) Token: 0x060050ED RID: 20717 RVA: 0x00219E98 File Offset: 0x00218098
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

		// Token: 0x1700125C RID: 4700
		// (get) Token: 0x060050EE RID: 20718 RVA: 0x00219EE5 File Offset: 0x002180E5
		// (set) Token: 0x060050EF RID: 20719 RVA: 0x00219EF4 File Offset: 0x002180F4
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

		// Token: 0x1700125D RID: 4701
		// (get) Token: 0x060050F0 RID: 20720 RVA: 0x00219F41 File Offset: 0x00218141
		// (set) Token: 0x060050F1 RID: 20721 RVA: 0x00219F4E File Offset: 0x0021814E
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

		// Token: 0x1700125E RID: 4702
		// (get) Token: 0x060050F2 RID: 20722 RVA: 0x00219F5C File Offset: 0x0021815C
		// (set) Token: 0x060050F3 RID: 20723 RVA: 0x00219F6E File Offset: 0x0021816E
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

		// Token: 0x1700125F RID: 4703
		// (get) Token: 0x060050F4 RID: 20724 RVA: 0x00219F81 File Offset: 0x00218181
		// (set) Token: 0x060050F5 RID: 20725 RVA: 0x00219F8E File Offset: 0x0021818E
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

		// Token: 0x17001260 RID: 4704
		// (get) Token: 0x060050F6 RID: 20726 RVA: 0x00219F9C File Offset: 0x0021819C
		// (set) Token: 0x060050F7 RID: 20727 RVA: 0x00219FA9 File Offset: 0x002181A9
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

		// Token: 0x17001261 RID: 4705
		// (get) Token: 0x060050F8 RID: 20728 RVA: 0x00219FB7 File Offset: 0x002181B7
		// (set) Token: 0x060050F9 RID: 20729 RVA: 0x00219FC4 File Offset: 0x002181C4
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

		// Token: 0x040021BB RID: 8635
		internal readonly XLStyle <<EMPTY_NAME>>;
	}
}
