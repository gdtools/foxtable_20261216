using System;
using System.Drawing;
using System.Runtime.InteropServices;

namespace Foxtable.WinForm
{
	// Token: 0x02000519 RID: 1305
	[o_00__("1598")]
	[ComVisible(true)]
	public class Line : Control
	{
		// Token: 0x06005552 RID: 21842 RVA: 0x00221A03 File Offset: 0x0021FC03
		public Line(LineControl A_0) : base(A_0, ControlTypeEnum.Line)
		{
			this.oO_o0oO0O.oO. = A_0;
		}

		// Token: 0x17001463 RID: 5219
		// (get) Token: 0x06005553 RID: 21843 RVA: 0x00221A15 File Offset: 0x0021FC15
		// (set) Token: 0x06005554 RID: 21844 RVA: 0x00221A22 File Offset: 0x0021FC22
		public LineDirectionEnum Ditection
		{
			get
			{
				return this.oO_o0oO0O.oO..Direction;
			}
			set
			{
				this.oO_o0oO0O.oO..Direction = value;
			}
		}

		// Token: 0x17001464 RID: 5220
		// (get) Token: 0x06005555 RID: 21845 RVA: 0x00221A30 File Offset: 0x0021FC30
		// (set) Token: 0x06005556 RID: 21846 RVA: 0x00221A3D File Offset: 0x0021FC3D
		public int Thickness
		{
			get
			{
				return this.oO_o0oO0O.oO..Thickness;
			}
			set
			{
				this.oO_o0oO0O.oO..Thickness = value;
			}
		}

		// Token: 0x17001465 RID: 5221
		// (get) Token: 0x06005557 RID: 21847 RVA: 0x00221A4B File Offset: 0x0021FC4B
		// (set) Token: 0x06005558 RID: 21848 RVA: 0x00221A58 File Offset: 0x0021FC58
		public DashStyleEnum DashStyle
		{
			get
			{
				return this.oO_o0oO0O.oO..DashStyle;
			}
			set
			{
				this.oO_o0oO0O.oO..DashStyle = value;
			}
		}

		// Token: 0x17001466 RID: 5222
		// (get) Token: 0x06005559 RID: 21849 RVA: 0x00221A66 File Offset: 0x0021FC66
		// (set) Token: 0x0600555A RID: 21850 RVA: 0x00221A73 File Offset: 0x0021FC73
		public Color LineColor
		{
			get
			{
				return this.oO_o0oO0O.oO..ForeColor;
			}
			set
			{
				this.oO_o0oO0O.oO..ForeColor = value;
				this.oO_o0oO0O.oO..Invalidate();
			}
		}

		// Token: 0x04002219 RID: 8729
		private LineControl <<EMPTY_NAME>>;
	}
}
