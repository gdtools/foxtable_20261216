using System;
using System.ComponentModel;
using System.Data;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using C1.Win.C1Input;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x0200013E RID: 318
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class o00 : C1FontPicker, O_OoO
	{
		// Token: 0x06000F51 RID: 3921 RVA: 0x00068408 File Offset: 0x00066608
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

		// Token: 0x06000F52 RID: 3922 RVA: 0x000684AF File Offset: 0x000666AF
		public BooleanEnum <<EMPTY_NAME>>()
		{
			return this.oOOO_00_0.0o.;
		}

		// Token: 0x06000F53 RID: 3923 RVA: 0x000684B7 File Offset: 0x000666B7
		public void <<EMPTY_NAME>>(BooleanEnum A_0)
		{
			this.oOOO_00_0.0o. = A_0;
			oooO0.O_0.Oo_00.(this, this.oOOO_00_0.0o.());
			base.ReadOnly = base.ReadOnly;
		}

		// Token: 0x06000F54 RID: 3924 RVA: 0x000684D8 File Offset: 0x000666D8
		public void <<EMPTY_NAME>>()
		{
			oooO0.O_0.Oo_00.(this, this.oOOO_00_0.0o.());
			base.ReadOnly = base.ReadOnly;
		}

		// Token: 0x06000F55 RID: 3925 RVA: 0x000684F4 File Offset: 0x000666F4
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

		// Token: 0x06000F56 RID: 3926 RVA: 0x000685C4 File Offset: 0x000667C4
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			oooO0.O_0.Oo_00.(this, this.oOOO_00_0.0o.());
			base.ReadOnly = base.ReadOnly;
		}

		// Token: 0x06000F57 RID: 3927 RVA: 0x000685DE File Offset: 0x000667DE
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			oooO0.O_0.Oo_00.(this, this.oOOO_00_0.0o.());
			base.ReadOnly = base.ReadOnly;
		}

		// Token: 0x06000F58 RID: 3928 RVA: 0x000685F8 File Offset: 0x000667F8
		public bool <<EMPTY_NAME>>()
		{
			return this.oOOO_00_0.0o.;
		}

		// Token: 0x06000F59 RID: 3929 RVA: 0x00068600 File Offset: 0x00066800
		public void <<EMPTY_NAME>>(bool A_0)
		{
			this.oOOO_00_0.0o. = A_0;
		}

		// Token: 0x040005E1 RID: 1505
		private BooleanEnum <<EMPTY_NAME>>;

		// Token: 0x040005E2 RID: 1506
		private bool <<EMPTY_NAME>>;
	}
}
