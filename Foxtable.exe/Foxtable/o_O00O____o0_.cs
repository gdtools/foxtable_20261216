using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using C1.Win.C1Input;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x02000149 RID: 329
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class o_O00O____o0_ : C1ColorPicker, O_OoO
	{
		// Token: 0x06001048 RID: 4168 RVA: 0x0007D624 File Offset: 0x0007B824
		internal o_O00O____o0_()
		{
			base.ColorChanged += this.o_._ooo0____.;
			base.Enter += this.oO0OO.oO0.;
			base.GotFocus += this.oOo00o.0O.;
			base.TextChanged += this.o._0_0.;
			this.o0OoO0O0.O0__0. = BooleanEnum.Default;
			base.VisualStyle = VisualStyle.Custom;
			Main.O0.oOO00..o_._OO.(new object[]
			{
				this
			});
			base.EmptyAsNull = true;
			base.MaskInfo.EmptyAsNull = true;
			base.ErrorInfo.ShowErrorMessage = false;
			base.AutoSize = false;
			base.VerticalAlign = VerticalAlignEnum.Middle;
			base.Padding = new Padding(1, 2, 1, 1);
			base.Color = Color.Empty;
		}

		// Token: 0x06001049 RID: 4169 RVA: 0x0007D6E8 File Offset: 0x0007B8E8
		public BooleanEnum <<EMPTY_NAME>>()
		{
			return this.o0OoO0O0.O0__0.;
		}

		// Token: 0x0600104A RID: 4170 RVA: 0x0007D6F0 File Offset: 0x0007B8F0
		public void <<EMPTY_NAME>>(BooleanEnum A_0)
		{
			this.o0OoO0O0.O0__0. = A_0;
			oooO0.O_0.Oo_00.(this, this.o._0_0.());
			base.ReadOnly = base.ReadOnly;
		}

		// Token: 0x0600104B RID: 4171 RVA: 0x0007D711 File Offset: 0x0007B911
		public void <<EMPTY_NAME>>()
		{
			oooO0.O_0.Oo_00.(this, this.o._0_0.());
			base.ReadOnly = base.ReadOnly;
		}

		// Token: 0x0600104C RID: 4172 RVA: 0x0007D72B File Offset: 0x0007B92B
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			base.Value = base.Color;
		}

		// Token: 0x0600104D RID: 4173 RVA: 0x0007D73E File Offset: 0x0007B93E
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			oooO0.O_0.Oo_00.(this, this.o._0_0.());
			base.ReadOnly = base.ReadOnly;
		}

		// Token: 0x0600104E RID: 4174 RVA: 0x0007D758 File Offset: 0x0007B958
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			oooO0.O_0.Oo_00.(this, this.o._0_0.());
			base.ReadOnly = base.ReadOnly;
		}

		// Token: 0x170002B7 RID: 695
		// (get) Token: 0x0600104F RID: 4175 RVA: 0x0007D774 File Offset: 0x0007B974
		// (set) Token: 0x06001050 RID: 4176 RVA: 0x0007D794 File Offset: 0x0007B994
		public object Value2
		{
			get
			{
				return base.Color.ToArgb();
			}
			set
			{
				if (value == DBNull.Value || value == null)
				{
					base.Color = Color.Empty;
					return;
				}
				int argb;
				if (int.TryParse(value.ToString(), out argb))
				{
					if (base.Color != Color.FromArgb(argb))
					{
						base.Color = Color.FromArgb(argb);
						return;
					}
				}
				else if (base.Color != Color.Empty)
				{
					base.Color = Color.Empty;
				}
			}
		}

		// Token: 0x06001051 RID: 4177 RVA: 0x0007D804 File Offset: 0x0007BA04
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			if (Operators.CompareString(this.Text, "", true) == 0)
			{
				base.Value = Color.Transparent;
			}
		}

		// Token: 0x06001052 RID: 4178 RVA: 0x0007D829 File Offset: 0x0007BA29
		public bool <<EMPTY_NAME>>()
		{
			return this.o0OoO0O0.O0__0.;
		}

		// Token: 0x06001053 RID: 4179 RVA: 0x0007D831 File Offset: 0x0007BA31
		public void <<EMPTY_NAME>>(bool A_0)
		{
			this.o0OoO0O0.O0__0. = A_0;
		}

		// Token: 0x04000653 RID: 1619
		private BooleanEnum <<EMPTY_NAME>>;

		// Token: 0x04000654 RID: 1620
		private bool <<EMPTY_NAME>>;
	}
}
