using System;
using System.ComponentModel;
using System.Data;
using System.Drawing.Design;

namespace Foxtable
{
	// Token: 0x0200047F RID: 1151
	[O000o00("RibbonProgressBar")]
	[o_00__("2039")]
	internal class RibbonProgressBar : RibbonItem
	{
		// Token: 0x06004CCA RID: 19658 RVA: 0x00202070 File Offset: 0x00200270
		public RibbonProgressBar(DataRow A_0) : base(A_0)
		{
			this.O0O.O__00__Oo0. = 80;
			this.ooOoo0.O. = 12;
			this.oO0_0.o0Oo__. = 100;
			this.O0Oo.O. = 0;
			O__OO0__O.oO_OO0.OOoOO.(this, A_0, false);
		}

		// Token: 0x17001141 RID: 4417
		// (get) Token: 0x06004CCB RID: 19659 RVA: 0x002020A0 File Offset: 0x002002A0
		// (set) Token: 0x06004CCC RID: 19660 RVA: 0x002020A8 File Offset: 0x002002A8
		[Category("属性")]
		[DisplayName("宽度")]
		[o_oo_oOo__(1.3)]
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

		// Token: 0x17001142 RID: 4418
		// (get) Token: 0x06004CCD RID: 19661 RVA: 0x002020B1 File Offset: 0x002002B1
		// (set) Token: 0x06004CCE RID: 19662 RVA: 0x002020B9 File Offset: 0x002002B9
		[o_oo_oOo__(1.301)]
		[Category("属性")]
		[DisplayName("高度")]
		[DefaultValue(12)]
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

		// Token: 0x17001143 RID: 4419
		// (get) Token: 0x06004CCF RID: 19663 RVA: 0x002020D2 File Offset: 0x002002D2
		// (set) Token: 0x06004CD0 RID: 19664 RVA: 0x002020DA File Offset: 0x002002DA
		[Category("属性")]
		[o_oo_oOo__(1.31)]
		[DisplayName("最小值")]
		[DefaultValue(0)]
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

		// Token: 0x17001144 RID: 4420
		// (get) Token: 0x06004CD1 RID: 19665 RVA: 0x002020E3 File Offset: 0x002002E3
		// (set) Token: 0x06004CD2 RID: 19666 RVA: 0x002020EB File Offset: 0x002002EB
		[DefaultValue(100)]
		[DisplayName("最大值")]
		[o_oo_oOo__(1.32)]
		[Category("属性")]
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

		// Token: 0x17001145 RID: 4421
		// (get) Token: 0x06004CD3 RID: 19667 RVA: 0x002020F4 File Offset: 0x002002F4
		// (set) Token: 0x06004CD4 RID: 19668 RVA: 0x002020FC File Offset: 0x002002FC
		[DisplayName("初始值")]
		[Category("属性")]
		[o_oo_oOo__(1.4)]
		[DefaultValue(0)]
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

		// Token: 0x17001146 RID: 4422
		// (get) Token: 0x06004CD5 RID: 19669 RVA: 0x00202105 File Offset: 0x00200305
		// (set) Token: 0x06004CD6 RID: 19670 RVA: 0x0020210D File Offset: 0x0020030D
		[o_oo_oOo__(0.3)]
		[O0_O0O(true)]
		[Category("事件")]
		[Description("当前值改变后执行。")]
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

		// Token: 0x17001147 RID: 4423
		// (get) Token: 0x06004CD7 RID: 19671 RVA: 0x00202116 File Offset: 0x00200316
		// (set) Token: 0x06004CD8 RID: 19672 RVA: 0x00202119 File Offset: 0x00200319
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

		// Token: 0x17001148 RID: 4424
		// (get) Token: 0x06004CD9 RID: 19673 RVA: 0x0020211B File Offset: 0x0020031B
		// (set) Token: 0x06004CDA RID: 19674 RVA: 0x0020211E File Offset: 0x0020031E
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

		// Token: 0x17001149 RID: 4425
		// (get) Token: 0x06004CDB RID: 19675 RVA: 0x00202120 File Offset: 0x00200320
		// (set) Token: 0x06004CDC RID: 19676 RVA: 0x0020212E File Offset: 0x0020032E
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

		// Token: 0x1700114A RID: 4426
		// (get) Token: 0x06004CDD RID: 19677 RVA: 0x00202130 File Offset: 0x00200330
		// (set) Token: 0x06004CDE RID: 19678 RVA: 0x0020213E File Offset: 0x0020033E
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

		// Token: 0x04001F93 RID: 8083
		private int <<EMPTY_NAME>>;

		// Token: 0x04001F94 RID: 8084
		private int <<EMPTY_NAME>>;

		// Token: 0x04001F95 RID: 8085
		private int <<EMPTY_NAME>>;

		// Token: 0x04001F96 RID: 8086
		private int <<EMPTY_NAME>>;

		// Token: 0x04001F97 RID: 8087
		private int <<EMPTY_NAME>>;

		// Token: 0x04001F98 RID: 8088
		private EventString <<EMPTY_NAME>>;
	}
}
