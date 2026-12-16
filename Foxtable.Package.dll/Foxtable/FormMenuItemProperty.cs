using System;
using System.ComponentModel;
using System.Drawing.Design;
using System.Windows.Forms;

namespace Foxtable
{
	// Token: 0x0200017D RID: 381
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class FormMenuItemProperty
	{
		// Token: 0x060011D0 RID: 4560 RVA: 0x0006E5FB File Offset: 0x0006C7FB
		public FormMenuItemProperty()
		{
			this.o_0oOoo_.0OO_. = StripItemTypeEnum.MenuItem;
			this.o_0oOoo_.0OO_. = TextPositionEnum.Right;
			this.Oo__0.0. = ToolStripItemAlignment.Left;
			this.oO_._OO0O. = true;
			this.o.O_. = true;
		}

		// Token: 0x170003B9 RID: 953
		// (get) Token: 0x060011D1 RID: 4561 RVA: 0x0006E626 File Offset: 0x0006C826
		// (set) Token: 0x060011D2 RID: 4562 RVA: 0x0006E62E File Offset: 0x0006C82E
		[Browsable(false)]
		public StripItemTypeEnum Type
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

		// Token: 0x170003BA RID: 954
		// (get) Token: 0x060011D3 RID: 4563 RVA: 0x0006E637 File Offset: 0x0006C837
		// (set) Token: 0x060011D4 RID: 4564 RVA: 0x0006E63F File Offset: 0x0006C83F
		[Category("属性")]
		[ooOO_0o__oO(true)]
		[DisplayName("类型")]
		[o_oo_oOo__(0.0)]
		public StripItemTypeEnum2 Type2
		{
			get
			{
				return (StripItemTypeEnum2)this.o_0oOoo_.0OO_.;
			}
			set
			{
				this.o_0oOoo_.0OO_. = (StripItemTypeEnum)value;
			}
		}

		// Token: 0x170003BB RID: 955
		// (get) Token: 0x060011D5 RID: 4565 RVA: 0x0006E648 File Offset: 0x0006C848
		// (set) Token: 0x060011D6 RID: 4566 RVA: 0x0006E650 File Offset: 0x0006C850
		[Category("属性")]
		[DisplayName("名称")]
		[o_oo_oOo__(1.0)]
		public string Name
		{
			get
			{
				return this.Oo__0.0.;
			}
			set
			{
				this.Oo__0.0. = value;
			}
		}

		// Token: 0x170003BC RID: 956
		// (get) Token: 0x060011D7 RID: 4567 RVA: 0x0006E659 File Offset: 0x0006C859
		// (set) Token: 0x060011D8 RID: 4568 RVA: 0x0006E661 File Offset: 0x0006C861
		[DisplayName("标题")]
		[Category("属性")]
		[o_oo_oOo__(2.0)]
		public string Text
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

		// Token: 0x170003BD RID: 957
		// (get) Token: 0x060011D9 RID: 4569 RVA: 0x0006E66A File Offset: 0x0006C86A
		// (set) Token: 0x060011DA RID: 4570 RVA: 0x0006E672 File Offset: 0x0006C872
		[DisplayName("提示")]
		[o_oo_oOo__(2.1)]
		[Category("属性")]
		public string ToolTipText
		{
			get
			{
				return this.o.O_.;
			}
			set
			{
				this.o.O_. = value;
			}
		}

		// Token: 0x170003BE RID: 958
		// (get) Token: 0x060011DB RID: 4571 RVA: 0x0006E67B File Offset: 0x0006C87B
		// (set) Token: 0x060011DC RID: 4572 RVA: 0x0006E683 File Offset: 0x0006C883
		[o_oo_oOo__(3.0)]
		[DisplayName("图标")]
		[Editor(typeof(O0OOOOoo_O), typeof(UITypeEditor))]
		[Category("属性")]
		public string ImageFile
		{
			get
			{
				return this.O._O.;
			}
			set
			{
				this.O._O. = value;
			}
		}

		// Token: 0x170003BF RID: 959
		// (get) Token: 0x060011DD RID: 4573 RVA: 0x0006E68C File Offset: 0x0006C88C
		// (set) Token: 0x060011DE RID: 4574 RVA: 0x0006E694 File Offset: 0x0006C894
		[DefaultValue(false)]
		[o_oo_oOo__(4.0)]
		[DisplayName("勾选")]
		[Category("属性")]
		public bool Checked
		{
			get
			{
				return this.O__.oo0o0OOO.;
			}
			set
			{
				this.O__.oo0o0OOO. = value;
			}
		}

		// Token: 0x170003C0 RID: 960
		// (get) Token: 0x060011DF RID: 4575 RVA: 0x0006E69D File Offset: 0x0006C89D
		// (set) Token: 0x060011E0 RID: 4576 RVA: 0x0006E6A5 File Offset: 0x0006C8A5
		[DefaultValue(false)]
		[o_oo_oOo__(4.1)]
		[DisplayName("快捷键")]
		[Category("属性")]
		public Keys ShortcutKeys
		{
			get
			{
				return this.Oo__0.0.;
			}
			set
			{
				this.Oo__0.0. = value;
			}
		}

		// Token: 0x170003C1 RID: 961
		// (get) Token: 0x060011E1 RID: 4577 RVA: 0x0006E6AE File Offset: 0x0006C8AE
		// (set) Token: 0x060011E2 RID: 4578 RVA: 0x0006E6B6 File Offset: 0x0006C8B6
		[DisplayName("显示标题")]
		[Category("属性")]
		[DefaultValue(false)]
		[o_oo_oOo__(6.0)]
		public bool DisplayText
		{
			get
			{
				return this.O._O.;
			}
			set
			{
				this.O._O. = value;
			}
		}

		// Token: 0x170003C2 RID: 962
		// (get) Token: 0x060011E3 RID: 4579 RVA: 0x0006E6BF File Offset: 0x0006C8BF
		// (set) Token: 0x060011E4 RID: 4580 RVA: 0x0006E6C7 File Offset: 0x0006C8C7
		[o_oo_oOo__(7.0)]
		[DefaultValue(0)]
		[DisplayName("标题位置")]
		[Category("属性")]
		public TextPositionEnum TextPosition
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

		// Token: 0x170003C3 RID: 963
		// (get) Token: 0x060011E5 RID: 4581 RVA: 0x0006E6D0 File Offset: 0x0006C8D0
		// (set) Token: 0x060011E6 RID: 4582 RVA: 0x0006E6D8 File Offset: 0x0006C8D8
		[DisplayName("列表项目")]
		[o_oo_oOo__(8.0)]
		[Category("属性")]
		[DefaultValue(false)]
		public string ComboList
		{
			get
			{
				return this.oO_._OO0O.;
			}
			set
			{
				this.oO_._OO0O. = value;
			}
		}

		// Token: 0x170003C4 RID: 964
		// (get) Token: 0x060011E7 RID: 4583 RVA: 0x0006E6E1 File Offset: 0x0006C8E1
		// (set) Token: 0x060011E8 RID: 4584 RVA: 0x0006E6E9 File Offset: 0x0006C8E9
		[o_oo_oOo__(9.0)]
		[DisplayName("位置")]
		[Category("属性")]
		[DefaultValue(false)]
		public ToolStripItemAlignment Alignment
		{
			get
			{
				return this.Oo__0.0.;
			}
			set
			{
				this.Oo__0.0. = value;
			}
		}

		// Token: 0x170003C5 RID: 965
		// (get) Token: 0x060011E9 RID: 4585 RVA: 0x0006E6F2 File Offset: 0x0006C8F2
		// (set) Token: 0x060011EA RID: 4586 RVA: 0x0006E6FA File Offset: 0x0006C8FA
		[Category("属性")]
		[DefaultValue(true)]
		[DisplayName("可见")]
		[o_oo_oOo__(10.0)]
		public bool Visible
		{
			get
			{
				return this.o.O_.;
			}
			set
			{
				this.o.O_. = value;
			}
		}

		// Token: 0x170003C6 RID: 966
		// (get) Token: 0x060011EB RID: 4587 RVA: 0x0006E703 File Offset: 0x0006C903
		// (set) Token: 0x060011EC RID: 4588 RVA: 0x0006E70B File Offset: 0x0006C90B
		[DisplayName("可用")]
		[o_oo_oOo__(11.0)]
		[Category("属性")]
		[DefaultValue(true)]
		public bool Enabeld
		{
			get
			{
				return this.oO_._OO0O.;
			}
			set
			{
				this.oO_._OO0O. = value;
			}
		}

		// Token: 0x040006CF RID: 1743
		private string <<EMPTY_NAME>>;

		// Token: 0x040006D0 RID: 1744
		private string <<EMPTY_NAME>>;

		// Token: 0x040006D1 RID: 1745
		private string <<EMPTY_NAME>>;

		// Token: 0x040006D2 RID: 1746
		private bool <<EMPTY_NAME>>;

		// Token: 0x040006D3 RID: 1747
		private bool <<EMPTY_NAME>>;

		// Token: 0x040006D4 RID: 1748
		private StripItemTypeEnum <<EMPTY_NAME>>;

		// Token: 0x040006D5 RID: 1749
		private bool <<EMPTY_NAME>>;

		// Token: 0x040006D6 RID: 1750
		private TextPositionEnum <<EMPTY_NAME>>;

		// Token: 0x040006D7 RID: 1751
		private string <<EMPTY_NAME>>;

		// Token: 0x040006D8 RID: 1752
		private ToolStripItemAlignment <<EMPTY_NAME>>;

		// Token: 0x040006D9 RID: 1753
		private bool <<EMPTY_NAME>>;

		// Token: 0x040006DA RID: 1754
		private bool <<EMPTY_NAME>>;

		// Token: 0x040006DB RID: 1755
		private Keys <<EMPTY_NAME>>;

		// Token: 0x040006DC RID: 1756
		private string <<EMPTY_NAME>>;
	}
}
