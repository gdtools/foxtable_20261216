using System;
using System.Windows.Forms;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x020003E8 RID: 1000
	internal class O0o0oOooOo_ : RadioButton, O_OoO
	{
		// Token: 0x0600413E RID: 16702 RVA: 0x001D7F64 File Offset: 0x001D6164
		public O0o0oOooOo_()
		{
			base.Click += this.OOOo.o0OO_.;
			base.Enter += this.OO__O_o.oO.;
			base.GotFocus += this.o0._o_oO00_.;
			this.o0.0o000o. = BooleanEnum.Default;
		}

		// Token: 0x0600413F RID: 16703 RVA: 0x001D7FB4 File Offset: 0x001D61B4
		public BooleanEnum <<EMPTY_NAME>>()
		{
			return this.o0.0o000o.;
		}

		// Token: 0x06004140 RID: 16704 RVA: 0x001D7FBC File Offset: 0x001D61BC
		public void <<EMPTY_NAME>>(BooleanEnum A_0)
		{
			this.o0.0o000o. = A_0;
			this.o0.0o000o.();
		}

		// Token: 0x17000DB2 RID: 3506
		// (get) Token: 0x06004141 RID: 16705 RVA: 0x001D7FCB File Offset: 0x001D61CB
		// (set) Token: 0x06004142 RID: 16706 RVA: 0x001D7FD8 File Offset: 0x001D61D8
		public new object Checked
		{
			get
			{
				return base.Checked;
			}
			set
			{
				if (value == DBNull.Value)
				{
					value = false;
				}
				base.Checked = Conversions.ToBoolean(value);
			}
		}

		// Token: 0x06004143 RID: 16707 RVA: 0x001D7FF8 File Offset: 0x001D61F8
		internal void <<EMPTY_NAME>>()
		{
			switch (this.o0.0o000o.())
			{
			case BooleanEnum.Default:
				if (base.DataBindings.Count == 0)
				{
					base.AutoCheck = true;
					return;
				}
				if (base.DataBindings.Count > 0)
				{
					BindingMemberInfo bindingMemberInfo = base.DataBindings[0].BindingMemberInfo;
					if (base.DataBindings[0].DataSource is OOOoO__0_o0)
					{
						string text = ((OOOoO__0_o0)base.DataBindings[0].DataSource).oo0O.oo_O0__O.();
						if (OO_00oOO.Tables.get_Contains(text) && OO_00oOO.Tables[text].Cols.Contains(bindingMemberInfo.BindingField))
						{
							if (!OO_00oOO.Tables[text].AllowEdit)
							{
								base.AutoCheck = false;
							}
							else if (!OO_00oOO.Tables[text].Cols[bindingMemberInfo.BindingField].AllowEdit)
							{
								base.AutoCheck = false;
							}
							else if (OO_00oOO.Tables[text].Current != null && OO_00oOO.Tables[text].Current.Locked)
							{
								base.AutoCheck = false;
							}
							else
							{
								base.AutoCheck = true;
							}
						}
						bindingMemberInfo = default(BindingMemberInfo);
						return;
					}
				}
				break;
			case BooleanEnum.True:
				base.AutoCheck = false;
				return;
			case BooleanEnum.False:
				base.AutoCheck = true;
				break;
			default:
				return;
			}
		}

		// Token: 0x06004144 RID: 16708 RVA: 0x001D8157 File Offset: 0x001D6357
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			if (base.DataBindings.Count > 0)
			{
				base.DataBindings[0].WriteValue();
			}
		}

		// Token: 0x06004145 RID: 16709 RVA: 0x001D8178 File Offset: 0x001D6378
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			this.o0.0o000o.();
		}

		// Token: 0x06004146 RID: 16710 RVA: 0x001D8180 File Offset: 0x001D6380
		public void <<EMPTY_NAME>>()
		{
			this.o0.0o000o.();
		}

		// Token: 0x06004147 RID: 16711 RVA: 0x001D8188 File Offset: 0x001D6388
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			this.o0.0o000o.();
		}

		// Token: 0x06004148 RID: 16712 RVA: 0x001D8190 File Offset: 0x001D6390
		public bool <<EMPTY_NAME>>()
		{
			return this.o0.0o000o.;
		}

		// Token: 0x06004149 RID: 16713 RVA: 0x001D8198 File Offset: 0x001D6398
		public void <<EMPTY_NAME>>(bool A_0)
		{
			this.o0.0o000o. = A_0;
		}

		// Token: 0x04001A51 RID: 6737
		private BooleanEnum <<EMPTY_NAME>>;

		// Token: 0x04001A52 RID: 6738
		private bool <<EMPTY_NAME>>;
	}
}
