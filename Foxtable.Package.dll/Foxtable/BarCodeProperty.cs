using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Design;
using System.Runtime.CompilerServices;
using Microsoft.VisualBasic.CompilerServices;
using Neodynamic.WinControls.BarcodeProfessional;

namespace Foxtable
{
	// Token: 0x020003F8 RID: 1016
	internal class BarCodeProperty : ControlPropertyBase
	{
		// Token: 0x17000DC6 RID: 3526
		// (get) Token: 0x060040E4 RID: 16612 RVA: 0x001C0480 File Offset: 0x001BE680
		// (set) Token: 0x060040E5 RID: 16613 RVA: 0x001C0488 File Offset: 0x001BE688
		private virtual O_00_0 Bar { get; [MethodImpl(MethodImplOptions.Synchronized)] set; }

		// Token: 0x060040E6 RID: 16614 RVA: 0x001C0491 File Offset: 0x001BE691
		public BarCodeProperty(ControlHolder A_0) : base(A_0)
		{
			this.Bar = (O_00_0)A_0.ChildControl;
		}

		// Token: 0x17000DC7 RID: 3527
		// (get) Token: 0x060040E7 RID: 16615 RVA: 0x001C04AB File Offset: 0x001BE6AB
		// (set) Token: 0x060040E8 RID: 16616 RVA: 0x001C04B3 File Offset: 0x001BE6B3
		[Category("数据绑定")]
		[DefaultValue("")]
		[o_oo_oOo__(1.0)]
		[Editor(typeof(O000OO0__), typeof(UITypeEditor))]
		[MergableProperty(true)]
		[DisplayName("条码内容")]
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

		// Token: 0x17000DC8 RID: 3528
		// (get) Token: 0x060040E9 RID: 16617 RVA: 0x001C04BC File Offset: 0x001BE6BC
		// (set) Token: 0x060040EA RID: 16618 RVA: 0x001C04C4 File Offset: 0x001BE6C4
		[DisplayName("替换文本")]
		[DefaultValue("")]
		[Editor(typeof(O000OO0__), typeof(UITypeEditor))]
		[o_oo_oOo__(2.0)]
		[Category("数据绑定")]
		[MergableProperty(true)]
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

		// Token: 0x17000DC9 RID: 3529
		// (get) Token: 0x060040EB RID: 16619 RVA: 0x001C04CD File Offset: 0x001BE6CD
		// (set) Token: 0x060040EC RID: 16620 RVA: 0x001C04D5 File Offset: 0x001BE6D5
		[o_oo_oOo__(3.0)]
		[DefaultValue("")]
		[Editor(typeof(O000OO0__), typeof(UITypeEditor))]
		[Category("数据绑定")]
		[MergableProperty(true)]
		[DisplayName("说明文本")]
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

		// Token: 0x17000DCA RID: 3530
		// (get) Token: 0x060040ED RID: 16621 RVA: 0x001C04DE File Offset: 0x001BE6DE
		// (set) Token: 0x060040EE RID: 16622 RVA: 0x001C04EB File Offset: 0x001BE6EB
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

		// Token: 0x17000DCB RID: 3531
		// (get) Token: 0x060040EF RID: 16623 RVA: 0x001C04F9 File Offset: 0x001BE6F9
		// (set) Token: 0x060040F0 RID: 16624 RVA: 0x001C051A File Offset: 0x001BE71A
		[Category("条码设置")]
		[ooOO_0o__oO(true)]
		[DisplayName("条码类型")]
		[TypeConverter(typeof(o00o_O_))]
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

		// Token: 0x17000DCC RID: 3532
		// (get) Token: 0x060040F1 RID: 16625 RVA: 0x001C053C File Offset: 0x001BE73C
		// (set) Token: 0x060040F2 RID: 16626 RVA: 0x001C0549 File Offset: 0x001BE749
		[o_oo_oOo__(2.0)]
		[DisplayName("条码内容")]
		[Category("条码设置")]
		[MergableProperty(true)]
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

		// Token: 0x17000DCD RID: 3533
		// (get) Token: 0x060040F3 RID: 16627 RVA: 0x001C0557 File Offset: 0x001BE757
		// (set) Token: 0x060040F4 RID: 16628 RVA: 0x001C0564 File Offset: 0x001BE764
		[Category("条码设置")]
		[o_oo_oOo__(3.0)]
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

		// Token: 0x17000DCE RID: 3534
		// (get) Token: 0x060040F5 RID: 16629 RVA: 0x001C0572 File Offset: 0x001BE772
		// (set) Token: 0x060040F6 RID: 16630 RVA: 0x001C057F File Offset: 0x001BE77F
		[Category("条码设置")]
		[DisplayName("宽窄比例")]
		[DefaultValue(2.0)]
		[o_oo_oOo__(4.0)]
		[MergableProperty(true)]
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

		// Token: 0x17000DCF RID: 3535
		// (get) Token: 0x060040F7 RID: 16631 RVA: 0x001C058D File Offset: 0x001BE78D
		// (set) Token: 0x060040F8 RID: 16632 RVA: 0x001C059A File Offset: 0x001BE79A
		[MergableProperty(true)]
		[o_oo_oOo__(5.0)]
		[DisplayName("条码高度")]
		[DefaultValue(5.08)]
		[Category("条码设置")]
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

