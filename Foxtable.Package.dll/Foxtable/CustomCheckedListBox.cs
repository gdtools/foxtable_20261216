using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x020003CC RID: 972
	internal class CustomCheckedListBox : CheckedListBox
	{
		// Token: 0x06003E0C RID: 15884 RVA: 0x001AE784 File Offset: 0x001AC984
		public CustomCheckedListBox()
		{
			base.ItemCheck += this.o._O0o0.;
			base.MouseDown += this.o._O0o0.;
			base.SelectedIndexChanged += this.o._O0o0.;
			this.o_.__O0000_0. = BooleanEnum.Default;
			this.o_.__O0000_0. = ",";
			this.O_O__0._0oo_. = new List<string>();
		}

		// Token: 0x17000D93 RID: 3475
		// (get) Token: 0x06003E0D RID: 15885 RVA: 0x001AE7EA File Offset: 0x001AC9EA
		// (set) Token: 0x06003E0E RID: 15886 RVA: 0x001AE7F2 File Offset: 0x001AC9F2
		internal BooleanEnum ReadOnly
		{
			get
			{
				return this.o_.__O0000_0.;
			}
			set
			{
				this.o_.__O0000_0. = value;
			}
		}

		// Token: 0x17000D94 RID: 3476
		// (get) Token: 0x06003E0F RID: 15887 RVA: 0x001AE7FB File Offset: 0x001AC9FB
		// (set) Token: 0x06003E10 RID: 15888 RVA: 0x001AE803 File Offset: 0x001ACA03
		public string Separator
		{
			get
			{
				return this.o_.__O0000_0.;
			}
			set
			{
				this.o_.__O0000_0. = Conversions.ToString(value[0]);
			}
		}

		// Token: 0x17000D95 RID: 3477
		// (get) Token: 0x06003E11 RID: 15889 RVA: 0x001AE817 File Offset: 0x001ACA17
		// (set) Token: 0x06003E12 RID: 15890 RVA: 0x001AE83C File Offset: 0x001ACA3C
		public string Value
		{
			get
			{
				return string.Join(Conversions.ToString(this.Separator[0]), this.O_O__0._0oo_..ToArray());
			}
			set
			{
				this.O_O__0._0oo_..Clear();
				int num = base.Items.Count - 1;
				for (int i = 0; i <= num; i++)
				{
					base.SetItemChecked(i, false);
				}
				if (Operators.CompareString(value, "", true) > 0)
				{
					List<string> list = new List<string>();
					DataView dataView = null;
					if (base.DataSource != null)
					{
						dataView = (DataView)base.DataSource;
					}
					list.AddRange(value.Split(new char[]
					{
						this.Separator[0]
					}));
					try
					{
						foreach (string right in list)
						{
							if (dataView == null)
							{
								int num2 = base.Items.Count - 1;
								for (int j = 0; j <= num2; j++)
								{
									if (Operators.CompareString(base.Items[j].ToString(), right, true) == 0)
									{
										base.SetItemChecked(j, true);
										break;
									}
								}
							}
							else
							{
								int num3 = dataView.Count - 1;
								for (int k = 0; k <= num3; k++)
								{
									if (Operators.CompareString(dataView[k][base.ValueMember].ToString(), right, true) == 0)
									{
										base.SetItemChecked(k, true);
										break;
									}
								}
							}
						}
					}
					finally
					{
						List<string>.Enumerator enumerator;
						((IDisposable)enumerator).Dispose();
					}
				}
			}
		}

		// Token: 0x17000D96 RID: 3478
		// (get) Token: 0x06003E13 RID: 15891 RVA: 0x001AE99C File Offset: 0x001ACB9C
		// (set) Token: 0x06003E14 RID: 15892 RVA: 0x001AE9D4 File Offset: 0x001ACBD4
		public object SelectedValue2
		{
			get
			{
				object result;
				if (this.SelectedIndex == -1)
				{
					result = null;
				}
				else if (base.DataSource == null)
				{
					result = base.SelectedItem.ToString();
				}
				else
				{
					result = base.SelectedValue;
				}
				return result;
			}
			set
			{
				if (value == null)
				{
					this.SelectedIndex = -1;
					return;
				}
				if (base.DataSource == null)
				{
					this.SelectedIndex = base.FindStringExact(value.ToString());
					return;
				}
				this.SelectedIndex = ((DataView)base.DataSource).Find(RuntimeHelpers.GetObjectValue(value));
			}
		}

		// Token: 0x06003E15 RID: 15893 RVA: 0x001AEA24 File Offset: 0x001ACC24
		private bool <<EMPTY_NAME>>()
		{
			bool result;
			switch (this.ReadOnly)
			{
			case BooleanEnum.Default:
				if (base.DataBindings.Count == 0)
				{
					result = true;
				}
				else if (base.DataBindings.Count > 0)
				{
					BindingMemberInfo bindingMemberInfo = base.DataBindings[0].BindingMemberInfo;
					if (!(base.DataBindings[0].DataSource is OOOoO__0_o0))
					{
						result = true;
					}
					else
					{
						string text = ((OOOoO__0_o0)base.DataBindings[0].DataSource).oo0O.oo_O0__O.();
						if (OO_00oOO.Tables.get_Contains(text) && OO_00oOO.Tables[text].Cols.Contains(bindingMemberInfo.BindingField))
						{
							result = (OO_00oOO.Tables[text].Cols[bindingMemberInfo.BindingField].AllowEdit && (OO_00oOO.Tables[text].Current == null || !OO_00oOO.Tables[text].Current.Locked));
						}
						else
						{
							bindingMemberInfo = default(BindingMemberInfo);
						}
					}
				}
				break;
			case BooleanEnum.True:
				result = false;
				break;
			case BooleanEnum.False:
				result = true;
				break;
			}
			return result;
		}

		// Token: 0x06003E16 RID: 15894 RVA: 0x001AEB55 File Offset: 0x001ACD55
		protected virtual void <<EMPTY_NAME>>(ref Message A_0)
		{
			if ((A_0.Msg != 513 && A_0.Msg != 515) || this.o._O0o0.())
			{
				base.WndProc(ref A_0);
			}
		}

		// Token: 0x06003E17 RID: 15895 RVA: 0x001AEB80 File Offset: 0x001ACD80
		private void <<EMPTY_NAME>>(object A_0, ItemCheckEventArgs A_1)
		{
			string text = null;
			if (base.DataSource == null)
			{
				text = base.Items[A_1.Index].ToString();
			}
			else if (base.ValueMember != null)
			{
				text = ((DataRowView)base.Items[A_1.Index])[base.ValueMember].ToString();
			}
			if (text != null)
			{
				if (A_1.NewValue == CheckState.Checked)
				{
					if (!this.O_O__0._0oo_..Contains(text))
					{
						this.O_O__0._0oo_..Add(text);
						return;
					}
				}
				else if (this.O_O__0._0oo_..Contains(text))
				{
					this.O_O__0._0oo_..Remove(text);
				}
			}
		}

		// Token: 0x06003E18 RID: 15896 RVA: 0x001AEC24 File Offset: 0x001ACE24
		private void <<EMPTY_NAME>>(object A_0, MouseEventArgs A_1)
		{
			if (A_1.Button == MouseButtons.Left && this.SelectedIndex >= 0 && !base.CheckOnClick && this.SelectedIndex != this.o_.__O0000_0.)
			{
				this.o_.__O0000_0. = this.SelectedIndex;
				Point pt = base.PointToClient(Control.MousePosition);
				Rectangle itemRectangle = base.GetItemRectangle(this.SelectedIndex);
				if (itemRectangle.Contains(pt) && pt.X < itemRectangle.X + 16)
				{
					base.SetItemChecked(this.SelectedIndex, !base.GetItemChecked(this.SelectedIndex));
				}
			}
		}

		// Token: 0x06003E19 RID: 15897 RVA: 0x001AECBA File Offset: 0x001ACEBA
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			this.o_.__O0000_0. = this.SelectedIndex;
		}

		// Token: 0x0400193D RID: 6461
		private BooleanEnum <<EMPTY_NAME>>;

		// Token: 0x0400193E RID: 6462
		private string <<EMPTY_NAME>>;

		// Token: 0x0400193F RID: 6463
		private List<string> <<EMPTY_NAME>>;

		// Token: 0x04001940 RID: 6464
		private int <<EMPTY_NAME>>;
	}
}
