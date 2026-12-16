using System;
using System.ComponentModel;
using System.Drawing.Design;
using System.Windows.Forms;

namespace Foxtable
{
	// Token: 0x0200018A RID: 394
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class FormMenuItemProperty
	{
		// Token: 0x060012D6 RID: 4822 RVA: 0x00083A2F File Offset: 0x00081C2F
		public FormMenuItemProperty()
		{
			this.o_0oOoo_.0OO_. = StripItemTypeEnum.MenuItem;
			this.o_0oOoo_.0OO_. = TextPositionEnum.Right;
			this.Oo__0.0. = ToolStripItemAlignment.Left;
			this.oO_._OO0O. = true;
			this.o.O_. = true;
		}

		// Token: 0x170003BA RID: 954
		// (get) Token: 0x060012D7 RID: 4823 RVA: 0x00083A5A File Offset: 0x00081C5A
		// (set) Token: 0x060012D8 RID: 4824 RVA: 0x00083A62 File Offset: 0x00081C62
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

		// Token: 0x170003BB RID: 955
		// (get) Token: 0x060012D9 RID: 4825 RVA: 0x00083A6B File Offset: 0x00081C6B
		// (set) Token: 0x060012DA RID: 4826 RVA: 0x00083A73 File Offset: 0x00081C73
		[ooOO_0o__oO(true)]
		[DisplayName("类型")]
		[Category("属性")]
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

		// Token: 0x170003BC RID: 956
		// (get) Token: 0x060012DB RID: 4827 RVA: 0x00083A7C File Offset: 0x00081C7C
		// (set) Token: 0x060012DC RID: 4828 RVA: 0x00083A84 File Offset: 0x00081C84
		[DisplayName("名称")]
		[o_oo_oOo__(1.0)]
		[Category("属性")]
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

		// Token: 0x170003BD RID: 957
		// (get) Token: 0x060012DD RID: 4829 RVA: 0x00083A8D File Offset: 0x00081C8D
		// (set) Token: 0x060012DE RID: 4830 RVA: 0x00083A95 File Offset: 0x00081C95
		[o_oo_oOo__(2.0)]
		[DisplayName("标题")]
		[Category("属性")]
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

		// Token: 0x170003BE RID: 958
		// (get) Token: 0x060012DF RID: 4831 RVA: 0x00083A9E File Offset: 0x00081C9E
		// (set) Token: 0x060012E0 RID: 4832 RVA: 0x00083AA6 File Offset: 0x00081CA6
		[o_oo_oOo__(2.1)]
		[Category("属性")]
		[DisplayName("提示")]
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

		// Token: 0x170003BF RID: 959
		// (get) Token: 0x060012E1 RID: 4833 RVA: 0x00083AAF File Offset: 0x00081CAF
		// (set) Token: 0x060012E2 RID: 4834 RVA: 0x00083AB7 File Offset: 0x00081CB7
		[Editor(typeof(O0OOOOoo_O), typeof(UITypeEditor))]
		[DisplayName("图标")]
		[Category("属性")]
		[o_oo_oOo__(3.0)]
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

		// Token: 0x170003C0 RID: 960
		// (get) Token: 0x060012E3 RID: 4835 RVA: 0x00083AC0 File Offset: 0x00081CC0
		// (set) Token: 0x060012E4 RID: 4836 RVA: 0x00083AC8 File Offset: 0x00081CC8
		[DisplayName("勾选")]
		[o_oo_oOo__(4.0)]
		[Category("属性")]
		[DefaultValue(false)]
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

		// Token: 0x170003C1 RID: 961
		// (get) Token: 0x060012E5 RID: 4837 RVA: 0x00083AD1 File Offset: 0x00081CD1
		// (set) Token: 0x060012E6 RID: 4838 RVA: 0x00083AD9 File Offset: 0x00081CD9
		[o_oo_oOo__(4.1)]
		[Category("属性")]
		[DefaultValue(false)]
		[DisplayName("快捷键")]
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

		// Token: 0x170003C2 RID: 962
		// (get) Token: 0x060012E7 RID: 4839 RVA: 0x00083AE2 File Offset: 0x00081CE2
		// (set) Token: 0x060012E8 RID: 4840 RVA: 0x00083AEA File Offset: 0x00081CEA
		[DefaultValue(false)]
		[o_oo_oOo__(6.0)]
		[DisplayName("显示标题")]
		[Category("属性")]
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

		// Token: 0x170003C3 RID: 963
		// (get) Token: 0x060012E9 RID: 4841 RVA: 0x00083AF3 File Offset: 0x00081CF3
		// (set) Token: 0x060012EA RID: 4842 RVA: 0x00083AFB File Offset: 0x00081CFB
		[o_oo_oOo__(7.0)]
		[DisplayName("标题位置")]
		[DefaultValue(0)]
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

		// Token: 0x170003C4 RID: 964
		// (get) Token: 0x060012EB RID: 4843 RVA: 0x00083B04 File Offset: 0x00081D04
		// (set) Token: 0x060012EC RID: 4844 RVA: 0x00083B0C File Offset: 0x00081D0C
		[o_oo_oOo__(8.0)]
		[DefaultValue(false)]
		[Category("属性")]
		[DisplayName("列表项目")]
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

		// Token: 0x170003C5 RID: 965
		// (get) Token: 0x060012ED RID: 4845 RVA: 0x00083B15 File Offset: 0x00081D15
		// (set) Token: 0x060012EE RID: 4846 RVA: 0x00083B1D File Offset: 0x00081D1D
		[DefaultValue(false)]
		[o_oo_oOo__(9.0)]
		[DisplayName("位置")]
		[Category("属性")]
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

		// Token: 0x170003C6 RID: 966
		// (get) Token: 0x060012EF RID: 4847 RVA: 0x00083B26 File Offset: 0x00081D26
		// (set) Token: 0x060012F0 RID: 4848 RVA: 0x00083B2E File Offset: 0x00081D2E
		[DefaultValue(true)]
		[o_oo_oOo__(10.0)]
		[DisplayName("可见")]
		[Category("属性")]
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

		// Token: 0x170003C7 RID: 967
		// (get) Token: 0x060012F1 RID: 4849 RVA: 0x00083B37 File Offset: 0x00081D37
		// (set) Token: 0x060012F2 RID: 4850 RVA: 0x00083B3F File Offset: 0x00081D3F
		[DefaultValue(true)]
		[Category("属性")]
		[DisplayName("可用")]
		[o_oo_oOo__(11.0)]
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

		// Token: 0x04000743 RID: 1859
		private string <<EMPTY_NAME>>;

		// Token: 0x04000744 RID: 1860
		private string <<EMPTY_NAME>>;

		// Token: 0x04000745 RID: 1861
		private string <<EMPTY_NAME>>;

		// Token: 0x04000746 RID: 1862
		private bool <<EMPTY_NAME>>;

		// Token: 0x04000747 RID: 1863
		private bool <<EMPTY_NAME>>;

		// Token: 0x04000748 RID: 1864
		private StripItemTypeEnum <<EMPTY_NAME>>;

		// Token: 0x04000749 RID: 1865
		private bool <<EMPTY_NAME>>;

		// Token: 0x0400074A RID: 1866
		private TextPositionEnum <<EMPTY_NAME>>;

		// Token: 0x0400074B RID: 1867
		private string <<EMPTY_NAME>>;

		// Token: 0x0400074C RID: 1868
		private ToolStripItemAlignment <<EMPTY_NAME>>;

		// Token: 0x0400074D RID: 1869
		private bool <<EMPTY_NAME>>;

		// Token: 0x0400074E RID: 1870
		private bool <<EMPTY_NAME>>;

		// Token: 0x0400074F RID: 1871
		private Keys <<EMPTY_NAME>>;

		// Token: 0x04000750 RID: 1872
		private string <<EMPTY_NAME>>;
	}
}
