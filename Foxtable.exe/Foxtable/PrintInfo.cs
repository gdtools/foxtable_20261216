using System;
using System.Collections;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Printing;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x02000469 RID: 1129
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class PrintInfo
	{
		// Token: 0x06004CCE RID: 19662 RVA: 0x0022CAF8 File Offset: 0x0022ACF8
		public PrintInfo(Table A_0)
		{
			this.O.o___oo_. = "[TableCaption]";
			this.o.___0_. = "||第[PageNo]页，共[PageCount]页";
			this.Oo._o000o0_0. = false;
			this.o0OO.__O0. = false;
			this.o0O._. = new Font("宋体", 9f);
			this.O__OO.__O. = new Font("宋体", 9f);
			this.o_o.0o0_. = new Font("宋体", 16f, FontStyle.Bold);
			this.oo_.OO_0O_. = new Font("宋体", 12f);
			this.OOoOoO.O. = 3;
			this.O.o___oo_. = 3;
			this.Oo_0o.O_. = 3;
			this.oo_.OO_0O_. = 3;
			this.Oooo0O00.00O. = true;
			this.o.___0_. = 1;
			this.O0o000o__._00. = true;
			this.oo.0_Oo. = true;
			this.O.oOo_OOO. = true;
			this.Oo.0000oO000_. = true;
			this.O.oO0ooo. = false;
			this.o.0__0o_o0O. = true;
			this.O0O___OOOo_.00. = true;
			this.OoOo0oooo_O_._. = true;
			this.o0_OooooO_.0_. = false;
			this.o0O0_o.o0o_. = true;
			this.O_.OO__. = true;
			this.o.00O00Ooo. = true;
			this.oO0O_o0O.0_o. = true;
			this.o_0OO0o.O_. = true;
			this.o0O0_o_.0_0oO. = true;
			this.oOoo.0. = true;
			this.O0_0oo000O.oOo. = new Font("宋体", 9f);
			this.OOoOoO.O. = A_0;
		}

		// Token: 0x1700105F RID: 4191
		// (get) Token: 0x06004CCF RID: 19663 RVA: 0x0022CC3A File Offset: 0x0022AE3A
		internal Table Table
		{
			get
			{
				return this.OOoOoO.O.;
			}
		}

		// Token: 0x17001060 RID: 4192
		// (get) Token: 0x06004CD0 RID: 19664 RVA: 0x0022CC44 File Offset: 0x0022AE44
		// (set) Token: 0x06004CD1 RID: 19665 RVA: 0x0022CC70 File Offset: 0x0022AE70
		public string PrinterName
		{
			get
			{
				string result;
				if (this.PrinterSettings.IsDefaultPrinter)
				{
					result = null;
				}
				else
				{
					result = this.PrinterSettings.PrinterName;
				}
				return result;
			}
			set
			{
				try
				{
					try
					{
						IEnumerator enumerator = PrinterSettings.InstalledPrinters.GetEnumerator();
						while (enumerator.MoveNext())
						{
							if (Operators.CompareString(Conversions.ToString(enumerator.Current), value, true) == 0)
							{
								this.PrinterSettings.PrinterName = value;
							}
						}
					}
					finally
					{
						IEnumerator enumerator;
						if (enumerator is IDisposable)
						{
							(enumerator as IDisposable).Dispose();
						}
					}
				}
				catch (Exception ex)
				{
				}
			}
		}

		// Token: 0x17001061 RID: 4193
		// (get) Token: 0x06004CD2 RID: 19666 RVA: 0x0022CCF4 File Offset: 0x0022AEF4
		internal PrinterSettings PrinterSettings
		{
			get
			{
				return this.OOoOoO.O..foxGrid.PrintParameters.PrintDocument.PrinterSettings;
			}
		}

		// Token: 0x17001062 RID: 4194
		// (get) Token: 0x06004CD3 RID: 19667 RVA: 0x0022CD10 File Offset: 0x0022AF10
		internal PageSettings PageSettings
		{
			get
			{
				return this.OOoOoO.O..foxGrid.PrintParameters.PrintDocument.DefaultPageSettings;
			}
		}

		// Token: 0x17001063 RID: 4195
		// (get) Token: 0x06004CD4 RID: 19668 RVA: 0x0022CD2C File Offset: 0x0022AF2C
		// (set) Token: 0x06004CD5 RID: 19669 RVA: 0x0022CD7C File Offset: 0x0022AF7C
		internal PaperSize PaperSize
		{
			get
			{
				PaperSize result;
				try
				{
					if (PrinterSettings.InstalledPrinters.Count == 0)
					{
						result = new PaperSize();
					}
					else
					{
						result = this.PageSettings.PaperSize;
					}
				}
				catch (Exception ex)
				{
					result = null;
				}
				return result;
			}
			set
			{
				this.PageSettings.PaperSize = value;
			}
		}

		// Token: 0x17001064 RID: 4196
		// (get) Token: 0x06004CD6 RID: 19670 RVA: 0x0022CD8C File Offset: 0x0022AF8C
		// (set) Token: 0x06004CD7 RID: 19671 RVA: 0x0022CDC4 File Offset: 0x0022AFC4
		public string PaperSource
		{
			get
			{
				string result;
				if (this.PageSettings.PaperSource.Kind == PaperSourceKind.FormSource)
				{
					result = null;
				}
				else
				{
					result = this.PageSettings.PaperSource.SourceName;
				}
				return result;
			}
			set
			{
				try
				{
					try
					{
						foreach (object obj in this.PrinterSettings.PaperSources)
						{
							PaperSource paperSource = (PaperSource)obj;
							if (Operators.CompareString(paperSource.SourceName, value, true) == 0)
							{
								this.PageSettings.PaperSource = paperSource;
							}
						}
					}
					finally
					{
						IEnumerator enumerator;
						if (enumerator is IDisposable)
						{
							(enumerator as IDisposable).Dispose();
						}
					}
				}
				catch (Exception ex)
				{
				}
			}
		}

		// Token: 0x17001065 RID: 4197
		// (get) Token: 0x06004CD8 RID: 19672 RVA: 0x0022CE58 File Offset: 0x0022B058
		// (set) Token: 0x06004CD9 RID: 19673 RVA: 0x0022CEA8 File Offset: 0x0022B0A8
		[DefaultValue(9)]
		public int PaperRawKind
		{
			get
			{
				int result;
				try
				{
					if (PrinterSettings.InstalledPrinters.Count == 0)
					{
						result = 9;
					}
					else
					{
						result = this.PaperSize.RawKind;
					}
				}
				catch (Exception ex)
				{
					result = 0;
				}
				return result;
			}
			set
			{
				try
				{
					if (PrinterSettings.InstalledPrinters.Count != 0)
					{
						this.PaperSize.RawKind = value;
					}
				}
				catch (Exception ex)
				{
				}
			}
		}

		// Token: 0x17001066 RID: 4198
		// (get) Token: 0x06004CDA RID: 19674 RVA: 0x0022CEF0 File Offset: 0x0022B0F0
		// (set) Token: 0x06004CDB RID: 19675 RVA: 0x0022CEF8 File Offset: 0x0022B0F8
		[ooOO_0o__oO(true)]
		public int PaperKind
		{
			get
			{
				return this.PaperRawKind;
			}
			set
			{
				this.PaperRawKind = value;
			}
		}

		// Token: 0x17001067 RID: 4199
		// (get) Token: 0x06004CDC RID: 19676 RVA: 0x0022CF04 File Offset: 0x0022B104
		// (set) Token: 0x06004CDD RID: 19677 RVA: 0x0022CF37 File Offset: 0x0022B137
		public double PaperWidth
		{
			get
			{
				double result;
				if (this.PaperSize != null)
				{
					result = Math.Round((double)this.PaperSize.Width * 0.254, 1);
				}
				return result;
			}
			set
			{
				if (this.PaperSize != null && this.PaperRawKind == 0)
				{
					this.PaperSize.Width = Convert.ToInt32(value / 0.254);
				}
			}
		}

		// Token: 0x17001068 RID: 4200
		// (get) Token: 0x06004CDE RID: 19678 RVA: 0x0022CF64 File Offset: 0x0022B164
		// (set) Token: 0x06004CDF RID: 19679 RVA: 0x0022CF97 File Offset: 0x0022B197
		public double PaperHeight
		{
			get
			{
				double result;
				if (this.PaperSize != null)
				{
					result = Math.Round((double)this.PaperSize.Height * 0.254, 1);
				}
				return result;
			}
			set
			{
				if (this.PaperSize != null && this.PaperRawKind == 0)
				{
					this.PaperSize.Height = Convert.ToInt32(value / 0.254);
				}
			}
		}

		// Token: 0x17001069 RID: 4201
		// (get) Token: 0x06004CE0 RID: 19680 RVA: 0x0022CFC4 File Offset: 0x0022B1C4
		// (set) Token: 0x06004CE1 RID: 19681 RVA: 0x0022CFE7 File Offset: 0x0022B1E7
		[DefaultValue(25.4)]
		public double LeftMargin
		{
			get
			{
				return Math.Round((double)this.PageSettings.Margins.Left * 0.254, 1);
			}
			set
			{
				this.PageSettings.Margins.Left = Convert.ToInt32(value / 0.254);
			}
		}

		// Token: 0x1700106A RID: 4202
		// (get) Token: 0x06004CE2 RID: 19682 RVA: 0x0022D009 File Offset: 0x0022B209
		// (set) Token: 0x06004CE3 RID: 19683 RVA: 0x0022D02C File Offset: 0x0022B22C
		[DefaultValue(25.4)]
		public double TopMargin
		{
			get
			{
				return Math.Round((double)this.PageSettings.Margins.Top * 0.254, 1);
			}
			set
			{
				this.PageSettings.Margins.Top = Convert.ToInt32(value / 0.254);
			}
		}

		// Token: 0x1700106B RID: 4203
		// (get) Token: 0x06004CE4 RID: 19684 RVA: 0x0022D04E File Offset: 0x0022B24E
		// (set) Token: 0x06004CE5 RID: 19685 RVA: 0x0022D071 File Offset: 0x0022B271
		[DefaultValue(25.4)]
		public double RightMargin
		{
			get
			{
				return Math.Round((double)this.PageSettings.Margins.Right * 0.254, 1);
			}
			set
			{
				this.PageSettings.Margins.Right = Convert.ToInt32(value / 0.254);
			}
		}

		// Token: 0x1700106C RID: 4204
		// (get) Token: 0x06004CE6 RID: 19686 RVA: 0x0022D093 File Offset: 0x0022B293
		// (set) Token: 0x06004CE7 RID: 19687 RVA: 0x0022D0B6 File Offset: 0x0022B2B6
		[DefaultValue(25.4)]
		public double BottomMargin
		{
			get
			{
				return Math.Round((double)this.PageSettings.Margins.Bottom * 0.254, 1);
			}
			set
			{
				this.PageSettings.Margins.Bottom = Convert.ToInt32(value / 0.254);
			}
		}

		// Token: 0x1700106D RID: 4205
		// (get) Token: 0x06004CE8 RID: 19688 RVA: 0x0022D0D8 File Offset: 0x0022B2D8
		// (set) Token: 0x06004CE9 RID: 19689 RVA: 0x0022D0E5 File Offset: 0x0022B2E5
		[DefaultValue(false)]
		public bool LandScape
		{
			get
			{
				return this.PageSettings.Landscape;
			}
			set
			{
				this.PageSettings.Landscape = value;
			}
		}

		// Token: 0x1700106E RID: 4206
		// (get) Token: 0x06004CEA RID: 19690 RVA: 0x0022D0F3 File Offset: 0x0022B2F3
		// (set) Token: 0x06004CEB RID: 19691 RVA: 0x0022D0FB File Offset: 0x0022B2FB
		[DefaultValue("[TableCaption]")]
		public string Title
		{
			get
			{
				return this.O.o___oo_.;
			}
			set
			{
				this.O.o___oo_. = value;
			}
		}

		// Token: 0x1700106F RID: 4207
		// (get) Token: 0x06004CEC RID: 19692 RVA: 0x0022D104 File Offset: 0x0022B304
		// (set) Token: 0x06004CED RID: 19693 RVA: 0x0022D10C File Offset: 0x0022B30C
		[DefaultValue("")]
		public string SubTitle
		{
			get
			{
				return this.Oo_0o.O_.;
			}
			set
			{
				this.Oo_0o.O_. = value;
			}
		}

		// Token: 0x17001070 RID: 4208
		// (get) Token: 0x06004CEE RID: 19694 RVA: 0x0022D115 File Offset: 0x0022B315
		// (set) Token: 0x06004CEF RID: 19695 RVA: 0x0022D11D File Offset: 0x0022B31D
		[DefaultValue("")]
		public string PageHeader
		{
			get
			{
				return this.O00Ooo0.O_0o_0.;
			}
			set
			{
				this.O00Ooo0.O_0o_0. = value;
			}
		}

		// Token: 0x17001071 RID: 4209
		// (get) Token: 0x06004CF0 RID: 19696 RVA: 0x0022D128 File Offset: 0x0022B328
		// (set) Token: 0x06004CF1 RID: 19697 RVA: 0x0022D14C File Offset: 0x0022B34C
		[DefaultValue("||第[PageNo]页，共[PageCount]页")]
		public string PageFooter
		{
			get
			{
				string result;
				if (O00O0_oo_.O.0_oO_0O0_.())
				{
					result = "||www.foxtable.com";
				}
				else
				{
					result = this.o.___0_.;
				}
				return result;
			}
			set
			{
				this.o.___0_. = value;
			}
		}

		// Token: 0x17001072 RID: 4210
		// (get) Token: 0x06004CF2 RID: 19698 RVA: 0x0022D155 File Offset: 0x0022B355
		// (set) Token: 0x06004CF3 RID: 19699 RVA: 0x0022D15D File Offset: 0x0022B35D
		[DefaultValue(false)]
		public bool PageHeaderLine
		{
			get
			{
				return this.Oo._o000o0_0.;
			}
			set
			{
				this.Oo._o000o0_0. = value;
			}
		}

		// Token: 0x17001073 RID: 4211
		// (get) Token: 0x06004CF4 RID: 19700 RVA: 0x0022D166 File Offset: 0x0022B366
		// (set) Token: 0x06004CF5 RID: 19701 RVA: 0x0022D16E File Offset: 0x0022B36E
		[DefaultValue(false)]
		public bool PageFooterLine
		{
			get
			{
				return this.o0OO.__O0.;
			}
			set
			{
				this.o0OO.__O0. = value;
			}
		}

		// Token: 0x17001074 RID: 4212
		// (get) Token: 0x06004CF6 RID: 19702 RVA: 0x0022D177 File Offset: 0x0022B377
		// (set) Token: 0x06004CF7 RID: 19703 RVA: 0x0022D17F File Offset: 0x0022B37F
		[DefaultValue(3)]
		public int SpaceAfterPagerHeader
		{
			get
			{
				return this.OOoOoO.O.;
			}
			set
			{
				this.OOoOoO.O. = value;
			}
		}

		// Token: 0x17001075 RID: 4213
		// (get) Token: 0x06004CF8 RID: 19704 RVA: 0x0022D188 File Offset: 0x0022B388
		// (set) Token: 0x06004CF9 RID: 19705 RVA: 0x0022D190 File Offset: 0x0022B390
		[DefaultValue(3)]
		public int SpaceBeforePagerFooter
		{
			get
			{
				return this.O.o___oo_.;
			}
			set
			{
				this.O.o___oo_. = value;
			}
		}

		// Token: 0x17001076 RID: 4214
		// (get) Token: 0x06004CFA RID: 19706 RVA: 0x0022D199 File Offset: 0x0022B399
		// (set) Token: 0x06004CFB RID: 19707 RVA: 0x0022D1A1 File Offset: 0x0022B3A1
		[DefaultValue(3)]
		public int SpaceAfterTitle
		{
			get
			{
				return this.Oo_0o.O_.;
			}
			set
			{
				this.Oo_0o.O_. = value;
			}
		}

		// Token: 0x17001077 RID: 4215
		// (get) Token: 0x06004CFC RID: 19708 RVA: 0x0022D1AA File Offset: 0x0022B3AA
		// (set) Token: 0x06004CFD RID: 19709 RVA: 0x0022D1B2 File Offset: 0x0022B3B2
		[DefaultValue(3)]
		public int SpaceAfterSubtitle
		{
			get
			{
				return this.oo_.OO_0O_.;
			}
			set
			{
				this.oo_.OO_0O_. = value;
			}
		}

		// Token: 0x17001078 RID: 4216
		// (get) Token: 0x06004CFE RID: 19710 RVA: 0x0022D1BB File Offset: 0x0022B3BB
		// (set) Token: 0x06004CFF RID: 19711 RVA: 0x0022D1C3 File Offset: 0x0022B3C3
		[DefaultValue("宋体,9")]
		public Font PageHeaderFont
		{
			get
			{
				return this.o0O._.;
			}
			set
			{
				this.o0O._. = value;
			}
		}

		// Token: 0x17001079 RID: 4217
		// (get) Token: 0x06004D00 RID: 19712 RVA: 0x0022D1CC File Offset: 0x0022B3CC
		// (set) Token: 0x06004D01 RID: 19713 RVA: 0x0022D1D4 File Offset: 0x0022B3D4
		[DefaultValue("宋体,9")]
		public Font PageFooterFont
		{
			get
			{
				return this.O__OO.__O.;
			}
			set
			{
				this.O__OO.__O. = value;
			}
		}

		// Token: 0x1700107A RID: 4218
		// (get) Token: 0x06004D02 RID: 19714 RVA: 0x0022D1DD File Offset: 0x0022B3DD
		// (set) Token: 0x06004D03 RID: 19715 RVA: 0x0022D1E5 File Offset: 0x0022B3E5
		[DefaultValue("宋体,16,Bold")]
		public Font TitleFont
		{
			get
			{
				return this.o_o.0o0_.;
			}
			set
			{
				this.o_o.0o0_. = value;
			}
		}

		// Token: 0x1700107B RID: 4219
		// (get) Token: 0x06004D04 RID: 19716 RVA: 0x0022D1EE File Offset: 0x0022B3EE
		// (set) Token: 0x06004D05 RID: 19717 RVA: 0x0022D1F6 File Offset: 0x0022B3F6
		[DefaultValue("宋体,12")]
		public Font SubtitleFont
		{
			get
			{
				return this.oo_.OO_0O_.;
			}
			set
			{
				this.oo_.OO_0O_. = value;
			}
		}

		// Token: 0x1700107C RID: 4220
		// (get) Token: 0x06004D06 RID: 19718 RVA: 0x0022D1FF File Offset: 0x0022B3FF
		// (set) Token: 0x06004D07 RID: 19719 RVA: 0x0022D207 File Offset: 0x0022B407
		[DefaultValue(1)]
		public int PageColumns
		{
			get
			{
				return this.o.___0_.;
			}
			set
			{
				this.o.___0_. = value;
			}
		}

		// Token: 0x1700107D RID: 4221
		// (get) Token: 0x06004D08 RID: 19720 RVA: 0x0022D210 File Offset: 0x0022B410
		// (set) Token: 0x06004D09 RID: 19721 RVA: 0x0022D218 File Offset: 0x0022B418
		[DefaultValue("")]
		public string WaterMark
		{
			get
			{
				return this.o.oo_O0_00o0.;
			}
			set
			{
				this.o.oo_O0_00o0. = value;
			}
		}

		// Token: 0x1700107E RID: 4222
		// (get) Token: 0x06004D0A RID: 19722 RVA: 0x0022D221 File Offset: 0x0022B421
		// (set) Token: 0x06004D0B RID: 19723 RVA: 0x0022D229 File Offset: 0x0022B429
		[DefaultValue(true)]
		public bool RepeatFixedRows
		{
			get
			{
				return this.oo.0_Oo.;
			}
			set
			{
				this.oo.0_Oo. = value;
			}
		}

		// Token: 0x1700107F RID: 4223
		// (get) Token: 0x06004D0C RID: 19724 RVA: 0x0022D232 File Offset: 0x0022B432
		// (set) Token: 0x06004D0D RID: 19725 RVA: 0x0022D23A File Offset: 0x0022B43A
		[DefaultValue(true)]
		public bool RepeatFixedCols
		{
			get
			{
				return this.O.oOo_OOO.;
			}
			set
			{
				this.O.oOo_OOO. = value;
			}
		}

		// Token: 0x17001080 RID: 4224
		// (get) Token: 0x06004D0E RID: 19726 RVA: 0x0022D243 File Offset: 0x0022B443
		// (set) Token: 0x06004D0F RID: 19727 RVA: 0x0022D24B File Offset: 0x0022B44B
		[DefaultValue(true)]
		public bool PrintFixedCols
		{
			get
			{
				return this.O0o000o__._00.;
			}
			set
			{
				this.O0o000o__._00. = value;
			}
		}

		// Token: 0x17001081 RID: 4225
		// (get) Token: 0x06004D10 RID: 19728 RVA: 0x0022D254 File Offset: 0x0022B454
		// (set) Token: 0x06004D11 RID: 19729 RVA: 0x0022D25C File Offset: 0x0022B45C
		[DefaultValue(true)]
		public bool ExcuteDrawCell
		{
			get
			{
				return this.Oo.0000oO000_.;
			}
			set
			{
				this.Oo.0000oO000_. = value;
			}
		}

		// Token: 0x17001082 RID: 4226
		// (get) Token: 0x06004D12 RID: 19730 RVA: 0x0022D265 File Offset: 0x0022B465
		// (set) Token: 0x06004D13 RID: 19731 RVA: 0x0022D26D File Offset: 0x0022B46D
		[DefaultValue(false)]
		public bool FitIntoPage
		{
			get
			{
				return this.O.oO0ooo.;
			}
			set
			{
				this.O.oO0ooo. = value;
			}
		}

		// Token: 0x17001083 RID: 4227
		// (get) Token: 0x06004D14 RID: 19732 RVA: 0x0022D276 File Offset: 0x0022B476
		// (set) Token: 0x06004D15 RID: 19733 RVA: 0x0022D27E File Offset: 0x0022B47E
		[DefaultValue(true)]
		public bool WrapMemo
		{
			get
			{
				return this.o.0__0o_o0O.;
			}
			set
			{
				this.o.0__0o_o0O. = value;
			}
		}

		// Token: 0x17001084 RID: 4228
		// (get) Token: 0x06004D16 RID: 19734 RVA: 0x0022D287 File Offset: 0x0022B487
		// (set) Token: 0x06004D17 RID: 19735 RVA: 0x0022D28F File Offset: 0x0022B48F
		[DefaultValue(true)]
		public bool ExtendMemoRow
		{
			get
			{
				return this.O0O___OOOo_.00.;
			}
			set
			{
				this.O0O___OOOo_.00. = value;
			}
		}

		// Token: 0x17001085 RID: 4229
		// (get) Token: 0x06004D18 RID: 19736 RVA: 0x0022D298 File Offset: 0x0022B498
		// (set) Token: 0x06004D19 RID: 19737 RVA: 0x0022D2A0 File Offset: 0x0022B4A0
		[DefaultValue(true)]
		public bool OnlyPrintTitleOnFirstPage
		{
			get
			{
				return this.Oooo0O00.00O.;
			}
			set
			{
				this.Oooo0O00.00O. = value;
			}
		}

		// Token: 0x17001086 RID: 4230
		// (get) Token: 0x06004D1A RID: 19738 RVA: 0x0022D2A9 File Offset: 0x0022B4A9
		// (set) Token: 0x06004D1B RID: 19739 RVA: 0x0022D2B1 File Offset: 0x0022B4B1
		[DefaultValue(true)]
		public bool AdjustFontSize
		{
			get
			{
				return this.OoOo0oooo_O_._.;
			}
			set
			{
				this.OoOo0oooo_O_._. = value;
			}
		}

		// Token: 0x17001087 RID: 4231
		// (get) Token: 0x06004D1C RID: 19740 RVA: 0x0022D2BA File Offset: 0x0022B4BA
		// (set) Token: 0x06004D1D RID: 19741 RVA: 0x0022D2C2 File Offset: 0x0022B4C2
		[DefaultValue(false)]
		public bool OnlySelectedRows
		{
			get
			{
				return this.oo0OOOO0o_._O_.;
			}
			set
			{
				this.oo0OOOO0o_._O_. = value;
			}
		}

		// Token: 0x17001088 RID: 4232
		// (get) Token: 0x06004D1E RID: 19742 RVA: 0x0022D2CB File Offset: 0x0022B4CB
		// (set) Token: 0x06004D1F RID: 19743 RVA: 0x0022D2D3 File Offset: 0x0022B4D3
		[DefaultValue(false)]
		public bool Renumber
		{
			get
			{
				return this.o0O0.oOOOoo_.;
			}
			set
			{
				this.o0O0.oOOOoo_. = value;
			}
		}

		// Token: 0x17001089 RID: 4233
		// (get) Token: 0x06004D20 RID: 19744 RVA: 0x0022D2DC File Offset: 0x0022B4DC
		// (set) Token: 0x06004D21 RID: 19745 RVA: 0x0022D2E4 File Offset: 0x0022B4E4
		[DefaultValue(true)]
		public bool EnableStyle
		{
			get
			{
				return this.o0O0_o.o0o_.;
			}
			set
			{
				this.o0O0_o.o0o_. = value;
			}
		}

		// Token: 0x1700108A RID: 4234
		// (get) Token: 0x06004D22 RID: 19746 RVA: 0x0022D2ED File Offset: 0x0022B4ED
		// (set) Token: 0x06004D23 RID: 19747 RVA: 0x0022D2F5 File Offset: 0x0022B4F5
		[DefaultValue(true)]
		public bool PrintTitle
		{
			get
			{
				return this.O_.OO__.;
			}
			set
			{
				this.O_.OO__. = value;
			}
		}

		// Token: 0x1700108B RID: 4235
		// (get) Token: 0x06004D24 RID: 19748 RVA: 0x0022D2FE File Offset: 0x0022B4FE
		// (set) Token: 0x06004D25 RID: 19749 RVA: 0x0022D306 File Offset: 0x0022B506
		[DefaultValue(true)]
		public bool PrintHeader
		{
			get
			{
				return this.o.00O00Ooo.;
			}
			set
			{
				this.o.00O00Ooo. = value;
			}
		}

		// Token: 0x1700108C RID: 4236
		// (get) Token: 0x06004D26 RID: 19750 RVA: 0x0022D30F File Offset: 0x0022B50F
		// (set) Token: 0x06004D27 RID: 19751 RVA: 0x0022D317 File Offset: 0x0022B517
		[DefaultValue(true)]
		public bool PrintFooter
		{
			get
			{
				return this.oO0O_o0O.0_o.;
			}
			set
			{
				this.oO0O_o0O.0_o. = value;
			}
		}

		// Token: 0x1700108D RID: 4237
		// (get) Token: 0x06004D28 RID: 19752 RVA: 0x0022D320 File Offset: 0x0022B520
		// (set) Token: 0x06004D29 RID: 19753 RVA: 0x0022D328 File Offset: 0x0022B528
		[DefaultValue(false)]
		public bool ExtendLastCol
		{
			get
			{
				return this.o0_OooooO_.0_.;
			}
			set
			{
				this.o0_OooooO_.0_. = value;
			}
		}

		// Token: 0x1700108E RID: 4238
		// (get) Token: 0x06004D2A RID: 19754 RVA: 0x0022D331 File Offset: 0x0022B531
		// (set) Token: 0x06004D2B RID: 19755 RVA: 0x0022D339 File Offset: 0x0022B539
		[DefaultValue(false)]
		public bool DirectFitIntoPage
		{
			get
			{
				return this.O____000oOO._.;
			}
			set
			{
				this.O____000oOO._. = value;
			}
		}

		// Token: 0x1700108F RID: 4239
		// (get) Token: 0x06004D2C RID: 19756 RVA: 0x0022D342 File Offset: 0x0022B542
		// (set) Token: 0x06004D2D RID: 19757 RVA: 0x0022D34A File Offset: 0x0022B54A
		[DefaultValue(false)]
		public bool DirectFitIntoOnePage
		{
			get
			{
				return this.O_o_oo0ooooo.o.;
			}
			set
			{
				this.O_o_oo0ooooo.o. = value;
			}
		}

		// Token: 0x17001090 RID: 4240
		// (get) Token: 0x06004D2E RID: 19758 RVA: 0x0022D353 File Offset: 0x0022B553
		// (set) Token: 0x06004D2F RID: 19759 RVA: 0x0022D35B File Offset: 0x0022B55B
		[DefaultValue(false)]
		public bool DirectExtendLastCol
		{
			get
			{
				return this.oooO._O0O0_0O.;
			}
			set
			{
				this.oooO._O0O0_0O. = value;
			}
		}

		// Token: 0x17001091 RID: 4241
		// (get) Token: 0x06004D30 RID: 19760 RVA: 0x0022D364 File Offset: 0x0022B564
		// (set) Token: 0x06004D31 RID: 19761 RVA: 0x0022D36C File Offset: 0x0022B56C
		[DefaultValue("")]
		public string DirectPageHeader
		{
			get
			{
				return this.O.o00_.;
			}
			set
			{
				this.O.o00_. = value;
			}
		}

		// Token: 0x17001092 RID: 4242
		// (get) Token: 0x06004D32 RID: 19762 RVA: 0x0022D375 File Offset: 0x0022B575
		// (set) Token: 0x06004D33 RID: 19763 RVA: 0x0022D37D File Offset: 0x0022B57D
		[DefaultValue("")]
		public string DirectPageFooter
		{
			get
			{
				return this.oo_O0oo._O_o_.;
			}
			set
			{
				this.oo_O0oo._O_o_. = value;
			}
		}

		// Token: 0x17001093 RID: 4243
		// (get) Token: 0x06004D34 RID: 19764 RVA: 0x0022D386 File Offset: 0x0022B586
		// (set) Token: 0x06004D35 RID: 19765 RVA: 0x0022D38E File Offset: 0x0022B58E
		[DefaultValue(true)]
		public bool DirectHighLight
		{
			get
			{
				return this.oOoo.0.;
			}
			set
			{
				this.oOoo.0. = value;
			}
		}

		// Token: 0x17001094 RID: 4244
		// (get) Token: 0x06004D36 RID: 19766 RVA: 0x0022D397 File Offset: 0x0022B597
		// (set) Token: 0x06004D37 RID: 19767 RVA: 0x0022D39F File Offset: 0x0022B59F
		[DefaultValue("宋体,9")]
		public Font DirectPageHeaderFont
		{
			get
			{
				return this.O0_0oo000O.oOo.;
			}
			set
			{
				this.O0_0oo000O.oOo. = value;
			}
		}

		// Token: 0x17001095 RID: 4245
		// (get) Token: 0x06004D38 RID: 19768 RVA: 0x0022D3A8 File Offset: 0x0022B5A8
		// (set) Token: 0x06004D39 RID: 19769 RVA: 0x0022D3B0 File Offset: 0x0022B5B0
		[DefaultValue(true)]
		public bool DirectPrintHeader
		{
			get
			{
				return this.o_0OO0o.O_.;
			}
			set
			{
				this.o_0OO0o.O_. = value;
			}
		}

		// Token: 0x17001096 RID: 4246
		// (get) Token: 0x06004D3A RID: 19770 RVA: 0x0022D3B9 File Offset: 0x0022B5B9
		// (set) Token: 0x06004D3B RID: 19771 RVA: 0x0022D3C1 File Offset: 0x0022B5C1
		[DefaultValue(true)]
		public bool DirectPrintFooter
		{
			get
			{
				return this.o0O0_o_.0_0oO.;
			}
			set
			{
				this.o0O0_o_.0_0oO. = value;
			}
		}

		// Token: 0x04001F56 RID: 8022
		private Table <<EMPTY_NAME>>;

		// Token: 0x04001F57 RID: 8023
		private const string <<EMPTY_NAME>> = "[TableCaption]";

		// Token: 0x04001F58 RID: 8024
		private string <<EMPTY_NAME>>;

		// Token: 0x04001F59 RID: 8025
		private string <<EMPTY_NAME>>;

		// Token: 0x04001F5A RID: 8026
		private const string <<EMPTY_NAME>> = "||第[PageNo]页，共[PageCount]页";

		// Token: 0x04001F5B RID: 8027
		private string <<EMPTY_NAME>>;

		// Token: 0x04001F5C RID: 8028
		private string <<EMPTY_NAME>>;

		// Token: 0x04001F5D RID: 8029
		private bool <<EMPTY_NAME>>;

		// Token: 0x04001F5E RID: 8030
		private bool <<EMPTY_NAME>>;

		// Token: 0x04001F5F RID: 8031
		private Font <<EMPTY_NAME>>;

		// Token: 0x04001F60 RID: 8032
		private Font <<EMPTY_NAME>>;

		// Token: 0x04001F61 RID: 8033
		private Font <<EMPTY_NAME>>;

		// Token: 0x04001F62 RID: 8034
		private Font <<EMPTY_NAME>>;

		// Token: 0x04001F63 RID: 8035
		private int <<EMPTY_NAME>>;

		// Token: 0x04001F64 RID: 8036
		private int <<EMPTY_NAME>>;

		// Token: 0x04001F65 RID: 8037
		private int <<EMPTY_NAME>>;

		// Token: 0x04001F66 RID: 8038
		private int <<EMPTY_NAME>>;

		// Token: 0x04001F67 RID: 8039
		private bool <<EMPTY_NAME>>;

		// Token: 0x04001F68 RID: 8040
		private int <<EMPTY_NAME>>;

		// Token: 0x04001F69 RID: 8041
		private string <<EMPTY_NAME>>;

		// Token: 0x04001F6A RID: 8042
		private bool <<EMPTY_NAME>>;

		// Token: 0x04001F6B RID: 8043
		private bool <<EMPTY_NAME>>;

		// Token: 0x04001F6C RID: 8044
		private bool <<EMPTY_NAME>>;

		// Token: 0x04001F6D RID: 8045
		private bool <<EMPTY_NAME>>;

		// Token: 0x04001F6E RID: 8046
		private bool <<EMPTY_NAME>>;

		// Token: 0x04001F6F RID: 8047
		private bool <<EMPTY_NAME>>;

		// Token: 0x04001F70 RID: 8048
		private bool <<EMPTY_NAME>>;

		// Token: 0x04001F71 RID: 8049
		private bool <<EMPTY_NAME>>;

		// Token: 0x04001F72 RID: 8050
		private bool <<EMPTY_NAME>>;

		// Token: 0x04001F73 RID: 8051
		private bool <<EMPTY_NAME>>;

		// Token: 0x04001F74 RID: 8052
		private bool <<EMPTY_NAME>>;

		// Token: 0x04001F75 RID: 8053
		private bool <<EMPTY_NAME>>;

		// Token: 0x04001F76 RID: 8054
		private bool <<EMPTY_NAME>>;

		// Token: 0x04001F77 RID: 8055
		private bool <<EMPTY_NAME>>;

		// Token: 0x04001F78 RID: 8056
		private bool <<EMPTY_NAME>>;

		// Token: 0x04001F79 RID: 8057
		private bool <<EMPTY_NAME>>;

		// Token: 0x04001F7A RID: 8058
		private bool <<EMPTY_NAME>>;

		// Token: 0x04001F7B RID: 8059
		private bool <<EMPTY_NAME>>;

		// Token: 0x04001F7C RID: 8060
		private string <<EMPTY_NAME>>;

		// Token: 0x04001F7D RID: 8061
		private string <<EMPTY_NAME>>;

		// Token: 0x04001F7E RID: 8062
		private bool <<EMPTY_NAME>>;

		// Token: 0x04001F7F RID: 8063
		private bool <<EMPTY_NAME>>;

		// Token: 0x04001F80 RID: 8064
		private bool <<EMPTY_NAME>>;

		// Token: 0x04001F81 RID: 8065
		private Font <<EMPTY_NAME>>;
	}
}
