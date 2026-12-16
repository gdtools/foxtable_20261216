using System;
using System.Collections;
using System.ComponentModel;
using System.Data;
using System.Drawing.Design;

namespace Foxtable
{
	// Token: 0x02000480 RID: 1152
	internal class RibbonDropDownItem : RibbonItem
	{
		// Token: 0x06004ECA RID: 20170 RVA: 0x00238868 File Offset: 0x00236A68
		public RibbonDropDownItem(DataRow A_0) : base(A_0)
		{
		}

		// Token: 0x170010F1 RID: 4337
		// (get) Token: 0x06004ECB RID: 20171 RVA: 0x00238871 File Offset: 0x00236A71
		// (set) Token: 0x06004ECC RID: 20172 RVA: 0x00238878 File Offset: 0x00236A78
		[Editor(typeof(RibbonItemCollectionEditor), typeof(UITypeEditor))]
		[DisplayName("项目")]
		[o_oo_oOo__(100.0)]
		[Category("属性")]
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

		// Token: 0x170010F2 RID: 4338
		// (get) Token: 0x06004ECD RID: 20173 RVA: 0x0023887A File Offset: 0x00236A7A
		// (set) Token: 0x06004ECE RID: 20174 RVA: 0x00238882 File Offset: 0x00236A82
		[Category("事件")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[o_oo_oOo__(3.0)]
		[Description("打开下拉列表或菜单的时候执行。")]
		[O0_O0O(true)]
		public EventString DropDown
		{
			get
			{
				return this.o0.oo0o.;
			}
			set
			{
				this.o0.oo0o. = value;
			}
		}

		// Token: 0x170010F3 RID: 4339
		// (get) Token: 0x06004ECF RID: 20175 RVA: 0x0023888B File Offset: 0x00236A8B
		// (set) Token: 0x06004ED0 RID: 20176 RVA: 0x00238893 File Offset: 0x00236A93
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[o_oo_oOo__(4.0)]
		[O0_O0O(true)]
		[Description("关闭下拉列表或菜单的时候执行。")]
		[Category("事件")]
		public EventString DropDownClosed
		{
			get
			{
				return this.O_o0_ooO.0.;
			}
			set
			{
				this.O_o0_ooO.0. = value;
			}
		}

		// Token: 0x04002038 RID: 8248
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04002039 RID: 8249
		private EventString <<EMPTY_NAME>>;
	}
}
