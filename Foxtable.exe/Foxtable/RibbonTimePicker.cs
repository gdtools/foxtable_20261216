using System;
using System.ComponentModel;
using System.Data;
using System.Drawing.Design;

namespace Foxtable
{
	// Token: 0x02000492 RID: 1170
	[o_00__("3090")]
	[O000o00("RibbonTimePicker")]
	internal class RibbonTimePicker : RibbonItem
	{
		// Token: 0x06004F98 RID: 20376 RVA: 0x00239118 File Offset: 0x00237318
		public RibbonTimePicker(DataRow A_0) : base(A_0)
		{
			this.OoO0OoO.OO. = "标题:";
			this.OO_00.0Oo_O. = 60;
			O__OO0__O.oO_OO0.OOoOO.(this, A_0, false);
		}

		// Token: 0x17001150 RID: 4432
		// (get) Token: 0x06004F99 RID: 20377 RVA: 0x0023913C File Offset: 0x0023733C
		// (set) Token: 0x06004F9A RID: 20378 RVA: 0x00239157 File Offset: 0x00237357
		[DisplayName("标题")]
		[Category("属性")]
		[DefaultValue("标题:")]
		[o_oo_oOo__(1.1)]
		public string Label
		{
			get
			{
				if (this.OoO0OoO.OO. == null)
				{
					this.OoO0OoO.OO. = "";
				}
				return this.OoO0OoO.OO.;
			}
			set
			{
				this.OoO0OoO.OO. = value;
			}
		}

		// Token: 0x17001151 RID: 4433
		// (get) Token: 0x06004F9B RID: 20379 RVA: 0x00239160 File Offset: 0x00237360
		// (set) Token: 0x06004F9C RID: 20380 RVA: 0x00239168 File Offset: 0x00237368
		[DisplayName("初始值")]
		[Category("属性")]
		[o_oo_oOo__(1.2)]
		public TimeSpan Value
		{
			get
			{
				return this.OO_00.0Oo_O.;
			}
			set
			{
				this.OO_00.0Oo_O. = value;
			}
		}

		// Token: 0x17001152 RID: 4434
		// (get) Token: 0x06004F9D RID: 20381 RVA: 0x00239171 File Offset: 0x00237371
		// (set) Token: 0x06004F9E RID: 20382 RVA: 0x00239179 File Offset: 0x00237379
		[o_oo_oOo__(1.3)]
		[DisplayName("宽度")]
		[Category("属性")]
		public int TextAreaWidth
		{
			get
			{
				return this.OO_00.0Oo_O.;
			}
			set
			{
				this.OO_00.0Oo_O. = value;
			}
		}

		// Token: 0x17001153 RID: 4435
		// (get) Token: 0x06004F9F RID: 20383 RVA: 0x00239182 File Offset: 0x00237382
		// (set) Token: 0x06004FA0 RID: 20384 RVA: 0x0023918A File Offset: 0x0023738A
		[o_oo_oOo__(1.4)]
		[DisplayName("长时间格式")]
		[Category("属性")]
		public bool LongTimeFormat
		{
			get
			{
				return this.OO_00.0Oo_O.;
			}
			set
			{
				this.OO_00.0Oo_O. = value;
			}
		}

		// Token: 0x17001154 RID: 4436
		// (get) Token: 0x06004FA1 RID: 20385 RVA: 0x00239193 File Offset: 0x00237393
		// (set) Token: 0x06004FA2 RID: 20386 RVA: 0x0023919B File Offset: 0x0023739B
		[Description("取消修改后执行。")]
		[o_oo_oOo__(0.1)]
		[Category("事件")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[O0_O0O(true)]
		public EventString ChangeCanceled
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

		// Token: 0x17001155 RID: 4437
		// (get) Token: 0x06004FA3 RID: 20387 RVA: 0x002391A4 File Offset: 0x002373A4
		// (set) Token: 0x06004FA4 RID: 20388 RVA: 0x002391AC File Offset: 0x002373AC
		[Category("事件")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[o_oo_oOo__(0.2)]
		[Description("提交修改后执行。")]
		[O0_O0O(true)]
		public EventString ChangeCommitted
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

		// Token: 0x17001156 RID: 4438
		// (get) Token: 0x06004FA5 RID: 20389 RVA: 0x002391B5 File Offset: 0x002373B5
		// (set) Token: 0x06004FA6 RID: 20390 RVA: 0x002391BD File Offset: 0x002373BD
		[o_oo_oOo__(0.3)]
		[Category("事件")]
		[Description("值改变后执行。")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[O0_O0O(true)]
		public EventString ValueChanged
		{
			get
			{
				return this.o_0.0Oo_.;
			}
			set
			{
				this.o_0.0Oo_. = value;
			}
		}

		// Token: 0x17001157 RID: 4439
		// (get) Token: 0x06004FA7 RID: 20391 RVA: 0x002391C6 File Offset: 0x002373C6
		// (set) Token: 0x06004FA8 RID: 20392 RVA: 0x002391CE File Offset: 0x002373CE
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[o_oo_oOo__(0.4)]
		[Description("获得输入焦点后执行。")]
		[Category("事件")]
		[O0_O0O(true)]
		public EventString GotFocus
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

		// Token: 0x17001158 RID: 4440
		// (get) Token: 0x06004FA9 RID: 20393 RVA: 0x002391D7 File Offset: 0x002373D7
		// (set) Token: 0x06004FAA RID: 20394 RVA: 0x002391DF File Offset: 0x002373DF
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[Category("事件")]
		[Description("失去输入焦点后执行。")]
		[o_oo_oOo__(0.5)]
		[O0_O0O(true)]
		public EventString LostFocus
		{
			get
			{
				return this.o0_0oO._o.;
			}
			set
			{
				this.o0_0oO._o. = value;
			}
		}

		// Token: 0x17001159 RID: 4441
		// (get) Token: 0x06004FAB RID: 20395 RVA: 0x002391E8 File Offset: 0x002373E8
		// (set) Token: 0x06004FAC RID: 20396 RVA: 0x002391EB File Offset: 0x002373EB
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

		// Token: 0x04002089 RID: 8329
		private string <<EMPTY_NAME>>;

		// Token: 0x0400208A RID: 8330
		private TimeSpan <<EMPTY_NAME>>;

		// Token: 0x0400208B RID: 8331
		private int <<EMPTY_NAME>>;

		// Token: 0x0400208C RID: 8332
		private EventString <<EMPTY_NAME>>;

		// Token: 0x0400208D RID: 8333
		private EventString <<EMPTY_NAME>>;

		// Token: 0x0400208E RID: 8334
		private EventString <<EMPTY_NAME>>;

		// Token: 0x0400208F RID: 8335
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04002090 RID: 8336
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04002091 RID: 8337
		private bool <<EMPTY_NAME>>;
	}
}
