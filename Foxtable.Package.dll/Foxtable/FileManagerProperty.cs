using System;
using System.Collections;
using System.ComponentModel;
using System.Drawing.Design;
using System.Windows.Forms;

namespace Foxtable
{
	// Token: 0x02000404 RID: 1028
	[O000o00("Control")]
	internal class FileManagerProperty : PropertyBase
	{
		// Token: 0x060042D2 RID: 17106 RVA: 0x001C233C File Offset: 0x001C053C
		public FileManagerProperty(ControlHolder A_0) : base(A_0)
		{
			this.o0OOo.O_00o_O. = true;
			this.oo00_o0.00. = true;
			this.o__0._. = true;
			this.o_._. = BooleanEnum.True;
			this.o__0._. = BooleanEnum.False;
			this.o_O0O.oO0oo0. = 21;
			this.o0OOo.O_00o_O. = (FileManager)A_0.ChildControl;
			try
			{
				foreach (object obj in this.o0OOo.O_00o_O..Controls)
				{
					((Control)obj).Enabled = false;
				}
			}
			finally
			{
				IEnumerator enumerator;
				if (enumerator is IDisposable)
				{
					(enumerator as IDisposable).Dispose();
				}
			}
		}

		// Token: 0x17000EB7 RID: 3767
		// (get) Token: 0x060042D3 RID: 17107 RVA: 0x001C23E0 File Offset: 0x001C05E0
		// (set) Token: 0x060042D4 RID: 17108 RVA: 0x001C23E8 File Offset: 0x001C05E8
		[o_oo_oOo__(2.1)]
		[MergableProperty(false)]
		[Category("基本")]
		[Editor(typeof(O000OO0__), typeof(UITypeEditor))]
		[DisplayName("绑定到")]
		[DefaultValue("")]
		public string BindingField
		{
			get
			{
				return this.oO_oo._O00O.;
			}
			set
			{
				this.oO_oo._O00O. = value;
			}
		}

		// Token: 0x17000EB8 RID: 3768
		// (get) Token: 0x060042D5 RID: 17109 RVA: 0x001C23F1 File Offset: 0x001C05F1
		// (set) Token: 0x060042D6 RID: 17110 RVA: 0x001C23F9 File Offset: 0x001C05F9
		[o_oo_oOo__(2.3)]
		[Category("基本")]
		[MergableProperty(true)]
		[Description("是否禁止用户修改。")]
		[DisplayName("只读")]
		public BooleanEnum ReadOnly
		{
			get
			{
				return this.o_O0O.oO0oo0.;
			}
			set
			{
				this.o_O0O.oO0oo0. = value;
			}
		}

		// Token: 0x17000EB9 RID: 3769
		// (get) Token: 0x060042D7 RID: 17111 RVA: 0x001C2402 File Offset: 0x001C0602
		// (set) Token: 0x060042D8 RID: 17112 RVA: 0x001C240A File Offset: 0x001C060A
		[o_oo_oOo__(2.0)]
		[MergableProperty(true)]
		[DisplayName("可见")]
		[DefaultValue(true)]
		[Category("杂项")]
		public bool Visible
		{
			get
			{
				return this.o0OOo.O_00o_O.;
			}
			set
			{
				this.o0OOo.O_00o_O. = value;
			}
		}

		// Token: 0x17000EBA RID: 3770
		// (get) Token: 0x060042D9 RID: 17113 RVA: 0x001C2413 File Offset: 0x001C0613
		// (set) Token: 0x060042DA RID: 17114 RVA: 0x001C2428 File Offset: 0x001C0628
		[Category("杂项")]
		[DisplayName("显示命令")]
		[o_oo_oOo__(2.1)]
		[DefaultValue(true)]
		[MergableProperty(true)]
		[Description("是否显示操作命令")]
		public bool CommandVisible
		{
			get
			{
				return !this.o0OOo.O_00o_O..SplitContainer1.Panel2Collapsed;
			}
			set
			{
				this.o0OOo.O_00o_O..SplitContainer1.Panel2Collapsed = !value;
			}
		}

