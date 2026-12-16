using System;
using System.Drawing;
using System.Runtime.InteropServices;

namespace Foxtable.WinForm
{
	/// <summary>
	/// 线条
	/// </summary>
	// Token: 0x0200052C RID: 1324
	[o_00__("1598")]
	[ComVisible(true)]
	public class Line : Control
	{
		// Token: 0x0600583C RID: 22588 RVA: 0x0025E8BB File Offset: 0x0025CABB
		public Line(LineControl A_0) : base(A_0, ControlTypeEnum.Line)
		{
			this.oO_o0oO0O.oO. = A_0;
		}

		/// <summary>
		/// 线条方向
		/// </summary>
		// Token: 0x17001468 RID: 5224
		// (get) Token: 0x0600583D RID: 22589 RVA: 0x0025E8CD File Offset: 0x0025CACD
		// (set) Token: 0x0600583E RID: 22590 RVA: 0x0025E8DA File Offset: 0x0025CADA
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

		/// <summary>
		/// 线条宽度
		/// </summary>
		// Token: 0x17001469 RID: 5225
		// (get) Token: 0x0600583F RID: 22591 RVA: 0x0025E8E8 File Offset: 0x0025CAE8
		// (set) Token: 0x06005840 RID: 22592 RVA: 0x0025E8F5 File Offset: 0x0025CAF5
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

		/// <summary>
		/// 线条样式
		/// </summary>
		// Token: 0x1700146A RID: 5226
		// (get) Token: 0x06005841 RID: 22593 RVA: 0x0025E903 File Offset: 0x0025CB03
		// (set) Token: 0x06005842 RID: 22594 RVA: 0x0025E910 File Offset: 0x0025CB10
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

		/// <summary>
		/// 线条颜色
		/// </summary>
		// Token: 0x1700146B RID: 5227
		// (get) Token: 0x06005843 RID: 22595 RVA: 0x0025E91E File Offset: 0x0025CB1E
		// (set) Token: 0x06005844 RID: 22596 RVA: 0x0025E92B File Offset: 0x0025CB2B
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

		// Token: 0x0400230B RID: 8971
		private LineControl <<EMPTY_NAME>>;
	}
}
