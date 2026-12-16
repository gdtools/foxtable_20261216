using System;
using System.Data;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using C1.Win.C1Input;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x0200026A RID: 618
	internal class oO_ : Ooo_0ooo_
	{
		// Token: 0x06001D7C RID: 7548 RVA: 0x000BB504 File Offset: 0x000B9704
		[CompilerGenerated]
		private virtual Binding <<EMPTY_NAME>>()
		{
			return this.O0OO0.oo.;
		}

		// Token: 0x06001D7D RID: 7549 RVA: 0x000BB50C File Offset: 0x000B970C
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

		// Token: 0x06001D7E RID: 7550 RVA: 0x000BB54F File Offset: 0x000B974F
		public oO_()
		{
			this.O0OO0.oo. = true;
			base.VerticalAlign = VerticalAlignEnum.Top;
			this.Multiline = true;
			base.ScrollBars = ScrollBars.Vertical;
			base.InitialSelection = InitialSelectionEnum.CaretAtStart;
		}

		// Token: 0x06001D7F RID: 7551 RVA: 0x000BB57A File Offset: 0x000B977A
		internal void <<EMPTY_NAME>>(Table A_0, string A_1)
		{
			base.DataBindings.Add("Value", A_0.View, A_1);
			this.O0OO0.oo. = A_0;
			this.O0OO0.oo.(base.DataBindings[0]);
		}

		// Token: 0x06001D80 RID: 7552 RVA: 0x000BB5B0 File Offset: 0x000B97B0
		private void <<EMPTY_NAME>>(object A_0, ConvertEventArgs A_1)
		{
			DataRowView dataRowView = (DataRowView)this.O0OO0.oo.().BindingManagerBase.Current;
			string bindingField = this.O0OO0.oo.().BindingMemberInfo.BindingField;
			if (Operators.CompareString(A_1.Value.ToString(), dataRowView[bindingField].ToString(), true) != 0)
			{
				this.O0OO0.oo..O00O00oO.Oo0..oOoo0oOOo_._Oo.(new Oo_0OoOoO(this.O0OO0.oo., dataRowView.Row, bindingField));
			}
		}

		// Token: 0x06001D81 RID: 7553 RVA: 0x000BB628 File Offset: 0x000B9828
		internal DataCol <<EMPTY_NAME>>()
		{
			DataTable dataTable = ((OOOoO__0_o0)this.O0OO0.oo.().DataSource).oo_Oo_Oo._oo.();
			return OO_00oOO.DataTables[dataTable.TableName].DataCols[this.O0OO0.oo.().BindingMemberInfo.BindingField];
		}

		// Token: 0x04000C69 RID: 3177
		internal bool <<EMPTY_NAME>>;

		// Token: 0x04000C6A RID: 3178
		[CompilerGenerated]
		private Binding <<EMPTY_NAME>>;

		// Token: 0x04000C6B RID: 3179
		private Table <<EMPTY_NAME>>;
	}
}
