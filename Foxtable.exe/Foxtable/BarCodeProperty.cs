using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Design;
using System.Runtime.CompilerServices;
using Microsoft.VisualBasic.CompilerServices;
using Neodynamic.WinControls.BarcodeProfessional;

namespace Foxtable
{
	// Token: 0x02000408 RID: 1032
	internal class BarCodeProperty : ControlPropertyBase
	{
		// Token: 0x17000DCB RID: 3531
		// (get) Token: 0x06004393 RID: 17299 RVA: 0x001F016C File Offset: 0x001EE36C
		// (set) Token: 0x06004394 RID: 17300 RVA: 0x001F0174 File Offset: 0x001EE374
		private virtual O_00_0 Bar { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x06004395 RID: 17301 RVA: 0x001F017D File Offset: 0x001EE37D
		public BarCodeProperty(ControlHolder A_0) : base(A_0)
		{
			this.Bar = (O_00_0)A_0.ChildControl;
		}

		// Token: 0x17000DCC RID: 3532
		// (get) Token: 0x06004396 RID: 17302 RVA: 0x001F0197 File Offset: 0x001EE397
		// (set) Token: 0x06004397 RID: 17303 RVA: 0x001F019F File Offset: 0x001EE39F
		[Category("数据绑定")]
		[o_oo_oOo__(1.0)]
		[DisplayName("条码内容")]
		[DefaultValue("")]
		[Editor(typeof(O000OO0__), typeof(UITypeEditor))]
		[MergableProperty(true)]
		public string BindingField
		{
			get
			{
				return this.O0oo.0.;
			}
			set
			{
				this.O0oo.0. = value;
			}
		}

		// Token: 0x17000DCD RID: 3533
		// (get) Token: 0x06004398 RID: 17304 RVA: 0x001F01A8 File Offset: 0x001EE3A8
		// (set) Token: 0x06004399 RID: 17305 RVA: 0x001F01B0 File Offset: 0x001EE3B0
		[DefaultValue("")]
		[o_oo_oOo__(2.0)]
		[Category("数据绑定")]
		[Editor(typeof(O000OO0__), typeof(UITypeEditor))]
		[MergableProperty(true)]
		[DisplayName("替换文本")]
		public string BindingHumanReadableText
		{
			get
			{
				return this.o_O.o_OOo_O0o0.;
			}
			set
			{
				this.o_O.o_OOo_O0o0. = value;
			}
		}

		// Token: 0x17000DCE RID: 3534
		// (get) Token: 0x0600439A RID: 17306 RVA: 0x001F01B9 File Offset: 0x001EE3B9
		// (set) Token: 0x0600439B RID: 17307 RVA: 0x001F01C1 File Offset: 0x001EE3C1
		[DisplayName("说明文本")]
		[Category("数据绑定")]
		[DefaultValue("")]
		[Editor(typeof(O000OO0__), typeof(UITypeEditor))]
		[MergableProperty(true)]
		[o_oo_oOo__(3.0)]
		public string BindingText
		{
			get
			{
				return this.o0._0_OO0.;
			}
			set
			{
				this.o0._0_OO0. = value;
			}
		}

		// Token: 0x17000DCF RID: 3535
		// (get) Token: 0x0600439C RID: 17308 RVA: 0x001F01CA File Offset: 0x001EE3CA
		// (set) Token: 0x0600439D RID: 17309 RVA: 0x001F01D7 File Offset: 0x001EE3D7
		[Browsable(false)]
		public Symbology Symbology
		{
			get
			{
				return this.Bar.Symbology;
			}
			set
			{
				this.Bar.Symbology = value;
			}
		}

		// Token: 0x17000DD0 RID: 3536
		// (get) Token: 0x0600439E RID: 17310 RVA: 0x001F01E5 File Offset: 0x001EE3E5
		// (set) Token: 0x0600439F RID: 17311 RVA: 0x001F0206 File Offset: 0x001EE406
		[TypeConverter(typeof(o00o_O_))]
		[ooOO_0o__oO(true)]
		[DisplayName("条码类型")]
		[Category("条码设置")]
		[MergableProperty(true)]
		[o_oo_oOo__(1.0)]
		public string CodeType
		{
			get
			{
				return Enum.GetName(typeof(Symbology), this.Bar.Symbology);
			}
			set
			{
				this.Bar.Symbology = (Symbology)Conversions.ToInteger(Enum.Parse(typeof(Symbology), value));
			}
		}

		// Token: 0x17000DD1 RID: 3537
		// (get) Token: 0x060043A0 RID: 17312 RVA: 0x001F0228 File Offset: 0x001EE428
		// (set) Token: 0x060043A1 RID: 17313 RVA: 0x001F0235 File Offset: 0x001EE435
		[Category("条码设置")]
		[o_oo_oOo__(2.0)]
		[MergableProperty(true)]
		[DisplayName("条码内容")]
		public virtual string Code
		{
			get
			{
				return this.Bar.Code;
			}
			set
			{
				this.Bar.Code = value;
			}
		}

		// Token: 0x17000DD2 RID: 3538
		// (get) Token: 0x060043A2 RID: 17314 RVA: 0x001F0243 File Offset: 0x001EE443
		// (set) Token: 0x060043A3 RID: 17315 RVA: 0x001F0250 File Offset: 0x001EE450
		[o_oo_oOo__(3.0)]
		[Category("条码设置")]
		[MergableProperty(true)]
		[DisplayName("窄条宽度")]
		[DefaultValue(0.2642)]
		public double BarWidth
		{
			get
			{
				return this.Bar.BarWidth;
			}
			set
			{
				this.Bar.BarWidth = value;
			}
		}

		// Token: 0x17000DD3 RID: 3539
		// (get) Token: 0x060043A4 RID: 17316 RVA: 0x001F025E File Offset: 0x001EE45E
		// (set) Token: 0x060043A5 RID: 17317 RVA: 0x001F026B File Offset: 0x001EE46B
		[o_oo_oOo__(4.0)]
		[Category("条码设置")]
		[MergableProperty(true)]
		[DisplayName("宽窄比例")]
		[DefaultValue(2.0)]
		public double BarRatio
		{
			get
			{
				return this.Bar.BarRatio;
			}
			set
			{
				this.Bar.BarRatio = value;
			}
		}

		// Token: 0x17000DD4 RID: 3540
		// (get) Token: 0x060043A6 RID: 17318 RVA: 0x001F0279 File Offset: 0x001EE479
		// (set) Token: 0x060043A7 RID: 17319 RVA: 0x001F0286 File Offset: 0x001EE486
		[DefaultValue(5.08)]
		[DisplayName("条码高度")]
		[Category("条码设置")]
		[o_oo_oOo__(5.0)]
		[MergableProperty(true)]
		public double BarHeight
		{
			get
			{
				return this.Bar.BarHeight;
			}
			set
			{
				this.Bar.BarHeight = value;
			}
		}

		// Token: 0x17000DD5 RID: 3541
		// (get) Token: 0x060043A8 RID: 17320 RVA: 0x001F0294 File Offset: 0x001EE494
		// (set) Token: 0x060043A9 RID: 17321 RVA: 0x001F02A1 File Offset: 0x001EE4A1
		[o_oo_oOo__(5.1)]
		[Category("条码设置")]
		[DisplayName("静区宽度")]
		[DefaultValue(0)]
		[MergableProperty(true)]
		public double QuietZoneWidth
		{
			get
			{
				return this.Bar.QuietZoneWidth;
			}
			set
			{
				this.Bar.QuietZoneWidth = value;
			}
		}

		// Token: 0x17000DD6 RID: 3542
		// (get) Token: 0x060043AA RID: 17322 RVA: 0x001F02AF File Offset: 0x001EE4AF
		// (set) Token: 0x060043AB RID: 17323 RVA: 0x001F02BC File Offset: 0x001EE4BC
		[o_oo_oOo__(6.0)]
		[DisplayName("旋转角度")]
		[DefaultValue(0)]
		[Category("条码设置")]
		[MergableProperty(true)]
		public Rotate Rotate
		{
			get
			{
				return this.Bar.Rotate;
			}
			set
			{
				this.Bar.Rotate = value;
			}
		}

		// Token: 0x17000DD7 RID: 3543
		// (get) Token: 0x060043AC RID: 17324 RVA: 0x001F02CA File Offset: 0x001EE4CA
		// (set) Token: 0x060043AD RID: 17325 RVA: 0x001F02D7 File Offset: 0x001EE4D7
		[MergableProperty(true)]
		[o_oo_oOo__(7.0)]
		[DisplayName("增加校验")]
		[DefaultValue(true)]
		[Category("条码设置")]
		public bool AddCheckSum
		{
			get
			{
				return this.Bar.AddChecksum;
			}
			set
			{
				this.Bar.AddChecksum = value;
			}
		}

		// Token: 0x17000DD8 RID: 3544
		// (get) Token: 0x060043AE RID: 17326 RVA: 0x001F02E5 File Offset: 0x001EE4E5
		// (set) Token: 0x060043AF RID: 17327 RVA: 0x001F02F2 File Offset: 0x001EE4F2
		[o_oo_oOo__(8.0)]
		[DisplayName("保护框")]
		[DefaultValue(0)]
		[Category("条码设置")]
		[MergableProperty(true)]
		public BearerBarStyle BearBarStyle
		{
			get
			{
				return this.Bar.BearerBarStyle;
			}
			set
			{
				this.Bar.BearerBarStyle = value;
			}
		}

		// Token: 0x17000DD9 RID: 3545
		// (get) Token: 0x060043B0 RID: 17328 RVA: 0x001F0300 File Offset: 0x001EE500
		// (set) Token: 0x060043B1 RID: 17329 RVA: 0x001F030D File Offset: 0x001EE50D
		[o_oo_oOo__(9.0)]
		[DisplayName("保护框宽度")]
		[Category("条码设置")]
		[MergableProperty(true)]
		[DefaultValue(1.27)]
		public double BearerBarWidth
		{
			get
			{
				return this.Bar.BearerBarWidth;
			}
			set
			{
				this.Bar.BearerBarWidth = value;
			}
		}

		// Token: 0x17000DDA RID: 3546
		// (get) Token: 0x060043B2 RID: 17330 RVA: 0x001F031B File Offset: 0x001EE51B
		// (set) Token: 0x060043B3 RID: 17331 RVA: 0x001F0328 File Offset: 0x001EE528
		[DisplayName("显示文本")]
		[o_oo_oOo__(1.0)]
		[MergableProperty(true)]
		[Category("条码设置 - 文本")]
		[DefaultValue(true)]
		public bool DisplayCode
		{
			get
			{
				return this.Bar.DisplayCode;
			}
			set
			{
				this.Bar.DisplayCode = value;
			}
		}

		// Token: 0x17000DDB RID: 3547
		// (get) Token: 0x060043B4 RID: 17332 RVA: 0x001F0336 File Offset: 0x001EE536
		// (set) Token: 0x060043B5 RID: 17333 RVA: 0x001F0343 File Offset: 0x001EE543
		[Category("条码设置 - 文本")]
		[MergableProperty(true)]
		[o_oo_oOo__(2.0)]
		[DefaultValue(true)]
		[DisplayName("显示校验符")]
		public bool DisplayChecksum
		{
			get
			{
				return this.Bar.DisplayChecksum;
			}
			set
			{
				this.Bar.DisplayChecksum = value;
			}
		}

		// Token: 0x17000DDC RID: 3548
		// (get) Token: 0x060043B6 RID: 17334 RVA: 0x001F0351 File Offset: 0x001EE551
		// (set) Token: 0x060043B7 RID: 17335 RVA: 0x001F035E File Offset: 0x001EE55E
		[DefaultValue(true)]
		[o_oo_oOo__(3.0)]
		[DisplayName("显示起止符")]
		[Category("条码设置 - 文本")]
		[MergableProperty(true)]
		public bool DisplayStartStopChar
		{
			get
			{
				return this.Bar.DisplayStartStopChar;
			}
			set
			{
				this.Bar.DisplayStartStopChar = value;
			}
		}

		// Token: 0x17000DDD RID: 3549
		// (get) Token: 0x060043B8 RID: 17336 RVA: 0x001F036C File Offset: 0x001EE56C
		// (set) Token: 0x060043B9 RID: 17337 RVA: 0x001F0379 File Offset: 0x001EE579
		[Category("条码设置 - 文本")]
		[o_oo_oOo__(4.0)]
		[MergableProperty(true)]
		[DefaultValue("")]
		[DisplayName("替换文本")]
		public virtual string HumanReadableText
		{
			get
			{
				return this.Bar.HumanReadableText;
			}
			set
			{
				this.Bar.HumanReadableText = value;
			}
		}

		// Token: 0x17000DDE RID: 3550
		// (get) Token: 0x060043BA RID: 17338 RVA: 0x001F0387 File Offset: 0x001EE587
		// (set) Token: 0x060043BB RID: 17339 RVA: 0x001F0394 File Offset: 0x001EE594
		[DefaultValue(4)]
		[Category("条码设置 - 文本")]
		[MergableProperty(true)]
		[DisplayName("文本位置")]
		[o_oo_oOo__(5.0)]
		public Alignment CodeAlignment
		{
			get
			{
				return this.Bar.CodeAlignment;
			}
			set
			{
				this.Bar.CodeAlignment = value;
			}
		}

		// Token: 0x17000DDF RID: 3551
		// (get) Token: 0x060043BC RID: 17340 RVA: 0x001F03A2 File Offset: 0x001EE5A2
		// (set) Token: 0x060043BD RID: 17341 RVA: 0x001F03AF File Offset: 0x001EE5AF
		[DisplayName("说明文本")]
		[o_oo_oOo__(6.0)]
		[Category("条码设置 - 文本")]
		[MergableProperty(true)]
		[DefaultValue("")]
		public virtual string Text
		{
			get
			{
				return this.Bar.Text;
			}
			set
			{
				this.Bar.Text = value;
			}
		}

		// Token: 0x17000DE0 RID: 3552
		// (get) Token: 0x060043BE RID: 17342 RVA: 0x001F03BD File Offset: 0x001EE5BD
		// (set) Token: 0x060043BF RID: 17343 RVA: 0x001F03CA File Offset: 0x001EE5CA
		[Category("条码设置 - 文本")]
		[o_oo_oOo__(7.0)]
		[DisplayName("说明位置")]
		[MergableProperty(true)]
		[DefaultValue(0)]
		public Alignment TextAlignment
		{
			get
			{
				return this.Bar.TextAlignment;
			}
			set
			{
				this.Bar.TextAlignment = value;
			}
		}

		// Token: 0x17000DE1 RID: 3553
		// (get) Token: 0x060043C0 RID: 17344 RVA: 0x001F03D8 File Offset: 0x001EE5D8
		// (set) Token: 0x060043C1 RID: 17345 RVA: 0x001F03E5 File Offset: 0x001EE5E5
		[MergableProperty(true)]
		[o_oo_oOo__(8.0)]
		[DefaultValue(0)]
		[DisplayName("上文本间距")]
		[Category("条码设置 - 文本")]
		public double TopMargin
		{
			get
			{
				return this.Bar.TopMargin;
			}
			set
			{
				this.Bar.TopMargin = value;
			}
		}

		// Token: 0x17000DE2 RID: 3554
		// (get) Token: 0x060043C2 RID: 17346 RVA: 0x001F03F3 File Offset: 0x001EE5F3
		// (set) Token: 0x060043C3 RID: 17347 RVA: 0x001F0400 File Offset: 0x001EE600
		[DefaultValue(0)]
		[MergableProperty(true)]
		[o_oo_oOo__(9.0)]
		[DisplayName("下文本间距")]
		[Category("条码设置 - 文本")]
		public double BottomMargin
		{
			get
			{
				return this.Bar.BottomMargin;
			}
			set
			{
				this.Bar.BottomMargin = value;
			}
		}

		// Token: 0x17000DE3 RID: 3555
		// (get) Token: 0x060043C4 RID: 17348 RVA: 0x001F040E File Offset: 0x001EE60E
		// (set) Token: 0x060043C5 RID: 17349 RVA: 0x001F041B File Offset: 0x001EE61B
		[DisplayName("文本字体")]
		[DefaultValue("宋体,9")]
		[Category("条码设置 - 文本")]
		[o_oo_oOo__(10.0)]
		[MergableProperty(true)]
		public override Font Font
		{
			get
			{
				return this.Bar.Font;
			}
			set
			{
				this.Bar.Font = (Font)value.Clone();
			}
		}

		// Token: 0x17000DE4 RID: 3556
		// (get) Token: 0x060043C6 RID: 17350 RVA: 0x001F0433 File Offset: 0x001EE633
		// (set) Token: 0x060043C7 RID: 17351 RVA: 0x001F0440 File Offset: 0x001EE640
		[MergableProperty(true)]
		[o_oo_oOo__(11.0)]
		[DisplayName("文本颜色")]
		[DefaultValue(-16777216)]
		[Category("条码设置 - 文本")]
		public override Color ForeColor
		{
			get
			{
				return this.Bar.ForeColor;
			}
			set
			{
				this.Bar.ForeColor = value;
			}
		}

		// Token: 0x17000DE5 RID: 3557
		// (get) Token: 0x060043C8 RID: 17352 RVA: 0x001F044E File Offset: 0x001EE64E
		// (set) Token: 0x060043C9 RID: 17353 RVA: 0x001F045B File Offset: 0x001EE65B
		[DisplayName("说明字体")]
		[MergableProperty(true)]
		[o_oo_oOo__(12.0)]
		[DefaultValue("宋体,9")]
		[Category("条码设置 - 文本")]
		public Font TextFont
		{
			get
			{
				return this.Bar.TextFont;
			}
			set
			{
				this.Bar.TextFont = (Font)value.Clone();
			}
		}

		// Token: 0x17000DE6 RID: 3558
		// (get) Token: 0x060043CA RID: 17354 RVA: 0x001F0473 File Offset: 0x001EE673
		// (set) Token: 0x060043CB RID: 17355 RVA: 0x001F0480 File Offset: 0x001EE680
		[DisplayName("说明颜色")]
		[Category("条码设置 - 文本")]
		[DefaultValue(-16777216)]
		[MergableProperty(true)]
		[o_oo_oOo__(13.0)]
		public Color TextForeColor
		{
			get
			{
				return this.Bar.TextForeColor;
			}
			set
			{
				this.Bar.TextForeColor = value;
			}
		}

		// Token: 0x17000DE7 RID: 3559
		// (get) Token: 0x060043CC RID: 17356 RVA: 0x001F048E File Offset: 0x001EE68E
		// (set) Token: 0x060043CD RID: 17357 RVA: 0x001F049B File Offset: 0x001EE69B
		[Category("条码设置 - AztecCode")]
		[DisplayName("编码格式")]
		[o_oo_oOo__(1.0)]
		[MergableProperty(true)]
		[DefaultValue(0)]
		public AztecCodeFormat AztecCodeFormat
		{
			get
			{
				return this.Bar.AztecCodeFormat;
			}
			set
			{
				this.Bar.AztecCodeFormat = value;
			}
		}

		// Token: 0x17000DE8 RID: 3560
		// (get) Token: 0x060043CE RID: 17358 RVA: 0x001F04A9 File Offset: 0x001EE6A9
		// (set) Token: 0x060043CF RID: 17359 RVA: 0x001F04B6 File Offset: 0x001EE6B6
		[o_oo_oOo__(2.0)]
		[DefaultValue(1.0592)]
		[Category("条码设置 - AztecCode")]
		[MergableProperty(true)]
		[DisplayName("模组尺寸")]
		public double AztecCodeModuleSize
		{
			get
			{
				return this.Bar.AztecCodeModuleSize;
			}
			set
			{
				this.Bar.AztecCodeModuleSize = value;
			}
		}

		// Token: 0x17000DE9 RID: 3561
		// (get) Token: 0x060043D0 RID: 17360 RVA: 0x001F04C4 File Offset: 0x001EE6C4
		// (set) Token: 0x060043D1 RID: 17361 RVA: 0x001F04D1 File Offset: 0x001EE6D1
		[DisplayName("容错比例")]
		[o_oo_oOo__(3.0)]
		[MergableProperty(true)]
		[DefaultValue(23)]
		[Category("条码设置 - AztecCode")]
		public int AztecCodeErrorCorrection
		{
			get
			{
				return this.Bar.AztecCodeErrorCorrection;
			}
			set
			{
				this.Bar.AztecCodeErrorCorrection = value;
			}
		}

		// Token: 0x17000DEA RID: 3562
		// (get) Token: 0x060043D2 RID: 17362 RVA: 0x001F04DF File Offset: 0x001EE6DF
		// (set) Token: 0x060043D3 RID: 17363 RVA: 0x001F04EC File Offset: 0x001EE6EC
		[o_oo_oOo__(4.0)]
		[MergableProperty(true)]
		[Category("条码设置 - AztecCode")]
		[DefaultValue(-1)]
		public int AztecCodeRune
		{
			get
			{
				return this.Bar.AztecCodeRune;
			}
			set
			{
				this.Bar.AztecCodeRune = value;
			}
		}

		// Token: 0x17000DEB RID: 3563
		// (get) Token: 0x060043D4 RID: 17364 RVA: 0x001F04FA File Offset: 0x001EE6FA
		// (set) Token: 0x060043D5 RID: 17365 RVA: 0x001F0507 File Offset: 0x001EE707
		[MergableProperty(true)]
		[DisplayName("起始字符")]
		[o_oo_oOo__(1.0)]
		[DefaultValue(0)]
		[Category("条码设置 - Codabar")]
		public CodabarStartStopChar CodabarStartChar
		{
			get
			{
				return this.Bar.CodabarStartChar;
			}
			set
			{
				this.Bar.CodabarStartChar = value;
			}
		}

		// Token: 0x17000DEC RID: 3564
		// (get) Token: 0x060043D6 RID: 17366 RVA: 0x001F0515 File Offset: 0x001EE715
		// (set) Token: 0x060043D7 RID: 17367 RVA: 0x001F0522 File Offset: 0x001EE722
		[Category("条码设置 - Codabar")]
		[MergableProperty(true)]
		[o_oo_oOo__(2.0)]
		[DisplayName("结束字符")]
		[DefaultValue(0)]
		public CodabarStartStopChar CodabarStopChar
		{
			get
			{
				return this.Bar.CodabarStopChar;
			}
			set
			{
				this.Bar.CodabarStopChar = value;
			}
		}

		// Token: 0x17000DED RID: 3565
		// (get) Token: 0x060043D8 RID: 17368 RVA: 0x001F0530 File Offset: 0x001EE730
		// (set) Token: 0x060043D9 RID: 17369 RVA: 0x001F053D File Offset: 0x001EE73D
		[DisplayName("字符集")]
		[o_oo_oOo__(1.0)]
		[DefaultValue(0)]
		[Category("条码设置 - Code128")]
		[MergableProperty(true)]
		public Code128 Code128CharSet
		{
			get
			{
				return this.Bar.Code128CharSet;
			}
			set
			{
				this.Bar.Code128CharSet = value;
			}
		}

		// Token: 0x17000DEE RID: 3566
		// (get) Token: 0x060043DA RID: 17370 RVA: 0x001F054B File Offset: 0x001EE74B
		// (set) Token: 0x060043DB RID: 17371 RVA: 0x001F0558 File Offset: 0x001EE758
		[DisplayName("编码模式")]
		[DefaultValue(0)]
		[o_oo_oOo__(2.0)]
		[Category("条码设置 - Code16K")]
		[MergableProperty(true)]
		public Code16k Code16kMode
		{
			get
			{
				return this.Bar.Code16kMode;
			}
			set
			{
				this.Bar.Code16kMode = value;
			}
		}

		// Token: 0x17000DEF RID: 3567
		// (get) Token: 0x060043DC RID: 17372 RVA: 0x001F0566 File Offset: 0x001EE766
		// (set) Token: 0x060043DD RID: 17373 RVA: 0x001F0573 File Offset: 0x001EE773
		[MergableProperty(true)]
		[o_oo_oOo__(1.0)]
		[DisplayName("编码方式")]
		[DefaultValue(0)]
		[Category("条码设置 - DataMatrix")]
		public DataMatrixEncoding DataMatrixEncoding
		{
			get
			{
				return this.Bar.DataMatrixEncoding;
			}
			set
			{
				this.Bar.DataMatrixEncoding = value;
			}
		}

		// Token: 0x17000DF0 RID: 3568
		// (get) Token: 0x060043DE RID: 17374 RVA: 0x001F0581 File Offset: 0x001EE781
		// (set) Token: 0x060043DF RID: 17375 RVA: 0x001F058E File Offset: 0x001EE78E
		[o_oo_oOo__(2.0)]
		[DefaultValue(0)]
		[Category("条码设置 - DataMatrix")]
		[MergableProperty(true)]
		[DisplayName("编码格式")]
		public DataMatrixFormat DataMatrixFormat
		{
			get
			{
				return this.Bar.DataMatrixFormat;
			}
			set
			{
				this.Bar.DataMatrixFormat = value;
			}
		}

		// Token: 0x17000DF1 RID: 3569
		// (get) Token: 0x060043E0 RID: 17376 RVA: 0x001F059C File Offset: 0x001EE79C
		// (set) Token: 0x060043E1 RID: 17377 RVA: 0x001F05A9 File Offset: 0x001EE7A9
		[Category("条码设置 - DataMatrix")]
		[o_oo_oOo__(3.0)]
		[DefaultValue(1.0592)]
		[MergableProperty(true)]
		[DisplayName("模组尺寸")]
		public double DataMatrixModuleSize
		{
			get
			{
				return this.Bar.DataMatrixModuleSize;
			}
			set
			{
				this.Bar.DataMatrixModuleSize = value;
			}
		}

		// Token: 0x17000DF2 RID: 3570
		// (get) Token: 0x060043E2 RID: 17378 RVA: 0x001F05B7 File Offset: 0x001EE7B7
		// (set) Token: 0x060043E3 RID: 17379 RVA: 0x001F05C4 File Offset: 0x001EE7C4
		[MergableProperty(true)]
		[DefaultValue(false)]
		[Category("条码设置 - DataMatrix")]
		[o_oo_oOo__(4.0)]
		[DisplayName("处理波形符")]
		public bool DataMatrixProcessTilde
		{
			get
			{
				return this.Bar.DataMatrixProcessTilde;
			}
			set
			{
				this.Bar.DataMatrixProcessTilde = value;
			}
		}

		// Token: 0x17000DF3 RID: 3571
		// (get) Token: 0x060043E4 RID: 17380 RVA: 0x001F05D2 File Offset: 0x001EE7D2
		// (set) Token: 0x060043E5 RID: 17381 RVA: 0x001F05DF File Offset: 0x001EE7DF
		[Category("条码设置 - Ean And Upc")]
		[DisplayName("附加码数")]
		[DefaultValue(0)]
		[o_oo_oOo__(1.0)]
		[MergableProperty(true)]
		public Supplement EanUpcSupplement
		{
			get
			{
				return this.Bar.EanUpcSupplement;
			}
			set
			{
				this.Bar.EanUpcSupplement = value;
			}
		}

		// Token: 0x17000DF4 RID: 3572
		// (get) Token: 0x060043E6 RID: 17382 RVA: 0x001F05ED File Offset: 0x001EE7ED
		// (set) Token: 0x060043E7 RID: 17383 RVA: 0x001F05FA File Offset: 0x001EE7FA
		[DisplayName("附加码值")]
		[DefaultValue("0")]
		[o_oo_oOo__(2.0)]
		[Category("条码设置 - Ean And Upc")]
		[MergableProperty(true)]
		public string EanUpcSupplementCode
		{
			get
			{
				return this.Bar.EanUpcSupplementCode;
			}
			set
			{
				this.Bar.EanUpcSupplementCode = value;
			}
		}

		// Token: 0x17000DF5 RID: 3573
		// (get) Token: 0x060043E8 RID: 17384 RVA: 0x001F0608 File Offset: 0x001EE808
		// (set) Token: 0x060043E9 RID: 17385 RVA: 0x001F0615 File Offset: 0x001EE815
		[Category("条码设置 - Ean And Upc")]
		[MergableProperty(true)]
		[DefaultValue(3.81)]
		[DisplayName("附加码左距")]
		[o_oo_oOo__(3.0)]
		public double EanUpcSupplementSeparation
		{
			get
			{
				return this.Bar.EanUpcSupplementSeparation;
			}
			set
			{
				this.Bar.EanUpcSupplementSeparation = value;
			}
		}

		// Token: 0x17000DF6 RID: 3574
		// (get) Token: 0x060043EA RID: 17386 RVA: 0x001F0623 File Offset: 0x001EE823
		// (set) Token: 0x060043EB RID: 17387 RVA: 0x001F0630 File Offset: 0x001EE830
		[o_oo_oOo__(4.0)]
		[MergableProperty(true)]
		[DisplayName("附加码上距")]
		[DefaultValue(3.81)]
		[Category("条码设置 - Ean And Upc")]
		public double EanUpcSupplementTopMargin
		{
			get
			{
				return this.Bar.EanUpcSupplementTopMargin;
			}
			set
			{
				this.Bar.EanUpcSupplementTopMargin = value;
			}
		}

		// Token: 0x17000DF7 RID: 3575
		// (get) Token: 0x060043EC RID: 17388 RVA: 0x001F063E File Offset: 0x001EE83E
		// (set) Token: 0x060043ED RID: 17389 RVA: 0x001F064B File Offset: 0x001EE84B
		[Category("条码设置 - Ean And Upc")]
		[o_oo_oOo__(5.0)]
		[DefaultValue(true)]
		[DisplayName("显示防护条")]
		[MergableProperty(true)]
		public bool GuardBar
		{
			get
			{
				return this.Bar.GuardBar;
			}
			set
			{
				this.Bar.GuardBar = value;
			}
		}

		// Token: 0x17000DF8 RID: 3576
		// (get) Token: 0x060043EE RID: 17390 RVA: 0x001F0659 File Offset: 0x001EE859
		// (set) Token: 0x060043EF RID: 17391 RVA: 0x001F0666 File Offset: 0x001EE866
		[DefaultValue(6.35)]
		[o_oo_oOo__(6.0)]
		[DisplayName("防护条高度")]
		[Category("条码设置 - Ean And Upc")]
		[MergableProperty(true)]
		public double GuardBarHeight
		{
			get
			{
				return this.Bar.GuardBarHeight;
			}
			set
			{
				this.Bar.GuardBarHeight = value;
			}
		}

		// Token: 0x17000DF9 RID: 3577
		// (get) Token: 0x060043F0 RID: 17392 RVA: 0x001F0674 File Offset: 0x001EE874
		// (set) Token: 0x060043F1 RID: 17393 RVA: 0x001F0681 File Offset: 0x001EE881
		[Category("条码设置 - Ean And Upc")]
		[o_oo_oOo__(7.0)]
		[MergableProperty(true)]
		[DefaultValue(0)]
		[DisplayName("编码方式")]
		public UpcE UpcESystem
		{
			get
			{
				return this.Bar.UpcESystem;
			}
			set
			{
				this.Bar.UpcESystem = value;
			}
		}

		// Token: 0x17000DFA RID: 3578
		// (get) Token: 0x060043F2 RID: 17394 RVA: 0x001F068F File Offset: 0x001EE88F
		// (set) Token: 0x060043F3 RID: 17395 RVA: 0x001F069C File Offset: 0x001EE89C
		[DefaultValue(4)]
		[Category("条码设置 - ExpandedStacked")]
		[MergableProperty(true)]
		[DisplayName("每行段数")]
		[o_oo_oOo__(1.0)]
		public int SegmentsPerRow
		{
			get
			{
				return this.Bar.SegmentsPerRow;
			}
			set
			{
				this.Bar.SegmentsPerRow = value;
			}
		}

		// Token: 0x17000DFB RID: 3579
		// (get) Token: 0x060043F4 RID: 17396 RVA: 0x001F06AA File Offset: 0x001EE8AA
		// (set) Token: 0x060043F5 RID: 17397 RVA: 0x001F06B7 File Offset: 0x001EE8B7
		[Category("条码设置 - HIBC")]
		[o_oo_oOo__(1.0)]
		[MergableProperty(true)]
		[DisplayName("格式化替换文本")]
		[DefaultValue(true)]
		public bool HibcFormatHumanReadableText
		{
			get
			{
				return this.Bar.HibcFormatHumanReadableText;
			}
			set
			{
				this.Bar.HibcFormatHumanReadableText = value;
			}
		}

		// Token: 0x17000DFC RID: 3580
		// (get) Token: 0x060043F6 RID: 17398 RVA: 0x001F06C5 File Offset: 0x001EE8C5
		// (set) Token: 0x060043F7 RID: 17399 RVA: 0x001F06D2 File Offset: 0x001EE8D2
		[o_oo_oOo__(1.0)]
		[DisplayName("数据结构")]
		[DefaultValue(0)]
		[Category("条码设置 - ISBT")]
		[MergableProperty(true)]
		public Isbt128DataStructure Isbt128DataStructure
		{
			get
			{
				return this.Bar.Isbt128DataStructure;
			}
			set
			{
				this.Bar.Isbt128DataStructure = value;
			}
		}

		// Token: 0x17000DFD RID: 3581
		// (get) Token: 0x060043F8 RID: 17400 RVA: 0x001F06E0 File Offset: 0x001EE8E0
		// (set) Token: 0x060043F9 RID: 17401 RVA: 0x001F06ED File Offset: 0x001EE8ED
		[DefaultValue(4)]
		[Category("条码设置 - MaxiCode")]
		[o_oo_oOo__(1.0)]
		[MergableProperty(true)]
		[DisplayName("编码模式")]
		public MaxiCodeModes MaxiCodeMode
		{
			get
			{
				return this.Bar.MaxiCodeMode;
			}
			set
			{
				this.Bar.MaxiCodeMode = value;
			}
		}

		// Token: 0x17000DFE RID: 3582
		// (get) Token: 0x060043FA RID: 17402 RVA: 0x001F06FB File Offset: 0x001EE8FB
		// (set) Token: 0x060043FB RID: 17403 RVA: 0x001F0708 File Offset: 0x001EE908
		[DisplayName("模式字符数量")]
		[o_oo_oOo__(2.0)]
		[DefaultValue(1)]
		[Category("条码设置 - MaxiCode")]
		[MergableProperty(true)]
		public int MaxiCodeSymbolCount
		{
			get
			{
				return this.Bar.MaxiCodeSymbolCount;
			}
			set
			{
				this.Bar.MaxiCodeSymbolCount = value;
			}
		}

		// Token: 0x17000DFF RID: 3583
		// (get) Token: 0x060043FC RID: 17404 RVA: 0x001F0716 File Offset: 0x001EE916
		// (set) Token: 0x060043FD RID: 17405 RVA: 0x001F0723 File Offset: 0x001EE923
		[o_oo_oOo__(3.0)]
		[DefaultValue(1)]
		[Category("条码设置 - MaxiCode")]
		[MergableProperty(true)]
		[DisplayName("模式字符位置")]
		public int MaxiCodeSymbolIndex
		{
			get
			{
				return this.Bar.MaxiCodeSymbolIndex;
			}
			set
			{
				this.Bar.MaxiCodeSymbolIndex = value;
			}
		}

		// Token: 0x17000E00 RID: 3584
		// (get) Token: 0x060043FE RID: 17406 RVA: 0x001F0731 File Offset: 0x001EE931
		// (set) Token: 0x060043FF RID: 17407 RVA: 0x001F073E File Offset: 0x001EE93E
		[Category("条码设置 - MaxiCode")]
		[o_oo_oOo__(4.0)]
		[DisplayName("处理波浪符")]
		[MergableProperty(true)]
		[DefaultValue(false)]
		public bool MaxiCodeProcessTilde
		{
			get
			{
				return this.Bar.MaxiCodeProcessTilde;
			}
			set
			{
				this.Bar.MaxiCodeProcessTilde = value;
			}
		}

		// Token: 0x17000E01 RID: 3585
		// (get) Token: 0x06004400 RID: 17408 RVA: 0x001F074C File Offset: 0x001EE94C
		// (set) Token: 0x06004401 RID: 17409 RVA: 0x001F0759 File Offset: 0x001EE959
		[DisplayName("校验模式")]
		[o_oo_oOo__(1.0)]
		[Category("条码设置 - MSI")]
		[MergableProperty(true)]
		[DefaultValue(0)]
		public MsiChecksum MsiChecksum
		{
			get
			{
				return this.Bar.MsiChecksum;
			}
			set
			{
				this.Bar.MsiChecksum = value;
			}
		}

		// Token: 0x17000E02 RID: 3586
		// (get) Token: 0x06004402 RID: 17410 RVA: 0x001F0767 File Offset: 0x001EE967
		// (set) Token: 0x06004403 RID: 17411 RVA: 0x001F0774 File Offset: 0x001EE974
		[o_oo_oOo__(1.0)]
		[DefaultValue(0)]
		[Category("条码设置 - PDF417")]
		[MergableProperty(true)]
		[DisplayName("编码类型")]
		public Pdf417CompactionType Pdf417CompactionType
		{
			get
			{
				return this.Bar.Pdf417CompactionType;
			}
			set
			{
				this.Bar.Pdf417CompactionType = value;
			}
		}

		// Token: 0x17000E03 RID: 3587
		// (get) Token: 0x06004404 RID: 17412 RVA: 0x001F0782 File Offset: 0x001EE982
		// (set) Token: 0x06004405 RID: 17413 RVA: 0x001F078F File Offset: 0x001EE98F
		[DisplayName("编码版号")]
		[o_oo_oOo__(2.0)]
		[DefaultValue(0)]
		[Category("条码设置 - PDF417")]
		[MergableProperty(true)]
		public MicroPdf417Version MicroPdf417Version
		{
			get
			{
				return this.Bar.MicroPdf417Version;
			}
			set
			{
				this.Bar.MicroPdf417Version = value;
			}
		}

		// Token: 0x17000E04 RID: 3588
		// (get) Token: 0x06004406 RID: 17414 RVA: 0x001F079D File Offset: 0x001EE99D
		// (set) Token: 0x06004407 RID: 17415 RVA: 0x001F07AA File Offset: 0x001EE9AA
		[o_oo_oOo__(2.1)]
		[DefaultValue(2)]
		[Category("条码设置 - PDF417")]
		[MergableProperty(true)]
		[DisplayName("容错级别")]
		public Pdf417ErrorCorrection Pdf417ErrorCorrectionLevel
		{
			get
			{
				return this.Bar.Pdf417ErrorCorrectionLevel;
			}
			set
			{
				this.Bar.Pdf417ErrorCorrectionLevel = value;
			}
		}

		// Token: 0x17000E05 RID: 3589
		// (get) Token: 0x06004408 RID: 17416 RVA: 0x001F07B8 File Offset: 0x001EE9B8
		// (set) Token: 0x06004409 RID: 17417 RVA: 0x001F07C5 File Offset: 0x001EE9C5
		[MergableProperty(true)]
		[Category("条码设置 - PDF417")]
		[DisplayName("高度比例")]
		[o_oo_oOo__(3.0)]
		[DefaultValue(0)]
		public double Pdf417AspectRatio
		{
			get
			{
				return this.Bar.Pdf417AspectRatio;
			}
			set
			{
				this.Bar.Pdf417AspectRatio = value;
			}
		}

		// Token: 0x17000E06 RID: 3590
		// (get) Token: 0x0600440A RID: 17418 RVA: 0x001F07D3 File Offset: 0x001EE9D3
		// (set) Token: 0x0600440B RID: 17419 RVA: 0x001F07E0 File Offset: 0x001EE9E0
		[o_oo_oOo__(4.0)]
		[DisplayName("列数")]
		[DefaultValue(0)]
		[Category("条码设置 - PDF417")]
		[MergableProperty(true)]
		public int Pdf417Columns
		{
			get
			{
				return this.Bar.Pdf417Columns;
			}
			set
			{
				this.Bar.Pdf417Columns = value;
			}
		}

		// Token: 0x17000E07 RID: 3591
		// (get) Token: 0x0600440C RID: 17420 RVA: 0x001F07EE File Offset: 0x001EE9EE
		// (set) Token: 0x0600440D RID: 17421 RVA: 0x001F07FB File Offset: 0x001EE9FB
		[MergableProperty(true)]
		[DisplayName("行数")]
		[DefaultValue(0)]
		[o_oo_oOo__(5.0)]
		[Category("条码设置 - PDF417")]
		public int Pdf417Rows
		{
			get
			{
				return this.Bar.Pdf417Rows;
			}
			set
			{
				this.Bar.Pdf417Rows = value;
			}
		}

		// Token: 0x17000E08 RID: 3592
		// (get) Token: 0x0600440E RID: 17422 RVA: 0x001F0809 File Offset: 0x001EEA09
		// (set) Token: 0x0600440F RID: 17423 RVA: 0x001F0816 File Offset: 0x001EEA16
		[o_oo_oOo__(6.0)]
		[DisplayName("右侧截断")]
		[DefaultValue(false)]
		[Category("条码设置 - PDF417")]
		[MergableProperty(true)]
		public bool Pdf417Truncated
		{
			get
			{
				return this.Bar.Pdf417Truncated;
			}
			set
			{
				this.Bar.Pdf417Truncated = value;
			}
		}

		// Token: 0x17000E09 RID: 3593
		// (get) Token: 0x06004410 RID: 17424 RVA: 0x001F0824 File Offset: 0x001EEA24
		// (set) Token: 0x06004411 RID: 17425 RVA: 0x001F0831 File Offset: 0x001EEA31
		[o_oo_oOo__(7.0)]
		[DefaultValue("000")]
		[Category("条码设置 - PDF417")]
		[MergableProperty(true)]
		[DisplayName("文件ID")]
		public string Pdf417FileId
		{
			get
			{
				return this.Bar.Pdf417FileId;
			}
			set
			{
				this.Bar.Pdf417FileId = value;
			}
		}

		// Token: 0x17000E0A RID: 3594
		// (get) Token: 0x06004412 RID: 17426 RVA: 0x001F083F File Offset: 0x001EEA3F
		// (set) Token: 0x06004413 RID: 17427 RVA: 0x001F084C File Offset: 0x001EEA4C
		[MergableProperty(true)]
		[o_oo_oOo__(8.0)]
		[Category("条码设置 - PDF417")]
		[DefaultValue(0)]
		[DisplayName("分段总数")]
		public int Pdf417SegmentCount
		{
			get
			{
				return this.Bar.Pdf417SegmentCount;
			}
			set
			{
				this.Bar.Pdf417SegmentCount = value;
			}
		}

		// Token: 0x17000E0B RID: 3595
		// (get) Token: 0x06004414 RID: 17428 RVA: 0x001F085A File Offset: 0x001EEA5A
		// (set) Token: 0x06004415 RID: 17429 RVA: 0x001F0867 File Offset: 0x001EEA67
		[DisplayName("分段位置")]
		[DefaultValue(0)]
		[Category("条码设置 - PDF417")]
		[o_oo_oOo__(9.0)]
		[MergableProperty(true)]
		public int Pdf417SegmentIndex
		{
			get
			{
				return this.Bar.Pdf417SegmentIndex;
			}
			set
			{
				this.Bar.Pdf417SegmentIndex = value;
			}
		}

		// Token: 0x17000E0C RID: 3596
		// (get) Token: 0x06004416 RID: 17430 RVA: 0x001F0875 File Offset: 0x001EEA75
		// (set) Token: 0x06004417 RID: 17431 RVA: 0x001F0882 File Offset: 0x001EEA82
		[MergableProperty(true)]
		[Category("条码设置 - Pharmacode")]
		[o_oo_oOo__(1.0)]
		[DisplayName("条间距")]
		[DefaultValue(1.0592)]
		public double PharmacodeBarsSpacing
		{
			get
			{
				return this.Bar.PharmacodeBarsSpacing;
			}
			set
			{
				this.Bar.PharmacodeBarsSpacing = value;
			}
		}

		// Token: 0x17000E0D RID: 3597
		// (get) Token: 0x06004418 RID: 17432 RVA: 0x001F0890 File Offset: 0x001EEA90
		// (set) Token: 0x06004419 RID: 17433 RVA: 0x001F089D File Offset: 0x001EEA9D
		[o_oo_oOo__(2.0)]
		[DisplayName("宽条尺寸")]
		[DefaultValue(1.5875)]
		[Category("条码设置 - Pharmacode")]
		[MergableProperty(true)]
		public double PharmacodeThickBarWidth
		{
			get
			{
				return this.Bar.PharmacodeThickBarWidth;
			}
			set
			{
				this.Bar.PharmacodeThickBarWidth = value;
			}
		}

		// Token: 0x17000E0E RID: 3598
		// (get) Token: 0x0600441A RID: 17434 RVA: 0x001F08AB File Offset: 0x001EEAAB
		// (set) Token: 0x0600441B RID: 17435 RVA: 0x001F08B8 File Offset: 0x001EEAB8
		[DefaultValue(0.5283)]
		[DisplayName("窄条尺寸")]
		[o_oo_oOo__(3.0)]
		[MergableProperty(true)]
		[Category("条码设置 - Pharmacode")]
		public double PharmacodeThinBarWidth
		{
			get
			{
				return this.Bar.PharmacodeThinBarWidth;
			}
			set
			{
				this.Bar.PharmacodeThinBarWidth = value;
			}
		}

		// Token: 0x17000E0F RID: 3599
		// (get) Token: 0x0600441C RID: 17436 RVA: 0x001F08C6 File Offset: 0x001EEAC6
		// (set) Token: 0x0600441D RID: 17437 RVA: 0x001F08D3 File Offset: 0x001EEAD3
		[DefaultValue(5.0)]
		[Category("条码设置 - Planet")]
		[o_oo_oOo__(1.0)]
		[DisplayName("短条高度")]
		[MergableProperty(true)]
		public double PlanetHeightShortBar
		{
			get
			{
				return this.Bar.PlanetHeightShortBar;
			}
			set
			{
				this.Bar.PlanetHeightShortBar = value;
			}
		}

		// Token: 0x17000E10 RID: 3600
		// (get) Token: 0x0600441E RID: 17438 RVA: 0x001F08E1 File Offset: 0x001EEAE1
		// (set) Token: 0x0600441F RID: 17439 RVA: 0x001F08EE File Offset: 0x001EEAEE
		[o_oo_oOo__(2.0)]
		[DefaultValue(10.0)]
		[Category("条码设置 - Planet")]
		[MergableProperty(true)]
		[DisplayName("长条高度")]
		public double PlanetHeightTallBar
		{
			get
			{
				return this.Bar.PlanetHeightTallBar;
			}
			set
			{
				this.Bar.PlanetHeightTallBar = value;
			}
		}

		// Token: 0x17000E11 RID: 3601
		// (get) Token: 0x06004420 RID: 17440 RVA: 0x001F08FC File Offset: 0x001EEAFC
		// (set) Token: 0x06004421 RID: 17441 RVA: 0x001F0909 File Offset: 0x001EEB09
		[Category("条码设置 - Postal 4-State")]
		[MergableProperty(true)]
		[o_oo_oOo__(1.0)]
		[DisplayName("起止标记")]
		[DefaultValue(true)]
		public bool Postal4StateAddStartStopChar
		{
			get
			{
				return this.Bar.Postal4StateAddStartStopChar;
			}
			set
			{
				this.Bar.Postal4StateAddStartStopChar = value;
			}
		}

		// Token: 0x17000E12 RID: 3602
		// (get) Token: 0x06004422 RID: 17442 RVA: 0x001F0917 File Offset: 0x001EEB17
		// (set) Token: 0x06004423 RID: 17443 RVA: 0x001F0924 File Offset: 0x001EEB24
		[DefaultValue(0.795)]
		[Category("条码设置 - Postal 4-State")]
		[o_oo_oOo__(2.0)]
		[MergableProperty(true)]
		[DisplayName("条间距")]
		public double Postal4StateBarsSpacing
		{
			get
			{
				return this.Bar.Postal4StateBarsSpacing;
			}
			set
			{
				this.Bar.Postal4StateBarsSpacing = value;
			}
		}

		// Token: 0x17000E13 RID: 3603
		// (get) Token: 0x06004424 RID: 17444 RVA: 0x001F0932 File Offset: 0x001EEB32
		// (set) Token: 0x06004425 RID: 17445 RVA: 0x001F093F File Offset: 0x001EEB3F
		[Category("条码设置 - Postal 4-State")]
		[o_oo_oOo__(3.0)]
		[MergableProperty(true)]
		[DisplayName("条高度")]
		[DefaultValue(2.032)]
		public double Postal4StateTrackerBarHeight
		{
			get
			{
				return this.Bar.Postal4StateTrackerBarHeight;
			}
			set
			{
				this.Bar.Postal4StateTrackerBarHeight = value;
			}
		}

		// Token: 0x17000E14 RID: 3604
		// (get) Token: 0x06004426 RID: 17446 RVA: 0x001F094D File Offset: 0x001EEB4D
		// (set) Token: 0x06004427 RID: 17447 RVA: 0x001F095A File Offset: 0x001EEB5A
		[o_oo_oOo__(4.0)]
		[MergableProperty(true)]
		[DisplayName("条宽度")]
		[DefaultValue(0.5283)]
		[Category("条码设置 - Postal 4-State")]
		public double Postal4StateTrackerBarWidth
		{
			get
			{
				return this.Bar.Postal4StateTrackerBarWidth;
			}
			set
			{
				this.Bar.Postal4StateTrackerBarWidth = value;
			}
		}

		// Token: 0x17000E15 RID: 3605
		// (get) Token: 0x06004428 RID: 17448 RVA: 0x001F0968 File Offset: 0x001EEB68
		// (set) Token: 0x06004429 RID: 17449 RVA: 0x001F0975 File Offset: 0x001EEB75
		[o_oo_oOo__(1.0)]
		[MergableProperty(true)]
		[DefaultValue(5.0)]
		[DisplayName("短条高度")]
		[Category("条码设置 - Postnet")]
		public double PostnetHeightShortBar
		{
			get
			{
				return this.Bar.PostnetHeightShortBar;
			}
			set
			{
				this.Bar.PostnetHeightShortBar = value;
			}
		}

		// Token: 0x17000E16 RID: 3606
		// (get) Token: 0x0600442A RID: 17450 RVA: 0x001F0983 File Offset: 0x001EEB83
		// (set) Token: 0x0600442B RID: 17451 RVA: 0x001F0990 File Offset: 0x001EEB90
		[o_oo_oOo__(2.0)]
		[Category("条码设置 - Postnet")]
		[MergableProperty(true)]
		[DisplayName("长条高度")]
		[DefaultValue(10.0)]
		public double PostnetHeightTallBar
		{
			get
			{
				return this.Bar.PostnetHeightTallBar;
			}
			set
			{
				this.Bar.PostnetHeightTallBar = value;
			}
		}

		// Token: 0x17000E17 RID: 3607
		// (get) Token: 0x0600442C RID: 17452 RVA: 0x001F099E File Offset: 0x001EEB9E
		// (set) Token: 0x0600442D RID: 17453 RVA: 0x001F09AB File Offset: 0x001EEBAB
		[DefaultValue(0)]
		[o_oo_oOo__(1.0)]
		[Category("条码设置 - QR Code")]
		[MergableProperty(true)]
		[DisplayName("编码版号")]
		public MicroQRCodeVersion MicroQRCodeVersion
		{
			get
			{
				return this.Bar.MicroQRCodeVersion;
			}
			set
			{
				this.Bar.MicroQRCodeVersion = value;
			}
		}

		// Token: 0x17000E18 RID: 3608
		// (get) Token: 0x0600442E RID: 17454 RVA: 0x001F09B9 File Offset: 0x001EEBB9
		// (set) Token: 0x0600442F RID: 17455 RVA: 0x001F09C6 File Offset: 0x001EEBC6
		[DisplayName("编码方式")]
		[DefaultValue(0)]
		[Category("条码设置 - QR Code")]
		[MergableProperty(true)]
		[o_oo_oOo__(2.0)]
		public QRCodeEncoding QRCodeEncoding
		{
			get
			{
				return this.Bar.QRCodeEncoding;
			}
			set
			{
				this.Bar.QRCodeEncoding = value;
			}
		}

		// Token: 0x17000E19 RID: 3609
		// (get) Token: 0x06004430 RID: 17456 RVA: 0x001F09D4 File Offset: 0x001EEBD4
		// (set) Token: 0x06004431 RID: 17457 RVA: 0x001F09E1 File Offset: 0x001EEBE1
		[DefaultValue(0)]
		[DisplayName("编码版号")]
		[MergableProperty(true)]
		[o_oo_oOo__(3.0)]
		[Category("条码设置 - QR Code")]
		public QRCodeVersion QRCodeVersion
		{
			get
			{
				return this.Bar.QRCodeVersion;
			}
			set
			{
				this.Bar.QRCodeVersion = value;
			}
		}

		// Token: 0x17000E1A RID: 3610
		// (get) Token: 0x06004432 RID: 17458 RVA: 0x001F09EF File Offset: 0x001EEBEF
		// (set) Token: 0x06004433 RID: 17459 RVA: 0x001F09FC File Offset: 0x001EEBFC
		[o_oo_oOo__(4.0)]
		[MergableProperty(true)]
		[DisplayName("容错级别")]
		[DefaultValue(1)]
		[Category("条码设置 - QR Code")]
		public QRCodeErrorCorrectionLevel QRCodeErrorCorrectionLevel
		{
			get
			{
				return this.Bar.QRCodeErrorCorrectionLevel;
			}
			set
			{
				this.Bar.QRCodeErrorCorrectionLevel = value;
			}
		}

		// Token: 0x17000E1B RID: 3611
		// (get) Token: 0x06004434 RID: 17460 RVA: 0x001F0A0A File Offset: 0x001EEC0A
		// (set) Token: 0x06004435 RID: 17461 RVA: 0x001F0A17 File Offset: 0x001EEC17
		[o_oo_oOo__(5.0)]
		[MergableProperty(true)]
		[DisplayName("字符编码")]
		[DefaultValue("gb2312")]
		[Category("条码设置 - QR Code")]
		[TypeConverter(typeof(O0O0o))]
		public string QRCodeByteEncodingName
		{
			get
			{
				return this.Bar.QRCodeByteEncodingName;
			}
			set
			{
				this.Bar.QRCodeByteEncodingName = value;
			}
		}

		// Token: 0x17000E1C RID: 3612
		// (get) Token: 0x06004436 RID: 17462 RVA: 0x001F0A25 File Offset: 0x001EEC25
		// (set) Token: 0x06004437 RID: 17463 RVA: 0x001F0A32 File Offset: 0x001EEC32
		[DisplayName("模组尺寸")]
		[DefaultValue(1.0592)]
		[o_oo_oOo__(7.0)]
		[Category("条码设置 - QR Code")]
		[MergableProperty(true)]
		public double QRCodeModuleSize
		{
			get
			{
				return this.Bar.QRCodeModuleSize;
			}
			set
			{
				this.Bar.QRCodeModuleSize = value;
			}
		}

		// Token: 0x17000E1D RID: 3613
		// (get) Token: 0x06004438 RID: 17464 RVA: 0x001F0A40 File Offset: 0x001EEC40
		// (set) Token: 0x06004439 RID: 17465 RVA: 0x001F0A4D File Offset: 0x001EEC4D
		[Category("条码设置 - Telepen")]
		[MergableProperty(true)]
		[o_oo_oOo__(1.0)]
		[DisplayName("编码方式")]
		[DefaultValue(0)]
		public TelepenEncoding TelepenEncoding
		{
			get
			{
				return this.Bar.TelepenEncoding;
			}
			set
			{
				this.Bar.TelepenEncoding = value;
			}
		}

		// Token: 0x17000E1E RID: 3614
		// (get) Token: 0x0600443A RID: 17466 RVA: 0x001F0A5B File Offset: 0x001EEC5B
		// (set) Token: 0x0600443B RID: 17467 RVA: 0x001F0A68 File Offset: 0x001EEC68
		[Category("条码设置 - USPS FIM")]
		[DefaultValue(0)]
		[DisplayName("编码方式")]
		[MergableProperty(true)]
		[o_oo_oOo__(1.0)]
		public FIM UspsFimPattern
		{
			get
			{
				return this.Bar.UspsFimPattern;
			}
			set
			{
				this.Bar.UspsFimPattern = value;
			}
		}

		// Token: 0x17000E1F RID: 3615
		// (get) Token: 0x0600443C RID: 17468 RVA: 0x001F0A76 File Offset: 0x001EEC76
		// (set) Token: 0x0600443D RID: 17469 RVA: 0x001F0A83 File Offset: 0x001EEC83
		[o_oo_oOo__(1.0)]
		[DefaultValue(10)]
		[MergableProperty(true)]
		[Category("条码设置 - USPS Horizontal Bars")]
		public int UspsHorizontalBarsCount
		{
			get
			{
				return this.Bar.UspsHorizontalBarsCount;
			}
			set
			{
				this.Bar.UspsHorizontalBarsCount = value;
			}
		}

		// Token: 0x04001BC8 RID: 7112
		[CompilerGenerated]
		[AccessedThroughProperty("Bar")]
		private O_00_0 <<EMPTY_NAME>>;

		// Token: 0x04001BC9 RID: 7113
		private string <<EMPTY_NAME>>;

		// Token: 0x04001BCA RID: 7114
		private string <<EMPTY_NAME>>;

		// Token: 0x04001BCB RID: 7115
		private string <<EMPTY_NAME>>;
	}
}
