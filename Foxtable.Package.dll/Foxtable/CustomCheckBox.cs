using System;
using System.Windows.Forms;
using C1.Win.C1Input;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x020003C7 RID: 967
	internal class CustomCheckBox : C1CheckBox, O_OoO
	{
		// Token: 0x06003DB5 RID: 15797 RVA: 0x001AD920 File Offset: 0x001ABB20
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

		// Token: 0x17000D8E RID: 3470
		// (get) Token: 0x06003DB6 RID: 15798 RVA: 0x001AD98B File Offset: 0x001ABB8B
		// (set) Token: 0x06003DB7 RID: 15799 RVA: 0x001AD993 File Offset: 0x001ABB93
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

		// Token: 0x17000D8F RID: 3471
		// (get) Token: 0x06003DB8 RID: 15800 RVA: 0x001AD9A2 File Offset: 0x001ABBA2
		// (set) Token: 0x06003DB9 RID: 15801 RVA: 0x001AD9AF File Offset: 0x001ABBAF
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

		// Token: 0x06003DBA RID: 15802 RVA: 0x001AD9D0 File Offset: 0x001ABBD0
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

		// Token: 0x06003DBB RID: 15803 RVA: 0x001ADB2F File Offset: 0x001ABD2F
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			if (base.DataBindings.Count > 0)
			{
				base.DataBindings[0].WriteValue();
			}
		}

		// Token: 0x06003DBC RID: 15804 RVA: 0x001ADB50 File Offset: 0x001ABD50
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			this.o_0.__oOoo_o_O.();
		}

		// Token: 0x06003DBD RID: 15805 RVA: 0x001ADB58 File Offset: 0x001ABD58
		public void <<EMPTY_NAME>>()
		{
			this.o_0.__oOoo_o_O.();
		}

		// Token: 0x06003DBE RID: 15806 RVA: 0x001ADB60 File Offset: 0x001ABD60
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			this.o_0.__oOoo_o_O.();
		}

		// Token: 0x17000D90 RID: 3472
		// (get) Token: 0x06003DBF RID: 15807 RVA: 0x001ADB68 File Offset: 0x001ABD68
		// (set) Token: 0x06003DC0 RID: 15808 RVA: 0x001ADB70 File Offset: 0x001ABD70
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

		// Token: 0x0400192E RID: 6446
		private BooleanEnum <<EMPTY_NAME>>;

		// Token: 0x0400192F RID: 6447
		private bool <<EMPTY_NAME>>;
	}
}
