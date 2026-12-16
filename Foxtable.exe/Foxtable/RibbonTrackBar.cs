using System;
using System.ComponentModel;
using System.Data;
using System.Drawing.Design;

namespace Foxtable
{
	// Token: 0x020004A6 RID: 1190
	[o_00__("3092")]
	[O000o00("RibbonTrackBar")]
	internal class RibbonTrackBar : RibbonItem
	{
		// Token: 0x0600502B RID: 20523 RVA: 0x00239790 File Offset: 0x00237990
		public RibbonTrackBar(DataRow A_0) : base(A_0)
		{
			this.OO_O_0o0.O0_0_. = 50;
			this.oOOo_.OOO_o_o. = 100;
			this.OO_o.oOO__oooo. = 0;
			this.Oo.__OO. = 150;
			this.O_.o0o0oOOO. = 25;
			this.O000.0Oo_O_0O_. = 5;
			O__OO0__O.oO_OO0.OOoOO.(this, A_0, false);
		}

		// Token: 0x17001191 RID: 4497
		// (get) Token: 0x0600502C RID: 20524 RVA: 0x002397DD File Offset: 0x002379DD
		// (set) Token: 0x0600502D RID: 20525 RVA: 0x002397E5 File Offset: 0x002379E5
		[o_oo_oOo__(1.1)]
		[DisplayName("初始值")]
		[Category("属性")]
		public int Value
		{
			get
			{
				return this.OO_O_0o0.O0_0_.;
			}
			set
			{
				this.OO_O_0o0.O0_0_. = value;
			}
		}

		// Token: 0x17001192 RID: 4498
		// (get) Token: 0x0600502E RID: 20526 RVA: 0x002397EE File Offset: 0x002379EE
		// (set) Token: 0x0600502F RID: 20527 RVA: 0x002397F6 File Offset: 0x002379F6
		[o_oo_oOo__(1.2)]
		[Category("属性")]
		[DisplayName("最小值")]
		public int Minimum
		{
			get
			{
				return this.OO_o.oOO__oooo.;
			}
			set
			{
				this.OO_o.oOO__oooo. = value;
			}
		}

		// Token: 0x17001193 RID: 4499
		// (get) Token: 0x06005030 RID: 20528 RVA: 0x002397FF File Offset: 0x002379FF
		// (set) Token: 0x06005031 RID: 20529 RVA: 0x00239807 File Offset: 0x00237A07
		[DisplayName("最大值")]
		[o_oo_oOo__(1.3)]
		[Category("属性")]
		public int Maximum
		{
			get
			{
				return this.oOOo_.OOO_o_o.;
			}
			set
			{
				this.oOOo_.OOO_o_o. = value;
			}
		}

		// Token: 0x17001194 RID: 4500
		// (get) Token: 0x06005032 RID: 20530 RVA: 0x00239810 File Offset: 0x00237A10
		// (set) Token: 0x06005033 RID: 20531 RVA: 0x00239818 File Offset: 0x00237A18
		[Category("属性")]
		[Description("两个刻度之间的间隔值。")]
		[DisplayName("刻度间隔")]
		[o_oo_oOo__(1.4)]
		public int TickFrequency
		{
			get
			{
				return this.O_.o0o0oOOO.;
			}
			set
			{
				this.O_.o0o0oOOO. = value;
			}
		}

		// Token: 0x17001195 RID: 4501
		// (get) Token: 0x06005034 RID: 20532 RVA: 0x00239821 File Offset: 0x00237A21
		// (set) Token: 0x06005035 RID: 20533 RVA: 0x00239829 File Offset: 0x00237A29
		[o_oo_oOo__(1.5)]
		[DisplayName("步长")]
		[Description("单击加减按钮时值改变的幅度。")]
		[Category("属性")]
		public int StepFrequency
		{
			get
			{
				return this.O000.0Oo_O_0O_.;
			}
			set
			{
				this.O000.0Oo_O_0O_. = value;
			}
		}

		// Token: 0x17001196 RID: 4502
		// (get) Token: 0x06005036 RID: 20534 RVA: 0x00239832 File Offset: 0x00237A32
		// (set) Token: 0x06005037 RID: 20535 RVA: 0x0023983A File Offset: 0x00237A3A
		[o_oo_oOo__(1.6)]
		[Category("属性")]
		[DisplayName("宽度")]
		public int Width
		{
			get
			{
				return this.Oo.__OO.;
			}
			set
			{
				this.Oo.__OO. = value;
			}
		}

		// Token: 0x17001197 RID: 4503
		// (get) Token: 0x06005038 RID: 20536 RVA: 0x00239843 File Offset: 0x00237A43
		// (set) Token: 0x06005039 RID: 20537 RVA: 0x0023984B File Offset: 0x00237A4B
		[o_oo_oOo__(0.1)]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[Description("当前值改变后执行。")]
		[Category("事件")]
		[O0_O0O(true)]
		public EventString ValueChanged
		{
			get
			{
				return this.OO_O_0o0.O0_0_.;
			}
			set
			{
				this.OO_O_0o0.O0_0_. = value;
			}
		}

		// Token: 0x17001198 RID: 4504
		// (get) Token: 0x0600503A RID: 20538 RVA: 0x00239854 File Offset: 0x00237A54
		// (set) Token: 0x0600503B RID: 20539 RVA: 0x00239857 File Offset: 0x00237A57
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

		// Token: 0x17001199 RID: 4505
		// (get) Token: 0x0600503C RID: 20540 RVA: 0x00239859 File Offset: 0x00237A59
		// (set) Token: 0x0600503D RID: 20541 RVA: 0x0023985C File Offset: 0x00237A5C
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

		// Token: 0x1700119A RID: 4506
		// (get) Token: 0x0600503E RID: 20542 RVA: 0x00239860 File Offset: 0x00237A60
		// (set) Token: 0x0600503F RID: 20543 RVA: 0x0023986E File Offset: 0x00237A6E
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

		// Token: 0x1700119B RID: 4507
		// (get) Token: 0x06005040 RID: 20544 RVA: 0x00239870 File Offset: 0x00237A70
		// (set) Token: 0x06005041 RID: 20545 RVA: 0x0023987E File Offset: 0x00237A7E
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

		// Token: 0x040020BF RID: 8383
		private int <<EMPTY_NAME>>;

		// Token: 0x040020C0 RID: 8384
		private int <<EMPTY_NAME>>;

		// Token: 0x040020C1 RID: 8385
		private int <<EMPTY_NAME>>;

		// Token: 0x040020C2 RID: 8386
		private int <<EMPTY_NAME>>;

		// Token: 0x040020C3 RID: 8387
		private int <<EMPTY_NAME>>;

		// Token: 0x040020C4 RID: 8388
		private int <<EMPTY_NAME>>;

		// Token: 0x040020C5 RID: 8389
		private EventString <<EMPTY_NAME>>;
	}
}
