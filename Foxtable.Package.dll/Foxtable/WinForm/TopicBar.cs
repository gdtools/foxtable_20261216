using System;
using System.ComponentModel;
using System.Runtime.InteropServices;
using C1.Win.C1Command;

namespace Foxtable.WinForm
{
	// Token: 0x02000528 RID: 1320
	[ComVisible(true)]
	public class TopicBar : Control
	{
		// Token: 0x060056FB RID: 22267 RVA: 0x002243A8 File Offset: 0x002225A8
		internal TopicBar(Oooo0o___ A_0) : base(A_0, ControlTypeEnum.TopicBar)
		{
			this.Oo0.o000O_o. = A_0;
		}

		// Token: 0x1700152E RID: 5422
		// (get) Token: 0x060056FC RID: 22268 RVA: 0x002243B9 File Offset: 0x002225B9
		// (set) Token: 0x060056FD RID: 22269 RVA: 0x002243BC File Offset: 0x002225BC
		[EditorBrowsable(EditorBrowsableState.Never)]
		public string Setting
		{
			get
			{
				return null;
			}
			set
			{
				O_0_OoOoO.o0O0Oo_O.oOO0.(this.Oo0.o000O_o., value);
			}
		}

		// Token: 0x1700152F RID: 5423
		// (get) Token: 0x060056FE RID: 22270 RVA: 0x002243CA File Offset: 0x002225CA
		[o_00__("0841")]
		public TopicPageCollection Pages
		{
			get
			{
				if (this.a == null)
				{
					this.a = new TopicPageCollection(this.Oo0.o000O_o.);
				}
				return this.a;
			}
		}

		// Token: 0x17001530 RID: 5424
		// (get) Token: 0x060056FF RID: 22271 RVA: 0x002243EB File Offset: 0x002225EB
		// (set) Token: 0x06005700 RID: 22272 RVA: 0x002243FE File Offset: 0x002225FE
		public bool Animation
		{
			get
			{
				return this.Oo0.o000O_o..Animation != C1AnimationEnum.Off;
			}
			set
			{
				if (value)
				{
					this.Oo0.o000O_o..Animation = C1AnimationEnum.System;
					return;
				}
				this.Oo0.o000O_o..Animation = C1AnimationEnum.Off;
			}
		}

		// Token: 0x17001531 RID: 5425
		// (get) Token: 0x06005701 RID: 22273 RVA: 0x0022441C File Offset: 0x0022261C
		// (set) Token: 0x06005702 RID: 22274 RVA: 0x0022442A File Offset: 0x0022262A
		public VisualStyle VisualStyle
		{
			get
			{
				VisualStyle result;
				return result;
			}
			set
			{
			}
		}

		// Token: 0x04002244 RID: 8772
		private Oooo0o___ <<EMPTY_NAME>>;

		// Token: 0x04002245 RID: 8773
		private TopicPageCollection a;
	}
}