		// Token: 0x17000EBB RID: 3771
		// (get) Token: 0x060042DB RID: 17115 RVA: 0x001C243E File Offset: 0x001C063E
		// (set) Token: 0x060042DC RID: 17116 RVA: 0x001C2446 File Offset: 0x001C0646
		[Category("杂项")]
		[Description("是否允许打开文件")]
		[DefaultValue(true)]
		[MergableProperty(true)]
		[o_oo_oOo__(2.5)]
		[DisplayName("允许打开")]
		public bool OpenEnabled
		{
			get
			{
				return this.oo00_o0.00.;
			}
			set
			{
				this.oo00_o0.00. = value;
			}
		}

		// Token: 0x17000EBC RID: 3772
		// (get) Token: 0x060042DD RID: 17117 RVA: 0x001C244F File Offset: 0x001C064F
		// (set) Token: 0x060042DE RID: 17118 RVA: 0x001C2457 File Offset: 0x001C0657
		[Category("设置")]
		[o_oo_oOo__(8.21)]
		[DisplayName("存放目录")]
		[Description("指定文件或者图片列附件的存放目录名称。")]
		[Editor(typeof(OOO_oo_O_o), typeof(UITypeEditor))]
		public string FolderName
		{
			get
			{
				return this.o_0ooO__O.o.;
			}
			set
			{
				this.o_0ooO__O.o. = value;
			}
		}

		// Token: 0x17000EBD RID: 3773
		// (get) Token: 0x060042DF RID: 17119 RVA: 0x001C2460 File Offset: 0x001C0660
		// (set) Token: 0x060042E0 RID: 17120 RVA: 0x001C2468 File Offset: 0x001C0668
		[o_oo_oOo__(8.22)]
		[Description("指定增加文件时，默认从什么目录选择文件。")]
		[Editor(typeof(OOO_oo_O_o), typeof(UITypeEditor))]
		[Category("设置")]
		[DisplayName("来源目录")]
		public string SourceFolder
		{
			get
			{
				return this.o0o.0oo0OO.;
			}
			set
			{
				this.o0o.0oo0OO. = value;
			}
		}

		// Token: 0x17000EBE RID: 3774
		// (get) Token: 0x060042E1 RID: 17121 RVA: 0x001C2471 File Offset: 0x001C0671
		// (set) Token: 0x060042E2 RID: 17122 RVA: 0x001C2479 File Offset: 0x001C0679
		[DefaultValue(1)]
		[DisplayName("自动复制附件")]
		[Category("设置")]
		[o_oo_oOo__(8.3)]
		[Description("在文件列或者图片列中，增加项目的时候，是否自动将该项目对应的文件复制到本地。")]
		public BooleanEnum AutoCopyAttachFile
		{
			get
			{
				return this.o_._.;
			}
			set
			{
				this.o_._. = value;
			}
		}

		// Token: 0x17000EBF RID: 3775
		// (get) Token: 0x060042E3 RID: 17123 RVA: 0x001C2482 File Offset: 0x001C0682
		// (set) Token: 0x060042E4 RID: 17124 RVA: 0x001C248A File Offset: 0x001C068A
		[DisplayName("自动删除附件")]
		[o_oo_oOo__(8.3)]
		[Category("设置")]
		[Description("在文件列或者图片列中，删除某项目的时候，是否自动删除该项目对应的文件，该属性仅对复制到本地的文件有效")]
		[DefaultValue(2)]
		public BooleanEnum AutoDeleteAttachFile
		{
			get
			{
				return this.o__0._.;
			}
			set
			{
				this.o__0._. = value;
			}
		}

