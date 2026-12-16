using System;
using System.Collections;
using System.Collections.Generic;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using C1.Win.C1Command;
using Foxtable.WinForm;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x0200007C RID: 124
	internal class O0_0_oO0 : C1CommandDock
	{
		// Token: 0x0600041A RID: 1050 RVA: 0x0000EAFB File Offset: 0x0000CCFB
		[CompilerGenerated]
		internal virtual Timer <<EMPTY_NAME>>()
		{
			return this.O0_O_0.O0__0_.;
		}

		// Token: 0x0600041B RID: 1051 RVA: 0x0000EB04 File Offset: 0x0000CD04
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(Timer A_0)
		{
			EventHandler value = new EventHandler(this.oo_O0O.0_o_0__.);
			Timer o0_O_0.O0__0_. = this.O0_O_0.O0__0_.;
			if (o0_O_0.O0__0_. != null)
			{
				o0_O_0.O0__0_..Tick -= value;
			}
			this.O0_O_0.O0__0_. = A_0;
			o0_O_0.O0__0_. = this.O0_O_0.O0__0_.;
			if (o0_O_0.O0__0_. != null)
			{
				o0_O_0.O0__0_..Tick += value;
			}
		}

		// Token: 0x0600041C RID: 1052 RVA: 0x0000EB48 File Offset: 0x0000CD48
		public void <<EMPTY_NAME>>(bool A_0)
		{
			try
			{
				foreach (object obj in base.Controls)
				{
					System.Windows.Forms.Control control = (System.Windows.Forms.Control)obj;
					if (control is O_O_o_o_O_o)
					{
						((C1DockingTab)control).AutoHiding = A_0;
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

		// Token: 0x0600041D RID: 1053 RVA: 0x0000EBB4 File Offset: 0x0000CDB4
		internal void <<EMPTY_NAME>>(System.Windows.Forms.Control A_0)
		{
			base.SuspendLayout();
			System.Windows.Forms.Control control = A_0;
			do
			{
				control = control.Parent;
				if (control == null)
				{
					goto IL_32;
				}
			}
			while (!(control is C1DockingTabPage));
			C1DockingTabPage c1DockingTabPage = (C1DockingTabPage)control;
			((O_O_o_o_O_o)c1DockingTabPage.Parent).Close(c1DockingTabPage);
			IL_32:
			if (A_0.Parent != null && control.Parent == null)
			{
				A_0.Parent.Controls.Remove(A_0);
			}
			base.ResumeLayout();
		}

		// Token: 0x0600041E RID: 1054 RVA: 0x0000EC1C File Offset: 0x0000CE1C
		internal int <<EMPTY_NAME>>()
		{
			DockStyle dock = this.Dock;
			int num;
			if (dock - DockStyle.Top > 1)
			{
				if (dock - DockStyle.Left <= 1)
				{
					num = base.Size.Width;
				}
			}
			else
			{
				num = base.Size.Height;
			}
			if (num >= 60)
			{
				this.oo_O0O.0_o_0__. = num;
			}
			return this.oo_O0O.0_o_0__.;
		}

		// Token: 0x0600041F RID: 1055 RVA: 0x0000EC6E File Offset: 0x0000CE6E
		internal void <<EMPTY_NAME>>(int A_0)
		{
			this.oo_O0O.0_o_0__. = A_0;
		}

		// Token: 0x06000420 RID: 1056 RVA: 0x0000EC78 File Offset: 0x0000CE78
		internal string <<EMPTY_NAME>>()
		{
			O_O_o_o_O_o o_O_o_o_O_o = null;
			string text = "";
			try
			{
				foreach (object obj in base.Controls)
				{
					System.Windows.Forms.Control control = (System.Windows.Forms.Control)obj;
					if (control is O_O_o_o_O_o && Operators.CompareString(control.Tag.ToString(), "Shared", true) == 0)
					{
						o_O_o_o_O_o = (O_O_o_o_O_o)control;
						break;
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
			if (o_O_o_o_O_o != null)
			{
				try
				{
					foreach (object obj2 in o_O_o_o_O_o.TabPages)
					{
						C1DockingTabPage c1DockingTabPage = (C1DockingTabPage)obj2;
						if (Operators.CompareString(text, "", true) > 0)
						{
							text += "\t";
						}
						text += c1DockingTabPage.Text;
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
			return text;
		}

		// Token: 0x06000421 RID: 1057 RVA: 0x0000ED78 File Offset: 0x0000CF78
		internal void <<EMPTY_NAME>>(string A_0)
		{
			this.oo_O0O.0_o_0__. = A_0;
		}

		// Token: 0x06000422 RID: 1058 RVA: 0x0000ED84 File Offset: 0x0000CF84
		internal void <<EMPTY_NAME>>()
		{
			O_O_o_o_O_o o_O_o_o_O_o = null;
			if (Operators.CompareString(this.oo_O0O.0_o_0__., "", true) != 0)
			{
				List<string> list = new List<string>();
				list.AddRange(this.oo_O0O.0_o_0__..Split(new char[]
				{
					'\t'
				}));
				try
				{
					foreach (object obj in base.Controls)
					{
						System.Windows.Forms.Control control = (System.Windows.Forms.Control)obj;
						if (control is O_O_o_o_O_o && Operators.CompareString(control.Tag.ToString(), "Shared", true) == 0)
						{
							o_O_o_o_O_o = (O_O_o_o_O_o)control;
							break;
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
				if (o_O_o_o_O_o != null)
				{
					List<C1DockingTabPage> list2 = new List<C1DockingTabPage>();
					try
					{
						foreach (string right in list)
						{
							try
							{
								foreach (object obj2 in o_O_o_o_O_o.TabPages)
								{
									C1DockingTabPage c1DockingTabPage = (C1DockingTabPage)obj2;
									if (Operators.CompareString(c1DockingTabPage.Text, right, true) == 0 && !list2.Contains(c1DockingTabPage))
									{
										list2.Add(c1DockingTabPage);
									}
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
					}
					finally
					{
						List<string>.Enumerator enumerator2;
						((IDisposable)enumerator2).Dispose();
					}
					if (list2.Count > 0)
					{
						int num = 0;
						try
						{
							foreach (C1DockingTabPage value in list2)
							{
								o_O_o_o_O_o.TabPages.Insert(num, value);
								num++;
							}
						}
						finally
						{
							List<C1DockingTabPage>.Enumerator enumerator4;
							((IDisposable)enumerator4).Dispose();
						}
					}
				}
			}
		}

		// Token: 0x06000423 RID: 1059 RVA: 0x0000EF4C File Offset: 0x0000D14C
		internal C1DockingTabPage <<EMPTY_NAME>>(System.Windows.Forms.Control A_0, string A_1, bool A_2, Image A_3, DataCol A_4 = null, bool A_5 = true)
		{
			this.oO0_ooO._o0_O0.();
			A_0.Dock = DockStyle.Fill;
			base.SuspendLayout();
			C1DockingTabPage c1DockingTabPage = new C1DockingTabPage();
			if (A_2)
			{
				O_O_o_o_O_o o_O_o_o_O_o = this.oO0_ooO._o0_O0.();
				o_O_o_o_O_o.Tag = "tile";
				o_O_o_o_O_o.Visible = false;
				c1DockingTabPage.Text = A_1;
				c1DockingTabPage.CaptionText = A_1;
				c1DockingTabPage.TabVisible = A_5;
				base.Controls.Add(o_O_o_o_O_o);
				o_O_o_o_O_o.TabPages.Add(c1DockingTabPage);
				c1DockingTabPage.Controls.Add(A_0);
				o_O_o_o_O_o.O0_O_0.O0__0_.(c1DockingTabPage);
				o_O_o_o_O_o.Visible = A_5;
				if (A_0 is FormPanel)
				{
					o_O_o_o_O_o.AutoHiding = OO_00oOO.Forms[A_0.Name].AutoHide;
					OO_00oOO.Forms[A_0.Name].O0_o_O.oOo. = o_O_o_o_O_o;
				}
				else if (A_4 != null)
				{
					o_O_o_o_O_o.AutoHiding = A_4.AutoHide;
				}
			}
			else
			{
				O_O_o_o_O_o o_O_o_o_O_o2 = null;
				try
				{
					foreach (object obj in base.Controls)
					{
						System.Windows.Forms.Control control = (System.Windows.Forms.Control)obj;
						if (control is O_O_o_o_O_o && Operators.CompareString(control.Tag.ToString(), "Shared", true) == 0)
						{
							o_O_o_o_O_o2 = (O_O_o_o_O_o)control;
							break;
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
				if (o_O_o_o_O_o2 == null)
				{
					o_O_o_o_O_o2 = this.oO0_ooO._o0_O0.();
					o_O_o_o_O_o2.Tag = "Shared";
					o_O_o_o_O_o2.Visible = false;
					base.Controls.Add(o_O_o_o_O_o2);
				}
				c1DockingTabPage.Text = A_1;
				c1DockingTabPage.CaptionText = A_1;
				c1DockingTabPage.TabVisible = A_5;
				if (O00O0_oo_.O__o00o0.Ooo..ShowTableIcon)
				{
					c1DockingTabPage.Image = A_3;
				}
				o_O_o_o_O_o2.TabPages.Add(c1DockingTabPage);
				c1DockingTabPage.Controls.Add(A_0);
				o_O_o_o_O_o2.O0_O_0.O0__0_.(c1DockingTabPage);
				o_O_o_o_O_o2.Visible = A_5;
				if (A_0 is FormPanel)
				{
					o_O_o_o_O_o2.AutoHiding = OO_00oOO.Forms[A_0.Name].AutoHide;
					OO_00oOO.Forms[A_0.Name].O0_o_O.oOo. = o_O_o_o_O_o2;
				}
				else if (A_4 != null)
				{
					o_O_o_o_O_o2.AutoHiding = A_4.AutoHide;
				}
			}
			base.ResumeLayout();
			return c1DockingTabPage;
		}

		// Token: 0x06000424 RID: 1060 RVA: 0x0000F178 File Offset: 0x0000D378
		internal void <<EMPTY_NAME>>(Table A_0, bool A_1)
		{
			this.oO0_ooO._o0_O0.();
			A_0.foxGrid.Dock = DockStyle.Fill;
			if (A_1)
			{
				O_O_o_o_O_o o_O_o_o_O_o = this.oO0_ooO._o0_O0.();
				Ooo__O0__oo_0 ooo__O0__oo_ = new Ooo__O0__oo_0(A_0);
				ooo__O0__oo_.TabVisible = false;
				o_O_o_o_O_o.TabPages.Add(ooo__O0__oo_);
				o_O_o_o_O_o.Tag = "tile";
				base.Controls.Add(o_O_o_o_O_o);
				A_0.o0000o0.00_.(true);
				o_O_o_o_O_o.AutoHiding = A_0._frdAutoHide;
				o_O_o_o_O_o.ShowCaption = A_0._frdShowCaption;
				o_O_o_o_O_o.CanCloseTabs = A_0._frdAllowClose;
				ooo__O0__oo_.TabVisible = true;
				return;
			}
			O_O_o_o_O_o o_O_o_o_O_o2 = null;
			Ooo__O0__oo_0 ooo__O0__oo_2 = new Ooo__O0__oo_0(A_0);
			try
			{
				foreach (object obj in base.Controls)
				{
					System.Windows.Forms.Control control = (System.Windows.Forms.Control)obj;
					if (control is O_O_o_o_O_o && Operators.CompareString(control.Tag.ToString(), "Shared", true) == 0)
					{
						o_O_o_o_O_o2 = (O_O_o_o_O_o)control;
						break;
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
			if (o_O_o_o_O_o2 == null)
			{
				o_O_o_o_O_o2 = this.oO0_ooO._o0_O0.();
				o_O_o_o_O_o2.Tag = "Shared";
				base.Controls.Add(o_O_o_o_O_o2);
			}
			if (O00O0_oo_.O__o00o0.Ooo..ShowTableIcon)
			{
				ooo__O0__oo_2.Image = A_0._frdIcon;
			}
			ooo__O0__oo_2.TabVisible = false;
			o_O_o_o_O_o2.TabPages.Add(ooo__O0__oo_2);
			A_0.o0000o0.00_.(true);
			o_O_o_o_O_o2.AutoHiding = A_0._frdAutoHide;
			o_O_o_o_O_o2.ShowCaption = A_0._frdShowCaption;
			o_O_o_o_O_o2.CanCloseTabs = A_0._frdAllowClose;
			ooo__O0__oo_2.TabVisible = true;
		}

		// Token: 0x06000425 RID: 1061 RVA: 0x0000F308 File Offset: 0x0000D508
		internal O0_0_oO0(DockStyle A_0)
		{
			base.ControlAdded += this.oO0_ooO._o0_O0.;
			this.oo_O0O.0_o_0__.(new Timer());
			this.Dock = A_0;
			base.AllowFloat = false;
			base.AutoDockLeft = false;
			base.AutoDockRight = false;
			base.AutoDockTop = false;
			base.AutoDockBottom = false;
			this.oO0_ooO._o0_O0.().Interval = 10;
			this.oO0_ooO._o0_O0.().Enabled = false;
		}

		// Token: 0x06000426 RID: 1062 RVA: 0x0000F37C File Offset: 0x0000D57C
		private O_O_o_o_O_o <<EMPTY_NAME>>()
		{
			O_O_o_o_O_o o_O_o_o_O_o = new O_O_o_o_O_o();
			o_O_o_o_O_o.Alignment = TabAlignment.Bottom;
			if (this.Dock == DockStyle.Left | this.Dock == DockStyle.Right)
			{
				o_O_o_o_O_o.AlignTabs = StringAlignment.Near;
			}
			else
			{
				o_O_o_o_O_o.AlignTabs = StringAlignment.Far;
			}
			o_O_o_o_O_o.BorderStyle = BorderStyle.None;
			o_O_o_o_O_o.CanCloseTabs = true;
			o_O_o_o_O_o.CanAutoHide = true;
			o_O_o_o_O_o.ShowCaption = true;
			o_O_o_o_O_o.TabSizeMode = TabSizeModeEnum.Fit;
			o_O_o_o_O_o.CanMoveTabs = true;
			o_O_o_o_O_o.ShowSingleTab = false;
			o_O_o_o_O_o.TabsSpacing = 0;
			o_O_o_o_O_o.Indent = 0;
			o_O_o_o_O_o.ShowTabList = false;
			o_O_o_o_O_o.MultiLine = true;
			o_O_o_o_O_o.GotFocus += this.o.O0o0OOO.;
			o_O_o_o_O_o.TabPageClosed += this.oo_O0O.0_o_0__.;
			o_O_o_o_O_o.TabPageClosing += this.oo_O0O.0_o_0__.;
			o_O_o_o_O_o.Tag = "";
			this.oo_O0O.0_o_0__.(o_O_o_o_O_o);
			return o_O_o_o_O_o;
		}

		// Token: 0x06000427 RID: 1063 RVA: 0x0000F454 File Offset: 0x0000D654
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			O_O_o_o_O_o o_O_o_o_O_o = (O_O_o_o_O_o)A_0;
			if (o_O_o_o_O_o.SelectedTab != null)
			{
				o_O_o_o_O_o.SelectedTab.Focus();
			}
		}

		// Token: 0x06000428 RID: 1064 RVA: 0x0000F480 File Offset: 0x0000D680
		private void <<EMPTY_NAME>>(object A_0, TabPageEventArgs A_1)
		{
			int num2;
			int num4;
			object obj;
			try
			{
				IL_00:
				int num = 1;
				O_O_o_o_O_o o_O_o_o_O_o = (O_O_o_o_O_o)A_0;
				IL_09:
				ProjectData.ClearProjectError();
				num2 = 1;
				IL_10:
				num = 3;
				A_1.TabPage.Controls.Clear();
				IL_22:
				num = 4;
				A_1.TabPage.Dispose();
				IL_2F:
				num = 5;
				if (o_O_o_o_O_o.TabPages.Count != 0)
				{
					goto IL_4C;
				}
				IL_3E:
				num = 6;
				this.oO0_ooO._o0_O0.().Enabled = true;
				IL_4C:
				goto IL_B7;
				IL_4E:
				int num3 = num4 + 1;
				num4 = 0;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num3);
				IL_78:
				goto IL_AC;
				IL_7A:
				num4 = num;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num2);
				IL_8A:;
			}
			catch when (endfilter(obj is Exception & num2 != 0 & num4 == 0))
			{
				Exception ex = (Exception)obj2;
				goto IL_7A;
			}
			IL_AC:
			throw ProjectData.CreateProjectError(-2146828237);
			IL_B7:
			if (num4 != 0)
			{
				ProjectData.ClearProjectError();
			}
		}

		// Token: 0x06000429 RID: 1065 RVA: 0x0000F55C File Offset: 0x0000D75C
		private void <<EMPTY_NAME>>(object A_0, TabPageCancelEventArgs A_1)
		{
			C1DockingTabPage tabPage = A_1.TabPage;
			if (((C1DockingTab)A_0).TabPages.Count == 1)
			{
				try
				{
					foreach (DataTable dataTable in OO_00oOO.DataTables)
					{
						dataTable.frd_RightDockSize = dataTable.frd_RightDockSize;
						dataTable.frd_LeftDockSize = dataTable.frd_LeftDockSize;
						dataTable.frd_BottomDockSize = dataTable.frd_BottomDockSize;
						dataTable.frd_TopDockSize = dataTable.frd_TopDockSize;
					}
				}
				finally
				{
					IEnumerator<DataTable> enumerator;
					if (enumerator != null)
					{
						enumerator.Dispose();
					}
				}
			}
			if (tabPage != null)
			{
				System.Windows.Forms.Control control = O0_0_O__.oO.0oO_0O.(tabPage.Controls);
				if (control != null && control.DataBindings.Count > 0)
				{
					control.DataBindings[0].WriteValue();
				}
				if (tabPage.Controls.Count == 1)
				{
					control = tabPage.Controls[0];
					if (control is FormPanel)
					{
						try
						{
							foreach (DataTable dataTable2 in OO_00oOO.DataTables)
							{
								if (dataTable2.Name.ToLower().StartsWith(control.Name.ToLower() + "_") && dataTable2.O_.__o000.)
								{
									MessageBox.Show("正在加载数据的过程中，暂不能关闭窗口!", "提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
									A_1.Cancel = true;
									return;
								}
							}
						}
						finally
						{
							IEnumerator<DataTable> enumerator2;
							if (enumerator2 != null)
							{
								enumerator2.Dispose();
							}
						}
						Foxtable.WinForm.Form form = OO_00oOO.Forms[control.Name];
						FormEventArgs formEventArgs = new FormEventArgs(OO_00oOO.Forms[control.Name]);
						string a_ = "BeforeClose_" + Conversions.ToString(form.oOOo0OOO_o_.O0.["Key"]);
						O00O0_oo_.OOoo0_00.O0o_O.(OO_00oOO.Forms[control.Name].O0_o_O.oOo., a_, new object[]
						{
							formEventArgs
						}, false, form.Name, false);
						if (form.o_oOOo0.O.)
						{
							A_1.Cancel = formEventArgs.Cancel;
						}
						if (!A_1.Cancel)
						{
							form.ooO.0__.();
							form.OO0O.O0__o.();
						}
						return;
					}
					if (control is O0_OooO_o__)
					{
						O0_OooO_o__ o0_OooO_o__ = (O0_OooO_o__)control;
						if (o0_OooO_o__.Editor != null && !o0_OooO_o__.FinishEditing())
						{
							o0_OooO_o__.FinishEditing(true);
						}
						o0_OooO_o__.oo0.0O0O_o_.();
						return;
					}
					if (control is PictureViewer)
					{
						((PictureViewer)control).ImageFiles = "";
						return;
					}
					if (control is o_0O0O_o_)
					{
						((o_0O0O_o_)control).Nodes.Clear();
						control.Dispose();
						return;
					}
					if (control is o__OO__O0_ooO)
					{
						((o__OO__O0_ooO)control).Nodes.Clear();
						control.Dispose();
						return;
					}
					if (control is O00_0o0)
					{
						((O00_0o0)control).Nodes.Clear();
						control.Dispose();
						return;
					}
					if (control is O_oooO_ooOO)
					{
						((O_oooO_ooOO)control).O0__O_.0.().Nodes.Clear();
						control.Controls.Clear();
						control.Dispose();
					}
				}
			}
		}

		// Token: 0x0600042A RID: 1066 RVA: 0x0000F854 File Offset: 0x0000DA54
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			if (base.FindForm() != null)
			{
				this.oO0_ooO._o0_O0.();
			}
			this.oO0_ooO._o0_O0.().Enabled = false;
		}

		// Token: 0x0600042B RID: 1067 RVA: 0x0000F870 File Offset: 0x0000DA70
		private void <<EMPTY_NAME>>()
		{
			int num;
			int num4;
			object obj2;
			try
			{
				IL_00:
				ProjectData.ClearProjectError();
				num = 1;
				IL_07:
				int num2 = 2;
				IEnumerator enumerator = base.Controls.GetEnumerator();
				while (enumerator.MoveNext())
				{
					object obj = enumerator.Current;
					System.Windows.Forms.Control control = (System.Windows.Forms.Control)obj;
					IL_27:
					num2 = 3;
					if (control is C1DockingTab)
					{
						IL_32:
						num2 = 4;
						C1DockingTab c1DockingTab = (C1DockingTab)control;
						IL_3D:
						num2 = 5;
						if (c1DockingTab.TabPages.Count == 0)
						{
							IL_4D:
							num2 = 6;
							c1DockingTab.GotFocus -= this.o.O0o0OOO.;
							IL_62:
							num2 = 7;
							c1DockingTab.TabPageClosed -= this.oo_O0O.0_o_0__.;
							IL_77:
							num2 = 8;
							c1DockingTab.TabPageClosing -= this.oo_O0O.0_o_0__.;
							IL_8C:
							num2 = 9;
							base.Controls.Remove(control);
							IL_9C:
							num2 = 10;
							control.Dispose();
						}
						IL_A6:
						c1DockingTab = null;
					}
					IL_A9:
					num2 = 12;
				}
				IL_B7:
				num2 = 13;
				if (enumerator is IDisposable)
				{
					(enumerator as IDisposable).Dispose();
				}
				IL_CD:
				goto IL_157;
				IL_D2:
				int num3 = num4 + 1;
				num4 = 0;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num3);
				IL_118:
				goto IL_14C;
				IL_11A:
				num4 = num2;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num);
				IL_12A:;
			}
			catch when (endfilter(obj2 is Exception & num != 0 & num4 == 0))
			{
				Exception ex = (Exception)obj3;
				goto IL_11A;
			}
			IL_14C:
			throw ProjectData.CreateProjectError(-2146828237);
			IL_157:
			if (num4 != 0)
			{
				ProjectData.ClearProjectError();
			}
		}

		// Token: 0x0600042C RID: 1068 RVA: 0x0000F9F8 File Offset: 0x0000DBF8
		private void <<EMPTY_NAME>>(System.Windows.Forms.Control A_0)
		{
			if (this.oo_O0O.0_o_0__. != 0)
			{
				DockStyle dock = this.Dock;
				if (dock - DockStyle.Top > 1)
				{
					if (dock - DockStyle.Left <= 1)
					{
						A_0.Width = Math.Max(60, Math.Min(this.oo_O0O.0_o_0__., Main.O0.oOO00..oO00_.O.().Width - 300));
						return;
					}
				}
				else
				{
					A_0.Height = Math.Max(60, Math.Min(this.oo_O0O.0_o_0__., Main.O0.oOO00..oO00_.O.().Height - 200));
				}
			}
		}

		// Token: 0x0600042D RID: 1069 RVA: 0x0000FA7C File Offset: 0x0000DC7C
		private void <<EMPTY_NAME>>(object A_0, ControlEventArgs A_1)
		{
			for (int i = base.Controls.Count - 1; i >= 0; i += -1)
			{
				if (this.Dock == DockStyle.Right | this.Dock == DockStyle.Left)
				{
					((C1DockingTab)base.Controls[i]).Height = base.ClientRectangle.Height / base.Controls.Count;
				}
				else
				{
					((C1DockingTab)base.Controls[i]).Width = base.ClientRectangle.Width / base.Controls.Count;
				}
			}
		}

		// Token: 0x040000DC RID: 220
		private string <<EMPTY_NAME>>;

		// Token: 0x040000DD RID: 221
		private int <<EMPTY_NAME>>;

		// Token: 0x040000DE RID: 222
		private bool <<EMPTY_NAME>>;

		// Token: 0x040000DF RID: 223
		[CompilerGenerated]
		private Timer <<EMPTY_NAME>>;
	}
}
