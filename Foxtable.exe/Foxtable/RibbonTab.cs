using System;
using System.Collections;
using System.ComponentModel;
using System.Data;
using System.Drawing.Design;

namespace Foxtable
{
	// Token: 0x0200049F RID: 1183
	[O000o00("RibbonTab")]
	[o_00__("1086")]
	internal class RibbonTab : RibbonBase
	{
		// Token: 0x06004FFD RID: 20477 RVA: 0x002395A2 File Offset: 0x002377A2
		public RibbonTab(DataRow A_0) : base(A_0)
		{
			this.Oo00o._. = true;
			this.O0.O__0. = true;
			O__OO0__O.oO_OO0.OOoOO.(this, A_0, false);
		}

		// Token: 0x1700117D RID: 4477
		// (get) Token: 0x06004FFE RID: 20478 RVA: 0x002395C1 File Offset: 0x002377C1
		// (set) Token: 0x06004FFF RID: 20479 RVA: 0x002395C9 File Offset: 0x002377C9
		[o_oo_oOo__(100.0)]
		[Category("属性")]
		[DisplayName("功能区组")]
		[TypeConverter(typeof(OoOO0oO0OOO0))]
		public string TopTab
		{
			get
			{
				return this.O0.O__0.;
			}
			set
			{
				this.O0.O__0. = value;
			}
		}

		// Token: 0x1700117E RID: 4478
		// (get) Token: 0x06005000 RID: 20480 RVA: 0x002395D2 File Offset: 0x002377D2
		// (set) Token: 0x06005001 RID: 20481 RVA: 0x002395ED File Offset: 0x002377ED
		[DisplayName("标题")]
		[o_oo_oOo__(2.0)]
		[Category("属性")]
		public string Text
		{
			get
			{
				if (this.Oo.ooo. == null)
				{
					this.Oo.ooo. = "";
				}
				return this.Oo.ooo.;
			}
			set
			{
				this.Oo.ooo. = value;
			}
		}

		// Token: 0x1700117F RID: 4479
		// (get) Token: 0x06005002 RID: 20482 RVA: 0x002395F6 File Offset: 0x002377F6
		// (set) Token: 0x06005003 RID: 20483 RVA: 0x002395FE File Offset: 0x002377FE
		[o_oo_oOo__(3.0)]
		[DisplayName("图标")]
		[Description("一个16*16尺寸的图标，或者对应大小的图片。")]
		[Editor(typeof(O0OOOOoo_O), typeof(UITypeEditor))]
		[Category("属性")]
		public string Image
		{
			get
			{
				return this.O_O__OOO.0o.;
			}
			set
			{
				this.O_O__OOO.0o. = value;
			}
		}

		// Token: 0x17001180 RID: 4480
		// (get) Token: 0x06005004 RID: 20484 RVA: 0x00239607 File Offset: 0x00237807
		// (set) Token: 0x06005005 RID: 20485 RVA: 0x0023960F File Offset: 0x0023780F
		[o_oo_oOo__(4.0)]
		[Category("属性")]
		[DisplayName("提示")]
		public string ToolTip
		{
			get
			{
				return this.oo_._o0.;
			}
			set
			{
				this.oo_._o0. = value;
			}
		}

		// Token: 0x17001181 RID: 4481
		// (get) Token: 0x06005006 RID: 20486 RVA: 0x00239618 File Offset: 0x00237818
		// (set) Token: 0x06005007 RID: 20487 RVA: 0x00239620 File Offset: 0x00237820
		[o_oo_oOo__(5.0)]
		[DefaultValue(true)]
		[Category("属性")]
		[DisplayName("可用")]
		public bool Enabled
		{
			get
			{
				return this.Oo00o._.;
			}
			set
			{
				this.Oo00o._. = value;
			}
		}

		// Token: 0x17001182 RID: 4482
		// (get) Token: 0x06005008 RID: 20488 RVA: 0x00239629 File Offset: 0x00237829
		// (set) Token: 0x06005009 RID: 20489 RVA: 0x00239631 File Offset: 0x00237831
		[DefaultValue(true)]
		[o_oo_oOo__(6.0)]
		[DisplayName("可见")]
		[Category("属性")]
		public bool Visible
		{
			get
			{
				return this.O0.O__0.;
			}
			set
			{
				this.O0.O__0. = value;
			}
		}

