using System;
using System.ComponentModel;
using System.Drawing;

namespace Foxtable
{
	// Token: 0x02000408 RID: 1032
	internal class LineProperty : ControlPropertyBase
	{
		// Token: 0x060043AC RID: 17324 RVA: 0x001C2F40 File Offset: 0x001C1140
		public LineProperty(ControlHolder A_0) : base(A_0)
		{
			this.oOO_o._O. = (LineControl)A_0.ChildControl;
		}

		// Token: 0x17000F23 RID: 3875
		// (get) Token: 0x060043AD RID: 17325 RVA: 0x001C2F5A File Offset: 0x001C115A
		// (set) Token: 0x060043AE RID: 17326 RVA: 0x001C2F62 File Offset: 0x001C1162
		[ooOO_0o__oO(true)]
		[Browsable(false)]
		public new Color BackColor
		{
			get
			{
				return base.BackColor;
			}
			set
			{
				base.BackColor = value;
			}
		}

		// Token: 0x17000F24 RID: 3876
		// (get) Token: 0x060043AF RID: 17327 RVA: 0x001C2F6B File Offset: 0x001C116B
		// (set) Token: 0x060043B0 RID: 17328 RVA: 0x001C2F73 File Offset: 0x001C1173
		[ooOO_0o__oO(true)]
		[Browsable(false)]
		public new Font Font
		{
			get
			{
				return base.Font;
			}
			set
			{
				base.Font = value;
			}
		}

		// Token: 0x17000F25 RID: 3877
		// (get) Token: 0x060043B1 RID: 17329 RVA: 0x001C2F7C File Offset: 0x001C117C
		// (set) Token: 0x060043B2 RID: 17330 RVA: 0x001C2F8E File Offset: 0x001C118E
		[o_oo_oOo__(2.0)]
		[MergableProperty(true)]
		[DisplayName("颜色")]
		[DefaultValue(-16777216)]
		[Category("外观")]
		public override Color ForeColor
		{
			get
			{
				return this.o0_oOo_._0O..ChildControl.ForeColor;
			}
			set
			{
				this.o0_oOo_._0O..ChildControl.ForeColor = value;
			}
		}

		// Token: 0x17000F26 RID: 3878
		// (get) Token: 0x060043B3 RID: 17331 RVA: 0x001C2FA1 File Offset: 0x001C11A1
		// (set) Token: 0x060043B4 RID: 17332 RVA: 0x001C2FAE File Offset: 0x001C11AE
		[DisplayName("方向")]
		[o_oo_oOo__(2.1)]
		[Category("外观")]
		[MergableProperty(true)]
		[DefaultValue(0)]
		public LineDirectionEnum Ditection
		{
			get
			{
				return this.oOO_o._O..Direction;
			}
			set
			{
				this.oOO_o._O..Direction = value;
			}
		}

		// Token: 0x17000F27 RID: 3879
		// (get) Token: 0x060043B5 RID: 17333 RVA: 0x001C2FBC File Offset: 0x001C11BC
		// (set) Token: 0x060043B6 RID: 17334 RVA: 0x001C2FC9 File Offset: 0x001C11C9
		[DisplayName("线宽")]
		[Category("外观")]
		[DefaultValue(1)]
		[o_oo_oOo__(2.2)]
		[MergableProperty(true)]
		public int Thickness
		{
			get
			{
				return this.oOO_o._O..Thickness;
			}
			set
			{
				this.oOO_o._O..Thickness = value;
			}
		}

		// Token: 0x17000F28 RID: 3880
		// (get) Token: 0x060043B7 RID: 17335 RVA: 0x001C2FD7 File Offset: 0x001C11D7
		// (set) Token: 0x060043B8 RID: 17336 RVA: 0x001C2FE4 File Offset: 0x001C11E4
		[DefaultValue(0)]
		[DisplayName("线形")]
		[MergableProperty(true)]
		[o_oo_oOo__(2.2)]
		[Category("外观")]
		public DashStyleEnum DashStyle
		{
			get
			{
				return this.oOO_o._O..DashStyle;
			}
			set
			{
				this.oOO_o._O..DashStyle = value;
			}
		}

		// Token: 0x04001BAD RID: 7085
		private LineControl <<EMPTY_NAME>>;
	}
}
