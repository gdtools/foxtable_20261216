using System;
using System.ComponentModel;
using System.Drawing.Design;
using System.Windows.Forms;

namespace Foxtable
{
	// Token: 0x0200041E RID: 1054
	internal class PictureBoxProperty : ControlPropertyBase
	{
		// Token: 0x060046D8 RID: 18136 RVA: 0x001F35BE File Offset: 0x001F17BE
		public PictureBoxProperty(ControlHolder A_0) : base(A_0)
		{
			this.o0.O0o0O_0. = true;
			this.OO_O.0oO. = 21;
			this.OO_O.0oO. = (CustomPictureBox)A_0.ChildControl;
		}

		// Token: 0x17000F63 RID: 3939
		// (get) Token: 0x060046D9 RID: 18137 RVA: 0x001F35E7 File Offset: 0x001F17E7
		// (set) Token: 0x060046DA RID: 18138 RVA: 0x001F35EF File Offset: 0x001F17EF
		[o_oo_oOo__(3.0)]
		[Editor(typeof(O0OOOOoo_O), typeof(UITypeEditor))]
		[MergableProperty(true)]
		[Category("基本")]
		[DisplayName("图片")]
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

		// Token: 0x17000F64 RID: 3940
		// (get) Token: 0x060046DB RID: 18139 RVA: 0x001F3609 File Offset: 0x001F1809
		// (set) Token: 0x060046DC RID: 18140 RVA: 0x001F3611 File Offset: 0x001F1811
		[MergableProperty(true)]
		[DefaultValue("")]
		[Editor(typeof(O000OO0__), typeof(UITypeEditor))]
		[DisplayName("绑定到")]
		[Category("基本")]
		[o_oo_oOo__(5.0)]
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

		// Token: 0x17000F65 RID: 3941
		// (get) Token: 0x060046DD RID: 18141 RVA: 0x001F361A File Offset: 0x001F181A
		// (set) Token: 0x060046DE RID: 18142 RVA: 0x001F3627 File Offset: 0x001F1827
		[DefaultValue(0)]
		[Category("基本")]
		[MergableProperty(true)]
		[DisplayName("缩放")]
		[o_oo_oOo__(4.0)]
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

		// Token: 0x17000F66 RID: 3942
		// (get) Token: 0x060046DF RID: 18143 RVA: 0x001F3635 File Offset: 0x001F1835
		// (set) Token: 0x060046E0 RID: 18144 RVA: 0x001F3642 File Offset: 0x001F1842
		[MergableProperty(true)]
		[o_oo_oOo__(3.0)]
		[DisplayName("边框")]
		[Category("外观")]
		[DefaultValue(0)]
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

		// Token: 0x17000F67 RID: 3943
		// (get) Token: 0x060046E1 RID: 18145 RVA: 0x001F3650 File Offset: 0x001F1850
		// (set) Token: 0x060046E2 RID: 18146 RVA: 0x001F365D File Offset: 0x001F185D
		[DisplayName("滚动条")]
		[Category("外观")]
		[Description("对于超出范围的图片，是否显示滚动条来查看。")]
		[MergableProperty(true)]
		[o_oo_oOo__(4.0)]
		[DefaultValue(true)]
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

		// Token: 0x17000F68 RID: 3944
		// (get) Token: 0x060046E3 RID: 18147 RVA: 0x001F366B File Offset: 0x001F186B
		// (set) Token: 0x060046E4 RID: 18148 RVA: 0x001F3673 File Offset: 0x001F1873
		[Editor(typeof(OOO_oo_O_o), typeof(UITypeEditor))]
		[Description("指定文件或者图片列附件的存放目录名称。")]
		[o_oo_oOo__(8.21)]
		[Category("设置")]
		[DisplayName("存放目录")]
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

		// Token: 0x17000F69 RID: 3945
		// (get) Token: 0x060046E5 RID: 18149 RVA: 0x001F367C File Offset: 0x001F187C
		// (set) Token: 0x060046E6 RID: 18150 RVA: 0x001F3684 File Offset: 0x001F1884
		[Category("设置")]
		[DisplayName("远程文件")]
		[o_oo_oOo__(8.11)]
		[DefaultValue(false)]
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

