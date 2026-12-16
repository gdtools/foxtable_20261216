using System;
using System.Collections;
using System.ComponentModel;
using System.Data;
using System.Drawing.Design;

namespace Foxtable
{
	// Token: 0x0200046E RID: 1134
	internal class RibbonDropDownItem : RibbonItem
	{
		// Token: 0x06004C11 RID: 19473 RVA: 0x0020188E File Offset: 0x001FFA8E
		public RibbonDropDownItem(DataRow A_0) : base(A_0)
		{
		}

		// Token: 0x170010EC RID: 4332
		// (get) Token: 0x06004C12 RID: 19474 RVA: 0x00201897 File Offset: 0x001FFA97
		// (set) Token: 0x06004C13 RID: 19475 RVA: 0x0020189E File Offset: 0x001FFA9E
		[DisplayName("项目")]
		[o_oo_oOo__(100.0)]
		[Category("属性")]
		[Editor(typeof(RibbonItemCollectionEditor), typeof(UITypeEditor))]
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

		// Token: 0x170010ED RID: 4333
		// (get) Token: 0x06004C14 RID: 19476 RVA: 0x002018A0 File Offset: 0x001FFAA0
		// (set) Token: 0x06004C15 RID: 19477 RVA: 0x002018A8 File Offset: 0x001FFAA8
		[o_oo_oOo__(3.0)]
		[Category("事件")]
		[Description("打开下拉列表或菜单的时候执行。")]
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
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

		// Token: 0x170010EE RID: 4334
		// (get) Token: 0x06004C16 RID: 19478 RVA: 0x002018B1 File Offset: 0x001FFAB1
		// (set) Token: 0x06004C17 RID: 19479 RVA: 0x002018B9 File Offset: 0x001FFAB9
		[Editor(typeof(o00O_o_____O), typeof(UITypeEditor))]
		[o_oo_oOo__(4.0)]
		[Description("关闭下拉列表或菜单的时候执行。")]
		[O0_O0O(true)]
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

		// Token: 0x04001F48 RID: 8008
		private EventString <<EMPTY_NAME>>;

		// Token: 0x04001F49 RID: 8009
		private EventString <<EMPTY_NAME>>;
	}
}
