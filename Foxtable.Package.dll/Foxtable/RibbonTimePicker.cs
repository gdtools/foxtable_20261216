using System;
using System.ComponentModel;
using System.Data;
using System.Drawing.Design;

namespace Foxtable
{
	// Token: 0x02000480 RID: 1152
	[O000o00("RibbonTimePicker")]
	[o_00__("3090")]
	internal class RibbonTimePicker : RibbonItem
	{
		// Token: 0x06004CDF RID: 19679 RVA: 0x00202140 File Offset: 0x00200340
		public RibbonTimePicker(DataRow A_0) : base(A_0)
		{
			this.OoO0OoO.OO. = "标题:";
			this.OO_00.0Oo_O. = 60;
			O__OO0__O.oO_OO0.OOoOO.(this, A_0, false);
		}

		// Token: 0x1700114B RID: 4427
		// (get) Token: 0x06004CE0 RID: 19680 RVA: 0x00202164 File Offset: 0x00200364
		// (set) Token: 0x06004CE1 RID: 19681 RVA: 0x0020217F File Offset: 0x0020037F
		[DefaultValue("标题:")]
		[Category("属性")]
		[o_oo_oOo__(1.1)]
		[DisplayName("标题")]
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

		// Token: 0x1700114C RID: 4428
		// (get) Token: 0x06004CE2 RID: 19682 RVA: 0x00202188 File Offset: 0x00200388
		// (set) Token: 0x06004CE3 RID: 19683 RVA: 0x00202190 File Offset: 0x00200390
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

		// Token: 0x1700114D RID: 4429
		// (get) Token: 0x06004CE4 RID: 19684 RVA: 0x00202199 File Offset: 0x00200399
		// (set) Token: 0x06004CE5 RID: 19685 RVA: 0x002021A1 File Offset: 0x002003A1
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

		// Token: 0x1700114E RID: 4430
		// (get) Token: 0x06004CE6 RID: 19686 RVA: 0x002021AA File Offset: 0x002003AA
		// (set) Token: 0x06004CE7 RID: 19687 RVA: 0x002021B2 File Offset: 0x002003B2
		[DisplayName("长时间格式")]
		[o_oo_oOo__(1.4)]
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

		// Token: 0x1700114F RID: 4431
		// (get) Token: 0x06004CE8 RID: 19688 RVA: 0x002021BB File Offset: 0x002003BB
		// (set) Token: 0x06004CE9 RID: 19689 RVA: 0x002021C3 File Offset: 0x002003C3
		[o_oo_oOo__(0.1)]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[Category("事件")]
		[Description("取消修改后执行。")]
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

		// Token: 0x17001150 RID: 4432
		// (get) Token: 0x06004CEA RID: 19690 RVA: 0x002021CC File Offset: 0x002003CC
		// (set) Token: 0x06004CEB RID: 19691 RVA: 0x002021D4 File Offset: 0x002003D4
		[Description("提交修改后执行。")]
		[o_oo_oOo__(0.2)]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[Category("事件")]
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

		// Token: 0x17001151 RID: 4433
		// (get) Token: 0x06004CEC RID: 19692 RVA: 0x002021DD File Offset: 0x002003DD
		// (set) Token: 0x06004CED RID: 19693 RVA: 0x002021E5 File Offset: 0x002003E5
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

		// Token: 0x17001152 RID: 4434
		// (get) Token: 0x06004CEE RID: 19694 RVA: 0x002021EE File Offset: 0x002003EE
		// (set) Token: 0x06004CEF RID: 19695 RVA: 0x002021F6 File Offset: 0x002003F6
		[o_oo_oOo__(0.4)]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[Category("事件")]
		[Description("获得输入焦点后执行。")]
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

		// Token: 0x17001153 RID: 4435
		// (get) Token: 0x06004CF0 RID: 19696 RVA: 0x002021FF File Offset: 0x002003FF
		// (set) Token: 0x06004CF1 RID: 19697 RVA: 0x00202207 File Offset: 0x00200407
		[o_oo_oOo__(0.5)]
		[Description("失去输入焦点后执行。")]
		[O0_O0O(true)]
		[Category("事件")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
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

		// Token: 0x17001154 RID: 4436
		// (get) Token: 0x06004CF2 RID: 19698 RVA: 0x00202210 File Offset: 0x00200410
		// (set) Token: 0x06004CF3 RID: 19699 RVA: 0x00202213 File Offset: 0x00200413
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

		// Token: 0x04001F99 RID: 8089
		private string <<EMPTY_NAME>>;

		// Token: 0x04001F9A RID: 8090
		private TimeSpan <<EMPTY_NAME>>;

		// Token: 0x04001F9B RID: 8091
		private int <<EMPTY_NAME>>;

		// Token: 0x04001F9C RID: 8092
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04001F9D RID: 8093
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04001F9E RID: 8094
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04001F9F RID: 8095
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04001FA0 RID: 8096
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04001FA1 RID: 8097
		private bool <<EMPTY_NAME>>;
	}
}
