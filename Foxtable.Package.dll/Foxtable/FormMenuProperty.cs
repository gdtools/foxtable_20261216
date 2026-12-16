using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace Foxtable
{
	// Token: 0x0200017E RID: 382
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class FormMenuProperty
	{
		// Token: 0x060011ED RID: 4589 RVA: 0x0006E714 File Offset: 0x0006C914
		public FormMenuProperty()
		{
			this.O_o00.0. = StripTypeEnum2.快捷菜单;
			this.o_0oOoo_.0OO_. = new Size(16, 16);
			this.o_0oOoo_.0OO_. = DockStyle.Top;
			this.o_0oOoo_.0OO_. = true;
			this.OoOO__0_.o_. = true;
			this.o_o0__oOO0.O. = "(default)";
		}

		// Token: 0x170003C7 RID: 967
		// (get) Token: 0x060011EE RID: 4590 RVA: 0x0006E752 File Offset: 0x0006C952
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

		// Token: 0x170003C8 RID: 968
		// (get) Token: 0x060011EF RID: 4591 RVA: 0x0006E75A File Offset: 0x0006C95A
		// (set) Token: 0x060011F0 RID: 4592 RVA: 0x0006E762 File Offset: 0x0006C962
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

		// Token: 0x170003C9 RID: 969
		// (get) Token: 0x060011F1 RID: 4593 RVA: 0x0006E76B File Offset: 0x0006C96B
		// (set) Token: 0x060011F2 RID: 4594 RVA: 0x0006E773 File Offset: 0x0006C973
		[o_oo_oOo__(0.0)]
		[Category("属性")]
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

		// Token: 0x170003CA RID: 970
		// (get) Token: 0x060011F3 RID: 4595 RVA: 0x0006E77C File Offset: 0x0006C97C
		// (set) Token: 0x060011F4 RID: 4596 RVA: 0x0006E784 File Offset: 0x0006C984
		[TypeConverter(typeof(OOO0))]
		[o_oo_oOo__(1.0)]
		[Category("属性")]
		[DisplayName("样式")]
		[DefaultValue("(default)")]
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

		// Token: 0x170003CB RID: 971
		// (get) Token: 0x060011F5 RID: 4597 RVA: 0x0006E78D File Offset: 0x0006C98D
		// (set) Token: 0x060011F6 RID: 4598 RVA: 0x0006E795 File Offset: 0x0006C995
		[DisplayName("可见")]
		[DefaultValue(true)]
		[o_oo_oOo__(1.1)]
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

		// Token: 0x170003CC RID: 972
		// (get) Token: 0x060011F7 RID: 4599 RVA: 0x0006E79E File Offset: 0x0006C99E
		// (set) Token: 0x060011F8 RID: 4600 RVA: 0x0006E7A6 File Offset: 0x0006C9A6
		[Category("属性")]
		[o_oo_oOo__(1.2)]
		[DefaultValue(true)]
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

		// Token: 0x170003CD RID: 973
		// (get) Token: 0x060011F9 RID: 4601 RVA: 0x0006E7AF File Offset: 0x0006C9AF
		// (set) Token: 0x060011FA RID: 4602 RVA: 0x0006E7B7 File Offset: 0x0006C9B7
		[o_oo_oOo__(2.0)]
		[Category("属性")]
		[DisplayName("图标尺寸")]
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

		// Token: 0x170003CE RID: 974
		// (get) Token: 0x060011FB RID: 4603 RVA: 0x0006E7C0 File Offset: 0x0006C9C0
		// (set) Token: 0x060011FC RID: 4604 RVA: 0x0006E7C8 File Offset: 0x0006C9C8
		[Category("属性")]
		[o_oo_oOo__(2.0)]
		[DisplayName("停靠位置")]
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

		// Token: 0x040006DD RID: 1757
		private string <<EMPTY_NAME>>;

		// Token: 0x040006DE RID: 1758
		private StripTypeEnum2 <<EMPTY_NAME>>;

		// Token: 0x040006DF RID: 1759
		private Size <<EMPTY_NAME>>;

		// Token: 0x040006E0 RID: 1760
		private DockStyle <<EMPTY_NAME>>;

		// Token: 0x040006E1 RID: 1761
		private bool <<EMPTY_NAME>>;

		// Token: 0x040006E2 RID: 1762
		private bool <<EMPTY_NAME>>;

		// Token: 0x040006E3 RID: 1763
		private string <<EMPTY_NAME>>;
	}
}
