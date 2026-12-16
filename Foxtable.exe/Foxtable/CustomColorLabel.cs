using System;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;

namespace Foxtable
{
	// Token: 0x020003DD RID: 989
	internal class CustomColorLabel : Label
	{
		// Token: 0x06004087 RID: 16519 RVA: 0x001D466C File Offset: 0x001D286C
		public CustomColorLabel()
		{
			base.DoubleClick += this.O_O__0._0oo_.;
			this.AutoSize = false;
			this.Text = "";
			this.BackColor = Color.Red;
			this.BorderStyle = BorderStyle.Fixed3D;
		}

		// Token: 0x17000D9C RID: 3484
		// (get) Token: 0x06004088 RID: 16520 RVA: 0x001D46AA File Offset: 0x001D28AA
		// (set) Token: 0x06004089 RID: 16521 RVA: 0x001D46B4 File Offset: 0x001D28B4
		public object Value
		{
			get
			{
				return this.O_O__0._0oo_.;
			}
			set
			{
				this.O_O__0._0oo_. = RuntimeHelpers.GetObjectValue(value);
				int argb;
				if (value == DBNull.Value || value == null)
				{
					if (this.BackColor != Color.Empty)
					{
						this.BackColor = Color.Empty;
						return;
					}
				}
				else if (int.TryParse(value.ToString(), out argb))
				{
					if (this.BackColor != Color.FromArgb(argb))
					{
						this.BackColor = Color.FromArgb(argb);
						return;
					}
				}
				else if (this.BackColor != Color.Empty)
				{
					this.BackColor = Color.Empty;
				}
			}
		}

		// Token: 0x0600408A RID: 16522 RVA: 0x001D4744 File Offset: 0x001D2944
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

		// Token: 0x17000D9D RID: 3485
		// (get) Token: 0x0600408B RID: 16523 RVA: 0x001D4875 File Offset: 0x001D2A75
		// (set) Token: 0x0600408C RID: 16524 RVA: 0x001D487D File Offset: 0x001D2A7D
		public BooleanEnum ReadOnly
		{
			get
			{
				return this.O_O__0._0oo_.;
			}
			set
			{
				this.O_O__0._0oo_. = value;
			}
		}

		// Token: 0x0600408D RID: 16525 RVA: 0x001D4888 File Offset: 0x001D2A88
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			ColorDialog colorDialog = new ColorDialog();
			colorDialog.Color = this.BackColor;
			colorDialog.AnyColor = true;
			if (colorDialog.ShowDialog() == DialogResult.OK)
			{
				this.Value = colorDialog.Color.ToArgb();
				if (base.DataBindings.Count > 0)
				{
					base.DataBindings[0].WriteValue();
				}
				this.O_O__0._0oo_. = RuntimeHelpers.GetObjectValue(this.Value);
			}
		}

		// Token: 0x0600408E RID: 16526 RVA: 0x001D4900 File Offset: 0x001D2B00
		protected virtual void <<EMPTY_NAME>>(ref Message A_0)
		{
			if ((A_0.Msg != 513 && A_0.Msg != 515) || this.O_O__0._0oo_.())
			{
				base.WndProc(ref A_0);
			}
		}

		// Token: 0x04001A11 RID: 6673
		private BooleanEnum <<EMPTY_NAME>>;

		// Token: 0x04001A12 RID: 6674
		private object <<EMPTY_NAME>>;
	}
}