		// Token: 0x17000DD0 RID: 3536
		// (get) Token: 0x060040F9 RID: 16633 RVA: 0x001C05A8 File Offset: 0x001BE7A8
		// (set) Token: 0x060040FA RID: 16634 RVA: 0x001C05B5 File Offset: 0x001BE7B5
		[MergableProperty(true)]
		[o_oo_oOo__(5.1)]
		[Category("条码设置")]
		[DisplayName("静区宽度")]
		[DefaultValue(0)]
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

		// Token: 0x17000DD1 RID: 3537
		// (get) Token: 0x060040FB RID: 16635 RVA: 0x001C05C3 File Offset: 0x001BE7C3
		// (set) Token: 0x060040FC RID: 16636 RVA: 0x001C05D0 File Offset: 0x001BE7D0
		[o_oo_oOo__(6.0)]
		[DefaultValue(0)]
		[Category("条码设置")]
		[MergableProperty(true)]
		[DisplayName("旋转角度")]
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

		// Token: 0x17000DD2 RID: 3538
		// (get) Token: 0x060040FD RID: 16637 RVA: 0x001C05DE File Offset: 0x001BE7DE
		// (set) Token: 0x060040FE RID: 16638 RVA: 0x001C05EB File Offset: 0x001BE7EB
		[DefaultValue(true)]
		[MergableProperty(true)]
		[o_oo_oOo__(7.0)]
		[Category("条码设置")]
		[DisplayName("增加校验")]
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

		// Token: 0x17000DD3 RID: 3539
		// (get) Token: 0x060040FF RID: 16639 RVA: 0x001C05F9 File Offset: 0x001BE7F9
		// (set) Token: 0x06004100 RID: 16640 RVA: 0x001C0606 File Offset: 0x001BE806
		[MergableProperty(true)]
		[DisplayName("保护框")]
		[DefaultValue(0)]
		[Category("条码设置")]
		[o_oo_oOo__(8.0)]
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

		// Token: 0x17000DD4 RID: 3540
		// (get) Token: 0x06004101 RID: 16641 RVA: 0x001C0614 File Offset: 0x001BE814
		// (set) Token: 0x06004102 RID: 16642 RVA: 0x001C0621 File Offset: 0x001BE821
		[DefaultValue(1.27)]
		[o_oo_oOo__(9.0)]
		[Category("条码设置")]
		[MergableProperty(true)]
		[DisplayName("保护框宽度")]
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

		// Token: 0x17000DD5 RID: 3541
		// (get) Token: 0x06004103 RID: 16643 RVA: 0x001C062F File Offset: 0x001BE82F
		// (set) Token: 0x06004104 RID: 16644 RVA: 0x001C063C File Offset: 0x001BE83C
		[DisplayName("显示文本")]
		[DefaultValue(true)]
		[o_oo_oOo__(1.0)]
		[Category("条码设置 - 文本")]
		[MergableProperty(true)]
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

		// Token: 0x17000DD6 RID: 3542
		// (get) Token: 0x06004105 RID: 16645 RVA: 0x001C064A File Offset: 0x001BE84A
		// (set) Token: 0x06004106 RID: 16646 RVA: 0x001C0657 File Offset: 0x001BE857
		[o_oo_oOo__(2.0)]
		[DefaultValue(true)]
		[Category("条码设置 - 文本")]
		[MergableProperty(true)]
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

		// Token: 0x17000DD7 RID: 3543
		// (get) Token: 0x06004107 RID: 16647 RVA: 0x001C0665 File Offset: 0x001BE865
		// (set) Token: 0x06004108 RID: 16648 RVA: 0x001C0672 File Offset: 0x001BE872
		[DefaultValue(true)]
		[o_oo_oOo__(3.0)]
		[MergableProperty(true)]
		[Category("条码设置 - 文本")]
		[DisplayName("显示起止符")]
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

		// Token: 0x17000DD8 RID: 3544
		// (get) Token: 0x06004109 RID: 16649 RVA: 0x001C0680 File Offset: 0x001BE880
		// (set) Token: 0x0600410A RID: 16650 RVA: 0x001C068D File Offset: 0x001BE88D
		[Category("条码设置 - 文本")]
		[MergableProperty(true)]
		[o_oo_oOo__(4.0)]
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

		// Token: 0x17000DD9 RID: 3545
		// (get) Token: 0x0600410B RID: 16651 RVA: 0x001C069B File Offset: 0x001BE89B
		// (set) Token: 0x0600410C RID: 16652 RVA: 0x001C06A8 File Offset: 0x001BE8A8
		[o_oo_oOo__(5.0)]
		[MergableProperty(true)]
		[Category("条码设置 - 文本")]
		[DisplayName("文本位置")]
		[DefaultValue(4)]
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

		// Token: 0x17000DDA RID: 3546
		// (get) Token: 0x0600410D RID: 16653 RVA: 0x001C06B6 File Offset: 0x001BE8B6
		// (set) Token: 0x0600410E RID: 16654 RVA: 0x001C06C3 File Offset: 0x001BE8C3
		[o_oo_oOo__(6.0)]
		[DisplayName("说明文本")]
		[DefaultValue("")]
		[Category("条码设置 - 文本")]
		[MergableProperty(true)]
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

