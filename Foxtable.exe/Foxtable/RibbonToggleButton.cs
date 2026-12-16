using System;
using System.ComponentModel;
using System.Data;
using System.Drawing.Design;

namespace Foxtable
{
	// Token: 0x020004A2 RID: 1186
	[O000o00("RibbonToggleButton")]
	[o_00__("1110")]
	internal class RibbonToggleButton : RibbonButton
	{
		// Token: 0x0600501C RID: 20508 RVA: 0x002396DE File Offset: 0x002378DE
		public RibbonToggleButton(DataRow A_0) : base(A_0)
		{
			this.OO0oo_0.o00. = true;
			O__OO0__O.oO_OO0.OOoOO.(this, A_0, false);
		}

		// Token: 0x1700118B RID: 4491
		// (get) Token: 0x0600501D RID: 20509 RVA: 0x002396F6 File Offset: 0x002378F6
		// (set) Token: 0x0600501E RID: 20510 RVA: 0x002396FE File Offset: 0x002378FE
		[DisplayName("按下")]
		[o_oo_oOo__(1.2)]
		[Description("ToggleButton有两个状态，分别是按下和按起，此属性决定按钮是否处于按下状态。")]
		[DefaultValue(false)]
		[Category("属性")]
		public bool Pressed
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

		// Token: 0x1700118C RID: 4492
		// (get) Token: 0x0600501F RID: 20511 RVA: 0x00239707 File Offset: 0x00237907
		// (set) Token: 0x06005020 RID: 20512 RVA: 0x0023970F File Offset: 0x0023790F
		[o_oo_oOo__(1.202)]
		[Description("分组名相同的状态按钮，在同一时候只能有一个被按下，也就是说，按下其中一个按钮，之前被按下的按钮将自动弹起")]
		[Category("属性")]
		[DisplayName("所属分组名")]
		public string GroupName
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

		// Token: 0x1700118D RID: 4493
		// (get) Token: 0x06005021 RID: 20513 RVA: 0x00239718 File Offset: 0x00237918
		// (set) Token: 0x06005022 RID: 20514 RVA: 0x00239720 File Offset: 0x00237920
		[o_oo_oOo__(1.1)]
		[O0_O0O(true)]
		[Category("事件")]
		[Description("按钮状态(按下或按起)改变后执行。")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		public EventString PressedChanged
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

		// Token: 0x040020B9 RID: 8377
		private bool <<EMPTY_NAME>>;

		// Token: 0x040020BA RID: 8378
		private EventString <<EMPTY_NAME>>;

		// Token: 0x040020BB RID: 8379
		private string <<EMPTY_NAME>>;

		// Token: 0x040020BC RID: 8380
		private bool <<EMPTY_NAME>>;
	}
}
