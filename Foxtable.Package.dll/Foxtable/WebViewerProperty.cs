using System;
using System.ComponentModel;
using System.Drawing.Design;
using System.Runtime.CompilerServices;

namespace Foxtable
{
	// Token: 0x0200016B RID: 363
	internal class WebViewerProperty : ControlPropertyBase
	{
		// Token: 0x060010E5 RID: 4325 RVA: 0x0006ABC6 File Offset: 0x00068DC6
		public WebViewerProperty(ControlHolder A_0) : base(A_0)
		{
			this.AreDevToolsEnabled = true;
			this.AreSaveAsEnabled = true;
			this.AreDefaultContextMenusEnabled = true;
			this.AreBrowserAcceleratorKeysEnabled = true;
			this.o00___.o. = (OO_O0)A_0.ChildControl;
		}

		// Token: 0x1700037B RID: 891
		// (get) Token: 0x060010E6 RID: 4326 RVA: 0x0006ABFC File Offset: 0x00068DFC
		// (set) Token: 0x060010E7 RID: 4327 RVA: 0x0006AC04 File Offset: 0x00068E04
		[DisplayName("允许开发者模式")]
		[Category("基本")]
		[DefaultValue(true)]
		[o_oo_oOo__(8.0)]
		public bool AreDevToolsEnabled { get; set; }

		// Token: 0x1700037C RID: 892
		// (get) Token: 0x060010E8 RID: 4328 RVA: 0x0006AC0D File Offset: 0x00068E0D
		// (set) Token: 0x060010E9 RID: 4329 RVA: 0x0006AC15 File Offset: 0x00068E15
		[Category("基本")]
		[DisplayName("允许另存为")]
		[o_oo_oOo__(9.0)]
		[DefaultValue(true)]
		public bool AreSaveAsEnabled { get; set; }

		// Token: 0x1700037D RID: 893
		// (get) Token: 0x060010EA RID: 4330 RVA: 0x0006AC1E File Offset: 0x00068E1E
		// (set) Token: 0x060010EB RID: 4331 RVA: 0x0006AC26 File Offset: 0x00068E26
		[DisplayName("允许快捷菜单")]
		[DefaultValue(true)]
		[o_oo_oOo__(10.0)]
		[Category("基本")]
		public bool AreDefaultContextMenusEnabled { get; set; }

		// Token: 0x1700037E RID: 894
		// (get) Token: 0x060010EC RID: 4332 RVA: 0x0006AC2F File Offset: 0x00068E2F
		// (set) Token: 0x060010ED RID: 4333 RVA: 0x0006AC37 File Offset: 0x00068E37
		[Category("基本")]
		[o_oo_oOo__(11.0)]
		[DisplayName("允许快捷键")]
		[DefaultValue(true)]
		public bool AreBrowserAcceleratorKeysEnabled { get; set; }

		// Token: 0x1700037F RID: 895
		// (get) Token: 0x060010EE RID: 4334 RVA: 0x0006AC40 File Offset: 0x00068E40
		// (set) Token: 0x060010EF RID: 4335 RVA: 0x0006AC48 File Offset: 0x00068E48
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[Description("导航开始时执行")]
		[o_oo_oOo__(1.0)]
		[o_00__("6207")]
		[Category("导航")]
		[O0_O0O(true)]
		public EventString NavigationStarting
		{
			get
			{
				return this.O_o0.O00__0.;
			}
			set
			{
				this.O_o0.O00__0. = value;
			}
		}

