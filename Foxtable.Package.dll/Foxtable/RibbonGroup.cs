using System;
using System.Collections;
using System.ComponentModel;
using System.Data;
using System.Drawing.Design;

namespace Foxtable
{
	// Token: 0x02000485 RID: 1157
	[O000o00("RibbonGroup")]
	[o_00__("1089")]
	internal class RibbonGroup : RibbonBase
	{
		// Token: 0x06004D11 RID: 19729 RVA: 0x00202372 File Offset: 0x00200572
		public RibbonGroup(DataRow A_0) : base(A_0)
		{
			this.oo0.OOO0o0_. = true;
			this.o_O.__oo. = true;
			O__OO0__O.oO_OO0.OOoOO.(this, A_0, false);
		}

		// Token: 0x17001162 RID: 4450
		// (get) Token: 0x06004D12 RID: 19730 RVA: 0x00202391 File Offset: 0x00200591
		// (set) Token: 0x06004D13 RID: 19731 RVA: 0x002023AC File Offset: 0x002005AC
		[Category("属性")]
		[DisplayName("标题")]
		[o_oo_oOo__(1.1)]
		public string Text
		{
			get
			{
				if (this.o0OO_O.oO_o. == null)
				{
					this.o0OO_O.oO_o. = "";
				}
				return this.o0OO_O.oO_o.;
			}
			set
			{
				this.o0OO_O.oO_o. = value;
			}
		}

		// Token: 0x17001163 RID: 4451
		// (get) Token: 0x06004D14 RID: 19732 RVA: 0x002023B5 File Offset: 0x002005B5
		// (set) Token: 0x06004D15 RID: 19733 RVA: 0x002023BD File Offset: 0x002005BD
		[Category("属性")]
		[DisplayName("图标")]
		[Editor(typeof(O0OOOOoo_O), typeof(UITypeEditor))]
		[o_oo_oOo__(3.0)]
		[Description("一个16*16尺寸的图标，或者对应大小的图片，该图标在分组处于收缩状态时显示。")]
		public string Image
		{
			get
			{
				return this.OO00o0__0._.;
			}
			set
			{
				this.OO00o0__0._. = value;
			}
		}

		// Token: 0x17001164 RID: 4452
		// (get) Token: 0x06004D16 RID: 19734 RVA: 0x002023C6 File Offset: 0x002005C6
		// (set) Token: 0x06004D17 RID: 19735 RVA: 0x002023CE File Offset: 0x002005CE
		[Category("属性")]
		[DisplayName("提示")]
		[o_oo_oOo__(4.0)]
		public string ToolTip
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

		// Token: 0x17001165 RID: 4453
		// (get) Token: 0x06004D18 RID: 19736 RVA: 0x002023D7 File Offset: 0x002005D7
		// (set) Token: 0x06004D19 RID: 19737 RVA: 0x002023DF File Offset: 0x002005DF
		[Category("属性")]
		[DefaultValue(true)]
		[DisplayName("可用")]
		[o_oo_oOo__(5.0)]
		public bool Enabled
		{
			get
			{
				return this.oo0.OOO0o0_.;
			}
			set
			{
				this.oo0.OOO0o0_. = value;
			}
		}

		// Token: 0x17001166 RID: 4454
		// (get) Token: 0x06004D1A RID: 19738 RVA: 0x002023E8 File Offset: 0x002005E8
		// (set) Token: 0x06004D1B RID: 19739 RVA: 0x002023F0 File Offset: 0x002005F0
		[DisplayName("可见")]
		[DefaultValue(true)]
		[Category("属性")]
		[o_oo_oOo__(6.0)]
		public bool Visible
		{
			get
			{
				return this.o_O.__oo.;
			}
			set
			{
				this.o_O.__oo. = value;
			}
		}

		// Token: 0x17001167 RID: 4455
		// (get) Token: 0x06004D1C RID: 19740 RVA: 0x002023F9 File Offset: 0x002005F9
		// (set) Token: 0x06004D1D RID: 19741 RVA: 0x00202400 File Offset: 0x00200600
		[o_oo_oOo__(7.0)]
		[DisplayName("项目")]
		[Editor(typeof(RibbonItemCollectionEditor), typeof(UITypeEditor))]
		[Category("属性")]
		public Hashtable Items
		{
			get
			{
				return new Hashtable();
			}
			set
			{
			}
		}

		// Token: 0x17001168 RID: 4456
		// (get) Token: 0x06004D1E RID: 19742 RVA: 0x00202402 File Offset: 0x00200602
		// (set) Token: 0x06004D1F RID: 19743 RVA: 0x0020240A File Offset: 0x0020060A
		[o_oo_oOo__(9.0)]
		[Category("属性")]
		[DisplayName("显示对话按钮")]
		public bool HasLauncherButton
		{
			get
			{
				return this.o_0_00.O.;
			}
			set
			{
				this.o_0_00.O. = value;
			}
		}

		// Token: 0x17001169 RID: 4457
		// (get) Token: 0x06004D20 RID: 19744 RVA: 0x00202413 File Offset: 0x00200613
		// (set) Token: 0x06004D21 RID: 19745 RVA: 0x0020241B File Offset: 0x0020061B
		[o_oo_oOo__(0.1)]
		[Category("事件")]
		[Description("单击对话按钮后执行")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[O0_O0O(true)]
		public EventString DialogLauncherClick
		{
			get
			{
				return this.oo0.OOO0o0_.;
			}
			set
			{
				this.oo0.OOO0o0_. = value;
			}
		}

		// Token: 0x1700116A RID: 4458
		// (get) Token: 0x06004D22 RID: 19746 RVA: 0x00202424 File Offset: 0x00200624
		// (set) Token: 0x06004D23 RID: 19747 RVA: 0x0020242C File Offset: 0x0020062C
		[O0_O0O(true)]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[o_oo_oOo__(4.0)]
		[Category("事件")]
		[Description("鼠标进入的时候执行。")]
		public EventString MouseEnter
		{
			get
			{
				return this.OO00o0__0._.;
			}
			set
			{
				this.OO00o0__0._. = value;
			}
		}

		// Token: 0x1700116B RID: 4459
		// (get) Token: 0x06004D24 RID: 19748 RVA: 0x00202435 File Offset: 0x00200635
		// (set) Token: 0x06004D25 RID: 19749 RVA: 0x0020243D File Offset: 0x0020063D
		[O0_O0O(true)]
		[o_oo_oOo__(5.0)]
		[Description("鼠标离开的时候执行。")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[Category("事件")]
		public EventString MouseLeave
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

		// Token: 0x04001FAD RID: 8109
		private string <<EMPTY_NAME>>;

		// Token: 0x04001FAE RID: 8110
		private string <<EMPTY_NAME>>;

		// Token: 0x04001FAF RID: 8111
		private string <<EMPTY_NAME>>;

		// Token: 0x04001FB0 RID: 8112
		private bool <<EMPTY_NAME>>;

		// Token: 0x04001FB1 RID: 8113
		private bool <<EMPTY_NAME>>;

		// Token: 0x04001FB2 RID: 8114
		private bool <<EMPTY_NAME>>;

		// Token: 0x04001FB3 RID: 8115
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04001FB4 RID: 8116
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04001FB5 RID: 8117
		private EventString <<EMPTY_NAME>>;
	}
}
