using System;
using System.ComponentModel;
using System.Data;
using System.Drawing.Design;

namespace Foxtable
{
	// Token: 0x02000491 RID: 1169
	[o_00__("2039")]
	[O000o00("RibbonProgressBar")]
	internal class RibbonProgressBar : RibbonItem
	{
		// Token: 0x06004F83 RID: 20355 RVA: 0x00239048 File Offset: 0x00237248
		public RibbonProgressBar(DataRow A_0) : base(A_0)
		{
			this.O0O.O__00__Oo0. = 80;
			this.ooOoo0.O. = 12;
			this.oO0_0.o0Oo__. = 100;
			this.O0Oo.O. = 0;
			O__OO0__O.oO_OO0.OOoOO.(this, A_0, false);
		}

		// Token: 0x17001146 RID: 4422
		// (get) Token: 0x06004F84 RID: 20356 RVA: 0x00239078 File Offset: 0x00237278
		// (set) Token: 0x06004F85 RID: 20357 RVA: 0x00239080 File Offset: 0x00237280
		[o_oo_oOo__(1.3)]
		[Category("属性")]
		[DisplayName("宽度")]
		public int Width
		{
			get
			{
				return this.O0O.O__00__Oo0.;
			}
			set
			{
				this.O0O.O__00__Oo0. = value;
			}
		}

		// Token: 0x17001147 RID: 4423
		// (get) Token: 0x06004F86 RID: 20358 RVA: 0x00239089 File Offset: 0x00237289
		// (set) Token: 0x06004F87 RID: 20359 RVA: 0x00239091 File Offset: 0x00237291
		[o_oo_oOo__(1.301)]
		[DisplayName("高度")]
		[DefaultValue(12)]
		[Category("属性")]
		public int Height
		{
			get
			{
				return this.ooOoo0.O.;
			}
			set
			{
				value = Math.Min(24, Math.Max(5, value));
				this.ooOoo0.O. = value;
			}
		}

		// Token: 0x17001148 RID: 4424
		// (get) Token: 0x06004F88 RID: 20360 RVA: 0x002390AA File Offset: 0x002372AA
		// (set) Token: 0x06004F89 RID: 20361 RVA: 0x002390B2 File Offset: 0x002372B2
		[o_oo_oOo__(1.31)]
		[DefaultValue(0)]
		[Category("属性")]
		[DisplayName("最小值")]
		public int Minimum
		{
			get
			{
				return this.O0Oo.O.;
			}
			set
			{
				this.O0Oo.O. = value;
			}
		}

		// Token: 0x17001149 RID: 4425
		// (get) Token: 0x06004F8A RID: 20362 RVA: 0x002390BB File Offset: 0x002372BB
		// (set) Token: 0x06004F8B RID: 20363 RVA: 0x002390C3 File Offset: 0x002372C3
		[o_oo_oOo__(1.32)]
		[Category("属性")]
		[DisplayName("最大值")]
		[DefaultValue(100)]
		public int Maximum
		{
			get
			{
				return this.oO0_0.o0Oo__.;
			}
			set
			{
				this.oO0_0.o0Oo__. = value;
			}
		}

		// Token: 0x1700114A RID: 4426
		// (get) Token: 0x06004F8C RID: 20364 RVA: 0x002390CC File Offset: 0x002372CC
		// (set) Token: 0x06004F8D RID: 20365 RVA: 0x002390D4 File Offset: 0x002372D4
		[o_oo_oOo__(1.4)]
		[DisplayName("初始值")]
		[DefaultValue(0)]
		[Category("属性")]
		public int Value
		{
			get
			{
				return this.O0oOo00_._.;
			}
			set
			{
				this.O0oOo00_._. = value;
			}
		}

		// Token: 0x1700114B RID: 4427
		// (get) Token: 0x06004F8E RID: 20366 RVA: 0x002390DD File Offset: 0x002372DD
		// (set) Token: 0x06004F8F RID: 20367 RVA: 0x002390E5 File Offset: 0x002372E5
		[o_oo_oOo__(0.3)]
		[Category("事件")]
		[Description("当前值改变后执行。")]
		[O0_O0O(true)]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		public EventString ValueChanged
		{
			get
			{
				return this.O0O.O__00__Oo0.;
			}
			set
			{
				this.O0O.O__00__Oo0. = value;
			}
		}

		// Token: 0x1700114C RID: 4428
		// (get) Token: 0x06004F90 RID: 20368 RVA: 0x002390EE File Offset: 0x002372EE
		// (set) Token: 0x06004F91 RID: 20369 RVA: 0x002390F1 File Offset: 0x002372F1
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

		// Token: 0x1700114D RID: 4429
		// (get) Token: 0x06004F92 RID: 20370 RVA: 0x002390F3 File Offset: 0x002372F3
		// (set) Token: 0x06004F93 RID: 20371 RVA: 0x002390F6 File Offset: 0x002372F6
		[Browsable(false)]
		public new string SmallImage
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		// Token: 0x1700114E RID: 4430
		// (get) Token: 0x06004F94 RID: 20372 RVA: 0x002390F8 File Offset: 0x002372F8
		// (set) Token: 0x06004F95 RID: 20373 RVA: 0x00239106 File Offset: 0x00237306
		[Browsable(false)]
		public new bool AutoHideText
		{
			get
			{
				bool result;
				return result;
			}
			set
			{
			}
		}

		// Token: 0x1700114F RID: 4431
		// (get) Token: 0x06004F96 RID: 20374 RVA: 0x00239108 File Offset: 0x00237308
		// (set) Token: 0x06004F97 RID: 20375 RVA: 0x00239116 File Offset: 0x00237316
		[Browsable(false)]
		public new TextImageRelationEnum TextImageRelation
		{
			get
			{
				TextImageRelationEnum result;
				return result;
			}
			set
			{
			}
		}

		// Token: 0x04002083 RID: 8323
		private int <<EMPTY_NAME>>;

		// Token: 0x04002084 RID: 8324
		private int <<EMPTY_NAME>>;

		// Token: 0x04002085 RID: 8325
		private int <<EMPTY_NAME>>;

		// Token: 0x04002086 RID: 8326
		private int <<EMPTY_NAME>>;

		// Token: 0x04002087 RID: 8327
		private int <<EMPTY_NAME>>;

		// Token: 0x04002088 RID: 8328
		private EventString <<EMPTY_NAME>>;
	}
}