		// Token: 0x17000DDB RID: 3547
		// (get) Token: 0x0600410F RID: 16655 RVA: 0x001C06D1 File Offset: 0x001BE8D1
		// (set) Token: 0x06004110 RID: 16656 RVA: 0x001C06DE File Offset: 0x001BE8DE
		[Category("条码设置 - 文本")]
		[DefaultValue(0)]
		[o_oo_oOo__(7.0)]
		[MergableProperty(true)]
		[DisplayName("说明位置")]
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

		// Token: 0x17000DDC RID: 3548
		// (get) Token: 0x06004111 RID: 16657 RVA: 0x001C06EC File Offset: 0x001BE8EC
		// (set) Token: 0x06004112 RID: 16658 RVA: 0x001C06F9 File Offset: 0x001BE8F9
		[MergableProperty(true)]
		[DefaultValue(0)]
		[Category("条码设置 - 文本")]
		[DisplayName("上文本间距")]
		[o_oo_oOo__(8.0)]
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

		// Token: 0x17000DDD RID: 3549
		// (get) Token: 0x06004113 RID: 16659 RVA: 0x001C0707 File Offset: 0x001BE907
		// (set) Token: 0x06004114 RID: 16660 RVA: 0x001C0714 File Offset: 0x001BE914
		[DefaultValue(0)]
		[o_oo_oOo__(9.0)]
		[DisplayName("下文本间距")]
		[Category("条码设置 - 文本")]
		[MergableProperty(true)]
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

		// Token: 0x17000DDE RID: 3550
		// (get) Token: 0x06004115 RID: 16661 RVA: 0x001C0722 File Offset: 0x001BE922
		// (set) Token: 0x06004116 RID: 16662 RVA: 0x001C072F File Offset: 0x001BE92F
		[o_oo_oOo__(10.0)]
		[DefaultValue("宋体,9")]
		[Category("条码设置 - 文本")]
		[MergableProperty(true)]
		[DisplayName("文本字体")]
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

		// Token: 0x17000DDF RID: 3551
		// (get) Token: 0x06004117 RID: 16663 RVA: 0x001C0747 File Offset: 0x001BE947
		// (set) Token: 0x06004118 RID: 16664 RVA: 0x001C0754 File Offset: 0x001BE954
		[o_oo_oOo__(11.0)]
		[Category("条码设置 - 文本")]
		[MergableProperty(true)]
		[DisplayName("文本颜色")]
		[DefaultValue(-16777216)]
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

		// Token: 0x17000DE0 RID: 3552
		// (get) Token: 0x06004119 RID: 16665 RVA: 0x001C0762 File Offset: 0x001BE962
		// (set) Token: 0x0600411A RID: 16666 RVA: 0x001C076F File Offset: 0x001BE96F
		[MergableProperty(true)]
		[o_oo_oOo__(12.0)]
		[DisplayName("说明字体")]
		[Category("条码设置 - 文本")]
		[DefaultValue("宋体,9")]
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

		// Token: 0x17000DE1 RID: 3553
		// (get) Token: 0x0600411B RID: 16667 RVA: 0x001C0787 File Offset: 0x001BE987
		// (set) Token: 0x0600411C RID: 16668 RVA: 0x001C0794 File Offset: 0x001BE994
		[o_oo_oOo__(13.0)]
		[DisplayName("说明颜色")]
		[DefaultValue(-16777216)]
		[Category("条码设置 - 文本")]
		[MergableProperty(true)]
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

		// Token: 0x17000DE2 RID: 3554
		// (get) Token: 0x0600411D RID: 16669 RVA: 0x001C07A2 File Offset: 0x001BE9A2
		// (set) Token: 0x0600411E RID: 16670 RVA: 0x001C07AF File Offset: 0x001BE9AF
		[MergableProperty(true)]
		[o_oo_oOo__(1.0)]
		[DisplayName("编码格式")]
		[DefaultValue(0)]
		[Category("条码设置 - AztecCode")]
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

		// Token: 0x17000DE3 RID: 3555
		// (get) Token: 0x0600411F RID: 16671 RVA: 0x001C07BD File Offset: 0x001BE9BD
		// (set) Token: 0x06004120 RID: 16672 RVA: 0x001C07CA File Offset: 0x001BE9CA
		[DefaultValue(1.0592)]
		[MergableProperty(true)]
		[Category("条码设置 - AztecCode")]
		[o_oo_oOo__(2.0)]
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

		// Token: 0x17000DE4 RID: 3556
		// (get) Token: 0x06004121 RID: 16673 RVA: 0x001C07D8 File Offset: 0x001BE9D8
		// (set) Token: 0x06004122 RID: 16674 RVA: 0x001C07E5 File Offset: 0x001BE9E5
		[Category("条码设置 - AztecCode")]
		[o_oo_oOo__(3.0)]
		[MergableProperty(true)]
		[DisplayName("容错比例")]
		[DefaultValue(23)]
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

		// Token: 0x17000DE5 RID: 3557
		// (get) Token: 0x06004123 RID: 16675 RVA: 0x001C07F3 File Offset: 0x001BE9F3
		// (set) Token: 0x06004124 RID: 16676 RVA: 0x001C0800 File Offset: 0x001BEA00
		[MergableProperty(true)]
		[DefaultValue(-1)]
		[Category("条码设置 - AztecCode")]
		[o_oo_oOo__(4.0)]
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