		// Token: 0x17001183 RID: 4483
		// (get) Token: 0x0600500A RID: 20490 RVA: 0x0023963A File Offset: 0x0023783A
		// (set) Token: 0x0600500B RID: 20491 RVA: 0x00239641 File Offset: 0x00237841
		[o_oo_oOo__(7.0)]
		[DisplayName("功能组")]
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

		// Token: 0x17001184 RID: 4484
		// (get) Token: 0x0600500C RID: 20492 RVA: 0x00239643 File Offset: 0x00237843
		// (set) Token: 0x0600500D RID: 20493 RVA: 0x0023964B File Offset: 0x0023784B
		[Category("事件")]
		[o_oo_oOo__(1.0)]
		[Description("选择功能区后执行。")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[O0_O0O(true)]
		public EventString SelectTab
		{
			get
			{
				return this.OoO_0_.oo.;
			}
			set
			{
				this.OoO_0_.oo. = value;
			}
		}

		// Token: 0x17001185 RID: 4485
		// (get) Token: 0x0600500E RID: 20494 RVA: 0x00239654 File Offset: 0x00237854
		// (set) Token: 0x0600500F RID: 20495 RVA: 0x0023965C File Offset: 0x0023785C
		[O0_O0O(true)]
		[o_oo_oOo__(2.0)]
		[Category("事件")]
		[Description("离开功能区后执行。")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		public EventString DeselectTab
		{
			get
			{
				return this.OO.O_0.;
			}
			set
			{
				this.OO.O_0. = value;
			}
		}

		// Token: 0x17001186 RID: 4486
		// (get) Token: 0x06005010 RID: 20496 RVA: 0x00239665 File Offset: 0x00237865
		// (set) Token: 0x06005011 RID: 20497 RVA: 0x0023966D File Offset: 0x0023786D
		[O0_O0O(true)]
		[o_oo_oOo__(3.0)]
		[Browsable(false)]
		[Category("事件")]
		[Description("双击功能区的时候执行。")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		public EventString DoubleClick
		{
			get
			{
				return this.Oo00o._.;
			}
			set
			{
				this.Oo00o._. = value;
			}
		}

		// Token: 0x17001187 RID: 4487
		// (get) Token: 0x06005012 RID: 20498 RVA: 0x00239676 File Offset: 0x00237876
		// (set) Token: 0x06005013 RID: 20499 RVA: 0x0023967E File Offset: 0x0023787E
		[o_oo_oOo__(4.0)]
		[O0_O0O(true)]
		[Category("事件")]
		[Description("鼠标进入的时候执行。")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		public EventString MouseEnter
		{
			get
			{
				return this.O_O__OOO.0o.;
			}
			set
			{
				this.O_O__OOO.0o. = value;
			}
		}

		// Token: 0x17001188 RID: 4488
		// (get) Token: 0x06005014 RID: 20500 RVA: 0x00239687 File Offset: 0x00237887
		// (set) Token: 0x06005015 RID: 20501 RVA: 0x0023968F File Offset: 0x0023788F
		[o_oo_oOo__(5.0)]
		[Description("鼠标离开的时候执行。")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[Category("事件")]
		[O0_O0O(true)]
		public EventString MouseLeave
		{
			get
			{
				return this.O_o0.___.;
			}
			set
			{
				this.O_o0.___. = value;
			}
		}

		// Token: 0x040020AD RID: 8365
		private string <<EMPTY_NAME>>;

		// Token: 0x040020AE RID: 8366
		private string <<EMPTY_NAME>>;

		// Token: 0x040020AF RID: 8367
		private string <<EMPTY_NAME>>;

		// Token: 0x040020B0 RID: 8368
		private bool <<EMPTY_NAME>>;

		// Token: 0x040020B1 RID: 8369
		private bool <<EMPTY_NAME>>;

		// Token: 0x040020B2 RID: 8370
		private string <<EMPTY_NAME>>;

		// Token: 0x040020B3 RID: 8371
		private EventString <<EMPTY_NAME>>;

		// Token: 0x040020B4 RID: 8372
		private EventString <<EMPTY_NAME>>;

		// Token: 0x040020B5 RID: 8373
		private EventString <<EMPTY_NAME>>;

		// Token: 0x040020B6 RID: 8374
		private EventString <<EMPTY_NAME>>;

		// Token: 0x040020B7 RID: 8375
		private EventString <<EMPTY_NAME>>;
	}
}
