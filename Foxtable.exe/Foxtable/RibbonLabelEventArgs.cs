using System;
using System.ComponentModel;
using Foxtable.RibbonMenu;

namespace Foxtable
{
	// Token: 0x020004B8 RID: 1208
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class RibbonLabelEventArgs
	{
		// Token: 0x06005060 RID: 20576 RVA: 0x00239A03 File Offset: 0x00237C03
		public RibbonLabelEventArgs(Label A_0)
		{
			this.o_._0o0O__0000. = A_0;
		}

		/// <summary>
		/// 返回触发事件的标签
		/// </summary>
		// Token: 0x170011AB RID: 4523
		// (get) Token: 0x06005061 RID: 20577 RVA: 0x00239A12 File Offset: 0x00237C12
		public Label Label
		{
			get
			{
				return this.o_._0o0O__0000.;
			}
		}

		// Token: 0x04002110 RID: 8464
		private Label <<EMPTY_NAME>>;
	}
}
