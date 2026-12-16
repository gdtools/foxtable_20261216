using System;
using System.ComponentModel;
using Foxtable.RibbonMenu;

namespace Foxtable
{
	// Token: 0x0200049C RID: 1180
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class RibbonButtonEventArgs
	{
		// Token: 0x06004D91 RID: 19857 RVA: 0x0020292E File Offset: 0x00200B2E
		public RibbonButtonEventArgs(Button A_0)
		{
			this.O_0O_oOOo.0_o. = A_0;
		}

		// Token: 0x1700119A RID: 4506
		// (get) Token: 0x06004D92 RID: 19858 RVA: 0x0020293D File Offset: 0x00200B3D
		public Button Button
		{
			get
			{
				return this.O_0O_oOOo.0_o.;
			}
		}

		// Token: 0x04002015 RID: 8213
		private Button <<EMPTY_NAME>>;
	}
}
