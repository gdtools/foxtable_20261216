using System;
using System.ComponentModel;

namespace Foxtable
{
	// Token: 0x02000418 RID: 1048
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class TopicPageProperty : TopicLinkProperty
	{
		// Token: 0x17001031 RID: 4145
		// (get) Token: 0x060045DA RID: 17882 RVA: 0x001C4EBA File Offset: 0x001C30BA
		// (set) Token: 0x060045DB RID: 17883 RVA: 0x001C4EC2 File Offset: 0x001C30C2
		[DefaultValue(false)]
		[o_oo_oOo__(5.0)]
		[DisplayName("折叠")]
		[Category("属性")]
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

		// Token: 0x04001C6B RID: 7275
		private bool <<EMPTY_NAME>>;
	}
}
