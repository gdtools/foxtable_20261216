using System;
using System.ComponentModel;
using System.Data;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using C1.Win.C1Input;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x0200014B RID: 331
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class o00 : C1FontPicker, O_OoO
	{
		// Token: 0x06001057 RID: 4183 RVA: 0x0007D83C File Offset: 0x0007BA3C
		public o00()
		{
			base.DropDownClosed += this.oOOO_00_0.0o.;
			base.Enter += this.oo__.__o0__.;
			base.GotFocus += this.oOOO_00_0.0o.;
			this.oOOO_00_0.0o. = BooleanEnum.Default;
			base.VisualStyle = VisualStyle.Custom;
			Main.O0.oOO00..o_._OO.(new object[]
			{
				this
			});
			base.EmptyAsNull = true;
			base.MaskInfo.EmptyAsNull = true;
			base.ErrorInfo.ShowErrorMessage = false;
			base.AutoSize = false;
			base.VerticalAlign = VerticalAlignEnum.Middle;
			base.Padding = new Padding(1, 2, 1, 1);
		}

		// Token: 0x06001058 RID: 4184 RVA: 0x0007D8E3 File Offset: 0x0007BAE3
		public BooleanEnum <<EMPTY_NAME>>()
		{
			return this.oOOO_00_0.0o.;
		}

		// Token: 0x06001059 RID: 4185 RVA: 0x0007D8EB File Offset: 0x0007BAEB
		public void <<EMPTY_NAME>>(BooleanEnum A_0)
		{
			this.oOOO_00_0.0o. = A_0;
			oooO0.O_0.Oo_00.(this, this.oOOO_00_0.0o.());
			base.ReadOnly = base.ReadOnly;
		}

		// Token: 0x0600105A RID: 4186 RVA: 0x0007D90C File Offset: 0x0007BB0C
		public void <<EMPTY_NAME>>()
		{
			oooO0.O_0.Oo_00.(this, this.oOOO_00_0.0o.());
			base.ReadOnly = base.ReadOnly;
		}

		// Token: 0x0600105B RID: 4187 RVA: 0x0007D928 File Offset: 0x0007BB28
		private void <<EMPTY_NAME>>(object A_0, DropDownClosedEventArgs A_1)
		{
			if (base.FindForm() != null && base.DataBindings.Count > 0 && base.DataBindings[0].BindingManagerBase.Count > 0)
			{
				object objectValue = RuntimeHelpers.GetObjectValue(base.DataBindings[0].BindingManagerBase.Current);
				if (objectValue is DataRowView)
				{
					DataRow row = ((DataRowView)objectValue).Row;
					string bindingField = base.DataBindings[0].BindingMemberInfo.BindingField;
					if (Operators.CompareString(row[bindingField].ToString(), this.Text, true) != 0 && base.UpdateValueWithCurrentText())
					{
						base.DataBindings[0].WriteValue();
						((DataRowView)objectValue).Row.EndEdit();
					}
				}
			}
		}

		// Token: 0x0600105C RID: 4188 RVA: 0x0007D9F8 File Offset: 0x0007BBF8
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			oooO0.O_0.Oo_00.(this, this.oOOO_00_0.0o.());
			base.ReadOnly = base.ReadOnly;
		}

		// Token: 0x0600105D RID: 4189 RVA: 0x0007DA12 File Offset: 0x0007BC12
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			oooO0.O_0.Oo_00.(this, this.oOOO_00_0.0o.());
			base.ReadOnly = base.ReadOnly;
		}

		// Token: 0x0600105E RID: 4190 RVA: 0x0007DA2C File Offset: 0x0007BC2C
		public bool <<EMPTY_NAME>>()
		{
			return this.oOOO_00_0.0o.;
		}

		// Token: 0x0600105F RID: 4191 RVA: 0x0007DA34 File Offset: 0x0007BC34
		public void <<EMPTY_NAME>>(bool A_0)
		{
			this.oOOO_00_0.0o. = A_0;
		}

		// Token: 0x04000655 RID: 1621
		private BooleanEnum <<EMPTY_NAME>>;

		// Token: 0x04000656 RID: 1622
		private bool <<EMPTY_NAME>>;
	}
}
