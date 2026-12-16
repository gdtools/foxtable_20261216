using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace Foxtable
{
	// Token: 0x0200041C RID: 1052
	internal class PainterProperty : ControlPropertyBase
	{
		// Token: 0x060046C3 RID: 18115 RVA: 0x001F344F File Offset: 0x001F164F
		public PainterProperty(ControlHolder A_0) : base(A_0)
		{
			this.o_.__O__. = (OOoOO_0000o)A_0.ChildControl;
		}

		// Token: 0x17000F5A RID: 3930
		// (get) Token: 0x060046C4 RID: 18116 RVA: 0x001F3469 File Offset: 0x001F1669
		// (set) Token: 0x060046C5 RID: 18117 RVA: 0x001F3476 File Offset: 0x001F1676
		[Category("基本")]
		[o_oo_oOo__(3.2)]
		[DisplayName("自动滚动")]
		[MergableProperty(true)]
		[DefaultValue(false)]
		public bool AutoScroll
		{
			get
			{
				return this.o_.__O__..AutoScroll;
			}
			set
			{
				this.o_.__O__..AutoScroll = value;
			}
		}

		// Token: 0x17000F5B RID: 3931
		// (get) Token: 0x060046C6 RID: 18118 RVA: 0x001F3484 File Offset: 0x001F1684
		// (set) Token: 0x060046C7 RID: 18119 RVA: 0x001F3491 File Offset: 0x001F1691
		[MergableProperty(true)]
		[o_oo_oOo__(3.3)]
		[DisplayName("扩展尺寸")]
		[Category("基本")]
		public Size ExtendSize
		{
			get
			{
				return this.o_.__O__..AutoScrollMinSize;
			}
			set
			{
				this.o_.__O__..AutoScrollMinSize = value;
			}
		}

		// Token: 0x17000F5C RID: 3932
		// (get) Token: 0x060046C8 RID: 18120 RVA: 0x001F349F File Offset: 0x001F169F
		// (set) Token: 0x060046C9 RID: 18121 RVA: 0x001F34AC File Offset: 0x001F16AC
		[o_oo_oOo__(3.1)]
		[DisplayName("边框")]
		[Category("外观")]
		[DefaultValue(0)]
		[MergableProperty(true)]
		public BorderStyle BorderStyle
		{
			get
			{
				return this.o_.__O__..BorderStyle;
			}
			set
			{
				this.o_.__O__..BorderStyle = value;
			}
		}

		// Token: 0x04001C98 RID: 7320
		private OOoOO_0000o <<EMPTY_NAME>>;
	}
}