		// Token: 0x17000DE6 RID: 3558
		// (get) Token: 0x06004125 RID: 16677 RVA: 0x001C080E File Offset: 0x001BEA0E
		// (set) Token: 0x06004126 RID: 16678 RVA: 0x001C081B File Offset: 0x001BEA1B
		[MergableProperty(true)]
		[o_oo_oOo__(1.0)]
		[DisplayName("起始字符")]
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

		// Token: 0x17000DE7 RID: 3559
		// (get) Token: 0x06004127 RID: 16679 RVA: 0x001C0829 File Offset: 0x001BEA29
		// (set) Token: 0x06004128 RID: 16680 RVA: 0x001C0836 File Offset: 0x001BEA36
		[DefaultValue(0)]
		[DisplayName("结束字符")]
		[MergableProperty(true)]
		[o_oo_oOo__(2.0)]
		[Category("条码设置 - Codabar")]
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

		// Token: 0x17000DE8 RID: 3560
		// (get) Token: 0x06004129 RID: 16681 RVA: 0x001C0844 File Offset: 0x001BEA44
		// (set) Token: 0x0600412A RID: 16682 RVA: 0x001C0851 File Offset: 0x001BEA51
		[o_oo_oOo__(1.0)]
		[DefaultValue(0)]
		[DisplayName("字符集")]
		[MergableProperty(true)]
		[Category("条码设置 - Code128")]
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

		// Token: 0x17000DE9 RID: 3561
		// (get) Token: 0x0600412B RID: 16683 RVA: 0x001C085F File Offset: 0x001BEA5F
		// (set) Token: 0x0600412C RID: 16684 RVA: 0x001C086C File Offset: 0x001BEA6C
		[DisplayName("编码模式")]
		[o_oo_oOo__(2.0)]
		[Category("条码设置 - Code16K")]
		[MergableProperty(true)]
		[DefaultValue(0)]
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

		// Token: 0x17000DEA RID: 3562
		// (get) Token: 0x0600412D RID: 16685 RVA: 0x001C087A File Offset: 0x001BEA7A
		// (set) Token: 0x0600412E RID: 16686 RVA: 0x001C0887 File Offset: 0x001BEA87
		[o_oo_oOo__(1.0)]
		[DefaultValue(0)]
		[Category("条码设置 - DataMatrix")]
		[MergableProperty(true)]
		[DisplayName("编码方式")]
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

		// Token: 0x17000DEB RID: 3563
		// (get) Token: 0x0600412F RID: 16687 RVA: 0x001C0895 File Offset: 0x001BEA95
		// (set) Token: 0x06004130 RID: 16688 RVA: 0x001C08A2 File Offset: 0x001BEAA2
		[DefaultValue(0)]
		[o_oo_oOo__(2.0)]
		[MergableProperty(true)]
		[Category("条码设置 - DataMatrix")]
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

		// Token: 0x17000DEC RID: 3564
		// (get) Token: 0x06004131 RID: 16689 RVA: 0x001C08B0 File Offset: 0x001BEAB0
		// (set) Token: 0x06004132 RID: 16690 RVA: 0x001C08BD File Offset: 0x001BEABD
		[Category("条码设置 - DataMatrix")]
		[MergableProperty(true)]
		[DefaultValue(1.0592)]
		[o_oo_oOo__(3.0)]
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

		// Token: 0x17000DED RID: 3565
		// (get) Token: 0x06004133 RID: 16691 RVA: 0x001C08CB File Offset: 0x001BEACB
		// (set) Token: 0x06004134 RID: 16692 RVA: 0x001C08D8 File Offset: 0x001BEAD8
		[Category("条码设置 - DataMatrix")]
		[o_oo_oOo__(4.0)]
		[DisplayName("处理波形符")]
		[DefaultValue(false)]
		[MergableProperty(true)]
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

		// Token: 0x17000DEE RID: 3566
		// (get) Token: 0x06004135 RID: 16693 RVA: 0x001C08E6 File Offset: 0x001BEAE6
		// (set) Token: 0x06004136 RID: 16694 RVA: 0x001C08F3 File Offset: 0x001BEAF3
		[Category("条码设置 - Ean And Upc")]
		[o_oo_oOo__(1.0)]
		[MergableProperty(true)]
		[DefaultValue(0)]
		[DisplayName("附加码数")]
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

		// Token: 0x17000DEF RID: 3567
		// (get) Token: 0x06004137 RID: 16695 RVA: 0x001C0901 File Offset: 0x001BEB01
		// (set) Token: 0x06004138 RID: 16696 RVA: 0x001C090E File Offset: 0x001BEB0E
		[DefaultValue("0")]
		[Category("条码设置 - Ean And Upc")]
		[MergableProperty(true)]
		[DisplayName("附加码值")]
		[o_oo_oOo__(2.0)]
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

