using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.OleDb;
using System.Drawing;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using C1.Win.C1Command;
using C1.Win.C1FlexGrid;
using C1.Win.C1Input;
using C1.Win.FlexViewer;
using Foxtable.WinForm;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x020003FE RID: 1022
	internal class O_0_OoOoO
	{
		// Token: 0x06004197 RID: 16791 RVA: 0x001D8FFC File Offset: 0x001D71FC
		public static bool <<EMPTY_NAME>>(System.Windows.Forms.Control.ControlCollection A_0)
		{
			bool result;
			try
			{
				foreach (object obj in A_0)
				{
					System.Windows.Forms.Control control = (System.Windows.Forms.Control)obj;
					if (control is ControlHolder)
					{
						ControlHolder controlHolder = (ControlHolder)control;
						if (controlHolder.Activated)
						{
							controlHolder.Activated = false;
							result = true;
							break;
						}
						if (controlHolder.ControlType == ControlTypeEnum.Panel | controlHolder.ControlType == ControlTypeEnum.GroupBox | controlHolder.ControlType == ControlTypeEnum.Gauges | controlHolder.ControlType == ControlTypeEnum.Map)
						{
							if (O_0_OoOoO.oo_._0o.(controlHolder.ChildControl.Controls))
							{
								result = true;
								break;
							}
						}
						else if (controlHolder.ControlType == ControlTypeEnum.PictureBox)
						{
							if (O_0_OoOoO.oo_._0o.(((CustomPictureBox)controlHolder.ChildControl).PictureBox1.Controls))
							{
								result = true;
								break;
							}
						}
						else if (controlHolder.ControlType == ControlTypeEnum.TabControl)
						{
							if (O_0_OoOoO.oo_._0o.(((C1DockingTab)controlHolder.ChildControl).SelectedTab.Controls))
							{
								result = true;
								break;
							}
						}
						else if (controlHolder.ControlType == ControlTypeEnum.NavBar)
						{
							if (O_0_OoOoO.oo_._0o.(((C1NavBar)controlHolder.ChildControl).SelectedPanel.Controls))
							{
								result = true;
								break;
							}
						}
						else if (controlHolder.ControlType == ControlTypeEnum.SplitContainer)
						{
							OOo__0ooOOO ooo__0ooOOO = (OOo__0ooOOO)controlHolder.ChildControl;
							if (O_0_OoOoO.oo_._0o.(ooo__0ooOOO.O_00oOOOo.oO0.().Controls))
							{
								result = true;
								break;
							}
							if (O_0_OoOoO.oo_._0o.(ooo__0ooOOO.O.0_O0_.().Controls))
							{
								result = true;
								break;
							}
						}
					}
				}
			}
			finally
			{
				IEnumerator enumerator;
				if (enumerator is IDisposable)
				{
					(enumerator as IDisposable).Dispose();
				}
			}
			return result;
		}

		// Token: 0x06004198 RID: 16792 RVA: 0x001D91A4 File Offset: 0x001D73A4
		public static bool <<EMPTY_NAME>>(System.Windows.Forms.Control.ControlCollection A_0)
		{
			bool result;
			try
			{
				foreach (object obj in A_0)
				{
					System.Windows.Forms.Control control = (System.Windows.Forms.Control)obj;
					if (control is ControlHolder)
					{
						ControlHolder controlHolder = (ControlHolder)control;
						if (controlHolder.Selected)
						{
							controlHolder.Activated = true;
							result = true;
							break;
						}
						if (controlHolder.ControlType == ControlTypeEnum.Panel | controlHolder.ControlType == ControlTypeEnum.GroupBox | controlHolder.ControlType == ControlTypeEnum.Gauges | controlHolder.ControlType == ControlTypeEnum.Map)
						{
							if (O_0_OoOoO.o000o.0__0.(controlHolder.ChildControl.Controls))
							{
								result = true;
								break;
							}
						}
						else if (controlHolder.ControlType == ControlTypeEnum.PictureBox)
						{
							if (O_0_OoOoO.o000o.0__0.(((CustomPictureBox)controlHolder.ChildControl).PictureBox1.Controls))
							{
								result = true;
								break;
							}
						}
						else if (controlHolder.ControlType == ControlTypeEnum.TabControl)
						{
							if (O_0_OoOoO.o000o.0__0.(((C1DockingTab)controlHolder.ChildControl).SelectedTab.Controls))
							{
								result = true;
								break;
							}
						}
						else if (controlHolder.ControlType == ControlTypeEnum.NavBar)
						{
							if (O_0_OoOoO.o000o.0__0.(((C1NavBar)controlHolder.ChildControl).SelectedPanel.Controls))
							{
								result = true;
								break;
							}
						}
						else if (controlHolder.ControlType == ControlTypeEnum.SplitContainer)
						{
							OOo__0ooOOO ooo__0ooOOO = (OOo__0ooOOO)controlHolder.ChildControl;
							if (O_0_OoOoO.o000o.0__0.(ooo__0ooOOO.O_00oOOOo.oO0.().Controls))
							{
								result = true;
								break;
							}
							if (O_0_OoOoO.o000o.0__0.(ooo__0ooOOO.O.0_O0_.().Controls))
							{
								result = true;
								break;
							}
						}
					}
				}
			}
			finally
			{
				IEnumerator enumerator;
				if (enumerator is IDisposable)
				{
					(enumerator as IDisposable).Dispose();
				}
			}
			return result;
		}

		// Token: 0x06004199 RID: 16793 RVA: 0x001D934C File Offset: 0x001D754C
		public static void <<EMPTY_NAME>>(System.Windows.Forms.Control.ControlCollection A_0)
		{
			try
			{
				foreach (object obj in A_0)
				{
					System.Windows.Forms.Control control = (System.Windows.Forms.Control)obj;
					if (control is ControlHolder)
					{
						ControlHolder controlHolder = (ControlHolder)control;
						if (controlHolder.Selected)
						{
							controlHolder.Selected = false;
						}
						if (controlHolder.ControlType == ControlTypeEnum.Panel | controlHolder.ControlType == ControlTypeEnum.GroupBox | controlHolder.ControlType == ControlTypeEnum.Gauges | controlHolder.ControlType == ControlTypeEnum.Map)
						{
							O_0_OoOoO.O__.0o_0.(controlHolder.ChildControl.Controls);
						}
						else if (controlHolder.ControlType == ControlTypeEnum.PictureBox)
						{
							O_0_OoOoO.O__.0o_0.(((CustomPictureBox)controlHolder.ChildControl).PictureBox1.Controls);
						}
						else if (controlHolder.ControlType == ControlTypeEnum.TabControl)
						{
							O_0_OoOoO.O__.0o_0.(((C1DockingTab)controlHolder.ChildControl).SelectedTab.Controls);
						}
						else if (controlHolder.ControlType == ControlTypeEnum.NavBar)
						{
							O_0_OoOoO.O__.0o_0.(((C1NavBar)controlHolder.ChildControl).SelectedPanel.Controls);
						}
						else if (controlHolder.ControlType == ControlTypeEnum.SplitContainer)
						{
							OOo__0ooOOO ooo__0ooOOO = (OOo__0ooOOO)controlHolder.ChildControl;
							O_0_OoOoO.O__.0o_0.(ooo__0ooOOO.O_00oOOOo.oO0.().Controls);
							O_0_OoOoO.O__.0o_0.(ooo__0ooOOO.O.0_O0_.().Controls);
						}
					}
				}
			}
			finally
			{
				IEnumerator enumerator;
				if (enumerator is IDisposable)
				{
					(enumerator as IDisposable).Dispose();
				}
			}
		}

		// Token: 0x0600419A RID: 16794 RVA: 0x001D94C0 File Offset: 0x001D76C0
		public static ControlHolder <<EMPTY_NAME>>(System.Windows.Forms.Control.ControlCollection A_0)
		{
			try
			{
				foreach (object obj in A_0)
				{
					System.Windows.Forms.Control control = (System.Windows.Forms.Control)obj;
					if (control is ControlHolder)
					{
						ControlHolder controlHolder = (ControlHolder)control;
						if (controlHolder.Activated)
						{
							return (ControlHolder)control;
						}
						if (controlHolder.ControlType == ControlTypeEnum.Panel | controlHolder.ControlType == ControlTypeEnum.GroupBox | controlHolder.ControlType == ControlTypeEnum.Gauges | controlHolder.ControlType == ControlTypeEnum.Map)
						{
							ControlHolder controlHolder2 = O_0_OoOoO.o0O0Oo_O.oOO0.(controlHolder.ChildControl.Controls);
							if (controlHolder2 != null)
							{
								return controlHolder2;
							}
						}
						else if (controlHolder.ControlType == ControlTypeEnum.PictureBox)
						{
							ControlHolder controlHolder3 = O_0_OoOoO.o0O0Oo_O.oOO0.(((CustomPictureBox)controlHolder.ChildControl).PictureBox1.Controls);
							if (controlHolder3 != null)
							{
								return controlHolder3;
							}
						}
						else if (controlHolder.ControlType == ControlTypeEnum.TabControl)
						{
							ControlHolder controlHolder4 = O_0_OoOoO.o0O0Oo_O.oOO0.(((C1DockingTab)controlHolder.ChildControl).SelectedTab.Controls);
							if (controlHolder4 != null)
							{
								return controlHolder4;
							}
						}
						else if (controlHolder.ControlType == ControlTypeEnum.NavBar)
						{
							ControlHolder controlHolder5 = O_0_OoOoO.o0O0Oo_O.oOO0.(((C1NavBar)controlHolder.ChildControl).SelectedPanel.Controls);
							if (controlHolder5 != null)
							{
								return controlHolder5;
							}
						}
						else if (controlHolder.ControlType == ControlTypeEnum.SplitContainer)
						{
							OOo__0ooOOO ooo__0ooOOO = (OOo__0ooOOO)controlHolder.ChildControl;
							ControlHolder controlHolder6 = O_0_OoOoO.o0O0Oo_O.oOO0.(ooo__0ooOOO.O_00oOOOo.oO0.().Controls);
							if (controlHolder6 != null)
							{
								return controlHolder6;
							}
							controlHolder6 = O_0_OoOoO.o0O0Oo_O.oOO0.(ooo__0ooOOO.O.0_O0_.().Controls);
							if (controlHolder6 != null)
							{
								return controlHolder6;
							}
						}
					}
				}
			}
			finally
			{
				IEnumerator enumerator;
				if (enumerator is IDisposable)
				{
					(enumerator as IDisposable).Dispose();
				}
			}
			return null;
		}

		// Token: 0x0600419B RID: 16795 RVA: 0x001D9688 File Offset: 0x001D7888
		public static void <<EMPTY_NAME>>(System.Windows.Forms.Control.ControlCollection A_0)
		{
			try
			{
				foreach (object obj in A_0)
				{
					System.Windows.Forms.Control control = (System.Windows.Forms.Control)obj;
					if (control is ControlHolder)
					{
						ControlHolder controlHolder = (ControlHolder)control;
						if (controlHolder.oo0___0oOo0.o. != null)
						{
							controlHolder.oo0___0oOo0.o..Visible = false;
							if (controlHolder.ControlType == ControlTypeEnum.Panel | controlHolder.ControlType == ControlTypeEnum.GroupBox | controlHolder.ControlType == ControlTypeEnum.PictureBox | controlHolder.ControlType == ControlTypeEnum.Map)
							{
								((O_00)controlHolder.ChildControl).oo_OO.O.();
							}
							else
							{
								if (controlHolder.ControlType == ControlTypeEnum.TabControl)
								{
									try
									{
										foreach (object obj2 in ((C1DockingTab)controlHolder.ChildControl).TabPages)
										{
											((O_00)((O000O00Oo__oO)obj2)).oo_OO.O.();
										}
										continue;
									}
									finally
									{
										IEnumerator enumerator2;
										if (enumerator2 is IDisposable)
										{
											(enumerator2 as IDisposable).Dispose();
										}
									}
								}
								if (controlHolder.ControlType == ControlTypeEnum.NavBar)
								{
									try
									{
										foreach (object obj3 in ((C1NavBar)controlHolder.ChildControl).Panels)
										{
											((O_00)((oo_0oooo0o)obj3)).oo_OO.O.();
										}
										continue;
									}
									finally
									{
										IEnumerator enumerator3;
										if (enumerator3 is IDisposable)
										{
											(enumerator3 as IDisposable).Dispose();
										}
									}
								}
								if (controlHolder.ControlType == ControlTypeEnum.SplitContainer)
								{
									OOo__0ooOOO ooo__0ooOOO = (OOo__0ooOOO)controlHolder.ChildControl;
									ooo__0ooOOO.O_00oOOOo.oO0.().o0__.o0OOO0.();
									ooo__0ooOOO.O.0_O0_.().o0__.o0OOO0.();
								}
							}
						}
					}
				}
			}
			finally
			{
				IEnumerator enumerator;
				if (enumerator is IDisposable)
				{
					(enumerator as IDisposable).Dispose();
				}
			}
		}

		// Token: 0x0600419C RID: 16796 RVA: 0x001D985C File Offset: 0x001D7A5C
		public static void <<EMPTY_NAME>>(O_00 A_0, System.Windows.Forms.Control.ControlCollection A_1)
		{
			A_0.Oo.Oo0O_O_o_O.(-1);
			A_0.O.O_oO__00_OO.(0);
			try
			{
				foreach (object obj in A_1)
				{
					System.Windows.Forms.Control control = (System.Windows.Forms.Control)obj;
					if (control is ControlHolder)
					{
						A_0.Oo.Oo0O_O_o_O.(A_0.Oo.Oo0O_O_o_O.() + 1);
						ControlHolder controlHolder = (ControlHolder)control;
						if (controlHolder.oo0___0oOo0.o. != null)
						{
							controlHolder.oo0___0oOo0.o..Visible = true;
							if (controlHolder.ControlType == ControlTypeEnum.Panel | controlHolder.ControlType == ControlTypeEnum.GroupBox | controlHolder.ControlType == ControlTypeEnum.PictureBox | controlHolder.ControlType == ControlTypeEnum.Gauges | controlHolder.ControlType == ControlTypeEnum.Map)
							{
								((O_00)controlHolder.ChildControl).O.O_oO__00_OO.();
							}
							else
							{
								if (controlHolder.ControlType == ControlTypeEnum.TabControl)
								{
									try
									{
										foreach (object obj2 in ((C1DockingTab)controlHolder.ChildControl).TabPages)
										{
											((O_00)((O000O00Oo__oO)obj2)).O.O_oO__00_OO.();
										}
										continue;
									}
									finally
									{
										IEnumerator enumerator2;
										if (enumerator2 is IDisposable)
										{
											(enumerator2 as IDisposable).Dispose();
										}
									}
								}
								if (controlHolder.ControlType == ControlTypeEnum.NavBar)
								{
									try
									{
										foreach (object obj3 in ((C1NavBar)controlHolder.ChildControl).Panels)
										{
											((O_00)((oo_0oooo0o)obj3)).O.O_oO__00_OO.();
										}
										continue;
									}
									finally
									{
										IEnumerator enumerator3;
										if (enumerator3 is IDisposable)
										{
											(enumerator3 as IDisposable).Dispose();
										}
									}
								}
								if (controlHolder.ControlType == ControlTypeEnum.SplitContainer)
								{
									OOo__0ooOOO ooo__0ooOOO = (OOo__0ooOOO)controlHolder.ChildControl;
									ooo__0ooOOO.O_00oOOOo.oO0.().oOoO._o.();
									ooo__0ooOOO.O.0_O0_.().oOoO._o.();
								}
							}
						}
					}
				}
			}
			finally
			{
				IEnumerator enumerator;
				if (enumerator is IDisposable)
				{
					(enumerator as IDisposable).Dispose();
				}
			}
		}

		// Token: 0x0600419D RID: 16797 RVA: 0x001D9A58 File Offset: 0x001D7C58
		public static void <<EMPTY_NAME>>(System.Windows.Forms.Control.ControlCollection A_0, Font A_1)
		{
			try
			{
				foreach (object obj in A_0)
				{
					System.Windows.Forms.Control control = (System.Windows.Forms.Control)obj;
					if (control is ControlHolder)
					{
						ControlHolder controlHolder = (ControlHolder)control;
						if (controlHolder.ControlType == ControlTypeEnum.Panel | controlHolder.ControlType == ControlTypeEnum.GroupBox | controlHolder.ControlType == ControlTypeEnum.Gauges | controlHolder.ControlType == ControlTypeEnum.Map)
						{
							O_0_OoOoO.O__o0O__oO._.(controlHolder.ChildControl.Controls, A_1);
						}
						else if (controlHolder.ControlType == ControlTypeEnum.PictureBox)
						{
							O_0_OoOoO.O__o0O__oO._.(((CustomPictureBox)controlHolder.ChildControl).PictureBox1.Controls, A_1);
						}
						else
						{
							if (controlHolder.ControlType == ControlTypeEnum.TabControl)
							{
								try
								{
									foreach (object obj2 in ((C1DockingTab)controlHolder.ChildControl).TabPages)
									{
										O_0_OoOoO.O__o0O__oO._.(((O000O00Oo__oO)obj2).Controls, A_1);
									}
									goto IL_183;
								}
								finally
								{
									IEnumerator enumerator2;
									if (enumerator2 is IDisposable)
									{
										(enumerator2 as IDisposable).Dispose();
									}
								}
							}
							if (controlHolder.ControlType == ControlTypeEnum.NavBar)
							{
								try
								{
									foreach (object obj3 in ((C1NavBar)controlHolder.ChildControl).Panels)
									{
										O_0_OoOoO.O__o0O__oO._.(((oo_0oooo0o)obj3).Controls, A_1);
									}
									goto IL_183;
								}
								finally
								{
									IEnumerator enumerator3;
									if (enumerator3 is IDisposable)
									{
										(enumerator3 as IDisposable).Dispose();
									}
								}
							}
							if (controlHolder.ControlType == ControlTypeEnum.SplitContainer)
							{
								OOo__0ooOOO ooo__0ooOOO = (OOo__0ooOOO)controlHolder.ChildControl;
								O_0_OoOoO.O__o0O__oO._.(ooo__0ooOOO.O_00oOOOo.oO0.().Controls, A_1);
								O_0_OoOoO.O__o0O__oO._.(ooo__0ooOOO.O.0_O0_.().Controls, A_1);
							}
						}
						IL_183:
						if (controlHolder.Selected)
						{
							controlHolder.ChildControl.Font = (Font)A_1.Clone();
							controlHolder = null;
						}
					}
				}
			}
			finally
			{
				IEnumerator enumerator;
				if (enumerator is IDisposable)
				{
					(enumerator as IDisposable).Dispose();
				}
			}
		}

		// Token: 0x0600419E RID: 16798 RVA: 0x001D9C78 File Offset: 0x001D7E78
		public static void <<EMPTY_NAME>>(System.Windows.Forms.Control.ControlCollection A_0, int A_1, o00_ooo__0_ A_2)
		{
			try
			{
				foreach (object obj in A_0)
				{
					System.Windows.Forms.Control control = (System.Windows.Forms.Control)obj;
					if (control is ControlHolder)
					{
						ControlHolder controlHolder = (ControlHolder)control;
						if (controlHolder.ControlType == ControlTypeEnum.Panel | controlHolder.ControlType == ControlTypeEnum.GroupBox | controlHolder.ControlType == ControlTypeEnum.Gauges | controlHolder.ControlType == ControlTypeEnum.Map)
						{
							O_0_OoOoO.o0O0Oo_O.oOO0.(controlHolder.ChildControl.Controls, A_1, A_2);
						}
						else if (controlHolder.ControlType == ControlTypeEnum.PictureBox)
						{
							O_0_OoOoO.o0O0Oo_O.oOO0.(((CustomPictureBox)controlHolder.ChildControl).PictureBox1.Controls, A_1, A_2);
						}
						else
						{
							if (controlHolder.ControlType == ControlTypeEnum.TabControl)
							{
								try
								{
									foreach (object obj2 in ((C1DockingTab)controlHolder.ChildControl).TabPages)
									{
										O_0_OoOoO.o0O0Oo_O.oOO0.(((O000O00Oo__oO)obj2).Controls, A_1, A_2);
									}
									goto IL_189;
								}
								finally
								{
									IEnumerator enumerator2;
									if (enumerator2 is IDisposable)
									{
										(enumerator2 as IDisposable).Dispose();
									}
								}
							}
							if (controlHolder.ControlType == ControlTypeEnum.NavBar)
							{
								try
								{
									foreach (object obj3 in ((C1NavBar)controlHolder.ChildControl).Panels)
									{
										O_0_OoOoO.o0O0Oo_O.oOO0.(((oo_0oooo0o)obj3).Controls, A_1, A_2);
									}
									goto IL_189;
								}
								finally
								{
									IEnumerator enumerator3;
									if (enumerator3 is IDisposable)
									{
										(enumerator3 as IDisposable).Dispose();
									}
								}
							}
							if (controlHolder.ControlType == ControlTypeEnum.SplitContainer)
							{
								OOo__0ooOOO ooo__0ooOOO = (OOo__0ooOOO)controlHolder.ChildControl;
								O_0_OoOoO.o0O0Oo_O.oOO0.(ooo__0ooOOO.O_00oOOOo.oO0.().Controls, A_1, A_2);
								O_0_OoOoO.o0O0Oo_O.oOO0.(ooo__0ooOOO.O.0_O0_.().Controls, A_1, A_2);
							}
						}
						IL_189:
						if (controlHolder.Selected)
						{
							switch (A_2)
							{
							case o00_ooo__0_.oOo0O0O_.0.:
								controlHolder.Left = A_1;
								break;
							case o00_ooo__0_.o_O_Oo00_ooO.O.:
								controlHolder.Left = A_1 - control.Width;
								break;
							case o00_ooo__0_.OO0o_._o0O.:
								controlHolder.Top = A_1;
								break;
							case o00_ooo__0_.O0._0o_.:
								controlHolder.Top = A_1 - control.Height;
								break;
							}
							controlHolder = null;
						}
					}
				}
			}
			finally
			{
				IEnumerator enumerator;
				if (enumerator is IDisposable)
				{
					(enumerator as IDisposable).Dispose();
				}
			}
		}

		// Token: 0x0600419F RID: 16799 RVA: 0x001D9ED4 File Offset: 0x001D80D4
		public static void <<EMPTY_NAME>>(System.Windows.Forms.Control.ControlCollection A_0, Size A_1, Ooo0_o_o__OO A_2)
		{
			try
			{
				foreach (object obj in A_0)
				{
					System.Windows.Forms.Control control = (System.Windows.Forms.Control)obj;
					if (control is ControlHolder)
					{
						ControlHolder controlHolder = (ControlHolder)control;
						if (controlHolder.ControlType == ControlTypeEnum.Panel | controlHolder.ControlType == ControlTypeEnum.GroupBox | controlHolder.ControlType == ControlTypeEnum.Gauges | controlHolder.ControlType == ControlTypeEnum.Map)
						{
							O_0_OoOoO.o00._o.(controlHolder.ChildControl.Controls, A_1, A_2);
						}
						else if (controlHolder.ControlType == ControlTypeEnum.PictureBox)
						{
							O_0_OoOoO.o00._o.(((CustomPictureBox)controlHolder.ChildControl).PictureBox1.Controls, A_1, A_2);
						}
						else
						{
							if (controlHolder.ControlType == ControlTypeEnum.TabControl)
							{
								try
								{
									foreach (object obj2 in ((C1DockingTab)controlHolder.ChildControl).TabPages)
									{
										O_0_OoOoO.o00._o.(((O000O00Oo__oO)obj2).Controls, A_1, A_2);
									}
									goto IL_189;
								}
								finally
								{
									IEnumerator enumerator2;
									if (enumerator2 is IDisposable)
									{
										(enumerator2 as IDisposable).Dispose();
									}
								}
							}
							if (controlHolder.ControlType == ControlTypeEnum.NavBar)
							{
								try
								{
									foreach (object obj3 in ((C1NavBar)controlHolder.ChildControl).Panels)
									{
										O_0_OoOoO.o00._o.(((oo_0oooo0o)obj3).Controls, A_1, A_2);
									}
									goto IL_189;
								}
								finally
								{
									IEnumerator enumerator3;
									if (enumerator3 is IDisposable)
									{
										(enumerator3 as IDisposable).Dispose();
									}
								}
							}
							if (controlHolder.ControlType == ControlTypeEnum.SplitContainer)
							{
								OOo__0ooOOO ooo__0ooOOO = (OOo__0ooOOO)controlHolder.ChildControl;
								O_0_OoOoO.o00._o.(ooo__0ooOOO.O_00oOOOo.oO0.().Controls, A_1, A_2);
								O_0_OoOoO.o00._o.(ooo__0ooOOO.O.0_O0_.().Controls, A_1, A_2);
							}
						}
						IL_189:
						if (controlHolder.Selected)
						{
							switch (A_2)
							{
							case Ooo0_o_o__OO.oOO_O.__.:
								if (!controlHolder.IsFixedHeight)
								{
									controlHolder.Height = A_1.Height;
								}
								if (!controlHolder.IsFixedWidth)
								{
									controlHolder.Width = A_1.Width;
								}
								break;
							case Ooo0_o_o__OO.o0__.0O.:
								if (!controlHolder.IsFixedHeight)
								{
									controlHolder.Height = A_1.Height;
								}
								break;
							case Ooo0_o_o__OO.oOooo_o._oOo0o.:
								if (!controlHolder.IsFixedWidth)
								{
									controlHolder.Width = A_1.Width;
								}
								break;
							}
							controlHolder = null;
						}
					}
				}
			}
			finally
			{
				IEnumerator enumerator;
				if (enumerator is IDisposable)
				{
					(enumerator as IDisposable).Dispose();
				}
			}
		}

		// Token: 0x060041A0 RID: 16800 RVA: 0x001DA154 File Offset: 0x001D8354
		public static void <<EMPTY_NAME>>(System.Windows.Forms.Control.ControlCollection A_0, o0OO0 A_1)
		{
			int num = 0;
			int num2 = int.MaxValue;
			int num3 = int.MinValue;
			int num4 = 0;
			int i = 0;
			try
			{
				foreach (object obj in A_0)
				{
					System.Windows.Forms.Control control = (System.Windows.Forms.Control)obj;
					if (control is ControlHolder && control is ControlHolder)
					{
						ControlHolder controlHolder = (ControlHolder)control;
						if (controlHolder.ControlType == ControlTypeEnum.Panel | controlHolder.ControlType == ControlTypeEnum.GroupBox | controlHolder.ControlType == ControlTypeEnum.Gauges | controlHolder.ControlType == ControlTypeEnum.Map)
						{
							O_0_OoOoO.o00._o.(controlHolder.ChildControl.Controls, A_1);
						}
						else if (controlHolder.ControlType == ControlTypeEnum.PictureBox)
						{
							O_0_OoOoO.o00._o.(((CustomPictureBox)controlHolder.ChildControl).PictureBox1.Controls, A_1);
						}
						else
						{
							if (controlHolder.ControlType == ControlTypeEnum.TabControl)
							{
								try
								{
									foreach (object obj2 in ((C1DockingTab)controlHolder.ChildControl).TabPages)
									{
										O_0_OoOoO.o00._o.(((O000O00Oo__oO)obj2).Controls, A_1);
									}
									goto IL_1B7;
								}
								finally
								{
									IEnumerator enumerator2;
									if (enumerator2 is IDisposable)
									{
										(enumerator2 as IDisposable).Dispose();
									}
								}
							}
							if (controlHolder.ControlType == ControlTypeEnum.NavBar)
							{
								try
								{
									foreach (object obj3 in ((C1NavBar)controlHolder.ChildControl).Panels)
									{
										O_0_OoOoO.o00._o.(((oo_0oooo0o)obj3).Controls, A_1);
									}
									goto IL_1B7;
								}
								finally
								{
									IEnumerator enumerator3;
									if (enumerator3 is IDisposable)
									{
										(enumerator3 as IDisposable).Dispose();
									}
								}
							}
							if (controlHolder.ControlType == ControlTypeEnum.SplitContainer)
							{
								OOo__0ooOOO ooo__0ooOOO = (OOo__0ooOOO)controlHolder.ChildControl;
								O_0_OoOoO.o00._o.(ooo__0ooOOO.O_00oOOOo.oO0.().Controls, A_1);
								O_0_OoOoO.o00._o.(ooo__0ooOOO.O.0_O0_.().Controls, A_1);
							}
						}
						IL_1B7:
						if (controlHolder.Selected)
						{
							num4++;
							if (A_1 == o0OO0.OO_._0_oO0.)
							{
								num += control.Width;
								num2 = Math.Min(num2, control.Left);
								num3 = Math.Max(num3, control.Left + control.Width);
							}
							else
							{
								num += control.Height;
								num2 = Math.Min(num2, control.Top);
								num3 = Math.Max(num3, control.Top + control.Height);
							}
							controlHolder = null;
						}
					}
				}
			}
			finally
			{
				IEnumerator enumerator;
				if (enumerator is IDisposable)
				{
					(enumerator as IDisposable).Dispose();
				}
			}
			if (num4 >= 2)
			{
				int num5 = (int)Math.Round((double)(num3 - num2 - num) / (double)(num4 - 1));
				ControlHolder[] array = new ControlHolder[num4 - 1 + 1];
				int[] array2 = new int[num4 - 1 + 1];
				try
				{
					foreach (object obj4 in A_0)
					{
						System.Windows.Forms.Control control = (System.Windows.Forms.Control)obj4;
						if (control is ControlHolder && control is ControlHolder && ((ControlHolder)control).Selected)
						{
							array[i] = (ControlHolder)control;
							if (A_1 == o0OO0.OO_._0_oO0.)
							{
								array2[i] = control.Left;
							}
							else
							{
								array2[i] = control.Top;
							}
							i++;
						}
					}
				}
				finally
				{
					IEnumerator enumerator4;
					if (enumerator4 is IDisposable)
					{
						(enumerator4 as IDisposable).Dispose();
					}
				}
				Array.Sort<int, ControlHolder>(array2, array);
				int num6 = num4 - 1;
				for (i = 0; i <= num6; i++)
				{
					if (A_1 == o0OO0.OO_._0_oO0.)
					{
						array[i].Left = num2;
						num2 = num2 + array[i].Width + num5;
					}
					else
					{
						array[i].Top = num2;
						num2 = num2 + array[i].Height + num5;
					}
				}
			}
		}

		// Token: 0x060041A1 RID: 16801 RVA: 0x001DA520 File Offset: 0x001D8720
		public static void <<EMPTY_NAME>>(System.Windows.Forms.Control.ControlCollection A_0, int A_1, int A_2, string A_3)
		{
			System.Windows.Forms.Control control = null;
			try
			{
				foreach (object obj in A_0)
				{
					control = (System.Windows.Forms.Control)obj;
					if (control is ControlHolder)
					{
						ControlHolder controlHolder = (ControlHolder)control;
						if (controlHolder.Selected & controlHolder.Dock == DockStyle.None & (Operators.CompareString(controlHolder.DynamicKey, A_3, true) == 0 | Operators.CompareString(A_3, "", true) == 0))
						{
							controlHolder.SetBounds(controlHolder.Left + A_1, controlHolder.Top + A_2, controlHolder.Width, controlHolder.Height);
							controlHolder.ChildControl.Refresh();
						}
						if (!controlHolder.Selected)
						{
							if (controlHolder.ControlType == ControlTypeEnum.Panel | controlHolder.ControlType == ControlTypeEnum.GroupBox | controlHolder.ControlType == ControlTypeEnum.Gauges | controlHolder.ControlType == ControlTypeEnum.Map)
							{
								O_0_OoOoO.O__o0O__oO._.(controlHolder.ChildControl.Controls, A_1, A_2, A_3);
							}
							else if (controlHolder.ControlType == ControlTypeEnum.PictureBox)
							{
								O_0_OoOoO.O__o0O__oO._.(((CustomPictureBox)controlHolder.ChildControl).PictureBox1.Controls, A_1, A_2, A_3);
							}
							else if (controlHolder.ControlType == ControlTypeEnum.TabControl)
							{
								C1DockingTab c1DockingTab = (C1DockingTab)controlHolder.ChildControl;
								try
								{
									foreach (object obj2 in c1DockingTab.TabPages)
									{
										O_0_OoOoO.O__o0O__oO._.(((O000O00Oo__oO)obj2).Controls, A_1, A_2, A_3);
									}
								}
								finally
								{
									IEnumerator enumerator2;
									if (enumerator2 is IDisposable)
									{
										(enumerator2 as IDisposable).Dispose();
									}
								}
							}
							else if (controlHolder.ControlType == ControlTypeEnum.NavBar)
							{
								C1NavBar c1NavBar = (C1NavBar)controlHolder.ChildControl;
								try
								{
									foreach (object obj3 in c1NavBar.Panels)
									{
										O_0_OoOoO.O__o0O__oO._.(((oo_0oooo0o)obj3).Controls, A_1, A_2, A_3);
									}
								}
								finally
								{
									IEnumerator enumerator3;
									if (enumerator3 is IDisposable)
									{
										(enumerator3 as IDisposable).Dispose();
									}
								}
							}
							else if (controlHolder.ControlType == ControlTypeEnum.SplitContainer)
							{
								OOo__0ooOOO ooo__0ooOOO = (OOo__0ooOOO)controlHolder.ChildControl;
								O_0_OoOoO.O__o0O__oO._.(ooo__0ooOOO.O_00oOOOo.oO0.().Controls, A_1, A_2, A_3);
								O_0_OoOoO.O__o0O__oO._.(ooo__0ooOOO.O.0_O0_.().Controls, A_1, A_2, A_3);
							}
						}
					}
				}
			}
			finally
			{
				IEnumerator enumerator;
				if (enumerator is IDisposable)
				{
					(enumerator as IDisposable).Dispose();
				}
			}
			if (control != null)
			{
				((O\u3000\u3002\u3000\u3000\u3000o\u3002\u3002\u3002)control.FindForm().MdiParent).O0._0_. = true;
			}
		}

		// Token: 0x060041A2 RID: 16802 RVA: 0x001DA7C8 File Offset: 0x001D89C8
		public static void <<EMPTY_NAME>>(System.Windows.Forms.Control.ControlCollection A_0, O0__O00o0o A_1, int A_2, int A_3)
		{
			System.Windows.Forms.Control control = null;
			try
			{
				foreach (object obj in A_0)
				{
					control = (System.Windows.Forms.Control)obj;
					if (control is ControlHolder)
					{
						ControlHolder controlHolder = (ControlHolder)control;
						if (controlHolder.ControlType == ControlTypeEnum.Panel | controlHolder.ControlType == ControlTypeEnum.GroupBox | controlHolder.ControlType == ControlTypeEnum.Gauges | controlHolder.ControlType == ControlTypeEnum.Map)
						{
							O_0_OoOoO.O__o0O__oO._.(controlHolder.ChildControl.Controls, A_1, A_2, A_3);
						}
						else if (controlHolder.ControlType == ControlTypeEnum.PictureBox)
						{
							O_0_OoOoO.O__o0O__oO._.(((CustomPictureBox)controlHolder.ChildControl).PictureBox1.Controls, A_1, A_2, A_3);
						}
						else if (controlHolder.ControlType == ControlTypeEnum.TabControl)
						{
							C1DockingTab c1DockingTab = (C1DockingTab)controlHolder.ChildControl;
							try
							{
								foreach (object obj2 in c1DockingTab.TabPages)
								{
									O_0_OoOoO.O__o0O__oO._.(((O000O00Oo__oO)obj2).Controls, A_1, A_2, A_3);
								}
							}
							finally
							{
								IEnumerator enumerator2;
								if (enumerator2 is IDisposable)
								{
									(enumerator2 as IDisposable).Dispose();
								}
							}
						}
						else if (controlHolder.ControlType == ControlTypeEnum.NavBar)
						{
							C1NavBar c1NavBar = (C1NavBar)controlHolder.ChildControl;
							try
							{
								foreach (object obj3 in c1NavBar.Panels)
								{
									O_0_OoOoO.O__o0O__oO._.(((oo_0oooo0o)obj3).Controls, A_1, A_2, A_3);
								}
							}
							finally
							{
								IEnumerator enumerator3;
								if (enumerator3 is IDisposable)
								{
									(enumerator3 as IDisposable).Dispose();
								}
							}
						}
						else if (controlHolder.ControlType == ControlTypeEnum.SplitContainer)
						{
							OOo__0ooOOO ooo__0ooOOO = (OOo__0ooOOO)controlHolder.ChildControl;
							O_0_OoOoO.O__o0O__oO._.(ooo__0ooOOO.O_00oOOOo.oO0.().Controls, A_1, A_2, A_3);
							O_0_OoOoO.O__o0O__oO._.(ooo__0ooOOO.O.0_O0_.().Controls, A_1, A_2, A_3);
						}
						if (controlHolder.Selected)
						{
							switch (A_1)
							{
							case O0__O00o0o.O0_O.0.:
								if (controlHolder.Width - A_2 > 14 & !controlHolder.IsFixedWidth & (controlHolder.Dock == DockStyle.None | controlHolder.Dock == DockStyle.Right))
								{
									controlHolder.SetBounds(controlHolder.Left + A_2, controlHolder.Top, controlHolder.Width - A_2, controlHolder.Height);
								}
								break;
							case O0__O00o0o.OO.o_O_.:
								if (controlHolder.Height - A_3 > 14 & !controlHolder.IsFixedHeight & (controlHolder.Dock == DockStyle.None | controlHolder.Dock == DockStyle.Bottom))
								{
									controlHolder.SetBounds(controlHolder.Left, controlHolder.Top + A_3, controlHolder.Width, controlHolder.Height - A_3);
								}
								break;
							case O0__O00o0o.O_o_O_o0oO0.O_.:
								if (controlHolder.Width + A_2 > 14 & !controlHolder.IsFixedWidth & (controlHolder.Dock == DockStyle.None | controlHolder.Dock == DockStyle.Left))
								{
									controlHolder.SetBounds(controlHolder.Left, controlHolder.Top, controlHolder.Width + A_2, controlHolder.Height);
								}
								break;
							case O0__O00o0o.o_o_._O.:
								if (controlHolder.Height + A_3 > 14 & !controlHolder.IsFixedHeight & (controlHolder.Dock == DockStyle.None | controlHolder.Dock == DockStyle.Top))
								{
									controlHolder.SetBounds(controlHolder.Left, controlHolder.Top, controlHolder.Width, controlHolder.Height + A_3);
								}
								break;
							case O0__O00o0o.o_0_00_._00.:
								if (controlHolder.Width - A_2 > 14 & !controlHolder.IsFixedWidth & (controlHolder.Dock == DockStyle.None | controlHolder.Dock == DockStyle.Right))
								{
									controlHolder.SetBounds(controlHolder.Left + A_2, controlHolder.Top, controlHolder.Width - A_2, controlHolder.Height);
								}
								if (controlHolder.Height - A_3 > 14 & !controlHolder.IsFixedHeight & (controlHolder.Dock == DockStyle.None | controlHolder.Dock == DockStyle.Bottom))
								{
									controlHolder.SetBounds(controlHolder.Left, controlHolder.Top + A_3, controlHolder.Width, controlHolder.Height - A_3);
								}
								break;
							case O0__O00o0o.OO_.OoOOO___O0.:
								if (controlHolder.Width + A_2 > 14 & !controlHolder.IsFixedWidth & (controlHolder.Dock == DockStyle.None | controlHolder.Dock == DockStyle.Left))
								{
									controlHolder.SetBounds(controlHolder.Left, controlHolder.Top, controlHolder.Width + A_2, controlHolder.Height);
								}
								if (controlHolder.Height - A_3 > 14 & !controlHolder.IsFixedHeight & (controlHolder.Dock == DockStyle.None | controlHolder.Dock == DockStyle.Bottom))
								{
									controlHolder.SetBounds(controlHolder.Left, controlHolder.Top + A_3, controlHolder.Width, controlHolder.Height - A_3);
								}
								break;
							case O0__O00o0o.oo__oOO0_o.0.:
								if (controlHolder.Width - A_2 > 14 & !controlHolder.IsFixedWidth & (controlHolder.Dock == DockStyle.None | controlHolder.Dock == DockStyle.Right))
								{
									controlHolder.SetBounds(controlHolder.Left + A_2, controlHolder.Top, controlHolder.Width - A_2, controlHolder.Height);
								}
								if (controlHolder.Height + A_3 > 14 & !controlHolder.IsFixedHeight & (controlHolder.Dock == DockStyle.None | controlHolder.Dock == DockStyle.Top))
								{
									controlHolder.SetBounds(controlHolder.Left, controlHolder.Top, controlHolder.Width, controlHolder.Height + A_3);
								}
								break;
							case O0__O00o0o.OO._O0.:
								if (controlHolder.Width + A_2 > 14 & !controlHolder.IsFixedWidth & (controlHolder.Dock == DockStyle.None | controlHolder.Dock == DockStyle.Left))
								{
									controlHolder.SetBounds(controlHolder.Left, controlHolder.Top, controlHolder.Width + A_2, controlHolder.Height);
								}
								if (controlHolder.Height + A_3 > 14 & !controlHolder.IsFixedHeight & (controlHolder.Dock == DockStyle.None | controlHolder.Dock == DockStyle.Top))
								{
									controlHolder.SetBounds(controlHolder.Left, controlHolder.Top, controlHolder.Width, controlHolder.Height + A_3);
								}
								break;
							}
							controlHolder.ChildControl.Refresh();
							controlHolder = null;
						}
					}
				}
			}
			finally
			{
				IEnumerator enumerator;
				if (enumerator is IDisposable)
				{
					(enumerator as IDisposable).Dispose();
				}
			}
			if (control != null)
			{
				((O\u3000\u3002\u3000\u3000\u3000o\u3002\u3002\u3002)control.FindForm().MdiParent).O0._0_. = true;
			}
		}

		// Token: 0x060041A3 RID: 16803 RVA: 0x001DAE1C File Offset: 0x001D901C
		public static void <<EMPTY_NAME>>(System.Windows.Forms.TreeView A_0)
		{
			A_0.ImageList = O00O0_oo_.O_._0o_Oo0.();
			System.Windows.Forms.TreeNode treeNode;
			try
			{
				foreach (Table table in OO_00oOO.Tables)
				{
					if (table.Name.StartsWith(OO_00oOO.MainTable.Name))
					{
						treeNode = A_0.Nodes.Add(table.Name, table.Name);
						treeNode.ImageKey = "Table";
						treeNode.SelectedImageKey = treeNode.ImageKey;
						try
						{
							foreach (Col col in table.Cols)
							{
								System.Windows.Forms.TreeNode treeNode2 = treeNode.Nodes.Add(col.Name, col.Name);
								treeNode2.ImageKey = "Column";
								treeNode2.SelectedImageKey = treeNode2.ImageKey;
								treeNode2.Tag = col.DataCol;
							}
						}
						finally
						{
							IEnumerator<Col> enumerator2;
							if (enumerator2 != null)
							{
								enumerator2.Dispose();
							}
						}
					}
				}
			}
			finally
			{
				IEnumerator<Table> enumerator;
				if (enumerator != null)
				{
					enumerator.Dispose();
				}
			}
			try
			{
				foreach (Table table2 in OO_00oOO.Tables)
				{
					if (!table2.Name.StartsWith(OO_00oOO.MainTable.Name))
					{
						treeNode = A_0.Nodes.Add(table2.Name, table2.Name);
						treeNode.ImageKey = "Table";
						treeNode.SelectedImageKey = treeNode.ImageKey;
						try
						{
							foreach (Col col2 in table2.Cols)
							{
								System.Windows.Forms.TreeNode treeNode3 = treeNode.Nodes.Add(col2.Name, col2.Name);
								treeNode3.ImageKey = "Column";
								treeNode3.SelectedImageKey = treeNode3.ImageKey;
								treeNode3.Tag = col2.DataCol;
							}
						}
						finally
						{
							IEnumerator<Col> enumerator4;
							if (enumerator4 != null)
							{
								enumerator4.Dispose();
							}
						}
					}
				}
			}
			finally
			{
				IEnumerator<Table> enumerator3;
				if (enumerator3 != null)
				{
					enumerator3.Dispose();
				}
			}
			o\u3002\u3002\u3002\u3002\u3000\u3002 o_u3002_u3002_u3002_u3002_u3000_u = null;
			try
			{
				foreach (object obj in Application.OpenForms)
				{
					System.Windows.Forms.Form form = (System.Windows.Forms.Form)obj;
					if (form is o\u3002\u3002\u3002\u3002\u3000\u3002)
					{
						o_u3002_u3002_u3002_u3002_u3000_u = (o\u3002\u3002\u3002\u3002\u3000\u3002)form;
						break;
					}
				}
			}
			finally
			{
				IEnumerator enumerator5;
				if (enumerator5 is IDisposable)
				{
					(enumerator5 as IDisposable).Dispose();
				}
			}
			if (o_u3002_u3002_u3002_u3002_u3000_u != null)
			{
				try
				{
					foreach (PropertyBase propertyBase in o_u3002_u3002_u3002_u3002_u3000_u.O._0oO_O0__o..Values)
					{
						if (propertyBase is TableGridProperty)
						{
							TableGridProperty tableGridProperty = (TableGridProperty)propertyBase;
							if (tableGridProperty.TableType != TableTypeEnum.Normal || !tableGridProperty.IsCopy)
							{
								goto IL_38A;
							}
							string relationTable = tableGridProperty.RelationTable;
							if (Operators.CompareString(relationTable, "", true) > 0 && OO_00oOO.Tables.get_Contains(relationTable) && !OO_00oOO.Tables[relationTable].IsRelation)
							{
								string text = o_u3002_u3002_u3002_u3002_u3000_u.O._0oO_O0__o.["Name"].ToString() + "_" + tableGridProperty.Name;
								treeNode = A_0.Nodes.Add(text, text);
								treeNode.ImageKey = "Table";
								treeNode.SelectedImageKey = treeNode.ImageKey;
								try
								{
									foreach (Col col3 in OO_00oOO.Tables[relationTable].Cols)
									{
										System.Windows.Forms.TreeNode treeNode4 = treeNode.Nodes.Add(col3.Name, col3.Name);
										treeNode4.ImageKey = "Column";
										treeNode4.SelectedImageKey = treeNode4.ImageKey;
										treeNode4.Tag = col3.DataCol;
									}
									continue;
								}
								finally
								{
									IEnumerator<Col> enumerator7;
									if (enumerator7 != null)
									{
										enumerator7.Dispose();
									}
								}
								goto IL_38A;
							}
							continue;
							IL_38A:
							if (tableGridProperty.TableType == TableTypeEnum.SQLQuery || tableGridProperty.TableType == TableTypeEnum.SQLTable)
							{
								SQLCommand sqlcommand = new SQLCommand();
								sqlcommand.CommandText = tableGridProperty.SelectString;
								sqlcommand.ConnectionName = tableGridProperty.Connection;
								try
								{
									DataTable dataTable = sqlcommand.oo_0OO__.OOo.();
									string text2 = o_u3002_u3002_u3002_u3002_u3000_u.O._0oO_O0__o.["Name"].ToString() + "_" + tableGridProperty.Name;
									treeNode = A_0.Nodes.Add(text2, text2);
									treeNode.ImageKey = "Table";
									treeNode.SelectedImageKey = treeNode.ImageKey;
									try
									{
										foreach (DataCol dataCol in dataTable.DataCols)
										{
											System.Windows.Forms.TreeNode treeNode5 = treeNode.Nodes.Add(dataCol.Name, dataCol.Name);
											treeNode5.ImageKey = "Column";
											treeNode5.SelectedImageKey = treeNode5.ImageKey;
											treeNode5.Tag = dataCol;
										}
									}
									finally
									{
										IEnumerator<DataCol> enumerator8;
										if (enumerator8 != null)
										{
											enumerator8.Dispose();
										}
									}
								}
								catch (Exception ex)
								{
								}
							}
						}
					}
				}
				finally
				{
					Dictionary<string, PropertyBase>.ValueCollection.Enumerator enumerator6;
					((IDisposable)enumerator6).Dispose();
				}
			}
			treeNode = new System.Windows.Forms.TreeNode();
			treeNode.Text = "全局变量";
			treeNode.Name = treeNode.Text;
			treeNode.ImageKey = "Va";
			treeNode.SelectedImageKey = "Va";
			try
			{
				foreach (object obj2 in OO_00oOO.Vars.VariableTable.Columns)
				{
					DataColumn dataColumn = (DataColumn)obj2;
					if (!dataColumn.ColumnName.ToLower().StartsWith("sys"))
					{
						System.Windows.Forms.TreeNode treeNode6 = treeNode.Nodes.Add(dataColumn.ColumnName, dataColumn.ColumnName);
						treeNode6.ImageKey = "Var";
						treeNode6.SelectedImageKey = "Var";
					}
				}
			}
			finally
			{
				IEnumerator enumerator9;
				if (enumerator9 is IDisposable)
				{
					(enumerator9 as IDisposable).Dispose();
				}
			}
			if (treeNode.GetNodeCount(false) > 0)
			{
				A_0.Nodes.Add(treeNode);
			}
		}

		// Token: 0x060041A4 RID: 16804 RVA: 0x001DB4A8 File Offset: 0x001D96A8
		public static bool <<EMPTY_NAME>>(System.Windows.Forms.TreeView A_0, TreeNodeCollection A_1, string A_2)
		{
			bool result;
			if (A_0.Nodes == A_1 && (Operators.CompareString(A_0.ImageKey, A_2, true) == 0 || Operators.CompareString(A_0.SelectedImageKey, A_2, true) == 0))
			{
				result = true;
			}
			else
			{
				try
				{
					foreach (object obj in A_1)
					{
						System.Windows.Forms.TreeNode treeNode = (System.Windows.Forms.TreeNode)obj;
						if (Operators.CompareString(treeNode.ImageKey, A_2, true) == 0 || Operators.CompareString(treeNode.SelectedImageKey, A_2, true) == 0)
						{
							return true;
						}
						if (treeNode.GetNodeCount(false) > 0 && O_0_OoOoO.O__o0O__oO._.(A_0, treeNode.Nodes, A_2))
						{
							return true;
						}
					}
				}
				finally
				{
					IEnumerator enumerator;
					if (enumerator is IDisposable)
					{
						(enumerator as IDisposable).Dispose();
					}
				}
				result = false;
			}
			return result;
		}

		// Token: 0x060041A5 RID: 16805 RVA: 0x001DB568 File Offset: 0x001D9768
		public static void <<EMPTY_NAME>>(C1TopicBar A_0, string A_1)
		{
			ImageList imageList = new ImageList();
			A_0.Pages.Clear();
			A_0.ImageList = imageList;
			if (Operators.CompareString(A_1, "", true) != 0)
			{
				foreach (string text in A_1.Split(new char[]
				{
					'\f'
				}))
				{
					if (Operators.CompareString(text, "Page", true) == 0)
					{
						bool flag = true;
					}
					else
					{
						bool flag;
						if (flag)
						{
							C1TopicPage c1TopicPage = new C1TopicPage();
							object a_ = new TopicPage(c1TopicPage);
							A_0.Pages.Add(c1TopicPage);
							O__OO0__O.oO_OO0.OOoOO.(a_, text, '\t');
						}
						else
						{
							C1TopicLink c1TopicLink = new C1TopicLink();
							object a_2 = new TopicLink(c1TopicLink);
							A_0.Pages[A_0.Pages.Count - 1].Links.Add(c1TopicLink);
							O__OO0__O.oO_OO0.OOoOO.(a_2, text, '\t');
						}
						flag = false;
					}
				}
			}
		}

		// Token: 0x060041A6 RID: 16806 RVA: 0x001DB644 File Offset: 0x001D9844
		internal static void <<EMPTY_NAME>>(oO0__0Oo0 A_0)
		{
			if (!A_0.o.OoO00OOo0O0o..IsRelation)
			{
				try
				{
					foreach (object obj in Main.O0.oOO00..oO00_.O.().TabPages)
					{
						ooOOoOoOo_O ooOOoOoOo_O = (ooOOoOoOo_O)obj;
						if (Operators.CompareString(ooOOoOoOo_O.Name, A_0.o.OoO00OOo0O0o..Name, true) == 0)
						{
							int num = ooOOoOoOo_O.O.o0ooo_0_oo_.().TabPages.Count - 1;
							for (int i = 0; i <= num; i++)
							{
								if (ooOOoOoOo_O.O.o0ooo_0_oo_.().TabPages[i] is OOo0oo_Ooo)
								{
									A_0.Dock = DockStyle.Fill;
									C1DockingTabPage c1DockingTabPage = ooOOoOoOo_O.O.o0ooo_0_oo_.().TabPages[i];
									for (int j = c1DockingTabPage.Controls.Count - 1; j >= 0; j += -1)
									{
										if (!(c1DockingTabPage.Controls[j] is O0_0_oO0))
										{
											c1DockingTabPage.Controls.Remove(c1DockingTabPage.Controls[j]);
										}
									}
									c1DockingTabPage.Controls.Add(A_0);
									A_0.o.OoO00OOo0O0o..o.____O_.(true, false);
									A_0.BringToFront();
								}
							}
						}
					}
				}
				finally
				{
					IEnumerator enumerator;
					if (enumerator is IDisposable)
					{
						(enumerator as IDisposable).Dispose();
					}
				}
			}
		}

		// Token: 0x060041A7 RID: 16807 RVA: 0x001DB7B4 File Offset: 0x001D99B4
		internal static void <<EMPTY_NAME>>(System.Windows.Forms.Control.ControlCollection A_0, System.Windows.Forms.Control A_1)
		{
			int num;
			int num6;
			object obj6;
			try
			{
				IL_00:
				ProjectData.ClearProjectError();
				num = 1;
				IL_07:
				int num2 = 2;
				bool flag = false;
				IL_0B:
				num2 = 3;
				if (A_1 is C1FlexGrid)
				{
					goto IL_29;
				}
				IL_15:
				num2 = 4;
				if (A_1.DataBindings.Count <= 0)
				{
					goto IL_29;
				}
				IL_25:
				num2 = 5;
				flag = true;
				IL_29:
				num2 = 6;
				if (!(A_1 is oO0__0Oo0))
				{
					goto IL_49D;
				}
				IL_36:
				num2 = 7;
				oO0__0Oo0 oO0__0Oo = (oO0__0Oo0)A_1;
				IL_40:
				num2 = 8;
				oO0__0Oo.o.OoO00OOo0O0o..HideToolTip();
				IL_4E:
				num2 = 9;
				if (oO0__0Oo.o.OoO00OOo0O0o. != OO_00oOO.CurrentTable)
				{
					goto IL_83;
				}
				IL_5F:
				num2 = 10;
				OO_00oOO.CurrentTable = OO_00oOO.MainTable;
				IL_6C:
				num2 = 11;
				OO_00oOO.RaiseSystemEvent(OO_00oOO.MainTable, new SystemEventTypeEnum[]
				{
					SystemEventTypeEnum.CurrentTableChanged
				});
				IL_83:
				num2 = 12;
				if (O_0_OoOoO.O.O___ooo. != BooleanEnum.True)
				{
					goto IL_495;
				}
				IL_91:
				num2 = 13;
				IEnumerator enumerator = ((IEnumerable)oO0__0Oo.Cols).GetEnumerator();
				while (enumerator.MoveNext())
				{
					object obj = enumerator.Current;
					Column column = (Column)obj;
					IL_B5:
					num2 = 14;
					if (column.Editor != null && column.Editor is OoOO_O__oo)
					{
						IL_D5:
						num2 = 15;
						OoOO_O__oo ooOO_O__oo = (OoOO_O__oo)column.Editor;
						IL_E6:
						num2 = 16;
						if (ooOO_O__oo.DropDownForm != null && ooOO_O__oo.DropDownForm.Controls.Count > 0)
						{
							IL_106:
							num2 = 17;
							ooOO_O__oo.DropDownForm.Controls.Clear();
						}
						IL_11A:
						num2 = 18;
						column.Editor = null;
						IL_125:
						num2 = 19;
						if (oO0__0Oo.o.OoO00OOo0O0o..TableType == TableTypeEnum.Normal && !oO0__0Oo.o.OoO00OOo0O0o..IsCopy)
						{
							IL_144:
							num2 = 20;
							oO0__0Oo.o.OoO00OOo0O0o..Cols[column.Name].DropForm = oO0__0Oo.o.OoO00OOo0O0o..Cols[column.Name].DropForm;
						}
					}
					IL_181:
					num2 = 21;
				}
				IL_190:
				num2 = 22;
				if (enumerator is IDisposable)
				{
					(enumerator as IDisposable).Dispose();
				}
				IL_1A8:
				num2 = 23;
				if (oO0__0Oo.o.OoO00OOo0O0o..TableType == TableTypeEnum.Normal)
				{
					goto IL_353;
				}
				IL_1BC:
				num2 = 24;
				bool a_ = OO_00oOO.SystemReady;
				IL_1C6:
				num2 = 25;
				OO_00oOO.SystemReady = false;
				IL_1CF:
				num2 = 26;
				string text = oO0__0Oo.o.OoO00OOo0O0o..Name;
				IL_1E0:
				num2 = 27;
				DataTable dataTable = OO_00oOO.DataTables[text].BaseTable;
				IL_1F6:
				num2 = 28;
				IEnumerator<Relation> enumerator2 = OO_00oOO.Relations.GetEnumerator();
				while (enumerator2.MoveNext())
				{
					Relation relation = enumerator2.Current;
					IL_210:
					num2 = 29;
					if (relation.ParentTable.BaseTable == dataTable || relation.ChildTable.BaseTable == dataTable)
					{
						IL_233:
						num2 = 30;
						OO_00oOO.Relations.Delete(relation.Name);
					}
					IL_247:
					num2 = 31;
				}
				IL_253:
				num2 = 32;
				if (enumerator2 != null)
				{
					enumerator2.Dispose();
				}
				IL_261:
				num2 = 33;
				O__OO0__O.Oo_.o_00oo.(oO0__0Oo.o.OoO00OOo0O0o.);
				IL_270:
				num2 = 34;
				OO_00oOO.Tables.o0Oo._0o.(text);
				IL_27F:
				num2 = 35;
				O00O0_oo_.o.0_o0.().Remove(text);
				IL_28F:
				num2 = 36;
				OO_00oOO.DataTables.o_o0O_00_O.o0.(text);
				IL_29E:
				num2 = 37;
				if (!O00O0_oo_.o0._OO.().Tables.Contains(text))
				{
					goto IL_2C8;
				}
				IL_2B4:
				num2 = 38;
				O00O0_oo_.o0._OO.().Tables.Remove(text);
				IL_2C8:
				num2 = 39;
				oO0__0Oo.SetDataBinding(null, null);
				IL_2D4:
				num2 = 40;
				oO0__0Oo.o.OoO00OOo0O0o..View.Dispose();
				IL_2E8:
				num2 = 41;
				oO0__0Oo.o.OoO00OOo0O0o..foxGrid = null;
				IL_2F8:
				num2 = 42;
				oO0__0Oo.o.OoO00OOo0O0o. = null;
				IL_303:
				num2 = 43;
				oO0__0Oo.O0_o_0__o.0O.();
				IL_30D:
				num2 = 44;
				oO0__0Oo.Controls.Clear();
				IL_31C:
				num2 = 45;
				dataTable.Rows.Clear();
				IL_32B:
				num2 = 46;
				dataTable.Reset();
				IL_335:
				num2 = 47;
				dataTable.Dispose();
				IL_33F:
				num2 = 48;
				flag = true;
				IL_344:
				num2 = 49;
				OO_00oOO.SystemReady = a_;
				goto IL_474;
				IL_353:
				num2 = 51;
				if (!oO0__0Oo.o.OoO00OOo0O0o..View.O_O_OoO.0O.())
				{
					goto IL_46A;
				}
				IL_36C:
				num2 = 52;
				bool a_2 = OO_00oOO.SystemReady;
				IL_376:
				num2 = 53;
				OO_00oOO.SystemReady = false;
				IL_37F:
				num2 = 54;
				int @fixed = oO0__0Oo.Cols.Fixed;
				int num3 = oO0__0Oo.Cols.Count - 1;
				for (int i = @fixed; i <= num3; i++)
				{
					IL_3A2:
					num2 = 55;
					oO0__0Oo.Cols[i].Editor = null;
					IL_3B9:
					num2 = 56;
				}
				IL_3C8:
				num2 = 57;
				OO_00oOO.Tables.o0Oo._0o.(oO0__0Oo.o.OoO00OOo0O0o..View.oo0O.oo_O0__O.());
				IL_3E6:
				num2 = 58;
				O00O0_oo_.o.0_o0.().Remove(oO0__0Oo.o.OoO00OOo0O0o..View.oo0O.oo_O0__O.());
				IL_405:
				num2 = 59;
				oO0__0Oo.SetDataBinding(null, null);
				IL_411:
				num2 = 60;
				oO0__0Oo.o.OoO00OOo0O0o..View.Dispose();
				IL_425:
				num2 = 61;
				oO0__0Oo.o.OoO00OOo0O0o..foxGrid = null;
				IL_435:
				num2 = 62;
				oO0__0Oo.o.OoO00OOo0O0o. = null;
				IL_440:
				num2 = 63;
				oO0__0Oo.O0_o_0__o.0O.();
				IL_44A:
				num2 = 64;
				oO0__0Oo.Controls.Clear();
				IL_459:
				num2 = 65;
				flag = true;
				IL_45E:
				num2 = 66;
				OO_00oOO.SystemReady = a_2;
				goto IL_474;
				IL_46A:
				num2 = 68;
				A_1.Visible = true;
				IL_474:
				num2 = 69;
				if (oO0__0Oo.Controls.Count <= 0)
				{
					goto IL_495;
				}
				IL_486:
				num2 = 70;
				oO0__0Oo.Controls.Clear();
				IL_495:
				oO0__0Oo = null;
				goto IL_C26;
				IL_49D:
				num2 = 73;
				if (!(A_1 is WebViewer))
				{
					goto IL_51E;
				}
				IL_4A8:
				num2 = 74;
				((WebViewer)A_1).NavigateToString("");
				IL_4BB:
				num2 = 75;
				((WebViewer)A_1).Stop();
				IL_4C9:
				num2 = 76;
				if (((WebViewer)A_1).CoreWebView2 == null)
				{
					goto IL_4EC;
				}
				IL_4D9:
				num2 = 77;
				((WebViewer)A_1).CoreWebView2.Stop();
				IL_4EC:
				num2 = 78;
				if (A_1.Parent == null)
				{
					goto IL_50B;
				}
				IL_4F7:
				num2 = 79;
				A_1.Parent.Controls.Remove(A_1);
				IL_50B:
				num2 = 80;
				((WebViewer)A_1).Dispose();
				goto IL_C26;
				IL_51E:
				num2 = 82;
				if (!(A_1 is O0_OooO_o__))
				{
					goto IL_608;
				}
				IL_52C:
				num2 = 83;
				O0_OooO_o__ o0_OooO_o__ = (O0_OooO_o__)A_1;
				IL_537:
				num2 = 84;
				int num4 = o0_OooO_o__.Rows.Count - 1;
				for (int j = 0; j <= num4; j++)
				{
					IL_552:
					num2 = 85;
					System.Windows.Forms.Control editor = o0_OooO_o__.GetCellRange(j, 1).StyleNew.Editor;
					IL_56F:
					num2 = 86;
					if (editor != null && editor is OoOO_O__oo)
					{
						IL_57F:
						num2 = 87;
						OoOO_O__oo ooOO_O__oo2 = (OoOO_O__oo)editor;
						IL_58B:
						num2 = 88;
						if (ooOO_O__oo2.DropDownForm != null && ooOO_O__oo2.DropDownForm.Controls.Count > 0)
						{
							IL_5AB:
							num2 = 89;
							ooOO_O__oo2.DropDownForm.Controls.Clear();
						}
						IL_5BF:
						num2 = 90;
						o0_OooO_o__.GetCellRange(j, 1).StyleNew.Editor = null;
					}
					IL_5DB:
					num2 = 91;
				}
				IL_5ED:
				num2 = 92;
				o0_OooO_o__.o0O.0oo0.(null);
				IL_5F8:
				num2 = 93;
				o0_OooO_o__.o0O.0oo0.(null);
				goto IL_C26;
				IL_608:
				num2 = 95;
				if (!(A_1 is FileManager))
				{
					goto IL_644;
				}
				IL_613:
				num2 = 96;
				if (!((FileManager)A_1).oO_oo._O00O.)
				{
					goto IL_C26;
				}
				IL_626:
				num2 = 97;
				((FileManager)A_1).ReadOnly = BooleanEnum.Default;
				IL_635:
				num2 = 98;
				A_1.Visible = true;
				goto IL_C26;
				IL_644:
				num2 = 100;
				if (!(A_1 is PictureViewer))
				{
					goto IL_693;
				}
				IL_64F:
				num2 = 101;
				if (!((PictureViewer)A_1).o.o0__0.)
				{
					goto IL_C26;
				}
				IL_662:
				num2 = 102;
				((PictureViewer)A_1).ReadOnly = BooleanEnum.Default;
				IL_671:
				num2 = 103;
				((PictureViewer)A_1).ImageFiles = "";
				IL_684:
				num2 = 104;
				A_1.Visible = true;
				goto IL_C26;
				IL_693:
				num2 = 106;
				if (!(A_1 is oO_))
				{
					goto IL_6CF;
				}
				IL_69E:
				num2 = 107;
				if (!((oO_)A_1).O0OO0.oo.)
				{
					goto IL_C26;
				}
				IL_6B1:
				num2 = 108;
				((oO_)A_1).ooo0.oo_.(BooleanEnum.Default);
				IL_6C0:
				num2 = 109;
				A_1.Visible = true;
				goto IL_C26;
				IL_6CF:
				num2 = 111;
				if (!(A_1 is System.Windows.Forms.WebBrowser))
				{
					goto IL_6E8;
				}
				IL_6DA:
				num2 = 112;
				A_1.Dispose();
				goto IL_C26;
				IL_6E8:
				num2 = 114;
				if (!(A_1 is C1TopicBar))
				{
					goto IL_7CA;
				}
				IL_6F6:
				num2 = 115;
				C1TopicBar c1TopicBar = (C1TopicBar)A_1;
				IL_701:
				num2 = 116;
				if (c1TopicBar.ImageList == null)
				{
					goto IL_730;
				}
				IL_70D:
				num2 = 117;
				c1TopicBar.ImageList.Images.Clear();
				IL_721:
				num2 = 118;
				c1TopicBar.ImageList.Dispose();
				IL_730:
				num2 = 119;
				IEnumerator enumerator3 = c1TopicBar.Pages.GetEnumerator();
				while (enumerator3.MoveNext())
				{
					object obj2 = enumerator3.Current;
					C1TopicPage c1TopicPage = (C1TopicPage)obj2;
					IL_751:
					num2 = 120;
					if (c1TopicPage.ImageList != null)
					{
						IL_75D:
						num2 = 121;
						c1TopicPage.ImageList.Images.Clear();
						IL_771:
						num2 = 122;
						c1TopicPage.ImageList.Dispose();
					}
					IL_780:
					num2 = 123;
					c1TopicPage.Links.Clear();
					IL_78F:
					num2 = 124;
				}
				IL_79B:
				num2 = 125;
				if (enumerator3 is IDisposable)
				{
					(enumerator3 as IDisposable).Dispose();
				}
				IL_7B3:
				num2 = 126;
				c1TopicBar.Pages.Clear();
				IL_7C2:
				c1TopicBar = null;
				goto IL_C26;
				IL_7CA:
				num2 = 129;
				if (!(A_1 is System.Windows.Forms.TreeView))
				{
					goto IL_838;
				}
				IL_7D8:
				num2 = 130;
				System.Windows.Forms.TreeView treeView = (System.Windows.Forms.TreeView)A_1;
				IL_7E6:
				num2 = 131;
				if (treeView.ImageList == null)
				{
					goto IL_81E;
				}
				IL_7F5:
				num2 = 132;
				treeView.ImageList.Images.Clear();
				IL_80C:
				num2 = 133;
				treeView.ImageList.Dispose();
				IL_81E:
				num2 = 134;
				treeView.Nodes.Clear();
				IL_830:
				treeView = null;
				goto IL_C26;
				IL_838:
				num2 = 137;
				if (!(A_1 is O_oooO_ooOO))
				{
					goto IL_866;
				}
				IL_846:
				num2 = 138;
				((O_oooO_ooOO)A_1).O0__O_.0.().Nodes.Clear();
				goto IL_C26;
				IL_866:
				num2 = 140;
				if (!(A_1 is C1FlexViewer))
				{
					goto IL_8BD;
				}
				IL_874:
				num2 = 141;
				C1FlexViewer c1FlexViewer = (C1FlexViewer)A_1;
				IL_882:
				num2 = 142;
				if (c1FlexViewer.DocumentSource == null)
				{
					goto IL_C26;
				}
				IL_894:
				num2 = 143;
				c1FlexViewer.DocumentSource.ClearContent();
				IL_8A6:
				num2 = 144;
				c1FlexViewer.DocumentSource.Dispose();
				goto IL_C26;
				IL_8BD:
				num2 = 146;
				if (!(A_1 is O0o__o_0O_))
				{
					goto IL_921;
				}
				IL_8CB:
				num2 = 147;
				O0o__o_0O_ o0o__o_0O_ = (O0o__o_0O_)A_1;
				IL_8D9:
				num2 = 148;
				o0o__o_0O_.Items.Clear();
				IL_8EB:
				num2 = 149;
				o0o__o_0O_.LargeImageList.Images.Clear();
				IL_902:
				num2 = 150;
				o0o__o_0O_.SmallImageList.Images.Clear();
				IL_919:
				o0o__o_0O_ = null;
				goto IL_C26;
				IL_921:
				num2 = 153;
				if (!(A_1 is OoOO_O__oo))
				{
					goto IL_97F;
				}
				IL_92F:
				num2 = 154;
				OoOO_O__oo ooOO_O__oo3 = (OoOO_O__oo)A_1;
				IL_93D:
				num2 = 155;
				if (ooOO_O__oo3.DropDownForm == null || ooOO_O__oo3.DropDownForm.Controls.Count <= 0)
				{
					goto IL_977;
				}
				IL_960:
				num2 = 156;
				ooOO_O__oo3.DropDownForm.Controls.Clear();
				IL_977:
				ooOO_O__oo3 = null;
				goto IL_C26;
				IL_97F:
				num2 = 159;
				if (!(A_1 is GeoMap))
				{
					goto IL_9C3;
				}
				IL_98D:
				num2 = 160;
				GeoMap geoMap = (GeoMap)A_1;
				IL_99B:
				num2 = 161;
				geoMap.oO0oO.00Oo..Clear();
				IL_9AD:
				num2 = 162;
				geoMap.oO0oO.00Oo. = null;
				IL_9BB:
				geoMap = null;
				goto IL_C26;
				IL_9C3:
				num2 = 165;
				O_0_OoOoO.oOo.o_.(A_1);
				IL_9CF:
				num2 = 166;
				if (!(A_1 is C1NavBar))
				{
					goto IL_A53;
				}
				IL_9DD:
				num2 = 167;
				C1NavBar c1NavBar = (C1NavBar)A_1;
				IL_9EB:
				num2 = 168;
				IEnumerator enumerator4 = c1NavBar.Panels.GetEnumerator();
				while (enumerator4.MoveNext())
				{
					object obj3 = enumerator4.Current;
					C1NavBarPanel c1NavBarPanel = (C1NavBarPanel)obj3;
					IL_A0F:
					num2 = 169;
					O_0_OoOoO.O__o0O__oO._.(c1NavBarPanel.Controls);
					IL_A21:
					num2 = 170;
				}
				IL_A30:
				num2 = 171;
				if (enumerator4 is IDisposable)
				{
					(enumerator4 as IDisposable).Dispose();
				}
				IL_A4B:
				c1NavBar = null;
				goto IL_C26;
				IL_A53:
				num2 = 174;
				if (!(A_1 is C1NavBar))
				{
					goto IL_AD7;
				}
				IL_A61:
				num2 = 175;
				C1DockingTab c1DockingTab = (C1DockingTab)A_1;
				IL_A6F:
				num2 = 176;
				IEnumerator enumerator5 = c1DockingTab.TabPages.GetEnumerator();
				while (enumerator5.MoveNext())
				{
					object obj4 = enumerator5.Current;
					C1DockingTabPage c1DockingTabPage = (C1DockingTabPage)obj4;
					IL_A93:
					num2 = 177;
					O_0_OoOoO.O__o0O__oO._.(c1DockingTabPage.Controls);
					IL_AA5:
					num2 = 178;
				}
				IL_AB4:
				num2 = 179;
				if (enumerator5 is IDisposable)
				{
					(enumerator5 as IDisposable).Dispose();
				}
				IL_ACF:
				c1DockingTab = null;
				goto IL_C26;
				IL_AD7:
				num2 = 182;
				if (!(A_1 is System.Windows.Forms.SplitContainer))
				{
					goto IL_B29;
				}
				IL_AE5:
				num2 = 183;
				System.Windows.Forms.SplitContainer splitContainer = (System.Windows.Forms.SplitContainer)A_1;
				IL_AF3:
				num2 = 184;
				O_0_OoOoO.O__o0O__oO._.(splitContainer.Panel1.Controls);
				IL_B0A:
				num2 = 185;
				O_0_OoOoO.O__o0O__oO._.(splitContainer.Panel2.Controls);
				IL_B21:
				splitContainer = null;
				goto IL_C26;
				IL_B29:
				num2 = 188;
				if (!(A_1 is C1DockingTab))
				{
					goto IL_C15;
				}
				IL_B3A:
				num2 = 189;
				C1DockingTab c1DockingTab2 = (C1DockingTab)A_1;
				IL_B48:
				num2 = 190;
				IEnumerator enumerator6 = c1DockingTab2.TabPages.GetEnumerator();
				while (enumerator6.MoveNext())
				{
					object obj5 = enumerator6.Current;
					C1DockingTabPage c1DockingTabPage2 = (C1DockingTabPage)obj5;
					IL_B6C:
					num2 = 191;
					O_0_OoOoO.O__o0O__oO._.(c1DockingTabPage2.Controls);
					IL_B7E:
					num2 = 192;
				}
				IL_B8D:
				num2 = 193;
				if (enumerator6 is IDisposable)
				{
					(enumerator6 as IDisposable).Dispose();
				}
				IL_BA8:
				num2 = 194;
				for (int k = c1DockingTab2.TabPages.Count - 1; k <= 0; k++)
				{
					IL_BC0:
					num2 = 195;
					C1DockingTabPage c1DockingTabPage3 = c1DockingTab2.TabPages[k];
					IL_BD6:
					num2 = 196;
					c1DockingTab2.TabPages.RemoveAt(k);
					IL_BEA:
					num2 = 197;
					c1DockingTabPage3.Dispose();
					IL_BF7:
					num2 = 198;
				}
				IL_C08:
				c1DockingTab2 = null;
				IL_C0B:
				num2 = 200;
				flag = true;
				goto IL_C26;
				IL_C15:
				num2 = 202;
				O_0_OoOoO.O__o0O__oO._.(A_1.Controls);
				IL_C26:
				num2 = 203;
				A_1.DataBindings.Clear();
				IL_C37:
				num2 = 204;
				if (A_1 is oO0__0Oo0)
				{
					goto IL_C52;
				}
				IL_C45:
				num2 = 206;
				A_1.CausesValidation = false;
				IL_C52:
				num2 = 207;
				A_0.Remove(A_1);
				IL_C5F:
				num2 = 208;
				if (!flag)
				{
					goto IL_CE5;
				}
				IL_C68:
				num2 = 209;
				if (!(A_1 is oO0__0Oo0))
				{
					goto IL_CD9;
				}
				IL_C76:
				num2 = 210;
				oO0__0Oo0 oO0__0Oo2 = (oO0__0Oo0)A_1;
				IL_C84:
				num2 = 211;
				Main.O0.oOO00..O.O_____00.(new object[]
				{
					A_1
				});
				IL_C9E:
				num2 = 212;
				oO0__0Oo2.Styles.Clear();
				IL_CB0:
				num2 = 213;
				oO0__0Oo2.Rows.Count = 0;
				IL_CC3:
				num2 = 214;
				oO0__0Oo2.Cols.Count = 0;
				IL_CD6:
				oO0__0Oo2 = null;
				IL_CD9:
				num2 = 216;
				A_1.Dispose();
				IL_CE5:
				goto IL_109B;
				IL_CEA:
				int num5 = num6 + 1;
				num6 = 0;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num5);
				IL_105C:
				goto IL_1090;
				IL_105E:
				num6 = num2;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num);
				IL_106E:;
			}
			catch when (endfilter(obj6 is Exception & num != 0 & num6 == 0))
			{
				Exception ex = (Exception)obj7;
				goto IL_105E;
			}
			IL_1090:
			throw ProjectData.CreateProjectError(-2146828237);
			IL_109B:
			if (num6 != 0)
			{
				ProjectData.ClearProjectError();
			}
		}

		// Token: 0x060041A8 RID: 16808 RVA: 0x001DC880 File Offset: 0x001DAA80
		internal static void <<EMPTY_NAME>>(System.Windows.Forms.Control.ControlCollection A_0)
		{
			for (int i = A_0.Count - 1; i >= 0; i += -1)
			{
				System.Windows.Forms.Control a_ = A_0[i];
				O_0_OoOoO.O__o0O__oO._.(A_0, a_);
			}
		}

		// Token: 0x060041A9 RID: 16809 RVA: 0x001DC8B0 File Offset: 0x001DAAB0
		internal static void <<EMPTY_NAME>>(System.Windows.Forms.Control A_0)
		{
			if (A_0 is O_0Oo_00o)
			{
				O_0Oo_00o o_0Oo_00o = (O_0Oo_00o)A_0;
				if (o_0Oo_00o.O_OO_0O.oo.() != null)
				{
					MarshalByValueComponent marshalByValueComponent = (DataView)o_0Oo_00o.O_OO_0O.oo.();
					o_0Oo_00o.Oo0.O00Oo0O_0o.(null);
					marshalByValueComponent.Dispose();
				}
			}
			else if (A_0 is oo00o0o_00O)
			{
				oo00o0o_00O oo00o0o_00O = (oo00o0o_00O)A_0;
				if (oo00o0o_00O.ooOO_00___O.o.() != null)
				{
					MarshalByValueComponent marshalByValueComponent2 = (DataView)oo00o0o_00O.ooOO_00___O.o.();
					oo00o0o_00O.O__._Oo00_.(null);
					marshalByValueComponent2.Dispose();
				}
			}
			else if (A_0 is CustomCheckedListBox)
			{
				CustomCheckedListBox customCheckedListBox = (CustomCheckedListBox)A_0;
				if (customCheckedListBox.DataSource != null)
				{
					MarshalByValueComponent marshalByValueComponent3 = (DataView)customCheckedListBox.DataSource;
					customCheckedListBox.DataSource = null;
					marshalByValueComponent3.Dispose();
				}
			}
			else if (A_0 is CustomListBox)
			{
				CustomListBox customListBox = (CustomListBox)A_0;
				if (customListBox.DataSource != null)
				{
					MarshalByValueComponent marshalByValueComponent4 = (DataView)customListBox.DataSource;
					customListBox.DataSource = null;
					marshalByValueComponent4.Dispose();
				}
			}
			if (O_0_OoOoO.o00._o. == BooleanEnum.Default)
			{
				O_0_OoOoO.o00._o. = BooleanEnum.True;
				ProjectProperty o__o00o0.Ooo. = O00O0_oo_.O__o00o0.Ooo.;
				if (Operators.CompareString(Conversions.ToString(typeof(ProjectProperty).GetProperty(OooOOo.OOo0Ooo__o_.oO. + "Name", BindingFlags.Instance | BindingFlags.Public).GetValue(O00O0_oo_.O__o00o0.Ooo., null)), O00O0_oo_.o.Oo_., true) != 0)
				{
					OleDbCommand oleDbCommand = new OleDbCommand("Update [" + o0oO0O0_0__.o_o_oOo_O_._.() + "] Set [Name] =  [Name] + '\n'", O00O0_oo_.O_._0o_Oo0.());
					O00O0_oo_.O_._0o_Oo0.().Open();
					oleDbCommand.ExecuteNonQuery();
					O00O0_oo_.O_._0o_Oo0.().Close();
				}
			}
		}

		// Token: 0x060041AA RID: 16810 RVA: 0x001DCA13 File Offset: 0x001DAC13
		public static void <<EMPTY_NAME>>(System.Windows.Forms.Control A_0)
		{
			for (A_0 = A_0.Parent; A_0 != null; A_0 = A_0.Parent)
			{
				if (A_0 is FormPanel)
				{
					((FormPanel)A_0).PrintPropExtender1.Refresh();
					return;
				}
			}
		}

		// Token: 0x060041AB RID: 16811 RVA: 0x001DCA44 File Offset: 0x001DAC44
		public static void <<EMPTY_NAME>>(System.Windows.Forms.Control A_0)
		{
			if (A_0.DataBindings.Count > 0)
			{
				if (A_0 is C1TextBox && ((C1TextBox)A_0).UpdateValueWithCurrentText())
				{
					A_0.DataBindings[0].WriteValue();
				}
				if (A_0.DataBindings[0].BindingManagerBase.Count > 0)
				{
					object objectValue = RuntimeHelpers.GetObjectValue(A_0.DataBindings[0].BindingManagerBase.Current);
					if (objectValue != null)
					{
						((DataRowView)objectValue).Row.EndEdit();
					}
				}
			}
		}

		// Token: 0x060041AC RID: 16812 RVA: 0x001DCAD0 File Offset: 0x001DACD0
		internal static void <<EMPTY_NAME>>(TreeNodeCollection A_0, ref string A_1)
		{
			try
			{
				foreach (object obj in A_0)
				{
					System.Windows.Forms.TreeNode treeNode = (System.Windows.Forms.TreeNode)obj;
					CustomTreeNodeProperty a_ = new CustomTreeNodeProperty((oOOoO_)treeNode);
					if (Operators.CompareString(A_1, "", true) != 0)
					{
						A_1 += "\f";
					}
					A_1 += O__OO0__O.O.__.(a_, false, '\t', false).Replace("\f", "");
					if (treeNode.Nodes.Count > 0)
					{
						A_1 += "\fInner";
						O_0_OoOoO.oo_._0o.(treeNode.Nodes, ref A_1);
						A_1 += "\fOuter";
					}
				}
			}
			finally
			{
				IEnumerator enumerator;
				if (enumerator is IDisposable)
				{
					(enumerator as IDisposable).Dispose();
				}
			}
		}

		// Token: 0x060041AD RID: 16813 RVA: 0x001DCBA8 File Offset: 0x001DADA8
		internal static void <<EMPTY_NAME>>(TreeNodeCollection A_0, ref string A_1)
		{
			try
			{
				foreach (object obj in A_0)
				{
					System.Windows.Forms.TreeNode treeNode = (System.Windows.Forms.TreeNode)obj;
					SimpleNodeProperty a_ = new SimpleNodeProperty((oOOoO_)treeNode);
					if (Operators.CompareString(A_1, "", true) != 0)
					{
						A_1 += "\f";
					}
					A_1 += O__OO0__O.O.__.(a_, false, '\t', false).Replace("\f", "");
					if (treeNode.Nodes.Count > 0)
					{
						A_1 += "\fInner";
						O_0_OoOoO.O__o0O__oO._.(treeNode.Nodes, ref A_1);
						A_1 += "\fOuter";
					}
				}
			}
			finally
			{
				IEnumerator enumerator;
				if (enumerator is IDisposable)
				{
					(enumerator as IDisposable).Dispose();
				}
			}
		}

		// Token: 0x060041AE RID: 16814 RVA: 0x001DCC80 File Offset: 0x001DAE80
		internal static void <<EMPTY_NAME>>(System.Windows.Forms.TreeView A_0, DataTable A_1, string A_2, string A_3, string A_4, string A_5, bool A_6 = true)
		{
			A_0.Nodes.Clear();
			string text = "";
			if (A_4 == null)
			{
				A_4 = "";
			}
			string[] array = A_4.Split(new char[]
			{
				'|'
			}, StringSplitOptions.RemoveEmptyEntries);
			string[] array2 = A_5.Split(new char[]
			{
				'|'
			}, StringSplitOptions.RemoveEmptyEntries);
			foreach (string text2 in array)
			{
				if (!A_1.Columns.Contains(text2))
				{
					MessageBox.Show("无效列名：" + text2, "提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
					return;
				}
			}
			foreach (string text3 in array2)
			{
				if (!A_1.Columns.Contains(text3))
				{
					MessageBox.Show("无效列名：" + text3, "提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
					return;
				}
				if (Operators.CompareString(text, "", true) > 0)
				{
					text += ",";
				}
				text += text3;
			}
			Operators.CompareString(A_2, "", true);
			if (Operators.CompareString(A_3, "", true) > 0)
			{
				text = A_3;
			}
			DataView dataView = new DataView(A_1, "", "", DataViewRowState.CurrentRows);
			try
			{
				dataView.RowFilter = A_2;
				dataView.Sort = text;
			}
			catch (Exception a_)
			{
				O0_0_O__.o0OOo__._o.(a_, "");
			}
			TreeNodeCollection nodes = A_0.Nodes;
			if (dataView.Count != 0)
			{
				A_0.BeginUpdate();
				int num = dataView.Count - 1;
				for (int k = 0; k <= num; k++)
				{
					nodes = A_0.Nodes;
					bool flag = false;
					int num2 = array2.Length - 1;
					int num3 = 0;
					while (num3 <= num2 && Operators.CompareString(dataView[k].Row[array2[num3]].ToString(), "", true) != 0 && (num3 <= 0 || Operators.CompareString(dataView[k].Row[array2[num3 - 1]].ToString(), "", true) != 0))
					{
						string text4;
						if (A_1.Columns[array2[num3]].DataType == typeof(DateTime))
						{
							DateTime dateTime = Conversions.ToDate(dataView[k][array2[num3]]);
							if (DateTime.Compare(dateTime, dateTime.Date) == 0)
							{
								text4 = Strings.Format(dateTime, "yyyy-MM-dd");
							}
							else if (dateTime.Second == 0)
							{
								text4 = Strings.Format(dateTime, "yyyy-MM-dd HH:mm");
							}
							else
							{
								text4 = Strings.Format(dateTime, "yyyy-MM-dd HH:mm:ss");
							}
						}
						else
						{
							text4 = dataView[k][array2[num3]].ToString();
							if (Operators.CompareString(text4, "", true) > 0)
							{
								text4 = text4.Trim();
							}
						}
						if (Operators.CompareString(text4, "", true) != 0)
						{
							if (!flag && k > 0 && string.Compare(dataView[k][array2[num3]].ToString(), dataView[k - 1][array2[num3]].ToString(), true) == 0 && (num3 == 0 || string.Compare(dataView[k][array2[num3 - 1]].ToString(), dataView[k - 1][array2[num3 - 1]].ToString(), true) == 0))
							{
								if (num3 < array2.Length - 1)
								{
									nodes = nodes[text4].Nodes;
								}
							}
							else if (nodes.ContainsKey(text4))
							{
								oOOoO_ oOOoO_ = (oOOoO_)nodes[text4];
								nodes = oOOoO_.Nodes;
							}
							else
							{
								flag = true;
								oOOoO_ oOOoO_ = new oOOoO_();
								oOOoO_.Text = text4;
								oOOoO_.Name = oOOoO_.Text;
								nodes.Add(oOOoO_);
								nodes = oOOoO_.Nodes;
								if (A_6)
								{
									if (array.Length > 0)
									{
										if (num3 == array2.Length - 1)
										{
											string text5 = "";
											foreach (string property in array)
											{
												text5 = text5 + "\t" + dataView[k][property].ToString();
											}
											oOOoO_.Tag = text5.Trim(new char[]
											{
												'\t'
											});
										}
									}
									else
									{
										oOOoO_.Tag = dataView[k].Row;
									}
								}
							}
						}
						num3++;
					}
				}
				A_0.EndUpdate();
			}
		}

		// Token: 0x060041AF RID: 16815 RVA: 0x001DD118 File Offset: 0x001DB318
		public static ChildrenCollection <<EMPTY_NAME>>(System.Windows.Forms.Control A_0)
		{
			System.Windows.Forms.Control control = A_0;
			ChildrenCollection childrenCollection = new ChildrenCollection();
			while (!(A_0 is FormPanel))
			{
				A_0 = A_0.Parent;
			}
			Foxtable.WinForm.Form form = OO_00oOO.Forms[A_0.Name];
			try
			{
				foreach (object obj in control.Controls)
				{
					Foxtable.WinForm.Control control2 = oooO0.O_0.Oo_00.((System.Windows.Forms.Control)obj);
					if (control2 != null)
					{
						childrenCollection.Add(control2);
					}
				}
			}
			finally
			{
				IEnumerator enumerator;
				if (enumerator is IDisposable)
				{
					(enumerator as IDisposable).Dispose();
				}
			}
			return childrenCollection;
		}

		// Token: 0x060041B0 RID: 16816 RVA: 0x001DD1A8 File Offset: 0x001DB3A8
		internal static bool <<EMPTY_NAME>>(System.Windows.Forms.Control A_0, string A_1)
		{
			Assembly assembly = null;
			for (System.Windows.Forms.Control parent = A_0.Parent; parent != null; parent = parent.Parent)
			{
				if (parent is FormPanel)
				{
					assembly = OO_00oOO.Forms[parent.Name].O0_o_O.oOo.;
					break;
				}
			}
			bool result;
			if (assembly == null)
			{
				result = false;
			}
			else
			{
				A_1 = OooOOo.o_o_.O_.(A_1);
				result = (assembly.GetType("UserCode").GetMethod(A_1) != null);
			}
			return result;
		}

		// Token: 0x060041B1 RID: 16817 RVA: 0x001DD210 File Offset: 0x001DB410
		internal static void <<EMPTY_NAME>>(System.Windows.Forms.Control A_0)
		{
			System.Windows.Forms.Control parent = A_0.Parent;
			while (parent != null)
			{
				if (parent is FormPanel)
				{
					string error = ((FormPanel)parent).ErrorProvider1.GetError(A_0);
					if (error != null)
					{
						FormPanel formPanel = (FormPanel)parent;
						formPanel.oO0_o_._. = A_0;
						formPanel.oO0_o_._. = error;
						return;
					}
				}
				else
				{
					parent = parent.Parent;
				}
			}
		}

		// Token: 0x04001AF3 RID: 6899
		private static BooleanEnum <<EMPTY_NAME>> = BooleanEnum.Default;

		// Token: 0x04001AF4 RID: 6900
		private static BooleanEnum <<EMPTY_NAME>> = BooleanEnum.True;

		// Token: 0x04001AF5 RID: 6901
		private static Type <<EMPTY_NAME>>;

		// Token: 0x04001AF6 RID: 6902
		private static MethodInfo <<EMPTY_NAME>>;

		// Token: 0x04001AF7 RID: 6903
		private static bool <<EMPTY_NAME>>;
	}
}
