using System;
using System.Collections;
using System.ComponentModel;
using System.Data;
using System.Drawing.Design;

namespace Foxtable
{
	// Token: 0x0200046D RID: 1133
	[o_00__("1092")]
	internal class RibbonApplicationMenu : RibbonDropDownItem
	{
		// Token: 0x06004BFD RID: 19453 RVA: 0x002017E2 File Offset: 0x001FF9E2
		public RibbonApplicationMenu(DataRow A_0) : base(A_0)
		{
			this.Oo__0OoO_oO.0_. = 400;
			this.OOO0o.oOO. = 6;
			this.OoO000o0O._O. = "文件";
			O__OO0__O.oO_OO0.OOoOO.(this, A_0, false);
			base.Name = "开始菜单";
		}

		// Token: 0x170010E0 RID: 4320
		// (get) Token: 0x06004BFE RID: 19454 RVA: 0x0020181B File Offset: 0x001FFA1B
		[Browsable(false)]
		public new string Name
		{
			get
			{
				return "开始菜单";
			}
		}

		// Token: 0x170010E1 RID: 4321
		// (get) Token: 0x06004BFF RID: 19455 RVA: 0x00201822 File Offset: 0x001FFA22
		[Browsable(false)]
		public new bool Enabled
		{
			get
			{
				return true;
			}
		}

		// Token: 0x170010E2 RID: 4322
		// (get) Token: 0x06004C00 RID: 19456 RVA: 0x00201825 File Offset: 0x001FFA25
		[Browsable(false)]
		public new TextImageRelationEnum TextImageRelation
		{
			get
			{
				return TextImageRelationEnum.Automatic;
			}
		}

		// Token: 0x170010E3 RID: 4323
		// (get) Token: 0x06004C01 RID: 19457 RVA: 0x00201828 File Offset: 0x001FFA28
		[Browsable(false)]
		public new string LargeImage
		{
			get
			{
				return null;
			}
		}

		// Token: 0x170010E4 RID: 4324
		// (get) Token: 0x06004C02 RID: 19458 RVA: 0x0020182B File Offset: 0x001FFA2B
		[Browsable(false)]
		public new string SmallImage
		{
			get
			{
				return null;
			}
		}

		// Token: 0x170010E5 RID: 4325
		// (get) Token: 0x06004C03 RID: 19459 RVA: 0x0020182E File Offset: 0x001FFA2E
		// (set) Token: 0x06004C04 RID: 19460 RVA: 0x00201831 File Offset: 0x001FFA31
		[Browsable(false)]
		public override bool AutoHideText
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		// Token: 0x170010E6 RID: 4326
		// (get) Token: 0x06004C05 RID: 19461 RVA: 0x00201833 File Offset: 0x001FFA33
		// (set) Token: 0x06004C06 RID: 19462 RVA: 0x0020183B File Offset: 0x001FFA3B
		[DisplayName("标题")]
		[o_oo_oOo__(1.1)]
		[Category("属性")]
		public string Text
		{
			get
			{
				return this.OoO000o0O._O.;
			}
			set
			{
				this.OoO000o0O._O. = value;
			}
		}

		// Token: 0x170010E7 RID: 4327
		// (get) Token: 0x06004C07 RID: 19463 RVA: 0x00201844 File Offset: 0x001FFA44
		// (set) Token: 0x06004C08 RID: 19464 RVA: 0x0020184C File Offset: 0x001FFA4C
		[DefaultValue(400)]
		[DisplayName("下拉宽度")]
		[o_oo_oOo__(90.0)]
		[Category("属性")]
		public int DropdownWidth
		{
			get
			{
				return this.Oo__0OoO_oO.0_.;
			}
			set
			{
				this.Oo__0OoO_oO.0_. = value;
			}
		}

		// Token: 0x170010E8 RID: 4328
		// (get) Token: 0x06004C09 RID: 19465 RVA: 0x00201855 File Offset: 0x001FFA55
		// (set) Token: 0x06004C0A RID: 19466 RVA: 0x0020185D File Offset: 0x001FFA5D
		[o_oo_oOo__(91.0)]
		[Category("属性")]
		[DisplayName("最近文件个数")]
		[Description("在开始菜单右侧显示最近打开过文件的个数")]
		[DefaultValue(6)]
		public int RecentFiles
		{
			get
			{
				return this.OOO0o.oOO.;
			}
			set
			{
				this.OOO0o.oOO. = value;
				Main.O0_.O0__000_O.();
			}
		}

		// Token: 0x170010E9 RID: 4329
		// (get) Token: 0x06004C0B RID: 19467 RVA: 0x0020186B File Offset: 0x001FFA6B
		// (set) Token: 0x06004C0C RID: 19468 RVA: 0x00201872 File Offset: 0x001FFA72
		[Editor(typeof(RibbonItemCollectionEditor), typeof(UITypeEditor))]
		[Category("属性")]
		[o_oo_oOo__(102.0)]
		[DisplayName("右侧项目")]
		public Hashtable RightPaneItems
		{
			get
			{
				return new Hashtable();
			}
			set
			{
			}
		}

		// Token: 0x170010EA RID: 4330
		// (get) Token: 0x06004C0D RID: 19469 RVA: 0x00201874 File Offset: 0x001FFA74
		// (set) Token: 0x06004C0E RID: 19470 RVA: 0x0020187B File Offset: 0x001FFA7B
		[Editor(typeof(RibbonItemCollectionEditor), typeof(UITypeEditor))]
		[DisplayName("底部项目")]
		[o_oo_oOo__(103.0)]
		[Category("属性")]
		public Hashtable BottomPaneItems
		{
			get
			{
				return new Hashtable();
			}
			set
			{
			}
		}

		// Token: 0x170010EB RID: 4331
		// (get) Token: 0x06004C0F RID: 19471 RVA: 0x0020187D File Offset: 0x001FFA7D
		// (set) Token: 0x06004C10 RID: 19472 RVA: 0x00201885 File Offset: 0x001FFA85
		[o_oo_oOo__(6.0)]
		[Browsable(false)]
		[Category("事件")]
		[Description("双击鼠标后执行。")]
		[O0_O0O(true)]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		public EventString DoubleClick
		{
			get
			{
				return this.Oo__0OoO_oO.0_.;
			}
			set
			{
				this.Oo__0OoO_oO.0_. = value;
			}
		}

		// Token: 0x04001F44 RID: 8004
		private int <<EMPTY_NAME>>;

		// Token: 0x04001F45 RID: 8005
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04001F46 RID: 8006
		private int <<EMPTY_NAME>>;

		// Token: 0x04001F47 RID: 8007
		private new string <<EMPTY_NAME>>;
	}
}
