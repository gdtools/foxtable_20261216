using System;
using System.Collections;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Printing;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x02000457 RID: 1111
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class PrintInfo
	{
		// Token: 0x06004A15 RID: 18965 RVA: 0x001F5B30 File Offset: 0x001F3D30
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

		// Token: 0x1700105A RID: 4186
		// (get) Token: 0x06004A16 RID: 18966 RVA: 0x001F5C72 File Offset: 0x001F3E72
		internal Table Table
		{
			get
			{
				return this.OOoOoO.O.;
			}
		}

		// Token: 0x1700105B RID: 4187
		// (get) Token: 0x06004A17 RID: 18967 RVA: 0x001F5C7C File Offset: 0x001F3E7C
		// (set) Token: 0x06004A18 RID: 18968 RVA: 0x001F5CA8 File Offset: 0x001F3EA8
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

		// Token: 0x1700105C RID: 4188
		// (get) Token: 0x06004A19 RID: 18969 RVA: 0x001F5D2C File Offset: 0x001F3F2C
		internal PrinterSettings PrinterSettings
		{
			get
			{
				return this.OOoOoO.O..foxGrid.PrintParameters.PrintDocument.PrinterSettings;
			}
		}

		// Token: 0x1700105D RID: 4189
		// (get) Token: 0x06004A1A RID: 18970 RVA: 0x001F5D48 File Offset: 0x001F3F48
		internal PageSettings PageSettings
		{
			get
			{
				return this.OOoOoO.O..foxGrid.PrintParameters.PrintDocument.DefaultPageSettings;
			}
		}

		// Token: 0x1700105E RID: 4190
		// (get) Token: 0x06004A1B RID: 18971 RVA: 0x001F5D64 File Offset: 0x001F3F64
		// (set) Token: 0x06004A1C RID: 18972 RVA: 0x001F5DB4 File Offset: 0x001F3FB4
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

		// Token: 0x1700105F RID: 4191
		// (get) Token: 0x06004A1D RID: 18973 RVA: 0x001F5DC4 File Offset: 0x001F3FC4
		// (set) Token: 0x06004A1E RID: 18974 RVA: 0x001F5DFC File Offset: 0x001F3FFC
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

		// Token: 0x17001060 RID: 4192
		// (get) Token: 0x06004A1F RID: 18975 RVA: 0x001F5E90 File Offset: 0x001F4090
		// (set) Token: 0x06004A20 RID: 18976 RVA: 0x001F5EE0 File Offset: 0x001F40E0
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

		// Token: 0x17001061 RID: 4193
		// (get) Token: 0x06004A21 RID: 18977 RVA: 0x001F5F28 File Offset: 0x001F4128
		// (set) Token: 0x06004A22 RID: 18978 RVA: 0x001F5F30 File Offset: 0x001F4130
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

		// Token: 0x17001062 RID: 4194
		// (get) Token: 0x06004A23 RID: 18979 RVA: 0x001F5F3C File Offset: 0x001F413C
		// (set) Token: 0x06004A24 RID: 18980 RVA: 0x001F5F6F File Offset: 0x001F416F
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

		// Token: 0x17001063 RID: 4195
		// (get) Token: 0x06004A25 RID: 18981 RVA: 0x001F5F9C File Offset: 0x001F419C
		// (set) Token: 0x06004A26 RID: 18982 RVA: 0x001F5FCF File Offset: 0x001F41CF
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

		// Token: 0x17001064 RID: 4196
		// (get) Token: 0x06004A27 RID: 18983 RVA: 0x001F5FFC File Offset: 0x001F41FC
		// (set) Token: 0x06004A28 RID: 18984 RVA: 0x001F601F File Offset: 0x001F421F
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

		// Token: 0x17001065 RID: 4197
		// (get) Token: 0x06004A29 RID: 18985 RVA: 0x001F6041 File Offset: 0x001F4241
		// (set) Token: 0x06004A2A RID: 18986 RVA: 0x001F6064 File Offset: 0x001F4264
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

		// Token: 0x17001066 RID: 4198
		// (get) Token: 0x06004A2B RID: 18987 RVA: 0x001F6086 File Offset: 0x001F4286
		// (set) Token: 0x06004A2C RID: 18988 RVA: 0x001F60A9 File Offset: 0x001F42A9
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

		// Token: 0x17001067 RID: 4199
		// (get) Token: 0x06004A2D RID: 18989 RVA: 0x001F60CB File Offset: 0x001F42CB
		// (set) Token: 0x06004A2E RID: 18990 RVA: 0x001F60EE File Offset: 0x001F42EE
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

		// Token: 0x17001068 RID: 4200
		// (get) Token: 0x06004A2F RID: 18991 RVA: 0x001F6110 File Offset: 0x001F4310
		// (set) Token: 0x06004A30 RID: 18992 RVA: 0x001F611D File Offset: 0x001F431D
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

		// Token: 0x17001069 RID: 4201
		// (get) Token: 0x06004A31 RID: 18993 RVA: 0x001F612B File Offset: 0x001F432B
		// (set) Token: 0x06004A32 RID: 18994 RVA: 0x001F6133 File Offset: 0x001F4333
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

		// Token: 0x1700106A RID: 4202
		// (get) Token: 0x06004A33 RID: 18995 RVA: 0x001F613C File Offset: 0x001F433C
		// (set) Token: 0x06004A34 RID: 18996 RVA: 0x001F6144 File Offset: 0x001F4344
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

		// Token: 0x1700106B RID: 4203
		// (get) Token: 0x06004A35 RID: 18997 RVA: 0x001F614D File Offset: 0x001F434D
		// (set) Token: 0x06004A36 RID: 18998 RVA: 0x001F6155 File Offset: 0x001F4355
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

		// Token: 0x1700106C RID: 4204
		// (get) Token: 0x06004A37 RID: 18999 RVA: 0x001F6160 File Offset: 0x001F4360
		// (set) Token: 0x06004A38 RID: 19000 RVA: 0x001F6184 File Offset: 0x001F4384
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

		// Token: 0x1700106D RID: 4205
		// (get) Token: 0x06004A39 RID: 19001 RVA: 0x001F618D File Offset: 0x001F438D
		// (set) Token: 0x06004A3A RID: 19002 RVA: 0x001F6195 File Offset: 0x001F4395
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

		// Token: 0x1700106E RID: 4206
		// (get) Token: 0x06004A3B RID: 19003 RVA: 0x001F619E File Offset: 0x001F439E
		// (set) Token: 0x06004A3C RID: 19004 RVA: 0x001F61A6 File Offset: 0x001F43A6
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

		// Token: 0x1700106F RID: 4207
		// (get) Token: 0x06004A3D RID: 19005 RVA: 0x001F61AF File Offset: 0x001F43AF
		// (set) Token: 0x06004A3E RID: 19006 RVA: 0x001F61B7 File Offset: 0x001F43B7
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

		// Token: 0x17001070 RID: 4208
		// (get) Token: 0x06004A3F RID: 19007 RVA: 0x001F61C0 File Offset: 0x001F43C0
		// (set) Token: 0x06004A40 RID: 19008 RVA: 0x001F61C8 File Offset: 0x001F43C8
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

		// Token: 0x17001071 RID: 4209
		// (get) Token: 0x06004A41 RID: 19009 RVA: 0x001F61D1 File Offset: 0x001F43D1
		// (set) Token: 0x06004A42 RID: 19010 RVA: 0x001F61D9 File Offset: 0x001F43D9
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

		// Token: 0x17001072 RID: 4210
		// (get) Token: 0x06004A43 RID: 19011 RVA: 0x001F61E2 File Offset: 0x001F43E2
		// (set) Token: 0x06004A44 RID: 19012 RVA: 0x001F61EA File Offset: 0x001F43EA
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

		// Token: 0x17001073 RID: 4211
		// (get) Token: 0x06004A45 RID: 19013 RVA: 0x001F61F3 File Offset: 0x001F43F3
		// (set) Token: 0x06004A46 RID: 19014 RVA: 0x001F61FB File Offset: 0x001F43FB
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

		// Token: 0x17001074 RID: 4212
		// (get) Token: 0x06004A47 RID: 19015 RVA: 0x001F6204 File Offset: 0x001F4404
		// (set) Token: 0x06004A48 RID: 19016 RVA: 0x001F620C File Offset: 0x001F440C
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

		// Token: 0x17001075 RID: 4213
		// (get) Token: 0x06004A49 RID: 19017 RVA: 0x001F6215 File Offset: 0x001F4415
		// (set) Token: 0x06004A4A RID: 19018 RVA: 0x001F621D File Offset: 0x001F441D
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

		// Token: 0x17001076 RID: 4214
		// (get) Token: 0x06004A4B RID: 19019 RVA: 0x001F6226 File Offset: 0x001F4426
		// (set) Token: 0x06004A4C RID: 19020 RVA: 0x001F622E File Offset: 0x001F442E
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

		// Token: 0x17001077 RID: 4215
		// (get) Token: 0x06004A4D RID: 19021 RVA: 0x001F6237 File Offset: 0x001F4437
		// (set) Token: 0x06004A4E RID: 19022 RVA: 0x001F623F File Offset: 0x001F443F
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

		// Token: 0x17001078 RID: 4216
		// (get) Token: 0x06004A4F RID: 19023 RVA: 0x001F6248 File Offset: 0x001F4448
		// (set) Token: 0x06004A50 RID: 19024 RVA: 0x001F6250 File Offset: 0x001F4450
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

		// Token: 0x17001079 RID: 4217
		// (get) Token: 0x06004A51 RID: 19025 RVA: 0x001F6259 File Offset: 0x001F4459
		// (set) Token: 0x06004A52 RID: 19026 RVA: 0x001F6261 File Offset: 0x001F4461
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

		// Token: 0x1700107A RID: 4218
		// (get) Token: 0x06004A53 RID: 19027 RVA: 0x001F626A File Offset: 0x001F446A
		// (set) Token: 0x06004A54 RID: 19028 RVA: 0x001F6272 File Offset: 0x001F4472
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

		// Token: 0x1700107B RID: 4219
		// (get) Token: 0x06004A55 RID: 19029 RVA: 0x001F627B File Offset: 0x001F447B
		// (set) Token: 0x06004A56 RID: 19030 RVA: 0x001F6283 File Offset: 0x001F4483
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

		// Token: 0x1700107C RID: 4220
		// (get) Token: 0x06004A57 RID: 19031 RVA: 0x001F628C File Offset: 0x001F448C
		// (set) Token: 0x06004A58 RID: 19032 RVA: 0x001F6294 File Offset: 0x001F4494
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

		// Token: 0x1700107D RID: 4221
		// (get) Token: 0x06004A59 RID: 19033 RVA: 0x001F629D File Offset: 0x001F449D
		// (set) Token: 0x06004A5A RID: 19034 RVA: 0x001F62A5 File Offset: 0x001F44A5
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

		// Token: 0x1700107E RID: 4222
		// (get) Token: 0x06004A5B RID: 19035 RVA: 0x001F62AE File Offset: 0x001F44AE
		// (set) Token: 0x06004A5C RID: 19036 RVA: 0x001F62B6 File Offset: 0x001F44B6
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

		// Token: 0x1700107F RID: 4223
		// (get) Token: 0x06004A5D RID: 19037 RVA: 0x001F62BF File Offset: 0x001F44BF
		// (set) Token: 0x06004A5E RID: 19038 RVA: 0x001F62C7 File Offset: 0x001F44C7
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

		// Token: 0x17001080 RID: 4224
		// (get) Token: 0x06004A5F RID: 19039 RVA: 0x001F62D0 File Offset: 0x001F44D0
		// (set) Token: 0x06004A60 RID: 19040 RVA: 0x001F62D8 File Offset: 0x001F44D8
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

		// Token: 0x17001081 RID: 4225
		// (get) Token: 0x06004A61 RID: 19041 RVA: 0x001F62E1 File Offset: 0x001F44E1
		// (set) Token: 0x06004A62 RID: 19042 RVA: 0x001F62E9 File Offset: 0x001F44E9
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

		// Token: 0x17001082 RID: 4226
		// (get) Token: 0x06004A63 RID: 19043 RVA: 0x001F62F2 File Offset: 0x001F44F2
		// (set) Token: 0x06004A64 RID: 19044 RVA: 0x001F62FA File Offset: 0x001F44FA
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

		// Token: 0x17001083 RID: 4227
		// (get) Token: 0x06004A65 RID: 19045 RVA: 0x001F6303 File Offset: 0x001F4503
		// (set) Token: 0x06004A66 RID: 19046 RVA: 0x001F630B File Offset: 0x001F450B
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

		// Token: 0x17001084 RID: 4228
		// (get) Token: 0x06004A67 RID: 19047 RVA: 0x001F6314 File Offset: 0x001F4514
		// (set) Token: 0x06004A68 RID: 19048 RVA: 0x001F631C File Offset: 0x001F451C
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

		// Token: 0x17001085 RID: 4229
		// (get) Token: 0x06004A69 RID: 19049 RVA: 0x001F6325 File Offset: 0x001F4525
		// (set) Token: 0x06004A6A RID: 19050 RVA: 0x001F632D File Offset: 0x001F452D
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

		// Token: 0x17001086 RID: 4230
		// (get) Token: 0x06004A6B RID: 19051 RVA: 0x001F6336 File Offset: 0x001F4536
		// (set) Token: 0x06004A6C RID: 19052 RVA: 0x001F633E File Offset: 0x001F453E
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

		// Token: 0x17001087 RID: 4231
		// (get) Token: 0x06004A6D RID: 19053 RVA: 0x001F6347 File Offset: 0x001F4547
		// (set) Token: 0x06004A6E RID: 19054 RVA: 0x001F634F File Offset: 0x001F454F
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

		// Token: 0x17001088 RID: 4232
		// (get) Token: 0x06004A6F RID: 19055 RVA: 0x001F6358 File Offset: 0x001F4558
		// (set) Token: 0x06004A70 RID: 19056 RVA: 0x001F6360 File Offset: 0x001F4560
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

		// Token: 0x17001089 RID: 4233
		// (get) Token: 0x06004A71 RID: 19057 RVA: 0x001F6369 File Offset: 0x001F4569
		// (set) Token: 0x06004A72 RID: 19058 RVA: 0x001F6371 File Offset: 0x001F4571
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

		// Token: 0x1700108A RID: 4234
		// (get) Token: 0x06004A73 RID: 19059 RVA: 0x001F637A File Offset: 0x001F457A
		// (set) Token: 0x06004A74 RID: 19060 RVA: 0x001F6382 File Offset: 0x001F4582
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

		// Token: 0x1700108B RID: 4235
		// (get) Token: 0x06004A75 RID: 19061 RVA: 0x001F638B File Offset: 0x001F458B
		// (set) Token: 0x06004A76 RID: 19062 RVA: 0x001F6393 File Offset: 0x001F4593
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

		// Token: 0x1700108C RID: 4236
		// (get) Token: 0x06004A77 RID: 19063 RVA: 0x001F639C File Offset: 0x001F459C
		// (set) Token: 0x06004A78 RID: 19064 RVA: 0x001F63A4 File Offset: 0x001F45A4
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

		// Token: 0x1700108D RID: 4237
		// (get) Token: 0x06004A79 RID: 19065 RVA: 0x001F63AD File Offset: 0x001F45AD
		// (set) Token: 0x06004A7A RID: 19066 RVA: 0x001F63B5 File Offset: 0x001F45B5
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

		// Token: 0x1700108E RID: 4238
		// (get) Token: 0x06004A7B RID: 19067 RVA: 0x001F63BE File Offset: 0x001F45BE
		// (set) Token: 0x06004A7C RID: 19068 RVA: 0x001F63C6 File Offset: 0x001F45C6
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

		// Token: 0x1700108F RID: 4239
		// (get) Token: 0x06004A7D RID: 19069 RVA: 0x001F63CF File Offset: 0x001F45CF
		// (set) Token: 0x06004A7E RID: 19070 RVA: 0x001F63D7 File Offset: 0x001F45D7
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

		// Token: 0x17001090 RID: 4240
		// (get) Token: 0x06004A7F RID: 19071 RVA: 0x001F63E0 File Offset: 0x001F45E0
		// (set) Token: 0x06004A80 RID: 19072 RVA: 0x001F63E8 File Offset: 0x001F45E8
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

		// Token: 0x17001091 RID: 4241
		// (get) Token: 0x06004A81 RID: 19073 RVA: 0x001F63F1 File Offset: 0x001F45F1
		// (set) Token: 0x06004A82 RID: 19074 RVA: 0x001F63F9 File Offset: 0x001F45F9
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

		// Token: 0x04001E66 RID: 7782
		private Table <<EMPTY_NAME>>;

		// Token: 0x04001E67 RID: 7783
		private const string <<EMPTY_NAME>> = "[TableCaption]";

		// Token: 0x04001E68 RID: 7784
		private string <<EMPTY_NAME>>;

		// Token: 0x04001E69 RID: 7785
		private string <<EMPTY_NAME>>;

		// Token: 0x04001E6A RID: 7786
		private const string <<EMPTY_NAME>> = "||第[PageNo]页，共[PageCount]页";

		// Token: 0x04001E6B RID: 7787
		private string <<EMPTY_NAME>>;

		// Token: 0x04001E6C RID: 7788
		private string <<EMPTY_NAME>>;

		// Token: 0x04001E6D RID: 7789
		private bool <<EMPTY_NAME>>;

		// Token: 0x04001E6E RID: 7790
		private bool <<EMPTY_NAME>>;

		// Token: 0x04001E6F RID: 7791
		private Font <<EMPTY_NAME>>;

		// Token: 0x04001E70 RID: 7792
		private Font <<EMPTY_NAME>>;

		// Token: 0x04001E71 RID: 7793
		private Font <<EMPTY_NAME>>;

		// Token: 0x04001E72 RID: 7794
		private Font <<EMPTY_NAME>>;

		// Token: 0x04001E73 RID: 7795
		private int <<EMPTY_NAME>>;

		// Token: 0x04001E74 RID: 7796
		private int <<EMPTY_NAME>>;

		// Token: 0x04001E75 RID: 7797
		private int <<EMPTY_NAME>>;

		// Token: 0x04001E76 RID: 7798
		private int <<EMPTY_NAME>>;

		// Token: 0x04001E77 RID: 7799
		private bool <<EMPTY_NAME>>;

		// Token: 0x04001E78 RID: 7800
		private int <<EMPTY_NAME>>;

		// Token: 0x04001E79 RID: 7801
		private string <<EMPTY_NAME>>;

		// Token: 0x04001E7A RID: 7802
		private bool <<EMPTY_NAME>>;

		// Token: 0x04001E7B RID: 7803
		private bool <<EMPTY_NAME>>;

		// Token: 0x04001E7C RID: 7804
		private bool <<EMPTY_NAME>>;

		// Token: 0x04001E7D RID: 7805
		private bool <<EMPTY_NAME>>;

		// Token: 0x04001E7E RID: 7806
		private bool <<EMPTY_NAME>>;

		// Token: 0x04001E7F RID: 7807
		private bool <<EMPTY_NAME>>;

		// Token: 0x04001E80 RID: 7808
		private bool <<EMPTY_NAME>>;

		// Token: 0x04001E81 RID: 7809
		private bool <<EMPTY_NAME>>;

		// Token: 0x04001E82 RID: 7810
		private bool <<EMPTY_NAME>>;

		// Token: 0x04001E83 RID: 7811
		private bool <<EMPTY_NAME>>;

		// Token: 0x04001E84 RID: 7812
		private bool <<EMPTY_NAME>>;

		// Token: 0x04001E85 RID: 7813
		private bool <<EMPTY_NAME>>;

		// Token: 0x04001E86 RID: 7814
		private bool <<EMPTY_NAME>>;

		// Token: 0x04001E87 RID: 7815
		private bool <<EMPTY_NAME>>;

		// Token: 0x04001E88 RID: 7816
		private bool <<EMPTY_NAME>>;

		// Token: 0x04001E89 RID: 7817
		private bool <<EMPTY_NAME>>;

		// Token: 0x04001E8A RID: 7818
		private bool <<EMPTY_NAME>>;

		// Token: 0x04001E8B RID: 7819
		private bool <<EMPTY_NAME>>;

		// Token: 0x04001E8C RID: 7820
		private string <<EMPTY_NAME>>;

		// Token: 0x04001E8D RID: 7821
		private string <<EMPTY_NAME>>;

		// Token: 0x04001E8E RID: 7822
		private bool <<EMPTY_NAME>>;

		// Token: 0x04001E8F RID: 7823
		private bool <<EMPTY_NAME>>;

		// Token: 0x04001E90 RID: 7824
		private bool <<EMPTY_NAME>>;

		// Token: 0x04001E91 RID: 7825
		private Font <<EMPTY_NAME>>;
	}
}
