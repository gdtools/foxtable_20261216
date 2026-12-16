using System;
using System.Collections;
using System.ComponentModel;
using System.Data;
using System.Drawing.Design;

namespace Foxtable
{
	// Token: 0x0200048D RID: 1165
	[o_00__("1086")]
	[O000o00("RibbonTab")]
	internal class RibbonTab : RibbonBase
	{
		// Token: 0x06004D44 RID: 19780 RVA: 0x002025CA File Offset: 0x002007CA
		public RibbonTab(DataRow A_0) : base(A_0)
		{
			this.Oo00o._. = true;
			this.O0.O__0. = true;
			O__OO0__O.oO_OO0.OOoOO.(this, A_0, false);
		}

		// Token: 0x17001178 RID: 4472
		// (get) Token: 0x06004D45 RID: 19781 RVA: 0x002025E9 File Offset: 0x002007E9
		// (set) Token: 0x06004D46 RID: 19782 RVA: 0x002025F1 File Offset: 0x002007F1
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

		// Token: 0x17001179 RID: 4473
		// (get) Token: 0x06004D47 RID: 19783 RVA: 0x002025FA File Offset: 0x002007FA
		// (set) Token: 0x06004D48 RID: 19784 RVA: 0x00202615 File Offset: 0x00200815
		[Category("属性")]
		[DisplayName("标题")]
		[o_oo_oOo__(2.0)]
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

		// Token: 0x1700117A RID: 4474
		// (get) Token: 0x06004D49 RID: 19785 RVA: 0x0020261E File Offset: 0x0020081E
		// (set) Token: 0x06004D4A RID: 19786 RVA: 0x00202626 File Offset: 0x00200826
		[Description("一个16*16尺寸的图标，或者对应大小的图片。")]
		[o_oo_oOo__(3.0)]
		[Category("属性")]
		[DisplayName("图标")]
		[Editor(typeof(O0OOOOoo_O), typeof(UITypeEditor))]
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

		// Token: 0x1700117B RID: 4475
		// (get) Token: 0x06004D4B RID: 19787 RVA: 0x0020262F File Offset: 0x0020082F
		// (set) Token: 0x06004D4C RID: 19788 RVA: 0x00202637 File Offset: 0x00200837
		[o_oo_oOo__(4.0)]
		[DisplayName("提示")]
		[Category("属性")]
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

		// Token: 0x1700117C RID: 4476
		// (get) Token: 0x06004D4D RID: 19789 RVA: 0x00202640 File Offset: 0x00200840
		// (set) Token: 0x06004D4E RID: 19790 RVA: 0x00202648 File Offset: 0x00200848
		[DefaultValue(true)]
		[DisplayName("可用")]
		[Category("属性")]
		[o_oo_oOo__(5.0)]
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

		// Token: 0x1700117D RID: 4477
		// (get) Token: 0x06004D4F RID: 19791 RVA: 0x00202651 File Offset: 0x00200851
		// (set) Token: 0x06004D50 RID: 19792 RVA: 0x00202659 File Offset: 0x00200859
		[DefaultValue(true)]
		[Category("属性")]
		[o_oo_oOo__(6.0)]
		[DisplayName("可见")]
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

		// Token: 0x1700117E RID: 4478
		// (get) Token: 0x06004D51 RID: 19793 RVA: 0x00202662 File Offset: 0x00200862
		// (set) Token: 0x06004D52 RID: 19794 RVA: 0x00202669 File Offset: 0x00200869
		[DisplayName("功能组")]
		[o_oo_oOo__(7.0)]
		[Category("属性")]
		[Editor(typeof(RibbonItemCollectionEditor), typeof(UITypeEditor))]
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

		// Token: 0x1700117F RID: 4479
		// (get) Token: 0x06004D53 RID: 19795 RVA: 0x0020266B File Offset: 0x0020086B
		// (set) Token: 0x06004D54 RID: 19796 RVA: 0x00202673 File Offset: 0x00200873
		[o_oo_oOo__(1.0)]
		[O0_O0O(true)]
		[Category("事件")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[Description("选择功能区后执行。")]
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

		// Token: 0x17001180 RID: 4480
		// (get) Token: 0x06004D55 RID: 19797 RVA: 0x0020267C File Offset: 0x0020087C
		// (set) Token: 0x06004D56 RID: 19798 RVA: 0x00202684 File Offset: 0x00200884
		[o_oo_oOo__(2.0)]
		[Category("事件")]
		[O0_O0O(true)]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[Description("离开功能区后执行。")]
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

		// Token: 0x17001181 RID: 4481
		// (get) Token: 0x06004D57 RID: 19799 RVA: 0x0020268D File Offset: 0x0020088D
		// (set) Token: 0x06004D58 RID: 19800 RVA: 0x00202695 File Offset: 0x00200895
		[o_oo_oOo__(3.0)]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[Browsable(false)]
		[Category("事件")]
		[O0_O0O(true)]
		[Description("双击功能区的时候执行。")]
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

		// Token: 0x17001182 RID: 4482
		// (get) Token: 0x06004D59 RID: 19801 RVA: 0x0020269E File Offset: 0x0020089E
		// (set) Token: 0x06004D5A RID: 19802 RVA: 0x002026A6 File Offset: 0x002008A6
		[o_oo_oOo__(4.0)]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[O0_O0O(true)]
		[Description("鼠标进入的时候执行。")]
		[Category("事件")]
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

		// Token: 0x17001183 RID: 4483
		// (get) Token: 0x06004D5B RID: 19803 RVA: 0x002026AF File Offset: 0x002008AF
		// (set) Token: 0x06004D5C RID: 19804 RVA: 0x002026B7 File Offset: 0x002008B7
		[o_oo_oOo__(5.0)]
		[O0_O0O(true)]
		[Description("鼠标离开的时候执行。")]
		[Category("事件")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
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

		// Token: 0x04001FBD RID: 8125
		private string <<EMPTY_NAME>>;

		// Token: 0x04001FBE RID: 8126
		private string <<EMPTY_NAME>>;

		// Token: 0x04001FBF RID: 8127
		private string <<EMPTY_NAME>>;

		// Token: 0x04001FC0 RID: 8128
		private bool <<EMPTY_NAME>>;

		// Token: 0x04001FC1 RID: 8129
		private bool <<EMPTY_NAME>>;

		// Token: 0x04001FC2 RID: 8130
		private string <<EMPTY_NAME>>;

		// Token: 0x04001FC3 RID: 8131
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04001FC4 RID: 8132
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04001FC5 RID: 8133
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04001FC6 RID: 8134
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04001FC7 RID: 8135
		private EventString <<EMPTY_NAME>>;
	}
}