		// Token: 0x17000DF0 RID: 3568
		// (get) Token: 0x06004139 RID: 16697 RVA: 0x001C091C File Offset: 0x001BEB1C
		// (set) Token: 0x0600413A RID: 16698 RVA: 0x001C0929 File Offset: 0x001BEB29
		[DisplayName("附加码左距")]
		[o_oo_oOo__(3.0)]
		[DefaultValue(3.81)]
		[Category("条码设置 - Ean And Upc")]
		[MergableProperty(true)]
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

		// Token: 0x17000DF1 RID: 3569
		// (get) Token: 0x0600413B RID: 16699 RVA: 0x001C0937 File Offset: 0x001BEB37
		// (set) Token: 0x0600413C RID: 16700 RVA: 0x001C0944 File Offset: 0x001BEB44
		[o_oo_oOo__(4.0)]
		[DefaultValue(3.81)]
		[Category("条码设置 - Ean And Upc")]
		[MergableProperty(true)]
		[DisplayName("附加码上距")]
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

		// Token: 0x17000DF2 RID: 3570
		// (get) Token: 0x0600413D RID: 16701 RVA: 0x001C0952 File Offset: 0x001BEB52
		// (set) Token: 0x0600413E RID: 16702 RVA: 0x001C095F File Offset: 0x001BEB5F
		[DisplayName("显示防护条")]
		[o_oo_oOo__(5.0)]
		[DefaultValue(true)]
		[Category("条码设置 - Ean And Upc")]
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

		// Token: 0x17000DF3 RID: 3571
		// (get) Token: 0x0600413F RID: 16703 RVA: 0x001C096D File Offset: 0x001BEB6D
		// (set) Token: 0x06004140 RID: 16704 RVA: 0x001C097A File Offset: 0x001BEB7A
		[DefaultValue(6.35)]
		[o_oo_oOo__(6.0)]
		[MergableProperty(true)]
		[DisplayName("防护条高度")]
		[Category("条码设置 - Ean And Upc")]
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

		// Token: 0x17000DF4 RID: 3572
		// (get) Token: 0x06004141 RID: 16705 RVA: 0x001C0988 File Offset: 0x001BEB88
		// (set) Token: 0x06004142 RID: 16706 RVA: 0x001C0995 File Offset: 0x001BEB95
		[o_oo_oOo__(7.0)]
		[MergableProperty(true)]
		[DisplayName("编码方式")]
		[DefaultValue(0)]
		[Category("条码设置 - Ean And Upc")]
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

		// Token: 0x17000DF5 RID: 3573
		// (get) Token: 0x06004143 RID: 16707 RVA: 0x001C09A3 File Offset: 0x001BEBA3
		// (set) Token: 0x06004144 RID: 16708 RVA: 0x001C09B0 File Offset: 0x001BEBB0
		[Category("条码设置 - ExpandedStacked")]
		[o_oo_oOo__(1.0)]
		[MergableProperty(true)]
		[DisplayName("每行段数")]
		[DefaultValue(4)]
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

		// Token: 0x17000DF6 RID: 3574
		// (get) Token: 0x06004145 RID: 16709 RVA: 0x001C09BE File Offset: 0x001BEBBE
		// (set) Token: 0x06004146 RID: 16710 RVA: 0x001C09CB File Offset: 0x001BEBCB
		[MergableProperty(true)]
		[o_oo_oOo__(1.0)]
		[Category("条码设置 - HIBC")]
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

		// Token: 0x17000DF7 RID: 3575
		// (get) Token: 0x06004147 RID: 16711 RVA: 0x001C09D9 File Offset: 0x001BEBD9
		// (set) Token: 0x06004148 RID: 16712 RVA: 0x001C09E6 File Offset: 0x001BEBE6
		[Category("条码设置 - ISBT")]
		[DisplayName("数据结构")]
		[o_oo_oOo__(1.0)]
		[MergableProperty(true)]
		[DefaultValue(0)]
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

		// Token: 0x17000DF8 RID: 3576
		// (get) Token: 0x06004149 RID: 16713 RVA: 0x001C09F4 File Offset: 0x001BEBF4
		// (set) Token: 0x0600414A RID: 16714 RVA: 0x001C0A01 File Offset: 0x001BEC01
		[DisplayName("编码模式")]
		[DefaultValue(4)]
		[Category("条码设置 - MaxiCode")]
		[o_oo_oOo__(1.0)]
		[MergableProperty(true)]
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

		// Token: 0x17000DF9 RID: 3577
		// (get) Token: 0x0600414B RID: 16715 RVA: 0x001C0A0F File Offset: 0x001BEC0F
		// (set) Token: 0x0600414C RID: 16716 RVA: 0x001C0A1C File Offset: 0x001BEC1C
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

		// Token: 0x17000DFA RID: 3578
		// (get) Token: 0x0600414D RID: 16717 RVA: 0x001C0A2A File Offset: 0x001BEC2A
		// (set) Token: 0x0600414E RID: 16718 RVA: 0x001C0A37 File Offset: 0x001BEC37
		[MergableProperty(true)]
		[o_oo_oOo__(3.0)]
		[Category("条码设置 - MaxiCode")]
		[DisplayName("模式字符位置")]
		[DefaultValue(1)]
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

