using System;
using System.Collections;
using System.ComponentModel;
using System.Drawing.Design;
using System.Windows.Forms;

namespace Foxtable
{
	// Token: 0x02000414 RID: 1044
	[O000o00("Control")]
	internal class FileManagerProperty : PropertyBase
	{
		// Token: 0x06004581 RID: 17793 RVA: 0x001F2028 File Offset: 0x001F0228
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

		// Token: 0x17000EBC RID: 3772
		// (get) Token: 0x06004582 RID: 17794 RVA: 0x001F20CC File Offset: 0x001F02CC
		// (set) Token: 0x06004583 RID: 17795 RVA: 0x001F20D4 File Offset: 0x001F02D4
		[Category("基本")]
		[Editor(typeof(O000OO0__), typeof(UITypeEditor))]
		[MergableProperty(false)]
		[DisplayName("绑定到")]
		[o_oo_oOo__(2.1)]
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

		// Token: 0x17000EBD RID: 3773
		// (get) Token: 0x06004584 RID: 17796 RVA: 0x001F20DD File Offset: 0x001F02DD
		// (set) Token: 0x06004585 RID: 17797 RVA: 0x001F20E5 File Offset: 0x001F02E5
		[Description("是否禁止用户修改。")]
		[MergableProperty(true)]
		[o_oo_oOo__(2.3)]
		[DisplayName("只读")]
		[Category("基本")]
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

		// Token: 0x17000EBE RID: 3774
		// (get) Token: 0x06004586 RID: 17798 RVA: 0x001F20EE File Offset: 0x001F02EE
		// (set) Token: 0x06004587 RID: 17799 RVA: 0x001F20F6 File Offset: 0x001F02F6
		[DisplayName("可见")]
		[Category("杂项")]
		[o_oo_oOo__(2.0)]
		[DefaultValue(true)]
		[MergableProperty(true)]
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

		// Token: 0x17000EBF RID: 3775
		// (get) Token: 0x06004588 RID: 17800 RVA: 0x001F20FF File Offset: 0x001F02FF
		// (set) Token: 0x06004589 RID: 17801 RVA: 0x001F2114 File Offset: 0x001F0314
		[DefaultValue(true)]
		[DisplayName("显示命令")]
		[MergableProperty(true)]
		[Category("杂项")]
		[Description("是否显示操作命令")]
		[o_oo_oOo__(2.1)]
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

		// Token: 0x17000EC0 RID: 3776
		// (get) Token: 0x0600458A RID: 17802 RVA: 0x001F212A File Offset: 0x001F032A
		// (set) Token: 0x0600458B RID: 17803 RVA: 0x001F2132 File Offset: 0x001F0332
		[DisplayName("允许打开")]
		[o_oo_oOo__(2.5)]
		[Description("是否允许打开文件")]
		[Category("杂项")]
		[MergableProperty(true)]
		[DefaultValue(true)]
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

		// Token: 0x17000EC1 RID: 3777
		// (get) Token: 0x0600458C RID: 17804 RVA: 0x001F213B File Offset: 0x001F033B
		// (set) Token: 0x0600458D RID: 17805 RVA: 0x001F2143 File Offset: 0x001F0343
		[o_oo_oOo__(8.21)]
		[Category("设置")]
		[DisplayName("存放目录")]
		[Editor(typeof(OOO_oo_O_o), typeof(UITypeEditor))]
		[Description("指定文件或者图片列附件的存放目录名称。")]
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

		// Token: 0x17000EC2 RID: 3778
		// (get) Token: 0x0600458E RID: 17806 RVA: 0x001F214C File Offset: 0x001F034C
		// (set) Token: 0x0600458F RID: 17807 RVA: 0x001F2154 File Offset: 0x001F0354
		[o_oo_oOo__(8.22)]
		[Category("设置")]
		[DisplayName("来源目录")]
		[Description("指定增加文件时，默认从什么目录选择文件。")]
		[Editor(typeof(OOO_oo_O_o), typeof(UITypeEditor))]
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

		// Token: 0x17000EC3 RID: 3779
		// (get) Token: 0x06004590 RID: 17808 RVA: 0x001F215D File Offset: 0x001F035D
		// (set) Token: 0x06004591 RID: 17809 RVA: 0x001F2165 File Offset: 0x001F0365
		[DefaultValue(1)]
		[o_oo_oOo__(8.3)]
		[Category("设置")]
		[DisplayName("自动复制附件")]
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

