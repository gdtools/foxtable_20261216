using System;
using System.Data;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Foxtable.WinForm;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x020003E3 RID: 995
	internal class CustomListBox : System.Windows.Forms.ListBox
	{
		// Token: 0x060040F6 RID: 16630 RVA: 0x001D6548 File Offset: 0x001D4748
		public CustomListBox()
		{
			base.DrawItem += this.O0OoOO_Oo__.oO.;
			base.FontChanged += this.O0OoOO_Oo__.oO.;
			this.o_O.OoO_. = BooleanEnum.Default;
			this.O0OoOO_Oo__.oO. = 3;
			this.o_O.OoO_. = new StringFormat();
			base.IntegralHeight = false;
			this.DrawMode = DrawMode.OwnerDrawFixed;
			this.o_O.OoO_..LineAlignment = StringAlignment.Center;
			this.o_O.OoO_..Alignment = StringAlignment.Near;
			this.o_O.OoO_..FormatFlags = (this.o_O.OoO_..FormatFlags | StringFormatFlags.NoWrap);
		}

		// Token: 0x17000DA2 RID: 3490
		// (get) Token: 0x060040F7 RID: 16631 RVA: 0x001D65DA File Offset: 0x001D47DA
		// (set) Token: 0x060040F8 RID: 16632 RVA: 0x001D65E2 File Offset: 0x001D47E2
		public BooleanEnum ReadOnly
		{
			get
			{
				return this.o_O.OoO_.;
			}
			set
			{
				this.o_O.OoO_. = value;
			}
		}

		// Token: 0x17000DA3 RID: 3491
		// (get) Token: 0x060040F9 RID: 16633 RVA: 0x001D65EC File Offset: 0x001D47EC
		// (set) Token: 0x060040FA RID: 16634 RVA: 0x001D6624 File Offset: 0x001D4824
		public object Value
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

		// Token: 0x060040FB RID: 16635 RVA: 0x001D6674 File Offset: 0x001D4874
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

		// Token: 0x060040FC RID: 16636 RVA: 0x001D67A5 File Offset: 0x001D49A5
		protected virtual void <<EMPTY_NAME>>(ref Message A_0)
		{
			if ((A_0.Msg != 513 && A_0.Msg != 515) || this.O0OoOO_Oo__.oO.())
			{
				base.WndProc(ref A_0);
			}
		}

		// Token: 0x17000DA4 RID: 3492
		// (get) Token: 0x060040FD RID: 16637 RVA: 0x001D67D0 File Offset: 0x001D49D0
		// (set) Token: 0x060040FE RID: 16638 RVA: 0x001D67D8 File Offset: 0x001D49D8
		internal int ItemSpacing
		{
			get
			{
				return this.O0OoOO_Oo__.oO.;
			}
			set
			{
				this.O0OoOO_Oo__.oO. = value;
				this.ItemHeight = (int)Math.Ceiling((double)(this.Font.Size / 9f * 12f)) + value;
			}
		}

		// Token: 0x060040FF RID: 16639 RVA: 0x001D6808 File Offset: 0x001D4A08
		private void <<EMPTY_NAME>>(object A_0, DrawItemEventArgs A_1)
		{
			if (A_1.Index >= 0)
			{
				A_1.DrawBackground();
				A_1.DrawFocusRectangle();
				string s;
				if (base.DataSource != null)
				{
					ListItemFormatEventArgs listItemFormatEventArgs = new ListItemFormatEventArgs(this, this.o_O.OoO_., (DataRowView)base.Items[A_1.Index]);
					string a_ = "ListItemFormat_" + Conversions.ToString(base.Tag);
					O00O0_oo_.OOoo0_00.O0o_O.(this.o_O.OoO_..O0_o_O.oOo., a_, new object[]
					{
						listItemFormatEventArgs
					}, false, this.o_O.OoO_..mmname + "," + base.Name, false);
					if (Operators.CompareString(listItemFormatEventArgs.Text, "", true) > 0)
					{
						s = listItemFormatEventArgs.Text;
					}
					else
					{
						DataRowView dataRowView = (DataRowView)base.Items[A_1.Index];
						if (Operators.CompareString(base.DisplayMember, "", true) > 0)
						{
							s = dataRowView[base.DisplayMember].ToString();
						}
						else
						{
							s = dataRowView.ToString();
						}
					}
				}
				else
				{
					s = base.Items[A_1.Index].ToString();
				}
				A_1.Graphics.DrawString(s, A_1.Font, new SolidBrush(A_1.ForeColor), A_1.Bounds, this.o_O.OoO_.);
			}
		}

		// Token: 0x06004100 RID: 16640 RVA: 0x001D6954 File Offset: 0x001D4B54
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			this.ItemHeight = (int)Math.Ceiling((double)(this.Font.Size / 9f * 12f)) + this.ItemSpacing;
		}

		// Token: 0x04001A35 RID: 6709
		private BooleanEnum <<EMPTY_NAME>>;

		// Token: 0x04001A36 RID: 6710
		internal int <<EMPTY_NAME>>;

		// Token: 0x04001A37 RID: 6711
		private StringFormat <<EMPTY_NAME>>;

		// Token: 0x04001A38 RID: 6712
		internal Foxtable.WinForm.Form <<EMPTY_NAME>>;
	}
}
