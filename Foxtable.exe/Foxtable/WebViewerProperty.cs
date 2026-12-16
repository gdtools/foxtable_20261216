using System;
using System.ComponentModel;
using System.Drawing.Design;
using System.Runtime.CompilerServices;

namespace Foxtable
{
	// Token: 0x02000178 RID: 376
	internal class WebViewerProperty : ControlPropertyBase
	{
		// Token: 0x060011EB RID: 4587 RVA: 0x0007FFFA File Offset: 0x0007E1FA
		public WebViewerProperty(ControlHolder A_0) : base(A_0)
		{
			this.AreDevToolsEnabled = true;
			this.AreSaveAsEnabled = true;
			this.AreDefaultContextMenusEnabled = true;
			this.AreBrowserAcceleratorKeysEnabled = true;
			this.o00___.o. = (OO_O0)A_0.ChildControl;
		}

		// Token: 0x1700037C RID: 892
		// (get) Token: 0x060011EC RID: 4588 RVA: 0x00080030 File Offset: 0x0007E230
		// (set) Token: 0x060011ED RID: 4589 RVA: 0x00080038 File Offset: 0x0007E238
		[DefaultValue(true)]
		[DisplayName("允许开发者模式")]
		[o_oo_oOo__(8.0)]
		[Category("基本")]
		public bool AreDevToolsEnabled { get; set; }

		// Token: 0x1700037D RID: 893
		// (get) Token: 0x060011EE RID: 4590 RVA: 0x00080041 File Offset: 0x0007E241
		// (set) Token: 0x060011EF RID: 4591 RVA: 0x00080049 File Offset: 0x0007E249
		[o_oo_oOo__(9.0)]
		[DisplayName("允许另存为")]
		[Category("基本")]
		[DefaultValue(true)]
		public bool AreSaveAsEnabled { get; set; }

		// Token: 0x1700037E RID: 894
		// (get) Token: 0x060011F0 RID: 4592 RVA: 0x00080052 File Offset: 0x0007E252
		// (set) Token: 0x060011F1 RID: 4593 RVA: 0x0008005A File Offset: 0x0007E25A
		[o_oo_oOo__(10.0)]
		[DefaultValue(true)]
		[Category("基本")]
		[DisplayName("允许快捷菜单")]
		public bool AreDefaultContextMenusEnabled { get; set; }

		// Token: 0x1700037F RID: 895
		// (get) Token: 0x060011F2 RID: 4594 RVA: 0x00080063 File Offset: 0x0007E263
		// (set) Token: 0x060011F3 RID: 4595 RVA: 0x0008006B File Offset: 0x0007E26B
		[DisplayName("允许快捷键")]
		[DefaultValue(true)]
		[Category("基本")]
		[o_oo_oOo__(11.0)]
		public bool AreBrowserAcceleratorKeysEnabled { get; set; }

		// Token: 0x17000380 RID: 896
		// (get) Token: 0x060011F4 RID: 4596 RVA: 0x00080074 File Offset: 0x0007E274
		// (set) Token: 0x060011F5 RID: 4597 RVA: 0x0008007C File Offset: 0x0007E27C
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[o_00__("6207")]
		[Category("导航")]
		[Description("导航开始时执行")]
		[O0_O0O(true)]
		[o_oo_oOo__(1.0)]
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

