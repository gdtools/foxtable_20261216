using System;
using System.Collections;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Design;
using System.Windows.Forms;

namespace Foxtable
{
	// Token: 0x0200040F RID: 1039
	[O000o00("Control")]
	internal class PictureViewerProperty : PropertyBase
	{
		// Token: 0x06004448 RID: 17480 RVA: 0x001C3A24 File Offset: 0x001C1C24
		public PictureViewerProperty(ControlHolder A_0) : base(A_0)
		{
			this.oO0OO.o0. = true;
			this.oO._OO_0ooO. = true;
			this.oOoO_.0O_O_0o. = true;
			this.oOO_0O.oo. = true;
			this.oo.oo0o0. = true;
			this.o._OoO__0O__. = BooleanEnum.True;
			this.O0O0.O. = BooleanEnum.False;
			this.O.0o0oO0_. = 21;
			this.oO0OO.o0. = (PictureViewer)A_0.ChildControl;
			try
			{
				foreach (object obj in this.oO0OO.o0..Controls)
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

		// Token: 0x17000F6D RID: 3949
		// (get) Token: 0x06004449 RID: 17481 RVA: 0x001C3AD4 File Offset: 0x001C1CD4
		// (set) Token: 0x0600444A RID: 17482 RVA: 0x001C3ADC File Offset: 0x001C1CDC
		[DisplayName("绑定到")]
		[MergableProperty(false)]
		[Editor(typeof(O000OO0__), typeof(UITypeEditor))]
		[DefaultValue("")]
		[o_oo_oOo__(2.1)]
		[Category("基本")]
		public string BindingField
		{
			get
			{
				return this.oooO.o0_.;
			}
			set
			{
				this.oooO.o0_. = value;
			}
		}

		// Token: 0x17000F6E RID: 3950
		// (get) Token: 0x0600444B RID: 17483 RVA: 0x001C3AE5 File Offset: 0x001C1CE5
		// (set) Token: 0x0600444C RID: 17484 RVA: 0x001C3AED File Offset: 0x001C1CED
		[DisplayName("只读")]
		[Category("基本")]
		[MergableProperty(true)]
		[Description("是否禁止用户修改。")]
		[o_oo_oOo__(2.3)]
		public BooleanEnum ReadOnly
		{
			get
			{
				return this.O.0o0oO0_.;
			}
			set
			{
				this.O.0o0oO0_. = value;
			}
		}

		// Token: 0x17000F6F RID: 3951
		// (get) Token: 0x0600444D RID: 17485 RVA: 0x001C3AF6 File Offset: 0x001C1CF6
		// (set) Token: 0x0600444E RID: 17486 RVA: 0x001C3AFE File Offset: 0x001C1CFE
		[o_oo_oOo__(10.0)]
		[DefaultValue(true)]
		[Category("输出")]
		[Description("打印窗口时是否打印此控件。")]
		[DisplayName("允许打印")]
		[MergableProperty(true)]
		public bool Printable
		{
			get
			{
				return this.oOoO_.0O_O_0o.;
			}
			set
			{
				this.oOoO_.0O_O_0o. = value;
			}
		}

		// Token: 0x17000F70 RID: 3952
		// (get) Token: 0x0600444F RID: 17487 RVA: 0x001C3B07 File Offset: 0x001C1D07
		// (set) Token: 0x06004450 RID: 17488 RVA: 0x001C3B0F File Offset: 0x001C1D0F
		[MergableProperty(true)]
		[o_oo_oOo__(10.1)]
		[DefaultValue(false)]
		[DisplayName("另起一页")]
		[Category("输出")]
		[Description("打印时是否从此控件开始另起一页。")]
		public bool NewPage
		{
			get
			{
				return this.ooOO0o_._0_0.;
			}
			set
			{
				this.ooOO0o_._0_0. = value;
			}
		}

		// Token: 0x17000F71 RID: 3953
		// (get) Token: 0x06004451 RID: 17489 RVA: 0x001C3B18 File Offset: 0x001C1D18
		// (set) Token: 0x06004452 RID: 17490 RVA: 0x001C3B28 File Offset: 0x001C1D28
		[DisplayName("自动缩放")]
		[DefaultValue(true)]
		[o_oo_oOo__(0.1)]
		[Category("杂项")]
		[MergableProperty(true)]
		public bool AutoSize
		{
			get
			{
				return this.oO0OO.o0..SizeMode == PictureBoxSizeMode.Zoom;
			}
			set
			{
				if (value)
				{
					this.oO0OO.o0..SizeMode = PictureBoxSizeMode.Zoom;
					return;
				}
				this.oO0OO.o0..SizeMode = PictureBoxSizeMode.AutoSize;
			}
		}

		// Token: 0x17000F72 RID: 3954
		// (get) Token: 0x06004453 RID: 17491 RVA: 0x001C3B46 File Offset: 0x001C1D46
		// (set) Token: 0x06004454 RID: 17492 RVA: 0x001C3B58 File Offset: 0x001C1D58
		[Category("杂项")]
		[o_oo_oOo__(0.2)]
		[DisplayName("背景颜色")]
		[MergableProperty(true)]
		public Color BackColor
		{
			get
			{
				return this.oO0OO.o0..C1PictureBox1.BackColor;
			}
			set
			{
				this.oO0OO.o0..C1PictureBox1.BackColor = value;
				this.oO0OO.o0..Panel2.BackColor = value;
			}
		}

		// Token: 0x17000F73 RID: 3955
		// (get) Token: 0x06004455 RID: 17493 RVA: 0x001C3B7C File Offset: 0x001C1D7C
		// (set) Token: 0x06004456 RID: 17494 RVA: 0x001C3B84 File Offset: 0x001C1D84
		[o_oo_oOo__(2.0)]
		[DefaultValue(true)]
		[Category("杂项")]
		[MergableProperty(true)]
		[DisplayName("可见")]
		public bool Visible
		{
			get
			{
				return this.oO0OO.o0.;
			}
			set
			{
				this.oO0OO.o0. = value;
			}
		}

		// Token: 0x17000F74 RID: 3956
		// (get) Token: 0x06004457 RID: 17495 RVA: 0x001C3B8D File Offset: 0x001C1D8D
		// (set) Token: 0x06004458 RID: 17496 RVA: 0x001C3B9A File Offset: 0x001C1D9A
		[o_oo_oOo__(3.0)]
		[Category("杂项")]
		[DisplayName("Tab键顺序")]
		[MergableProperty(false)]
		[Description("确定用户按Tab键时，该控件获得焦点的顺序。")]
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

		// Token: 0x17000F75 RID: 3957
		// (get) Token: 0x06004459 RID: 17497 RVA: 0x001C3BA8 File Offset: 0x001C1DA8
		// (set) Token: 0x0600445A RID: 17498 RVA: 0x001C3BBD File Offset: 0x001C1DBD
		[o_oo_oOo__(2.1)]
		[Description("是否显示操作命令")]
		[DefaultValue(true)]
		[Category("杂项")]
		[DisplayName("显示命令")]
		[MergableProperty(true)]
		public bool CommandVisible
		{
			get
			{
				return !this.oO0OO.o0..SplitContainer.Panel2Collapsed;
			}
			set
			{
				this.oO0OO.o0..SplitContainer.Panel2Collapsed = !value;
			}
		}

		// Token: 0x17000F76 RID: 3958
		// (get) Token: 0x0600445B RID: 17499 RVA: 0x001C3BD3 File Offset: 0x001C1DD3
		// (set) Token: 0x0600445C RID: 17500 RVA: 0x001C3BDB File Offset: 0x001C1DDB
		[Category("杂项")]
		[MergableProperty(true)]
		[Description("是否允许打开图片")]
		[o_oo_oOo__(2.5)]
		[DisplayName("允许打开")]
		[DefaultValue(true)]
		public bool OpenEnabled
		{
			get
			{
				return this.oO._OO_0ooO.;
			}
			set
			{
				this.oO._OO_0ooO. = value;
			}
		}

		// Token: 0x17000F77 RID: 3959
		// (get) Token: 0x0600445D RID: 17501 RVA: 0x001C3BE4 File Offset: 0x001C1DE4
		// (set) Token: 0x0600445E RID: 17502 RVA: 0x001C3BEC File Offset: 0x001C1DEC
		[o_oo_oOo__(8.21)]
		[Category("设置")]
		[DisplayName("存放目录")]
		[Description("指定文件或者图片列附件的存放目录名称。")]
		[Editor(typeof(OOO_oo_O_o), typeof(UITypeEditor))]
		public string FolderName
		{
			get
			{
				return this.O.OO_oOooOoO_0.;
			}
			set
			{
				this.O.OO_oOooOoO_0. = value;
			}
		}

		// Token: 0x17000F78 RID: 3960
		// (get) Token: 0x0600445F RID: 17503 RVA: 0x001C3BF5 File Offset: 0x001C1DF5
		// (set) Token: 0x06004460 RID: 17504 RVA: 0x001C3BFD File Offset: 0x001C1DFD
		[Editor(typeof(OOO_oo_O_o), typeof(UITypeEditor))]
		[o_oo_oOo__(8.22)]
		[Category("设置")]
		[DisplayName("来源目录")]
		[Description("指定增加文件时，默认从什么目录选择文件。")]
		public string SourceFolder
		{
			get
			{
				return this.OOo0ooOO._.;
			}
			set
			{
				this.OOo0ooOO._. = value;
			}
		}

		// Token: 0x17000F79 RID: 3961
		// (get) Token: 0x06004461 RID: 17505 RVA: 0x001C3C06 File Offset: 0x001C1E06
		// (set) Token: 0x06004462 RID: 17506 RVA: 0x001C3C0E File Offset: 0x001C1E0E
		[Description("在文件列或者图片列中，增加项目的时候，是否自动将该项目对应的文件复制到本地。")]
		[o_oo_oOo__(8.3)]
		[DefaultValue(1)]
		[DisplayName("自动复制附件")]
		[Category("设置")]
		public BooleanEnum AutoCopyAttachFile
		{
			get
			{
				return this.o._OoO__0O__.;
			}
			set
			{
				this.o._OoO__0O__. = value;
			}
		}

		// Token: 0x17000F7A RID: 3962
		// (get) Token: 0x06004463 RID: 17507 RVA: 0x001C3C17 File Offset: 0x001C1E17
		// (set) Token: 0x06004464 RID: 17508 RVA: 0x001C3C1F File Offset: 0x001C1E1F
		[DisplayName("自动删除附件")]
		[Description("在文件列或者图片列中，删除某项目的时候，是否自动删除该项目对应的文件，该属性仅对复制到本地的文件有效")]
		[DefaultValue(2)]
		[Category("设置")]
		[o_oo_oOo__(8.3)]
		public BooleanEnum AutoDeleteAttachFile
		{
			get
			{
				return this.O0O0.O.;
			}
			set
			{
				this.O0O0.O. = value;
			}
		}

		// Token: 0x17000F7B RID: 3963
		// (get) Token: 0x06004465 RID: 17509 RVA: 0x001C3C28 File Offset: 0x001C1E28
		// (set) Token: 0x06004466 RID: 17510 RVA: 0x001C3C30 File Offset: 0x001C1E30
		[DisplayName("文件类型筛选")]
		[o_oo_oOo__(8.4)]
		[Category("设置")]
		[Description("例如文本文件：Text files (*.txt)|*.txt|All files (*.*)|*.*\r\n筛选图片文件：Image Files(*.BMP;*.JPG;*.GIF)|*.BMP;*.JPG;*.GIF|All files (*.*)|*.*")]
		public string FileFilter
		{
			get
			{
				return this.o_0O0_o_O0.0.;
			}
			set
			{
				this.o_0O0_o_O0.0. = value;
			}
		}

		// Token: 0x17000F7C RID: 3964
		// (get) Token: 0x06004467 RID: 17511 RVA: 0x001C3C39 File Offset: 0x001C1E39
		// (set) Token: 0x06004468 RID: 17512 RVA: 0x001C3C41 File Offset: 0x001C1E41
		[o_oo_oOo__(8.11)]
		[DisplayName("远程文件")]
		[DefaultValue(false)]
		[Category("设置")]
		public bool Remote
		{
			get
			{
				return this.O0O_o._oo.;
			}
			set
			{
				this.O0O_o._oo. = value;
			}
		}

		// Token: 0x17000F7D RID: 3965
		// (get) Token: 0x06004469 RID: 17513 RVA: 0x001C3C4A File Offset: 0x001C1E4A
		// (set) Token: 0x0600446A RID: 17514 RVA: 0x001C3C52 File Offset: 0x001C1E52
		[o_oo_oOo__(8.12)]
		[DisplayName("服务器地址")]
		[Category("设置")]
		public string Host
		{
			get
			{
				return this.oO._OO_0ooO.;
			}
			set
			{
				this.oO._OO_0ooO. = value;
			}
		}

		// Token: 0x17000F7E RID: 3966
		// (get) Token: 0x0600446B RID: 17515 RVA: 0x001C3C5B File Offset: 0x001C1E5B
		// (set) Token: 0x0600446C RID: 17516 RVA: 0x001C3C63 File Offset: 0x001C1E63
		[DisplayName("用户名")]
		[Category("设置")]
		[o_oo_oOo__(8.13)]
		public string Account
		{
			get
			{
				return this.O0O0.O.;
			}
			set
			{
				this.O0O0.O. = value;
			}
		}

		// Token: 0x17000F7F RID: 3967
		// (get) Token: 0x0600446D RID: 17517 RVA: 0x001C3C6C File Offset: 0x001C1E6C
		// (set) Token: 0x0600446E RID: 17518 RVA: 0x001C3C74 File Offset: 0x001C1E74
		[DisplayName("用户密码")]
		[o_oo_oOo__(8.14)]
		[Category("设置")]
		public string Password
		{
			get
			{
				return this.ooOO0o_._0_0.;
			}
			set
			{
				this.ooOO0o_._0_0. = value;
			}
		}

		// Token: 0x17000F80 RID: 3968
		// (get) Token: 0x0600446F RID: 17519 RVA: 0x001C3C7D File Offset: 0x001C1E7D
		// (set) Token: 0x06004470 RID: 17520 RVA: 0x001C3C85 File Offset: 0x001C1E85
		[DisplayName("UTF8编码")]
		[DefaultValue(false)]
		[o_oo_oOo__(8.141)]
		[Category("设置")]
		public bool UTF8
		{
			get
			{
				return this.o0oo_O_.0_oo.;
			}
			set
			{
				this.o0oo_O_.0_oo. = value;
			}
		}

		// Token: 0x17000F81 RID: 3969
		// (get) Token: 0x06004471 RID: 17521 RVA: 0x001C3C8E File Offset: 0x001C1E8E
		// (set) Token: 0x06004472 RID: 17522 RVA: 0x001C3C96 File Offset: 0x001C1E96
		[DefaultValue(21)]
		[DisplayName("端口号")]
		[o_oo_oOo__(8.142)]
		[Category("设置")]
		public int Port
		{
			get
			{
				return this.O.0o0oO0_.;
			}
			set
			{
				this.O.0o0oO0_. = value;
			}
		}

		// Token: 0x17000F82 RID: 3970
		// (get) Token: 0x06004473 RID: 17523 RVA: 0x001C3C9F File Offset: 0x001C1E9F
		// (set) Token: 0x06004474 RID: 17524 RVA: 0x001C3CA7 File Offset: 0x001C1EA7
		[DisplayName("根目录")]
		[o_oo_oOo__(8.15)]
		[Category("设置")]
		public string RootDir
		{
			get
			{
				return this.O__o_0oO._oo_.;
			}
			set
			{
				this.O__o_0oO._oo_. = value;
			}
		}

		// Token: 0x17000F83 RID: 3971
		// (get) Token: 0x06004475 RID: 17525 RVA: 0x001C3CB0 File Offset: 0x001C1EB0
		// (set) Token: 0x06004476 RID: 17526 RVA: 0x001C3CB8 File Offset: 0x001C1EB8
		[o_oo_oOo__(8.5)]
		[DefaultValue(true)]
		[Category("设置")]
		[DisplayName("自动下载图片")]
		[Description("是否自动下载远程图片。")]
		public bool AutoDownload
		{
			get
			{
				return this.oOO_0O.oo.;
			}
			set
			{
				this.oOO_0O.oo. = value;
			}
		}

		// Token: 0x17000F84 RID: 3972
		// (get) Token: 0x06004477 RID: 17527 RVA: 0x001C3CC1 File Offset: 0x001C1EC1
		// (set) Token: 0x06004478 RID: 17528 RVA: 0x001C3CC9 File Offset: 0x001C1EC9
		[DefaultValue(true)]
		[DisplayName("自动更新文件")]
		[Description("是否自动更新远程文件")]
		[o_oo_oOo__(8.6)]
		[Category("设置")]
		public bool AutoUpdate
		{
			get
			{
				return this.oo.oo0o0.;
			}
			set
			{
				this.oo.oo0o0. = value;
			}
		}

		// Token: 0x17000F85 RID: 3973
		// (get) Token: 0x06004479 RID: 17529 RVA: 0x001C3CD2 File Offset: 0x001C1ED2
		// (set) Token: 0x0600447A RID: 17530 RVA: 0x001C3CDF File Offset: 0x001C1EDF
		[o_oo_oOo__(1.0)]
		[Category("位置")]
		[MergableProperty(true)]
		[DisplayName("左")]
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

		// Token: 0x17000F86 RID: 3974
		// (get) Token: 0x0600447B RID: 17531 RVA: 0x001C3CED File Offset: 0x001C1EED
		// (set) Token: 0x0600447C RID: 17532 RVA: 0x001C3CFA File Offset: 0x001C1EFA
		[DisplayName("上")]
		[o_oo_oOo__(2.0)]
		[MergableProperty(true)]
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

		// Token: 0x17000F87 RID: 3975
		// (get) Token: 0x0600447D RID: 17533 RVA: 0x001C3D08 File Offset: 0x001C1F08
		// (set) Token: 0x0600447E RID: 17534 RVA: 0x001C3D15 File Offset: 0x001C1F15
		[Category("位置")]
		[MergableProperty(true)]
		[o_oo_oOo__(3.0)]
		[DisplayName("宽")]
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

		// Token: 0x17000F88 RID: 3976
		// (get) Token: 0x0600447F RID: 17535 RVA: 0x001C3D30 File Offset: 0x001C1F30
		// (set) Token: 0x06004480 RID: 17536 RVA: 0x001C3D3D File Offset: 0x001C1F3D
		[Category("位置")]
		[o_oo_oOo__(4.0)]
		[MergableProperty(true)]
		[DisplayName("高")]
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

		// Token: 0x17000F89 RID: 3977
		// (get) Token: 0x06004481 RID: 17537 RVA: 0x001C3D58 File Offset: 0x001C1F58
		// (set) Token: 0x06004482 RID: 17538 RVA: 0x001C3D65 File Offset: 0x001C1F65
		[o_oo_oOo__(5.0)]
		[MergableProperty(true)]
		[Description("在调整容器大小时，使控件的指定边缘和容器边缘的距离保持不变。")]
		[DisplayName("锚定")]
		[Category("位置")]
		[DefaultValue(5)]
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

		// Token: 0x17000F8A RID: 3978
		// (get) Token: 0x06004483 RID: 17539 RVA: 0x001C3D73 File Offset: 0x001C1F73
		// (set) Token: 0x06004484 RID: 17540 RVA: 0x001C3D80 File Offset: 0x001C1F80
		[o_oo_oOo__(5.1)]
		[DisplayName("停靠")]
		[Category("位置")]
		[Description("停靠到容器的指定边框。")]
		[DefaultValue(0)]
		[MergableProperty(true)]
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

		// Token: 0x04001BD3 RID: 7123
		private PictureViewer <<EMPTY_NAME>>;

		// Token: 0x04001BD4 RID: 7124
		private BooleanEnum <<EMPTY_NAME>>;

		// Token: 0x04001BD5 RID: 7125
		private string <<EMPTY_NAME>>;

		// Token: 0x04001BD6 RID: 7126
		private bool <<EMPTY_NAME>>;

		// Token: 0x04001BD7 RID: 7127
		private bool <<EMPTY_NAME>>;

		// Token: 0x04001BD8 RID: 7128
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04001BD9 RID: 7129
		private bool <<EMPTY_NAME>>;

		// Token: 0x04001BDA RID: 7130
		private bool <<EMPTY_NAME>>;

		// Token: 0x04001BDB RID: 7131
		private bool <<EMPTY_NAME>>;

		// Token: 0x04001BDC RID: 7132
		private string <<EMPTY_NAME>>;

		// Token: 0x04001BDD RID: 7133
		private string <<EMPTY_NAME>>;

		// Token: 0x04001BDE RID: 7134
		private string <<EMPTY_NAME>>;

		// Token: 0x04001BDF RID: 7135
		private string <<EMPTY_NAME>>;

		// Token: 0x04001BE0 RID: 7136
		private bool <<EMPTY_NAME>>;

		// Token: 0x04001BE1 RID: 7137
		private bool <<EMPTY_NAME>>;

		// Token: 0x04001BE2 RID: 7138
		private bool <<EMPTY_NAME>>;

		// Token: 0x04001BE3 RID: 7139
		private string <<EMPTY_NAME>>;

		// Token: 0x04001BE4 RID: 7140
		private string <<EMPTY_NAME>>;

		// Token: 0x04001BE5 RID: 7141
		private BooleanEnum <<EMPTY_NAME>>;

		// Token: 0x04001BE6 RID: 7142
		private BooleanEnum <<EMPTY_NAME>>;

		// Token: 0x04001BE7 RID: 7143
		private string <<EMPTY_NAME>>;

		// Token: 0x04001BE8 RID: 7144
		private int <<EMPTY_NAME>>;
	}
}
