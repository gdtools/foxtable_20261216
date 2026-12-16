using System;
using System.Windows.Forms;
using C1.Win.C1Input;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x020003D7 RID: 983
	internal class CustomCheckBox : C1CheckBox, O_OoO
	{
		// Token: 0x06004022 RID: 16418 RVA: 0x001D32C4 File Offset: 0x001D14C4
		internal CustomCheckBox()
		{
			base.Click += this.O0_o__0O0Oo.O.;
			base.Enter += this.oo.o0O0__.;
			base.GotFocus += this.o_0.__oOoo_o_O.;
			this.ooOO00_0.0_O_. = BooleanEnum.Default;
			base.VisualStyle = VisualStyle.Custom;
			Main.O0.oOO00..o_._OO.(new object[]
			{
				this
			});
		}

		// Token: 0x17000D93 RID: 3475
		// (get) Token: 0x06004023 RID: 16419 RVA: 0x001D332F File Offset: 0x001D152F
		// (set) Token: 0x06004024 RID: 16420 RVA: 0x001D3337 File Offset: 0x001D1537
		public BooleanEnum ReadOnly
		{
			get
			{
				return this.ooOO00_0.0_O_.;
			}
			set
			{
				this.ooOO00_0.0_O_. = value;
				this.o_0.__oOoo_o_O.();
			}
		}

		// Token: 0x17000D94 RID: 3476
		// (get) Token: 0x06004025 RID: 16421 RVA: 0x001D3346 File Offset: 0x001D1546
		// (set) Token: 0x06004026 RID: 16422 RVA: 0x001D3353 File Offset: 0x001D1553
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

		// Token: 0x06004027 RID: 16423 RVA: 0x001D3374 File Offset: 0x001D1574
		internal void <<EMPTY_NAME>>()
		{
			switch (this.ReadOnly)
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

		// Token: 0x06004028 RID: 16424 RVA: 0x001D34D3 File Offset: 0x001D16D3
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			if (base.DataBindings.Count > 0)
			{
				base.DataBindings[0].WriteValue();
			}
		}

		// Token: 0x06004029 RID: 16425 RVA: 0x001D34F4 File Offset: 0x001D16F4
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			this.o_0.__oOoo_o_O.();
		}

		// Token: 0x0600402A RID: 16426 RVA: 0x001D34FC File Offset: 0x001D16FC
		public void <<EMPTY_NAME>>()
		{
			this.o_0.__oOoo_o_O.();
		}

		// Token: 0x0600402B RID: 16427 RVA: 0x001D3504 File Offset: 0x001D1704
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			this.o_0.__oOoo_o_O.();
		}

		// Token: 0x17000D95 RID: 3477
		// (get) Token: 0x0600402C RID: 16428 RVA: 0x001D350C File Offset: 0x001D170C
		// (set) Token: 0x0600402D RID: 16429 RVA: 0x001D3514 File Offset: 0x001D1714
		public bool isWritingValue
		{
			get
			{
				return this.ooOO00_0.0_O_.;
			}
			set
			{
				this.ooOO00_0.0_O_. = value;
			}
		}

		// Token: 0x040019FE RID: 6654
		private BooleanEnum <<EMPTY_NAME>>;

		// Token: 0x040019FF RID: 6655
		private bool <<EMPTY_NAME>>;
	}
}
