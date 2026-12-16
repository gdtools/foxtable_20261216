using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using C1.Win.C1Input;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x0200013C RID: 316
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class o_O00O____o0_ : C1ColorPicker, O_OoO
	{
		// Token: 0x06000F42 RID: 3906 RVA: 0x000681F0 File Offset: 0x000663F0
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

		// Token: 0x06000F43 RID: 3907 RVA: 0x000682B4 File Offset: 0x000664B4
		public BooleanEnum <<EMPTY_NAME>>()
		{
			return this.o0OoO0O0.O0__0.;
		}

		// Token: 0x06000F44 RID: 3908 RVA: 0x000682BC File Offset: 0x000664BC
		public void <<EMPTY_NAME>>(BooleanEnum A_0)
		{
			this.o0OoO0O0.O0__0. = A_0;
			oooO0.O_0.Oo_00.(this, this.o._0_0.());
			base.ReadOnly = base.ReadOnly;
		}

		// Token: 0x06000F45 RID: 3909 RVA: 0x000682DD File Offset: 0x000664DD
		public void <<EMPTY_NAME>>()
		{
			oooO0.O_0.Oo_00.(this, this.o._0_0.());
			base.ReadOnly = base.ReadOnly;
		}

		// Token: 0x06000F46 RID: 3910 RVA: 0x000682F7 File Offset: 0x000664F7
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			base.Value = base.Color;
		}

		// Token: 0x06000F47 RID: 3911 RVA: 0x0006830A File Offset: 0x0006650A
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			oooO0.O_0.Oo_00.(this, this.o._0_0.());
			base.ReadOnly = base.ReadOnly;
		}

		// Token: 0x06000F48 RID: 3912 RVA: 0x00068324 File Offset: 0x00066524
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			oooO0.O_0.Oo_00.(this, this.o._0_0.());
			base.ReadOnly = base.ReadOnly;
		}

		// Token: 0x170002B6 RID: 694
		// (get) Token: 0x06000F49 RID: 3913 RVA: 0x00068340 File Offset: 0x00066540
		// (set) Token: 0x06000F4A RID: 3914 RVA: 0x00068360 File Offset: 0x00066560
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

		// Token: 0x06000F4B RID: 3915 RVA: 0x000683D0 File Offset: 0x000665D0
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			if (Operators.CompareString(this.Text, "", true) == 0)
			{
				base.Value = Color.Transparent;
			}
		}

		// Token: 0x06000F4C RID: 3916 RVA: 0x000683F5 File Offset: 0x000665F5
		public bool <<EMPTY_NAME>>()
		{
			return this.o0OoO0O0.O0__0.;
		}

		// Token: 0x06000F4D RID: 3917 RVA: 0x000683FD File Offset: 0x000665FD
		public void <<EMPTY_NAME>>(bool A_0)
		{
			this.o0OoO0O0.O0__0. = A_0;
		}

		// Token: 0x040005DF RID: 1503
		private BooleanEnum <<EMPTY_NAME>>;

		// Token: 0x040005E0 RID: 1504
		private bool <<EMPTY_NAME>>;
	}
}
