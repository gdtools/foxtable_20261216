using System;
using System.ComponentModel;
using System.Drawing.Design;
using System.Windows.Forms;

namespace Foxtable
{
	// Token: 0x0200040E RID: 1038
	internal class PictureBoxProperty : ControlPropertyBase
	{
		// Token: 0x06004429 RID: 17449 RVA: 0x001C38D2 File Offset: 0x001C1AD2
		public PictureBoxProperty(ControlHolder A_0) : base(A_0)
		{
			this.o0.O0o0O_0. = true;
			this.OO_O.0oO. = 21;
			this.OO_O.0oO. = (CustomPictureBox)A_0.ChildControl;
		}

		// Token: 0x17000F5E RID: 3934
		// (get) Token: 0x0600442A RID: 17450 RVA: 0x001C38FB File Offset: 0x001C1AFB
		// (set) Token: 0x0600442B RID: 17451 RVA: 0x001C3903 File Offset: 0x001C1B03
		[Editor(typeof(O0OOOOoo_O), typeof(UITypeEditor))]
		[o_oo_oOo__(3.0)]
		[Category("基本")]
		[DisplayName("图片")]
		[MergableProperty(true)]
		public string ImageFile
		{
			get
			{
				return this.O.O0_oO0O_OO.;
			}
			set
			{
				this.O.O0_oO0O_OO. = value;
				this.OO_O.0oO..Image = OO_00oOO.GetImage(value);
			}
		}

		// Token: 0x17000F5F RID: 3935
		// (get) Token: 0x0600442C RID: 17452 RVA: 0x001C391D File Offset: 0x001C1B1D
		// (set) Token: 0x0600442D RID: 17453 RVA: 0x001C3925 File Offset: 0x001C1B25
		[Category("基本")]
		[MergableProperty(true)]
		[o_oo_oOo__(5.0)]
		[DisplayName("绑定到")]
		[DefaultValue("")]
		[Editor(typeof(O000OO0__), typeof(UITypeEditor))]
		public string BindingField
		{
			get
			{
				return this.OO.0_O.;
			}
			set
			{
				this.OO.0_O. = value;
			}
		}

		// Token: 0x17000F60 RID: 3936
		// (get) Token: 0x0600442E RID: 17454 RVA: 0x001C392E File Offset: 0x001C1B2E
		// (set) Token: 0x0600442F RID: 17455 RVA: 0x001C393B File Offset: 0x001C1B3B
		[DisplayName("缩放")]
		[DefaultValue(0)]
		[MergableProperty(true)]
		[o_oo_oOo__(4.0)]
		[Category("基本")]
		public ImageSizeMode SizeMode
		{
			get
			{
				return this.OO_O.0oO..SizeMode;
			}
			set
			{
				this.OO_O.0oO..SizeMode = value;
			}
		}

		// Token: 0x17000F61 RID: 3937
		// (get) Token: 0x06004430 RID: 17456 RVA: 0x001C3949 File Offset: 0x001C1B49
		// (set) Token: 0x06004431 RID: 17457 RVA: 0x001C3956 File Offset: 0x001C1B56
		[DisplayName("边框")]
		[MergableProperty(true)]
		[DefaultValue(0)]
		[o_oo_oOo__(3.0)]
		[Category("外观")]
		public BorderStyle BorderStyle
		{
			get
			{
				return this.OO_O.0oO..BorderStyle;
			}
			set
			{
				this.OO_O.0oO..BorderStyle = value;
			}
		}

		// Token: 0x17000F62 RID: 3938
		// (get) Token: 0x06004432 RID: 17458 RVA: 0x001C3964 File Offset: 0x001C1B64
		// (set) Token: 0x06004433 RID: 17459 RVA: 0x001C3971 File Offset: 0x001C1B71
		[DisplayName("滚动条")]
		[o_oo_oOo__(4.0)]
		[MergableProperty(true)]
		[DefaultValue(true)]
		[Category("外观")]
		[Description("对于超出范围的图片，是否显示滚动条来查看。")]
		public bool AutoScroll
		{
			get
			{
				return this.OO_O.0oO..AutoScroll;
			}
			set
			{
				this.OO_O.0oO..AutoScroll = value;
			}
		}

		// Token: 0x17000F63 RID: 3939
		// (get) Token: 0x06004434 RID: 17460 RVA: 0x001C397F File Offset: 0x001C1B7F
		// (set) Token: 0x06004435 RID: 17461 RVA: 0x001C3987 File Offset: 0x001C1B87
		[Editor(typeof(OOO_oo_O_o), typeof(UITypeEditor))]
		[DisplayName("存放目录")]
		[Category("设置")]
		[Description("指定文件或者图片列附件的存放目录名称。")]
		[o_oo_oOo__(8.21)]
		public string FolderName
		{
			get
			{
				return this.o.00oO_.;
			}
			set
			{
				this.o.00oO_. = value;
			}
		}

		// Token: 0x17000F64 RID: 3940
		// (get) Token: 0x06004436 RID: 17462 RVA: 0x001C3990 File Offset: 0x001C1B90
		// (set) Token: 0x06004437 RID: 17463 RVA: 0x001C3998 File Offset: 0x001C1B98
		[DefaultValue(false)]
		[DisplayName("远程文件")]
		[Category("设置")]
		[o_oo_oOo__(8.11)]
		public bool Remote
		{
			get
			{
				return this.OO_O.0oO.;
			}
			set
			{
				this.OO_O.0oO. = value;
			}
		}

