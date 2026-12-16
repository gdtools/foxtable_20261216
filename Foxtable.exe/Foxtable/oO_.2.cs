using System;
using System.Data;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using C1.Win.C1Input;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x02000277 RID: 631
	internal class oO_ : Ooo_0ooo_
	{
		// Token: 0x06001ECB RID: 7883 RVA: 0x000D3914 File Offset: 0x000D1B14
		[CompilerGenerated]
		private virtual Binding <<EMPTY_NAME>>()
		{
			return this.O0OO0.oo.;
		}

		// Token: 0x06001ECC RID: 7884 RVA: 0x000D391C File Offset: 0x000D1B1C
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		private virtual void <<EMPTY_NAME>>(Binding A_0)
		{
			ConvertEventHandler value = new ConvertEventHandler(this.O0OO0.oo.);
			Binding o0OO0.oo. = this.O0OO0.oo.;
			if (o0OO0.oo. != null)
			{
				o0OO0.oo..Parse -= value;
			}
			this.O0OO0.oo. = A_0;
			o0OO0.oo. = this.O0OO0.oo.;
			if (o0OO0.oo. != null)
			{
				o0OO0.oo..Parse += value;
			}
		}

		// Token: 0x06001ECD RID: 7885 RVA: 0x000D395F File Offset: 0x000D1B5F
		public oO_()
		{
			this.O0OO0.oo. = true;
			base.VerticalAlign = VerticalAlignEnum.Top;
			this.Multiline = true;
			base.ScrollBars = ScrollBars.Vertical;
			base.InitialSelection = InitialSelectionEnum.CaretAtStart;
		}

		// Token: 0x06001ECE RID: 7886 RVA: 0x000D398A File Offset: 0x000D1B8A
		internal void <<EMPTY_NAME>>(Table A_0, string A_1)
		{
			base.DataBindings.Add("Value", A_0.View, A_1);
			this.O0OO0.oo. = A_0;
			this.O0OO0.oo.(base.DataBindings[0]);
		}

		// Token: 0x06001ECF RID: 7887 RVA: 0x000D39C0 File Offset: 0x000D1BC0
		private void <<EMPTY_NAME>>(object A_0, ConvertEventArgs A_1)
		{
			DataRowView dataRowView = (DataRowView)this.O0OO0.oo.().BindingManagerBase.Current;
			string bindingField = this.O0OO0.oo.().BindingMemberInfo.BindingField;
			if (Operators.CompareString(A_1.Value.ToString(), dataRowView[bindingField].ToString(), true) != 0)
			{
				this.O0OO0.oo..O00O00oO.Oo0..oOoo0oOOo_._Oo.(new Oo_0OoOoO(this.O0OO0.oo., dataRowView.Row, bindingField));
			}
		}

		// Token: 0x06001ED0 RID: 7888 RVA: 0x000D3A38 File Offset: 0x000D1C38
		internal DataCol <<EMPTY_NAME>>()
		{
			DataTable dataTable = ((OOOoO__0_o0)this.O0OO0.oo.().DataSource).oo_Oo_Oo._oo.();
			return OO_00oOO.DataTables[dataTable.TableName].DataCols[this.O0OO0.oo.().BindingMemberInfo.BindingField];
		}

		// Token: 0x04000CF6 RID: 3318
		internal bool <<EMPTY_NAME>>;

		// Token: 0x04000CF7 RID: 3319
		[CompilerGenerated]
		private Binding <<EMPTY_NAME>>;

		// Token: 0x04000CF8 RID: 3320
		private Table <<EMPTY_NAME>>;
	}
}
