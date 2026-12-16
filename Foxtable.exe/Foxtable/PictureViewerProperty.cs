using System;
using System.Collections;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Design;
using System.Windows.Forms;

namespace Foxtable
{
	// Token: 0x0200041F RID: 1055
	[O000o00("Control")]
	internal class PictureViewerProperty : PropertyBase
	{
		// Token: 0x060046F7 RID: 18167 RVA: 0x001F3710 File Offset: 0x001F1910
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

		// Token: 0x17000F72 RID: 3954
		// (get) Token: 0x060046F8 RID: 18168 RVA: 0x001F37C0 File Offset: 0x001F19C0
		// (set) Token: 0x060046F9 RID: 18169 RVA: 0x001F37C8 File Offset: 0x001F19C8
		[DisplayName("绑定到")]
		[o_oo_oOo__(2.1)]
		[Category("基本")]
		[DefaultValue("")]
		[Editor(typeof(O000OO0__), typeof(UITypeEditor))]
		[MergableProperty(false)]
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

		// Token: 0x17000F73 RID: 3955
		// (get) Token: 0x060046FA RID: 18170 RVA: 0x001F37D1 File Offset: 0x001F19D1
		// (set) Token: 0x060046FB RID: 18171 RVA: 0x001F37D9 File Offset: 0x001F19D9
		[DisplayName("只读")]
		[Description("是否禁止用户修改。")]
		[Category("基本")]
		[o_oo_oOo__(2.3)]
		[MergableProperty(true)]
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

		// Token: 0x17000F74 RID: 3956
		// (get) Token: 0x060046FC RID: 18172 RVA: 0x001F37E2 File Offset: 0x001F19E2
		// (set) Token: 0x060046FD RID: 18173 RVA: 0x001F37EA File Offset: 0x001F19EA
		[DefaultValue(true)]
		[o_oo_oOo__(10.0)]
		[Category("输出")]
		[DisplayName("允许打印")]
		[MergableProperty(true)]
		[Description("打印窗口时是否打印此控件。")]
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

		// Token: 0x17000F75 RID: 3957
		// (get) Token: 0x060046FE RID: 18174 RVA: 0x001F37F3 File Offset: 0x001F19F3
		// (set) Token: 0x060046FF RID: 18175 RVA: 0x001F37FB File Offset: 0x001F19FB
		[Description("打印时是否从此控件开始另起一页。")]
		[DefaultValue(false)]
		[MergableProperty(true)]
		[Category("输出")]
		[o_oo_oOo__(10.1)]
		[DisplayName("另起一页")]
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

		// Token: 0x17000F76 RID: 3958
		// (get) Token: 0x06004700 RID: 18176 RVA: 0x001F3804 File Offset: 0x001F1A04
		// (set) Token: 0x06004701 RID: 18177 RVA: 0x001F3814 File Offset: 0x001F1A14
		[MergableProperty(true)]
		[DisplayName("自动缩放")]
		[o_oo_oOo__(0.1)]
		[Category("杂项")]
		[DefaultValue(true)]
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

		// Token: 0x17000F77 RID: 3959
		// (get) Token: 0x06004702 RID: 18178 RVA: 0x001F3832 File Offset: 0x001F1A32
		// (set) Token: 0x06004703 RID: 18179 RVA: 0x001F3844 File Offset: 0x001F1A44
		[DisplayName("背景颜色")]
		[MergableProperty(true)]
		[o_oo_oOo__(0.2)]
		[Category("杂项")]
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

		// Token: 0x17000F78 RID: 3960
		// (get) Token: 0x06004704 RID: 18180 RVA: 0x001F3868 File Offset: 0x001F1A68
		// (set) Token: 0x06004705 RID: 18181 RVA: 0x001F3870 File Offset: 0x001F1A70
		[o_oo_oOo__(2.0)]
		[Category("杂项")]
		[DefaultValue(true)]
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

		// Token: 0x17000F79 RID: 3961
		// (get) Token: 0x06004706 RID: 18182 RVA: 0x001F3879 File Offset: 0x001F1A79
		// (set) Token: 0x06004707 RID: 18183 RVA: 0x001F3886 File Offset: 0x001F1A86
		[o_oo_oOo__(3.0)]
		[DisplayName("Tab键顺序")]
		[Description("确定用户按Tab键时，该控件获得焦点的顺序。")]
		[Category("杂项")]
		[MergableProperty(false)]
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

