using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace Foxtable
{
	// Token: 0x0200040C RID: 1036
	internal class PainterProperty : ControlPropertyBase
	{
		// Token: 0x06004414 RID: 17428 RVA: 0x001C3763 File Offset: 0x001C1963
		public PainterProperty(ControlHolder A_0) : base(A_0)
		{
			this.o_.__O__. = (OOoOO_0000o)A_0.ChildControl;
		}

		// Token: 0x17000F55 RID: 3925
		// (get) Token: 0x06004415 RID: 17429 RVA: 0x001C377D File Offset: 0x001C197D
		// (set) Token: 0x06004416 RID: 17430 RVA: 0x001C378A File Offset: 0x001C198A
		[DefaultValue(false)]
		[o_oo_oOo__(3.2)]
		[DisplayName("自动滚动")]
		[Category("基本")]
		[MergableProperty(true)]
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

		// Token: 0x17000F56 RID: 3926
		// (get) Token: 0x06004417 RID: 17431 RVA: 0x001C3798 File Offset: 0x001C1998
		// (set) Token: 0x06004418 RID: 17432 RVA: 0x001C37A5 File Offset: 0x001C19A5
		[MergableProperty(true)]
		[o_oo_oOo__(3.3)]
		[Category("基本")]
		[DisplayName("扩展尺寸")]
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

		// Token: 0x17000F57 RID: 3927
		// (get) Token: 0x06004419 RID: 17433 RVA: 0x001C37B3 File Offset: 0x001C19B3
		// (set) Token: 0x0600441A RID: 17434 RVA: 0x001C37C0 File Offset: 0x001C19C0
		[DefaultValue(0)]
		[Category("外观")]
		[MergableProperty(true)]
		[o_oo_oOo__(3.1)]
		[DisplayName("边框")]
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

		// Token: 0x04001BC3 RID: 7107
		private OOoOO_0000o <<EMPTY_NAME>>;
	}
}
