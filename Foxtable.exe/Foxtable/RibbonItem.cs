using System;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Design;

namespace Foxtable
{
	// Token: 0x02000484 RID: 1156
	internal class RibbonItem : RibbonBase
	{
		// Token: 0x06004EE9 RID: 20201 RVA: 0x0023899C File Offset: 0x00236B9C
		public RibbonItem(DataRow A_0) : base(A_0)
		{
			this.o0OO_O.oO_o. = true;
			this.OOOooo0__.o_. = true;
			this.OO_0O.__0o. = true;
			this.o.0o0O0. = TextImageRelationEnum.Automatic;
			this.o0OO_O.oO_o. = Color.Transparent;
		}

		// Token: 0x170010FF RID: 4351
		// (get) Token: 0x06004EEA RID: 20202 RVA: 0x002389CC File Offset: 0x00236BCC
		// (set) Token: 0x06004EEB RID: 20203 RVA: 0x002389D4 File Offset: 0x00236BD4
		[DisplayName("大图标")]
		[o_oo_oOo__(2.0)]
		[Category("属性")]
		[Description("一个32*32尺寸的图标，或者对应大小的图片。")]
		[Editor(typeof(O0OOOOoo_O), typeof(UITypeEditor))]
		public string LargeImage
		{
			get
			{
				return this.o0OO_O.oO_o.;
			}
			set
			{
				this.o0OO_O.oO_o. = value;
			}
		}

		// Token: 0x17001100 RID: 4352
		// (get) Token: 0x06004EEC RID: 20204 RVA: 0x002389DD File Offset: 0x00236BDD
		// (set) Token: 0x06004EED RID: 20205 RVA: 0x002389E5 File Offset: 0x00236BE5
		[Category("属性")]
		[Description("一个16*16尺寸的图标，或者对应大小的图片。")]
		[Editor(typeof(O0OOOOoo_O), typeof(UITypeEditor))]
		[o_oo_oOo__(3.0)]
		[DisplayName("小图标")]
		public string SmallImage
		{
			get
			{
				return this.OOOooo0__.o_.;
			}
			set
			{
				this.OOOooo0__.o_. = value;
			}
		}

		// Token: 0x17001101 RID: 4353
		// (get) Token: 0x06004EEE RID: 20206 RVA: 0x002389EE File Offset: 0x00236BEE
		// (set) Token: 0x06004EEF RID: 20207 RVA: 0x002389F6 File Offset: 0x00236BF6
		[o_oo_oOo__(4.0)]
		[Category("属性")]
		[DisplayName("图标位置")]
		[Description("图标和文本的相对位置。")]
		[DefaultValue(0)]
		public TextImageRelationEnum TextImageRelation
		{
			get
			{
				return this.o.0o0O0.;
			}
			set
			{
				this.o.0o0O0. = value;
			}
		}

		// Token: 0x17001102 RID: 4354
		// (get) Token: 0x06004EF0 RID: 20208 RVA: 0x002389FF File Offset: 0x00236BFF
		// (set) Token: 0x06004EF1 RID: 20209 RVA: 0x00238A07 File Offset: 0x00236C07
		[Category("属性")]
		[o_oo_oOo__(5.0)]
		[DisplayName("提示")]
		public string ToolTip
		{
			get
			{
				return this.O0.o00Ooo_.;
			}
			set
			{
				this.O0.o00Ooo_. = value;
			}
		}

		// Token: 0x17001103 RID: 4355
		// (get) Token: 0x06004EF2 RID: 20210 RVA: 0x00238A10 File Offset: 0x00236C10
		// (set) Token: 0x06004EF3 RID: 20211 RVA: 0x00238A18 File Offset: 0x00236C18
		[Category("属性")]
		[o_oo_oOo__(6.0)]
		[DefaultValue(true)]
		[DisplayName("可用")]
		public bool Enabled
		{
			get
			{
				return this.o0OO_O.oO_o.;
			}
			set
			{
				this.o0OO_O.oO_o. = value;
			}
		}