		// Token: 0x17000F7A RID: 3962
		// (get) Token: 0x06004708 RID: 18184 RVA: 0x001F3894 File Offset: 0x001F1A94
		// (set) Token: 0x06004709 RID: 18185 RVA: 0x001F38A9 File Offset: 0x001F1AA9
		[DisplayName("显示命令")]
		[o_oo_oOo__(2.1)]
		[DefaultValue(true)]
		[Category("杂项")]
		[MergableProperty(true)]
		[Description("是否显示操作命令")]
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

		// Token: 0x17000F7B RID: 3963
		// (get) Token: 0x0600470A RID: 18186 RVA: 0x001F38BF File Offset: 0x001F1ABF
		// (set) Token: 0x0600470B RID: 18187 RVA: 0x001F38C7 File Offset: 0x001F1AC7
		[o_oo_oOo__(2.5)]
		[Category("杂项")]
		[MergableProperty(true)]
		[Description("是否允许打开图片")]
		[DefaultValue(true)]
		[DisplayName("允许打开")]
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

		// Token: 0x17000F7C RID: 3964
		// (get) Token: 0x0600470C RID: 18188 RVA: 0x001F38D0 File Offset: 0x001F1AD0
		// (set) Token: 0x0600470D RID: 18189 RVA: 0x001F38D8 File Offset: 0x001F1AD8
		[Description("指定文件或者图片列附件的存放目录名称。")]
		[DisplayName("存放目录")]
		[o_oo_oOo__(8.21)]
		[Editor(typeof(OOO_oo_O_o), typeof(UITypeEditor))]
		[Category("设置")]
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

		// Token: 0x17000F7D RID: 3965
		// (get) Token: 0x0600470E RID: 18190 RVA: 0x001F38E1 File Offset: 0x001F1AE1
		// (set) Token: 0x0600470F RID: 18191 RVA: 0x001F38E9 File Offset: 0x001F1AE9
		[DisplayName("来源目录")]
		[Editor(typeof(OOO_oo_O_o), typeof(UITypeEditor))]
		[o_oo_oOo__(8.22)]
		[Description("指定增加文件时，默认从什么目录选择文件。")]
		[Category("设置")]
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

		// Token: 0x17000F7E RID: 3966
		// (get) Token: 0x06004710 RID: 18192 RVA: 0x001F38F2 File Offset: 0x001F1AF2
		// (set) Token: 0x06004711 RID: 18193 RVA: 0x001F38FA File Offset: 0x001F1AFA
		[Description("在文件列或者图片列中，增加项目的时候，是否自动将该项目对应的文件复制到本地。")]
		[o_oo_oOo__(8.3)]
		[Category("设置")]
		[DisplayName("自动复制附件")]
		[DefaultValue(1)]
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

		// Token: 0x17000F7F RID: 3967
		// (get) Token: 0x06004712 RID: 18194 RVA: 0x001F3903 File Offset: 0x001F1B03
		// (set) Token: 0x06004713 RID: 18195 RVA: 0x001F390B File Offset: 0x001F1B0B
		[Category("设置")]
		[o_oo_oOo__(8.3)]
		[DisplayName("自动删除附件")]
		[Description("在文件列或者图片列中，删除某项目的时候，是否自动删除该项目对应的文件，该属性仅对复制到本地的文件有效")]
		[DefaultValue(2)]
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

		// Token: 0x17000F80 RID: 3968
		// (get) Token: 0x06004714 RID: 18196 RVA: 0x001F3914 File Offset: 0x001F1B14
		// (set) Token: 0x06004715 RID: 18197 RVA: 0x001F391C File Offset: 0x001F1B1C
		[DisplayName("文件类型筛选")]
		[o_oo_oOo__(8.4)]
		[Description("例如文本文件：Text files (*.txt)|*.txt|All files (*.*)|*.*\r\n筛选图片文件：Image Files(*.BMP;*.JPG;*.GIF)|*.BMP;*.JPG;*.GIF|All files (*.*)|*.*")]
		[Category("设置")]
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