		// Token: 0x17000381 RID: 897
		// (get) Token: 0x060011F6 RID: 4598 RVA: 0x00080085 File Offset: 0x0007E285
		// (set) Token: 0x060011F7 RID: 4599 RVA: 0x0008008D File Offset: 0x0007E28D
		[o_oo_oOo__(5.0)]
		[Category("导航")]
		[o_00__("6213")]
		[Description("导航结束时执行")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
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

		// Token: 0x17000382 RID: 898
		// (get) Token: 0x060011F8 RID: 4600 RVA: 0x00080096 File Offset: 0x0007E296
		// (set) Token: 0x060011F9 RID: 4601 RVA: 0x0008009E File Offset: 0x0007E29E
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[o_oo_oOo__(2.0)]
		[Category("导航")]
		[o_00__("6209")]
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

		// Token: 0x17000383 RID: 899
		// (get) Token: 0x060011FA RID: 4602 RVA: 0x000800A7 File Offset: 0x0007E2A7
		// (set) Token: 0x060011FB RID: 4603 RVA: 0x000800AF File Offset: 0x0007E2AF
		[Category("导航")]
		[o_oo_oOo__(2.5)]
		[Description("发送单个资源请求前触发")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[o_00__("6214")]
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

		// Token: 0x17000384 RID: 900
		// (get) Token: 0x060011FC RID: 4604 RVA: 0x000800B8 File Offset: 0x0007E2B8
		// (set) Token: 0x060011FD RID: 4605 RVA: 0x000800C0 File Offset: 0x0007E2C0
		[Category("导航")]
		[Description("收到单个资源后执行")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[O0_O0O(true)]
		[o_oo_oOo__(2.6)]
		[o_00__("6224")]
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

		// Token: 0x17000385 RID: 901
		// (get) Token: 0x060011FE RID: 4606 RVA: 0x000800C9 File Offset: 0x0007E2C9
		// (set) Token: 0x060011FF RID: 4607 RVA: 0x000800D1 File Offset: 0x0007E2D1
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[o_00__("6212")]
		[o_oo_oOo__(4.0)]
		[Category("导航")]
		[O0_O0O(true)]
		[Description("页面 DOM 解析完成后触发")]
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

		// Token: 0x17000386 RID: 902
		// (get) Token: 0x06001200 RID: 4608 RVA: 0x000800DA File Offset: 0x0007E2DA
		// (set) Token: 0x06001201 RID: 4609 RVA: 0x000800E2 File Offset: 0x0007E2E2
		[o_00__("6210")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[Category("导航")]
		[Description("页面内容开始加载时触发")]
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

		// Token: 0x17000387 RID: 903
		// (get) Token: 0x06001202 RID: 4610 RVA: 0x000800EB File Offset: 0x0007E2EB
		// (set) Token: 0x06001203 RID: 4611 RVA: 0x000800F3 File Offset: 0x0007E2F3
		[Category("导航")]
		[o_00__("")]
		[o_oo_oOo__(7.0)]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[Description("网页缩放倍数发生变化后触发")]
		[O0_O0O(true)]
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

		// Token: 0x17000388 RID: 904
		// (get) Token: 0x06001204 RID: 4612 RVA: 0x000800FC File Offset: 0x0007E2FC
		// (set) Token: 0x06001205 RID: 4613 RVA: 0x00080104 File Offset: 0x0007E304
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[o_oo_oOo__(8.0)]
		[o_00__("6211")]
		[O0_O0O(true)]
		[Description("网页缩放倍数发生变化后触发")]
		[Category("导航")]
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

		// Token: 0x17000389 RID: 905
		// (get) Token: 0x06001206 RID: 4614 RVA: 0x0008010D File Offset: 0x0007E30D
		// (set) Token: 0x06001207 RID: 4615 RVA: 0x00080115 File Offset: 0x0007E315
		[o_oo_oOo__(1.1)]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[Description("需要打开新的浏览器窗口时触发")]
		[Category("导航")]
		[o_00__("6208")]
		[O0_O0O(true)]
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

		// Token: 0x1700038A RID: 906
		// (get) Token: 0x06001208 RID: 4616 RVA: 0x0008011E File Offset: 0x0007E31E
		// (set) Token: 0x06001209 RID: 4617 RVA: 0x00080126 File Offset: 0x0007E326
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[o_00__("6225")]
		[Category("交互")]
		[Description("收到网页端发来的信息时触发")]
		[o_oo_oOo__(0.0)]
		[O0_O0O(true)]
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

		// Token: 0x1700038B RID: 907
		// (get) Token: 0x0600120A RID: 4618 RVA: 0x0008012F File Offset: 0x0007E32F
		// (set) Token: 0x0600120B RID: 4619 RVA: 0x00080137 File Offset: 0x0007E337
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[o_00__("6397")]
		[Description("即将显示上下文菜单时触发")]
		[Category("交互")]
		[O0_O0O(true)]
		[o_oo_oOo__(1.0)]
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

		// Token: 0x1700038C RID: 908
		// (get) Token: 0x0600120C RID: 4620 RVA: 0x00080140 File Offset: 0x0007E340
		// (set) Token: 0x0600120D RID: 4621 RVA: 0x00080148 File Offset: 0x0007E348
		[o_00__("6269")]
		[Description("状态栏文本发生变化时执行")]
		[Category("交互")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[O0_O0O(true)]
		[o_oo_oOo__(2.0)]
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

		// Token: 0x1700038D RID: 909
		// (get) Token: 0x0600120E RID: 4622 RVA: 0x00080151 File Offset: 0x0007E351
		// (set) Token: 0x0600120F RID: 4623 RVA: 0x00080159 File Offset: 0x0007E359
		[Category("交互")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[o_00__("6270")]
		[o_oo_oOo__(3.0)]
		[O0_O0O(true)]
		[Description("JavaScript对话框显示前执行")]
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

		// Token: 0x1700038E RID: 910
		// (get) Token: 0x06001210 RID: 4624 RVA: 0x00080162 File Offset: 0x0007E362
		// (set) Token: 0x06001211 RID: 4625 RVA: 0x0008016A File Offset: 0x0007E36A
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[o_oo_oOo__(1.0)]
		[Description("开始下载文件时触发")]
		[o_00__("6991")]
		[Category("下载")]
		[O0_O0O(true)]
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

		// Token: 0x1700038F RID: 911
		// (get) Token: 0x06001212 RID: 4626 RVA: 0x00080173 File Offset: 0x0007E373
		// (set) Token: 0x06001213 RID: 4627 RVA: 0x0008017B File Offset: 0x0007E37B
		[Description("文件下载状态发生改变后触发")]
		[o_00__("6990")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[O0_O0O(true)]
		[o_oo_oOo__(2.0)]
		[Category("下载")]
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

		// Token: 0x17000390 RID: 912
		// (get) Token: 0x06001214 RID: 4628 RVA: 0x00080184 File Offset: 0x0007E384
		// (set) Token: 0x06001215 RID: 4629 RVA: 0x0008018C File Offset: 0x0007E38C
		[o_00__("6989")]
		[o_oo_oOo__(3.0)]
		[O0_O0O(true)]
		[Description("下载进度发生变化后触发，1秒最多触发1次")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[Category("下载")]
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

		// Token: 0x040006D8 RID: 1752
		private OO_O0 <<EMPTY_NAME>>;

		// Token: 0x040006D9 RID: 1753
		[CompilerGenerated]
		private bool <<EMPTY_NAME>>;

		// Token: 0x040006DA RID: 1754
		[CompilerGenerated]
		private bool <<EMPTY_NAME>>;

		// Token: 0x040006DB RID: 1755
		[CompilerGenerated]
		private bool <<EMPTY_NAME>>;

		// Token: 0x040006DC RID: 1756
		[CompilerGenerated]
		private bool <<EMPTY_NAME>>;

		// Token: 0x040006DD RID: 1757
		private EventString <<EMPTY_NAME>>;

		// Token: 0x040006DE RID: 1758
		private EventString <<EMPTY_NAME>>;

		// Token: 0x040006DF RID: 1759
		private EventString <<EMPTY_NAME>>;

		// Token: 0x040006E0 RID: 1760
		private EventString <<EMPTY_NAME>>;

		// Token: 0x040006E1 RID: 1761
		private EventString <<EMPTY_NAME>>;

		// Token: 0x040006E2 RID: 1762
		private EventString <<EMPTY_NAME>>;

		// Token: 0x040006E3 RID: 1763
		private EventString <<EMPTY_NAME>>;

		// Token: 0x040006E4 RID: 1764
		private EventString <<EMPTY_NAME>>;

		// Token: 0x040006E5 RID: 1765
		private EventString <<EMPTY_NAME>>;

		// Token: 0x040006E6 RID: 1766
		private EventString <<EMPTY_NAME>>;

		// Token: 0x040006E7 RID: 1767
		private EventString <<EMPTY_NAME>>;

		// Token: 0x040006E8 RID: 1768
		private EventString <<EMPTY_NAME>>;

		// Token: 0x040006E9 RID: 1769
		private EventString <<EMPTY_NAME>>;

		// Token: 0x040006EA RID: 1770
		private EventString <<EMPTY_NAME>>;

		// Token: 0x040006EB RID: 1771
		private EventString <<EMPTY_NAME>>;

		// Token: 0x040006EC RID: 1772
		private EventString <<EMPTY_NAME>>;

		// Token: 0x040006ED RID: 1773
		private EventString <<EMPTY_NAME>>;
	}
}