		// Token: 0x17000380 RID: 896
		// (get) Token: 0x060010F0 RID: 4336 RVA: 0x0006AC51 File Offset: 0x00068E51
		// (set) Token: 0x060010F1 RID: 4337 RVA: 0x0006AC59 File Offset: 0x00068E59
		[o_00__("6213")]
		[Description("导航结束时执行")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[o_oo_oOo__(5.0)]
		[Category("导航")]
		[O0_O0O(true)]
		public EventString NavigationCompleted
		{
			get
			{
				return this.o_.0o0OO00o.;
			}
			set
			{
				this.o_.0o0OO00o. = value;
			}
		}

		// Token: 0x17000381 RID: 897
		// (get) Token: 0x060010F2 RID: 4338 RVA: 0x0006AC62 File Offset: 0x00068E62
		// (set) Token: 0x060010F3 RID: 4339 RVA: 0x0006AC6A File Offset: 0x00068E6A
		[o_oo_oOo__(2.0)]
		[o_00__("6209")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[Category("导航")]
		[Description("Source属性发生变化后触发")]
		[O0_O0O(true)]
		public EventString SourceChanged
		{
			get
			{
				return this.OOoo._0O.;
			}
			set
			{
				this.OOoo._0O. = value;
			}
		}

		// Token: 0x17000382 RID: 898
		// (get) Token: 0x060010F4 RID: 4340 RVA: 0x0006AC73 File Offset: 0x00068E73
		// (set) Token: 0x060010F5 RID: 4341 RVA: 0x0006AC7B File Offset: 0x00068E7B
		[Category("导航")]
		[o_oo_oOo__(2.5)]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[o_00__("6214")]
		[Description("发送单个资源请求前触发")]
		[O0_O0O(true)]
		public EventString WebResourceRequested
		{
			get
			{
				return this.ooOO__o.0O0o0o.;
			}
			set
			{
				this.ooOO__o.0O0o0o. = value;
			}
		}

		// Token: 0x17000383 RID: 899
		// (get) Token: 0x060010F6 RID: 4342 RVA: 0x0006AC84 File Offset: 0x00068E84
		// (set) Token: 0x060010F7 RID: 4343 RVA: 0x0006AC8C File Offset: 0x00068E8C
		[o_00__("6224")]
		[Category("导航")]
		[Description("收到单个资源后执行")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[O0_O0O(true)]
		[o_oo_oOo__(2.6)]
		public EventString WebResourceResponseReceived
		{
			get
			{
				return this.o0__OO.__00_o.;
			}
			set
			{
				this.o0__OO.__00_o. = value;
			}
		}

		// Token: 0x17000384 RID: 900
		// (get) Token: 0x060010F8 RID: 4344 RVA: 0x0006AC95 File Offset: 0x00068E95
		// (set) Token: 0x060010F9 RID: 4345 RVA: 0x0006AC9D File Offset: 0x00068E9D
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[o_00__("6212")]
		[Category("导航")]
		[Description("页面 DOM 解析完成后触发")]
		[o_oo_oOo__(4.0)]
		[O0_O0O(true)]
		public EventString DOMContentLoaded
		{
			get
			{
				return this.Oo__.O00O.;
			}
			set
			{
				this.Oo__.O00O. = value;
			}
		}

		// Token: 0x17000385 RID: 901
		// (get) Token: 0x060010FA RID: 4346 RVA: 0x0006ACA6 File Offset: 0x00068EA6
		// (set) Token: 0x060010FB RID: 4347 RVA: 0x0006ACAE File Offset: 0x00068EAE
		[o_00__("6210")]
		[Description("页面内容开始加载时触发")]
		[Category("导航")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[O0_O0O(true)]
		[o_oo_oOo__(3.0)]
		public EventString ContentLoading
		{
			get
			{
				return this.OoOOO._o0O0.;
			}
			set
			{
				this.OoOOO._o0O0. = value;
			}
		}

		// Token: 0x17000386 RID: 902
		// (get) Token: 0x060010FC RID: 4348 RVA: 0x0006ACB7 File Offset: 0x00068EB7
		// (set) Token: 0x060010FD RID: 4349 RVA: 0x0006ACBF File Offset: 0x00068EBF
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[o_00__("")]
		[Category("导航")]
		[Description("网页缩放倍数发生变化后触发")]
		[O0_O0O(true)]
		[o_oo_oOo__(7.0)]
		public EventString ZoomFactorChanged
		{
			get
			{
				return this.o0.0oOOo_.;
			}
			set
			{
				this.o0.0oOOo_. = value;
			}
		}

		// Token: 0x17000387 RID: 903
		// (get) Token: 0x060010FE RID: 4350 RVA: 0x0006ACC8 File Offset: 0x00068EC8
		// (set) Token: 0x060010FF RID: 4351 RVA: 0x0006ACD0 File Offset: 0x00068ED0
		[Category("导航")]
		[Description("网页缩放倍数发生变化后触发")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[o_oo_oOo__(8.0)]
		[o_00__("6211")]
		[O0_O0O(true)]
		public EventString HistoryChanged
		{
			get
			{
				return this.O0O0O_.O.;
			}
			set
			{
				this.O0O0O_.O. = value;
			}
		}

		// Token: 0x17000388 RID: 904
		// (get) Token: 0x06001100 RID: 4352 RVA: 0x0006ACD9 File Offset: 0x00068ED9
		// (set) Token: 0x06001101 RID: 4353 RVA: 0x0006ACE1 File Offset: 0x00068EE1
		[Category("导航")]
		[o_00__("6208")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[Description("需要打开新的浏览器窗口时触发")]
		[O0_O0O(true)]
		[o_oo_oOo__(1.1)]
		public EventString NewWindowRequested
		{
			get
			{
				return this.OOOO.O_0.;
			}
			set
			{
				this.OOOO.O_0. = value;
			}
		}

		// Token: 0x17000389 RID: 905
		// (get) Token: 0x06001102 RID: 4354 RVA: 0x0006ACEA File Offset: 0x00068EEA
		// (set) Token: 0x06001103 RID: 4355 RVA: 0x0006ACF2 File Offset: 0x00068EF2
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[o_00__("6225")]
		[Description("收到网页端发来的信息时触发")]
		[o_oo_oOo__(0.0)]
		[O0_O0O(true)]
		[Category("交互")]
		public EventString WebMessageReceived
		{
			get
			{
				return this.O00OOO0.O0__.;
			}
			set
			{
				this.O00OOO0.O0__. = value;
			}
		}

		// Token: 0x1700038A RID: 906
		// (get) Token: 0x06001104 RID: 4356 RVA: 0x0006ACFB File Offset: 0x00068EFB
		// (set) Token: 0x06001105 RID: 4357 RVA: 0x0006AD03 File Offset: 0x00068F03
		[Description("即将显示上下文菜单时触发")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[o_oo_oOo__(1.0)]
		[Category("交互")]
		[o_00__("6397")]
		[O0_O0O(true)]
		public EventString ContextMenuRequested
		{
			get
			{
				return this.O000o_00.00o.;
			}
			set
			{
				this.O000o_00.00o. = value;
			}
		}

		// Token: 0x1700038B RID: 907
		// (get) Token: 0x06001106 RID: 4358 RVA: 0x0006AD0C File Offset: 0x00068F0C
		// (set) Token: 0x06001107 RID: 4359 RVA: 0x0006AD14 File Offset: 0x00068F14
		[o_00__("6269")]
		[Category("交互")]
		[o_oo_oOo__(2.0)]
		[Description("状态栏文本发生变化时执行")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[O0_O0O(true)]
		public EventString StatusBarTextChanged
		{
			get
			{
				return this.O.OOoO_oo0.;
			}
			set
			{
				this.O.OOoO_oo0. = value;
			}
		}

		// Token: 0x1700038C RID: 908
		// (get) Token: 0x06001108 RID: 4360 RVA: 0x0006AD1D File Offset: 0x00068F1D
		// (set) Token: 0x06001109 RID: 4361 RVA: 0x0006AD25 File Offset: 0x00068F25
		[Description("JavaScript对话框显示前执行")]
		[o_oo_oOo__(3.0)]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[Category("交互")]
		[O0_O0O(true)]
		[o_00__("6270")]
		public EventString ScriptDialogOpening
		{
			get
			{
				return this.oo_O00OOO_.0.;
			}
			set
			{
				this.oo_O00OOO_.0. = value;
			}
		}

		// Token: 0x1700038D RID: 909
		// (get) Token: 0x0600110A RID: 4362 RVA: 0x0006AD2E File Offset: 0x00068F2E
		// (set) Token: 0x0600110B RID: 4363 RVA: 0x0006AD36 File Offset: 0x00068F36
		[o_00__("6991")]
		[Category("下载")]
		[Description("开始下载文件时触发")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[O0_O0O(true)]
		[o_oo_oOo__(1.0)]
		public EventString DownloadStarting
		{
			get
			{
				return this.oOO.O_o___O00.;
			}
			set
			{
				this.oOO.O_o___O00. = value;
			}
		}

		// Token: 0x1700038E RID: 910
		// (get) Token: 0x0600110C RID: 4364 RVA: 0x0006AD3F File Offset: 0x00068F3F
		// (set) Token: 0x0600110D RID: 4365 RVA: 0x0006AD47 File Offset: 0x00068F47
		[Category("下载")]
		[Description("文件下载状态发生改变后触发")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[o_00__("6990")]
		[O0_O0O(true)]
		[o_oo_oOo__(2.0)]
		public EventString DownloadStateChanged
		{
			get
			{
				return this.o0O00_._O_oOo.;
			}
			set
			{
				this.o0O00_._O_oOo. = value;
			}
		}

		// Token: 0x1700038F RID: 911
		// (get) Token: 0x0600110E RID: 4366 RVA: 0x0006AD50 File Offset: 0x00068F50
		// (set) Token: 0x0600110F RID: 4367 RVA: 0x0006AD58 File Offset: 0x00068F58
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[o_00__("6989")]
		[o_oo_oOo__(3.0)]
		[Category("下载")]
		[Description("下载进度发生变化后触发，1秒最多触发1次")]
		[O0_O0O(true)]
		public EventString DownloadProgressChanged
		{
			get
			{
				return this.oo__o.00_.;
			}
			set
			{
				this.oo__o.00_. = value;
			}
		}

		// Token: 0x04000664 RID: 1636
		private OO_O0 <<EMPTY_NAME>>;

		// Token: 0x04000665 RID: 1637
		[CompilerGenerated]
		private bool <<EMPTY_NAME>>;

		// Token: 0x04000666 RID: 1638
		[CompilerGenerated]
		private bool <<EMPTY_NAME>>;

		// Token: 0x04000667 RID: 1639
		[CompilerGenerated]
		private bool <<EMPTY_NAME>>;

		// Token: 0x04000668 RID: 1640
		[CompilerGenerated]
		private bool <<EMPTY_NAME>>;

		// Token: 0x04000669 RID: 1641
		private EventString <<EMPTY_NAME>>;

		// Token: 0x0400066A RID: 1642
		private EventString <<EMPTY_NAME>>;

		// Token: 0x0400066B RID: 1643
		private EventString <<EMPTY_NAME>>;

		// Token: 0x0400066C RID: 1644
		private EventString <<EMPTY_NAME>>;

		// Token: 0x0400066D RID: 1645
		private EventString <<EMPTY_NAME>>;

		// Token: 0x0400066E RID: 1646
		private EventString <<EMPTY_NAME>>;

		// Token: 0x0400066F RID: 1647
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04000670 RID: 1648
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04000671 RID: 1649
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04000672 RID: 1650
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04000673 RID: 1651
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04000674 RID: 1652
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04000675 RID: 1653
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04000676 RID: 1654
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04000677 RID: 1655
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04000678 RID: 1656
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04000679 RID: 1657
		private EventString <<EMPTY_NAME>>;
	}
}
