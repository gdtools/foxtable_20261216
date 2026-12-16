using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x020003DC RID: 988
	internal class CustomCheckedListBox : CheckedListBox
	{
		// Token: 0x06004079 RID: 16505 RVA: 0x001D4128 File Offset: 0x001D2328
		public CustomCheckedListBox()
		{
			base.ItemCheck += this.o._O0o0.;
			base.MouseDown += this.o._O0o0.;
			base.SelectedIndexChanged += this.o._O0o0.;
			this.o_.__O0000_0. = BooleanEnum.Default;
			this.o_.__O0000_0. = ",";
			this.O_O__0._0oo_. = new List<string>();
		}

		// Token: 0x17000D98 RID: 3480
		// (get) Token: 0x0600407A RID: 16506 RVA: 0x001D418E File Offset: 0x001D238E
		// (set) Token: 0x0600407B RID: 16507 RVA: 0x001D4196 File Offset: 0x001D2396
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

		// Token: 0x17000D99 RID: 3481
		// (get) Token: 0x0600407C RID: 16508 RVA: 0x001D419F File Offset: 0x001D239F
		// (set) Token: 0x0600407D RID: 16509 RVA: 0x001D41A7 File Offset: 0x001D23A7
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

		// Token: 0x17000D9A RID: 3482
		// (get) Token: 0x0600407E RID: 16510 RVA: 0x001D41BB File Offset: 0x001D23BB
		// (set) Token: 0x0600407F RID: 16511 RVA: 0x001D41E0 File Offset: 0x001D23E0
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

		// Token: 0x17000D9B RID: 3483
		// (get) Token: 0x06004080 RID: 16512 RVA: 0x001D4340 File Offset: 0x001D2540
		// (set) Token: 0x06004081 RID: 16513 RVA: 0x001D4378 File Offset: 0x001D2578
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

		// Token: 0x06004082 RID: 16514 RVA: 0x001D43C8 File Offset: 0x001D25C8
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

		// Token: 0x06004083 RID: 16515 RVA: 0x001D44F9 File Offset: 0x001D26F9
		protected virtual void <<EMPTY_NAME>>(ref Message A_0)
		{
			if ((A_0.Msg != 513 && A_0.Msg != 515) || this.o._O0o0.())
			{
				base.WndProc(ref A_0);
			}
		}

		// Token: 0x06004084 RID: 16516 RVA: 0x001D4524 File Offset: 0x001D2724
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

		// Token: 0x06004085 RID: 16517 RVA: 0x001D45C8 File Offset: 0x001D27C8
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

		// Token: 0x06004086 RID: 16518 RVA: 0x001D465E File Offset: 0x001D285E
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			this.o_.__O0000_0. = this.SelectedIndex;
		}

		// Token: 0x04001A0D RID: 6669
		private BooleanEnum <<EMPTY_NAME>>;

		// Token: 0x04001A0E RID: 6670
		private string <<EMPTY_NAME>>;

		// Token: 0x04001A0F RID: 6671
		private List<string> <<EMPTY_NAME>>;

		// Token: 0x04001A10 RID: 6672
		private int <<EMPTY_NAME>>;
	}
}
