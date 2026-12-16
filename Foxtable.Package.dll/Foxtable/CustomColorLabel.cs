using System;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;

namespace Foxtable
{
	// Token: 0x020003CD RID: 973
	internal class CustomColorLabel : Label
	{
		// Token: 0x06003E1A RID: 15898 RVA: 0x001AECC8 File Offset: 0x001ACEC8
		public CustomColorLabel()
		{
			base.DoubleClick += this.O_O__0._0oo_.;
			this.AutoSize = false;
			this.Text = "";
			this.BackColor = Color.Red;
			this.BorderStyle = BorderStyle.Fixed3D;
		}

		// Token: 0x17000D97 RID: 3479
		// (get) Token: 0x06003E1B RID: 15899 RVA: 0x001AED06 File Offset: 0x001ACF06
		// (set) Token: 0x06003E1C RID: 15900 RVA: 0x001AED10 File Offset: 0x001ACF10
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

		// Token: 0x06003E1D RID: 15901 RVA: 0x001AEDA0 File Offset: 0x001ACFA0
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

		// Token: 0x17000D98 RID: 3480
		// (get) Token: 0x06003E1E RID: 15902 RVA: 0x001AEED1 File Offset: 0x001AD0D1
		// (set) Token: 0x06003E1F RID: 15903 RVA: 0x001AEED9 File Offset: 0x001AD0D9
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

		// Token: 0x06003E20 RID: 15904 RVA: 0x001AEEE4 File Offset: 0x001AD0E4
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

		// Token: 0x06003E21 RID: 15905 RVA: 0x001AEF5C File Offset: 0x001AD15C
		protected virtual void <<EMPTY_NAME>>(ref Message A_0)
		{
			if ((A_0.Msg != 513 && A_0.Msg != 515) || this.O_O__0._0oo_.())
			{
				base.WndProc(ref A_0);
			}
		}

		// Token: 0x04001941 RID: 6465
		private BooleanEnum <<EMPTY_NAME>>;

		// Token: 0x04001942 RID: 6466
		private object <<EMPTY_NAME>>;
	}
}
