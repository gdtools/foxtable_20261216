using System;
using System.Collections;
using System.ComponentModel;
using System.Data;
using System.Drawing.Design;

namespace Foxtable
{
	// Token: 0x02000497 RID: 1175
	[O000o00("RibbonGroup")]
	[o_00__("1089")]
	internal class RibbonGroup : RibbonBase
	{
		// Token: 0x06004FCA RID: 20426 RVA: 0x0023934A File Offset: 0x0023754A
		public RibbonGroup(DataRow A_0) : base(A_0)
		{
			this.oo0.OOO0o0_. = true;
			this.o_O.__oo. = true;
			O__OO0__O.oO_OO0.OOoOO.(this, A_0, false);
		}

		// Token: 0x17001167 RID: 4455
		// (get) Token: 0x06004FCB RID: 20427 RVA: 0x00239369 File Offset: 0x00237569
		// (set) Token: 0x06004FCC RID: 20428 RVA: 0x00239384 File Offset: 0x00237584
		[DisplayName("标题")]
		[o_oo_oOo__(1.1)]
		[Category("属性")]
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

		// Token: 0x17001168 RID: 4456
		// (get) Token: 0x06004FCD RID: 20429 RVA: 0x0023938D File Offset: 0x0023758D
		// (set) Token: 0x06004FCE RID: 20430 RVA: 0x00239395 File Offset: 0x00237595
		[Editor(typeof(O0OOOOoo_O), typeof(UITypeEditor))]
		[o_oo_oOo__(3.0)]
		[Category("属性")]
		[DisplayName("图标")]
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

		// Token: 0x17001169 RID: 4457
		// (get) Token: 0x06004FCF RID: 20431 RVA: 0x0023939E File Offset: 0x0023759E
		// (set) Token: 0x06004FD0 RID: 20432 RVA: 0x002393A6 File Offset: 0x002375A6
		[Category("属性")]
		[o_oo_oOo__(4.0)]
		[DisplayName("提示")]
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

		// Token: 0x1700116A RID: 4458
		// (get) Token: 0x06004FD1 RID: 20433 RVA: 0x002393AF File Offset: 0x002375AF
		// (set) Token: 0x06004FD2 RID: 20434 RVA: 0x002393B7 File Offset: 0x002375B7
		[Category("属性")]
		[DefaultValue(true)]
		[o_oo_oOo__(5.0)]
		[DisplayName("可用")]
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

		// Token: 0x1700116B RID: 4459
		// (get) Token: 0x06004FD3 RID: 20435 RVA: 0x002393C0 File Offset: 0x002375C0
		// (set) Token: 0x06004FD4 RID: 20436 RVA: 0x002393C8 File Offset: 0x002375C8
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

		// Token: 0x1700116C RID: 4460
		// (get) Token: 0x06004FD5 RID: 20437 RVA: 0x002393D1 File Offset: 0x002375D1
		// (set) Token: 0x06004FD6 RID: 20438 RVA: 0x002393D8 File Offset: 0x002375D8
		[Editor(typeof(RibbonItemCollectionEditor), typeof(UITypeEditor))]
		[DisplayName("项目")]
		[o_oo_oOo__(7.0)]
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

		// Token: 0x1700116D RID: 4461
		// (get) Token: 0x06004FD7 RID: 20439 RVA: 0x002393DA File Offset: 0x002375DA
		// (set) Token: 0x06004FD8 RID: 20440 RVA: 0x002393E2 File Offset: 0x002375E2
		[Category("属性")]
		[DisplayName("显示对话按钮")]
		[o_oo_oOo__(9.0)]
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

		// Token: 0x1700116E RID: 4462
		// (get) Token: 0x06004FD9 RID: 20441 RVA: 0x002393EB File Offset: 0x002375EB
		// (set) Token: 0x06004FDA RID: 20442 RVA: 0x002393F3 File Offset: 0x002375F3
		[o_oo_oOo__(0.1)]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[Category("事件")]
		[Description("单击对话按钮后执行")]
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

		// Token: 0x1700116F RID: 4463
		// (get) Token: 0x06004FDB RID: 20443 RVA: 0x002393FC File Offset: 0x002375FC
		// (set) Token: 0x06004FDC RID: 20444 RVA: 0x00239404 File Offset: 0x00237604
		[Description("鼠标进入的时候执行。")]
		[o_oo_oOo__(4.0)]
		[Category("事件")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[O0_O0O(true)]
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

		// Token: 0x17001170 RID: 4464
		// (get) Token: 0x06004FDD RID: 20445 RVA: 0x0023940D File Offset: 0x0023760D
		// (set) Token: 0x06004FDE RID: 20446 RVA: 0x00239415 File Offset: 0x00237615
		[Category("事件")]
		[o_oo_oOo__(5.0)]
		[Description("鼠标离开的时候执行。")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[O0_O0O(true)]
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

		// Token: 0x0400209D RID: 8349
		private string <<EMPTY_NAME>>;

		// Token: 0x0400209E RID: 8350
		private string <<EMPTY_NAME>>;

		// Token: 0x0400209F RID: 8351
		private string <<EMPTY_NAME>>;

		// Token: 0x040020A0 RID: 8352
		private bool <<EMPTY_NAME>>;

		// Token: 0x040020A1 RID: 8353
		private bool <<EMPTY_NAME>>;

		// Token: 0x040020A2 RID: 8354
		private bool <<EMPTY_NAME>>;

		// Token: 0x040020A3 RID: 8355
		private EventString <<EMPTY_NAME>>;

		// Token: 0x040020A4 RID: 8356
		private EventString <<EMPTY_NAME>>;

		// Token: 0x040020A5 RID: 8357
		private EventString <<EMPTY_NAME>>;
	}
}