		// Token: 0x17001104 RID: 4356
		// (get) Token: 0x06004EF4 RID: 20212 RVA: 0x00238A21 File Offset: 0x00236C21
		// (set) Token: 0x06004EF5 RID: 20213 RVA: 0x00238A29 File Offset: 0x00236C29
		[DefaultValue(true)]
		[o_oo_oOo__(7.0)]
		[DisplayName("可见")]
		[Category("属性")]
		public bool Visible
		{
			get
			{
				return this.OOOooo0__.o_.;
			}
			set
			{
				this.OOOooo0__.o_. = value;
			}
		}

		// Token: 0x17001105 RID: 4357
		// (get) Token: 0x06004EF6 RID: 20214 RVA: 0x00238A32 File Offset: 0x00236C32
		// (set) Token: 0x06004EF7 RID: 20215 RVA: 0x00238A3A File Offset: 0x00236C3A
		[o_oo_oOo__(8.0)]
		[DefaultValue(16777215)]
		[Category("属性")]
		[DisplayName("字体颜色")]
		public Color ForeColor
		{
			get
			{
				return this.o0OO_O.oO_o.;
			}
			set
			{
				this.o0OO_O.oO_o. = value;
			}
		}

		// Token: 0x17001106 RID: 4358
		// (get) Token: 0x06004EF8 RID: 20216 RVA: 0x00238A43 File Offset: 0x00236C43
		// (set) Token: 0x06004EF9 RID: 20217 RVA: 0x00238A4B File Offset: 0x00236C4B
		[o_oo_oOo__(8.0)]
		[Description("当屏幕分辨率不够时，是否允许自动隐藏此按钮标题，以节省空间。")]
		[Category("属性")]
		[DisplayName("自动隐藏标题")]
		[DefaultValue(true)]
		public virtual bool AutoHideText
		{
			get
			{
				return this.OO_0O.__0o.;
			}
			set
			{
				this.OO_0O.__0o. = value;
			}
		}

		// Token: 0x17001107 RID: 4359
		// (get) Token: 0x06004EFA RID: 20218 RVA: 0x00238A54 File Offset: 0x00236C54
		// (set) Token: 0x06004EFB RID: 20219 RVA: 0x00238A5C File Offset: 0x00236C5C
		[Description("鼠标进入的时候执行。")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[o_oo_oOo__(1.0)]
		[Category("事件")]
		[O0_O0O(true)]
		public EventString MouseEnter
		{
			get
			{
				return this.o.0o0O0.;
			}
			set
			{
				this.o.0o0O0. = value;
			}
		}

		// Token: 0x17001108 RID: 4360
		// (get) Token: 0x06004EFC RID: 20220 RVA: 0x00238A65 File Offset: 0x00236C65
		// (set) Token: 0x06004EFD RID: 20221 RVA: 0x00238A6D File Offset: 0x00236C6D
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[Category("事件")]
		[o_oo_oOo__(2.0)]
		[Description("鼠标离开的时候执行。")]
		[O0_O0O(true)]
		public EventString MouseLeave
		{
			get
			{
				return this.OOOooo0__.o_.;
			}
			set
			{
				this.OOOooo0__.o_. = value;
			}
		}

		// Token: 0x04002043 RID: 8259
		private string <<EMPTY_NAME>>;

		// Token: 0x04002044 RID: 8260
		private string <<EMPTY_NAME>>;

		// Token: 0x04002045 RID: 8261
		private string <<EMPTY_NAME>>;

		// Token: 0x04002046 RID: 8262
		private bool <<EMPTY_NAME>>;

		// Token: 0x04002047 RID: 8263
		private bool <<EMPTY_NAME>>;

		// Token: 0x04002048 RID: 8264
		private bool <<EMPTY_NAME>>;

		// Token: 0x04002049 RID: 8265
		private TextImageRelationEnum <<EMPTY_NAME>>;

		// Token: 0x0400204A RID: 8266
		private EventString <<EMPTY_NAME>>;

		// Token: 0x0400204B RID: 8267
		private EventString <<EMPTY_NAME>>;

		// Token: 0x0400204C RID: 8268
		private Color <<EMPTY_NAME>>;
	}
}