		// Token: 0x17000DFB RID: 3579
		// (get) Token: 0x0600414F RID: 16719 RVA: 0x001C0A45 File Offset: 0x001BEC45
		// (set) Token: 0x06004150 RID: 16720 RVA: 0x001C0A52 File Offset: 0x001BEC52
		[DefaultValue(false)]
		[MergableProperty(true)]
		[DisplayName("处理波浪符")]
		[o_oo_oOo__(4.0)]
		[Category("条码设置 - MaxiCode")]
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

		// Token: 0x17000DFC RID: 3580
		// (get) Token: 0x06004151 RID: 16721 RVA: 0x001C0A60 File Offset: 0x001BEC60
		// (set) Token: 0x06004152 RID: 16722 RVA: 0x001C0A6D File Offset: 0x001BEC6D
		[Category("条码设置 - MSI")]
		[o_oo_oOo__(1.0)]
		[DisplayName("校验模式")]
		[DefaultValue(0)]
		[MergableProperty(true)]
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

		// Token: 0x17000DFD RID: 3581
		// (get) Token: 0x06004153 RID: 16723 RVA: 0x001C0A7B File Offset: 0x001BEC7B
		// (set) Token: 0x06004154 RID: 16724 RVA: 0x001C0A88 File Offset: 0x001BEC88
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

		// Token: 0x17000DFE RID: 3582
		// (get) Token: 0x06004155 RID: 16725 RVA: 0x001C0A96 File Offset: 0x001BEC96
		// (set) Token: 0x06004156 RID: 16726 RVA: 0x001C0AA3 File Offset: 0x001BECA3
		[Category("条码设置 - PDF417")]
		[o_oo_oOo__(2.0)]
		[MergableProperty(true)]
		[DefaultValue(0)]
		[DisplayName("编码版号")]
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

		// Token: 0x17000DFF RID: 3583
		// (get) Token: 0x06004157 RID: 16727 RVA: 0x001C0AB1 File Offset: 0x001BECB1
		// (set) Token: 0x06004158 RID: 16728 RVA: 0x001C0ABE File Offset: 0x001BECBE
		[DisplayName("容错级别")]
		[DefaultValue(2)]
		[Category("条码设置 - PDF417")]
		[o_oo_oOo__(2.1)]
		[MergableProperty(true)]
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

		// Token: 0x17000E00 RID: 3584
		// (get) Token: 0x06004159 RID: 16729 RVA: 0x001C0ACC File Offset: 0x001BECCC
		// (set) Token: 0x0600415A RID: 16730 RVA: 0x001C0AD9 File Offset: 0x001BECD9
		[o_oo_oOo__(3.0)]
		[DisplayName("高度比例")]
		[DefaultValue(0)]
		[Category("条码设置 - PDF417")]
		[MergableProperty(true)]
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

		// Token: 0x17000E01 RID: 3585
		// (get) Token: 0x0600415B RID: 16731 RVA: 0x001C0AE7 File Offset: 0x001BECE7
		// (set) Token: 0x0600415C RID: 16732 RVA: 0x001C0AF4 File Offset: 0x001BECF4
		[DefaultValue(0)]
		[o_oo_oOo__(4.0)]
		[DisplayName("列数")]
		[MergableProperty(true)]
		[Category("条码设置 - PDF417")]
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

		// Token: 0x17000E02 RID: 3586
		// (get) Token: 0x0600415D RID: 16733 RVA: 0x001C0B02 File Offset: 0x001BED02
		// (set) Token: 0x0600415E RID: 16734 RVA: 0x001C0B0F File Offset: 0x001BED0F
		[o_oo_oOo__(5.0)]
		[Category("条码设置 - PDF417")]
		[MergableProperty(true)]
		[DisplayName("行数")]
		[DefaultValue(0)]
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

		// Token: 0x17000E03 RID: 3587
		// (get) Token: 0x0600415F RID: 16735 RVA: 0x001C0B1D File Offset: 0x001BED1D
		// (set) Token: 0x06004160 RID: 16736 RVA: 0x001C0B2A File Offset: 0x001BED2A
		[DisplayName("右侧截断")]
		[o_oo_oOo__(6.0)]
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

		// Token: 0x17000E04 RID: 3588
		// (get) Token: 0x06004161 RID: 16737 RVA: 0x001C0B38 File Offset: 0x001BED38
		// (set) Token: 0x06004162 RID: 16738 RVA: 0x001C0B45 File Offset: 0x001BED45
		[Category("条码设置 - PDF417")]
		[o_oo_oOo__(7.0)]
		[MergableProperty(true)]
		[DefaultValue("000")]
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

		// Token: 0x17000E05 RID: 3589
		// (get) Token: 0x06004163 RID: 16739 RVA: 0x001C0B53 File Offset: 0x001BED53
		// (set) Token: 0x06004164 RID: 16740 RVA: 0x001C0B60 File Offset: 0x001BED60
		[DefaultValue(0)]
		[Category("条码设置 - PDF417")]
		[MergableProperty(true)]
		[DisplayName("分段总数")]
		[o_oo_oOo__(8.0)]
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

		// Token: 0x17000E06 RID: 3590
		// (get) Token: 0x06004165 RID: 16741 RVA: 0x001C0B6E File Offset: 0x001BED6E
		// (set) Token: 0x06004166 RID: 16742 RVA: 0x001C0B7B File Offset: 0x001BED7B
		[Category("条码设置 - PDF417")]
		[o_oo_oOo__(9.0)]
		[MergableProperty(true)]
		[DisplayName("分段位置")]
		[DefaultValue(0)]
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