		// Token: 0x17000EC4 RID: 3780
		// (get) Token: 0x06004592 RID: 17810 RVA: 0x001F216E File Offset: 0x001F036E
		// (set) Token: 0x06004593 RID: 17811 RVA: 0x001F2176 File Offset: 0x001F0376
		[Description("在文件列或者图片列中，删除某项目的时候，是否自动删除该项目对应的文件，该属性仅对复制到本地的文件有效")]
		[o_oo_oOo__(8.3)]
		[Category("设置")]
		[DisplayName("自动删除附件")]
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

		// Token: 0x17000EC5 RID: 3781
		// (get) Token: 0x06004594 RID: 17812 RVA: 0x001F217F File Offset: 0x001F037F
		// (set) Token: 0x06004595 RID: 17813 RVA: 0x001F2187 File Offset: 0x001F0387
		[o_oo_oOo__(8.4)]
		[Category("设置")]
		[DisplayName("文件类型筛选")]
		[Description("例如文本文件：Text files (*.txt)|*.txt|All files (*.*)|*.*\r\n筛选图片文件：Image Files(*.BMP;*.JPG;*.GIF)|*.BMP;*.JPG;*.GIF|All files (*.*)|*.*")]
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

		// Token: 0x17000EC6 RID: 3782
		// (get) Token: 0x06004596 RID: 17814 RVA: 0x001F2190 File Offset: 0x001F0390
		// (set) Token: 0x06004597 RID: 17815 RVA: 0x001F2198 File Offset: 0x001F0398
		[Category("设置")]
		[DefaultValue(false)]
		[o_oo_oOo__(8.11)]
		[DisplayName("远程文件")]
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

		// Token: 0x17000EC7 RID: 3783
		// (get) Token: 0x06004598 RID: 17816 RVA: 0x001F21A1 File Offset: 0x001F03A1
		// (set) Token: 0x06004599 RID: 17817 RVA: 0x001F21A9 File Offset: 0x001F03A9
		[Category("设置")]
		[DisplayName("服务器地址")]
		[o_oo_oOo__(8.12)]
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

		// Token: 0x17000EC8 RID: 3784
		// (get) Token: 0x0600459A RID: 17818 RVA: 0x001F21B2 File Offset: 0x001F03B2
		// (set) Token: 0x0600459B RID: 17819 RVA: 0x001F21BA File Offset: 0x001F03BA
		[o_oo_oOo__(8.13)]
		[DisplayName("用户名")]
		[Category("设置")]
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

		// Token: 0x17000EC9 RID: 3785
		// (get) Token: 0x0600459C RID: 17820 RVA: 0x001F21C3 File Offset: 0x001F03C3
		// (set) Token: 0x0600459D RID: 17821 RVA: 0x001F21CB File Offset: 0x001F03CB
		[o_oo_oOo__(8.14)]
		[DisplayName("用户密码")]
		[Category("设置")]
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

		// Token: 0x17000ECA RID: 3786
		// (get) Token: 0x0600459E RID: 17822 RVA: 0x001F21D4 File Offset: 0x001F03D4
		// (set) Token: 0x0600459F RID: 17823 RVA: 0x001F21DC File Offset: 0x001F03DC
		[DefaultValue(false)]
		[o_oo_oOo__(8.141)]
		[DisplayName("UTF8编码")]
		[Category("设置")]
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

		// Token: 0x17000ECB RID: 3787
		// (get) Token: 0x060045A0 RID: 17824 RVA: 0x001F21E5 File Offset: 0x001F03E5
		// (set) Token: 0x060045A1 RID: 17825 RVA: 0x001F21ED File Offset: 0x001F03ED
		[Category("设置")]
		[DefaultValue(21)]
		[o_oo_oOo__(8.142)]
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

		// Token: 0x17000ECC RID: 3788
		// (get) Token: 0x060045A2 RID: 17826 RVA: 0x001F21F6 File Offset: 0x001F03F6
		// (set) Token: 0x060045A3 RID: 17827 RVA: 0x001F21FE File Offset: 0x001F03FE
		[Category("设置")]
		[o_oo_oOo__(8.15)]
		[DisplayName("根目录")]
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

		// Token: 0x17000ECD RID: 3789
		// (get) Token: 0x060045A4 RID: 17828 RVA: 0x001F2207 File Offset: 0x001F0407
		// (set) Token: 0x060045A5 RID: 17829 RVA: 0x001F220F File Offset: 0x001F040F
		[DefaultValue(true)]
		[Category("设置")]
		[DisplayName("自动更新文件")]
		[o_oo_oOo__(8.6)]
		[Description("是否自动更新远程文件")]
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

		// Token: 0x17000ECE RID: 3790
		// (get) Token: 0x060045A6 RID: 17830 RVA: 0x001F2218 File Offset: 0x001F0418
		// (set) Token: 0x060045A7 RID: 17831 RVA: 0x001F2225 File Offset: 0x001F0425
		[MergableProperty(false)]
		[o_oo_oOo__(3.0)]
		[Description("确定用户按Tab键时，该控件获得焦点的顺序。")]
		[Category("杂项")]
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

