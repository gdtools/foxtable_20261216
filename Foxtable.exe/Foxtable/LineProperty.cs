using System;
using System.ComponentModel;
using System.Drawing;

namespace Foxtable
{
	// Token: 0x02000418 RID: 1048
	internal class LineProperty : ControlPropertyBase
	{
		// Token: 0x0600465B RID: 18011 RVA: 0x001F2C2C File Offset: 0x001F0E2C
		public LineProperty(ControlHolder A_0) : base(A_0)
		{
			this.oOO_o._O. = (LineControl)A_0.ChildControl;
		}

		// Token: 0x17000F28 RID: 3880
		// (get) Token: 0x0600465C RID: 18012 RVA: 0x001F2C46 File Offset: 0x001F0E46
		// (set) Token: 0x0600465D RID: 18013 RVA: 0x001F2C4E File Offset: 0x001F0E4E
		[Browsable(false)]
		[ooOO_0o__oO(true)]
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

		// Token: 0x17000F29 RID: 3881
		// (get) Token: 0x0600465E RID: 18014 RVA: 0x001F2C57 File Offset: 0x001F0E57
		// (set) Token: 0x0600465F RID: 18015 RVA: 0x001F2C5F File Offset: 0x001F0E5F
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

		// Token: 0x17000F2A RID: 3882
		// (get) Token: 0x06004660 RID: 18016 RVA: 0x001F2C68 File Offset: 0x001F0E68
		// (set) Token: 0x06004661 RID: 18017 RVA: 0x001F2C7A File Offset: 0x001F0E7A
		[Category("外观")]
		[MergableProperty(true)]
		[DisplayName("颜色")]
		[DefaultValue(-16777216)]
		[o_oo_oOo__(2.0)]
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

		// Token: 0x17000F2B RID: 3883
		// (get) Token: 0x06004662 RID: 18018 RVA: 0x001F2C8D File Offset: 0x001F0E8D
		// (set) Token: 0x06004663 RID: 18019 RVA: 0x001F2C9A File Offset: 0x001F0E9A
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

		// Token: 0x17000F2C RID: 3884
		// (get) Token: 0x06004664 RID: 18020 RVA: 0x001F2CA8 File Offset: 0x001F0EA8
		// (set) Token: 0x06004665 RID: 18021 RVA: 0x001F2CB5 File Offset: 0x001F0EB5
		[MergableProperty(true)]
		[DefaultValue(1)]
		[o_oo_oOo__(2.2)]
		[DisplayName("线宽")]
		[Category("外观")]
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

		// Token: 0x17000F2D RID: 3885
		// (get) Token: 0x06004666 RID: 18022 RVA: 0x001F2CC3 File Offset: 0x001F0EC3
		// (set) Token: 0x06004667 RID: 18023 RVA: 0x001F2CD0 File Offset: 0x001F0ED0
		[o_oo_oOo__(2.2)]
		[DisplayName("线形")]
		[Category("外观")]
		[MergableProperty(true)]
		[DefaultValue(0)]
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

		// Token: 0x04001C82 RID: 7298
		private LineControl <<EMPTY_NAME>>;
	}
}
