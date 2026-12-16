using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace Foxtable
{
	// Token: 0x0200018B RID: 395
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class FormMenuProperty
	{
		// Token: 0x060012F3 RID: 4851 RVA: 0x00083B48 File Offset: 0x00081D48
		public FormMenuProperty()
		{
			this.O_o00.0. = StripTypeEnum2.快捷菜单;
			this.o_0oOoo_.0OO_. = new Size(16, 16);
			this.o_0oOoo_.0OO_. = DockStyle.Top;
			this.o_0oOoo_.0OO_. = true;
			this.OoOO__0_.o_. = true;
			this.o_o0__oOO0.O. = "(default)";
		}

		// Token: 0x170003C8 RID: 968
		// (get) Token: 0x060012F4 RID: 4852 RVA: 0x00083B86 File Offset: 0x00081D86
		[o_oo_oOo__(0.0)]
		[DisplayName("类型")]
		[Category("属性")]
		public StripTypeEnum2 Type2
		{
			get
			{
				return this.O_o00.0.;
			}
		}

		// Token: 0x170003C9 RID: 969
		// (get) Token: 0x060012F5 RID: 4853 RVA: 0x00083B8E File Offset: 0x00081D8E
		// (set) Token: 0x060012F6 RID: 4854 RVA: 0x00083B96 File Offset: 0x00081D96
		[Browsable(false)]
		public StripTypeEnum2 Type
		{
			get
			{
				return this.O_o00.0.;
			}
			set
			{
				this.O_o00.0. = value;
			}
		}

		// Token: 0x170003CA RID: 970
		// (get) Token: 0x060012F7 RID: 4855 RVA: 0x00083B9F File Offset: 0x00081D9F
		// (set) Token: 0x060012F8 RID: 4856 RVA: 0x00083BA7 File Offset: 0x00081DA7
		[Category("属性")]
		[o_oo_oOo__(0.0)]
		[DisplayName("名称")]
		public string Name
		{
			get
			{
				return this.o_0oOoo_.0OO_.;
			}
			set
			{
				this.o_0oOoo_.0OO_. = value;
			}
		}

		// Token: 0x170003CB RID: 971
		// (get) Token: 0x060012F9 RID: 4857 RVA: 0x00083BB0 File Offset: 0x00081DB0
		// (set) Token: 0x060012FA RID: 4858 RVA: 0x00083BB8 File Offset: 0x00081DB8
		[o_oo_oOo__(1.0)]
		[DefaultValue("(default)")]
		[Category("属性")]
		[TypeConverter(typeof(OOO0))]
		[DisplayName("样式")]
		public string Theme
		{
			get
			{
				return this.o_o0__oOO0.O.;
			}
			set
			{
				this.o_o0__oOO0.O. = value;
			}
		}

		// Token: 0x170003CC RID: 972
		// (get) Token: 0x060012FB RID: 4859 RVA: 0x00083BC1 File Offset: 0x00081DC1
		// (set) Token: 0x060012FC RID: 4860 RVA: 0x00083BC9 File Offset: 0x00081DC9
		[o_oo_oOo__(1.1)]
		[DefaultValue(true)]
		[DisplayName("可见")]
		[Category("属性")]
		public bool Visible
		{
			get
			{
				return this.OoOO__0_.o_.;
			}
			set
			{
				this.OoOO__0_.o_. = value;
			}
		}

		// Token: 0x170003CD RID: 973
		// (get) Token: 0x060012FD RID: 4861 RVA: 0x00083BD2 File Offset: 0x00081DD2
		// (set) Token: 0x060012FE RID: 4862 RVA: 0x00083BDA File Offset: 0x00081DDA
		[o_oo_oOo__(1.2)]
		[DefaultValue(true)]
		[Category("属性")]
		[DisplayName("可用")]
		public bool Enabeld
		{
			get
			{
				return this.o_0oOoo_.0OO_.;
			}
			set
			{
				this.o_0oOoo_.0OO_. = value;
			}
		}

		// Token: 0x170003CE RID: 974
		// (get) Token: 0x060012FF RID: 4863 RVA: 0x00083BE3 File Offset: 0x00081DE3
		// (set) Token: 0x06001300 RID: 4864 RVA: 0x00083BEB File Offset: 0x00081DEB
		[o_oo_oOo__(2.0)]
		[DisplayName("图标尺寸")]
		[Category("属性")]
		public Size ImageSize
		{
			get
			{
				return this.o_0oOoo_.0OO_.;
			}
			set
			{
				this.o_0oOoo_.0OO_. = value;
			}
		}

		// Token: 0x170003CF RID: 975
		// (get) Token: 0x06001301 RID: 4865 RVA: 0x00083BF4 File Offset: 0x00081DF4
		// (set) Token: 0x06001302 RID: 4866 RVA: 0x00083BFC File Offset: 0x00081DFC
		[DisplayName("停靠位置")]
		[Category("属性")]
		[o_oo_oOo__(2.0)]
		public DockStyle Dock
		{
			get
			{
				return this.o_0oOoo_.0OO_.;
			}
			set
			{
				if (value != DockStyle.None && value != DockStyle.Fill)
				{
					this.o_0oOoo_.0OO_. = value;
				}
			}
		}

		// Token: 0x04000751 RID: 1873
		private string <<EMPTY_NAME>>;

		// Token: 0x04000752 RID: 1874
		private StripTypeEnum2 <<EMPTY_NAME>>;

		// Token: 0x04000753 RID: 1875
		private Size <<EMPTY_NAME>>;

		// Token: 0x04000754 RID: 1876
		private DockStyle <<EMPTY_NAME>>;

		// Token: 0x04000755 RID: 1877
		private bool <<EMPTY_NAME>>;

		// Token: 0x04000756 RID: 1878
		private bool <<EMPTY_NAME>>;

		// Token: 0x04000757 RID: 1879
		private string <<EMPTY_NAME>>;
	}
}
