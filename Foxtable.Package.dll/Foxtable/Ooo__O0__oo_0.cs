using System;
using System.Runtime.CompilerServices;
using C1.Win.C1Command;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x02000085 RID: 133
	internal class Ooo__O0__oo_0 : C1DockingTabPage
	{
		// Token: 0x060004CF RID: 1231 RVA: 0x0001B97C File Offset: 0x00019B7C
		[CompilerGenerated]
		internal virtual Table <<EMPTY_NAME>>()
		{
			return this.OoO.oOo_.;
		}

		// Token: 0x060004D0 RID: 1232 RVA: 0x0001B984 File Offset: 0x00019B84
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(Table A_0)
		{
			Table.O___0o00_0OOO a_ = new Table.O___0o00_0OOO(this.o0.OO0o_.);
			Table ooO.oOo_. = this.OoO.oOo_.;
			if (ooO.oOo_. != null)
			{
				ooO.oOo_..NameChanged -= a_;
			}
			this.OoO.oOo_. = A_0;
			ooO.oOo_. = this.OoO.oOo_.;
			if (ooO.oOo_. != null)
			{
				ooO.oOo_..NameChanged += a_;
			}
		}

		// Token: 0x060004D1 RID: 1233 RVA: 0x0001B9C7 File Offset: 0x00019BC7
		public Ooo__O0__oo_0(Table A_0)
		{
			base.GotFocus += this.o0.OO0o_.;
			base.Controls.Add(A_0.foxGrid);
			this.o0.OO0o_.(A_0);
			this.O._o.();
		}

		// Token: 0x060004D2 RID: 1234 RVA: 0x0001B9FF File Offset: 0x00019BFF
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			this.o0.OO0o_.().foxGrid.Focus();
		}

		// Token: 0x060004D3 RID: 1235 RVA: 0x0001BA14 File Offset: 0x00019C14
		private void <<EMPTY_NAME>>()
		{
			base.Name = this.o0.OO0o_.().Name;
			if (Operators.CompareString(OO_00oOO.DataTables[this.o0.OO0o_.().View.oo_Oo_Oo._oo.().TableName].Caption, "", true) > 0)
			{
				this.Text = OO_00oOO.DataTables[this.o0.OO0o_.().View.oo_Oo_Oo._oo.().TableName].Caption;
			}
			else
			{
				this.Text = this.o0.OO0o_.().View.oo_Oo_Oo._oo.().TableName;
			}
			string text = this.Text;
			for (OOOoO__0_o0 ooooO__0_o = this.o0.OO0o_.().View.O_.o_oOo_O.(); ooooO__0_o != null; ooooO__0_o = ooooO__0_o.O_.o_oOo_O.())
			{
				if (Operators.CompareString(OO_00oOO.DataTables[ooooO__0_o.oo_Oo_Oo._oo.().TableName].Caption, "", true) > 0)
				{
					text = OO_00oOO.DataTables[ooooO__0_o.oo_Oo_Oo._oo.().TableName].Caption + "." + text;
				}
				else
				{
					text = ooooO__0_o.oo_Oo_Oo._oo.().TableName + "." + text;
				}
			}
			base.CaptionText = text;
		}

		// Token: 0x060004D4 RID: 1236 RVA: 0x0001BB3D File Offset: 0x00019D3D
		private void <<EMPTY_NAME>>()
		{
			this.O._o.();
		}

		// Token: 0x04000102 RID: 258
		[CompilerGenerated]
		private Table <<EMPTY_NAME>>;
	}
}
