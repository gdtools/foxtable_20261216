using System;
using System.ComponentModel;
using System.Data;
using System.Drawing.Design;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x02000490 RID: 1168
	[O000o00("RibbonNumericBox")]
	[o_00__("2037")]
	internal class RibbonNumericBox : RibbonItem
	{
		// Token: 0x06004F6A RID: 20330 RVA: 0x00238F14 File Offset: 0x00237114
		public RibbonNumericBox(DataRow A_0) : base(A_0)
		{
			this.oO.o_0O_o_. = "数值:";
			this.oO.o_0O_o_. = 50;
			this.oO.o_0O_o_. = 100m;
			this.o00oO.o_0O. = 0m;
			this.oOOo0o.O0_o_oo. = 1m;
			O__OO0__O.oO_OO0.OOoOO.(this, A_0, false);
		}

		// Token: 0x1700113A RID: 4410
		// (get) Token: 0x06004F6B RID: 20331 RVA: 0x00238F68 File Offset: 0x00237168
		// (set) Token: 0x06004F6C RID: 20332 RVA: 0x00238F70 File Offset: 0x00237170
		[DefaultValue("数值:")]
		[DisplayName("标题")]
		[o_oo_oOo__(1.1)]
		[Category("属性")]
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

		// Token: 0x1700113B RID: 4411
		// (get) Token: 0x06004F6D RID: 20333 RVA: 0x00238F79 File Offset: 0x00237179
		// (set) Token: 0x06004F6E RID: 20334 RVA: 0x00238F81 File Offset: 0x00237181
		[Category("属性")]
		[DisplayName("宽度")]
		[o_oo_oOo__(1.3)]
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

		// Token: 0x1700113C RID: 4412
		// (get) Token: 0x06004F6F RID: 20335 RVA: 0x00238F8A File Offset: 0x0023718A
		// (set) Token: 0x06004F70 RID: 20336 RVA: 0x00238F92 File Offset: 0x00237192
		[DefaultValue(0)]
		[o_oo_oOo__(1.31)]
		[DisplayName("最小值")]
		[Category("属性")]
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

		// Token: 0x1700113D RID: 4413
		// (get) Token: 0x06004F71 RID: 20337 RVA: 0x00238F9B File Offset: 0x0023719B
		// (set) Token: 0x06004F72 RID: 20338 RVA: 0x00238FA3 File Offset: 0x002371A3
		[DefaultValue(100)]
		[o_oo_oOo__(1.32)]
		[Category("属性")]
		[DisplayName("最大值")]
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

		// Token: 0x1700113E RID: 4414
		// (get) Token: 0x06004F73 RID: 20339 RVA: 0x00238FAC File Offset: 0x002371AC
		// (set) Token: 0x06004F74 RID: 20340 RVA: 0x00238FB4 File Offset: 0x002371B4
		[DisplayName("初始值")]
		[o_oo_oOo__(1.4)]
		[Category("属性")]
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

		// Token: 0x1700113F RID: 4415
		// (get) Token: 0x06004F75 RID: 20341 RVA: 0x00238FDD File Offset: 0x002371DD
		// (set) Token: 0x06004F76 RID: 20342 RVA: 0x00238FE5 File Offset: 0x002371E5
		[DisplayName("微调增幅")]
		[o_oo_oOo__(1.5)]
		[DefaultValue(1)]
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

		// Token: 0x17001140 RID: 4416
		// (get) Token: 0x06004F77 RID: 20343 RVA: 0x00238FEE File Offset: 0x002371EE
		// (set) Token: 0x06004F78 RID: 20344 RVA: 0x00238FF6 File Offset: 0x002371F6
		[o_oo_oOo__(0.1)]
		[Category("事件")]
		[Description("取消修改后执行。")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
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

		// Token: 0x17001141 RID: 4417
		// (get) Token: 0x06004F79 RID: 20345 RVA: 0x00238FFF File Offset: 0x002371FF
		// (set) Token: 0x06004F7A RID: 20346 RVA: 0x00239007 File Offset: 0x00237207
		[o_oo_oOo__(0.2)]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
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

		// Token: 0x17001142 RID: 4418
		// (get) Token: 0x06004F7B RID: 20347 RVA: 0x00239010 File Offset: 0x00237210
		// (set) Token: 0x06004F7C RID: 20348 RVA: 0x00239018 File Offset: 0x00237218
		[o_oo_oOo__(0.3)]
		[Description("值改变后执行。")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[Category("事件")]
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

		// Token: 0x17001143 RID: 4419
		// (get) Token: 0x06004F7D RID: 20349 RVA: 0x00239021 File Offset: 0x00237221
		// (set) Token: 0x06004F7E RID: 20350 RVA: 0x00239029 File Offset: 0x00237229
		[Description("获得输入焦点后执行。")]
		[Category("事件")]
		[o_oo_oOo__(0.4)]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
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

		// Token: 0x17001144 RID: 4420
		// (get) Token: 0x06004F7F RID: 20351 RVA: 0x00239032 File Offset: 0x00237232
		// (set) Token: 0x06004F80 RID: 20352 RVA: 0x0023903A File Offset: 0x0023723A
		[Description("失去输入焦点后执行。")]
		[o_oo_oOo__(0.5)]
		[Category("事件")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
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

		// Token: 0x17001145 RID: 4421
		// (get) Token: 0x06004F81 RID: 20353 RVA: 0x00239043 File Offset: 0x00237243
		// (set) Token: 0x06004F82 RID: 20354 RVA: 0x00239046 File Offset: 0x00237246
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

		// Token: 0x04002078 RID: 8312
		private string <<EMPTY_NAME>>;

		// Token: 0x04002079 RID: 8313
		private int <<EMPTY_NAME>>;

		// Token: 0x0400207A RID: 8314
		private string <<EMPTY_NAME>>;

		// Token: 0x0400207B RID: 8315
		private decimal <<EMPTY_NAME>>;

		// Token: 0x0400207C RID: 8316
		private decimal <<EMPTY_NAME>>;

		// Token: 0x0400207D RID: 8317
		private decimal <<EMPTY_NAME>>;

		// Token: 0x0400207E RID: 8318
		private EventString <<EMPTY_NAME>>;

		// Token: 0x0400207F RID: 8319
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04002080 RID: 8320
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04002081 RID: 8321
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04002082 RID: 8322
		private EventString <<EMPTY_NAME>>;
	}
}
