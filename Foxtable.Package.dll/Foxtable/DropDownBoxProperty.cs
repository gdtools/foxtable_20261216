using System;
using System.ComponentModel;
using System.Drawing.Design;
using C1.Win.C1Input;

namespace Foxtable
{
	// Token: 0x020002AF RID: 687
	internal class DropDownBoxProperty : TextBoxProperty
	{
		// Token: 0x06002438 RID: 9272 RVA: 0x000FB3C0 File Offset: 0x000F95C0
		public DropDownBoxProperty(ControlHolder A_0) : base(A_0)
		{
			this.o0_0OOO.o. = true;
			this.o0_0OOO.o. = (C1DropDownControl)A_0.ChildControl;
			this.o0_0OOO.o..VerticalAlign = VerticalAlignEnum.Middle;
		}

		// Token: 0x17000851 RID: 2129
		// (get) Token: 0x06002439 RID: 9273 RVA: 0x000FB3ED File Offset: 0x000F95ED
		// (set) Token: 0x0600243A RID: 9274 RVA: 0x000FB3F5 File Offset: 0x000F95F5
		[Category("基本")]
		[o_oo_oOo__(2.9)]
		[MergableProperty(true)]
		[TypeConverter(typeof(ooO__o__0_O))]
		[DisplayName("下拉窗口")]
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

		// Token: 0x17000852 RID: 2130
		// (get) Token: 0x0600243B RID: 9275 RVA: 0x000FB3FE File Offset: 0x000F95FE
		// (set) Token: 0x0600243C RID: 9276 RVA: 0x000FB40B File Offset: 0x000F960B
		[Category("基本")]
		[o_oo_oOo__(3.0)]
		[DisplayName("显示下拉按钮")]
		[MergableProperty(true)]
		[DefaultValue(true)]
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

		// Token: 0x17000853 RID: 2131
		// (get) Token: 0x0600243D RID: 9277 RVA: 0x000FB419 File Offset: 0x000F9619
		// (set) Token: 0x0600243E RID: 9278 RVA: 0x000FB426 File Offset: 0x000F9626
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

		// Token: 0x17000854 RID: 2132
		// (get) Token: 0x0600243F RID: 9279 RVA: 0x000FB434 File Offset: 0x000F9634
		// (set) Token: 0x06002440 RID: 9280 RVA: 0x000FB441 File Offset: 0x000F9641
		[Category("基本")]
		[DisplayName("显示命令按钮")]
		[o_oo_oOo__(5.0)]
		[MergableProperty(true)]
		[DefaultValue(false)]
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

		// Token: 0x17000855 RID: 2133
		// (get) Token: 0x06002441 RID: 9281 RVA: 0x000FB44F File Offset: 0x000F964F
		// (set) Token: 0x06002442 RID: 9282 RVA: 0x000FB457 File Offset: 0x000F9657
		[Category("基本")]
		[Description("是否允许用户直接输入内容")]
		[MergableProperty(true)]
		[DefaultValue(true)]
		[o_oo_oOo__(6.0)]
		[DisplayName("允许直接输入")]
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

		// Token: 0x17000856 RID: 2134
		// (get) Token: 0x06002443 RID: 9283 RVA: 0x000FB460 File Offset: 0x000F9660
		// (set) Token: 0x06002444 RID: 9284 RVA: 0x000FB468 File Offset: 0x000F9668
		[o_00__("2109")]
		[Description("单击向上微调按钮后执行")]
		[Category("事件")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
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

		// Token: 0x17000857 RID: 2135
		// (get) Token: 0x06002445 RID: 9285 RVA: 0x000FB471 File Offset: 0x000F9671
		// (set) Token: 0x06002446 RID: 9286 RVA: 0x000FB479 File Offset: 0x000F9679
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[Description("单击命令按钮后执行")]
		[o_oo_oOo__(0.3)]
		[Category("事件")]
		[o_00__("2110")]
		[O0_O0O(true)]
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

		// Token: 0x17000858 RID: 2136
		// (get) Token: 0x06002447 RID: 9287 RVA: 0x000FB482 File Offset: 0x000F9682
		// (set) Token: 0x06002448 RID: 9288 RVA: 0x000FB485 File Offset: 0x000F9685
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

		// Token: 0x04000EFB RID: 3835
		private C1DropDownControl <<EMPTY_NAME>>;

		// Token: 0x04000EFC RID: 3836
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04000EFD RID: 3837
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04000EFE RID: 3838
		private string <<EMPTY_NAME>>;

		// Token: 0x04000EFF RID: 3839
		private bool <<EMPTY_NAME>>;
	}
}
