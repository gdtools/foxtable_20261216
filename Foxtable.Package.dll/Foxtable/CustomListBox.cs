using System;
using System.Data;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Foxtable.WinForm;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x020003D3 RID: 979
	internal class CustomListBox : System.Windows.Forms.ListBox
	{
		// Token: 0x06003E89 RID: 16009 RVA: 0x001B0FBC File Offset: 0x001AF1BC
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

		// Token: 0x17000D9D RID: 3485
		// (get) Token: 0x06003E8A RID: 16010 RVA: 0x001B104E File Offset: 0x001AF24E
		// (set) Token: 0x06003E8B RID: 16011 RVA: 0x001B1056 File Offset: 0x001AF256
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

		// Token: 0x17000D9E RID: 3486
		// (get) Token: 0x06003E8C RID: 16012 RVA: 0x001B1060 File Offset: 0x001AF260
		// (set) Token: 0x06003E8D RID: 16013 RVA: 0x001B1098 File Offset: 0x001AF298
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

		// Token: 0x06003E8E RID: 16014 RVA: 0x001B10E8 File Offset: 0x001AF2E8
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

		// Token: 0x06003E8F RID: 16015 RVA: 0x001B1219 File Offset: 0x001AF419
		protected virtual void <<EMPTY_NAME>>(ref Message A_0)
		{
			if ((A_0.Msg != 513 && A_0.Msg != 515) || this.O0OoOO_Oo__.oO.())
			{
				base.WndProc(ref A_0);
			}
		}

		// Token: 0x17000D9F RID: 3487
		// (get) Token: 0x06003E90 RID: 16016 RVA: 0x001B1244 File Offset: 0x001AF444
		// (set) Token: 0x06003E91 RID: 16017 RVA: 0x001B124C File Offset: 0x001AF44C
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

		// Token: 0x06003E92 RID: 16018 RVA: 0x001B127C File Offset: 0x001AF47C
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

		// Token: 0x06003E93 RID: 16019 RVA: 0x001B13C8 File Offset: 0x001AF5C8
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			this.ItemHeight = (int)Math.Ceiling((double)(this.Font.Size / 9f * 12f)) + this.ItemSpacing;
		}

		// Token: 0x04001965 RID: 6501
		private BooleanEnum <<EMPTY_NAME>>;

		// Token: 0x04001966 RID: 6502
		internal int <<EMPTY_NAME>>;

		// Token: 0x04001967 RID: 6503
		private StringFormat <<EMPTY_NAME>>;

		// Token: 0x04001968 RID: 6504
		internal Foxtable.WinForm.Form <<EMPTY_NAME>>;
	}
}