		// Token: 0x17000E07 RID: 3591
		// (get) Token: 0x06004167 RID: 16743 RVA: 0x001C0B89 File Offset: 0x001BED89
		// (set) Token: 0x06004168 RID: 16744 RVA: 0x001C0B96 File Offset: 0x001BED96
		[o_oo_oOo__(1.0)]
		[DisplayName("条间距")]
		[DefaultValue(1.0592)]
		[Category("条码设置 - Pharmacode")]
		[MergableProperty(true)]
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

		// Token: 0x17000E08 RID: 3592
		// (get) Token: 0x06004169 RID: 16745 RVA: 0x001C0BA4 File Offset: 0x001BEDA4
		// (set) Token: 0x0600416A RID: 16746 RVA: 0x001C0BB1 File Offset: 0x001BEDB1
		[DefaultValue(1.5875)]
		[Category("条码设置 - Pharmacode")]
		[o_oo_oOo__(2.0)]
		[MergableProperty(true)]
		[DisplayName("宽条尺寸")]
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

		// Token: 0x17000E09 RID: 3593
		// (get) Token: 0x0600416B RID: 16747 RVA: 0x001C0BBF File Offset: 0x001BEDBF
		// (set) Token: 0x0600416C RID: 16748 RVA: 0x001C0BCC File Offset: 0x001BEDCC
		[DisplayName("窄条尺寸")]
		[o_oo_oOo__(3.0)]
		[DefaultValue(0.5283)]
		[Category("条码设置 - Pharmacode")]
		[MergableProperty(true)]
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

		// Token: 0x17000E0A RID: 3594
		// (get) Token: 0x0600416D RID: 16749 RVA: 0x001C0BDA File Offset: 0x001BEDDA
		// (set) Token: 0x0600416E RID: 16750 RVA: 0x001C0BE7 File Offset: 0x001BEDE7
		[Category("条码设置 - Planet")]
		[o_oo_oOo__(1.0)]
		[MergableProperty(true)]
		[DefaultValue(5.0)]
		[DisplayName("短条高度")]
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

		// Token: 0x17000E0B RID: 3595
		// (get) Token: 0x0600416F RID: 16751 RVA: 0x001C0BF5 File Offset: 0x001BEDF5
		// (set) Token: 0x06004170 RID: 16752 RVA: 0x001C0C02 File Offset: 0x001BEE02
		[DefaultValue(10.0)]
		[Category("条码设置 - Planet")]
		[MergableProperty(true)]
		[DisplayName("长条高度")]
		[o_oo_oOo__(2.0)]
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

		// Token: 0x17000E0C RID: 3596
		// (get) Token: 0x06004171 RID: 16753 RVA: 0x001C0C10 File Offset: 0x001BEE10
		// (set) Token: 0x06004172 RID: 16754 RVA: 0x001C0C1D File Offset: 0x001BEE1D
		[MergableProperty(true)]
		[DefaultValue(true)]
		[o_oo_oOo__(1.0)]
		[DisplayName("起止标记")]
		[Category("条码设置 - Postal 4-State")]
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

		// Token: 0x17000E0D RID: 3597
		// (get) Token: 0x06004173 RID: 16755 RVA: 0x001C0C2B File Offset: 0x001BEE2B
		// (set) Token: 0x06004174 RID: 16756 RVA: 0x001C0C38 File Offset: 0x001BEE38
		[Category("条码设置 - Postal 4-State")]
		[MergableProperty(true)]
		[DisplayName("条间距")]
		[DefaultValue(0.795)]
		[o_oo_oOo__(2.0)]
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

		// Token: 0x17000E0E RID: 3598
		// (get) Token: 0x06004175 RID: 16757 RVA: 0x001C0C46 File Offset: 0x001BEE46
		// (set) Token: 0x06004176 RID: 16758 RVA: 0x001C0C53 File Offset: 0x001BEE53
		[DefaultValue(2.032)]
		[o_oo_oOo__(3.0)]
		[Category("条码设置 - Postal 4-State")]
		[MergableProperty(true)]
		[DisplayName("条高度")]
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

		// Token: 0x17000E0F RID: 3599
		// (get) Token: 0x06004177 RID: 16759 RVA: 0x001C0C61 File Offset: 0x001BEE61
		// (set) Token: 0x06004178 RID: 16760 RVA: 0x001C0C6E File Offset: 0x001BEE6E
		[Category("条码设置 - Postal 4-State")]
		[o_oo_oOo__(4.0)]
		[DefaultValue(0.5283)]
		[MergableProperty(true)]
		[DisplayName("条宽度")]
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

		// Token: 0x17000E10 RID: 3600
		// (get) Token: 0x06004179 RID: 16761 RVA: 0x001C0C7C File Offset: 0x001BEE7C
		// (set) Token: 0x0600417A RID: 16762 RVA: 0x001C0C89 File Offset: 0x001BEE89
		[Category("条码设置 - Postnet")]
		[DisplayName("短条高度")]
		[o_oo_oOo__(1.0)]
		[DefaultValue(5.0)]
		[MergableProperty(true)]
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

