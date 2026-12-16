using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using C1.Win.C1Command;
using Foxtable.WinForm;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x02000080 RID: 128
	internal class ooOOoOoOo_O : C1DockingTabPage
	{
		// Token: 0x06000493 RID: 1171 RVA: 0x0001AEB9 File Offset: 0x000190B9
		[CompilerGenerated]
		internal virtual Table <<EMPTY_NAME>>()
		{
			return this.OO.Oo0ooO_.;
		}

		// Token: 0x06000494 RID: 1172 RVA: 0x0001AEC4 File Offset: 0x000190C4
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(Table A_0)
		{
			Table.O___0o00_0OOO a_ = new Table.O___0o00_0OOO(this.OO.Oo0ooO_.);
			Table oo.Oo0ooO_. = this.OO.Oo0ooO_.;
			if (oo.Oo0ooO_. != null)
			{
				oo.Oo0ooO_..NameChanged -= a_;
			}
			this.OO.Oo0ooO_. = A_0;
			oo.Oo0ooO_. = this.OO.Oo0ooO_.;
			if (oo.Oo0ooO_. != null)
			{
				oo.Oo0ooO_..NameChanged += a_;
			}
		}

		// Token: 0x06000495 RID: 1173 RVA: 0x0001AF07 File Offset: 0x00019107
		[CompilerGenerated]
		internal virtual O_O_o_o_O_o <<EMPTY_NAME>>()
		{
			return this.OO.Oo0ooO_.;
		}

		// Token: 0x06000496 RID: 1174 RVA: 0x0001AF0F File Offset: 0x0001910F
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(O_O_o_o_O_o A_0)
		{
			this.OO.Oo0ooO_. = A_0;
		}

		// Token: 0x06000497 RID: 1175 RVA: 0x0001AF18 File Offset: 0x00019118
		internal ooOOoOoOo_O(Table A_0)
		{
			base.GotFocus += this.o.OoO00OOo0O0o.;
			this.OO.Oo0ooO_.(new O_O_o_o_O_o());
			this.O.o0ooo_0_oo_.(A_0);
			base.Name = A_0.Name;
			this.o.o_O.();
			this.O.o0ooo_0_oo_.().BorderStyle = BorderStyle.None;
			this.O.o0ooo_0_oo_.().TabsCanFocus = false;
			this.O.o0ooo_0_oo_.().Alignment = TabAlignment.Bottom;
			this.O.o0ooo_0_oo_.().CanCloseTabs = false;
			this.O.o0ooo_0_oo_.().SelectedTabBold = true;
			this.O.o0ooo_0_oo_.().Dock = DockStyle.Fill;
			this.O.o0ooo_0_oo_.().TabLook = ButtonLookFlags.TextAndImage;
			this.O.o0ooo_0_oo_.().TabPages.Add(new OOo0oo_Ooo(A_0));
			this.O.o0ooo_0_oo_.().TabPages[0].Text = "主窗口";
			this.O.o0ooo_0_oo_.().ShowSingleTab = false;
			this.O.o0ooo_0_oo_.().TabsCanFocus = false;
			base.Controls.Add(this.O.o0ooo_0_oo_.());
			if (O00O0_oo_.O__o00o0.Ooo..ShowTableIcon)
			{
				base.Image = A_0._frdIcon;
			}
		}

		// Token: 0x06000498 RID: 1176 RVA: 0x0001B028 File Offset: 0x00019228
		private void <<EMPTY_NAME>>()
		{
			base.Name = this.O.o0ooo_0_oo_.().Name;
			if (Operators.CompareString(OO_00oOO.DataTables[this.O.o0ooo_0_oo_.().Name].Caption, "", true) > 0)
			{
				this.Text = OO_00oOO.DataTables[this.O.o0ooo_0_oo_.().Name].Caption;
				return;
			}
			this.Text = this.O.o0ooo_0_oo_.().Name;
		}

		// Token: 0x06000499 RID: 1177 RVA: 0x0001B0A0 File Offset: 0x000192A0
		internal bool <<EMPTY_NAME>>()
		{
			return this.OO.Oo0ooO_. != null;
		}

		// Token: 0x0600049A RID: 1178 RVA: 0x0001B0AB File Offset: 0x000192AB
		internal bool <<EMPTY_NAME>>()
		{
			return this.o.o_O. != null;
		}

		// Token: 0x0600049B RID: 1179 RVA: 0x0001B0B6 File Offset: 0x000192B6
		internal bool <<EMPTY_NAME>>()
		{
			return this.O_ooO0.00_o__0. != null;
		}

		// Token: 0x0600049C RID: 1180 RVA: 0x0001B0C1 File Offset: 0x000192C1
		internal bool <<EMPTY_NAME>>()
		{
			return this.OOo0o.___o_0. != null;
		}

		// Token: 0x0600049D RID: 1181 RVA: 0x0001B0CC File Offset: 0x000192CC
		internal O0_0_oO0 <<EMPTY_NAME>>()
		{
			if (this.OO.Oo0ooO_. == null)
			{
				this.OO.Oo0ooO_. = new O0_0_oO0(DockStyle.Left);
				this.OO.Oo0ooO_..oo_O0O.0_o_0__.(this.O.o0ooo_0_oo_.().DataTable.frd_LeftDockSize);
				this.O.o0ooo_0_oo_.().TabPages[0].Controls.Add(this.OO.Oo0ooO_.);
				this.OO.Oo0ooO_..SendToBack();
			}
			else if (this.OO.Oo0ooO_..FindForm() == null)
			{
				this.O.o0ooo_0_oo_.().TabPages[0].Controls.Add(this.OO.Oo0ooO_.);
			}
			return this.OO.Oo0ooO_.;
		}

		// Token: 0x0600049E RID: 1182 RVA: 0x0001B16C File Offset: 0x0001936C
		internal O0_0_oO0 <<EMPTY_NAME>>()
		{
			if (this.o.o_O. == null)
			{
				this.o.o_O. = new O0_0_oO0(DockStyle.Right);
				this.o.o_O..oo_O0O.0_o_0__.(this.O.o0ooo_0_oo_.().DataTable.frd_RightDockSize);
				this.O.o0ooo_0_oo_.().TabPages[0].Controls.Add(this.o.o_O.);
				this.o.o_O..SendToBack();
			}
			return this.o.o_O.;
		}

		// Token: 0x0600049F RID: 1183 RVA: 0x0001B1DC File Offset: 0x000193DC
		internal O0_0_oO0 <<EMPTY_NAME>>()
		{
			if (this.O_ooO0.00_o__0. == null)
			{
				this.O_ooO0.00_o__0. = new O0_0_oO0(DockStyle.Bottom);
				this.O_ooO0.00_o__0..oo_O0O.0_o_0__.(this.O.o0ooo_0_oo_.().DataTable.frd_BottomDockSize);
				this.O.o0ooo_0_oo_.().TabPages[0].Controls.Add(this.O_ooO0.00_o__0.);
				this.O_ooO0.00_o__0..SendToBack();
			}
			return this.O_ooO0.00_o__0.;
		}

		// Token: 0x060004A0 RID: 1184 RVA: 0x0001B24C File Offset: 0x0001944C
		internal O0_0_oO0 <<EMPTY_NAME>>()
		{
			if (this.OOo0o.___o_0. == null)
			{
				this.OOo0o.___o_0. = new O0_0_oO0(DockStyle.Top);
				this.OOo0o.___o_0..oo_O0O.0_o_0__.(this.O.o0ooo_0_oo_.().DataTable.frd_TopDockSize);
				this.O.o0ooo_0_oo_.().TabPages[0].Controls.Add(this.OOo0o.___o_0.);
				this.OOo0o.___o_0..SendToBack();
			}
			return this.OOo0o.___o_0.;
		}

		// Token: 0x060004A1 RID: 1185 RVA: 0x0001B2BC File Offset: 0x000194BC
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			if (this.O.o0ooo_0_oo_.().FindForm() != null && this.O.o0ooo_0_oo_.().SelectedTab != null && this.O.o0ooo_0_oo_.().SelectedTab.Controls.Count > 0 && this.O.o0ooo_0_oo_.().SelectedTab.Controls[0] is FormPanel)
			{
				Foxtable.WinForm.Form form = OO_00oOO.Forms[this.O.o0ooo_0_oo_.().SelectedTab.Controls[0].Name];
				if (form.ooo_O_.o0OO_o0. != null)
				{
					try
					{
						foreach (Foxtable.WinForm.Control control in form.Controls)
						{
							if (Operators.CompareString(control.Name, form.ooo_O_.o0OO_o0., true) == 0)
							{
								control.Select();
								if (control.BaseControl.CanFocus)
								{
									control.BaseControl.Focus();
									break;
								}
								break;
							}
						}
					}
					finally
					{
						IEnumerator<Foxtable.WinForm.Control> enumerator;
						if (enumerator != null)
						{
							enumerator.Dispose();
						}
					}
				}
			}
		}

		// Token: 0x060004A2 RID: 1186 RVA: 0x0001B3C0 File Offset: 0x000195C0
		private void <<EMPTY_NAME>>()
		{
			this.o.o_O.();
		}

		// Token: 0x040000F5 RID: 245
		[CompilerGenerated]
		private Table <<EMPTY_NAME>>;

		// Token: 0x040000F6 RID: 246
		[CompilerGenerated]
		private O_O_o_o_O_o <<EMPTY_NAME>>;

		// Token: 0x040000F7 RID: 247
		private O0_0_oO0 <<EMPTY_NAME>>;

		// Token: 0x040000F8 RID: 248
		private O0_0_oO0 <<EMPTY_NAME>>;

		// Token: 0x040000F9 RID: 249
		private O0_0_oO0 <<EMPTY_NAME>>;

		// Token: 0x040000FA RID: 250
		private O0_0_oO0 <<EMPTY_NAME>>;
	}
}
