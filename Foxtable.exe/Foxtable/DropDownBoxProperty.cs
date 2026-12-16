using System;
using System.ComponentModel;
using System.Drawing.Design;
using C1.Win.C1Input;

namespace Foxtable
{
	// Token: 0x020002BF RID: 703
	internal class DropDownBoxProperty : TextBoxProperty
	{
		// Token: 0x0600265C RID: 9820 RVA: 0x0011AF50 File Offset: 0x00119150
		public DropDownBoxProperty(ControlHolder A_0) : base(A_0)
		{
			this.o0_0OOO.o. = true;
			this.o0_0OOO.o. = (C1DropDownControl)A_0.ChildControl;
			this.o0_0OOO.o..VerticalAlign = VerticalAlignEnum.Middle;
		}

		// Token: 0x17000856 RID: 2134
		// (get) Token: 0x0600265D RID: 9821 RVA: 0x0011AF7D File Offset: 0x0011917D
		// (set) Token: 0x0600265E RID: 9822 RVA: 0x0011AF85 File Offset: 0x00119185
		[o_oo_oOo__(2.9)]
		[MergableProperty(true)]
		[TypeConverter(typeof(ooO__o__0_O))]
		[DisplayName("下拉窗口")]
		[Category("基本")]
		public string DropFormName
		{
			get
			{
				return this.o0_0OOO.o.;
			}
			set
			{
				this.o0_0OOO.o. = value;
			}
		}

		// Token: 0x17000857 RID: 2135
		// (get) Token: 0x0600265F RID: 9823 RVA: 0x0011AF8E File Offset: 0x0011918E
		// (set) Token: 0x06002660 RID: 9824 RVA: 0x0011AF9B File Offset: 0x0011919B
		[o_oo_oOo__(3.0)]
		[DisplayName("显示下拉按钮")]
		[Category("基本")]
		[DefaultValue(true)]
		[MergableProperty(true)]
		public bool ShowDropDownButton
		{
			get
			{
				return this.o0_0OOO.o..ShowDropDownButton;
			}
			set
			{
				this.o0_0OOO.o..ShowDropDownButton = value;
			}
		}

		// Token: 0x17000858 RID: 2136
		// (get) Token: 0x06002661 RID: 9825 RVA: 0x0011AFA9 File Offset: 0x001191A9
		// (set) Token: 0x06002662 RID: 9826 RVA: 0x0011AFB6 File Offset: 0x001191B6
		[MergableProperty(true)]
		[o_oo_oOo__(4.0)]
		[DisplayName("显示微调按钮")]
		[Category("基本")]
		[DefaultValue(false)]
		public bool ShowUpDownButtons
		{
			get
			{
				return this.o0_0OOO.o..ShowUpDownButtons;
			}
			set
			{
				this.o0_0OOO.o..ShowUpDownButtons = value;
			}
		}

		// Token: 0x17000859 RID: 2137
		// (get) Token: 0x06002663 RID: 9827 RVA: 0x0011AFC4 File Offset: 0x001191C4
		// (set) Token: 0x06002664 RID: 9828 RVA: 0x0011AFD1 File Offset: 0x001191D1
		[o_oo_oOo__(5.0)]
		[Category("基本")]
		[MergableProperty(true)]
		[DefaultValue(false)]
		[DisplayName("显示命令按钮")]
		public bool ShowModalButton
		{
			get
			{
				return this.o0_0OOO.o..ShowModalButton;
			}
			set
			{
				this.o0_0OOO.o..ShowModalButton = value;
			}
		}

		// Token: 0x1700085A RID: 2138
		// (get) Token: 0x06002665 RID: 9829 RVA: 0x0011AFDF File Offset: 0x001191DF
		// (set) Token: 0x06002666 RID: 9830 RVA: 0x0011AFE7 File Offset: 0x001191E7
		[Description("是否允许用户直接输入内容")]
		[o_oo_oOo__(6.0)]
		[DisplayName("允许直接输入")]
		[Category("基本")]
		[MergableProperty(true)]
		[DefaultValue(true)]
		public bool AllowEditValue
		{
			get
			{
				return this.o0_0OOO.o.;
			}
			set
			{
				this.o0_0OOO.o. = value;
			}
		}

		// Token: 0x1700085B RID: 2139
		// (get) Token: 0x06002667 RID: 9831 RVA: 0x0011AFF0 File Offset: 0x001191F0
		// (set) Token: 0x06002668 RID: 9832 RVA: 0x0011AFF8 File Offset: 0x001191F8
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[o_00__("2109")]
		[Category("事件")]
		[Description("单击向上微调按钮后执行")]
		[O0_O0O(true)]
		[o_oo_oOo__(0.2)]
		public EventString UpDownButtonClick
		{
			get
			{
				return this.o0_0OOO.o.;
			}
			set
			{
				this.o0_0OOO.o. = value;
			}
		}

		// Token: 0x1700085C RID: 2140
		// (get) Token: 0x06002669 RID: 9833 RVA: 0x0011B001 File Offset: 0x00119201
		// (set) Token: 0x0600266A RID: 9834 RVA: 0x0011B009 File Offset: 0x00119209
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[o_00__("2110")]
		[Category("事件")]
		[Description("单击命令按钮后执行")]
		[O0_O0O(true)]
		[o_oo_oOo__(0.3)]
		public EventString ModalButtonClick
		{
			get
			{
				return this.o___.0Oo0.;
			}
			set
			{
				this.o___.0Oo0. = value;
			}
		}

		// Token: 0x1700085D RID: 2141
		// (get) Token: 0x0600266B RID: 9835 RVA: 0x0011B012 File Offset: 0x00119212
		// (set) Token: 0x0600266C RID: 9836 RVA: 0x0011B015 File Offset: 0x00119215
		[ooOO_0o__oO(true)]
		[Browsable(false)]
		public new bool MultiLine
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		// Token: 0x04000FE0 RID: 4064
		private C1DropDownControl <<EMPTY_NAME>>;

		// Token: 0x04000FE1 RID: 4065
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04000FE2 RID: 4066
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04000FE3 RID: 4067
		private string <<EMPTY_NAME>>;

		// Token: 0x04000FE4 RID: 4068
		private bool <<EMPTY_NAME>>;
	}
}