		// Token: 0x17000F81 RID: 3969
		// (get) Token: 0x06004716 RID: 18198 RVA: 0x001F3925 File Offset: 0x001F1B25
		// (set) Token: 0x06004717 RID: 18199 RVA: 0x001F392D File Offset: 0x001F1B2D
		[DisplayName("远程文件")]
		[o_oo_oOo__(8.11)]
		[Category("设置")]
		[DefaultValue(false)]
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

		// Token: 0x17000F82 RID: 3970
		// (get) Token: 0x06004718 RID: 18200 RVA: 0x001F3936 File Offset: 0x001F1B36
		// (set) Token: 0x06004719 RID: 18201 RVA: 0x001F393E File Offset: 0x001F1B3E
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

		// Token: 0x17000F83 RID: 3971
		// (get) Token: 0x0600471A RID: 18202 RVA: 0x001F3947 File Offset: 0x001F1B47
		// (set) Token: 0x0600471B RID: 18203 RVA: 0x001F394F File Offset: 0x001F1B4F
		[o_oo_oOo__(8.13)]
		[Category("设置")]
		[DisplayName("用户名")]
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

		// Token: 0x17000F84 RID: 3972
		// (get) Token: 0x0600471C RID: 18204 RVA: 0x001F3958 File Offset: 0x001F1B58
		// (set) Token: 0x0600471D RID: 18205 RVA: 0x001F3960 File Offset: 0x001F1B60
		[o_oo_oOo__(8.14)]
		[DisplayName("用户密码")]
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

		// Token: 0x17000F85 RID: 3973
		// (get) Token: 0x0600471E RID: 18206 RVA: 0x001F3969 File Offset: 0x001F1B69
		// (set) Token: 0x0600471F RID: 18207 RVA: 0x001F3971 File Offset: 0x001F1B71
		[o_oo_oOo__(8.141)]
		[DisplayName("UTF8编码")]
		[DefaultValue(false)]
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

		// Token: 0x17000F86 RID: 3974
		// (get) Token: 0x06004720 RID: 18208 RVA: 0x001F397A File Offset: 0x001F1B7A
		// (set) Token: 0x06004721 RID: 18209 RVA: 0x001F3982 File Offset: 0x001F1B82
		[o_oo_oOo__(8.142)]
		[Category("设置")]
		[DefaultValue(21)]
		[DisplayName("端口号")]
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

		// Token: 0x17000F87 RID: 3975
		// (get) Token: 0x06004722 RID: 18210 RVA: 0x001F398B File Offset: 0x001F1B8B
		// (set) Token: 0x06004723 RID: 18211 RVA: 0x001F3993 File Offset: 0x001F1B93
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

		// Token: 0x17000F88 RID: 3976
		// (get) Token: 0x06004724 RID: 18212 RVA: 0x001F399C File Offset: 0x001F1B9C
		// (set) Token: 0x06004725 RID: 18213 RVA: 0x001F39A4 File Offset: 0x001F1BA4
		[Description("是否自动下载远程图片。")]
		[DisplayName("自动下载图片")]
		[o_oo_oOo__(8.5)]
		[Category("设置")]
		[DefaultValue(true)]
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

		// Token: 0x17000F89 RID: 3977
		// (get) Token: 0x06004726 RID: 18214 RVA: 0x001F39AD File Offset: 0x001F1BAD
		// (set) Token: 0x06004727 RID: 18215 RVA: 0x001F39B5 File Offset: 0x001F1BB5
		[Description("是否自动更新远程文件")]
		[DisplayName("自动更新文件")]
		[Category("设置")]
		[DefaultValue(true)]
		[o_oo_oOo__(8.6)]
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

		// Token: 0x17000F8A RID: 3978
		// (get) Token: 0x06004728 RID: 18216 RVA: 0x001F39BE File Offset: 0x001F1BBE
		// (set) Token: 0x06004729 RID: 18217 RVA: 0x001F39CB File Offset: 0x001F1BCB
		[Category("位置")]
		[MergableProperty(true)]
		[o_oo_oOo__(1.0)]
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

