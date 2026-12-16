using System;
using System.Collections;
using System.ComponentModel;
using System.Data;
using System.Drawing.Design;

namespace Foxtable
{
	// Token: 0x0200047F RID: 1151
	[o_00__("1092")]
	internal class RibbonApplicationMenu : RibbonDropDownItem
	{
		// Token: 0x06004EB6 RID: 20150 RVA: 0x002387BC File Offset: 0x002369BC
		public RibbonApplicationMenu(DataRow A_0) : base(A_0)
		{
			this.Oo__0OoO_oO.0_. = 400;
			this.OOO0o.oOO. = 6;
			this.OoO000o0O._O. = "文件";
			O__OO0__O.oO_OO0.OOoOO.(this, A_0, false);
			base.Name = "开始菜单";
		}

		// Token: 0x170010E5 RID: 4325
		// (get) Token: 0x06004EB7 RID: 20151 RVA: 0x002387F5 File Offset: 0x002369F5
		[Browsable(false)]
		public new string Name
		{
			get
			{
				return "开始菜单";
			}
		}

		// Token: 0x170010E6 RID: 4326
		// (get) Token: 0x06004EB8 RID: 20152 RVA: 0x002387FC File Offset: 0x002369FC
		[Browsable(false)]
		public new bool Enabled
		{
			get
			{
				return true;
			}
		}

		// Token: 0x170010E7 RID: 4327
		// (get) Token: 0x06004EB9 RID: 20153 RVA: 0x002387FF File Offset: 0x002369FF
		[Browsable(false)]
		public new TextImageRelationEnum TextImageRelation
		{
			get
			{
				return TextImageRelationEnum.Automatic;
			}
		}

		// Token: 0x170010E8 RID: 4328
		// (get) Token: 0x06004EBA RID: 20154 RVA: 0x00238802 File Offset: 0x00236A02
		[Browsable(false)]
		public new string LargeImage
		{
			get
			{
				return null;
			}
		}

		// Token: 0x170010E9 RID: 4329
		// (get) Token: 0x06004EBB RID: 20155 RVA: 0x00238805 File Offset: 0x00236A05
		[Browsable(false)]
		public new string SmallImage
		{
			get
			{
				return null;
			}
		}

		// Token: 0x170010EA RID: 4330
		// (get) Token: 0x06004EBC RID: 20156 RVA: 0x00238808 File Offset: 0x00236A08
		// (set) Token: 0x06004EBD RID: 20157 RVA: 0x0023880B File Offset: 0x00236A0B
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

		// Token: 0x170010EB RID: 4331
		// (get) Token: 0x06004EBE RID: 20158 RVA: 0x0023880D File Offset: 0x00236A0D
		// (set) Token: 0x06004EBF RID: 20159 RVA: 0x00238815 File Offset: 0x00236A15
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

		// Token: 0x170010EC RID: 4332
		// (get) Token: 0x06004EC0 RID: 20160 RVA: 0x0023881E File Offset: 0x00236A1E
		// (set) Token: 0x06004EC1 RID: 20161 RVA: 0x00238826 File Offset: 0x00236A26
		[Category("属性")]
		[DisplayName("下拉宽度")]
		[DefaultValue(400)]
		[o_oo_oOo__(90.0)]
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

		// Token: 0x170010ED RID: 4333
		// (get) Token: 0x06004EC2 RID: 20162 RVA: 0x0023882F File Offset: 0x00236A2F
		// (set) Token: 0x06004EC3 RID: 20163 RVA: 0x00238837 File Offset: 0x00236A37
		[Description("在开始菜单右侧显示最近打开过文件的个数")]
		[o_oo_oOo__(91.0)]
		[DefaultValue(6)]
		[Category("属性")]
		[DisplayName("最近文件个数")]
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

		// Token: 0x170010EE RID: 4334
		// (get) Token: 0x06004EC4 RID: 20164 RVA: 0x00238845 File Offset: 0x00236A45
		// (set) Token: 0x06004EC5 RID: 20165 RVA: 0x0023884C File Offset: 0x00236A4C
		[Editor(typeof(RibbonItemCollectionEditor), typeof(UITypeEditor))]
		[o_oo_oOo__(102.0)]
		[Category("属性")]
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

		// Token: 0x170010EF RID: 4335
		// (get) Token: 0x06004EC6 RID: 20166 RVA: 0x0023884E File Offset: 0x00236A4E
		// (set) Token: 0x06004EC7 RID: 20167 RVA: 0x00238855 File Offset: 0x00236A55
		[Editor(typeof(RibbonItemCollectionEditor), typeof(UITypeEditor))]
		[o_oo_oOo__(103.0)]
		[Category("属性")]
		[DisplayName("底部项目")]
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

		// Token: 0x170010F0 RID: 4336
		// (get) Token: 0x06004EC8 RID: 20168 RVA: 0x00238857 File Offset: 0x00236A57
		// (set) Token: 0x06004EC9 RID: 20169 RVA: 0x0023885F File Offset: 0x00236A5F
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[Description("双击鼠标后执行。")]
		[o_oo_oOo__(6.0)]
		[O0_O0O(true)]
		[Category("事件")]
		[Browsable(false)]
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

		// Token: 0x04002034 RID: 8244
		private int <<EMPTY_NAME>>;

		// Token: 0x04002035 RID: 8245
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04002036 RID: 8246
		private int <<EMPTY_NAME>>;

		// Token: 0x04002037 RID: 8247
		private new string <<EMPTY_NAME>>;
	}
}