		// Token: 0x17000EC0 RID: 3776
		// (get) Token: 0x060042E5 RID: 17125 RVA: 0x001C2493 File Offset: 0x001C0693
		// (set) Token: 0x060042E6 RID: 17126 RVA: 0x001C249B File Offset: 0x001C069B
		[DisplayName("文件类型筛选")]
		[o_oo_oOo__(8.4)]
		[Description("例如文本文件：Text files (*.txt)|*.txt|All files (*.*)|*.*\r\n筛选图片文件：Image Files(*.BMP;*.JPG;*.GIF)|*.BMP;*.JPG;*.GIF|All files (*.*)|*.*")]
		[Category("设置")]
		public string FileFilter
		{
			get
			{
				return this.O_.0O.;
			}
			set
			{
				this.O_.0O. = value;
			}
		}

		// Token: 0x17000EC1 RID: 3777
		// (get) Token: 0x060042E7 RID: 17127 RVA: 0x001C24A4 File Offset: 0x001C06A4
		// (set) Token: 0x060042E8 RID: 17128 RVA: 0x001C24AC File Offset: 0x001C06AC
		[DisplayName("远程文件")]
		[o_oo_oOo__(8.11)]
		[DefaultValue(false)]
		[Category("设置")]
		public bool Remote
		{
			get
			{
				return this.o__0_oO_0.00_o.;
			}
			set
			{
				this.o__0_oO_0.00_o. = value;
			}
		}

		// Token: 0x17000EC2 RID: 3778
		// (get) Token: 0x060042E9 RID: 17129 RVA: 0x001C24B5 File Offset: 0x001C06B5
		// (set) Token: 0x060042EA RID: 17130 RVA: 0x001C24BD File Offset: 0x001C06BD
		[DisplayName("服务器地址")]
		[o_oo_oOo__(8.12)]
		[Category("设置")]
		public string Host
		{
			get
			{
				return this.oo00_o0.00.;
			}
			set
			{
				this.oo00_o0.00. = value;
			}
		}

		// Token: 0x17000EC3 RID: 3779
		// (get) Token: 0x060042EB RID: 17131 RVA: 0x001C24C6 File Offset: 0x001C06C6
		// (set) Token: 0x060042EC RID: 17132 RVA: 0x001C24CE File Offset: 0x001C06CE
		[o_oo_oOo__(8.13)]
		[Category("设置")]
		[DisplayName("用户名")]
		public string Account
		{
			get
			{
				return this.o__0._.;
			}
			set
			{
				this.o__0._. = value;
			}
		}

		// Token: 0x17000EC4 RID: 3780
		// (get) Token: 0x060042ED RID: 17133 RVA: 0x001C24D7 File Offset: 0x001C06D7
		// (set) Token: 0x060042EE RID: 17134 RVA: 0x001C24DF File Offset: 0x001C06DF
		[DisplayName("用户密码")]
		[Category("设置")]
		[o_oo_oOo__(8.14)]
		public string Password
		{
			get
			{
				return this.o__0_oO_0.00_o.;
			}
			set
			{
				this.o__0_oO_0.00_o. = value;
			}
		}

		// Token: 0x17000EC5 RID: 3781
		// (get) Token: 0x060042EF RID: 17135 RVA: 0x001C24E8 File Offset: 0x001C06E8
		// (set) Token: 0x060042F0 RID: 17136 RVA: 0x001C24F0 File Offset: 0x001C06F0
		[DisplayName("UTF8编码")]
		[Category("设置")]
		[o_oo_oOo__(8.141)]
		[DefaultValue(false)]
		public bool UTF8
		{
			get
			{
				return this.OoO.O_o0OO_.;
			}
			set
			{
				this.OoO.O_o0OO_. = value;
			}
		}

		// Token: 0x17000EC6 RID: 3782
		// (get) Token: 0x060042F1 RID: 17137 RVA: 0x001C24F9 File Offset: 0x001C06F9
		// (set) Token: 0x060042F2 RID: 17138 RVA: 0x001C2501 File Offset: 0x001C0701
		[DefaultValue(21)]
		[o_oo_oOo__(8.142)]
		[Category("设置")]
		[DisplayName("端口号")]
		public int Port
		{
			get
			{
				return this.o_O0O.oO0oo0.;
			}
			set
			{
				this.o_O0O.oO0oo0. = value;
			}
		}

