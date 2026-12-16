using System;
using System.ComponentModel;
using System.Data;
using System.Drawing.Design;

namespace Foxtable
{
	// Token: 0x0200048A RID: 1162
	[o_00__("1112")]
	[O000o00("RibbonTextBox")]
	internal class RibbonTextBox : RibbonItem
	{
		// Token: 0x06004F1F RID: 20255 RVA: 0x00238BD2 File Offset: 0x00236DD2
		public RibbonTextBox(DataRow A_0) : base(A_0)
		{
			this.Oo.ooo. = "标题:";
			this.OoO0OoO.OO. = 60;
			O__OO0__O.oO_OO0.OOoOO.(this, A_0, false);
		}

		// Token: 0x17001117 RID: 4375
		// (get) Token: 0x06004F20 RID: 20256 RVA: 0x00238BF6 File Offset: 0x00236DF6
		// (set) Token: 0x06004F21 RID: 20257 RVA: 0x00238C11 File Offset: 0x00236E11
		[DefaultValue("标题:")]
		[o_oo_oOo__(1.1)]
		[Category("属性")]
		[DisplayName("标题")]
		public string Label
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

		// Token: 0x17001118 RID: 4376
		// (get) Token: 0x06004F22 RID: 20258 RVA: 0x00238C1A File Offset: 0x00236E1A
		// (set) Token: 0x06004F23 RID: 20259 RVA: 0x00238C22 File Offset: 0x00236E22
		[Category("属性")]
		[o_oo_oOo__(1.2)]
		[DisplayName("内容")]
		public string Text
		{
			get
			{
				return this.O.0o_.;
			}
			set
			{
				this.O.0o_. = value;
			}
		}

		// Token: 0x17001119 RID: 4377
		// (get) Token: 0x06004F24 RID: 20260 RVA: 0x00238C2B File Offset: 0x00236E2B
		// (set) Token: 0x06004F25 RID: 20261 RVA: 0x00238C33 File Offset: 0x00236E33
		[DisplayName("宽度")]
		[o_oo_oOo__(1.3)]
		[Category("属性")]
		public int TextAreaWidth
		{
			get
			{
				return this.OoO0OoO.OO.;
			}
			set
			{
				this.OoO0OoO.OO. = value;
			}
		}

		// Token: 0x1700111A RID: 4378
		// (get) Token: 0x06004F26 RID: 20262 RVA: 0x00238C3C File Offset: 0x00236E3C
		// (set) Token: 0x06004F27 RID: 20263 RVA: 0x00238C44 File Offset: 0x00236E44
		[o_oo_oOo__(1.4)]
		[DisplayName("最大长度")]
		[Description("允许输入内容的最大长度")]
		[DefaultValue(0)]
		[Category("属性")]
		public int MaxLength
		{
			get
			{
				return this.O.0o_.;
			}
			set
			{
				this.O.0o_. = value;
			}
		}

		// Token: 0x1700111B RID: 4379
		// (get) Token: 0x06004F28 RID: 20264 RVA: 0x00238C4D File Offset: 0x00236E4D
		// (set) Token: 0x06004F29 RID: 20265 RVA: 0x00238C55 File Offset: 0x00236E55
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[Category("事件")]
		[o_oo_oOo__(0.1)]
		[Description("取消修改后执行。")]
		[O0_O0O(true)]
		public EventString ChangeCanceled
		{
			get
			{
				return this.Oo.ooo.;
			}
			set
			{
				this.Oo.ooo. = value;
			}
		}

		// Token: 0x1700111C RID: 4380
		// (get) Token: 0x06004F2A RID: 20266 RVA: 0x00238C5E File Offset: 0x00236E5E
		// (set) Token: 0x06004F2B RID: 20267 RVA: 0x00238C66 File Offset: 0x00236E66
		[Category("事件")]
		[Description("提交修改后执行。")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[o_oo_oOo__(0.2)]
		[O0_O0O(true)]
		public EventString ChangeCommitted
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

		// Token: 0x1700111D RID: 4381
		// (get) Token: 0x06004F2C RID: 20268 RVA: 0x00238C6F File Offset: 0x00236E6F
		// (set) Token: 0x06004F2D RID: 20269 RVA: 0x00238C77 File Offset: 0x00236E77
		[Description("内容改变后执行。")]
		[o_oo_oOo__(0.3)]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[Category("事件")]
		[O0_O0O(true)]
		public EventString TextChanged
		{
			get
			{
				return this.o00o_.OOoo.;
			}
			set
			{
				this.o00o_.OOoo. = value;
			}
		}

		// Token: 0x1700111E RID: 4382
		// (get) Token: 0x06004F2E RID: 20270 RVA: 0x00238C80 File Offset: 0x00236E80
		// (set) Token: 0x06004F2F RID: 20271 RVA: 0x00238C88 File Offset: 0x00236E88
		[Description("获得输入焦点后执行。")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[Category("事件")]
		[o_oo_oOo__(0.4)]
		[O0_O0O(true)]
		public EventString GotFocus
		{
			get
			{
				return this.oo0._oo_.;
			}
			set
			{
				this.oo0._oo_. = value;
			}
		}

		// Token: 0x1700111F RID: 4383
		// (get) Token: 0x06004F30 RID: 20272 RVA: 0x00238C91 File Offset: 0x00236E91
		// (set) Token: 0x06004F31 RID: 20273 RVA: 0x00238C99 File Offset: 0x00236E99
		[Category("事件")]
		[O0_O0O(true)]
		[o_oo_oOo__(0.5)]
		[Description("失去输入焦点后执行。")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		public EventString LostFocus
		{
			get
			{
				return this.O0O0OO00.O.;
			}
			set
			{
				this.O0O0OO00.O. = value;
			}
		}

		// Token: 0x17001120 RID: 4384
		// (get) Token: 0x06004F32 RID: 20274 RVA: 0x00238CA2 File Offset: 0x00236EA2
		// (set) Token: 0x06004F33 RID: 20275 RVA: 0x00238CA5 File Offset: 0x00236EA5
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

		// Token: 0x04002058 RID: 8280
		private string <<EMPTY_NAME>>;

		// Token: 0x04002059 RID: 8281
		private string <<EMPTY_NAME>>;

		// Token: 0x0400205A RID: 8282
		private int <<EMPTY_NAME>>;

		// Token: 0x0400205B RID: 8283
		private int <<EMPTY_NAME>>;

		// Token: 0x0400205C RID: 8284
		private EventString <<EMPTY_NAME>>;

		// Token: 0x0400205D RID: 8285
		private EventString <<EMPTY_NAME>>;

		// Token: 0x0400205E RID: 8286
		private EventString <<EMPTY_NAME>>;

		// Token: 0x0400205F RID: 8287
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04002060 RID: 8288
		private EventString <<EMPTY_NAME>>;
	}
}
