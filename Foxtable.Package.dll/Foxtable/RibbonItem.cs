using System;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Design;

namespace Foxtable
{
	// Token: 0x02000472 RID: 1138
	internal class RibbonItem : RibbonBase
	{
		// Token: 0x06004C30 RID: 19504 RVA: 0x002019C2 File Offset: 0x001FFBC2
		public RibbonItem(DataRow A_0) : base(A_0)
		{
			this.o0OO_O.oO_o. = true;
			this.OOOooo0__.o_. = true;
			this.OO_0O.__0o. = true;
			this.o.0o0O0. = TextImageRelationEnum.Automatic;
			this.o0OO_O.oO_o. = Color.Transparent;
		}

		// Token: 0x170010FA RID: 4346
		// (get) Token: 0x06004C31 RID: 19505 RVA: 0x002019F2 File Offset: 0x001FFBF2
		// (set) Token: 0x06004C32 RID: 19506 RVA: 0x002019FA File Offset: 0x001FFBFA
		[o_oo_oOo__(2.0)]
		[DisplayName("大图标")]
		[Description("一个32*32尺寸的图标，或者对应大小的图片。")]
		[Editor(typeof(O0OOOOoo_O), typeof(UITypeEditor))]
		[Category("属性")]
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

		// Token: 0x170010FB RID: 4347
		// (get) Token: 0x06004C33 RID: 19507 RVA: 0x00201A03 File Offset: 0x001FFC03
		// (set) Token: 0x06004C34 RID: 19508 RVA: 0x00201A0B File Offset: 0x001FFC0B
		[Description("一个16*16尺寸的图标，或者对应大小的图片。")]
		[o_oo_oOo__(3.0)]
		[Category("属性")]
		[DisplayName("小图标")]
		[Editor(typeof(O0OOOOoo_O), typeof(UITypeEditor))]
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

		// Token: 0x170010FC RID: 4348
		// (get) Token: 0x06004C35 RID: 19509 RVA: 0x00201A14 File Offset: 0x001FFC14
		// (set) Token: 0x06004C36 RID: 19510 RVA: 0x00201A1C File Offset: 0x001FFC1C
		[DefaultValue(0)]
		[o_oo_oOo__(4.0)]
		[Description("图标和文本的相对位置。")]
		[DisplayName("图标位置")]
		[Category("属性")]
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

		// Token: 0x170010FD RID: 4349
		// (get) Token: 0x06004C37 RID: 19511 RVA: 0x00201A25 File Offset: 0x001FFC25
		// (set) Token: 0x06004C38 RID: 19512 RVA: 0x00201A2D File Offset: 0x001FFC2D
		[o_oo_oOo__(5.0)]
		[DisplayName("提示")]
		[Category("属性")]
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

		// Token: 0x170010FE RID: 4350
		// (get) Token: 0x06004C39 RID: 19513 RVA: 0x00201A36 File Offset: 0x001FFC36
		// (set) Token: 0x06004C3A RID: 19514 RVA: 0x00201A3E File Offset: 0x001FFC3E
		[Category("属性")]
		[o_oo_oOo__(6.0)]
		[DisplayName("可用")]
		[DefaultValue(true)]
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

		// Token: 0x170010FF RID: 4351
		// (get) Token: 0x06004C3B RID: 19515 RVA: 0x00201A47 File Offset: 0x001FFC47
		// (set) Token: 0x06004C3C RID: 19516 RVA: 0x00201A4F File Offset: 0x001FFC4F
		[DisplayName("可见")]
		[Category("属性")]
		[o_oo_oOo__(7.0)]
		[DefaultValue(true)]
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

		// Token: 0x17001100 RID: 4352
		// (get) Token: 0x06004C3D RID: 19517 RVA: 0x00201A58 File Offset: 0x001FFC58
		// (set) Token: 0x06004C3E RID: 19518 RVA: 0x00201A60 File Offset: 0x001FFC60
		[DefaultValue(16777215)]
		[DisplayName("字体颜色")]
		[Category("属性")]
		[o_oo_oOo__(8.0)]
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

		// Token: 0x17001101 RID: 4353
		// (get) Token: 0x06004C3F RID: 19519 RVA: 0x00201A69 File Offset: 0x001FFC69
		// (set) Token: 0x06004C40 RID: 19520 RVA: 0x00201A71 File Offset: 0x001FFC71
		[Description("当屏幕分辨率不够时，是否允许自动隐藏此按钮标题，以节省空间。")]
		[DefaultValue(true)]
		[Category("属性")]
		[DisplayName("自动隐藏标题")]
		[o_oo_oOo__(8.0)]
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

		// Token: 0x17001102 RID: 4354
		// (get) Token: 0x06004C41 RID: 19521 RVA: 0x00201A7A File Offset: 0x001FFC7A
		// (set) Token: 0x06004C42 RID: 19522 RVA: 0x00201A82 File Offset: 0x001FFC82
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[o_oo_oOo__(1.0)]
		[Category("事件")]
		[Description("鼠标进入的时候执行。")]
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

		// Token: 0x17001103 RID: 4355
		// (get) Token: 0x06004C43 RID: 19523 RVA: 0x00201A8B File Offset: 0x001FFC8B
		// (set) Token: 0x06004C44 RID: 19524 RVA: 0x00201A93 File Offset: 0x001FFC93
		[o_oo_oOo__(2.0)]
		[Description("鼠标离开的时候执行。")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[Category("事件")]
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

		// Token: 0x04001F53 RID: 8019
		private string <<EMPTY_NAME>>;

		// Token: 0x04001F54 RID: 8020
		private string <<EMPTY_NAME>>;

		// Token: 0x04001F55 RID: 8021
		private string <<EMPTY_NAME>>;

		// Token: 0x04001F56 RID: 8022
		private bool <<EMPTY_NAME>>;

		// Token: 0x04001F57 RID: 8023
		private bool <<EMPTY_NAME>>;

		// Token: 0x04001F58 RID: 8024
		private bool <<EMPTY_NAME>>;

		// Token: 0x04001F59 RID: 8025
		private TextImageRelationEnum <<EMPTY_NAME>>;

		// Token: 0x04001F5A RID: 8026
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04001F5B RID: 8027
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04001F5C RID: 8028
		private Color <<EMPTY_NAME>>;
	}
}