		// Token: 0x17000EC7 RID: 3783
		// (get) Token: 0x060042F3 RID: 17139 RVA: 0x001C250A File Offset: 0x001C070A
		// (set) Token: 0x060042F4 RID: 17140 RVA: 0x001C2512 File Offset: 0x001C0712
		[o_oo_oOo__(8.15)]
		[DisplayName("根目录")]
		[Category("设置")]
		public string RootDir
		{
			get
			{
				return this.o.0_oo.;
			}
			set
			{
				this.o.0_oo. = value;
			}
		}

		// Token: 0x17000EC8 RID: 3784
		// (get) Token: 0x060042F5 RID: 17141 RVA: 0x001C251B File Offset: 0x001C071B
		// (set) Token: 0x060042F6 RID: 17142 RVA: 0x001C2523 File Offset: 0x001C0723
		[DisplayName("自动更新文件")]
		[o_oo_oOo__(8.6)]
		[Category("设置")]
		[Description("是否自动更新远程文件")]
		[DefaultValue(true)]
		public bool AutoUpdate
		{
			get
			{
				return this.o__0._.;
			}
			set
			{
				this.o__0._. = value;
			}
		}

		// Token: 0x17000EC9 RID: 3785
		// (get) Token: 0x060042F7 RID: 17143 RVA: 0x001C252C File Offset: 0x001C072C
		// (set) Token: 0x060042F8 RID: 17144 RVA: 0x001C2539 File Offset: 0x001C0739
		[o_oo_oOo__(3.0)]
		[Description("确定用户按Tab键时，该控件获得焦点的顺序。")]
		[Category("杂项")]
		[MergableProperty(false)]
		[DisplayName("Tab键顺序")]
		public int TabIndex
		{
			get
			{
				return this.o0_oOo_._0O..TabIndex;
			}
			set
			{
				this.o0_oOo_._0O..TabIndex = value;
			}
		}

		// Token: 0x17000ECA RID: 3786
		// (get) Token: 0x060042F9 RID: 17145 RVA: 0x001C2547 File Offset: 0x001C0747
		// (set) Token: 0x060042FA RID: 17146 RVA: 0x001C2554 File Offset: 0x001C0754
		[Category("位置")]
		[MergableProperty(true)]
		[DisplayName("左")]
		[o_oo_oOo__(1.0)]
		public int Left
		{
			get
			{
				return this.o0_oOo_._0O..Left;
			}
			set
			{
				this.o0_oOo_._0O..Left = value;
			}
		}

		// Token: 0x17000ECB RID: 3787
		// (get) Token: 0x060042FB RID: 17147 RVA: 0x001C2562 File Offset: 0x001C0762
		// (set) Token: 0x060042FC RID: 17148 RVA: 0x001C256F File Offset: 0x001C076F
		[DisplayName("上")]
		[MergableProperty(true)]
		[o_oo_oOo__(2.0)]
		[Category("位置")]
		public int Top
		{
			get
			{
				return this.o0_oOo_._0O..Top;
			}
			set
			{
				this.o0_oOo_._0O..Top = value;
			}
		}

		// Token: 0x17000ECC RID: 3788
		// (get) Token: 0x060042FD RID: 17149 RVA: 0x001C257D File Offset: 0x001C077D
		// (set) Token: 0x060042FE RID: 17150 RVA: 0x001C258A File Offset: 0x001C078A
		[o_oo_oOo__(3.0)]
		[DisplayName("宽")]
		[Category("位置")]
		[MergableProperty(true)]
		public int Width
		{
			get
			{
				return this.o0_oOo_._0O..Width;
			}
			set
			{
				if (!this.o0_oOo_._0O..IsFixedWidth)
				{
					this.o0_oOo_._0O..Width = value;
				}
			}
		}

