using System;
using System.ComponentModel;
using System.Data;
using System.Drawing.Design;

namespace Foxtable
{
	// Token: 0x02000478 RID: 1144
	[O000o00("RibbonTextBox")]
	[o_00__("1112")]
	internal class RibbonTextBox : RibbonItem
	{
		// Token: 0x06004C66 RID: 19558 RVA: 0x00201BF8 File Offset: 0x001FFDF8
		public RibbonTextBox(DataRow A_0) : base(A_0)
		{
			this.Oo.ooo. = "标题:";
			this.OoO0OoO.OO. = 60;
			O__OO0__O.oO_OO0.OOoOO.(this, A_0, false);
		}

		// Token: 0x17001112 RID: 4370
		// (get) Token: 0x06004C67 RID: 19559 RVA: 0x00201C1C File Offset: 0x001FFE1C
		// (set) Token: 0x06004C68 RID: 19560 RVA: 0x00201C37 File Offset: 0x001FFE37
		[Category("属性")]
		[DefaultValue("标题:")]
		[o_oo_oOo__(1.1)]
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

		// Token: 0x17001113 RID: 4371
		// (get) Token: 0x06004C69 RID: 19561 RVA: 0x00201C40 File Offset: 0x001FFE40
		// (set) Token: 0x06004C6A RID: 19562 RVA: 0x00201C48 File Offset: 0x001FFE48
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

		// Token: 0x17001114 RID: 4372
		// (get) Token: 0x06004C6B RID: 19563 RVA: 0x00201C51 File Offset: 0x001FFE51
		// (set) Token: 0x06004C6C RID: 19564 RVA: 0x00201C59 File Offset: 0x001FFE59
		[DisplayName("宽度")]
		[Category("属性")]
		[o_oo_oOo__(1.3)]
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

		// Token: 0x17001115 RID: 4373
		// (get) Token: 0x06004C6D RID: 19565 RVA: 0x00201C62 File Offset: 0x001FFE62
		// (set) Token: 0x06004C6E RID: 19566 RVA: 0x00201C6A File Offset: 0x001FFE6A
		[o_oo_oOo__(1.4)]
		[Description("允许输入内容的最大长度")]
		[DefaultValue(0)]
		[Category("属性")]
		[DisplayName("最大长度")]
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

		// Token: 0x17001116 RID: 4374
		// (get) Token: 0x06004C6F RID: 19567 RVA: 0x00201C73 File Offset: 0x001FFE73
		// (set) Token: 0x06004C70 RID: 19568 RVA: 0x00201C7B File Offset: 0x001FFE7B
		[Description("取消修改后执行。")]
		[o_oo_oOo__(0.1)]
		[Category("事件")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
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

		// Token: 0x17001117 RID: 4375
		// (get) Token: 0x06004C71 RID: 19569 RVA: 0x00201C84 File Offset: 0x001FFE84
		// (set) Token: 0x06004C72 RID: 19570 RVA: 0x00201C8C File Offset: 0x001FFE8C
		[o_oo_oOo__(0.2)]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[Category("事件")]
		[Description("提交修改后执行。")]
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

		// Token: 0x17001118 RID: 4376
		// (get) Token: 0x06004C73 RID: 19571 RVA: 0x00201C95 File Offset: 0x001FFE95
		// (set) Token: 0x06004C74 RID: 19572 RVA: 0x00201C9D File Offset: 0x001FFE9D
		[o_oo_oOo__(0.3)]
		[Description("内容改变后执行。")]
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

		// Token: 0x17001119 RID: 4377
		// (get) Token: 0x06004C75 RID: 19573 RVA: 0x00201CA6 File Offset: 0x001FFEA6
		// (set) Token: 0x06004C76 RID: 19574 RVA: 0x00201CAE File Offset: 0x001FFEAE
		[o_oo_oOo__(0.4)]
		[Category("事件")]
		[Description("获得输入焦点后执行。")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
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

		// Token: 0x1700111A RID: 4378
		// (get) Token: 0x06004C77 RID: 19575 RVA: 0x00201CB7 File Offset: 0x001FFEB7
		// (set) Token: 0x06004C78 RID: 19576 RVA: 0x00201CBF File Offset: 0x001FFEBF
		[Description("失去输入焦点后执行。")]
		[O0_O0O(true)]
		[Category("事件")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[o_oo_oOo__(0.5)]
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

		// Token: 0x1700111B RID: 4379
		// (get) Token: 0x06004C79 RID: 19577 RVA: 0x00201CC8 File Offset: 0x001FFEC8
		// (set) Token: 0x06004C7A RID: 19578 RVA: 0x00201CCB File Offset: 0x001FFECB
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

		// Token: 0x04001F68 RID: 8040
		private string <<EMPTY_NAME>>;

		// Token: 0x04001F69 RID: 8041
		private string <<EMPTY_NAME>>;

		// Token: 0x04001F6A RID: 8042
		private int <<EMPTY_NAME>>;

		// Token: 0x04001F6B RID: 8043
		private int <<EMPTY_NAME>>;

		// Token: 0x04001F6C RID: 8044
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04001F6D RID: 8045
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04001F6E RID: 8046
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04001F6F RID: 8047
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04001F70 RID: 8048
		private EventString <<EMPTY_NAME>>;
	}
}
