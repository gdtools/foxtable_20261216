using System;
using System.ComponentModel;

namespace Foxtable
{
	// Token: 0x02000428 RID: 1064
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class TopicPageProperty : TopicLinkProperty
	{
		// Token: 0x17001036 RID: 4150
		// (get) Token: 0x06004889 RID: 18569 RVA: 0x001F4BA6 File Offset: 0x001F2DA6
		// (set) Token: 0x0600488A RID: 18570 RVA: 0x001F4BAE File Offset: 0x001F2DAE
		[Category("属性")]
		[DisplayName("折叠")]
		[o_oo_oOo__(5.0)]
		[DefaultValue(false)]
		public bool Collapsed
		{
			get
			{
				return this.O_0__Ooo0.__.;
			}
			set
			{
				this.O_0__Ooo0.__. = value;
			}
		}

		// Token: 0x04001D40 RID: 7488
		private bool <<EMPTY_NAME>>;
	}
}
