using System;
using System.ComponentModel;
using System.Runtime.InteropServices;
using C1.Win.C1Command;

namespace Foxtable.WinForm
{
	/// <summary>
	/// 任务栏
	/// </summary>
	// Token: 0x0200053B RID: 1339
	[ComVisible(true)]
	public class TopicBar : Control
	{
		// Token: 0x060059E5 RID: 23013 RVA: 0x00261260 File Offset: 0x0025F460
		internal TopicBar(Oooo0o___ A_0) : base(A_0, ControlTypeEnum.TopicBar)
		{
			this.Oo0.o000O_o. = A_0;
		}

		// Token: 0x17001533 RID: 5427
		// (get) Token: 0x060059E6 RID: 23014 RVA: 0x00261271 File Offset: 0x0025F471
		// (set) Token: 0x060059E7 RID: 23015 RVA: 0x00261274 File Offset: 0x0025F474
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

		/// <summary>
		/// 页面集合
		/// </summary>
		// Token: 0x17001534 RID: 5428
		// (get) Token: 0x060059E8 RID: 23016 RVA: 0x00261282 File Offset: 0x0025F482
		[o_00__("0841")]
		public TopicPageCollection Pages
		{
			get
			{
				if (this.Oo0.o000O_o. == null)
				{
					this.Oo0.o000O_o. = new TopicPageCollection(this.Oo0.o000O_o.);
				}
				return this.Oo0.o000O_o.;
			}
		}

		/// <summary>
		/// 页面展开方式
		/// </summary>
		// Token: 0x17001535 RID: 5429
		// (get) Token: 0x060059E9 RID: 23017 RVA: 0x002612A3 File Offset: 0x0025F4A3
		// (set) Token: 0x060059EA RID: 23018 RVA: 0x002612B6 File Offset: 0x0025F4B6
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

		/// <summary>
		/// 样式
		/// </summary>
		// Token: 0x17001536 RID: 5430
		// (get) Token: 0x060059EB RID: 23019 RVA: 0x002612D4 File Offset: 0x0025F4D4
		// (set) Token: 0x060059EC RID: 23020 RVA: 0x002612E2 File Offset: 0x0025F4E2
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

		// Token: 0x04002336 RID: 9014
		private Oooo0o___ <<EMPTY_NAME>>;

		// Token: 0x04002337 RID: 9015
		private TopicPageCollection <<EMPTY_NAME>>;
	}
}
