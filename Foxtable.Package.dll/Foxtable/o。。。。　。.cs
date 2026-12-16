using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using C1.Win.C1Command;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x020003F0 RID: 1008
	[DesignerGenerated]
	internal partial class o\u3002\u3002\u3002\u3002\u3000\u3002 : Form, O_00
	{
		// Token: 0x06003F68 RID: 16232 RVA: 0x001B8A67 File Offset: 0x001B6C67
		[DebuggerNonUserCode]
		protected virtual void <<EMPTY_NAME>>(bool A_0)
		{
			if (A_0 && this.OOo_0O_.oo. != null)
			{
				this.OOo_0O_.oo..Dispose();
			}
			base.Dispose(A_0);
		}

		// Token: 0x06003F69 RID: 16233 RVA: 0x001B8A88 File Offset: 0x001B6C88
		[DebuggerStepThrough]
		private void <<EMPTY_NAME>>()
		{
			int a_ = 7;
			base.SuspendLayout();
			this.AllowDrop = true;
			base.AutoScaleDimensions = new SizeF(6f, 12f);
			base.AutoScaleMode = AutoScaleMode.Font;
			base.ClientSize = new Size(503, 407);
			base.KeyPreview = true;
			base.Location = new Point(20, 20);
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = oo0_0OO00O.b("秊톗뒙펛낝邟財ﮣ袥", a_);
			base.ShowIcon = false;
			base.StartPosition = FormStartPosition.Manual;
			this.Text = oo0_0OO00O.b("ǯ範", a_);
			base.ResumeLayout(false);
		}

		// Token: 0x06003F6A RID: 16234
		[DllImport("gdi32.dll")]
		private static extern int GetPixel(IntPtr A_0, int A_1, int A_2);

		// Token: 0x06003F6B RID: 16235
		[DllImport("gdi32.dll")]
		private static extern int SetPixel(IntPtr A_0, int A_1, int A_2, int A_3);

		// Token: 0x06003F6C RID: 16236 RVA: 0x001B8B40 File Offset: 0x001B6D40
		internal void <<EMPTY_NAME>>(object A_0, MouseEventArgs A_1)
		{
			int num;
			int num4;
			object obj;
			try
			{
				IL_00:
				ProjectData.ClearProjectError();
				num = 1;
				IL_07:
				int num2 = 2;
				if (A_0 != this || Control.ModifierKeys == Keys.Control)
				{
					goto IL_3E;
				}
				IL_19:
				num2 = 3;
				O_0_OoOoO.O__.0o_0.(base.Controls);
				IL_26:
				num2 = 4;
				((O\u3000\u3002\u3000\u3000\u3000o\u3002\u3002\u3002)base.MdiParent).Oo_.Oo_OO_0__O.().SelectedIndex = 0;
				IL_3E:
				num2 = 5;
				if (A_1.Button != MouseButtons.Left)
				{
					goto IL_8F;
				}
				IL_4D:
				num2 = 6;
				this.OOo_0O_.oo. = true;
				IL_56:
				num2 = 7;
				this.O._0oO_O0__o. = new Rectangle(A_1.X, A_1.Y, 0, 0);
				IL_71:
				num2 = 8;
				this.oooOOO.o. = new Point(A_1.X, A_1.Y);
				goto IL_11B;
				IL_8F:
				num2 = 10;
				this.OOo_0O_.oo. = false;
				IL_99:
				num2 = 11;
				if (this.O._0oO_O0__o..IsEmpty)
				{
					goto IL_11B;
				}
				IL_A9:
				num2 = 12;
				Graphics graphics = ((Control)A_0).CreateGraphics();
				IL_B8:
				num2 = 13;
				Pen pen = new Pen(((Control)A_0).BackColor);
				IL_CD:
				num2 = 14;
				if (((Control)A_0).BackgroundImage != null)
				{
					goto IL_F0;
				}
				IL_DD:
				num2 = 15;
				graphics.DrawRectangle(pen, this.O._0oO_O0__o.);
				goto IL_FA;
				IL_F0:
				num2 = 17;
				this.o_0.00000Oo_o.(graphics);
				IL_FA:
				num2 = 18;
				pen.Dispose();
				IL_104:
				num2 = 19;
				graphics.Dispose();
				IL_10D:
				num2 = 20;
				this.O._0oO_O0__o. = Rectangle.Empty;
				IL_11B:
				goto IL_1C1;
				IL_120:
				int num3 = num4 + 1;
				num4 = 0;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num3);
				IL_182:
				goto IL_1B6;
				IL_184:
				num4 = num2;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num);
				IL_194:;
			}
			catch when (endfilter(obj is Exception & num != 0 & num4 == 0))
			{
				Exception ex = (Exception)obj2;
				goto IL_184;
			}
			IL_1B6:
			throw ProjectData.CreateProjectError(-2146828237);
			IL_1C1:
			if (num4 != 0)
			{
				ProjectData.ClearProjectError();
			}
		}

		// Token: 0x06003F6D RID: 16237 RVA: 0x001B8D34 File Offset: 0x001B6F34
		private void <<EMPTY_NAME>>(Graphics A_0)
		{
			IntPtr hdc = A_0.GetHdc();
			try
			{
				foreach (o\u3002\u3002\u3002\u3002\u3000\u3002.O__o0O_O0o__o o__o0O_O0o__o in this.O._0oO_O0__o.)
				{
					o\u3002\u3002\u3002\u3002\u3000\u3002.SetPixel(hdc, o__o0O_O0o__o.oooOOO.o., o__o0O_O0o__o.OO00oO_.__0oO., o__o0O_O0o__o.O00oo.00.);
				}
			}
			finally
			{
				List<o\u3002\u3002\u3002\u3002\u3000\u3002.O__o0O_O0o__o>.Enumerator enumerator;
				((IDisposable)enumerator).Dispose();
			}
			this.O._0oO_O0__o..Clear();
			A_0.ReleaseHdc();
		}

		// Token: 0x06003F6E RID: 16238 RVA: 0x001B8DB4 File Offset: 0x001B6FB4
		internal void <<EMPTY_NAME>>(object A_0, MouseEventArgs A_1)
		{
		}

		// Token: 0x06003F6F RID: 16239 RVA: 0x001B8DB6 File Offset: 0x001B6FB6
		internal void <<EMPTY_NAME>>(object A_0, MouseEventArgs A_1)
		{
		}

		// Token: 0x06003F70 RID: 16240 RVA: 0x001B8DB8 File Offset: 0x001B6FB8
		private void <<EMPTY_NAME>>(object A_0)
		{
			try
			{
				foreach (object obj in ((Control)A_0).Controls)
				{
					Control control = (Control)obj;
					if (control is ControlHolder && control.Bounds.IntersectsWith(this.O_00O_000Oo.O.))
					{
						((ControlHolder)control).Selected = true;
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

		// Token: 0x06003F71 RID: 16241 RVA: 0x001B8E3C File Offset: 0x001B703C
		internal bool <<EMPTY_NAME>>(Control.ControlCollection A_0, string A_1)
		{
			int num;
			bool result;
			int num4;
			object obj4;
			try
			{
				IL_00:
				ProjectData.ClearProjectError();
				num = 1;
				IL_07:
				int num2 = 2;
				IEnumerator enumerator = A_0.GetEnumerator();
				while (enumerator.MoveNext())
				{
					object obj = enumerator.Current;
					Control control = (Control)obj;
					IL_24:
					num2 = 3;
					if (control is ControlHolder)
					{
						IL_32:
						num2 = 4;
						if (Operators.CompareString(control.Name, A_1, true) == 0)
						{
							IL_44:
							num2 = 5;
							result = true;
						}
						else
						{
							IL_4D:
							num2 = 7;
							if (((ControlHolder)control).ControlType == ControlTypeEnum.GroupBox | ((ControlHolder)control).ControlType == ControlTypeEnum.Panel | ((ControlHolder)control).ControlType == ControlTypeEnum.Gauges | ((ControlHolder)control).ControlType == ControlTypeEnum.Map)
							{
								IL_94:
								num2 = 8;
								if (!this.o_.0_oo_.(((ControlHolder)control).ChildControl.Controls, A_1))
								{
									goto IL_280;
								}
								IL_B3:
								num2 = 9;
								result = true;
							}
							else
							{
								IL_BD:
								num2 = 11;
								if (((ControlHolder)control).ControlType == ControlTypeEnum.PictureBox)
								{
									IL_D0:
									num2 = 12;
									if (!this.o_.0_oo_.(((CustomPictureBox)((ControlHolder)control).ChildControl).PictureBox1.Controls, A_1))
									{
										goto IL_280;
									}
									IL_FA:
									num2 = 13;
									result = true;
								}
								else
								{
									IL_104:
									num2 = 15;
									if (((ControlHolder)control).ControlType == ControlTypeEnum.TabControl)
									{
										IL_117:
										num2 = 16;
										IEnumerator enumerator2 = ((C1DockingTab)((ControlHolder)control).ChildControl).TabPages.GetEnumerator();
										while (enumerator2.MoveNext())
										{
											object obj2 = enumerator2.Current;
											O000O00Oo__oO o000O00Oo__oO = (O000O00Oo__oO)obj2;
											IL_147:
											num2 = 17;
											if (this.o_.0_oo_.(o000O00Oo__oO.Controls, A_1))
											{
												IL_15A:
												num2 = 18;
												result = true;
												goto IL_2AC;
											}
											IL_164:
											num2 = 19;
										}
										IL_170:
										num2 = 20;
										if (enumerator2 is IDisposable)
										{
											(enumerator2 as IDisposable).Dispose();
											goto IL_280;
										}
										goto IL_280;
									}
									else
									{
										IL_190:
										num2 = 22;
										if (((ControlHolder)control).ControlType == ControlTypeEnum.NavBar)
										{
											IL_1A3:
											num2 = 23;
											IEnumerator enumerator3 = ((C1NavBar)((ControlHolder)control).ChildControl).Panels.GetEnumerator();
											while (enumerator3.MoveNext())
											{
												object obj3 = enumerator3.Current;
												oo_0oooo0o oo_0oooo0o = (oo_0oooo0o)obj3;
												IL_1D3:
												num2 = 24;
												if (this.o_.0_oo_.(oo_0oooo0o.Controls, A_1))
												{
													IL_1E6:
													num2 = 25;
													result = true;
													goto IL_2AC;
												}
												IL_1F0:
												num2 = 26;
											}
											IL_1FC:
											num2 = 27;
											if (enumerator3 is IDisposable)
											{
												(enumerator3 as IDisposable).Dispose();
												goto IL_280;
											}
											goto IL_280;
										}
										else
										{
											IL_216:
											num2 = 29;
											if (((ControlHolder)control).ControlType != ControlTypeEnum.SplitContainer)
											{
												goto IL_280;
											}
											IL_229:
											num2 = 30;
											OOo__0ooOOO ooo__0ooOOO = (OOo__0ooOOO)((ControlHolder)control).ChildControl;
											IL_23F:
											num2 = 31;
											if (this.o_.0_oo_.(ooo__0ooOOO.O_00oOOOo.oO0.().Controls, A_1))
											{
												IL_257:
												num2 = 32;
												result = true;
											}
											else
											{
												IL_25E:
												num2 = 33;
												if (!this.o_.0_oo_.(ooo__0ooOOO.O.0_O0_.().Controls, A_1))
												{
													IL_27D:
													ooo__0ooOOO = null;
													goto IL_280;
												}
												IL_276:
												num2 = 34;
												result = true;
											}
										}
									}
								}
							}
						}
						IL_2AC:
						goto IL_39A;
					}
					IL_280:
					num2 = 36;
				}
				IL_28F:
				num2 = 37;
				if (enumerator is IDisposable)
				{
					(enumerator as IDisposable).Dispose();
				}
				IL_2A7:
				num2 = 38;
				result = false;
				goto IL_2AC;
				IL_2B1:
				int num3 = num4 + 1;
				num4 = 0;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num3);
				IL_35B:
				goto IL_38F;
				IL_35D:
				num4 = num2;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num);
				IL_36D:;
			}
			catch when (endfilter(obj4 is Exception & num != 0 & num4 == 0))
			{
				Exception ex = (Exception)obj5;
				goto IL_35D;
			}
			IL_38F:
			throw ProjectData.CreateProjectError(-2146828237);
			IL_39A:
			if (num4 != 0)
			{
				ProjectData.ClearProjectError();
			}
			return result;
		}

		// Token: 0x06003F72 RID: 16242 RVA: 0x001B9208 File Offset: 0x001B7408
		private void <<EMPTY_NAME>>(object A_0, ControlEventArgs A_1)
		{
		}

		// Token: 0x06003F73 RID: 16243 RVA: 0x001B920A File Offset: 0x001B740A
		private void <<EMPTY_NAME>>(object A_0, FormClosingEventArgs A_1)
		{
			if (A_1.CloseReason == CloseReason.UserClosing)
			{
				A_1.Cancel = true;
			}
		}

		// Token: 0x06003F74 RID: 16244 RVA: 0x001B921C File Offset: 0x001B741C
		private void <<EMPTY_NAME>>(object A_0, KeyEventArgs A_1)
		{
		}

		// Token: 0x06003F75 RID: 16245 RVA: 0x001B921E File Offset: 0x001B741E
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
		}

		// Token: 0x06003F76 RID: 16246 RVA: 0x001B9220 File Offset: 0x001B7420
		internal o\u3002\u3002\u3002\u3002\u3000\u3002(DataRow A_0)
		{
			int a_ = 18;
			base..ctor();
			base.ControlAdded += this.oO0O0_oo.0o.;
			base.FormClosing += this.o_.0_oo_.;
			base.KeyDown += this.o_.0_oo_.;
			base.Load += this.OOo0O0oO._.;
			base.ResizeBegin += this.O0o_.0oO.;
			base.ResizeEnd += this.o_.0_oo_.;
			this.O._0oO_O0__o. = new List<o\u3002\u3002\u3002\u3002\u3000\u3002.O__o0O_O0o__o>();
			this.O._0oO_O0__o. = new List<ControlHolder>();
			this.O._0oO_O0__o. = new Dictionary<string, object>();
			this.O_00O_000Oo.O. = new Dictionary<string, object>();
			this.O._0oO_O0__o. = new Dictionary<string, PropertyBase>();
			this.O._0oO_O0__o. = new FormProperty(this);
			this.oooOOO.o. = new List<O0O0_O__0Ooo>();
			this.Oo_O._O0. = new List<ControlHolder>();
			this.OOo_0O_.oo. = oo0_0OO00O.b("鎠鎢", a_);
			this.O_00O_000Oo.O. = oo0_0OO00O.b("閠", a_);
			this.o_0.00000Oo_o.();
			this.O._0oO_O0__o. = A_0;
			O__OO0__O.oO_OO0.OOoOO.(this.O._0oO_O0__o., this.O._0oO_O0__o., false);
		}

		// Token: 0x06003F77 RID: 16247 RVA: 0x001B9348 File Offset: 0x001B7548
		internal int <<EMPTY_NAME>>()
		{
			return this.OOo_0O_.oo.;
		}

		// Token: 0x06003F78 RID: 16248 RVA: 0x001B9350 File Offset: 0x001B7550
		internal void <<EMPTY_NAME>>(int A_0)
		{
			this.OOo_0O_.oo. = A_0;
		}

		// Token: 0x06003F79 RID: 16249 RVA: 0x001B9359 File Offset: 0x001B7559
		internal int <<EMPTY_NAME>>()
		{
			return this.Oo_O._O0.;
		}

		// Token: 0x06003F7A RID: 16250 RVA: 0x001B9361 File Offset: 0x001B7561
		internal void <<EMPTY_NAME>>(int A_0)
		{
			this.Oo_O._O0. = A_0;
		}

		// Token: 0x06003F7B RID: 16251 RVA: 0x001B936A File Offset: 0x001B756A
		internal void <<EMPTY_NAME>>()
		{
			O_0_OoOoO.o00._o.(this, base.Controls);
		}

		// Token: 0x06003F7C RID: 16252 RVA: 0x001B9378 File Offset: 0x001B7578
		internal void <<EMPTY_NAME>>()
		{
			O_0_OoOoO.O.O___ooo.(base.Controls);
		}

		// Token: 0x06003F7D RID: 16253 RVA: 0x001B9385 File Offset: 0x001B7585
		internal void <<EMPTY_NAME>>(object A_0, DragEventArgs A_1)
		{
		}

		// Token: 0x06003F7E RID: 16254 RVA: 0x001B9387 File Offset: 0x001B7587
		internal void <<EMPTY_NAME>>(object A_0, DragEventArgs A_1)
		{
			if (A_1.Data.GetDataPresent(typeof(TreeNode)))
			{
				A_1.Effect = DragDropEffects.All;
				return;
			}
			A_1.Effect = DragDropEffects.None;
		}

		// Token: 0x06003F7F RID: 16255 RVA: 0x001B93B3 File Offset: 0x001B75B3
		private void <<EMPTY_NAME>>(DataRow A_0, Control A_1)
		{
		}

		// Token: 0x06003F80 RID: 16256 RVA: 0x001B93B5 File Offset: 0x001B75B5
		internal PropertyBase <<EMPTY_NAME>>(ControlTypeEnum A_0, Control A_1, Point A_2, bool A_3 = true, DataRow A_4 = null, bool A_5 = true)
		{
			return null;
		}

		// Token: 0x06003F81 RID: 16257 RVA: 0x001B93B8 File Offset: 0x001B75B8
		internal string <<EMPTY_NAME>>(string A_0)
		{
			ControlHolder controlHolder = null;
			int num;
			for (;;)
			{
				num = 1;
				do
				{
					try
					{
						List<ControlHolder>.Enumerator enumerator = this.O._0oO_O0__o..GetEnumerator();
						while (enumerator.MoveNext())
						{
							controlHolder = enumerator.Current;
							if (Operators.CompareString(controlHolder.Name, A_0 + Conversions.ToString(num), true) == 0)
							{
								break;
							}
						}
					}
					finally
					{
						List<ControlHolder>.Enumerator enumerator;
						((IDisposable)enumerator).Dispose();
					}
					if (controlHolder == null || Operators.CompareString(controlHolder.Name, A_0 + Conversions.ToString(num), true) != 0)
					{
						goto IL_6D;
					}
					num++;
				}
				while (num <= 2147483647);
			}
			IL_6D:
			return A_0 + Conversions.ToString(num);
		}

		// Token: 0x06003F82 RID: 16258 RVA: 0x001B9468 File Offset: 0x001B7668
		internal void <<EMPTY_NAME>>(ControlHolder A_0)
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
				PropertyGrid propertyGrid = ((O\u3000\u3002\u3000\u3000\u3000o\u3002\u3002\u3002)base.MdiParent).Oo_.Oo_OO_0__O.();
				IL_1A:
				num2 = 3;
				ArrayList arrayList = new ArrayList();
				IL_23:
				num2 = 4;
				arrayList.AddRange(propertyGrid.SelectedObjects);
				IL_32:
				num2 = 5;
				if (!A_0.Selected)
				{
					goto IL_E4;
				}
				IL_3F:
				num2 = 6;
				if (arrayList.Contains(RuntimeHelpers.GetObjectValue(this.O._0oO_O0__o.[A_0.Key])))
				{
					goto IL_126;
				}
				IL_63:
				num2 = 7;
				arrayList.Add(RuntimeHelpers.GetObjectValue(this.O._0oO_O0__o.[A_0.Key]));
				IL_83:
				num2 = 8;
				IEnumerator enumerator = arrayList.GetEnumerator();
				while (enumerator.MoveNext())
				{
					object obj = enumerator.Current;
					Oo0000O_oO0 oo0000O_oO = (Oo0000O_oO0)obj;
					IL_9E:
					num2 = 9;
					if (oo0000O_oO.oOo0.0_O_oo_.() == this.O._0oO_O0__o.)
					{
						IL_B0:
						num2 = 10;
						arrayList.Remove(oo0000O_oO);
						break;
					}
					IL_BE:
					num2 = 12;
				}
				IL_CA:
				num2 = 13;
				if (enumerator is IDisposable)
				{
					(enumerator as IDisposable).Dispose();
					goto IL_126;
				}
				goto IL_126;
				IL_E4:
				num2 = 15;
				if (!arrayList.Contains(RuntimeHelpers.GetObjectValue(this.O._0oO_O0__o.[A_0.Key])))
				{
					goto IL_126;
				}
				IL_106:
				num2 = 16;
				arrayList.Remove(RuntimeHelpers.GetObjectValue(this.O._0oO_O0__o.[A_0.Key]));
				IL_126:
				num2 = 17;
				if (arrayList.Count <= 0)
				{
					goto IL_145;
				}
				IL_133:
				num2 = 18;
				propertyGrid.SelectedObjects = arrayList.ToArray();
				goto IL_14F;
				IL_145:
				num2 = 20;
				propertyGrid.SelectedObject = null;
				IL_14F:
				goto IL_1F5;
				IL_154:
				int num3 = num4 + 1;
				num4 = 0;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num3);
				IL_1B6:
				goto IL_1EA;
				IL_1B8:
				num4 = num2;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num);
				IL_1C8:;
			}
			catch when (endfilter(obj2 is Exception & num != 0 & num4 == 0))
			{
				Exception ex = (Exception)obj3;
				goto IL_1B8;
			}
			IL_1EA:
			throw ProjectData.CreateProjectError(-2146828237);
			IL_1F5:
			if (num4 != 0)
			{
				ProjectData.ClearProjectError();
			}
		}

		// Token: 0x06003F83 RID: 16259 RVA: 0x001B9690 File Offset: 0x001B7890
		internal void <<EMPTY_NAME>>()
		{
			int a_ = 7;
			int num;
			int num5;
			object obj;
			try
			{
				IL_09:
				ProjectData.ClearProjectError();
				num = 1;
				IL_10:
				int num2 = 2;
				ComboBox comboBox = new ComboBox();
				IL_18:
				num2 = 3;
				List<ControlHolder>.Enumerator enumerator = this.O._0oO_O0__o..GetEnumerator();
				while (enumerator.MoveNext())
				{
					ControlHolder item = enumerator.Current;
					IL_32:
					num2 = 4;
					comboBox.Items.Add(item);
					IL_42:
					num2 = 5;
				}
				IL_4D:
				num2 = 6;
				((IDisposable)enumerator).Dispose();
				IL_5C:
				num2 = 7;
				comboBox.DisplayMember = oo0_0OO00O.b("튕솟\udba1장얧쾩", a_);
				IL_72:
				num2 = 8;
				comboBox.Sorted = true;
				IL_7B:
				num2 = 9;
				ComboBox comboBox2 = ((O\u3000\u3002\u3000\u3000\u3000o\u3002\u3002\u3002)base.MdiParent).Oo_.Oo_OO_0__O.();
				IL_90:
				num2 = 10;
				comboBox2.Items.Clear();
				IL_9F:
				num2 = 11;
				comboBox2.Items.Add(this);
				IL_B0:
				num2 = 12;
				int num3 = comboBox.Items.Count - 1;
				for (int i = 0; i <= num3; i++)
				{
					IL_C7:
					num2 = 13;
					comboBox2.Items.Add(RuntimeHelpers.GetObjectValue(comboBox.Items[i]));
					IL_E9:
					num2 = 14;
				}
				IL_F8:
				num2 = 15;
				comboBox2.DisplayMember = oo0_0OO00O.b("튕솟\udba1장얧쾩", a_);
				IL_110:
				comboBox2 = null;
				IL_113:
				goto IL_1A9;
				IL_118:
				int num4 = num5 + 1;
				num5 = 0;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num4);
				IL_16A:
				goto IL_19E;
				IL_16C:
				num5 = num2;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num);
				IL_17C:;
			}
			catch when (endfilter(obj is Exception & num != 0 & num5 == 0))
			{
				Exception ex = (Exception)obj2;
				goto IL_16C;
			}
			IL_19E:
			throw ProjectData.CreateProjectError(-2146828237);
			IL_1A9:
			if (num5 != 0)
			{
				ProjectData.ClearProjectError();
			}
		}

		// Token: 0x06003F84 RID: 16260 RVA: 0x001B986C File Offset: 0x001B7A6C
		internal void <<EMPTY_NAME>>(ControlHolder A_0)
		{
			((O\u3000\u3002\u3000\u3000\u3000o\u3002\u3002\u3002)base.MdiParent).o.0_0oo0.().Text = "";
			ComboBox comboBox = ((O\u3000\u3002\u3000\u3000\u3000o\u3002\u3002\u3002)base.MdiParent).Oo_.Oo_OO_0__O.();
			if (A_0.Activated)
			{
				if (comboBox.Items.Contains(A_0))
				{
					comboBox.SelectedItem = A_0;
				}
				((O\u3000\u3002\u3000\u3000\u3000o\u3002\u3002\u3002)base.MdiParent).Oo_.Oo_OO_0__O.().SelectedObject = RuntimeHelpers.GetObjectValue(this.O_00O_000Oo.O.[A_0.Key]);
			}
			else
			{
				comboBox.SelectedItem = null;
				((O\u3000\u3002\u3000\u3000\u3000o\u3002\u3002\u3002)base.MdiParent).Oo_.Oo_OO_0__O.().SelectedObject = null;
			}
		}

		// Token: 0x17000DC5 RID: 3525
		// (get) Token: 0x06003F85 RID: 16261 RVA: 0x001B9910 File Offset: 0x001B7B10
		public string DisplayName
		{
			get
			{
				int a_ = 12;
				return this.O._0oO_O0__o.[oo0_0OO00O.b("햚ﲜ쒠", a_)].ToString() + oo0_0OO00O.b("뎚૦糍袠", a_);
			}
		}

		// Token: 0x06003F86 RID: 16262 RVA: 0x001B9957 File Offset: 0x001B7B57
		internal void <<EMPTY_NAME>>()
		{
		}

		// Token: 0x06003F87 RID: 16263 RVA: 0x001B9959 File Offset: 0x001B7B59
		internal void <<EMPTY_NAME>>()
		{
		}

		// Token: 0x06003F88 RID: 16264 RVA: 0x001B995C File Offset: 0x001B7B5C
		internal void <<EMPTY_NAME>>()
		{
			int a_ = 7;
			base.AutoScrollPosition = new Point(0, 0);
			string text = O__OO0__O.O.__.(this.O._0oO_O0__o., true, '\v', false);
			this.O._0oO_O0__o.[oo0_0OO00O.b("욕ﮝ튟횡\udda3", a_)] = O__OO0__O.O.__.(this.O._0oO_O0__o., false, '\v', false);
			if (Operators.CompareString(text, "", true) > 0)
			{
				this.O._0oO_O0__o.[oo0_0OO00O.b("햕ﺙ鍊", a_)] = o__Oo__OOO0_.o__0__.o0o0O_.(text, o0oO0O0_0__.o0.oO_oo_o.(), o0oO0O0_0__.o0.oO_oo_o.());
			}
			else
			{
				this.O._0oO_O0__o.[oo0_0OO00O.b("햕ﺙ鍊", a_)] = null;
			}
			this.O._0oO_O0__o.[oo0_0OO00O.b("슕聯ﮝ", a_)] = this.O._0oO_O0__o..TablName;
			this.O._0oO_O0__o.[oo0_0OO00O.b("힕톝킟잡쪣", a_)] = this.O._0oO_O0__o..AutoOpen;
			try
			{
				foreach (object obj in base.Controls)
				{
					Control control = (Control)obj;
					if (control is ControlHolder)
					{
						((ControlHolder)control).o.OOoO0.();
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
			DataRow[] array = this.O._0oO_O0__o..Table.Select(oo0_0OO00O.b("튕ﶗ鍊얟芡馣蚥ﲧ\ud8a9\ud9ab쮭", a_), "", DataViewRowState.CurrentRows);
			for (int i = array.Length - 1; i >= 0; i += -1)
			{
				DataRow dataRow = array[i];
				if (dataRow.RowState != DataRowState.Deleted && dataRow.RowState != DataRowState.Detached && dataRow[oo0_0OO00O.b("튕ﶗ鍊얟", a_)] != DBNull.Value && Conversions.ToBoolean(dataRow[oo0_0OO00O.b("튕ﶗ鍊얟", a_)]))
				{
					dataRow.Delete();
				}
			}
			DataRow dataRow2 = O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.O_Ooo_0.OOooO.()].Rows.Find(new object[]
			{
				this.O._0oO_O0__o.[oo0_0OO00O.b("\udd95ﶗ", a_)].ToString(),
				oooOo.Oooo.o00.
			});
			if (dataRow2 != null)
			{
				dataRow2[oo0_0OO00O.b("햕瀞잟", a_)] = "";
				OooOOoOOo.oO.Oo_OO.(dataRow2);
			}
			string o0._0_. = ((O\u3000\u3002\u3000\u3000\u3000o\u3002\u3002\u3002)base.MdiParent).O0._0_.;
			DataRow dataRow3 = O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.O_Ooo_0.OOooO.()].Rows.Find(new object[]
			{
				this.O._0oO_O0__o.[oo0_0OO00O.b("\udd95ﶗ", a_)].ToString(),
				oooOo.OO_0.000OO_.
			});
			if (dataRow3 == null)
			{
				if (Operators.CompareString(o0._0_., "", true) > 0)
				{
					dataRow3 = O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.O_Ooo_0.OOooO.()].NewRow();
					dataRow3[oo0_0OO00O.b("\ud895聯鍊", a_)] = this.O._0oO_O0__o.[oo0_0OO00O.b("\udd95ﶗ", a_)].ToString();
					dataRow3[oo0_0OO00O.b("슕鍊", a_)] = oooOo.OO_0.000OO_.;
					dataRow3[oo0_0OO00O.b("햕瀞잟", a_)] = o0._0_.;
					O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.O_Ooo_0.OOooO.()].Rows.Add(dataRow3);
				}
			}
			else
			{
				dataRow3[oo0_0OO00O.b("햕瀞잟", a_)] = o0._0_.;
			}
			OooOOoOOo.OoO_0_OoO_._.(O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.O_Ooo_0.OOooO.()], true);
		}

		// Token: 0x06003F89 RID: 16265 RVA: 0x001B9D10 File Offset: 0x001B7F10
		internal void <<EMPTY_NAME>>(string A_0)
		{
			ooOOoOO0__O ooOOoOO0__O = new ooOOoOO0__O(A_0);
			this.o.O0_0_0Oo.(base.Controls, ooOOoOO0__O);
			if (ooOOoOO0__O.o0_oOo_._0O.() > 0)
			{
				this.oooOOO.o..Add(ooOOoOO0__O);
			}
		}

		// Token: 0x06003F8A RID: 16266 RVA: 0x001B9D48 File Offset: 0x001B7F48
		internal void <<EMPTY_NAME>>(Control.ControlCollection A_0, ooOOoOO0__O A_1)
		{
			try
			{
				foreach (object obj in A_0)
				{
					Control control = (Control)obj;
					if (control is ControlHolder)
					{
						ControlHolder controlHolder = (ControlHolder)control;
						if (controlHolder.Selected)
						{
							A_1.o0_oOo_._0O.(this.O._0oO_O0__o.[controlHolder.Key]);
						}
						if (controlHolder.ControlType == ControlTypeEnum.Panel | controlHolder.ControlType == ControlTypeEnum.GroupBox | controlHolder.ControlType == ControlTypeEnum.Gauges | controlHolder.ControlType == ControlTypeEnum.Map)
						{
							this.o.O0_0_0Oo.(controlHolder.ChildControl.Controls, A_1);
						}
						else if (controlHolder.ControlType == ControlTypeEnum.PictureBox)
						{
							this.o.O0_0_0Oo.(((CustomPictureBox)controlHolder.ChildControl).PictureBox1.Controls, A_1);
						}
						else
						{
							if (controlHolder.ControlType == ControlTypeEnum.TabControl)
							{
								try
								{
									foreach (object obj2 in ((C1DockingTab)controlHolder.ChildControl).TabPages)
									{
										O000O00Oo__oO o000O00Oo__oO = (O000O00Oo__oO)obj2;
										this.o.O0_0_0Oo.(o000O00Oo__oO.Controls, A_1);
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
										oo_0oooo0o oo_0oooo0o = (oo_0oooo0o)obj3;
										this.o.O0_0_0Oo.(oo_0oooo0o.Controls, A_1);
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
								this.o.O0_0_0Oo.(ooo__0ooOOO.O_00oOOOo.oO0.().Controls, A_1);
								this.o.O0_0_0Oo.(ooo__0ooOOO.O.0_O0_.().Controls, A_1);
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

		// Token: 0x06003F8B RID: 16267 RVA: 0x001B9F80 File Offset: 0x001B8180
		internal ooOOoOO0__O <<EMPTY_NAME>>(string A_0)
		{
			ooOOoOO0__O ooOOoOO0__O = new ooOOoOO0__O(A_0);
			this.o.O0_0_0Oo.(base.Controls, ooOOoOO0__O);
			ooOOoOO0__O result;
			if (ooOOoOO0__O.o0_oOo_._0O.() > 0)
			{
				result = ooOOoOO0__O;
			}
			else
			{
				result = null;
			}
			return result;
		}

		// Token: 0x06003F8C RID: 16268 RVA: 0x001B9FB4 File Offset: 0x001B81B4
		internal void <<EMPTY_NAME>>()
		{
			if (this.oooOOO.o..Count > 0)
			{
				if (!(this.oooOOO.o.[this.oooOOO.o..Count - 1] is OOooOOO))
				{
					O_0_OoOoO.O__.0o_0.(base.Controls);
				}
				this.oooOOO.o.[this.oooOOO.o..Count - 1].O0.oO0_.();
				this.oooOOO.o..RemoveAt(this.oooOOO.o..Count - 1);
			}
		}

		// Token: 0x06003F8D RID: 16269 RVA: 0x001BA030 File Offset: 0x001B8230
		internal void <<EMPTY_NAME>>()
		{
			OO0_0__O0O oo0_0__O0O = new OO0_0__O0O();
			this.oO0O0_oo.0o.(base.Controls, ref oo0_0__O0O, false);
			if (oo0_0__O0O.o0Oo0.OO__0O.() > 0)
			{
				this.oooOOO.o..Add(oo0_0__O0O);
				this.O.OOO__o.();
			}
			((O\u3000\u3002\u3000\u3000\u3000o\u3002\u3002\u3002)base.MdiParent).Oo_.Oo_OO_0__O.().SelectedIndex = 0;
		}

		// Token: 0x06003F8E RID: 16270 RVA: 0x001BA083 File Offset: 0x001B8283
		internal void <<EMPTY_NAME>>(Control.ControlCollection A_0, ref OO0_0__O0O A_1, bool A_2)
		{
		}

		// Token: 0x06003F8F RID: 16271 RVA: 0x001BA088 File Offset: 0x001B8288
		private void <<EMPTY_NAME>>(Control.ControlCollection A_0)
		{
			int num;
			int num4;
			object obj3;
			try
			{
				IL_00:
				ProjectData.ClearProjectError();
				num = 1;
				IL_07:
				int num2 = 2;
				for (int i = A_0.Count - 1; i >= 0; i += -1)
				{
					IL_18:
					num2 = 3;
					Control control = A_0[i];
					IL_23:
					num2 = 4;
					if (control is ControlHolder)
					{
						IL_30:
						num2 = 5;
						ControlHolder controlHolder = (ControlHolder)control;
						IL_3A:
						num2 = 6;
						if (controlHolder.ControlType == ControlTypeEnum.Panel | controlHolder.ControlType == ControlTypeEnum.GroupBox | controlHolder.ControlType == ControlTypeEnum.Gauges | controlHolder.ControlType == ControlTypeEnum.Map)
						{
							IL_6D:
							num2 = 7;
							this.oO0O0_oo.0o.(controlHolder.ChildControl.Controls);
						}
						else
						{
							IL_86:
							num2 = 9;
							if (controlHolder.ControlType == ControlTypeEnum.PictureBox)
							{
								IL_94:
								num2 = 10;
								this.oO0O0_oo.0o.(((CustomPictureBox)controlHolder.ChildControl).PictureBox1.Controls);
							}
							else
							{
								IL_B8:
								num2 = 12;
								if (controlHolder.ControlType == ControlTypeEnum.TabControl)
								{
									IL_C6:
									num2 = 13;
									IEnumerator enumerator = ((C1DockingTab)controlHolder.ChildControl).TabPages.GetEnumerator();
									while (enumerator.MoveNext())
									{
										object obj = enumerator.Current;
										O000O00Oo__oO o000O00Oo__oO = (O000O00Oo__oO)obj;
										IL_F1:
										num2 = 14;
										this.oO0O0_oo.0o.(o000O00Oo__oO.Controls);
										IL_101:
										num2 = 15;
									}
									IL_10D:
									num2 = 16;
									if (enumerator is IDisposable)
									{
										(enumerator as IDisposable).Dispose();
									}
								}
								else
								{
									IL_12D:
									num2 = 18;
									if (controlHolder.ControlType == ControlTypeEnum.NavBar)
									{
										IL_13B:
										num2 = 19;
										IEnumerator enumerator2 = ((C1NavBar)controlHolder.ChildControl).Panels.GetEnumerator();
										while (enumerator2.MoveNext())
										{
											object obj2 = enumerator2.Current;
											oo_0oooo0o oo_0oooo0o = (oo_0oooo0o)obj2;
											IL_166:
											num2 = 20;
											this.oO0O0_oo.0o.(oo_0oooo0o.Controls);
											IL_176:
											num2 = 21;
										}
										IL_182:
										num2 = 22;
										if (enumerator2 is IDisposable)
										{
											(enumerator2 as IDisposable).Dispose();
										}
									}
									else
									{
										IL_19C:
										num2 = 24;
										if (controlHolder.ControlType == ControlTypeEnum.SplitContainer)
										{
											IL_1AA:
											num2 = 25;
											OOo__0ooOOO ooo__0ooOOO = (OOo__0ooOOO)controlHolder.ChildControl;
											IL_1BB:
											num2 = 26;
											this.oO0O0_oo.0o.(ooo__0ooOOO.O_00oOOOo.oO0.().Controls);
											IL_1D0:
											num2 = 27;
											this.oO0O0_oo.0o.(ooo__0ooOOO.O.0_O0_.().Controls);
											IL_1E5:
											ooo__0ooOOO = null;
										}
									}
								}
							}
						}
						IL_1E8:
						num2 = 29;
						if (controlHolder.Selected)
						{
							IL_1F4:
							num2 = 30;
							controlHolder.Selected = false;
						}
						IL_1FF:
						num2 = 31;
						if (controlHolder.DataRow.RowState != DataRowState.Deleted)
						{
							IL_211:
							num2 = 32;
							controlHolder.DataRow.Delete();
						}
						IL_220:
						num2 = 33;
						this.O._0oO_O0__o..Remove((ControlHolder)control);
						IL_235:
						num2 = 34;
						this.O._0oO_O0__o..Remove(controlHolder.Key);
						IL_24B:
						num2 = 35;
						this.O._0oO_O0__o..Remove(controlHolder.Key);
						IL_261:
						num2 = 36;
						this.O_00O_000Oo.O..Remove(controlHolder.Key);
						IL_277:
						num2 = 37;
						A_0.Remove(control);
						IL_281:
						controlHolder = null;
					}
					IL_284:
					num2 = 39;
				}
				IL_295:
				goto IL_387;
				IL_29A:
				int num3 = num4 + 1;
				num4 = 0;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num3);
				IL_348:
				goto IL_37C;
				IL_34A:
				num4 = num2;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num);
				IL_35A:;
			}
			catch when (endfilter(obj3 is Exception & num != 0 & num4 == 0))
			{
				Exception ex = (Exception)obj4;
				goto IL_34A;
			}
			IL_37C:
			throw ProjectData.CreateProjectError(-2146828237);
			IL_387:
			if (num4 != 0)
			{
				ProjectData.ClearProjectError();
			}
		}

		// Token: 0x06003F90 RID: 16272 RVA: 0x001BA440 File Offset: 0x001B8640
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			int a_ = 15;
			this.OOo_0O_.oo. = new o00000oOoo_0(oo0_0OO00O.b("춝즟\ud8a1솣", a_), this.O._0oO_O0__o.);
		}

		// Token: 0x06003F91 RID: 16273 RVA: 0x001BA475 File Offset: 0x001B8675
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			if (this.OOo_0O_.oo. != null)
			{
				this.oooOOO.o..Add(this.OOo_0O_.oo.);
				this.OOo_0O_.oo. = null;
				((O\u3000\u3002\u3000\u3000\u3000o\u3002\u3002\u3002)base.MdiParent).Oo_.Oo_OO_0__O.().Refresh();
			}
		}

		// Token: 0x04001A39 RID: 6713
		private IContainer <<EMPTY_NAME>>;

		// Token: 0x04001A3A RID: 6714
		internal DataRow <<EMPTY_NAME>>;

		// Token: 0x04001A3B RID: 6715
		private bool <<EMPTY_NAME>>;

		// Token: 0x04001A3C RID: 6716
		private Point <<EMPTY_NAME>>;

		// Token: 0x04001A3D RID: 6717
		private Rectangle <<EMPTY_NAME>>;

		// Token: 0x04001A3E RID: 6718
		private List<o\u3002\u3002\u3002\u3002\u3000\u3002.O__o0O_O0o__o> <<EMPTY_NAME>>;

		// Token: 0x04001A3F RID: 6719
		private Rectangle <<EMPTY_NAME>>;

		// Token: 0x04001A40 RID: 6720
		private int <<EMPTY_NAME>>;

		// Token: 0x04001A41 RID: 6721
		private int <<EMPTY_NAME>>;

		// Token: 0x04001A42 RID: 6722
		internal List<ControlHolder> <<EMPTY_NAME>>;

		// Token: 0x04001A43 RID: 6723
		internal Dictionary<string, object> <<EMPTY_NAME>>;

		// Token: 0x04001A44 RID: 6724
		internal Dictionary<string, object> <<EMPTY_NAME>>;

		// Token: 0x04001A45 RID: 6725
		internal Dictionary<string, PropertyBase> <<EMPTY_NAME>>;

		// Token: 0x04001A46 RID: 6726
		internal FormProperty <<EMPTY_NAME>>;

		// Token: 0x04001A47 RID: 6727
		internal List<O0O0_O__0Ooo> <<EMPTY_NAME>>;

		// Token: 0x04001A48 RID: 6728
		internal List<ControlHolder> <<EMPTY_NAME>>;

		// Token: 0x04001A49 RID: 6729
		private o00000oOoo_0 <<EMPTY_NAME>>;

		// Token: 0x04001A4A RID: 6730
		private string <<EMPTY_NAME>>;

		// Token: 0x04001A4B RID: 6731
		private string <<EMPTY_NAME>>;

		// Token: 0x020003F1 RID: 1009
		private struct O__o0O_O0o__o
		{
			// Token: 0x06003F92 RID: 16274 RVA: 0x001BA4AC File Offset: 0x001B86AC
			internal O__o0O_O0o__o(int A_0, int A_1, int A_2)
			{
				this = default(o\u3002\u3002\u3002\u3002\u3000\u3002.O__o0O_O0o__o);
				this.oooOOO.o. = A_0;
				this.OO00oO_.__0oO. = A_1;
				this.O00oo.00. = A_2;
			}

			// Token: 0x04001A4C RID: 6732
			internal int <<EMPTY_NAME>>;

			// Token: 0x04001A4D RID: 6733
			internal int <<EMPTY_NAME>>;

			// Token: 0x04001A4E RID: 6734
			internal int <<EMPTY_NAME>>;
		}
	}
}
