using System;
using System.Collections;
using System.ComponentModel;
using System.Data;
using System.Drawing.Design;

namespace Foxtable
{
	// Token: 0x02000482 RID: 1154
	internal class RibbonItemContainer : RibbonBase
	{
		// Token: 0x06004ED3 RID: 20179 RVA: 0x002388BF File Offset: 0x00236ABF
		public RibbonItemContainer(DataRow A_0) : base(A_0)
		{
			this.o.0o0O0. = true;
			this.o__oO._O. = true;
		}

		// Token: 0x170010F5 RID: 4341
		// (get) Token: 0x06004ED4 RID: 20180 RVA: 0x002388D6 File Offset: 0x00236AD6
		// (set) Token: 0x06004ED5 RID: 20181 RVA: 0x002388DE File Offset: 0x00236ADE
		[o_oo_oOo__(2.0)]
		[Category("属性")]
		[DisplayName("提示")]
		public string ToolTip
		{
			get
			{
				return this.o_._0o0O__0000.;
			}
			set
			{
				this.o_._0o0O__0000. = value;
			}
		}

		// Token: 0x170010F6 RID: 4342
		// (get) Token: 0x06004ED6 RID: 20182 RVA: 0x002388E7 File Offset: 0x00236AE7
		// (set) Token: 0x06004ED7 RID: 20183 RVA: 0x002388EF File Offset: 0x00236AEF
		[Category("属性")]
		[DefaultValue(true)]
		[o_oo_oOo__(3.0)]
		[DisplayName("可用")]
		public bool Enabled
		{
			get
			{
				return this.o.0o0O0.;
			}
			set
			{
				this.o.0o0O0. = value;
			}
		}

		// Token: 0x170010F7 RID: 4343
		// (get) Token: 0x06004ED8 RID: 20184 RVA: 0x002388F8 File Offset: 0x00236AF8
		// (set) Token: 0x06004ED9 RID: 20185 RVA: 0x00238900 File Offset: 0x00236B00
		[o_oo_oOo__(4.0)]
		[Category("属性")]
		[DefaultValue(true)]
		[DisplayName("可见")]
		public bool Visible
		{
			get
			{
				return this.o__oO._O.;
			}
			set
			{
				this.o__oO._O. = value;
			}
		}

		// Token: 0x170010F8 RID: 4344
		// (get) Token: 0x06004EDA RID: 20186 RVA: 0x00238909 File Offset: 0x00236B09
		// (set) Token: 0x06004EDB RID: 20187 RVA: 0x00238910 File Offset: 0x00236B10
		[Editor(typeof(RibbonItemCollectionEditor), typeof(UITypeEditor))]
		[Category("属性")]
		[DisplayName("项目")]
		[o_oo_oOo__(5.0)]
		public Hashtable Items
		{
			get
			{
				return new Hashtable();
			}
			set
			{
			}
		}

		// Token: 0x170010F9 RID: 4345
		// (get) Token: 0x06004EDC RID: 20188 RVA: 0x00238912 File Offset: 0x00236B12
		// (set) Token: 0x06004EDD RID: 20189 RVA: 0x0023891A File Offset: 0x00236B1A
		[Category("事件")]
		[o_oo_oOo__(1.0)]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[Description("鼠标进入的时候执行。")]
		[O0_O0O(true)]
		public EventString MouseEnter
		{
			get
			{
				return this.o.0o0O0.;
			}
			set
			{
				this.o.0o0O0. = value;
			}
		}

		// Token: 0x170010FA RID: 4346
		// (get) Token: 0x06004EDE RID: 20190 RVA: 0x00238923 File Offset: 0x00236B23
		// (set) Token: 0x06004EDF RID: 20191 RVA: 0x0023892B File Offset: 0x00236B2B
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[Description("鼠标离开的时候执行。")]
		[o_oo_oOo__(2.0)]
		[Category("事件")]
		[O0_O0O(true)]
		public EventString MouseLeave
		{
			get
			{
				return this.o__oO._O.;
			}
			set
			{
				this.o__oO._O. = value;
			}
		}

		// Token: 0x0400203A RID: 8250
		private string <<EMPTY_NAME>>;

		// Token: 0x0400203B RID: 8251
		private bool <<EMPTY_NAME>>;

		// Token: 0x0400203C RID: 8252
		private bool <<EMPTY_NAME>>;

		// Token: 0x0400203D RID: 8253
		private EventString <<EMPTY_NAME>>;

		// Token: 0x0400203E RID: 8254
		private EventString <<EMPTY_NAME>>;
	}
}
