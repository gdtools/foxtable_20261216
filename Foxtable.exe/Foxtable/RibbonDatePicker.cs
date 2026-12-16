using System;
using System.ComponentModel;
using System.Data;
using System.Drawing.Design;

namespace Foxtable
{
	// Token: 0x0200048D RID: 1165
	[o_00__("2035")]
	[O000o00("RibbonDatePicker")]
	internal class RibbonDatePicker : RibbonItem
	{
		// Token: 0x06004F39 RID: 20281 RVA: 0x00238CFF File Offset: 0x00236EFF
		public RibbonDatePicker(DataRow A_0) : base(A_0)
		{
			this.o0.oo0o. = "日期:";
			this.o0.oo0o. = 75;
			O__OO0__O.oO_OO0.OOoOO.(this, A_0, false);
		}

		// Token: 0x17001123 RID: 4387
		// (get) Token: 0x06004F3A RID: 20282 RVA: 0x00238D23 File Offset: 0x00236F23
		// (set) Token: 0x06004F3B RID: 20283 RVA: 0x00238D2B File Offset: 0x00236F2B
		[DisplayName("标题")]
		[o_oo_oOo__(1.1)]
		[DefaultValue("日期:")]
		[Category("属性")]
		public string Label
		{
			get
			{
				return this.o0.oo0o.;
			}
			set
			{
				this.o0.oo0o. = value;
			}
		}

		// Token: 0x17001124 RID: 4388
		// (get) Token: 0x06004F3C RID: 20284 RVA: 0x00238D34 File Offset: 0x00236F34
		// (set) Token: 0x06004F3D RID: 20285 RVA: 0x00238D3C File Offset: 0x00236F3C
		[o_oo_oOo__(1.3)]
		[DisplayName("宽度")]
		[Category("属性")]
		public int TextAreaWidth
		{
			get
			{
				return this.o0.oo0o.;
			}
			set
			{
				this.o0.oo0o. = value;
			}
		}

		// Token: 0x17001125 RID: 4389
		// (get) Token: 0x06004F3E RID: 20286 RVA: 0x00238D45 File Offset: 0x00236F45
		// (set) Token: 0x06004F3F RID: 20287 RVA: 0x00238D4D File Offset: 0x00236F4D
		[o_oo_oOo__(0.1)]
		[Description("取消修改后执行。")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[Category("事件")]
		[O0_O0O(true)]
		public EventString ChangeCanceled
		{
			get
			{
				return this.o0.oo0o.;
			}
			set
			{
				this.o0.oo0o. = value;
			}
		}

		// Token: 0x17001126 RID: 4390
		// (get) Token: 0x06004F40 RID: 20288 RVA: 0x00238D56 File Offset: 0x00236F56
		// (set) Token: 0x06004F41 RID: 20289 RVA: 0x00238D5E File Offset: 0x00236F5E
		[Description("提交修改后执行。")]
		[Category("事件")]
		[o_oo_oOo__(0.2)]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[O0_O0O(true)]
		public EventString ChangeCommitted
		{
			get
			{
				return this.O_o0_ooO.0.;
			}
			set
			{
				this.O_o0_ooO.0. = value;
			}
		}

		// Token: 0x17001127 RID: 4391
		// (get) Token: 0x06004F42 RID: 20290 RVA: 0x00238D67 File Offset: 0x00236F67
		// (set) Token: 0x06004F43 RID: 20291 RVA: 0x00238D6F File Offset: 0x00236F6F
		[Category("事件")]
		[o_oo_oOo__(0.3)]
		[Description("值改变后执行。")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[O0_O0O(true)]
		public EventString ValueChanged
		{
			get
			{
				return this.OO_O.0.;
			}
			set
			{
				this.OO_O.0. = value;
			}
		}

		// Token: 0x17001128 RID: 4392
		// (get) Token: 0x06004F44 RID: 20292 RVA: 0x00238D78 File Offset: 0x00236F78
		// (set) Token: 0x06004F45 RID: 20293 RVA: 0x00238D80 File Offset: 0x00236F80
		[Category("事件")]
		[o_oo_oOo__(0.4)]
		[Description("获得输入焦点后执行。")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[O0_O0O(true)]
		public EventString GotFocus
		{
			get
			{
				return this.ooO.0___.;
			}
			set
			{
				this.ooO.0___. = value;
			}
		}

		// Token: 0x17001129 RID: 4393
		// (get) Token: 0x06004F46 RID: 20294 RVA: 0x00238D89 File Offset: 0x00236F89
		// (set) Token: 0x06004F47 RID: 20295 RVA: 0x00238D91 File Offset: 0x00236F91
		[Category("事件")]
		[o_oo_oOo__(0.5)]
		[Description("失去输入焦点后执行。")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[O0_O0O(true)]
		public EventString LostFocus
		{
			get
			{
				return this.O__0_00._0.;
			}
			set
			{
				this.O__0_00._0. = value;
			}
		}

		// Token: 0x1700112A RID: 4394
		// (get) Token: 0x06004F48 RID: 20296 RVA: 0x00238D9A File Offset: 0x00236F9A
		// (set) Token: 0x06004F49 RID: 20297 RVA: 0x00238D9D File Offset: 0x00236F9D
		[Browsable(false)]
		public new string LargeImage
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		// Token: 0x04002062 RID: 8290
		private string <<EMPTY_NAME>>;

		// Token: 0x04002063 RID: 8291
		private int <<EMPTY_NAME>>;

		// Token: 0x04002064 RID: 8292
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04002065 RID: 8293
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04002066 RID: 8294
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04002067 RID: 8295
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04002068 RID: 8296
		private EventString <<EMPTY_NAME>>;
	}
}