		// Token: 0x17000F6A RID: 3946
		// (get) Token: 0x060046E7 RID: 18151 RVA: 0x001F368D File Offset: 0x001F188D
		// (set) Token: 0x060046E8 RID: 18152 RVA: 0x001F3695 File Offset: 0x001F1895
		[Category("设置")]
		[DisplayName("服务器地址")]
		[o_oo_oOo__(8.12)]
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

		// Token: 0x17000F6B RID: 3947
		// (get) Token: 0x060046E9 RID: 18153 RVA: 0x001F369E File Offset: 0x001F189E
		// (set) Token: 0x060046EA RID: 18154 RVA: 0x001F36A6 File Offset: 0x001F18A6
		[DisplayName("用户名")]
		[o_oo_oOo__(8.13)]
		[Category("设置")]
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

		// Token: 0x17000F6C RID: 3948
		// (get) Token: 0x060046EB RID: 18155 RVA: 0x001F36AF File Offset: 0x001F18AF
		// (set) Token: 0x060046EC RID: 18156 RVA: 0x001F36B7 File Offset: 0x001F18B7
		[DisplayName("用户密码")]
		[Category("设置")]
		[o_oo_oOo__(8.14)]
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

		// Token: 0x17000F6D RID: 3949
		// (get) Token: 0x060046ED RID: 18157 RVA: 0x001F36C0 File Offset: 0x001F18C0
		// (set) Token: 0x060046EE RID: 18158 RVA: 0x001F36C8 File Offset: 0x001F18C8
		[o_oo_oOo__(8.141)]
		[Category("设置")]
		[DisplayName("UTF8编码")]
		[DefaultValue(false)]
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

		// Token: 0x17000F6E RID: 3950
		// (get) Token: 0x060046EF RID: 18159 RVA: 0x001F36D1 File Offset: 0x001F18D1
		// (set) Token: 0x060046F0 RID: 18160 RVA: 0x001F36D9 File Offset: 0x001F18D9
		[o_oo_oOo__(8.142)]
		[DisplayName("端口号")]
		[DefaultValue(21)]
		[Category("设置")]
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

		// Token: 0x17000F6F RID: 3951
		// (get) Token: 0x060046F1 RID: 18161 RVA: 0x001F36E2 File Offset: 0x001F18E2
		// (set) Token: 0x060046F2 RID: 18162 RVA: 0x001F36EA File Offset: 0x001F18EA
		[Description("是否自动更新远程文件")]
		[o_oo_oOo__(8.6)]
		[Category("设置")]
		[DisplayName("自动更新文件")]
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

		// Token: 0x17000F70 RID: 3952
		// (get) Token: 0x060046F3 RID: 18163 RVA: 0x001F36F3 File Offset: 0x001F18F3
		// (set) Token: 0x060046F4 RID: 18164 RVA: 0x001F36FB File Offset: 0x001F18FB
		[Description("显示图片文件之前执行")]
		[o_oo_oOo__(0.0)]
		[Category("事件")]
		[o_00__("2514")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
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

		// Token: 0x17000F71 RID: 3953
		// (get) Token: 0x060046F5 RID: 18165 RVA: 0x001F3704 File Offset: 0x001F1904
		// (set) Token: 0x060046F6 RID: 18166 RVA: 0x001F370B File Offset: 0x001F190B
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

		// Token: 0x04001C9C RID: 7324
		private CustomPictureBox <<EMPTY_NAME>>;

		// Token: 0x04001C9D RID: 7325
		private string <<EMPTY_NAME>>;

		// Token: 0x04001C9E RID: 7326
		private string <<EMPTY_NAME>>;

		// Token: 0x04001C9F RID: 7327
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04001CA0 RID: 7328
		private bool <<EMPTY_NAME>>;

		// Token: 0x04001CA1 RID: 7329
		private string <<EMPTY_NAME>>;

		// Token: 0x04001CA2 RID: 7330
		private string <<EMPTY_NAME>>;

		// Token: 0x04001CA3 RID: 7331
		private string <<EMPTY_NAME>>;

		// Token: 0x04001CA4 RID: 7332
		private bool <<EMPTY_NAME>>;

		// Token: 0x04001CA5 RID: 7333
		private bool <<EMPTY_NAME>>;

		// Token: 0x04001CA6 RID: 7334
		private string <<EMPTY_NAME>>;

		// Token: 0x04001CA7 RID: 7335
		private int <<EMPTY_NAME>>;
	}
}
