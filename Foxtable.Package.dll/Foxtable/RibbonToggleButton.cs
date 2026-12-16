using System;
using System.ComponentModel;
using System.Data;
using System.Drawing.Design;

namespace Foxtable
{
	// Token: 0x02000490 RID: 1168
	[O000o00("RibbonToggleButton")]
	[o_00__("1110")]
	internal class RibbonToggleButton : RibbonButton
	{
		// Token: 0x06004D63 RID: 19811 RVA: 0x00202706 File Offset: 0x00200906
		public RibbonToggleButton(DataRow A_0) : base(A_0)
		{
			this.OO0oo_0.o00. = true;
			O__OO0__O.oO_OO0.OOoOO.(this, A_0, false);
		}

		// Token: 0x17001186 RID: 4486
		// (get) Token: 0x06004D64 RID: 19812 RVA: 0x0020271E File Offset: 0x0020091E
		// (set) Token: 0x06004D65 RID: 19813 RVA: 0x00202726 File Offset: 0x00200926
		[DefaultValue(false)]
		[DisplayName("按下")]
		[Category("属性")]
		[Description("ToggleButton有两个状态，分别是按下和按起，此属性决定按钮是否处于按下状态。")]
		[o_oo_oOo__(1.2)]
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

		// Token: 0x17001187 RID: 4487
		// (get) Token: 0x06004D66 RID: 19814 RVA: 0x0020272F File Offset: 0x0020092F
		// (set) Token: 0x06004D67 RID: 19815 RVA: 0x00202737 File Offset: 0x00200937
		[DisplayName("所属分组名")]
		[Description("分组名相同的状态按钮，在同一时候只能有一个被按下，也就是说，按下其中一个按钮，之前被按下的按钮将自动弹起")]
		[o_oo_oOo__(1.202)]
		[Category("属性")]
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

		// Token: 0x17001188 RID: 4488
		// (get) Token: 0x06004D68 RID: 19816 RVA: 0x00202740 File Offset: 0x00200940
		// (set) Token: 0x06004D69 RID: 19817 RVA: 0x00202748 File Offset: 0x00200948
		[Description("按钮状态(按下或按起)改变后执行。")]
		[o_oo_oOo__(1.1)]
		[Category("事件")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[O0_O0O(true)]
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

		// Token: 0x04001FC9 RID: 8137
		private bool <<EMPTY_NAME>>;

		// Token: 0x04001FCA RID: 8138
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04001FCB RID: 8139
		private string <<EMPTY_NAME>>;

		// Token: 0x04001FCC RID: 8140
		private bool <<EMPTY_NAME>>;
	}
}