		// Token: 0x17000F8B RID: 3979
		// (get) Token: 0x0600472A RID: 18218 RVA: 0x001F39D9 File Offset: 0x001F1BD9
		// (set) Token: 0x0600472B RID: 18219 RVA: 0x001F39E6 File Offset: 0x001F1BE6
		[Category("位置")]
		[MergableProperty(true)]
		[DisplayName("上")]
		[o_oo_oOo__(2.0)]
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

		// Token: 0x17000F8C RID: 3980
		// (get) Token: 0x0600472C RID: 18220 RVA: 0x001F39F4 File Offset: 0x001F1BF4
		// (set) Token: 0x0600472D RID: 18221 RVA: 0x001F3A01 File Offset: 0x001F1C01
		[Category("位置")]
		[DisplayName("宽")]
		[o_oo_oOo__(3.0)]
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

		// Token: 0x17000F8D RID: 3981
		// (get) Token: 0x0600472E RID: 18222 RVA: 0x001F3A1C File Offset: 0x001F1C1C
		// (set) Token: 0x0600472F RID: 18223 RVA: 0x001F3A29 File Offset: 0x001F1C29
		[MergableProperty(true)]
		[DisplayName("高")]
		[o_oo_oOo__(4.0)]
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

		// Token: 0x17000F8E RID: 3982
		// (get) Token: 0x06004730 RID: 18224 RVA: 0x001F3A44 File Offset: 0x001F1C44
		// (set) Token: 0x06004731 RID: 18225 RVA: 0x001F3A51 File Offset: 0x001F1C51
		[Description("在调整容器大小时，使控件的指定边缘和容器边缘的距离保持不变。")]
		[MergableProperty(true)]
		[o_oo_oOo__(5.0)]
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

		// Token: 0x17000F8F RID: 3983
		// (get) Token: 0x06004732 RID: 18226 RVA: 0x001F3A5F File Offset: 0x001F1C5F
		// (set) Token: 0x06004733 RID: 18227 RVA: 0x001F3A6C File Offset: 0x001F1C6C
		[Description("停靠到容器的指定边框。")]
		[MergableProperty(true)]
		[DefaultValue(0)]
		[o_oo_oOo__(5.1)]
		[DisplayName("停靠")]
		[Category("位置")]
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

		// Token: 0x04001CA8 RID: 7336
		private PictureViewer <<EMPTY_NAME>>;

		// Token: 0x04001CA9 RID: 7337
		private BooleanEnum <<EMPTY_NAME>>;

		// Token: 0x04001CAA RID: 7338
		private string <<EMPTY_NAME>>;

		// Token: 0x04001CAB RID: 7339
		private bool <<EMPTY_NAME>>;

		// Token: 0x04001CAC RID: 7340
		private bool <<EMPTY_NAME>>;

		// Token: 0x04001CAD RID: 7341
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04001CAE RID: 7342
		private bool <<EMPTY_NAME>>;

		// Token: 0x04001CAF RID: 7343
		private bool <<EMPTY_NAME>>;

		// Token: 0x04001CB0 RID: 7344
		private bool <<EMPTY_NAME>>;

		// Token: 0x04001CB1 RID: 7345
		private string <<EMPTY_NAME>>;

		// Token: 0x04001CB2 RID: 7346
		private string <<EMPTY_NAME>>;

		// Token: 0x04001CB3 RID: 7347
		private string <<EMPTY_NAME>>;

		// Token: 0x04001CB4 RID: 7348
		private string <<EMPTY_NAME>>;

		// Token: 0x04001CB5 RID: 7349
		private bool <<EMPTY_NAME>>;

		// Token: 0x04001CB6 RID: 7350
		private bool <<EMPTY_NAME>>;

		// Token: 0x04001CB7 RID: 7351
		private bool <<EMPTY_NAME>>;

		// Token: 0x04001CB8 RID: 7352
		private string <<EMPTY_NAME>>;

		// Token: 0x04001CB9 RID: 7353
		private string <<EMPTY_NAME>>;

		// Token: 0x04001CBA RID: 7354
		private BooleanEnum <<EMPTY_NAME>>;

		// Token: 0x04001CBB RID: 7355
		private BooleanEnum <<EMPTY_NAME>>;

		// Token: 0x04001CBC RID: 7356
		private string <<EMPTY_NAME>>;

		// Token: 0x04001CBD RID: 7357
		private int <<EMPTY_NAME>>;
	}
}
