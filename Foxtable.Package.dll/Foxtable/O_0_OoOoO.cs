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
	// Token: 0x020003EE RID: 1006
	internal class O_0_OoOoO
	{
		// Token: 0x06003F2A RID: 16170 RVA: 0x001B3A94 File Offset: 0x001B1C94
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

		// Token: 0x06003F2B RID: 16171 RVA: 0x001B3C3C File Offset: 0x001B1E3C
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

		// Token: 0x06003F2C RID: 16172 RVA: 0x001B3DE4 File Offset: 0x001B1FE4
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

		// Token: 0x06003F2D RID: 16173 RVA: 0x001B3F58 File Offset: 0x001B2158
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

		// Token: 0x06003F2E RID: 16174 RVA: 0x001B4120 File Offset: 0x001B2320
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

		// Token: 0x06003F2F RID: 16175 RVA: 0x001B42F4 File Offset: 0x001B24F4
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

		// Token: 0x06003F30 RID: 16176 RVA: 0x001B44F0 File Offset: 0x001B26F0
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

		// Token: 0x06003F31 RID: 16177 RVA: 0x001B4710 File Offset: 0x001B2910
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

		// Token: 0x06003F32 RID: 16178 RVA: 0x001B496C File Offset: 0x001B2B6C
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

		// Token: 0x06003F33 RID: 16179 RVA: 0x001B4BEC File Offset: 0x001B2DEC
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

		// Token: 0x06003F34 RID: 16180 RVA: 0x001B4FB8 File Offset: 0x001B31B8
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

		// Token: 0x06003F35 RID: 16181 RVA: 0x001B5260 File Offset: 0x001B3460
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

		// Token: 0x06003F36 RID: 16182 RVA: 0x001B58B4 File Offset: 0x001B3AB4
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

		// Token: 0x06003F37 RID: 16183 RVA: 0x001B5F40 File Offset: 0x001B4140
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

		// Token: 0x06003F38 RID: 16184 RVA: 0x001B6000 File Offset: 0x001B4200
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

		// Token: 0x06003F39 RID: 16185 RVA: 0x001B60DC File Offset: 0x001B42DC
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

		// Token: 0x06003F3A RID: 16186 RVA: 0x001B624C File Offset: 0x001B444C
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
					goto IL_4E3;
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
				if (O_0_OoOoO.O.O___ooo. != BooleanEnum.Default)
				{
					goto IL_C9;
				}
				IL_8D:
				num2 = 13;
				O_0_OoOoO.o00._o. = Conversions.ToBoolean(O_0_OoOoO.o00._o..Invoke(null, new object[0]));
				IL_AB:
				num2 = 14;
				if (!O_0_OoOoO.o00._o.)
				{
					goto IL_C0;
				}
				IL_B5:
				num2 = 15;
				O_0_OoOoO.O.O___ooo. = BooleanEnum.True;
				goto IL_C9;
				IL_C0:
				num2 = 17;
				O_0_OoOoO.O.O___ooo. = BooleanEnum.False;
				IL_C9:
				num2 = 18;
				if (O_0_OoOoO.O.O___ooo. != BooleanEnum.True)
				{
					goto IL_4DB;
				}
				IL_D7:
				num2 = 19;
				IEnumerator enumerator = ((IEnumerable)oO0__0Oo.Cols).GetEnumerator();
				while (enumerator.MoveNext())
				{
					object obj = enumerator.Current;
					Column column = (Column)obj;
					IL_FB:
					num2 = 20;
					if (column.Editor != null && column.Editor is OoOO_O__oo)
					{
						IL_11B:
						num2 = 21;
						OoOO_O__oo ooOO_O__oo = (OoOO_O__oo)column.Editor;
						IL_12C:
						num2 = 22;
						if (ooOO_O__oo.DropDownForm != null && ooOO_O__oo.DropDownForm.Controls.Count > 0)
						{
							IL_14C:
							num2 = 23;
							ooOO_O__oo.DropDownForm.Controls.Clear();
						}
						IL_160:
						num2 = 24;
						column.Editor = null;
						IL_16B:
						num2 = 25;
						if (oO0__0Oo.o.OoO00OOo0O0o..TableType == TableTypeEnum.Normal && !oO0__0Oo.o.OoO00OOo0O0o..IsCopy)
						{
							IL_18A:
							num2 = 26;
							oO0__0Oo.o.OoO00OOo0O0o..Cols[column.Name].DropForm = oO0__0Oo.o.OoO00OOo0O0o..Cols[column.Name].DropForm;
						}
					}
					IL_1C7:
					num2 = 27;
				}
				IL_1D6:
				num2 = 28;
				if (enumerator is IDisposable)
				{
					(enumerator as IDisposable).Dispose();
				}
				IL_1EE:
				num2 = 29;
				if (oO0__0Oo.o.OoO00OOo0O0o..TableType == TableTypeEnum.Normal)
				{
					goto IL_399;
				}
				IL_202:
				num2 = 30;
				bool a_ = OO_00oOO.SystemReady;
				IL_20C:
				num2 = 31;
				OO_00oOO.SystemReady = false;
				IL_215:
				num2 = 32;
				string text = oO0__0Oo.o.OoO00OOo0O0o..Name;
				IL_226:
				num2 = 33;
				DataTable dataTable = OO_00oOO.DataTables[text].BaseTable;
				IL_23C:
				num2 = 34;
				IEnumerator<Relation> enumerator2 = OO_00oOO.Relations.GetEnumerator();
				while (enumerator2.MoveNext())
				{
					Relation relation = enumerator2.Current;
					IL_256:
					num2 = 35;
					if (relation.ParentTable.BaseTable == dataTable || relation.ChildTable.BaseTable == dataTable)
					{
						IL_279:
						num2 = 36;
						OO_00oOO.Relations.Delete(relation.Name);
					}
					IL_28D:
					num2 = 37;
				}
				IL_299:
				num2 = 38;
				if (enumerator2 != null)
				{
					enumerator2.Dispose();
				}
				IL_2A7:
				num2 = 39;
				O__OO0__O.Oo_.o_00oo.(oO0__0Oo.o.OoO00OOo0O0o.);
				IL_2B6:
				num2 = 40;
				OO_00oOO.Tables.o0Oo._0o.(text);
				IL_2C5:
				num2 = 41;
				O00O0_oo_.o.0_o0.().Remove(text);
				IL_2D5:
				num2 = 42;
				OO_00oOO.DataTables.o_o0O_00_O.o0.(text);
				IL_2E4:
				num2 = 43;
				if (!O00O0_oo_.o0._OO.().Tables.Contains(text))
				{
					goto IL_30E;
				}
				IL_2FA:
				num2 = 44;
				O00O0_oo_.o0._OO.().Tables.Remove(text);
				IL_30E:
				num2 = 45;
				oO0__0Oo.SetDataBinding(null, null);
				IL_31A:
				num2 = 46;
				oO0__0Oo.o.OoO00OOo0O0o..View.Dispose();
				IL_32E:
				num2 = 47;
				oO0__0Oo.o.OoO00OOo0O0o..foxGrid = null;
				IL_33E:
				num2 = 48;
				oO0__0Oo.o.OoO00OOo0O0o. = null;
				IL_349:
				num2 = 49;
				oO0__0Oo.O0_o_0__o.0O.();
				IL_353:
				num2 = 50;
				oO0__0Oo.Controls.Clear();
				IL_362:
				num2 = 51;
				dataTable.Rows.Clear();
				IL_371:
				num2 = 52;
				dataTable.Reset();
				IL_37B:
				num2 = 53;
				dataTable.Dispose();
				IL_385:
				num2 = 54;
				flag = true;
				IL_38A:
				num2 = 55;
				OO_00oOO.SystemReady = a_;
				goto IL_4BA;
				IL_399:
				num2 = 57;
				if (!oO0__0Oo.o.OoO00OOo0O0o..View.O_O_OoO.0O.())
				{
					goto IL_4B0;
				}
				IL_3B2:
				num2 = 58;
				bool a_2 = OO_00oOO.SystemReady;
				IL_3BC:
				num2 = 59;
				OO_00oOO.SystemReady = false;
				IL_3C5:
				num2 = 60;
				int @fixed = oO0__0Oo.Cols.Fixed;
				int num3 = oO0__0Oo.Cols.Count - 1;
				for (int i = @fixed; i <= num3; i++)
				{
					IL_3E8:
					num2 = 61;
					oO0__0Oo.Cols[i].Editor = null;
					IL_3FF:
					num2 = 62;
				}
				IL_40E:
				num2 = 63;
				OO_00oOO.Tables.o0Oo._0o.(oO0__0Oo.o.OoO00OOo0O0o..View.oo0O.oo_O0__O.());
				IL_42C:
				num2 = 64;
				O00O0_oo_.o.0_o0.().Remove(oO0__0Oo.o.OoO00OOo0O0o..View.oo0O.oo_O0__O.());
				IL_44B:
				num2 = 65;
				oO0__0Oo.SetDataBinding(null, null);
				IL_457:
				num2 = 66;
				oO0__0Oo.o.OoO00OOo0O0o..View.Dispose();
				IL_46B:
				num2 = 67;
				oO0__0Oo.o.OoO00OOo0O0o..foxGrid = null;
				IL_47B:
				num2 = 68;
				oO0__0Oo.o.OoO00OOo0O0o. = null;
				IL_486:
				num2 = 69;
				oO0__0Oo.O0_o_0__o.0O.();
				IL_490:
				num2 = 70;
				oO0__0Oo.Controls.Clear();
				IL_49F:
				num2 = 71;
				flag = true;
				IL_4A4:
				num2 = 72;
				OO_00oOO.SystemReady = a_2;
				goto IL_4BA;
				IL_4B0:
				num2 = 74;
				A_1.Visible = true;
				IL_4BA:
				num2 = 75;
				if (oO0__0Oo.Controls.Count <= 0)
				{
					goto IL_4DB;
				}
				IL_4CC:
				num2 = 76;
				oO0__0Oo.Controls.Clear();
				IL_4DB:
				oO0__0Oo = null;
				goto IL_C7B;
				IL_4E3:
				num2 = 79;
				if (!(A_1 is WebViewer))
				{
					goto IL_564;
				}
				IL_4EE:
				num2 = 80;
				((WebViewer)A_1).NavigateToString("");
				IL_501:
				num2 = 81;
				((WebViewer)A_1).Stop();
				IL_50F:
				num2 = 82;
				if (((WebViewer)A_1).CoreWebView2 == null)
				{
					goto IL_532;
				}
				IL_51F:
				num2 = 83;
				((WebViewer)A_1).CoreWebView2.Stop();
				IL_532:
				num2 = 84;
				if (A_1.Parent == null)
				{
					goto IL_551;
				}
				IL_53D:
				num2 = 85;
				A_1.Parent.Controls.Remove(A_1);
				IL_551:
				num2 = 86;
				((WebViewer)A_1).Dispose();
				goto IL_C7B;
				IL_564:
				num2 = 88;
				if (!(A_1 is O0_OooO_o__))
				{
					goto IL_64E;
				}
				IL_572:
				num2 = 89;
				O0_OooO_o__ o0_OooO_o__ = (O0_OooO_o__)A_1;
				IL_57D:
				num2 = 90;
				int num4 = o0_OooO_o__.Rows.Count - 1;
				for (int j = 0; j <= num4; j++)
				{
					IL_598:
					num2 = 91;
					System.Windows.Forms.Control editor = o0_OooO_o__.GetCellRange(j, 1).StyleNew.Editor;
					IL_5B5:
					num2 = 92;
					if (editor != null && editor is OoOO_O__oo)
					{
						IL_5C5:
						num2 = 93;
						OoOO_O__oo ooOO_O__oo2 = (OoOO_O__oo)editor;
						IL_5D1:
						num2 = 94;
						if (ooOO_O__oo2.DropDownForm != null && ooOO_O__oo2.DropDownForm.Controls.Count > 0)
						{
							IL_5F1:
							num2 = 95;
							ooOO_O__oo2.DropDownForm.Controls.Clear();
						}
						IL_605:
						num2 = 96;
						o0_OooO_o__.GetCellRange(j, 1).StyleNew.Editor = null;
					}
					IL_621:
					num2 = 97;
				}
				IL_633:
				num2 = 98;
				o0_OooO_o__.o0O.0oo0.(null);
				IL_63E:
				num2 = 99;
				o0_OooO_o__.o0O.0oo0.(null);
				goto IL_C7B;
				IL_64E:
				num2 = 101;
				if (!(A_1 is FileManager))
				{
					goto IL_68A;
				}
				IL_659:
				num2 = 102;
				if (!((FileManager)A_1).oO_oo._O00O.)
				{
					goto IL_C7B;
				}
				IL_66C:
				num2 = 103;
				((FileManager)A_1).ReadOnly = BooleanEnum.Default;
				IL_67B:
				num2 = 104;
				A_1.Visible = true;
				goto IL_C7B;
				IL_68A:
				num2 = 106;
				if (!(A_1 is PictureViewer))
				{
					goto IL_6D9;
				}
				IL_695:
				num2 = 107;
				if (!((PictureViewer)A_1).o.o0__0.)
				{
					goto IL_C7B;
				}
				IL_6A8:
				num2 = 108;
				((PictureViewer)A_1).ReadOnly = BooleanEnum.Default;
				IL_6B7:
				num2 = 109;
				((PictureViewer)A_1).ImageFiles = "";
				IL_6CA:
				num2 = 110;
				A_1.Visible = true;
				goto IL_C7B;
				IL_6D9:
				num2 = 112;
				if (!(A_1 is oO_))
				{
					goto IL_715;
				}
				IL_6E4:
				num2 = 113;
				if (!((oO_)A_1).O0OO0.oo.)
				{
					goto IL_C7B;
				}
				IL_6F7:
				num2 = 114;
				((oO_)A_1).ooo0.oo_.(BooleanEnum.Default);
				IL_706:
				num2 = 115;
				A_1.Visible = true;
				goto IL_C7B;
				IL_715:
				num2 = 117;
				if (!(A_1 is System.Windows.Forms.WebBrowser))
				{
					goto IL_72E;
				}
				IL_720:
				num2 = 118;
				A_1.Dispose();
				goto IL_C7B;
				IL_72E:
				num2 = 120;
				if (!(A_1 is C1TopicBar))
				{
					goto IL_81F;
				}
				IL_73C:
				num2 = 121;
				C1TopicBar c1TopicBar = (C1TopicBar)A_1;
				IL_747:
				num2 = 122;
				if (c1TopicBar.ImageList == null)
				{
					goto IL_776;
				}
				IL_753:
				num2 = 123;
				c1TopicBar.ImageList.Images.Clear();
				IL_767:
				num2 = 124;
				c1TopicBar.ImageList.Dispose();
				IL_776:
				num2 = 125;
				IEnumerator enumerator3 = c1TopicBar.Pages.GetEnumerator();
				while (enumerator3.MoveNext())
				{
					object obj2 = enumerator3.Current;
					C1TopicPage c1TopicPage = (C1TopicPage)obj2;
					IL_797:
					num2 = 126;
					if (c1TopicPage.ImageList != null)
					{
						IL_7A3:
						num2 = 127;
						c1TopicPage.ImageList.Images.Clear();
						IL_7B7:
						num2 = 128;
						c1TopicPage.ImageList.Dispose();
					}
					IL_7C9:
					num2 = 129;
					c1TopicPage.Links.Clear();
					IL_7DB:
					num2 = 130;
				}
				IL_7EA:
				num2 = 131;
				if (enumerator3 is IDisposable)
				{
					(enumerator3 as IDisposable).Dispose();
				}
				IL_805:
				num2 = 132;
				c1TopicBar.Pages.Clear();
				IL_817:
				c1TopicBar = null;
				goto IL_C7B;
				IL_81F:
				num2 = 135;
				if (!(A_1 is System.Windows.Forms.TreeView))
				{
					goto IL_88D;
				}
				IL_82D:
				num2 = 136;
				System.Windows.Forms.TreeView treeView = (System.Windows.Forms.TreeView)A_1;
				IL_83B:
				num2 = 137;
				if (treeView.ImageList == null)
				{
					goto IL_873;
				}
				IL_84A:
				num2 = 138;
				treeView.ImageList.Images.Clear();
				IL_861:
				num2 = 139;
				treeView.ImageList.Dispose();
				IL_873:
				num2 = 140;
				treeView.Nodes.Clear();
				IL_885:
				treeView = null;
				goto IL_C7B;
				IL_88D:
				num2 = 143;
				if (!(A_1 is O_oooO_ooOO))
				{
					goto IL_8BB;
				}
				IL_89B:
				num2 = 144;
				((O_oooO_ooOO)A_1).O0__O_.0.().Nodes.Clear();
				goto IL_C7B;
				IL_8BB:
				num2 = 146;
				if (!(A_1 is C1FlexViewer))
				{
					goto IL_912;
				}
				IL_8C9:
				num2 = 147;
				C1FlexViewer c1FlexViewer = (C1FlexViewer)A_1;
				IL_8D7:
				num2 = 148;
				if (c1FlexViewer.DocumentSource == null)
				{
					goto IL_C7B;
				}
				IL_8E9:
				num2 = 149;
				c1FlexViewer.DocumentSource.ClearContent();
				IL_8FB:
				num2 = 150;
				c1FlexViewer.DocumentSource.Dispose();
				goto IL_C7B;
				IL_912:
				num2 = 152;
				if (!(A_1 is O0o__o_0O_))
				{
					goto IL_976;
				}
				IL_920:
				num2 = 153;
				O0o__o_0O_ o0o__o_0O_ = (O0o__o_0O_)A_1;
				IL_92E:
				num2 = 154;
				o0o__o_0O_.Items.Clear();
				IL_940:
				num2 = 155;
				o0o__o_0O_.LargeImageList.Images.Clear();
				IL_957:
				num2 = 156;
				o0o__o_0O_.SmallImageList.Images.Clear();
				IL_96E:
				o0o__o_0O_ = null;
				goto IL_C7B;
				IL_976:
				num2 = 159;
				if (!(A_1 is OoOO_O__oo))
				{
					goto IL_9D4;
				}
				IL_984:
				num2 = 160;
				OoOO_O__oo ooOO_O__oo3 = (OoOO_O__oo)A_1;
				IL_992:
				num2 = 161;
				if (ooOO_O__oo3.DropDownForm == null || ooOO_O__oo3.DropDownForm.Controls.Count <= 0)
				{
					goto IL_9CC;
				}
				IL_9B5:
				num2 = 162;
				ooOO_O__oo3.DropDownForm.Controls.Clear();
				IL_9CC:
				ooOO_O__oo3 = null;
				goto IL_C7B;
				IL_9D4:
				num2 = 165;
				if (!(A_1 is GeoMap))
				{
					goto IL_A18;
				}
				IL_9E2:
				num2 = 166;
				GeoMap geoMap = (GeoMap)A_1;
				IL_9F0:
				num2 = 167;
				geoMap.oO0oO.00Oo..Clear();
				IL_A02:
				num2 = 168;
				geoMap.oO0oO.00Oo. = null;
				IL_A10:
				geoMap = null;
				goto IL_C7B;
				IL_A18:
				num2 = 171;
				O_0_OoOoO.oOo.o_.(A_1);
				IL_A24:
				num2 = 172;
				if (!(A_1 is C1NavBar))
				{
					goto IL_AA8;
				}
				IL_A32:
				num2 = 173;
				C1NavBar c1NavBar = (C1NavBar)A_1;
				IL_A40:
				num2 = 174;
				IEnumerator enumerator4 = c1NavBar.Panels.GetEnumerator();
				while (enumerator4.MoveNext())
				{
					object obj3 = enumerator4.Current;
					C1NavBarPanel c1NavBarPanel = (C1NavBarPanel)obj3;
					IL_A64:
					num2 = 175;
					O_0_OoOoO.O__o0O__oO._.(c1NavBarPanel.Controls);
					IL_A76:
					num2 = 176;
				}
				IL_A85:
				num2 = 177;
				if (enumerator4 is IDisposable)
				{
					(enumerator4 as IDisposable).Dispose();
				}
				IL_AA0:
				c1NavBar = null;
				goto IL_C7B;
				IL_AA8:
				num2 = 180;
				if (!(A_1 is C1NavBar))
				{
					goto IL_B2C;
				}
				IL_AB6:
				num2 = 181;
				C1DockingTab c1DockingTab = (C1DockingTab)A_1;
				IL_AC4:
				num2 = 182;
				IEnumerator enumerator5 = c1DockingTab.TabPages.GetEnumerator();
				while (enumerator5.MoveNext())
				{
					object obj4 = enumerator5.Current;
					C1DockingTabPage c1DockingTabPage = (C1DockingTabPage)obj4;
					IL_AE8:
					num2 = 183;
					O_0_OoOoO.O__o0O__oO._.(c1DockingTabPage.Controls);
					IL_AFA:
					num2 = 184;
				}
				IL_B09:
				num2 = 185;
				if (enumerator5 is IDisposable)
				{
					(enumerator5 as IDisposable).Dispose();
				}
				IL_B24:
				c1DockingTab = null;
				goto IL_C7B;
				IL_B2C:
				num2 = 188;
				if (!(A_1 is System.Windows.Forms.SplitContainer))
				{
					goto IL_B7E;
				}
				IL_B3A:
				num2 = 189;
				System.Windows.Forms.SplitContainer splitContainer = (System.Windows.Forms.SplitContainer)A_1;
				IL_B48:
				num2 = 190;
				O_0_OoOoO.O__o0O__oO._.(splitContainer.Panel1.Controls);
				IL_B5F:
				num2 = 191;
				O_0_OoOoO.O__o0O__oO._.(splitContainer.Panel2.Controls);
				IL_B76:
				splitContainer = null;
				goto IL_C7B;
				IL_B7E:
				num2 = 194;
				if (!(A_1 is C1DockingTab))
				{
					goto IL_C6A;
				}
				IL_B8F:
				num2 = 195;
				C1DockingTab c1DockingTab2 = (C1DockingTab)A_1;
				IL_B9D:
				num2 = 196;
				IEnumerator enumerator6 = c1DockingTab2.TabPages.GetEnumerator();
				while (enumerator6.MoveNext())
				{
					object obj5 = enumerator6.Current;
					C1DockingTabPage c1DockingTabPage2 = (C1DockingTabPage)obj5;
					IL_BC1:
					num2 = 197;
					O_0_OoOoO.O__o0O__oO._.(c1DockingTabPage2.Controls);
					IL_BD3:
					num2 = 198;
				}
				IL_BE2:
				num2 = 199;
				if (enumerator6 is IDisposable)
				{
					(enumerator6 as IDisposable).Dispose();
				}
				IL_BFD:
				num2 = 200;
				for (int k = c1DockingTab2.TabPages.Count - 1; k <= 0; k++)
				{
					IL_C15:
					num2 = 201;
					C1DockingTabPage c1DockingTabPage3 = c1DockingTab2.TabPages[k];
					IL_C2B:
					num2 = 202;
					c1DockingTab2.TabPages.RemoveAt(k);
					IL_C3F:
					num2 = 203;
					c1DockingTabPage3.Dispose();
					IL_C4C:
					num2 = 204;
				}
				IL_C5D:
				c1DockingTab2 = null;
				IL_C60:
				num2 = 206;
				flag = true;
				goto IL_C7B;
				IL_C6A:
				num2 = 208;
				O_0_OoOoO.O__o0O__oO._.(A_1.Controls);
				IL_C7B:
				num2 = 209;
				A_1.DataBindings.Clear();
				IL_C8C:
				num2 = 210;
				if (A_1 is oO0__0Oo0)
				{
					goto IL_CA7;
				}
				IL_C9A:
				num2 = 212;
				A_1.CausesValidation = false;
				IL_CA7:
				num2 = 213;
				A_0.Remove(A_1);
				IL_CB4:
				num2 = 214;
				if (!flag)
				{
					goto IL_D3A;
				}
				IL_CBD:
				num2 = 215;
				if (!(A_1 is oO0__0Oo0))
				{
					goto IL_D2E;
				}
				IL_CCB:
				num2 = 216;
				oO0__0Oo0 oO0__0Oo2 = (oO0__0Oo0)A_1;
				IL_CD9:
				num2 = 217;
				Main.O0.oOO00..O.O_____00.(new object[]
				{
					A_1
				});
				IL_CF3:
				num2 = 218;
				oO0__0Oo2.Styles.Clear();
				IL_D05:
				num2 = 219;
				oO0__0Oo2.Rows.Count = 0;
				IL_D18:
				num2 = 220;
				oO0__0Oo2.Cols.Count = 0;
				IL_D2B:
				oO0__0Oo2 = null;
				IL_D2E:
				num2 = 222;
				A_1.Dispose();
				IL_D3A:
				goto IL_1108;
				IL_D3F:
				int num5 = num6 + 1;
				num6 = 0;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num5);
				IL_10C9:
				goto IL_10FD;
				IL_10CB:
				num6 = num2;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num);
				IL_10DB:;
			}
			catch when (endfilter(obj6 is Exception & num != 0 & num6 == 0))
			{
				Exception ex = (Exception)obj7;
				goto IL_10CB;
			}
			IL_10FD:
			throw ProjectData.CreateProjectError(-2146828237);
			IL_1108:
			if (num6 != 0)
			{
				ProjectData.ClearProjectError();
			}
		}

		// Token: 0x06003F3B RID: 16187 RVA: 0x001B7388 File Offset: 0x001B5588
		internal static void <<EMPTY_NAME>>(System.Windows.Forms.Control.ControlCollection A_0)
		{
			for (int i = A_0.Count - 1; i >= 0; i += -1)
			{
				System.Windows.Forms.Control a_ = A_0[i];
				O_0_OoOoO.O__o0O__oO._.(A_0, a_);
			}
		}

		// Token: 0x06003F3C RID: 16188 RVA: 0x001B73B8 File Offset: 0x001B55B8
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

		// Token: 0x06003F3D RID: 16189 RVA: 0x001B751B File Offset: 0x001B571B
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

		// Token: 0x06003F3E RID: 16190 RVA: 0x001B754C File Offset: 0x001B574C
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

		// Token: 0x06003F3F RID: 16191 RVA: 0x001B75D8 File Offset: 0x001B57D8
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

		// Token: 0x06003F40 RID: 16192 RVA: 0x001B76B0 File Offset: 0x001B58B0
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

		// Token: 0x06003F41 RID: 16193 RVA: 0x001B7788 File Offset: 0x001B5988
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

		// Token: 0x06003F42 RID: 16194 RVA: 0x001B7C20 File Offset: 0x001B5E20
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

		// Token: 0x06003F43 RID: 16195 RVA: 0x001B7CB0 File Offset: 0x001B5EB0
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

		// Token: 0x06003F44 RID: 16196 RVA: 0x001B7D18 File Offset: 0x001B5F18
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

		// Token: 0x04001A23 RID: 6691
		private static BooleanEnum <<EMPTY_NAME>> = BooleanEnum.Default;

		// Token: 0x04001A24 RID: 6692
		private static BooleanEnum <<EMPTY_NAME>> = BooleanEnum.Default;

		// Token: 0x04001A25 RID: 6693
		private static Type <<EMPTY_NAME>> = typeof(FTPClient);

		// Token: 0x04001A26 RID: 6694
		private static MethodInfo <<EMPTY_NAME>> = O_0_OoOoO.Oo__0.0..GetMethod("Ping");

		// Token: 0x04001A27 RID: 6695
		private static bool <<EMPTY_NAME>>;
	}
}