		// Token: 0x17000F65 RID: 3941
		// (get) Token: 0x06004438 RID: 17464 RVA: 0x001C39A1 File Offset: 0x001C1BA1
		// (set) Token: 0x06004439 RID: 17465 RVA: 0x001C39A9 File Offset: 0x001C1BA9
		[DisplayName("服务器地址")]
		[o_oo_oOo__(8.12)]
		[Category("设置")]
		public string Host
		{
			get
			{
				return this.o0.O0o0O_0.;
			}
			set
			{
				this.o0.O0o0O_0. = value;
			}
		}

		// Token: 0x17000F66 RID: 3942
		// (get) Token: 0x0600443A RID: 17466 RVA: 0x001C39B2 File Offset: 0x001C1BB2
		// (set) Token: 0x0600443B RID: 17467 RVA: 0x001C39BA File Offset: 0x001C1BBA
		[Category("设置")]
		[DisplayName("用户名")]
		[o_oo_oOo__(8.13)]
		public string Account
		{
			get
			{
				return this.oO___._o_.;
			}
			set
			{
				this.oO___._o_. = value;
			}
		}

		// Token: 0x17000F67 RID: 3943
		// (get) Token: 0x0600443C RID: 17468 RVA: 0x001C39C3 File Offset: 0x001C1BC3
		// (set) Token: 0x0600443D RID: 17469 RVA: 0x001C39CB File Offset: 0x001C1BCB
		[o_oo_oOo__(8.14)]
		[Category("设置")]
		[DisplayName("用户密码")]
		public string Password
		{
			get
			{
				return this.O.0_o_OoO0Oo_.;
			}
			set
			{
				this.O.0_o_OoO0Oo_. = value;
			}
		}

		// Token: 0x17000F68 RID: 3944
		// (get) Token: 0x0600443E RID: 17470 RVA: 0x001C39D4 File Offset: 0x001C1BD4
		// (set) Token: 0x0600443F RID: 17471 RVA: 0x001C39DC File Offset: 0x001C1BDC
		[DefaultValue(false)]
		[DisplayName("UTF8编码")]
		[o_oo_oOo__(8.141)]
		[Category("设置")]
		public bool UTF8
		{
			get
			{
				return this.O_oo_00_._0O0.;
			}
			set
			{
				this.O_oo_00_._0O0. = value;
			}
		}

		// Token: 0x17000F69 RID: 3945
		// (get) Token: 0x06004440 RID: 17472 RVA: 0x001C39E5 File Offset: 0x001C1BE5
		// (set) Token: 0x06004441 RID: 17473 RVA: 0x001C39ED File Offset: 0x001C1BED
		[o_oo_oOo__(8.142)]
		[Category("设置")]
		[DisplayName("端口号")]
		[DefaultValue(21)]
		public int Port
		{
			get
			{
				return this.OO_O.0oO.;
			}
			set
			{
				this.OO_O.0oO. = value;
			}
		}

		// Token: 0x17000F6A RID: 3946
		// (get) Token: 0x06004442 RID: 17474 RVA: 0x001C39F6 File Offset: 0x001C1BF6
		// (set) Token: 0x06004443 RID: 17475 RVA: 0x001C39FE File Offset: 0x001C1BFE
		[DisplayName("自动更新文件")]
		[o_oo_oOo__(8.6)]
		[Category("设置")]
		[Description("是否自动更新远程文件")]
		[DefaultValue(true)]
		public bool AutoUpdate
		{
			get
			{
				return this.o0.O0o0O_0.;
			}
			set
			{
				this.o0.O0o0O_0. = value;
			}
		}

		// Token: 0x17000F6B RID: 3947
		// (get) Token: 0x06004444 RID: 17476 RVA: 0x001C3A07 File Offset: 0x001C1C07
		// (set) Token: 0x06004445 RID: 17477 RVA: 0x001C3A0F File Offset: 0x001C1C0F
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[o_00__("2514")]
		[o_oo_oOo__(0.0)]
		[Description("显示图片文件之前执行")]
		[Category("事件")]
		[O0_O0O(true)]
		public EventString BeforeGetImage
		{
			get
			{
				return this.O.O0_oO0O_OO.;
			}
			set
			{
				this.O.O0_oO0O_OO. = value;
			}
		}

		// Token: 0x17000F6C RID: 3948
		// (get) Token: 0x06004446 RID: 17478 RVA: 0x001C3A18 File Offset: 0x001C1C18
		// (set) Token: 0x06004447 RID: 17479 RVA: 0x001C3A1F File Offset: 0x001C1C1F
		[Browsable(false)]
		public new string ToolTip
		{
			get
			{
				return "";
			}
			set
			{
			}
		}

		// Token: 0x04001BC7 RID: 7111
		private CustomPictureBox <<EMPTY_NAME>>;

		// Token: 0x04001BC8 RID: 7112
		private string <<EMPTY_NAME>>;

		// Token: 0x04001BC9 RID: 7113
		private string <<EMPTY_NAME>>;

		// Token: 0x04001BCA RID: 7114
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04001BCB RID: 7115
		private bool <<EMPTY_NAME>>;

		// Token: 0x04001BCC RID: 7116
		private string <<EMPTY_NAME>>;

		// Token: 0x04001BCD RID: 7117
		private string <<EMPTY_NAME>>;

		// Token: 0x04001BCE RID: 7118
		private string <<EMPTY_NAME>>;

		// Token: 0x04001BCF RID: 7119
		private bool <<EMPTY_NAME>>;

		// Token: 0x04001BD0 RID: 7120
		private bool <<EMPTY_NAME>>;

		// Token: 0x04001BD1 RID: 7121
		private string <<EMPTY_NAME>>;

		// Token: 0x04001BD2 RID: 7122
		private int <<EMPTY_NAME>>;
	}
}
