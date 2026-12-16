using System;
using System.Windows.Forms;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x020003D8 RID: 984
	internal class O0o0oOooOo_ : RadioButton, O_OoO
	{
		// Token: 0x06003ED1 RID: 16081 RVA: 0x001B29D8 File Offset: 0x001B0BD8
		public O0o0oOooOo_()
		{
			base.Click += this.OOOo.o0OO_.;
			base.Enter += this.OO__O_o.oO.;
			base.GotFocus += this.o0._o_oO00_.;
			this.o0.0o000o. = BooleanEnum.Default;
		}

		// Token: 0x06003ED2 RID: 16082 RVA: 0x001B2A28 File Offset: 0x001B0C28
		public BooleanEnum <<EMPTY_NAME>>()
		{
			return this.o0.0o000o.;
		}

		// Token: 0x06003ED3 RID: 16083 RVA: 0x001B2A30 File Offset: 0x001B0C30
		public void <<EMPTY_NAME>>(BooleanEnum A_0)
		{
			this.o0.0o000o. = A_0;
			this.o0.0o000o.();
		}

		// Token: 0x17000DAD RID: 3501
		// (get) Token: 0x06003ED4 RID: 16084 RVA: 0x001B2A3F File Offset: 0x001B0C3F
		// (set) Token: 0x06003ED5 RID: 16085 RVA: 0x001B2A4C File Offset: 0x001B0C4C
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

		// Token: 0x06003ED6 RID: 16086 RVA: 0x001B2A6C File Offset: 0x001B0C6C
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

		// Token: 0x06003ED7 RID: 16087 RVA: 0x001B2BCB File Offset: 0x001B0DCB
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			if (base.DataBindings.Count > 0)
			{
				base.DataBindings[0].WriteValue();
			}
		}

		// Token: 0x06003ED8 RID: 16088 RVA: 0x001B2BEC File Offset: 0x001B0DEC
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			this.o0.0o000o.();
		}

		// Token: 0x06003ED9 RID: 16089 RVA: 0x001B2BF4 File Offset: 0x001B0DF4
		public void <<EMPTY_NAME>>()
		{
			this.o0.0o000o.();
		}

		// Token: 0x06003EDA RID: 16090 RVA: 0x001B2BFC File Offset: 0x001B0DFC
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			this.o0.0o000o.();
		}

		// Token: 0x06003EDB RID: 16091 RVA: 0x001B2C04 File Offset: 0x001B0E04
		public bool <<EMPTY_NAME>>()
		{
			return this.o0.0o000o.;
		}

		// Token: 0x06003EDC RID: 16092 RVA: 0x001B2C0C File Offset: 0x001B0E0C
		public void <<EMPTY_NAME>>(bool A_0)
		{
			this.o0.0o000o. = A_0;
		}

		// Token: 0x04001981 RID: 6529
		private BooleanEnum <<EMPTY_NAME>>;

		// Token: 0x04001982 RID: 6530
		private bool <<EMPTY_NAME>>;
	}
}
