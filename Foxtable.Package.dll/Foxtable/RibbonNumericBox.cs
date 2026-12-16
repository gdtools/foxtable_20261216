using System;
using System.ComponentModel;
using System.Data;
using System.Drawing.Design;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x0200047E RID: 1150
	[O000o00("RibbonNumericBox")]
	[o_00__("2037")]
	internal class RibbonNumericBox : RibbonItem
	{
		// Token: 0x06004CB1 RID: 19633 RVA: 0x00201F3C File Offset: 0x0020013C
		public RibbonNumericBox(DataRow A_0) : base(A_0)
		{
			this.oO.o_0O_o_. = "数值:";
			this.oO.o_0O_o_. = 50;
			this.oO.o_0O_o_. = 100m;
			this.o00oO.o_0O. = 0m;
			this.oOOo0o.O0_o_oo. = 1m;
			O__OO0__O.oO_OO0.OOoOO.(this, A_0, false);
		}

		// Token: 0x17001135 RID: 4405
		// (get) Token: 0x06004CB2 RID: 19634 RVA: 0x00201F90 File Offset: 0x00200190
		// (set) Token: 0x06004CB3 RID: 19635 RVA: 0x00201F98 File Offset: 0x00200198
		[o_oo_oOo__(1.1)]
		[Category("属性")]
		[DisplayName("标题")]
		[DefaultValue("数值:")]
		public string Label
		{
			get
			{
				return this.oO.o_0O_o_.;
			}
			set
			{
				this.oO.o_0O_o_. = value;
			}
		}

		// Token: 0x17001136 RID: 4406
		// (get) Token: 0x06004CB4 RID: 19636 RVA: 0x00201FA1 File Offset: 0x002001A1
		// (set) Token: 0x06004CB5 RID: 19637 RVA: 0x00201FA9 File Offset: 0x002001A9
		[DisplayName("宽度")]
		[o_oo_oOo__(1.3)]
		[Category("属性")]
		public int TextAreaWidth
		{
			get
			{
				return this.oO.o_0O_o_.;
			}
			set
			{
				this.oO.o_0O_o_. = value;
			}
		}

		// Token: 0x17001137 RID: 4407
		// (get) Token: 0x06004CB6 RID: 19638 RVA: 0x00201FB2 File Offset: 0x002001B2
		// (set) Token: 0x06004CB7 RID: 19639 RVA: 0x00201FBA File Offset: 0x002001BA
		[DisplayName("最小值")]
		[o_oo_oOo__(1.31)]
		[Category("属性")]
		[DefaultValue(0)]
		public decimal Minimum
		{
			get
			{
				return this.o00oO.o_0O.;
			}
			set
			{
				this.o00oO.o_0O. = value;
			}
		}

		// Token: 0x17001138 RID: 4408
		// (get) Token: 0x06004CB8 RID: 19640 RVA: 0x00201FC3 File Offset: 0x002001C3
		// (set) Token: 0x06004CB9 RID: 19641 RVA: 0x00201FCB File Offset: 0x002001CB
		[o_oo_oOo__(1.32)]
		[DefaultValue(100)]
		[DisplayName("最大值")]
		[Category("属性")]
		public decimal Maximum
		{
			get
			{
				return this.oO.o_0O_o_.;
			}
			set
			{
				this.oO.o_0O_o_. = value;
			}
		}

		// Token: 0x17001139 RID: 4409
		// (get) Token: 0x06004CBA RID: 19642 RVA: 0x00201FD4 File Offset: 0x002001D4
		// (set) Token: 0x06004CBB RID: 19643 RVA: 0x00201FDC File Offset: 0x002001DC
		[Category("属性")]
		[DisplayName("初始值")]
		[o_oo_oOo__(1.4)]
		public string Value
		{
			get
			{
				return this.o00oO.o_0O.;
			}
			set
			{
				if (Versioned.IsNumeric(value))
				{
					this.o00oO.o_0O. = Conversion.Val(value).ToString();
				}
			}
		}

		// Token: 0x1700113A RID: 4410
		// (get) Token: 0x06004CBC RID: 19644 RVA: 0x00202005 File Offset: 0x00200205
		// (set) Token: 0x06004CBD RID: 19645 RVA: 0x0020200D File Offset: 0x0020020D
		[DefaultValue(1)]
		[o_oo_oOo__(1.5)]
		[DisplayName("微调增幅")]
		[Category("属性")]
		public decimal Increment
		{
			get
			{
				return this.oOOo0o.O0_o_oo.;
			}
			set
			{
				this.oOOo0o.O0_o_oo. = value;
			}
		}

		// Token: 0x1700113B RID: 4411
		// (get) Token: 0x06004CBE RID: 19646 RVA: 0x00202016 File Offset: 0x00200216
		// (set) Token: 0x06004CBF RID: 19647 RVA: 0x0020201E File Offset: 0x0020021E
		[o_oo_oOo__(0.1)]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[Category("事件")]
		[Description("取消修改后执行。")]
		[O0_O0O(true)]
		public EventString ChangeCanceled
		{
			get
			{
				return this.O0.0O_0o_o_O_.;
			}
			set
			{
				this.O0.0O_0o_o_O_. = value;
			}
		}

		// Token: 0x1700113C RID: 4412
		// (get) Token: 0x06004CC0 RID: 19648 RVA: 0x00202027 File Offset: 0x00200227
		// (set) Token: 0x06004CC1 RID: 19649 RVA: 0x0020202F File Offset: 0x0020022F
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[o_oo_oOo__(0.2)]
		[Category("事件")]
		[Description("提交修改后执行。")]
		[O0_O0O(true)]
		public EventString ChangeCommitted
		{
			get
			{
				return this.o00oO.o_0O.;
			}
			set
			{
				this.o00oO.o_0O. = value;
			}
		}

		// Token: 0x1700113D RID: 4413
		// (get) Token: 0x06004CC2 RID: 19650 RVA: 0x00202038 File Offset: 0x00200238
		// (set) Token: 0x06004CC3 RID: 19651 RVA: 0x00202040 File Offset: 0x00200240
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[o_oo_oOo__(0.3)]
		[Category("事件")]
		[Description("值改变后执行。")]
		[O0_O0O(true)]
		public EventString ValueChanged
		{
			get
			{
				return this.oOOo0o.O0_o_oo.;
			}
			set
			{
				this.oOOo0o.O0_o_oo. = value;
			}
		}

		// Token: 0x1700113E RID: 4414
		// (get) Token: 0x06004CC4 RID: 19652 RVA: 0x00202049 File Offset: 0x00200249
		// (set) Token: 0x06004CC5 RID: 19653 RVA: 0x00202051 File Offset: 0x00200251
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[o_oo_oOo__(0.4)]
		[Category("事件")]
		[Description("获得输入焦点后执行。")]
		[O0_O0O(true)]
		public EventString GotFocus
		{
			get
			{
				return this.O_.0o__oO_oO.;
			}
			set
			{
				this.O_.0o__oO_oO. = value;
			}
		}

		// Token: 0x1700113F RID: 4415
		// (get) Token: 0x06004CC6 RID: 19654 RVA: 0x0020205A File Offset: 0x0020025A
		// (set) Token: 0x06004CC7 RID: 19655 RVA: 0x00202062 File Offset: 0x00200262
		[Description("失去输入焦点后执行。")]
		[o_oo_oOo__(0.5)]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[Category("事件")]
		[O0_O0O(true)]
		public EventString LostFocus
		{
			get
			{
				return this.o0O_0.O0_Oo_.;
			}
			set
			{
				this.o0O_0.O0_Oo_. = value;
			}
		}

		// Token: 0x17001140 RID: 4416
		// (get) Token: 0x06004CC8 RID: 19656 RVA: 0x0020206B File Offset: 0x0020026B
		// (set) Token: 0x06004CC9 RID: 19657 RVA: 0x0020206E File Offset: 0x0020026E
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

		// Token: 0x04001F88 RID: 8072
		private string <<EMPTY_NAME>>;

		// Token: 0x04001F89 RID: 8073
		private int <<EMPTY_NAME>>;

		// Token: 0x04001F8A RID: 8074
		private string <<EMPTY_NAME>>;

		// Token: 0x04001F8B RID: 8075
		private decimal <<EMPTY_NAME>>;

		// Token: 0x04001F8C RID: 8076
		private decimal <<EMPTY_NAME>>;

		// Token: 0x04001F8D RID: 8077
		private decimal <<EMPTY_NAME>>;

		// Token: 0x04001F8E RID: 8078
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04001F8F RID: 8079
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04001F90 RID: 8080
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04001F91 RID: 8081
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04001F92 RID: 8082
		private EventString <<EMPTY_NAME>>;
	}
}