		// Token: 0x17000E11 RID: 3601
		// (get) Token: 0x0600417B RID: 16763 RVA: 0x001C0C97 File Offset: 0x001BEE97
		// (set) Token: 0x0600417C RID: 16764 RVA: 0x001C0CA4 File Offset: 0x001BEEA4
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

		// Token: 0x17000E12 RID: 3602
		// (get) Token: 0x0600417D RID: 16765 RVA: 0x001C0CB2 File Offset: 0x001BEEB2
		// (set) Token: 0x0600417E RID: 16766 RVA: 0x001C0CBF File Offset: 0x001BEEBF
		[DefaultValue(0)]
		[DisplayName("编码版号")]
		[o_oo_oOo__(1.0)]
		[Category("条码设置 - QR Code")]
		[MergableProperty(true)]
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

		// Token: 0x17000E13 RID: 3603
		// (get) Token: 0x0600417F RID: 16767 RVA: 0x001C0CCD File Offset: 0x001BEECD
		// (set) Token: 0x06004180 RID: 16768 RVA: 0x001C0CDA File Offset: 0x001BEEDA
		[o_oo_oOo__(2.0)]
		[Category("条码设置 - QR Code")]
		[DefaultValue(0)]
		[MergableProperty(true)]
		[DisplayName("编码方式")]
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

		// Token: 0x17000E14 RID: 3604
		// (get) Token: 0x06004181 RID: 16769 RVA: 0x001C0CE8 File Offset: 0x001BEEE8
		// (set) Token: 0x06004182 RID: 16770 RVA: 0x001C0CF5 File Offset: 0x001BEEF5
		[MergableProperty(true)]
		[o_oo_oOo__(3.0)]
		[DisplayName("编码版号")]
		[DefaultValue(0)]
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

		// Token: 0x17000E15 RID: 3605
		// (get) Token: 0x06004183 RID: 16771 RVA: 0x001C0D03 File Offset: 0x001BEF03
		// (set) Token: 0x06004184 RID: 16772 RVA: 0x001C0D10 File Offset: 0x001BEF10
		[MergableProperty(true)]
		[o_oo_oOo__(4.0)]
		[Category("条码设置 - QR Code")]
		[DisplayName("容错级别")]
		[DefaultValue(1)]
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

		// Token: 0x17000E16 RID: 3606
		// (get) Token: 0x06004185 RID: 16773 RVA: 0x001C0D1E File Offset: 0x001BEF1E
		// (set) Token: 0x06004186 RID: 16774 RVA: 0x001C0D2B File Offset: 0x001BEF2B
		[Category("条码设置 - QR Code")]
		[TypeConverter(typeof(O0O0o))]
		[MergableProperty(true)]
		[DisplayName("字符编码")]
		[DefaultValue("gb2312")]
		[o_oo_oOo__(5.0)]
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

		// Token: 0x17000E17 RID: 3607
		// (get) Token: 0x06004187 RID: 16775 RVA: 0x001C0D39 File Offset: 0x001BEF39
		// (set) Token: 0x06004188 RID: 16776 RVA: 0x001C0D46 File Offset: 0x001BEF46
		[Category("条码设置 - QR Code")]
		[o_oo_oOo__(7.0)]
		[DisplayName("模组尺寸")]
		[DefaultValue(1.0592)]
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

		// Token: 0x17000E18 RID: 3608
		// (get) Token: 0x06004189 RID: 16777 RVA: 0x001C0D54 File Offset: 0x001BEF54
		// (set) Token: 0x0600418A RID: 16778 RVA: 0x001C0D61 File Offset: 0x001BEF61
		[o_oo_oOo__(1.0)]
		[DefaultValue(0)]
		[Category("条码设置 - Telepen")]
		[MergableProperty(true)]
		[DisplayName("编码方式")]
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

		// Token: 0x17000E19 RID: 3609
		// (get) Token: 0x0600418B RID: 16779 RVA: 0x001C0D6F File Offset: 0x001BEF6F
		// (set) Token: 0x0600418C RID: 16780 RVA: 0x001C0D7C File Offset: 0x001BEF7C
		[Category("条码设置 - USPS FIM")]
		[o_oo_oOo__(1.0)]
		[MergableProperty(true)]
		[DefaultValue(0)]
		[DisplayName("编码方式")]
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

		// Token: 0x17000E1A RID: 3610
		// (get) Token: 0x0600418D RID: 16781 RVA: 0x001C0D8A File Offset: 0x001BEF8A
		// (set) Token: 0x0600418E RID: 16782 RVA: 0x001C0D97 File Offset: 0x001BEF97
		[DefaultValue(10)]
		[o_oo_oOo__(1.0)]
		[Category("条码设置 - USPS Horizontal Bars")]
		[MergableProperty(true)]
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

		// Token: 0x04001AF3 RID: 6899
		[AccessedThroughProperty("Bar")]
		[CompilerGenerated]
		private O_00_0 <<EMPTY_NAME>>;

		// Token: 0x04001AF4 RID: 6900
		private string <<EMPTY_NAME>>;

		// Token: 0x04001AF5 RID: 6901
		private string <<EMPTY_NAME>>;

		// Token: 0x04001AF6 RID: 6902
		private string <<EMPTY_NAME>>;
	}
}
