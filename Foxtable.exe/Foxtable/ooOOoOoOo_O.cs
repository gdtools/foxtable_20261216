using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using C1.Win.C1Command;
using Foxtable.WinForm;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x0200008D RID: 141
	internal class ooOOoOoOo_O : C1DockingTabPage
	{
		// Token: 0x0600056A RID: 1386 RVA: 0x0002D9A5 File Offset: 0x0002BBA5
		[CompilerGenerated]
		internal virtual Table <<EMPTY_NAME>>()
		{
			return this.OO.Oo0ooO_.;
		}

		// Token: 0x0600056B RID: 1387 RVA: 0x0002D9B0 File Offset: 0x0002BBB0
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

		// Token: 0x0600056C RID: 1388 RVA: 0x0002D9F3 File Offset: 0x0002BBF3
		[CompilerGenerated]
		internal virtual O_O_o_o_O_o <<EMPTY_NAME>>()
		{
			return this.OO.Oo0ooO_.;
		}

		// Token: 0x0600056D RID: 1389 RVA: 0x0002D9FB File Offset: 0x0002BBFB
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(O_O_o_o_O_o A_0)
		{
			this.OO.Oo0ooO_. = A_0;
		}

		// Token: 0x0600056E RID: 1390 RVA: 0x0002DA04 File Offset: 0x0002BC04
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

		// Token: 0x0600056F RID: 1391 RVA: 0x0002DB14 File Offset: 0x0002BD14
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

		// Token: 0x06000570 RID: 1392 RVA: 0x0002DB8C File Offset: 0x0002BD8C
		internal bool <<EMPTY_NAME>>()
		{
			return this.OO.Oo0ooO_. != null;
		}

		// Token: 0x06000571 RID: 1393 RVA: 0x0002DB97 File Offset: 0x0002BD97
		internal bool <<EMPTY_NAME>>()
		{
			return this.o.o_O. != null;
		}

		// Token: 0x06000572 RID: 1394 RVA: 0x0002DBA2 File Offset: 0x0002BDA2
		internal bool <<EMPTY_NAME>>()
		{
			return this.O_ooO0.00_o__0. != null;
		}

		// Token: 0x06000573 RID: 1395 RVA: 0x0002DBAD File Offset: 0x0002BDAD
		internal bool <<EMPTY_NAME>>()
		{
			return this.OOo0o.___o_0. != null;
		}

		// Token: 0x06000574 RID: 1396 RVA: 0x0002DBB8 File Offset: 0x0002BDB8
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

		// Token: 0x06000575 RID: 1397 RVA: 0x0002DC58 File Offset: 0x0002BE58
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

		// Token: 0x06000576 RID: 1398 RVA: 0x0002DCC8 File Offset: 0x0002BEC8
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

		// Token: 0x06000577 RID: 1399 RVA: 0x0002DD38 File Offset: 0x0002BF38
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

		// Token: 0x06000578 RID: 1400 RVA: 0x0002DDA8 File Offset: 0x0002BFA8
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

		// Token: 0x06000579 RID: 1401 RVA: 0x0002DEAC File Offset: 0x0002C0AC
		private void <<EMPTY_NAME>>()
		{
			this.o.o_O.();
		}

		// Token: 0x04000160 RID: 352
		[CompilerGenerated]
		private Table <<EMPTY_NAME>>;

		// Token: 0x04000161 RID: 353
		[CompilerGenerated]
		private O_O_o_o_O_o <<EMPTY_NAME>>;

		// Token: 0x04000162 RID: 354
		private O0_0_oO0 <<EMPTY_NAME>>;

		// Token: 0x04000163 RID: 355
		private O0_0_oO0 <<EMPTY_NAME>>;

		// Token: 0x04000164 RID: 356
		private O0_0_oO0 <<EMPTY_NAME>>;

		// Token: 0x04000165 RID: 357
		private O0_0_oO0 <<EMPTY_NAME>>;
	}
}