		// Token: 0x17000ECD RID: 3789
		// (get) Token: 0x060042FF RID: 17151 RVA: 0x001C25A5 File Offset: 0x001C07A5
		// (set) Token: 0x06004300 RID: 17152 RVA: 0x001C25B2 File Offset: 0x001C07B2
		[o_oo_oOo__(4.0)]
		[MergableProperty(true)]
		[DisplayName("高")]
		[Category("位置")]
		public int Height
		{
			get
			{
				return this.o0_oOo_._0O..Height;
			}
			set
			{
				if (!this.o0_oOo_._0O..IsFixedHeight)
				{
					this.o0_oOo_._0O..Height = value;
				}
			}
		}

		// Token: 0x17000ECE RID: 3790
		// (get) Token: 0x06004301 RID: 17153 RVA: 0x001C25CD File Offset: 0x001C07CD
		// (set) Token: 0x06004302 RID: 17154 RVA: 0x001C25DA File Offset: 0x001C07DA
		[Category("位置")]
		[MergableProperty(true)]
		[o_oo_oOo__(5.0)]
		[DisplayName("锚定")]
		[Description("在调整容器大小时，使控件的指定边缘和容器边缘的距离保持不变。")]
		public AnchorStyles Anchor
		{
			get
			{
				return this.o0_oOo_._0O..Anchor;
			}
			set
			{
				this.o0_oOo_._0O..Anchor = value;
			}
		}

		// Token: 0x17000ECF RID: 3791
		// (get) Token: 0x06004303 RID: 17155 RVA: 0x001C25E8 File Offset: 0x001C07E8
		// (set) Token: 0x06004304 RID: 17156 RVA: 0x001C25F5 File Offset: 0x001C07F5
		[DisplayName("停靠")]
		[Description("停靠到容器的指定边框。")]
		[o_oo_oOo__(5.1)]
		[Category("位置")]
		[MergableProperty(false)]
		public DockStyle Dock
		{
			get
			{
				return this.o0_oOo_._0O..Dock;
			}
			set
			{
				this.o0_oOo_._0O..Dock = value;
			}
		}

		// Token: 0x04001B58 RID: 7000
		private FileManager <<EMPTY_NAME>>;

		// Token: 0x04001B59 RID: 7001
		private BooleanEnum <<EMPTY_NAME>>;

		// Token: 0x04001B5A RID: 7002
		private string <<EMPTY_NAME>>;

		// Token: 0x04001B5B RID: 7003
		private bool <<EMPTY_NAME>>;

		// Token: 0x04001B5C RID: 7004
		private bool <<EMPTY_NAME>>;

		// Token: 0x04001B5D RID: 7005
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04001B5E RID: 7006
		private bool <<EMPTY_NAME>>;

		// Token: 0x04001B5F RID: 7007
		private bool <<EMPTY_NAME>>;

		// Token: 0x04001B60 RID: 7008
		private string <<EMPTY_NAME>>;

		// Token: 0x04001B61 RID: 7009
		private string <<EMPTY_NAME>>;

		// Token: 0x04001B62 RID: 7010
		private string <<EMPTY_NAME>>;

		// Token: 0x04001B63 RID: 7011
		private string <<EMPTY_NAME>>;

		// Token: 0x04001B64 RID: 7012
		private bool <<EMPTY_NAME>>;

		// Token: 0x04001B65 RID: 7013
		private string <<EMPTY_NAME>>;

		// Token: 0x04001B66 RID: 7014
		private string <<EMPTY_NAME>>;

		// Token: 0x04001B67 RID: 7015
		private BooleanEnum <<EMPTY_NAME>>;

		// Token: 0x04001B68 RID: 7016
		private BooleanEnum <<EMPTY_NAME>>;

		// Token: 0x04001B69 RID: 7017
		private string <<EMPTY_NAME>>;

		// Token: 0x04001B6A RID: 7018
		private int <<EMPTY_NAME>>;
	}
}