		// Token: 0x17000ECF RID: 3791
		// (get) Token: 0x060045A8 RID: 17832 RVA: 0x001F2233 File Offset: 0x001F0433
		// (set) Token: 0x060045A9 RID: 17833 RVA: 0x001F2240 File Offset: 0x001F0440
		[o_oo_oOo__(1.0)]
		[MergableProperty(true)]
		[DisplayName("左")]
		[Category("位置")]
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

		// Token: 0x17000ED0 RID: 3792
		// (get) Token: 0x060045AA RID: 17834 RVA: 0x001F224E File Offset: 0x001F044E
		// (set) Token: 0x060045AB RID: 17835 RVA: 0x001F225B File Offset: 0x001F045B
		[Category("位置")]
		[o_oo_oOo__(2.0)]
		[MergableProperty(true)]
		[DisplayName("上")]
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

		// Token: 0x17000ED1 RID: 3793
		// (get) Token: 0x060045AC RID: 17836 RVA: 0x001F2269 File Offset: 0x001F0469
		// (set) Token: 0x060045AD RID: 17837 RVA: 0x001F2276 File Offset: 0x001F0476
		[DisplayName("宽")]
		[o_oo_oOo__(3.0)]
		[MergableProperty(true)]
		[Category("位置")]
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

		// Token: 0x17000ED2 RID: 3794
		// (get) Token: 0x060045AE RID: 17838 RVA: 0x001F2291 File Offset: 0x001F0491
		// (set) Token: 0x060045AF RID: 17839 RVA: 0x001F229E File Offset: 0x001F049E
		[MergableProperty(true)]
		[o_oo_oOo__(4.0)]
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

		// Token: 0x17000ED3 RID: 3795
		// (get) Token: 0x060045B0 RID: 17840 RVA: 0x001F22B9 File Offset: 0x001F04B9
		// (set) Token: 0x060045B1 RID: 17841 RVA: 0x001F22C6 File Offset: 0x001F04C6
		[o_oo_oOo__(5.0)]
		[DisplayName("锚定")]
		[Description("在调整容器大小时，使控件的指定边缘和容器边缘的距离保持不变。")]
		[Category("位置")]
		[MergableProperty(true)]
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

		// Token: 0x17000ED4 RID: 3796
		// (get) Token: 0x060045B2 RID: 17842 RVA: 0x001F22D4 File Offset: 0x001F04D4
		// (set) Token: 0x060045B3 RID: 17843 RVA: 0x001F22E1 File Offset: 0x001F04E1
		[o_oo_oOo__(5.1)]
		[DisplayName("停靠")]
		[MergableProperty(false)]
		[Category("位置")]
		[Description("停靠到容器的指定边框。")]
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

		// Token: 0x04001C2D RID: 7213
		private FileManager <<EMPTY_NAME>>;

		// Token: 0x04001C2E RID: 7214
		private BooleanEnum <<EMPTY_NAME>>;

		// Token: 0x04001C2F RID: 7215
		private string <<EMPTY_NAME>>;

		// Token: 0x04001C30 RID: 7216
		private bool <<EMPTY_NAME>>;

		// Token: 0x04001C31 RID: 7217
		private bool <<EMPTY_NAME>>;

		// Token: 0x04001C32 RID: 7218
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04001C33 RID: 7219
		private bool <<EMPTY_NAME>>;

		// Token: 0x04001C34 RID: 7220
		private bool <<EMPTY_NAME>>;

		// Token: 0x04001C35 RID: 7221
		private string <<EMPTY_NAME>>;

		// Token: 0x04001C36 RID: 7222
		private string <<EMPTY_NAME>>;

		// Token: 0x04001C37 RID: 7223
		private string <<EMPTY_NAME>>;

		// Token: 0x04001C38 RID: 7224
		private string <<EMPTY_NAME>>;

		// Token: 0x04001C39 RID: 7225
		private bool <<EMPTY_NAME>>;

		// Token: 0x04001C3A RID: 7226
		private string <<EMPTY_NAME>>;

		// Token: 0x04001C3B RID: 7227
		private string <<EMPTY_NAME>>;

		// Token: 0x04001C3C RID: 7228
		private BooleanEnum <<EMPTY_NAME>>;

		// Token: 0x04001C3D RID: 7229
		private BooleanEnum <<EMPTY_NAME>>;

		// Token: 0x04001C3E RID: 7230
		private string <<EMPTY_NAME>>;

		// Token: 0x04001C3F RID: 7231
		private int <<EMPTY_NAME>>;
	}
}
