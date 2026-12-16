using System;
using System.ComponentModel;
using System.Data;
using System.Drawing.Design;

namespace Foxtable
{
	// Token: 0x02000494 RID: 1172
	[o_00__("3092")]
	[O000o00("RibbonTrackBar")]
	internal class RibbonTrackBar : RibbonItem
	{
		// Token: 0x06004D72 RID: 19826 RVA: 0x002027B8 File Offset: 0x002009B8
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

		// Token: 0x1700118C RID: 4492
		// (get) Token: 0x06004D73 RID: 19827 RVA: 0x00202805 File Offset: 0x00200A05
		// (set) Token: 0x06004D74 RID: 19828 RVA: 0x0020280D File Offset: 0x00200A0D
		[Category("属性")]
		[o_oo_oOo__(1.1)]
		[DisplayName("初始值")]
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

		// Token: 0x1700118D RID: 4493
		// (get) Token: 0x06004D75 RID: 19829 RVA: 0x00202816 File Offset: 0x00200A16
		// (set) Token: 0x06004D76 RID: 19830 RVA: 0x0020281E File Offset: 0x00200A1E
		[DisplayName("最小值")]
		[o_oo_oOo__(1.2)]
		[Category("属性")]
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

		// Token: 0x1700118E RID: 4494
		// (get) Token: 0x06004D77 RID: 19831 RVA: 0x00202827 File Offset: 0x00200A27
		// (set) Token: 0x06004D78 RID: 19832 RVA: 0x0020282F File Offset: 0x00200A2F
		[Category("属性")]
		[o_oo_oOo__(1.3)]
		[DisplayName("最大值")]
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

		// Token: 0x1700118F RID: 4495
		// (get) Token: 0x06004D79 RID: 19833 RVA: 0x00202838 File Offset: 0x00200A38
		// (set) Token: 0x06004D7A RID: 19834 RVA: 0x00202840 File Offset: 0x00200A40
		[o_oo_oOo__(1.4)]
		[Description("两个刻度之间的间隔值。")]
		[Category("属性")]
		[DisplayName("刻度间隔")]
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

		// Token: 0x17001190 RID: 4496
		// (get) Token: 0x06004D7B RID: 19835 RVA: 0x00202849 File Offset: 0x00200A49
		// (set) Token: 0x06004D7C RID: 19836 RVA: 0x00202851 File Offset: 0x00200A51
		[DisplayName("步长")]
		[Description("单击加减按钮时值改变的幅度。")]
		[Category("属性")]
		[o_oo_oOo__(1.5)]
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

		// Token: 0x17001191 RID: 4497
		// (get) Token: 0x06004D7D RID: 19837 RVA: 0x0020285A File Offset: 0x00200A5A
		// (set) Token: 0x06004D7E RID: 19838 RVA: 0x00202862 File Offset: 0x00200A62
		[Category("属性")]
		[o_oo_oOo__(1.6)]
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

		// Token: 0x17001192 RID: 4498
		// (get) Token: 0x06004D7F RID: 19839 RVA: 0x0020286B File Offset: 0x00200A6B
		// (set) Token: 0x06004D80 RID: 19840 RVA: 0x00202873 File Offset: 0x00200A73
		[Category("事件")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[O0_O0O(true)]
		[Description("当前值改变后执行。")]
		[o_oo_oOo__(0.1)]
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

		// Token: 0x17001193 RID: 4499
		// (get) Token: 0x06004D81 RID: 19841 RVA: 0x0020287C File Offset: 0x00200A7C
		// (set) Token: 0x06004D82 RID: 19842 RVA: 0x0020287F File Offset: 0x00200A7F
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

		// Token: 0x17001194 RID: 4500
		// (get) Token: 0x06004D83 RID: 19843 RVA: 0x00202881 File Offset: 0x00200A81
		// (set) Token: 0x06004D84 RID: 19844 RVA: 0x00202884 File Offset: 0x00200A84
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

		// Token: 0x17001195 RID: 4501
		// (get) Token: 0x06004D85 RID: 19845 RVA: 0x00202888 File Offset: 0x00200A88
		// (set) Token: 0x06004D86 RID: 19846 RVA: 0x00202896 File Offset: 0x00200A96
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

		// Token: 0x17001196 RID: 4502
		// (get) Token: 0x06004D87 RID: 19847 RVA: 0x00202898 File Offset: 0x00200A98
		// (set) Token: 0x06004D88 RID: 19848 RVA: 0x002028A6 File Offset: 0x00200AA6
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

		// Token: 0x04001FCF RID: 8143
		private int <<EMPTY_NAME>>;

		// Token: 0x04001FD0 RID: 8144
		private int <<EMPTY_NAME>>;

		// Token: 0x04001FD1 RID: 8145
		private int <<EMPTY_NAME>>;

		// Token: 0x04001FD2 RID: 8146
		private int <<EMPTY_NAME>>;

		// Token: 0x04001FD3 RID: 8147
		private int <<EMPTY_NAME>>;

		// Token: 0x04001FD4 RID: 8148
		private int <<EMPTY_NAME>>;

		// Token: 0x04001FD5 RID: 8149
		private EventString <<EMPTY_NAME>>;
	}
}
