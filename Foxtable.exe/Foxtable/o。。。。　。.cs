using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.OleDb;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Windows.Forms;
using ADODB;
using ADOX;
using C1.Win.C1Command;
using C1.Win.C1Gauge;
using C1.Win.C1Input;
using Foxtable.My;
using Foxtable.Syscmd;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x02000400 RID: 1024
	[DesignerGenerated]
	internal partial class o\u3002\u3002\u3002\u3002\u3000\u3002 : Form, O_00
	{
		// Token: 0x060041EC RID: 16876 RVA: 0x001E07A3 File Offset: 0x001DE9A3
		[DebuggerNonUserCode]
		protected virtual void <<EMPTY_NAME>>(bool A_0)
		{
			if (A_0 && this.OOo_0O_.oo. != null)
			{
				this.OOo_0O_.oo..Dispose();
			}
			base.Dispose(A_0);
		}

		// Token: 0x060041ED RID: 16877 RVA: 0x001E07C4 File Offset: 0x001DE9C4
		[DebuggerStepThrough]
		private void <<EMPTY_NAME>>()
		{
			int a_ = 12;
			base.SuspendLayout();
			this.AllowDrop = true;
			base.AutoScaleDimensions = new SizeF(6f, 12f);
			base.AutoScaleMode = AutoScaleMode.Font;
			base.ClientSize = new Size(503, 407);
			base.KeyPreview = true;
			base.Location = new Point(20, 20);
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = oo0_0OO00O.b("잧芫麯花骳隷", a_);
			base.ShowIcon = false;
			base.StartPosition = FormStartPosition.Manual;
			this.Text = oo0_0OO00O.b("㿝䧺", a_);
			base.ResumeLayout(false);
		}

		// Token: 0x060041EE RID: 16878
		[DllImport("gdi32.dll")]
		private static extern int GetPixel(IntPtr A_0, int A_1, int A_2);

		// Token: 0x060041EF RID: 16879
		[DllImport("gdi32.dll")]
		private static extern int SetPixel(IntPtr A_0, int A_1, int A_2, int A_3);

		// Token: 0x060041F0 RID: 16880 RVA: 0x001E087C File Offset: 0x001DEA7C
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
				if (A_0 != this || Control.ModifierKeys == System.Windows.Forms.Keys.Control)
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

		// Token: 0x060041F1 RID: 16881 RVA: 0x001E0A70 File Offset: 0x001DEC70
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

		// Token: 0x060041F2 RID: 16882 RVA: 0x001E0AF0 File Offset: 0x001DECF0
		internal void <<EMPTY_NAME>>(object A_0, MouseEventArgs A_1)
		{
			int num;
			int num6;
			object obj;
			try
			{
				IL_00:
				ProjectData.ClearProjectError();
				num = 1;
				IL_07:
				int num2 = 2;
				Graphics graphics = ((Control)A_0).CreateGraphics();
				IL_15:
				num2 = 3;
				if (!(A_1.Button == MouseButtons.Left & this.OOo_0O_.oo.))
				{
					goto IL_2F1;
				}
				IL_30:
				num2 = 4;
				if (this.O._0oO_O0__o..IsEmpty)
				{
					goto IL_87;
				}
				IL_3F:
				num2 = 5;
				if (((Control)A_0).BackgroundImage != null)
				{
					goto IL_7D;
				}
				IL_4E:
				num2 = 6;
				Pen pen = new Pen(((Control)A_0).BackColor);
				IL_62:
				num2 = 7;
				graphics.DrawRectangle(pen, this.O._0oO_O0__o.);
				IL_72:
				num2 = 8;
				pen.Dispose();
				goto IL_87;
				IL_7D:
				num2 = 10;
				this.o_0.00000Oo_o.(graphics);
				IL_87:
				num2 = 11;
				Rectangle rectangle = new Rectangle(Math.Min(this.oooOOO.o..X, A_1.X), Math.Min(this.oooOOO.o..Y, A_1.Y), Math.Abs(A_1.X - this.oooOOO.o..X), Math.Abs(A_1.Y - this.oooOOO.o..Y));
				IL_EB:
				num2 = 12;
				if (!(A_0 is oo_0oooo0o))
				{
					goto IL_104;
				}
				IL_F6:
				num2 = 13;
				((oo_0oooo0o)A_0).Refresh();
				IL_104:
				num2 = 14;
				if (!(A_0 is PictureBox) || ((PictureBox)A_0).Image == null)
				{
					goto IL_12A;
				}
				IL_11C:
				num2 = 15;
				((PictureBox)A_0).Refresh();
				IL_12A:
				num2 = 16;
				if (!(A_0 is C1Gauge))
				{
					goto IL_143;
				}
				IL_135:
				num2 = 17;
				((C1Gauge)A_0).Refresh();
				IL_143:
				num2 = 18;
				if (((Control)A_0).BackgroundImage == null)
				{
					goto IL_2A4;
				}
				IL_156:
				num2 = 19;
				this.O._0oO_O0__o..Clear();
				IL_164:
				num2 = 20;
				IntPtr hdc = graphics.GetHdc();
				IL_16F:
				num2 = 21;
				int x = rectangle.X;
				int num3 = rectangle.X + rectangle.Width;
				for (int i = x; i <= num3; i++)
				{
					IL_18E:
					num2 = 22;
					this.O._0oO_O0__o..Add(new o\u3002\u3002\u3002\u3002\u3000\u3002.O__o0O_O0o__o(i, rectangle.Y, o\u3002\u3002\u3002\u3002\u3000\u3002.GetPixel(hdc, i, rectangle.Y)));
					IL_1BA:
					num2 = 23;
					this.O._0oO_O0__o..Add(new o\u3002\u3002\u3002\u3002\u3000\u3002.O__o0O_O0o__o(i, rectangle.Y + rectangle.Height, o\u3002\u3002\u3002\u3002\u3000\u3002.GetPixel(hdc, i, rectangle.Y + rectangle.Height)));
					IL_1F6:
					num2 = 24;
				}
				IL_205:
				num2 = 25;
				int y = rectangle.Y;
				int num4 = rectangle.Y + rectangle.Height;
				for (int j = y; j <= num4; j++)
				{
					IL_224:
					num2 = 26;
					this.O._0oO_O0__o..Add(new o\u3002\u3002\u3002\u3002\u3000\u3002.O__o0O_O0o__o(rectangle.X, j, o\u3002\u3002\u3002\u3002\u3000\u3002.GetPixel(hdc, rectangle.X, j)));
					IL_250:
					num2 = 27;
					this.O._0oO_O0__o..Add(new o\u3002\u3002\u3002\u3002\u3000\u3002.O__o0O_O0o__o(rectangle.X + rectangle.Width, j, o\u3002\u3002\u3002\u3002\u3000\u3002.GetPixel(hdc, rectangle.X + rectangle.Width, j)));
					IL_28C:
					num2 = 28;
				}
				IL_29B:
				num2 = 29;
				graphics.ReleaseHdc();
				IL_2A4:
				num2 = 30;
				pen = new Pen(((Control)A_0).ForeColor);
				IL_2B9:
				num2 = 31;
				pen.DashStyle = DashStyle.Dot;
				IL_2C4:
				num2 = 32;
				graphics.DrawRectangle(pen, rectangle);
				IL_2D1:
				num2 = 33;
				this.O._0oO_O0__o. = rectangle;
				IL_2DC:
				num2 = 34;
				pen.Dispose();
				IL_2E6:
				num2 = 35;
				graphics.Dispose();
				goto IL_36E;
				IL_2F1:
				num2 = 37;
				this.OOo_0O_.oo. = false;
				IL_2FB:
				num2 = 38;
				if (this.O._0oO_O0__o..IsEmpty)
				{
					goto IL_36E;
				}
				IL_30B:
				num2 = 39;
				pen = new Pen(((Control)A_0).BackColor);
				IL_320:
				num2 = 40;
				if (((Control)A_0).BackgroundImage != null)
				{
					goto IL_343;
				}
				IL_330:
				num2 = 41;
				graphics.DrawRectangle(pen, this.O._0oO_O0__o.);
				goto IL_34D;
				IL_343:
				num2 = 43;
				this.o_0.00000Oo_o.(graphics);
				IL_34D:
				num2 = 44;
				this.O._0oO_O0__o. = Rectangle.Empty;
				IL_35B:
				num2 = 45;
				pen.Dispose();
				IL_365:
				num2 = 46;
				graphics.Dispose();
				IL_36E:
				goto IL_47C;
				IL_373:
				int num5 = num6 + 1;
				num6 = 0;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num5);
				IL_43D:
				goto IL_471;
				IL_43F:
				num6 = num2;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num);
				IL_44F:;
			}
			catch when (endfilter(obj is Exception & num != 0 & num6 == 0))
			{
				Exception ex = (Exception)obj2;
				goto IL_43F;
			}
			IL_471:
			throw ProjectData.CreateProjectError(-2146828237);
			IL_47C:
			if (num6 != 0)
			{
				ProjectData.ClearProjectError();
			}
		}

		// Token: 0x060041F3 RID: 16883 RVA: 0x001E0FA0 File Offset: 0x001DF1A0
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
				this.OOo_0O_.oo. = false;
				IL_10:
				num2 = 3;
				if (this.O._0oO_O0__o..IsEmpty)
				{
					goto IL_1B5;
				}
				IL_22:
				num2 = 4;
				this.O_00O_000Oo.O. = new Rectangle(Math.Min(this.oooOOO.o..X, A_1.X), Math.Min(this.oooOOO.o..Y, A_1.Y), Math.Abs(A_1.X - this.oooOOO.o..X), Math.Abs(A_1.Y - this.oooOOO.o..Y));
				IL_89:
				num2 = 5;
				Graphics graphics = ((Control)A_0).CreateGraphics();
				IL_97:
				num2 = 6;
				Pen pen = new Pen(((Control)A_0).BackColor);
				IL_AB:
				num2 = 7;
				if (((Control)A_0).BackgroundImage != null)
				{
					goto IL_CC;
				}
				IL_BA:
				num2 = 8;
				graphics.DrawRectangle(pen, this.O._0oO_O0__o.);
				goto IL_D6;
				IL_CC:
				num2 = 10;
				this.o_0.00000Oo_o.(graphics);
				IL_D6:
				num2 = 11;
				pen.Dispose();
				IL_E0:
				num2 = 12;
				graphics.Dispose();
				IL_E9:
				num2 = 13;
				if (this.O_00O_000Oo.O..Width < 2 && this.O_00O_000Oo.O..Height < 2)
				{
					goto IL_141;
				}
				IL_108:
				num2 = 14;
				if (!(A_0 != this & Control.ModifierKeys != System.Windows.Forms.Keys.Control))
				{
					goto IL_132;
				}
				IL_124:
				num2 = 15;
				O_0_OoOoO.O__.0o_0.(base.Controls);
				IL_132:
				num2 = 16;
				this.o.O0_0_0Oo.(RuntimeHelpers.GetObjectValue(A_0));
				IL_141:
				num2 = 17;
				this.O._0oO_O0__o. = Rectangle.Empty;
				IL_14F:
				num2 = 18;
				this.O._0oO_O0__o..Clear();
				IL_15D:
				num2 = 19;
				if (!(A_0 is oo_0oooo0o))
				{
					goto IL_176;
				}
				IL_168:
				num2 = 20;
				((oo_0oooo0o)A_0).Refresh();
				IL_176:
				num2 = 21;
				if (!(A_0 is PictureBox) || ((PictureBox)A_0).Image == null)
				{
					goto IL_19C;
				}
				IL_18E:
				num2 = 22;
				((PictureBox)A_0).Refresh();
				IL_19C:
				num2 = 23;
				if (!(A_0 is C1Gauge))
				{
					goto IL_1B5;
				}
				IL_1A7:
				num2 = 24;
				((C1Gauge)A_0).Refresh();
				IL_1B5:
				goto IL_26B;
				IL_1BA:
				int num3 = num4 + 1;
				num4 = 0;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num3);
				IL_22C:
				goto IL_260;
				IL_22E:
				num4 = num2;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num);
				IL_23E:;
			}
			catch when (endfilter(obj is Exception & num != 0 & num4 == 0))
			{
				Exception ex = (Exception)obj2;
				goto IL_22E;
			}
			IL_260:
			throw ProjectData.CreateProjectError(-2146828237);
			IL_26B:
			if (num4 != 0)
			{
				ProjectData.ClearProjectError();
			}
		}

		// Token: 0x060041F4 RID: 16884 RVA: 0x001E123C File Offset: 0x001DF43C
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

		// Token: 0x060041F5 RID: 16885 RVA: 0x001E12C0 File Offset: 0x001DF4C0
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

		// Token: 0x060041F6 RID: 16886 RVA: 0x001E168C File Offset: 0x001DF88C
		private void <<EMPTY_NAME>>(object A_0, ControlEventArgs A_1)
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
				if (this.O0oo0o_0.0. != 0)
				{
					goto IL_8E;
				}
				IL_11:
				num2 = 3;
				this.O0oo0o_0.0. = 1;
				IL_1A:
				num2 = 4;
				if (this.O._0oO_O0__o..O.O__o_0O.())
				{
					goto IL_8E;
				}
				IL_29:
				num2 = 5;
				TreeView treeView = ((O\u3000\u3002\u3000\u3000\u3000o\u3002\u3002\u3002)base.MdiParent).O0.oO_o00OO0oo.();
				IL_3C:
				num2 = 6;
				IEnumerator enumerator = treeView.Nodes.GetEnumerator();
				while (enumerator.MoveNext())
				{
					object obj = enumerator.Current;
					TreeNode treeNode = (TreeNode)obj;
					IL_5B:
					num2 = 7;
					treeNode.Name = treeNode.Text;
					IL_6B:
					num2 = 8;
				}
				IL_76:
				num2 = 9;
				if (enumerator is IDisposable)
				{
					(enumerator as IDisposable).Dispose();
				}
				IL_8E:
				goto IL_105;
				IL_90:
				int num3 = num4 + 1;
				num4 = 0;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num3);
				IL_C6:
				goto IL_FA;
				IL_C8:
				num4 = num2;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num);
				IL_D8:;
			}
			catch when (endfilter(obj2 is Exception & num != 0 & num4 == 0))
			{
				Exception ex = (Exception)obj3;
				goto IL_C8;
			}
			IL_FA:
			throw ProjectData.CreateProjectError(-2146828237);
			IL_105:
			if (num4 != 0)
			{
				ProjectData.ClearProjectError();
			}
		}

		// Token: 0x060041F7 RID: 16887 RVA: 0x001E17B8 File Offset: 0x001DF9B8
		private void <<EMPTY_NAME>>(object A_0, FormClosingEventArgs A_1)
		{
			if (A_1.CloseReason == CloseReason.UserClosing)
			{
				A_1.Cancel = true;
			}
		}

		// Token: 0x060041F8 RID: 16888 RVA: 0x001E17CC File Offset: 0x001DF9CC
		private void <<EMPTY_NAME>>(object A_0, KeyEventArgs A_1)
		{
			if (A_1.Shift)
			{
				switch (A_1.KeyCode)
				{
				case System.Windows.Forms.Keys.Left:
					O_0_OoOoO.O__o0O__oO._.(base.Controls, O0__O00o0o.O_o_O_o0oO0.O_., -1, 0);
					return;
				case System.Windows.Forms.Keys.Up:
					O_0_OoOoO.O__o0O__oO._.(base.Controls, O0__O00o0o.o_o_._O., 0, -1);
					return;
				case System.Windows.Forms.Keys.Right:
					O_0_OoOoO.O__o0O__oO._.(base.Controls, O0__O00o0o.O_o_O_o0oO0.O_., 1, 0);
					return;
				case System.Windows.Forms.Keys.Down:
					O_0_OoOoO.O__o0O__oO._.(base.Controls, O0__O00o0o.o_o_._O., 0, 1);
					return;
				default:
					return;
				}
			}
			else
			{
				if (!A_1.Control)
				{
					if (A_1.KeyCode == System.Windows.Forms.Keys.Delete)
					{
						this.o_0.o_o.();
					}
					return;
				}
				switch (A_1.KeyCode)
				{
				case System.Windows.Forms.Keys.Left:
					O_0_OoOoO.O__o0O__oO._.(base.Controls, -1, 0, "");
					return;
				case System.Windows.Forms.Keys.Up:
					O_0_OoOoO.O__o0O__oO._.(base.Controls, 0, -1, "");
					return;
				case System.Windows.Forms.Keys.Right:
					O_0_OoOoO.O__o0O__oO._.(base.Controls, 1, 0, "");
					return;
				case System.Windows.Forms.Keys.Down:
					O_0_OoOoO.O__o0O__oO._.(base.Controls, 0, 1, "");
					return;
				default:
					return;
				}
			}
		}

		// Token: 0x060041F9 RID: 16889 RVA: 0x001E18C4 File Offset: 0x001DFAC4
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			int a_ = 1;
			base.MouseDown += this.o_.0__.;
			base.MouseMove += this.o_0.00000Oo_o.;
			base.MouseUp += this.O.OOO__o.;
			base.DragEnter += this.oO0O0_oo.0o.;
			base.DragDrop += this.o__o000._.;
			this.o_0.00000Oo_o.(this.O._0oO_O0__o., this);
			this.O.OOO__o.();
			if (!this.O._0oO_O0__o..IsNull(oo0_0OO00O.b("\udc9c햠첢힦첨얪", a_)))
			{
				this.O._0oO_O0__o..AutoOpen = Convert.ToBoolean(RuntimeHelpers.GetObjectValue(this.O._0oO_O0__o.[oo0_0OO00O.b("\udc9c햠첢힦첨얪", a_)]));
			}
			if (((O\u3000\u3002\u3000\u3000\u3000o\u3002\u3002\u3002)base.MdiParent).Oo_.Oo_OO_0__O.().Items.Count == 0)
			{
				this.O.OOO__o.();
			}
			((O\u3000\u3002\u3000\u3000\u3000o\u3002\u3002\u3002)base.MdiParent).Oo_.Oo_OO_0__O.().SelectedIndex = 0;
			this.O._0oO_O0__o..TablName = this.O._0oO_O0__o.[oo0_0OO00O.b("즜ﺞ쎠쾢삤", a_)].ToString();
		}

		// Token: 0x060041FA RID: 16890 RVA: 0x001E19F4 File Offset: 0x001DFBF4
		internal o\u3002\u3002\u3002\u3002\u3000\u3002(DataRow A_0)
		{
			int a_ = 0;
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
			this.OOo_0O_.oo. = oo0_0OO00O.b("꺛꺝", a_);
			this.O_00O_000Oo.O. = oo0_0OO00O.b("ꢛ", a_);
			this.O._0oO_O0__o. = new OooOOo.O0o0O00();
			this.o_0.00000Oo_o.();
			this.O._0oO_O0__o. = A_0;
			O__OO0__O.oO_OO0.OOoOO.(this.O._0oO_O0__o., this.O._0oO_O0__o., false);
		}

		// Token: 0x060041FB RID: 16891 RVA: 0x001E1B27 File Offset: 0x001DFD27
		internal int <<EMPTY_NAME>>()
		{
			return this.OOo_0O_.oo.;
		}

		// Token: 0x060041FC RID: 16892 RVA: 0x001E1B2F File Offset: 0x001DFD2F
		internal void <<EMPTY_NAME>>(int A_0)
		{
			this.OOo_0O_.oo. = A_0;
		}

		// Token: 0x060041FD RID: 16893 RVA: 0x001E1B38 File Offset: 0x001DFD38
		internal int <<EMPTY_NAME>>()
		{
			return this.Oo_O._O0.;
		}

		// Token: 0x060041FE RID: 16894 RVA: 0x001E1B40 File Offset: 0x001DFD40
		internal void <<EMPTY_NAME>>(int A_0)
		{
			this.Oo_O._O0. = A_0;
		}

		// Token: 0x060041FF RID: 16895 RVA: 0x001E1B49 File Offset: 0x001DFD49
		internal void <<EMPTY_NAME>>()
		{
			O_0_OoOoO.o00._o.(this, base.Controls);
		}

		// Token: 0x06004200 RID: 16896 RVA: 0x001E1B57 File Offset: 0x001DFD57
		internal void <<EMPTY_NAME>>()
		{
			O_0_OoOoO.O.O___ooo.(base.Controls);
		}

		// Token: 0x06004201 RID: 16897 RVA: 0x001E1B64 File Offset: 0x001DFD64
		internal void <<EMPTY_NAME>>(object A_0, DragEventArgs A_1)
		{
			int a_ = 10;
			int num;
			int num4;
			object obj;
			try
			{
				IL_09:
				ProjectData.ClearProjectError();
				num = 1;
				IL_10:
				int num2 = 2;
				Point a_2 = ((Control)A_0).PointToClient(new Point(A_1.X, A_1.Y));
				IL_2F:
				num2 = 3;
				if (!A_1.Data.GetDataPresent(typeof(TreeNode)))
				{
					goto IL_45D;
				}
				IL_4B:
				num2 = 4;
				TreeNode treeNode = (TreeNode)A_1.Data.GetData(typeof(TreeNode));
				IL_69:
				num2 = 5;
				if (Operators.CompareString(treeNode.TreeView.Name, oo0_0OO00O.b("잧쒩\ud8ab\udcad\udfaf\udeb1쒵\uddb7\udfb9", a_), true) != 0)
				{
					goto IL_14E;
				}
				IL_90:
				num2 = 6;
				string name = treeNode.Name;
				IL_9B:
				num2 = 7;
				PropertyBase propertyBase = this.o_0.00000Oo_o.((ControlTypeEnum)Conversions.ToInteger(Enum.Parse(typeof(ControlTypeEnum), name)), (Control)A_0, a_2, true, null, true);
				IL_C5:
				num2 = 8;
				if (Conversions.ToInteger(Enum.Parse(typeof(ControlTypeEnum), name)) != 44)
				{
					goto IL_45D;
				}
				IL_E4:
				num2 = 9;
				GanttView oooo._O0o. = ((GanttViewProperty)propertyBase).Oooo._O0o.;
				IL_F5:
				num2 = 10;
				((ISupportInitialize)oooo._O0o.).BeginInit();
				IL_FF:
				num2 = 11;
				oooo._O0o..BeginUpdate();
				IL_109:
				num2 = 12;
				oooo._O0o..LoadXml(OO_00oOO.FileSys.GetParentPath(Application.ExecutablePath) + oo0_0OO00O.b("瘟쾧쮩슫\udaad쒯쒱\uddb3펵쾷钹\ud8bb\udbbdꚿꏁ뇃꫅볇듋ꏍ볏", a_));
				IL_135:
				num2 = 13;
				oooo._O0o..EndUpdate();
				IL_13F:
				num2 = 14;
				((ISupportInitialize)oooo._O0o.).EndInit();
				goto IL_45D;
				IL_14E:
				num2 = 16;
				if (Operators.CompareString(treeNode.TreeView.Name, oo0_0OO00O.b("솧쾩삫쪭삱톳펵", a_), true) != 0)
				{
					goto IL_45D;
				}
				IL_176:
				num2 = 17;
				if (treeNode.Nodes.Count != 0)
				{
					goto IL_45D;
				}
				IL_18A:
				num2 = 18;
				string text = treeNode.FullPath.Replace(treeNode.TreeView.PathSeparator, oo0_0OO00O.b("袥", a_));
				IL_1B5:
				num2 = 19;
				o\u3000\u3000\u30020\u3002\u3000\u3002\u3002\u3000\u3000\u3002\u3000 o_u3000_u3000_u30020_u3002_u3000_u3002_u3002_u3000_u3000_u3002_u = new o\u3000\u3000\u30020\u3002\u3000\u3002\u3002\u3000\u3000\u3002\u3000(text, RuntimeHelpers.GetObjectValue(treeNode.Tag));
				IL_1CD:
				num2 = 20;
				PropertyBase propertyBase2 = null;
				IL_1D3:
				num2 = 21;
				if (o_u3000_u3000_u30020_u3002_u3000_u3002_u3002_u3000_u3000_u3002_u.ShowDialog() != DialogResult.OK)
				{
					goto IL_45D;
				}
				IL_1E3:
				num2 = 22;
				if (!o_u3000_u3000_u30020_u3002_u3000_u3002_u3002_u3000_u3000_u3002_u.ooO0ooo.__.().Checked)
				{
					goto IL_2DD;
				}
				IL_1F7:
				num2 = 23;
				string[] array = text.Split(new char[]
				{
					'.'
				});
				IL_20E:
				num2 = 24;
				string text2 = array[array.Length - 1];
				IL_21C:
				num2 = 25;
				if (!o_u3000_u3000_u30020_u3002_u3000_u3002_u3002_u3000_u3000_u3002_u.O__.o.().Checked)
				{
					goto IL_258;
				}
				IL_22D:
				num2 = 26;
				string caption = o_u3000_u3000_u30020_u3002_u3000_u3002_u3002_u3000_u3000_u3002_u.O_0_ooO.o0O_O_..Caption;
				IL_23E:
				num2 = 27;
				if (Operators.CompareString(caption, "", true) <= 0)
				{
					goto IL_258;
				}
				IL_251:
				num2 = 28;
				text2 = caption;
				IL_258:
				num2 = 29;
				if (!o_u3000_u3000_u30020_u3002_u3000_u3002_u3002_u3000_u3000_u3002_u.O__._.().Checked)
				{
					goto IL_283;
				}
				IL_269:
				num2 = 30;
				text2 += oo0_0OO00O.b("鲥", a_);
				IL_283:
				num2 = 31;
				PropertyBase propertyBase3 = this.o_0.00000Oo_o.(ControlTypeEnum.Label, (Control)A_0, a_2, true, null, true);
				IL_299:
				num2 = 32;
				((LabelProperty)propertyBase3).Text = text2;
				IL_2AA:
				num2 = 33;
				a_2 = new Point(a_2.X + propertyBase3.Size.Width + 5, a_2.Y - 4);
				IL_2D6:
				num2 = 34;
				propertyBase2 = propertyBase3;
				IL_2DD:
				num2 = 35;
				if (!o_u3000_u3000_u30020_u3002_u3000_u3002_u3002_u3000_u3000_u3002_u.Oo0__OO.oOO.().Checked)
				{
					goto IL_31A;
				}
				IL_2EE:
				num2 = 36;
				propertyBase3 = this.o_0.00000Oo_o.(ControlTypeEnum.TextBox, (Control)A_0, a_2, true, null, true);
				IL_304:
				num2 = 37;
				((TextBoxProperty)propertyBase3).BindingField = text;
				goto IL_441;
				IL_31A:
				num2 = 39;
				if (!o_u3000_u3000_u30020_u3002_u3000_u3002_u3002_u3000_u3000_u3002_u.ooO0ooo.__.().Checked)
				{
					goto IL_358;
				}
				IL_32B:
				num2 = 40;
				propertyBase3 = this.o_0.00000Oo_o.(ControlTypeEnum.TimeSpanBox, (Control)A_0, a_2, true, null, true);
				IL_342:
				num2 = 41;
				((TimeSpanBoxProperty)propertyBase3).BindingField = text;
				goto IL_441;
				IL_358:
				num2 = 43;
				if (!o_u3000_u3000_u30020_u3002_u3000_u3002_u3002_u3000_u3000_u3002_u.Oo.O0Oo__O_0.().Checked)
				{
					goto IL_395;
				}
				IL_369:
				num2 = 44;
				propertyBase3 = this.o_0.00000Oo_o.(ControlTypeEnum.ComboBox, (Control)A_0, a_2, true, null, true);
				IL_37F:
				num2 = 45;
				((ComboboxProperty)propertyBase3).BindingField = text;
				goto IL_441;
				IL_395:
				num2 = 47;
				if (!o_u3000_u3000_u30020_u3002_u3000_u3002_u3002_u3000_u3000_u3002_u.O0_oo_0.oO__0_.().Checked)
				{
					goto IL_3CF;
				}
				IL_3A6:
				num2 = 48;
				propertyBase3 = this.o_0.00000Oo_o.(ControlTypeEnum.DateTimePicker, (Control)A_0, a_2, true, null, true);
				IL_3BC:
				num2 = 49;
				((DateTimePickerProperty)propertyBase3).BindingField = text;
				goto IL_441;
				IL_3CF:
				num2 = 51;
				if (!o_u3000_u3000_u30020_u3002_u3000_u3002_u3002_u3000_u3000_u3002_u.o_.o__o0_o00.().Checked)
				{
					goto IL_409;
				}
				IL_3E0:
				num2 = 52;
				propertyBase3 = this.o_0.00000Oo_o.(ControlTypeEnum.NumericComboBox, (Control)A_0, a_2, true, null, true);
				IL_3F6:
				num2 = 53;
				((NumericComboBoxProperty)propertyBase3).BindingField = text;
				goto IL_441;
				IL_409:
				num2 = 55;
				if (!o_u3000_u3000_u30020_u3002_u3000_u3002_u3002_u3000_u3000_u3002_u.O0oo0O0.__.().Checked)
				{
					goto IL_441;
				}
				IL_41A:
				num2 = 56;
				propertyBase3 = this.o_0.00000Oo_o.(ControlTypeEnum.CheckBox, (Control)A_0, a_2, true, null, true);
				IL_430:
				num2 = 57;
				((CheckBoxProperty)propertyBase3).BindingField = text;
				IL_441:
				num2 = 58;
				if (propertyBase2 == null)
				{
					goto IL_45D;
				}
				IL_448:
				num2 = 59;
				((LabelProperty)propertyBase2).Holder.Selected = true;
				IL_45D:
				goto IL_59F;
				IL_462:
				int num3 = num4 + 1;
				num4 = 0;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num3);
				IL_560:
				goto IL_594;
				IL_562:
				num4 = num2;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num);
				IL_572:;
			}
			catch when (endfilter(obj is Exception & num != 0 & num4 == 0))
			{
				Exception ex = (Exception)obj2;
				goto IL_562;
			}
			IL_594:
			throw ProjectData.CreateProjectError(-2146828237);
			IL_59F:
			if (num4 != 0)
			{
				ProjectData.ClearProjectError();
			}
		}

		// Token: 0x06004202 RID: 16898 RVA: 0x001E2134 File Offset: 0x001E0334
		internal void <<EMPTY_NAME>>(object A_0, DragEventArgs A_1)
		{
			if (A_1.Data.GetDataPresent(typeof(TreeNode)))
			{
				A_1.Effect = DragDropEffects.All;
				return;
			}
			A_1.Effect = DragDropEffects.None;
		}

		// Token: 0x06004203 RID: 16899 RVA: 0x001E2160 File Offset: 0x001E0360
		private void <<EMPTY_NAME>>(DataRow A_0, Control A_1)
		{
			int a_ = 8;
			int num;
			int num4;
			object obj;
			try
			{
				IL_09:
				ProjectData.ClearProjectError();
				num = 1;
				IL_10:
				int num2 = 2;
				Control a_2 = null;
				IL_15:
				num2 = 3;
				DataRow[] childRows = A_0.GetChildRows(oo0_0OO00O.b("즥얧\udaa9쎫삭햯\udcb1삳", a_));
				IL_2D:
				num2 = 4;
				foreach (DataRow dataRow in childRows)
				{
					IL_41:
					num2 = 5;
					ControlTypeEnum controlTypeEnum = (ControlTypeEnum)Conversions.ToInteger(dataRow[oo0_0OO00O.b("\udfa5\ud8a7쾩", a_)]);
					IL_5E:
					num2 = 6;
					if (A_1 is OOo__0ooOOO)
					{
						IL_68:
						num2 = 7;
						if (Conversions.ToInteger(dataRow[oo0_0OO00O.b("장쾧쾩", a_)]) == 1)
						{
							IL_86:
							num2 = 8;
							a_2 = ((OOo__0ooOOO)A_1).O_00oOOOo.oO0.();
						}
						else
						{
							IL_9A:
							num2 = 10;
							a_2 = ((OOo__0ooOOO)A_1).O.0_O0_.();
						}
					}
					else
					{
						IL_AF:
						num2 = 12;
						if (A_1 is C1DockingTab)
						{
							IL_BA:
							num2 = 13;
							a_2 = ((C1DockingTab)A_1).TabPages[Conversions.ToInteger(dataRow[oo0_0OO00O.b("장쾧쾩", a_)])];
						}
						else
						{
							IL_EA:
							num2 = 15;
							if (A_1 is C1NavBar)
							{
								IL_F5:
								num2 = 16;
								a_2 = ((C1NavBar)A_1).Panels[Conversions.ToInteger(dataRow[oo0_0OO00O.b("장쾧쾩", a_)])];
							}
							else
							{
								IL_125:
								num2 = 18;
								if (A_1 is CustomPictureBox)
								{
									IL_130:
									num2 = 19;
									a_2 = ((CustomPictureBox)A_1).PictureBox1;
								}
								else
								{
									IL_142:
									num2 = 21;
									a_2 = A_1;
								}
							}
						}
					}
					IL_148:
					num2 = 22;
					PropertyBase propertyBase = this.o_0.00000Oo_o.(controlTypeEnum, a_2, new Point(0, 0), false, dataRow, false);
					IL_161:
					num2 = 23;
					if (propertyBase != null)
					{
						IL_16B:
						num2 = 24;
						O__OO0__O.oO_OO0.OOoOO.(propertyBase, dataRow, false);
						IL_177:
						num2 = 25;
						if (propertyBase is SplitContainerProperty)
						{
							IL_183:
							num2 = 26;
							SplitContainerProperty splitContainerProperty = (SplitContainerProperty)propertyBase;
							IL_18F:
							num2 = 27;
							if (splitContainerProperty.o._0_O0. > 0)
							{
								IL_19C:
								num2 = 28;
								((SplitContainer)splitContainerProperty.o_0o_.oOOoo0o.).SplitterDistance = splitContainerProperty.o._0_O0.;
							}
							IL_1B7:
							num2 = 29;
							if (splitContainerProperty.o._0_O0. != FixedPanel.Panel1)
							{
								IL_1C4:
								num2 = 30;
								((SplitContainer)splitContainerProperty.o_0o_.oOOoo0o.).FixedPanel = splitContainerProperty.o._0_O0.;
							}
							IL_1DF:
							splitContainerProperty = null;
						}
						IL_1E2:
						num2 = 32;
						if (controlTypeEnum == ControlTypeEnum.GroupBox || controlTypeEnum == ControlTypeEnum.Panel || controlTypeEnum == ControlTypeEnum.TabControl || controlTypeEnum == ControlTypeEnum.SplitContainer || controlTypeEnum == ControlTypeEnum.NavBar || controlTypeEnum == ControlTypeEnum.PictureBox || controlTypeEnum == ControlTypeEnum.Gauges || controlTypeEnum == ControlTypeEnum.Map)
						{
							IL_215:
							num2 = 33;
							this.o_0.00000Oo_o.(dataRow, propertyBase.Holder.ChildControl);
						}
					}
					IL_22B:
					num2 = 34;
				}
				IL_23F:
				num2 = 35;
				if (o\u3002\u3002\u3002\u3002\u3000\u3002.O_00O_000Oo.O.)
				{
					goto IL_294;
				}
				IL_249:
				num2 = 36;
				if (o00O_O.O_o_O0000.O0_o.() < 0.95)
				{
					goto IL_294;
				}
				IL_25C:
				num2 = 37;
				o\u3002\u3002\u3002\u3002\u3000\u3002.O_00O_000Oo.O. = true;
				IL_265:
				num2 = 38;
				Thread thread = new Thread(new ThreadStart(O00O0_oo_.O__o00o0.Ooo..O0.ooO_00oo0oo.));
				IL_27F:
				num2 = 39;
				thread.IsBackground = true;
				IL_28A:
				num2 = 40;
				thread.Start();
				IL_294:
				goto IL_38A;
				IL_299:
				int num3 = num4 + 1;
				num4 = 0;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num3);
				IL_34B:
				goto IL_37F;
				IL_34D:
				num4 = num2;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num);
				IL_35D:;
			}
			catch when (endfilter(obj is Exception & num != 0 & num4 == 0))
			{
				Exception ex = (Exception)obj2;
				goto IL_34D;
			}
			IL_37F:
			throw ProjectData.CreateProjectError(-2146828237);
			IL_38A:
			if (num4 != 0)
			{
				ProjectData.ClearProjectError();
			}
		}

		// Token: 0x06004204 RID: 16900 RVA: 0x001E251C File Offset: 0x001E071C
		internal PropertyBase <<EMPTY_NAME>>(ControlTypeEnum A_0, Control A_1, Point A_2, bool A_3 = true, DataRow A_4 = null, bool A_5 = true)
		{
			int a_ = 11;
			ControlHolder controlHolder = new ControlHolder();
			DataTable dataTable = O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.oO_o_0oo_.O.()];
			O_0_OoOoO.O__.0o_0.(base.Controls);
			if (A_4 == null)
			{
				A_4 = dataTable.NewRow();
				controlHolder.Key = ShareLibriay.GetRandString(8);
				A_4[oo0_0OO00O.b("첨튪", a_)] = controlHolder.Key;
				A_4[oo0_0OO00O.b("킨\udbaa좬", a_)] = A_0;
				dataTable.Rows.Add(A_4);
				this.oooOOO.o..Add(new O_OO00(controlHolder));
			}
			else
			{
				controlHolder.Key = Conversions.ToString(A_4[oo0_0OO00O.b("첨튪", a_)]);
			}
			controlHolder.DataRow = A_4;
			controlHolder.Location = A_2;
			controlHolder.ControlType = A_0;
			PropertyBase propertyBase;
			switch (A_0)
			{
			case ControlTypeEnum.Label:
			{
				C1Label c1Label = new C1Label();
				c1Label.AutoSize = true;
				if (A_4[oo0_0OO00O.b("좨욪좬", a_)] == DBNull.Value)
				{
					controlHolder.Name = this.o_.0_oo_.(oo0_0OO00O.b("좨즪좬쎮", a_));
				}
				else
				{
					controlHolder.Name = A_4[oo0_0OO00O.b("좨욪좬", a_)].ToString();
				}
				c1Label.AutoSize = true;
				if (A_4.RowState == DataRowState.Added)
				{
					c1Label.Value = controlHolder.Name;
				}
				controlHolder.ChildControl = c1Label;
				c1Label.VisualStyle = C1.Win.C1Input.VisualStyle.Custom;
				Main.O0.oOO00..O_00_ooO_o_.O.(oo0_0OO00O.b("辦잨쒪쎬쪮颰", a_), new object[]
				{
					c1Label
				});
				propertyBase = new LabelProperty(controlHolder);
				goto IL_1EFE;
			}
			case ControlTypeEnum.TextBox:
			{
				C1TextBox c1TextBox = new C1TextBox();
				c1TextBox.AutoSize = false;
				c1TextBox.TextDetached = true;
				c1TextBox.ShortcutsEnabled = false;
				c1TextBox.VerticalAlign = VerticalAlignEnum.Top;
				c1TextBox.Padding = new Padding(0, 2, 0, 0);
				c1TextBox.Height = c1TextBox.PreferredHeight;
				if (A_4[oo0_0OO00O.b("좨욪좬", a_)] == DBNull.Value)
				{
					controlHolder.Name = this.o_.0_oo_.(oo0_0OO00O.b("첨펪\ud9ac\udeb0쮲", a_));
				}
				else
				{
					controlHolder.Name = A_4[oo0_0OO00O.b("좨욪좬", a_)].ToString();
				}
				c1TextBox.Text = controlHolder.Name;
				controlHolder.ChildControl = c1TextBox;
				c1TextBox.VisualStyle = C1.Win.C1Input.VisualStyle.Custom;
				Main.O0.oOO00..o_._OO.(new object[]
				{
					c1TextBox
				});
				propertyBase = new TextBoxProperty(controlHolder);
				goto IL_1EFE;
			}
			case ControlTypeEnum.Button:
			{
				C1Button c1Button = new C1Button();
				c1Button.ImageAlign = ContentAlignment.MiddleLeft;
				if (A_4[oo0_0OO00O.b("좨욪좬", a_)] == DBNull.Value)
				{
					controlHolder.Name = this.o_.0_oo_.(oo0_0OO00O.b("\udca8\udfaa\ud9ac삮\udfb0", a_));
				}
				else
				{
					controlHolder.Name = A_4[oo0_0OO00O.b("좨욪좬", a_)].ToString();
				}
				if (A_4.RowState == DataRowState.Added)
				{
					c1Button.Text = controlHolder.Name;
				}
				controlHolder.Size = new Size(75, 23);
				controlHolder.ChildControl = c1Button;
				c1Button.VisualStyle = C1.Win.C1Input.VisualStyle.Custom;
				Main.O0.oOO00..o_._OO.(new object[]
				{
					c1Button
				});
				propertyBase = new ButtonProperty(controlHolder);
				goto IL_1EFE;
			}
			case ControlTypeEnum.CheckBox:
			{
				C1CheckBox c1CheckBox = new C1CheckBox();
				if (A_4[oo0_0OO00O.b("좨욪좬", a_)] == DBNull.Value)
				{
					controlHolder.Name = this.o_.0_oo_.(oo0_0OO00O.b("솨캪캬쒮\udcb2춴", a_));
				}
				else
				{
					controlHolder.Name = A_4[oo0_0OO00O.b("좨욪좬", a_)].ToString();
				}
				if (A_4.RowState == DataRowState.Added)
				{
					c1CheckBox.Text = controlHolder.Name;
				}
				c1CheckBox.AutoCheck = false;
				controlHolder.Size = new Size(90, 21);
				controlHolder.ChildControl = c1CheckBox;
				Main.O0.oOO00..o_._OO.(new object[]
				{
					c1CheckBox
				});
				propertyBase = new CheckBoxProperty(controlHolder);
				goto IL_1EFE;
			}
			case ControlTypeEnum.RadioButton:
			{
				RadioButton radioButton = new RadioButton();
				if (A_4[oo0_0OO00O.b("좨욪좬", a_)] == DBNull.Value)
				{
					controlHolder.Name = this.o_.0_oo_.(oo0_0OO00O.b("좨쾪쒬삮욲솴쎶횸햺", a_));
				}
				else
				{
					controlHolder.Name = A_4[oo0_0OO00O.b("좨욪좬", a_)].ToString();
				}
				if (A_4.RowState == DataRowState.Added)
				{
					radioButton.Text = controlHolder.Name;
				}
				radioButton.AutoCheck = false;
				controlHolder.Size = new Size(105, 21);
				controlHolder.ChildControl = radioButton;
				propertyBase = new RadioButtonProperty(controlHolder);
				goto IL_1EFE;
			}
			case ControlTypeEnum.ComboBox:
			{
				C1DropDownControl c1DropDownControl = new C1DropDownControl();
				c1DropDownControl.AutoSize = false;
				c1DropDownControl.ShowUpDownButtons = false;
				c1DropDownControl.ShortcutsEnabled = false;
				c1DropDownControl.TextDetached = true;
				c1DropDownControl.VerticalAlign = VerticalAlignEnum.Middle;
				c1DropDownControl.Padding = new Padding(0, 2, 0, 0);
				c1DropDownControl.Height = c1DropDownControl.PreferredHeight;
				if (A_4[oo0_0OO00O.b("좨욪좬", a_)] == DBNull.Value)
				{
					controlHolder.Name = this.o_.0_oo_.(oo0_0OO00O.b("욨욪쾬삮\udcb2춴", a_));
				}
				else
				{
					controlHolder.Name = A_4[oo0_0OO00O.b("좨욪좬", a_)].ToString();
				}
				controlHolder.ChildControl = c1DropDownControl;
				controlHolder.ChildControl.Text = controlHolder.Name;
				c1DropDownControl.VisualStyle = C1.Win.C1Input.VisualStyle.Custom;
				Main.O0.oOO00..o_._OO.(new object[]
				{
					c1DropDownControl
				});
				propertyBase = new ComboboxProperty(controlHolder);
				goto IL_1EFE;
			}
			case ControlTypeEnum.NumericComboBox:
			{
				C1DropDownControl c1DropDownControl2 = new C1DropDownControl();
				c1DropDownControl2.AutoSize = false;
				c1DropDownControl2.TextDetached = true;
				c1DropDownControl2.ShortcutsEnabled = false;
				c1DropDownControl2.VerticalAlign = VerticalAlignEnum.Middle;
				c1DropDownControl2.Padding = new Padding(0, 2, 0, 0);
				c1DropDownControl2.Height = c1DropDownControl2.PreferredHeight;
				if (A_4[oo0_0OO00O.b("좨욪좬", a_)] == DBNull.Value)
				{
					controlHolder.Name = this.o_.0_oo_.(oo0_0OO00O.b("\udca8욪좬\uddae\ud8b0킲\ud8b6풸\ud9ba튼ﶾ껀믂", a_));
				}
				else
				{
					controlHolder.Name = A_4[oo0_0OO00O.b("좨욪좬", a_)].ToString();
				}
				controlHolder.ChildControl = c1DropDownControl2;
				controlHolder.ChildControl.Text = controlHolder.Name;
				c1DropDownControl2.VisualStyle = C1.Win.C1Input.VisualStyle.Custom;
				Main.O0.oOO00..o_._OO.(new object[]
				{
					c1DropDownControl2
				});
				propertyBase = new NumericComboBoxProperty(controlHolder);
				((NumericComboBoxProperty)propertyBase).Increment = 1;
				goto IL_1EFE;
			}
			case ControlTypeEnum.TopicBar:
			{
				Oooo0o___ oooo0o___ = new Oooo0o___();
				if (A_4[oo0_0OO00O.b("좨욪좬", a_)] == DBNull.Value)
				{
					controlHolder.Name = this.o_.0_oo_.(oo0_0OO00O.b("욨\udbaa쒬첮튲잴", a_));
				}
				else
				{
					controlHolder.Name = A_4[oo0_0OO00O.b("좨욪좬", a_)].ToString();
				}
				oooo0o___.Padding = new Padding(10);
				controlHolder.Height = 250;
				controlHolder.Width = 190;
				controlHolder.ChildControl = oooo0o___;
				oooo0o___.VisualStyle = C1.Win.C1Command.VisualStyle.Custom;
				Main.O0.oOO00..o_._OO.(new object[]
				{
					oooo0o___
				});
				propertyBase = new TopicBarProperty(controlHolder);
				goto IL_1EFE;
			}
			case ControlTypeEnum.DateTimePicker:
			{
				C1DropDownControl c1DropDownControl3 = new C1DropDownControl();
				c1DropDownControl3.AutoSize = false;
				c1DropDownControl3.TextDetached = true;
				c1DropDownControl3.ShortcutsEnabled = false;
				c1DropDownControl3.VerticalAlign = VerticalAlignEnum.Middle;
				c1DropDownControl3.Padding = new Padding(0, 2, 0, 0);
				c1DropDownControl3.Height = c1DropDownControl3.PreferredHeight;
				if (A_4[oo0_0OO00O.b("좨욪좬", a_)] == DBNull.Value)
				{
					controlHolder.Name = this.o_.0_oo_.(oo0_0OO00O.b("좨\udfaa좬ﮮ\ud8b0\udeb2킴킸\ud8ba횼\udabe돀", a_));
				}
				else
				{
					controlHolder.Name = A_4[oo0_0OO00O.b("좨욪좬", a_)].ToString();
				}
				controlHolder.ChildControl = c1DropDownControl3;
				controlHolder.ChildControl.Text = controlHolder.Name;
				c1DropDownControl3.VisualStyle = C1.Win.C1Input.VisualStyle.Custom;
				Main.O0.oOO00..o_._OO.(new object[]
				{
					c1DropDownControl3
				});
				propertyBase = new DateTimePickerProperty(controlHolder);
				goto IL_1EFE;
			}
			case ControlTypeEnum.ListBox:
			{
				CustomListBox customListBox = new CustomListBox();
				if (A_4[oo0_0OO00O.b("좨욪좬", a_)] == DBNull.Value)
				{
					controlHolder.Name = this.o_.0_oo_.(oo0_0OO00O.b("삨\ud8aa\ud9ac\udeb0쮲", a_));
				}
				else
				{
					controlHolder.Name = A_4[oo0_0OO00O.b("좨욪좬", a_)].ToString();
				}
				controlHolder.Height = 200;
				customListBox.IntegralHeight = false;
				controlHolder.ChildControl = customListBox;
				propertyBase = new ListBoxProperty(controlHolder);
				goto IL_1EFE;
			}
			case ControlTypeEnum.CheckedListBox:
			{
				CheckedListBox checkedListBox = new CheckedListBox();
				if (A_4[oo0_0OO00O.b("좨욪좬", a_)] == DBNull.Value)
				{
					controlHolder.Name = this.o_.0_oo_.(oo0_0OO00O.b("솨캪캬쒮풰ힲ領\udeb6쪸쾺ﾼ킾맀", a_));
				}
				else
				{
					controlHolder.Name = A_4[oo0_0OO00O.b("좨욪좬", a_)].ToString();
				}
				controlHolder.Height = 200;
				checkedListBox.CheckOnClick = true;
				checkedListBox.IntegralHeight = false;
				controlHolder.ChildControl = checkedListBox;
				propertyBase = new CheckedListBoxProperty(controlHolder);
				goto IL_1EFE;
			}
			case ControlTypeEnum.GroupBox:
			{
				o0oo0OoO_o o0oo0OoO_o = new o0oo0OoO_o();
				if (A_4[oo0_0OO00O.b("좨욪좬", a_)] == DBNull.Value)
				{
					controlHolder.Name = this.o_.0_oo_.(oo0_0OO00O.b("\udba8쒪\ud8ac\udfae\udcb2춴", a_));
				}
				else
				{
					controlHolder.Name = A_4[oo0_0OO00O.b("좨욪좬", a_)].ToString();
				}
				controlHolder.Height = 150;
				if (A_4.RowState == DataRowState.Added)
				{
					o0oo0OoO_o.Text = controlHolder.Name;
				}
				controlHolder.ChildControl = o0oo0OoO_o;
				propertyBase = new GroupBoxProperty(controlHolder);
				goto IL_1EFE;
			}
			case ControlTypeEnum.Panel:
			{
				o0O0o0O_o_O a_2 = new o0O0o0O_o_O();
				if (A_4[oo0_0OO00O.b("좨욪좬", a_)] == DBNull.Value)
				{
					controlHolder.Name = this.o_.0_oo_.(oo0_0OO00O.b("좨얪좬쎮", a_));
				}
				else
				{
					controlHolder.Name = A_4[oo0_0OO00O.b("좨욪좬", a_)].ToString();
				}
				controlHolder.ChildControl = a_2;
				controlHolder.Height = 150;
				propertyBase = new PanelProperty(controlHolder);
				goto IL_1EFE;
			}
			case ControlTypeEnum.SplitContainer:
			{
				OOo__0ooOOO ooo__0ooOOO = new OOo__0ooOOO();
				if (A_4[oo0_0OO00O.b("좨욪좬", a_)] == DBNull.Value)
				{
					controlHolder.Name = this.o_.0_oo_.(oo0_0OO00O.b("\ud9a8잪쒬\udbae\udcb2\udbb4쎶\ud8b8튺펼\udabe돀", a_));
				}
				else
				{
					controlHolder.Name = A_4[oo0_0OO00O.b("좨욪좬", a_)].ToString();
				}
				controlHolder.Size = new Size(300, 200);
				controlHolder.ChildControl = ooo__0ooOOO;
				ooo__0ooOOO.Panel1MinSize = 0;
				ooo__0ooOOO.Panel2MinSize = 0;
				propertyBase = new SplitContainerProperty(controlHolder);
				goto IL_1EFE;
			}
			case ControlTypeEnum.PictureBox:
			{
				CustomPictureBox customPictureBox = new CustomPictureBox(null);
				customPictureBox.AutoScroll = true;
				if (A_4[oo0_0OO00O.b("좨욪좬", a_)] == DBNull.Value)
				{
					controlHolder.Name = this.o_.0_oo_.(oo0_0OO00O.b("삨좪\ud9ac\udaae쎰횲\ud8b6솸", a_));
				}
				else
				{
					controlHolder.Name = A_4[oo0_0OO00O.b("좨욪좬", a_)].ToString();
				}
				controlHolder.ChildControl = customPictureBox;
				controlHolder.Height = 150;
				propertyBase = new PictureBoxProperty(controlHolder);
				goto IL_1EFE;
			}
			case ControlTypeEnum.TabControl:
			{
				C1DockingTab c1DockingTab = new C1DockingTab();
				if (A_4[oo0_0OO00O.b("좨욪좬", a_)] == DBNull.Value)
				{
					controlHolder.Name = this.o_.0_oo_.(oo0_0OO00O.b("좨즪삮\udfb0잲잴\ud8b6햸", a_));
				}
				else
				{
					controlHolder.Name = A_4[oo0_0OO00O.b("좨욪좬", a_)].ToString();
				}
				controlHolder.ChildControl = c1DockingTab;
				controlHolder.Size = new Size(300, 200);
				c1DockingTab.VisualStyle = C1.Win.C1Command.VisualStyle.Custom;
				Main.O0.oOO00..o_._OO.(new object[]
				{
					c1DockingTab
				});
				propertyBase = new TabControlProperty(controlHolder);
				goto IL_1EFE;
			}
			case ControlTypeEnum.TreeView:
			{
				TreeView treeView = new TreeView();
				treeView.HideSelection = false;
				treeView.LabelEdit = true;
				if (A_4[oo0_0OO00O.b("좨욪좬", a_)] == DBNull.Value)
				{
					controlHolder.Name = this.o_.0_oo_.(oo0_0OO00O.b("\udba8캪좬瑩\ud8b0횲슴", a_));
				}
				else
				{
					controlHolder.Name = A_4[oo0_0OO00O.b("좨욪좬", a_)].ToString();
				}
				controlHolder.Size = new Size(200, 250);
				controlHolder.ChildControl = treeView;
				propertyBase = new TreeViewProperty(controlHolder);
				treeView.AfterSelect += this.oO0O0_oo.0o.;
				goto IL_1EFE;
			}
			case ControlTypeEnum.ProgressBar:
			{
				ProgressBar progressBar = new ProgressBar();
				if (A_4[oo0_0OO00O.b("좨욪좬", a_)] == DBNull.Value)
				{
					controlHolder.Name = this.o_.0_oo_.(oo0_0OO00O.b("\udba8쒪쪬\uddae풰삲운\ud8b8즺", a_));
				}
				else
				{
					controlHolder.Name = A_4[oo0_0OO00O.b("좨욪좬", a_)].ToString();
				}
				controlHolder.Size = new Size(130, 20);
				controlHolder.ChildControl = progressBar;
				progressBar.Value = 50;
				propertyBase = new ProgressBarProperty(controlHolder);
				goto IL_1EFE;
			}
			case ControlTypeEnum.Chart:
			{
				O0oo_0Oo_o0 a_3 = new O0oo_0Oo_o0();
				if (A_4[oo0_0OO00O.b("좨욪좬", a_)] == DBNull.Value)
				{
					controlHolder.Name = this.o_.0_oo_.(oo0_0OO00O.b("솨쪪\udfac\udbae", a_));
				}
				else
				{
					controlHolder.Name = A_4[oo0_0OO00O.b("좨욪좬", a_)].ToString();
				}
				controlHolder.Size = new Size(300, 250);
				controlHolder.ChildControl = a_3;
				propertyBase = new ChartProperty(controlHolder);
				goto IL_1EFE;
			}
			case ControlTypeEnum.PictureViewer:
			{
				PictureViewer a_4 = new PictureViewer();
				if (A_4[oo0_0OO00O.b("좨욪좬", a_)] == DBNull.Value)
				{
					controlHolder.Name = this.o_.0_oo_.(oo0_0OO00O.b("삨좪\ud9ac\udaae쎰횲\udeb6\udcb8첺\ud8bc춾", a_));
				}
				else
				{
					controlHolder.Name = A_4[oo0_0OO00O.b("좨욪좬", a_)].ToString();
				}
				controlHolder.Size = new Size(300, 250);
				controlHolder.ChildControl = a_4;
				propertyBase = new PictureViewerProperty(controlHolder);
				goto IL_1EFE;
			}
			case ControlTypeEnum.FileManager:
			{
				FileManager a_5 = new FileManager();
				if (A_4[oo0_0OO00O.b("좨욪좬", a_)] == DBNull.Value)
				{
					controlHolder.Name = this.o_.0_oo_.(oo0_0OO00O.b("삨잪좬킰\uddb2풴킶\udcb8즺", a_));
				}
				else
				{
					controlHolder.Name = A_4[oo0_0OO00O.b("좨욪좬", a_)].ToString();
				}
				controlHolder.Size = new Size(300, 250);
				controlHolder.ChildControl = a_5;
				propertyBase = new FileManagerProperty(controlHolder);
				goto IL_1EFE;
			}
			case ControlTypeEnum.ColorLabel:
			{
				Label label = new Label();
				label.AutoSize = false;
				label.Text = "";
				label.BackColor = Color.Red;
				label.BorderStyle = BorderStyle.Fixed3D;
				if (A_4[oo0_0OO00O.b("좨욪좬", a_)] == DBNull.Value)
				{
					controlHolder.Name = this.o_.0_oo_.(oo0_0OO00O.b("욨잪슬\uddaeﶰ튲ힴ튶햸", a_));
				}
				else
				{
					controlHolder.Name = A_4[oo0_0OO00O.b("좨욪좬", a_)].ToString();
				}
				controlHolder.ChildControl = label;
				controlHolder.Size = new Size(50, 22);
				propertyBase = new ColorLabelProperty(controlHolder);
				goto IL_1EFE;
			}
			case ControlTypeEnum.CheckedComboBox:
			{
				C1DropDownControl c1DropDownControl4 = new C1DropDownControl();
				c1DropDownControl4.AutoSize = false;
				c1DropDownControl4.TextDetached = true;
				c1DropDownControl4.ShowUpDownButtons = false;
				c1DropDownControl4.ShortcutsEnabled = false;
				c1DropDownControl4.VerticalAlign = VerticalAlignEnum.Middle;
				c1DropDownControl4.Padding = new Padding(0, 2, 0, 0);
				c1DropDownControl4.Height = c1DropDownControl4.PreferredHeight;
				if (A_4[oo0_0OO00O.b("좨욪좬", a_)] == DBNull.Value)
				{
					controlHolder.Name = this.o_.0_oo_.(oo0_0OO00O.b("솨캪캬쒮풰ힲ\ud8b6풸\ud9ba튼ﶾ껀믂", a_));
				}
				else
				{
					controlHolder.Name = A_4[oo0_0OO00O.b("좨욪좬", a_)].ToString();
				}
				controlHolder.ChildControl = c1DropDownControl4;
				controlHolder.ChildControl.Text = controlHolder.Name;
				c1DropDownControl4.VisualStyle = C1.Win.C1Input.VisualStyle.Custom;
				Main.O0.oOO00..o_._OO.(new object[]
				{
					c1DropDownControl4
				});
				propertyBase = new CheckedComboBoxProperty(controlHolder);
				goto IL_1EFE;
			}
			case ControlTypeEnum.NavBar:
			{
				oo_0oo00_ oo_0oo00_ = new oo_0oo00_();
				oo_0oo00_.ShowOptionsMenu = false;
				if (A_4[oo0_0OO00O.b("좨욪좬", a_)] == DBNull.Value)
				{
					controlHolder.Name = this.o_.0_oo_.(oo0_0OO00O.b("좨\uddaa캮쎰", a_));
				}
				else
				{
					controlHolder.Name = A_4[oo0_0OO00O.b("좨욪좬", a_)].ToString();
				}
				controlHolder.Height = 250;
				controlHolder.Width = 190;
				controlHolder.ChildControl = oo_0oo00_;
				oo_0oo00_.VisualStyle = C1.Win.C1Command.VisualStyle.Custom;
				Main.O0.oOO00..o_._OO.(new object[]
				{
					oo_0oo00_
				});
				propertyBase = new NavBarProperty(controlHolder);
				goto IL_1EFE;
			}
			case ControlTypeEnum.DataList:
			case ControlTypeEnum.QRCode1:
			case ControlTypeEnum.FullPath:
				break;
			case ControlTypeEnum.WebBrowser:
			{
				o___o0_O a_6 = new o___o0_O();
				if (A_4[oo0_0OO00O.b("좨욪좬", a_)] == DBNull.Value)
				{
					controlHolder.Name = this.o_.0_oo_.(oo0_0OO00O.b("첨즪\uddae\udeb0쒲운튶쮸", a_));
				}
				else
				{
					controlHolder.Name = A_4[oo0_0OO00O.b("좨욪좬", a_)].ToString();
				}
				controlHolder.Size = new Size(300, 250);
				controlHolder.ChildControl = a_6;
				propertyBase = new WebBrowserProperty(controlHolder);
				goto IL_1EFE;
			}
			case ControlTypeEnum.Painter:
			{
				OOoOO_0000o a_7 = new OOoOO_0000o();
				if (A_4[oo0_0OO00O.b("좨욪좬", a_)] == DBNull.Value)
				{
					controlHolder.Name = this.o_.0_oo_.(oo0_0OO00O.b("좨슪쎬\udbae풰솲", a_));
				}
				else
				{
					controlHolder.Name = A_4[oo0_0OO00O.b("좨욪좬", a_)].ToString();
				}
				controlHolder.Size = new Size(300, 250);
				controlHolder.ChildControl = a_7;
				propertyBase = new PainterProperty(controlHolder);
				goto IL_1EFE;
			}
			case ControlTypeEnum.Line:
			{
				LineControl a_8 = new LineControl();
				if (A_4[oo0_0OO00O.b("좨욪좬", a_)] == DBNull.Value)
				{
					controlHolder.Name = this.o_.0_oo_.(oo0_0OO00O.b("삨얪좬", a_));
				}
				else
				{
					controlHolder.Name = A_4[oo0_0OO00O.b("좨욪좬", a_)].ToString();
				}
				controlHolder.ChildControl = a_8;
				controlHolder.Size = new Size(100, 50);
				propertyBase = new LineProperty(controlHolder);
				goto IL_1EFE;
			}
			case ControlTypeEnum.BarCode:
			{
				O_00_0 a_9 = new O_00_0();
				if (A_4[oo0_0OO00O.b("좨욪좬", a_)] == DBNull.Value)
				{
					controlHolder.Name = this.o_.0_oo_.(oo0_0OO00O.b("좨\ud9aa삮햰횲", a_));
				}
				else
				{
					controlHolder.Name = A_4[oo0_0OO00O.b("좨욪좬", a_)].ToString();
				}
				controlHolder.Size = new Size(143, 40);
				controlHolder.ChildControl = a_9;
				propertyBase = new BarCodeProperty(controlHolder);
				goto IL_1EFE;
			}
			case ControlTypeEnum.DropDownBox:
			{
				C1DropDownControl c1DropDownControl5 = new C1DropDownControl();
				c1DropDownControl5.AutoSize = false;
				c1DropDownControl5.TextDetached = true;
				c1DropDownControl5.ShowUpDownButtons = false;
				c1DropDownControl5.ShortcutsEnabled = false;
				c1DropDownControl5.VerticalAlign = VerticalAlignEnum.Middle;
				c1DropDownControl5.Padding = new Padding(0, 2, 0, 0);
				c1DropDownControl5.Height = c1DropDownControl5.PreferredHeight;
				if (A_4[oo0_0OO00O.b("좨욪좬", a_)] == DBNull.Value)
				{
					controlHolder.Name = this.o_.0_oo_.(oo0_0OO00O.b("\udba8쒪\uddac\udeb0쮲", a_));
				}
				else
				{
					controlHolder.Name = A_4[oo0_0OO00O.b("좨욪좬", a_)].ToString();
				}
				controlHolder.ChildControl = c1DropDownControl5;
				controlHolder.ChildControl.Text = controlHolder.Name;
				c1DropDownControl5.VisualStyle = C1.Win.C1Input.VisualStyle.Custom;
				Main.O0.oOO00..o_._OO.(new object[]
				{
					c1DropDownControl5
				});
				propertyBase = new DropDownBoxProperty(controlHolder);
				goto IL_1EFE;
			}
			case ControlTypeEnum.Calendar:
			{
				MonthCalendar monthCalendar = new MonthCalendar();
				monthCalendar.FirstDayOfWeek = Day.Monday;
				monthCalendar.MaxSelectionCount = 1;
				if (A_4[oo0_0OO00O.b("좨욪좬", a_)] == DBNull.Value)
				{
					controlHolder.Name = this.o_.0_oo_.(oo0_0OO00O.b("좨잪좬솮햰튲잴", a_));
				}
				else
				{
					controlHolder.Name = A_4[oo0_0OO00O.b("좨욪좬", a_)].ToString();
				}
				controlHolder.ChildControl = monthCalendar;
				propertyBase = new CalendarProperty(controlHolder);
				goto IL_1EFE;
			}
			case ControlTypeEnum.TrackBar:
			{
				TrackBar a_10 = new TrackBar();
				if (A_4[oo0_0OO00O.b("좨욪좬", a_)] == DBNull.Value)
				{
					controlHolder.Name = this.o_.0_oo_.(oo0_0OO00O.b("\udba8쪪캬쒮튲잴", a_));
				}
				else
				{
					controlHolder.Name = A_4[oo0_0OO00O.b("좨욪좬", a_)].ToString();
				}
				controlHolder.ChildControl = a_10;
				propertyBase = new TrackBarProperty(controlHolder);
				goto IL_1EFE;
			}
			case ControlTypeEnum.RecordGrid:
			{
				O_O_o a_11 = new O_O_o();
				if (A_4[oo0_0OO00O.b("좨욪좬", a_)] == DBNull.Value)
				{
					controlHolder.Name = this.o_.0_oo_.(oo0_0OO00O.b("첨좪슬\uddae햰잴\udeb6\uddb8", a_));
				}
				else
				{
					controlHolder.Name = A_4[oo0_0OO00O.b("좨욪좬", a_)].ToString();
				}
				controlHolder.Size = new Size(200, 250);
				controlHolder.ChildControl = a_11;
				propertyBase = new RecordGridProperty(controlHolder);
				goto IL_1EFE;
			}
			case ControlTypeEnum.TimeSpanBox:
			{
				C1TextBox c1TextBox2 = new C1TextBox();
				c1TextBox2.AutoSize = false;
				c1TextBox2.TextDetached = true;
				c1TextBox2.ShortcutsEnabled = false;
				c1TextBox2.VerticalAlign = VerticalAlignEnum.Middle;
				c1TextBox2.Padding = new Padding(0, 2, 0, 0);
				c1TextBox2.Height = c1TextBox2.PreferredHeight;
				if (A_4[oo0_0OO00O.b("좨욪좬", a_)] == DBNull.Value)
				{
					controlHolder.Name = this.o_.0_oo_.(oo0_0OO00O.b("삨욪좬ﲮ솰튲\udbb4횸쎺", a_));
				}
				else
				{
					controlHolder.Name = A_4[oo0_0OO00O.b("좨욪좬", a_)].ToString();
				}
				c1TextBox2.Text = controlHolder.Name;
				controlHolder.ChildControl = c1TextBox2;
				c1TextBox2.VisualStyle = C1.Win.C1Input.VisualStyle.Custom;
				Main.O0.oOO00..o_._OO.(new object[]
				{
					c1TextBox2
				});
				propertyBase = new TimeSpanBoxProperty(controlHolder);
				goto IL_1EFE;
			}
			case ControlTypeEnum.ListView:
			{
				Oo__o a_12 = new Oo__o();
				if (A_4[oo0_0OO00O.b("좨욪좬", a_)] == DBNull.Value)
				{
					controlHolder.Name = this.o_.0_oo_.(oo0_0OO00O.b("삨\ud8aa\ud9ac瑩\ud8b0횲슴", a_));
				}
				else
				{
					controlHolder.Name = A_4[oo0_0OO00O.b("좨욪좬", a_)].ToString();
				}
				controlHolder.Size = new Size(300, 250);
				controlHolder.ChildControl = a_12;
				propertyBase = new ListViewProperty(controlHolder);
				goto IL_1EFE;
			}
			case ControlTypeEnum.FilterTree:
			{
				TreeView treeView2 = new TreeView();
				treeView2.HideSelection = false;
				treeView2.LabelEdit = true;
				if (A_4[oo0_0OO00O.b("좨욪좬", a_)] == DBNull.Value)
				{
					controlHolder.Name = this.o_.0_oo_.(oo0_0OO00O.b("삨잪\ud9ac쪮쎰잴튶\udcb8", a_));
				}
				else
				{
					controlHolder.Name = A_4[oo0_0OO00O.b("좨욪좬", a_)].ToString();
				}
				controlHolder.Size = new Size(200, 250);
				controlHolder.ChildControl = treeView2;
				propertyBase = new O00o(controlHolder);
				goto IL_1EFE;
			}
			case ControlTypeEnum.LoadTree:
			{
				TreeView treeView3 = new TreeView();
				treeView3.HideSelection = false;
				treeView3.LabelEdit = true;
				if (A_4[oo0_0OO00O.b("좨욪좬", a_)] == DBNull.Value)
				{
					controlHolder.Name = this.o_.0_oo_.(oo0_0OO00O.b("욨쪪즬ﮮ쎰횲킴", a_));
				}
				else
				{
					controlHolder.Name = A_4[oo0_0OO00O.b("좨욪좬", a_)].ToString();
				}
				controlHolder.Size = new Size(200, 250);
				controlHolder.ChildControl = treeView3;
				propertyBase = new oOO00_(controlHolder);
				goto IL_1EFE;
			}
			case ControlTypeEnum.InlineTree:
			{
				TreeView treeView4 = new TreeView();
				treeView4.HideSelection = false;
				treeView4.LabelEdit = true;
				if (A_4[oo0_0OO00O.b("좨욪좬", a_)] == DBNull.Value)
				{
					controlHolder.Name = this.o_.0_oo_.(oo0_0OO00O.b("잨잪쒬솮풰잴튶\udcb8", a_));
				}
				else
				{
					controlHolder.Name = A_4[oo0_0OO00O.b("좨욪좬", a_)].ToString();
				}
				controlHolder.Size = new Size(200, 250);
				controlHolder.ChildControl = treeView4;
				propertyBase = new O00_(controlHolder);
				goto IL_1EFE;
			}
			case ControlTypeEnum.LayersTree:
			{
				TreeView treeView5 = new TreeView();
				treeView5.HideSelection = false;
				treeView5.LabelEdit = true;
				if (A_4[oo0_0OO00O.b("좨욪좬", a_)] == DBNull.Value)
				{
					controlHolder.Name = this.o_.0_oo_.(oo0_0OO00O.b("좨튪좬\uddae슰잴튶\udcb8", a_));
				}
				else
				{
					controlHolder.Name = A_4[oo0_0OO00O.b("좨욪좬", a_)].ToString();
				}
				controlHolder.Size = new Size(200, 250);
				controlHolder.ChildControl = treeView5;
				propertyBase = new oooO_OO_Oo(controlHolder);
				goto IL_1EFE;
			}
			case ControlTypeEnum.FontPicker:
			{
				C1FontPicker c1FontPicker = new C1FontPicker();
				c1FontPicker.AutoSize = false;
				c1FontPicker.TextDetached = true;
				c1FontPicker.ShortcutsEnabled = false;
				c1FontPicker.VerticalAlign = VerticalAlignEnum.Middle;
				c1FontPicker.Padding = new Padding(0, 2, 0, 0);
				c1FontPicker.Height = c1FontPicker.PreferredHeight;
				if (A_4[oo0_0OO00O.b("좨욪좬", a_)] == DBNull.Value)
				{
					controlHolder.Name = this.o_.0_oo_.(oo0_0OO00O.b("욨얪\ud9acﾮ\ud8b0킲\udeb4튶쮸", a_));
				}
				else
				{
					controlHolder.Name = A_4[oo0_0OO00O.b("좨욪좬", a_)].ToString();
				}
				c1FontPicker.Text = controlHolder.Name;
				controlHolder.ChildControl = c1FontPicker;
				c1FontPicker.VisualStyle = C1.Win.C1Input.VisualStyle.Custom;
				Main.O0.oOO00..o_._OO.(new object[]
				{
					c1FontPicker
				});
				propertyBase = new FontPickerProperty(controlHolder);
				goto IL_1EFE;
			}
			case ControlTypeEnum.ColorPicker:
			{
				C1ColorPicker c1ColorPicker = new C1ColorPicker();
				c1ColorPicker.Color = Color.Empty;
				c1ColorPicker.AutoSize = false;
				c1ColorPicker.TextDetached = true;
				c1ColorPicker.ShortcutsEnabled = false;
				c1ColorPicker.VerticalAlign = VerticalAlignEnum.Middle;
				c1ColorPicker.Padding = new Padding(0, 2, 0, 0);
				c1ColorPicker.Height = c1ColorPicker.PreferredHeight;
				if (A_4[oo0_0OO00O.b("좨욪좬", a_)] == DBNull.Value)
				{
					controlHolder.Name = this.o_.0_oo_.(oo0_0OO00O.b("욨잪슬\uddae\udab2횴\udcb6\udcb8즺", a_));
				}
				else
				{
					controlHolder.Name = A_4[oo0_0OO00O.b("좨욪좬", a_)].ToString();
				}
				c1ColorPicker.Text = controlHolder.Name;
				controlHolder.ChildControl = c1ColorPicker;
				c1ColorPicker.VisualStyle = C1.Win.C1Input.VisualStyle.Custom;
				Main.O0.oOO00..o_._OO.(new object[]
				{
					c1ColorPicker
				});
				propertyBase = new ColorPickerProperty(controlHolder);
				goto IL_1EFE;
			}
			case ControlTypeEnum.Gauges:
			{
				oO0O a_13 = new oO0O();
				if (A_4[oo0_0OO00O.b("좨욪좬", a_)] == DBNull.Value)
				{
					controlHolder.Name = this.o_.0_oo_.(oo0_0OO00O.b("\udca8쪪쪬쪮슰", a_));
				}
				else
				{
					controlHolder.Name = A_4[oo0_0OO00O.b("좨욪좬", a_)].ToString();
				}
				controlHolder.Size = new Size(300, 250);
				controlHolder.ChildControl = a_13;
				propertyBase = new GaugesProperty(controlHolder);
				goto IL_1EFE;
			}
			case ControlTypeEnum.GanttView:
			{
				GanttView a_14 = new GanttView(true);
				if (A_4[oo0_0OO00O.b("좨욪좬", a_)] == DBNull.Value)
				{
					controlHolder.Name = this.o_.0_oo_.(oo0_0OO00O.b("좨얪\ud9ac\udbae\udab2킴삶", a_));
				}
				else
				{
					controlHolder.Name = A_4[oo0_0OO00O.b("좨욪좬", a_)].ToString();
				}
				controlHolder.Size = new Size(400, 300);
				controlHolder.ChildControl = a_14;
				propertyBase = new GanttViewProperty(controlHolder);
				goto IL_1EFE;
			}
			case ControlTypeEnum.PDFViewer:
			{
				o__o00_O a_15 = new o__o00_O();
				if (A_4[oo0_0OO00O.b("좨욪좬", a_)] == DBNull.Value)
				{
					controlHolder.Name = this.o_.0_oo_.(oo0_0OO00O.b("ﮬ욮풰쒲킴얶", a_));
				}
				else
				{
					controlHolder.Name = A_4[oo0_0OO00O.b("좨욪좬", a_)].ToString();
				}
				controlHolder.Size = new Size(400, 300);
				controlHolder.ChildControl = a_15;
				propertyBase = new PDFViewerProperty(controlHolder);
				goto IL_1EFE;
			}
			case ControlTypeEnum.Map:
			{
				GeoMap a_16 = new GeoMap();
				if (A_4[oo0_0OO00O.b("좨욪좬", a_)] == DBNull.Value)
				{
					controlHolder.Name = this.o_.0_oo_.(oo0_0OO00O.b("좨\udbaa", a_));
				}
				else
				{
					controlHolder.Name = A_4[oo0_0OO00O.b("좨욪좬", a_)].ToString();
				}
				controlHolder.Size = new Size(500, 300);
				controlHolder.ChildControl = a_16;
				propertyBase = new MapProperty(controlHolder);
				goto IL_1EFE;
			}
			case ControlTypeEnum.WebViewer:
			{
				OO_O0 a_17 = new OO_O0();
				if (A_4[oo0_0OO00O.b("좨욪좬", a_)] == DBNull.Value)
				{
					controlHolder.Name = this.o_.0_oo_.(oo0_0OO00O.b("첨즪ﮬ욮풰쒲킴얶", a_));
				}
				else
				{
					controlHolder.Name = A_4[oo0_0OO00O.b("좨욪좬", a_)].ToString();
				}
				controlHolder.Size = new Size(400, 300);
				controlHolder.ChildControl = a_17;
				propertyBase = new WebViewerProperty(controlHolder);
				goto IL_1EFE;
			}
			default:
				if (A_0 == ControlTypeEnum.Table)
				{
					oO_0OOO a_18 = new oO_0OOO();
					if (A_4[oo0_0OO00O.b("좨욪좬", a_)] == DBNull.Value)
					{
						controlHolder.Name = this.o_.0_oo_.(oo0_0OO00O.b("좨즪솬쪮", a_));
					}
					else
					{
						controlHolder.Name = A_4[oo0_0OO00O.b("좨욪좬", a_)].ToString();
					}
					controlHolder.Size = new Size(300, 250);
					controlHolder.ChildControl = a_18;
					propertyBase = new TableGridProperty(controlHolder);
					goto IL_1EFE;
				}
				break;
			}
			return null;
			IL_1EFE:
			this.O._0oO_O0__o..Add(controlHolder.Key, new Oo0000O_oO0(propertyBase, new string[0], false, false));
			this.O_00O_000Oo.O..Add(controlHolder.Key, new Oo0000O_oO0(propertyBase, new string[0], false, true));
			this.O._0oO_O0__o..Add(controlHolder.Key, propertyBase);
			controlHolder.ActivatedChanged += this.oO0O0_oo.0o.;
			this.O._0oO_O0__o..Add(controlHolder);
			if (A_5)
			{
				this.O.OOO__o.();
			}
			if (A_4[oo0_0OO00O.b("좨욪좬", a_)] == DBNull.Value)
			{
				A_4[oo0_0OO00O.b("좨욪좬", a_)] = controlHolder.Name;
			}
			controlHolder.ChildControl.BackColor = controlHolder.ChildControl.BackColor;
			controlHolder.ChildControl.ForeColor = controlHolder.ChildControl.ForeColor;
			ControlHolder controlHolder2 = controlHolder;
			controlHolder2.Font = new Font(controlHolder2.Font.Name, controlHolder2.Font.Size, controlHolder2.Font.Style);
			Control control = controlHolder.ChildControl;
			control.Font = new Font(control.Font.Name, control.Font.Size, control.Font.Style);
			A_1.Controls.Add(controlHolder);
			controlHolder.ChildControl.SendToBack();
			controlHolder.SelectedChanged += this.O.__0Oo0.;
			controlHolder.BringToFront();
			if (A_3)
			{
				controlHolder.Selected = true;
			}
			return propertyBase;
		}

		// Token: 0x06004205 RID: 16901 RVA: 0x001E45B0 File Offset: 0x001E27B0
		private void <<EMPTY_NAME>>(object A_0, TreeViewEventArgs A_1)
		{
			if (((Oo0000O_oO0)((O\u3000\u3002\u3000\u3000\u3000o\u3002\u3002\u3002)base.MdiParent).Oo_.Oo_OO_0__O.().SelectedObject).oOo0.0_O_oo_.() is TreeViewProperty)
			{
				PropertyBase propertyBase = (TreeViewProperty)((Oo0000O_oO0)((O\u3000\u3002\u3000\u3000\u3000o\u3002\u3002\u3002)base.MdiParent).Oo_.Oo_OO_0__O.().SelectedObject).oOo0.0_O_oo_.();
				((O\u3000\u3002\u3000\u3000\u3000o\u3002\u3002\u3002)base.MdiParent).Oo.oOo_Oo.(new PropertyBase[]
				{
					propertyBase
				});
			}
		}

		// Token: 0x06004206 RID: 16902 RVA: 0x001E4624 File Offset: 0x001E2824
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

		// Token: 0x06004207 RID: 16903 RVA: 0x001E46D4 File Offset: 0x001E28D4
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

		// Token: 0x06004208 RID: 16904 RVA: 0x001E48FC File Offset: 0x001E2AFC
		internal void <<EMPTY_NAME>>()
		{
			int a_ = 3;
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
				comboBox.DisplayMember = oo0_0OO00O.b("\udb9e좠킢햤쮦좨튪캮\udcb0횲", a_);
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
				comboBox2.DisplayMember = oo0_0OO00O.b("\udb9e좠킢햤쮦좨튪캮\udcb0횲", a_);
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

		// Token: 0x06004209 RID: 16905 RVA: 0x001E4AD8 File Offset: 0x001E2CD8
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

		// Token: 0x17000DCA RID: 3530
		// (get) Token: 0x0600420A RID: 16906 RVA: 0x001E4B7C File Offset: 0x001E2D7C
		public string DisplayName
		{
			get
			{
				int a_ = 14;
				return this.O._0oO_O0__o.[oo0_0OO00O.b("춫쎭햯", a_)].ToString() + oo0_0OO00O.b("芩㯑䷾馯", a_);
			}
		}

		// Token: 0x0600420B RID: 16907 RVA: 0x001E4BC4 File Offset: 0x001E2DC4
		internal void <<EMPTY_NAME>>()
		{
			int a_ = 4;
			int num;
			int num4;
			object obj2;
			try
			{
				IL_09:
				ProjectData.ClearProjectError();
				num = 1;
				IL_10:
				int num2 = 2;
				if (!O00O0_oo_.O__o00o0.Ooo..o0oo.oo.)
				{
					goto IL_4A;
				}
				IL_1E:
				num2 = 3;
				if (Project.o_O0._oo.())
				{
					goto IL_4A;
				}
				IL_27:
				num2 = 4;
				MessageBox.Show(O00O0_oo_.o.O000_0_.(), oo0_0OO00O.b("烼飘", a_), MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
				goto IL_6A4;
				IL_4A:
				num2 = 6;
				Catalog catalog = new CatalogClass();
				IL_52:
				num2 = 7;
				ADOX.Table table = new TableClass();
				IL_5B:
				num2 = 8;
				Index index = new IndexClass();
				IL_64:
				num2 = 9;
				SaveFileDialog saveFileDialog = new SaveFileDialog();
				IL_6E:
				num2 = 10;
				saveFileDialog.Filter = oo0_0OO00O.b("㟥䇲⏆僫肧肩貫", a_) + o0oO0O0_0__.O0_.O0O_O_O.() + oo0_0OO00O.b("覟\udea1躣", a_) + o0oO0O0_0__.O0_.O0O_O_O.();
				IL_A3:
				num2 = 11;
				saveFileDialog.OverwritePrompt = true;
				IL_AE:
				num2 = 12;
				saveFileDialog.AddExtension = true;
				IL_B9:
				num2 = 13;
				saveFileDialog.CheckPathExists = true;
				IL_C4:
				num2 = 14;
				if (saveFileDialog.ShowDialog() != DialogResult.OK)
				{
					goto IL_6A4;
				}
				IL_D4:
				num2 = 15;
				string fileName = saveFileDialog.FileName;
				IL_E0:
				num2 = 16;
				string file = OO_00oOO.FileSys.GetParentPath(saveFileDialog.FileName) + oo0_0OO00O.b("ﲟ", a_) + Path.GetFileNameWithoutExtension(saveFileDialog.FileName) + oo0_0OO00O.b("躟톡킣풥솧\udaa9", a_);
				IL_123:
				num2 = 19;
				if (!c.oo0o__o00O._.().FileSystem.FileExists(fileName))
				{
					goto IL_14D;
				}
				IL_139:
				num2 = 20;
				c.oo0o__o00O._.().FileSystem.DeleteFile(fileName);
				IL_14D:
				num2 = 21;
				catalog.Create(OooOOoOOo.oo0OOooO0_o0._.(fileName));
				IL_15E:
				num2 = 22;
				table = new TableClass();
				IL_168:
				num2 = 23;
				index = new IndexClass();
				IL_172:
				num2 = 24;
				table.Name = o0oO0O0_0__.ooO.0OO0Oo_O00.();
				IL_181:
				num2 = 25;
				table.Columns.Append(oo0_0OO00O.b("쎡즣쎥", a_), ADOX.DataTypeEnum.adVarWChar, 32);
				IL_1A5:
				num2 = 26;
				table.Columns.Append(oo0_0OO00O.b("쎡욣쪥춧", a_), ADOX.DataTypeEnum.adVarWChar, 64);
				IL_1C9:
				num2 = 27;
				table.Columns.Append(oo0_0OO00O.b("잡\udda3", a_), ADOX.DataTypeEnum.adVarWChar, 8);
				IL_1EC:
				num2 = 28;
				table.Columns.Append(oo0_0OO00O.b("쎡횣쎥욧\udea9쮭즯", a_), ADOX.DataTypeEnum.adVarWChar, 8);
				IL_20F:
				num2 = 29;
				table.Columns.Append(oo0_0OO00O.b("쎡쎣쎥", a_), ADOX.DataTypeEnum.adUnsignedTinyInt, 0);
				IL_22F:
				num2 = 30;
				table.Columns.Append(oo0_0OO00O.b("\udba1풣쎥", a_), ADOX.DataTypeEnum.adUnsignedTinyInt, 0);
				IL_24F:
				num2 = 31;
				table.Columns.Append(oo0_0OO00O.b("킡쮣횥춧\ud8a9\ud8ab힭", a_), ADOX.DataTypeEnum.adLongVarWChar, 0);
				IL_272:
				num2 = 32;
				table.Columns.Append(oo0_0OO00O.b("춡삣쎥", a_), ADOX.DataTypeEnum.adLongVarWChar, 0);
				IL_295:
				num2 = 33;
				table.Columns[oo0_0OO00O.b("쎡욣쪥춧", a_)].Attributes = ColumnAttributesEnum.adColNullable;
				IL_2B8:
				num2 = 34;
				table.Columns[oo0_0OO00O.b("킡쮣횥춧\ud8a9\ud8ab힭", a_)].Attributes = ColumnAttributesEnum.adColNullable;
				IL_2DB:
				num2 = 35;
				table.Columns[oo0_0OO00O.b("춡삣쎥", a_)].Attributes = ColumnAttributesEnum.adColNullable;
				IL_2FE:
				num2 = 36;
				table.Columns[oo0_0OO00O.b("쎡횣쎥욧\udea9쮭즯", a_)].Attributes = ColumnAttributesEnum.adColNullable;
				IL_321:
				num2 = 37;
				table.Columns[oo0_0OO00O.b("쎡쎣쎥", a_)].Attributes = ColumnAttributesEnum.adColNullable;
				IL_344:
				num2 = 38;
				index.Name = oo0_0OO00O.b("킡춣쮥즧\ud8a9햫햯쮱", a_);
				IL_35C:
				num2 = 39;
				index.Columns.Append(oo0_0OO00O.b("잡\udda3", a_), ADOX.DataTypeEnum.adVarWChar, 0);
				IL_37F:
				num2 = 40;
				index.PrimaryKey = true;
				IL_38A:
				num2 = 41;
				index.Unique = true;
				IL_395:
				num2 = 42;
				table.Indexes.Append(index, RuntimeHelpers.GetObjectValue(Missing.Value));
				IL_3B0:
				num2 = 43;
				catalog.Tables.Append(table);
				IL_3C0:
				num2 = 44;
				((Connection)catalog.ActiveConnection).Close();
				IL_3D3:
				num2 = 45;
				catalog = null;
				IL_3D8:
				num2 = 46;
				OleDbConnection oleDbConnection = new OleDbConnection(OooOOoOOo.o00OOO0.o_.(fileName));
				IL_3E9:
				num2 = 47;
				OleDbDataAdapter oleDbDataAdapter = new OleDbDataAdapter(oo0_0OO00O.b("잡좣쎥쮧\udea9貫蒭邯욳\ud9b5햷骹", a_) + o0oO0O0_0__.ooO.0OO0Oo_O00.() + oo0_0OO00O.b("ﶟ", a_), oleDbConnection);
				IL_41B:
				num2 = 48;
				DataTable dataTable = this.O._0oO_O0__o..Table.Clone();
				IL_430:
				num2 = 49;
				dataTable.AcceptChanges();
				IL_43A:
				num2 = 50;
				O__OO0__O.oO_OO0.OOoOO.(oleDbDataAdapter);
				IL_444:
				num2 = 51;
				string text = Ooo_.O._00o.(O00O0_oo_.OooOo0._OooOoo., O00O0_oo_.O.oO__o.().Substring(0, 5)).Substring(0, 5);
				IL_466:
				num2 = 52;
				DataRow dataRow = dataTable.NewRow();
				IL_472:
				num2 = 53;
				dataRow.ItemArray = this.O._0oO_O0__o..ItemArray;
				IL_487:
				num2 = 54;
				dataRow[oo0_0OO00O.b("킡쮣횥춧\ud8a9\ud8ab힭", a_)] = oo0_0OO00O.b("\udb9f", a_) + o__Oo__OOO0_.o__0__.o0o0O_.(O__OO0__O.O.__.(this.O._0oO_O0__o., false, '\v', false), text, text) + oo0_0OO00O.b("\udd9f", a_);
				IL_4D8:
				num2 = 55;
				dataRow[oo0_0OO00O.b("춡삣쎥", a_)] = oo0_0OO00O.b("\udb9f", a_) + o__Oo__OOO0_.o__0__.o0o0O_.(O__OO0__O.O.__.(this.O._0oO_O0__o., true, '\v', false), text, text) + oo0_0OO00O.b("\udd9f", a_);
				IL_529:
				num2 = 56;
				dataTable.Rows.Add(dataRow);
				IL_53A:
				num2 = 57;
				dataRow = dataTable.NewRow();
				IL_546:
				num2 = 58;
				dataRow[oo0_0OO00O.b("쎡즣쎥", a_)] = oo0_0OO00O.b("ﾟ삣쎥욧\udea9얫좭즯", a_);
				IL_56C:
				num2 = 59;
				dataRow[oo0_0OO00O.b("\udba1풣쎥", a_)] = ControlTypeEnum.Identify;
				IL_58E:
				num2 = 60;
				dataRow[oo0_0OO00O.b("쮟잡\udda3", a_)] = o00O_O.oo0.0o0_0.(8);
				IL_5AC:
				num2 = 61;
				dataRow[oo0_0OO00O.b("킡쮣횥춧\ud8a9\ud8ab힭", a_)] = O00O0_oo_.O.oO__o.();
				IL_5C9:
				num2 = 62;
				dataTable.Rows.Add(dataRow);
				IL_5DA:
				num2 = 63;
				IEnumerator enumerator = base.Controls.GetEnumerator();
				while (enumerator.MoveNext())
				{
					object obj = enumerator.Current;
					Control control = (Control)obj;
					IL_5FA:
					num2 = 64;
					if (control is ControlHolder)
					{
						IL_606:
						num2 = 65;
						((ControlHolder)control).O.0_oo.(dataTable);
					}
					IL_618:
					num2 = 66;
				}
				IL_624:
				num2 = 67;
				if (enumerator is IDisposable)
				{
					(enumerator as IDisposable).Dispose();
				}
				IL_63C:
				num2 = 68;
				oleDbConnection.Open();
				IL_646:
				num2 = 69;
				oleDbDataAdapter.Update(dataTable);
				IL_653:
				num2 = 70;
				oleDbConnection.Close();
				IL_65D:
				num2 = 71;
				O\u3000\u3002\u3000\u3000\u3000o\u3002\u3002\u3002 o_u3000_u3002_u3000_u3000_u3000o_u3002_u3002_u = (O\u3000\u3002\u3000\u3000\u3000o\u3002\u3002\u3002)base.MdiParent;
				IL_66D:
				num2 = 72;
				if (Operators.CompareString(o_u3000_u3002_u3000_u3000_u3000o_u3002_u3002_u.O0._0_., "", true) <= 0)
				{
					goto IL_6A1;
				}
				IL_685:
				num2 = 73;
				OO_00oOO.FileSys.WriteAllText(file, o_u3000_u3002_u3000_u3000_u3000o_u3002_u3002_u.O0._0_., false, Encoding.Default);
				IL_6A1:
				o_u3000_u3002_u3000_u3000_u3000o_u3002_u3002_u = null;
				IL_6A4:
				goto IL_822;
				IL_6A9:
				int num3 = num4 + 1;
				num4 = 0;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num3);
				IL_7E3:
				goto IL_817;
				IL_7E5:
				num4 = num2;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num);
				IL_7F5:;
			}
			catch when (endfilter(obj2 is Exception & num != 0 & num4 == 0))
			{
				Exception ex = (Exception)obj3;
				goto IL_7E5;
			}
			IL_817:
			throw ProjectData.CreateProjectError(-2146828237);
			IL_822:
			if (num4 != 0)
			{
				ProjectData.ClearProjectError();
			}
		}

		// Token: 0x0600420C RID: 16908 RVA: 0x001E5418 File Offset: 0x001E3618
		internal void <<EMPTY_NAME>>()
		{
			int a_ = 1;
			int num;
			int num6;
			object obj;
			try
			{
				IL_09:
				ProjectData.ClearProjectError();
				num = 1;
				IL_10:
				int num2 = 2;
				OpenFileDialog openFileDialog = new OpenFileDialog();
				IL_18:
				num2 = 3;
				DataSet dataSet = new DataSet();
				IL_21:
				num2 = 4;
				string text = "";
				IL_2A:
				num2 = 5;
				openFileDialog.CheckFileExists = true;
				IL_33:
				num2 = 6;
				openFileDialog.Filter = oo0_0OO00O.b("૦糍⛅嗬趤趦覨", a_) + o0oO0O0_0__.O0_.O0O_O_O.() + oo0_0OO00O.b("뒜讠", a_) + o0oO0O0_0__.O0_.O0O_O_O.();
				IL_66:
				num2 = 7;
				if (openFileDialog.ShowDialog() != DialogResult.OK)
				{
					goto IL_8D5;
				}
				IL_74:
				num2 = 8;
				string fileName = openFileDialog.FileName;
				IL_7E:
				num2 = 11;
				OleDbConnection oleDbConnection = new OleDbConnection(OooOOoOOo.o00OOO0.o_.(fileName));
				IL_8F:
				num2 = 12;
				OleDbDataAdapter oleDbDataAdapter = new OleDbDataAdapter(oo0_0OO00O.b("캜爵춠욢욤펦覨膪趬쎰\udcb2\ud8b4鞶", a_) + o0oO0O0_0__.ooO.0OO0Oo_O00.() + oo0_0OO00O.b("삜", a_), oleDbConnection);
				IL_C1:
				num2 = 13;
				DataTable dataTable = this.O._0oO_O0__o..Table.Clone();
				IL_D6:
				num2 = 14;
				oleDbConnection.Open();
				IL_E0:
				num2 = 15;
				oleDbDataAdapter.Fill(dataTable);
				IL_ED:
				num2 = 16;
				oleDbConnection.Close();
				IL_F7:
				num2 = 17;
				dataSet.Tables.Add(dataTable);
				IL_108:
				num2 = 18;
				dataSet.Relations.Add(oo0_0OO00O.b("\ude9c철펢쪤즦첨얪\ud9ac", a_), dataTable.Columns[oo0_0OO00O.b("횜爵\ud8a0", a_)], dataTable.Columns[oo0_0OO00O.b("출ﺞ펠욢쮤펦캪풬", a_)]);
				IL_15A:
				num2 = 19;
				if (Conversions.ToInteger(this.O._0oO_O0__o.[oo0_0OO00O.b("즜토욢", a_)]) == Conversions.ToInteger(dataTable.Rows[0][oo0_0OO00O.b("즜토욢", a_)]))
				{
					goto IL_1CF;
				}
				IL_1A2:
				num2 = 20;
				MessageBox.Show(oo0_0OO00O.b("૦糍\udadc⣵꣪꯲ꕗ䯏磀㯰駅嘹⋎哥㻝䷴뱃", a_), oo0_0OO00O.b("䷿ꗧ", a_), MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
				goto IL_8D5;
				IL_1CF:
				num2 = 22;
				if (dataTable.Rows.Count <= 1)
				{
					goto IL_430;
				}
				IL_1E4:
				num2 = 23;
				if (Conversions.ToInteger(dataTable.Rows[1][oo0_0OO00O.b("즜토욢", a_)]) != 250)
				{
					goto IL_430;
				}
				IL_216:
				num2 = 24;
				text = dataTable.Rows[1][oo0_0OO00O.b("출캠펢삤햦\udda8튪", a_)].ToString();
				IL_240:
				num2 = 25;
				string text2 = Ooo_.O._00o.(O00O0_oo_.OooOo0._OooOoo., text.Substring(0, 5)).Substring(0, 5);
				IL_25F:
				num2 = 26;
				text = o_0_oOO__.oO._0o_O0oOo.(text);
				IL_26B:
				num2 = 27;
				text = text.Substring(0, 6);
				IL_279:
				num2 = 28;
				dataTable.Rows.RemoveAt(1);
				IL_289:
				num2 = 29;
				DataRow dataRow = dataTable.Rows[0];
				IL_29B:
				num2 = 30;
				if (dataRow.IsNull(oo0_0OO00O.b("출캠펢삤햦\udda8튪", a_)))
				{
					goto IL_359;
				}
				IL_2B8:
				num2 = 31;
				string text3 = dataRow[oo0_0OO00O.b("출캠펢삤햦\udda8튪", a_)].ToString();
				IL_2D7:
				num2 = 32;
				if (!text3.StartsWith(oo0_0OO00O.b("", a_)) || !text3.EndsWith(oo0_0OO00O.b("", a_)))
				{
					goto IL_359;
				}
				IL_308:
				num2 = 33;
				text3 = text3.TrimStart(new char[]
				{
					'{'
				}).TrimEnd(new char[]
				{
					'}'
				});
				IL_32F:
				num2 = 34;
				text3 = o__Oo__OOO0_.oo00__O0_._oO.(text3, text2, text2);
				IL_33F:
				num2 = 35;
				dataRow[oo0_0OO00O.b("출캠펢삤햦\udda8튪", a_)] = text3;
				IL_359:
				num2 = 36;
				if (dataRow.IsNull(oo0_0OO00O.b("\ude9c얠욢", a_)))
				{
					goto IL_430;
				}
				IL_376:
				num2 = 37;
				string text4 = dataRow[oo0_0OO00O.b("\ude9c얠욢", a_)].ToString();
				IL_395:
				num2 = 38;
				if (!text4.StartsWith(oo0_0OO00O.b("", a_)) || !text4.EndsWith(oo0_0OO00O.b("", a_)))
				{
					goto IL_430;
				}
				IL_3C9:
				num2 = 39;
				text4 = text4.TrimStart(new char[]
				{
					'{'
				}).TrimEnd(new char[]
				{
					'}'
				});
				IL_3F0:
				num2 = 40;
				text4 = o__Oo__OOO0_.oo00__O0_._oO.(text4, text2, text2);
				IL_400:
				num2 = 41;
				text4 = o__Oo__OOO0_.o__0__.o0o0O_.(text4, o0oO0O0_0__.o0.oO_oo_o.(), o0oO0O0_0__.o0.oO_oo_o.());
				IL_416:
				num2 = 42;
				dataRow[oo0_0OO00O.b("\ude9c얠욢", a_)] = text4;
				IL_430:
				num2 = 43;
				dataTable.Rows[0][oo0_0OO00O.b("횜爵\ud8a0", a_)] = ShareLibriay.GetRandString(8);
				IL_459:
				num2 = 44;
				int num3 = dataTable.Rows.Count - 1;
				for (int i = 1; i <= num3; i++)
				{
					IL_474:
					num2 = 45;
					DataRow dataRow2 = dataTable.Rows[i];
					IL_487:
					num2 = 46;
					dataRow2[oo0_0OO00O.b("횜爵\ud8a0", a_)] = ShareLibriay.GetRandString(8);
					IL_4A5:
					num2 = 47;
					if (Operators.CompareString(text, "", true) > 0 && !dataRow2.IsNull(oo0_0OO00O.b("\ude9c얠욢", a_)))
					{
						IL_4D5:
						num2 = 48;
						string text5 = dataRow2[oo0_0OO00O.b("ﺜ얠욢", a_)].ToString();
						IL_4F4:
						num2 = 49;
						if (text5.StartsWith(oo0_0OO00O.b("", a_)) && text5.EndsWith(oo0_0OO00O.b("", a_)))
						{
							IL_52B:
							num2 = 50;
							text5 = text5.TrimStart(new char[]
							{
								'{'
							}).TrimEnd(new char[]
							{
								'}'
							});
							IL_552:
							num2 = 51;
							text5 = o__Oo__OOO0_.oo00__O0_._oO.(text5, o0oO0O0_0__.o0.oO_oo_o.(), text);
							IL_565:
							num2 = 52;
							text5 = oo0_0OO00O.b("", a_) + o__Oo__OOO0_.o__0__.o0o0O_.(text5, o0oO0O0_0__.o0.oO_oo_o.(), OooOOoOOo.OoO___._O0.()) + oo0_0OO00O.b("", a_);
							IL_59C:
							num2 = 53;
							dataRow2[oo0_0OO00O.b("ﺜ얠욢", a_)] = text5;
						}
					}
					IL_5B6:
					num2 = 54;
				}
				IL_5C8:
				num2 = 55;
				this.oO0O0_oo.0o.(base.Controls);
				IL_5D7:
				num2 = 56;
				this.O.OOO__o.();
				IL_5E0:
				num2 = 57;
				string value = this.O._0oO_O0__o.[oo0_0OO00O.b("횜爵\ud8a0", a_)].ToString();
				IL_603:
				num2 = 58;
				string value2 = this.O._0oO_O0__o.[oo0_0OO00O.b("펜ﺞ철욢", a_)].ToString();
				IL_626:
				num2 = 59;
				string value3 = this.O._0oO_O0__o.[oo0_0OO00O.b("즠", a_)].ToString();
				IL_649:
				num2 = 60;
				this.O._0oO_O0__o..ItemArray = dataTable.Rows[0].ItemArray;
				IL_669:
				num2 = 61;
				int num4 = dataTable.Rows.Count - 1;
				for (int j = 1; j <= num4; j++)
				{
					IL_681:
					num2 = 62;
					DataRow dataRow3 = this.O._0oO_O0__o..Table.NewRow();
					IL_696:
					num2 = 63;
					dataRow3.ItemArray = dataTable.Rows[j].ItemArray;
					IL_6B3:
					num2 = 64;
					this.O._0oO_O0__o..Table.Rows.Add(dataRow3);
					IL_6CD:
					num2 = 65;
				}
				IL_6DC:
				num2 = 66;
				this.O._0oO_O0__o.[oo0_0OO00O.b("횜爵\ud8a0", a_)] = value;
				IL_6FA:
				num2 = 67;
				this.O._0oO_O0__o.[oo0_0OO00O.b("펜ﺞ철욢", a_)] = value2;
				IL_718:
				num2 = 68;
				this.O._0oO_O0__o.[oo0_0OO00O.b("즠", a_)] = value3;
				IL_736:
				num2 = 69;
				this.O._0oO_O0__o.[oo0_0OO00O.b("즜ﺞ쎠쾢삤", a_)] = OO_00oOO.MainTable.Name;
				IL_75C:
				num2 = 70;
				if (this.O._0oO_O0__o.[oo0_0OO00O.b("출캠펢삤햦\udda8튪", a_)] == DBNull.Value)
				{
					goto IL_7AD;
				}
				IL_77F:
				num2 = 71;
				O__OO0__O.oO_OO0.OOoOO.(this.O._0oO_O0__o., Conversions.ToString(this.O._0oO_O0__o.[oo0_0OO00O.b("출캠펢삤햦\udda8튪", a_)]), '\v');
				IL_7AD:
				num2 = 72;
				if (this.O._0oO_O0__o.[oo0_0OO00O.b("\ude9c얠욢", a_)] == DBNull.Value)
				{
					goto IL_880;
				}
				IL_7D3:
				num2 = 73;
				string text6 = Conversions.ToString(this.O._0oO_O0__o.[oo0_0OO00O.b("\ude9c얠욢", a_)]);
				IL_7F6:
				num2 = 74;
				string a_2 = o0oO0O0_0__.o0.oO_oo_o.();
				IL_800:
				num2 = 75;
				if (!text6.StartsWith(oo0_0OO00O.b("", a_)) || !text6.EndsWith(oo0_0OO00O.b("", a_)))
				{
					goto IL_862;
				}
				IL_831:
				num2 = 76;
				text6 = text6.TrimStart(new char[]
				{
					'{'
				}).TrimEnd(new char[]
				{
					'}'
				});
				IL_858:
				num2 = 77;
				a_2 = OooOOoOOo.OoO___._O0.();
				IL_862:
				num2 = 78;
				O__OO0__O.oO_OO0.OOoOO.(this.O._0oO_O0__o., o__Oo__OOO0_.oo00__O0_._oO.(text6, o0oO0O0_0__.o0.oO_oo_o.(), a_2), '\v');
				IL_880:
				num2 = 79;
				this.o_0.00000Oo_o.(this.O._0oO_O0__o., this);
				IL_890:
				num2 = 80;
				this.O.OOO__o.();
				IL_899:
				num2 = 81;
				O\u3000\u3002\u3000\u3000\u3000o\u3002\u3002\u3002 o_u3000_u3002_u3000_u3000_u3000o_u3002_u3002_u = (O\u3000\u3002\u3000\u3000\u3000o\u3002\u3002\u3002)base.MdiParent;
				IL_8A9:
				num2 = 82;
				o_u3000_u3002_u3000_u3000_u3000o_u3002_u3002_u.Oo_.Oo_OO_0__O.().SelectedIndex = 0;
				IL_8B9:
				num2 = 83;
				o_u3000_u3002_u3000_u3000_u3000o_u3002_u3002_u.O0._0_. = true;
				IL_8C4:
				o_u3000_u3002_u3000_u3000_u3000o_u3002_u3002_u = null;
				IL_8C7:
				num2 = 85;
				this.oooOOO.o..Clear();
				IL_8D5:
				goto IL_A7F;
				IL_8DA:
				int num5 = num6 + 1;
				num6 = 0;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num5);
				IL_A40:
				goto IL_A74;
				IL_A42:
				num6 = num2;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num);
				IL_A52:;
			}
			catch when (endfilter(obj is Exception & num != 0 & num6 == 0))
			{
				Exception ex = (Exception)obj2;
				goto IL_A42;
			}
			IL_A74:
			throw ProjectData.CreateProjectError(-2146828237);
			IL_A7F:
			if (num6 != 0)
			{
				ProjectData.ClearProjectError();
			}
		}

		// Token: 0x0600420D RID: 16909 RVA: 0x001E5EC8 File Offset: 0x001E40C8
		internal void <<EMPTY_NAME>>()
		{
			int a_ = 17;
			base.AutoScrollPosition = new Point(0, 0);
			string text = O__OO0__O.O.__.(this.O._0oO_O0__o., true, '\v', false);
			this.O._0oO_O0__o.[oo0_0OO00O.b("ﶬ\uddae\udeb0쎲킴얶춸슺", a_)] = O__OO0__O.O.__.(this.O._0oO_O0__o., false, '\v', false);
			if (Operators.CompareString(text, "", true) > 0)
			{
				this.O._0oO_O0__o.[oo0_0OO00O.b("삮햰횲", a_)] = oo0_0OO00O.b("횬", a_) + o__Oo__OOO0_.o__0__.o0o0O_.(text, o0oO0O0_0__.o0.oO_oo_o.(), OooOOoOOo.OoO___._O0.()) + oo0_0OO00O.b("킬", a_);
			}
			else
			{
				this.O._0oO_O0__o.[oo0_0OO00O.b("삮햰횲", a_)] = null;
			}
			this.O._0oO_O0__o.[oo0_0OO00O.b("怜캮펰\udfb2킴", a_)] = this.O._0oO_O0__o..TablName;
			this.O._0oO_O0__o.[oo0_0OO00O.b("\udaae얰\udcb2華잶\udcb8햺", a_)] = this.O._0oO_O0__o..AutoOpen;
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
			DataRow[] array = this.O._0oO_O0__o..Table.Select(oo0_0OO00O.b("쪮\uddb0횲솴튶馸蚺鶼돀뛂ꃄ", a_), "", DataViewRowState.CurrentRows);
			for (int i = array.Length - 1; i >= 0; i += -1)
			{
				DataRow dataRow = array[i];
				if (dataRow.RowState != DataRowState.Deleted && dataRow.RowState != DataRowState.Detached && dataRow[oo0_0OO00O.b("쪮\uddb0횲솴튶", a_)] != DBNull.Value && Conversions.ToBoolean(dataRow[oo0_0OO00O.b("쪮\uddb0횲솴튶", a_)]))
				{
					dataRow.Delete();
				}
			}
			DataRow dataRow2 = O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.O_Ooo_0.OOooO.()].Rows.Find(new object[]
			{
				this.O._0oO_O0__o.[oo0_0OO00O.b("쪮좰", a_)].ToString(),
				oooOo.Oooo.o00.
			});
			if (dataRow2 != null)
			{
				dataRow2[oo0_0OO00O.b("삮\udfb0햲\udcb4킶", a_)] = "";
				OooOOoOOo.oO.Oo_OO.(dataRow2);
			}
			string o0._0_. = ((O\u3000\u3002\u3000\u3000\u3000o\u3002\u3002\u3002)base.MdiParent).O0._0_.;
			DataRow dataRow3 = O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.O_Ooo_0.OOooO.()].Rows.Find(new object[]
			{
				this.O._0oO_O0__o.[oo0_0OO00O.b("쪮좰", a_)].ToString(),
				oooOo.OO_0.000OO_.
			});
			if (dataRow3 == null)
			{
				if (Operators.CompareString(o0._0_., "", true) > 0)
				{
					dataRow3 = O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.O_Ooo_0.OOooO.()].NewRow();
					dataRow3[oo0_0OO00O.b("캮\udcb0횲", a_)] = this.O._0oO_O0__o.[oo0_0OO00O.b("쪮좰", a_)].ToString();
					dataRow3[oo0_0OO00O.b("怜횮솰횲", a_)] = oooOo.OO_0.000OO_.;
					dataRow3[oo0_0OO00O.b("삮\udfb0햲\udcb4킶", a_)] = o0._0_.;
					O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.O_Ooo_0.OOooO.()].Rows.Add(dataRow3);
				}
			}
			else
			{
				dataRow3[oo0_0OO00O.b("삮\udfb0햲\udcb4킶", a_)] = o0._0_.;
			}
			OooOOoOOo.OoO_0_OoO_._.(O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.O_Ooo_0.OOooO.()], true);
		}

		// Token: 0x0600420E RID: 16910 RVA: 0x001E629C File Offset: 0x001E449C
		internal void <<EMPTY_NAME>>(string A_0)
		{
			ooOOoOO0__O ooOOoOO0__O = new ooOOoOO0__O(A_0);
			this.o.O0_0_0Oo.(base.Controls, ooOOoOO0__O);
			if (ooOOoOO0__O.o0_oOo_._0O.() > 0)
			{
				this.oooOOO.o..Add(ooOOoOO0__O);
			}
		}

		// Token: 0x0600420F RID: 16911 RVA: 0x001E62D4 File Offset: 0x001E44D4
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

		// Token: 0x06004210 RID: 16912 RVA: 0x001E650C File Offset: 0x001E470C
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

		// Token: 0x06004211 RID: 16913 RVA: 0x001E6540 File Offset: 0x001E4740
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

		// Token: 0x06004212 RID: 16914 RVA: 0x001E65BC File Offset: 0x001E47BC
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

		// Token: 0x06004213 RID: 16915 RVA: 0x001E6610 File Offset: 0x001E4810
		internal void <<EMPTY_NAME>>(Control.ControlCollection A_0, ref OO0_0__O0O A_1, bool A_2)
		{
			int a_ = 4;
			int num;
			int num4;
			object obj3;
			try
			{
				IL_09:
				ProjectData.ClearProjectError();
				num = 1;
				IL_10:
				int num2 = 2;
				for (int i = A_0.Count - 1; i >= 0; i += -1)
				{
					IL_21:
					num2 = 3;
					Control control = A_0[i];
					IL_2C:
					num2 = 4;
					if (control is ControlHolder)
					{
						IL_39:
						num2 = 5;
						ControlHolder controlHolder = (ControlHolder)control;
						IL_43:
						num2 = 6;
						bool a_2;
						if (controlHolder.Selected || A_2)
						{
							IL_51:
							num2 = 7;
							a_2 = true;
						}
						else
						{
							IL_58:
							num2 = 9;
							a_2 = false;
						}
						IL_5E:
						num2 = 10;
						if (controlHolder.ControlType == ControlTypeEnum.Panel | controlHolder.ControlType == ControlTypeEnum.GroupBox | controlHolder.ControlType == ControlTypeEnum.Gauges | controlHolder.ControlType == ControlTypeEnum.Map)
						{
							IL_92:
							num2 = 11;
							this.oO0O0_oo.0o.(controlHolder.ChildControl.Controls, ref A_1, a_2);
						}
						else
						{
							IL_AF:
							num2 = 13;
							if (controlHolder.ControlType == ControlTypeEnum.PictureBox)
							{
								IL_BD:
								num2 = 14;
								this.oO0O0_oo.0o.(((CustomPictureBox)controlHolder.ChildControl).PictureBox1.Controls, ref A_1, a_2);
							}
							else
							{
								IL_E4:
								num2 = 16;
								if (controlHolder.ControlType == ControlTypeEnum.TabControl)
								{
									IL_F2:
									num2 = 17;
									IEnumerator enumerator = ((C1DockingTab)controlHolder.ChildControl).TabPages.GetEnumerator();
									while (enumerator.MoveNext())
									{
										object obj = enumerator.Current;
										O000O00Oo__oO o000O00Oo__oO = (O000O00Oo__oO)obj;
										IL_11D:
										num2 = 18;
										this.oO0O0_oo.0o.(o000O00Oo__oO.Controls, ref A_1, a_2);
										IL_130:
										num2 = 19;
									}
									IL_13C:
									num2 = 20;
									if (enumerator is IDisposable)
									{
										(enumerator as IDisposable).Dispose();
									}
								}
								else
								{
									IL_15C:
									num2 = 22;
									if (controlHolder.ControlType == ControlTypeEnum.NavBar)
									{
										IL_16A:
										num2 = 23;
										IEnumerator enumerator2 = ((C1NavBar)controlHolder.ChildControl).Panels.GetEnumerator();
										while (enumerator2.MoveNext())
										{
											object obj2 = enumerator2.Current;
											oo_0oooo0o oo_0oooo0o = (oo_0oooo0o)obj2;
											IL_195:
											num2 = 24;
											this.oO0O0_oo.0o.(oo_0oooo0o.Controls, ref A_1, a_2);
											IL_1A8:
											num2 = 25;
										}
										IL_1B4:
										num2 = 26;
										if (enumerator2 is IDisposable)
										{
											(enumerator2 as IDisposable).Dispose();
										}
									}
									else
									{
										IL_1CE:
										num2 = 28;
										if (controlHolder.ControlType == ControlTypeEnum.SplitContainer)
										{
											IL_1DC:
											num2 = 29;
											OOo__0ooOOO ooo__0ooOOO = (OOo__0ooOOO)controlHolder.ChildControl;
											IL_1ED:
											num2 = 30;
											this.oO0O0_oo.0o.(ooo__0ooOOO.O_00oOOOo.oO0.().Controls, ref A_1, a_2);
											IL_205:
											num2 = 31;
											this.oO0O0_oo.0o.(ooo__0ooOOO.O.0_O0_.().Controls, ref A_1, a_2);
											IL_21D:
											ooo__0ooOOO = null;
										}
									}
								}
							}
						}
						IL_220:
						num2 = 33;
						if (controlHolder.Selected || A_2)
						{
							IL_232:
							num2 = 34;
							controlHolder.Selected = false;
							IL_23D:
							num2 = 35;
							controlHolder.DataRow[oo0_0OO00O.b("잡좣쎥\udca7쾩", a_)] = true;
							IL_260:
							num2 = 36;
							A_1.o0Oo0.OO__0O.((ControlHolder)control);
							IL_270:
							num2 = 37;
							this.O._0oO_O0__o..Remove((ControlHolder)control);
							IL_285:
							num2 = 38;
							this.O._0oO_O0__o..Remove(controlHolder.Key);
							IL_29B:
							num2 = 39;
							this.O._0oO_O0__o..Remove(controlHolder.Key);
							IL_2B1:
							num2 = 40;
							this.O_00O_000Oo.O..Remove(controlHolder.Key);
							IL_2C7:
							num2 = 41;
							A_0.Remove(control);
						}
						IL_2D1:
						controlHolder = null;
					}
					IL_2D4:
					num2 = 43;
				}
				IL_2E5:
				goto IL_3E7;
				IL_2EA:
				int num3 = num4 + 1;
				num4 = 0;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num3);
				IL_3A8:
				goto IL_3DC;
				IL_3AA:
				num4 = num2;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num);
				IL_3BA:;
			}
			catch when (endfilter(obj3 is Exception & num != 0 & num4 == 0))
			{
				Exception ex = (Exception)obj4;
				goto IL_3AA;
			}
			IL_3DC:
			throw ProjectData.CreateProjectError(-2146828237);
			IL_3E7:
			if (num4 != 0)
			{
				ProjectData.ClearProjectError();
			}
		}

		// Token: 0x06004214 RID: 16916 RVA: 0x001E6A28 File Offset: 0x001E4C28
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

		// Token: 0x06004215 RID: 16917 RVA: 0x001E6DE0 File Offset: 0x001E4FE0
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			int a_ = 2;
			this.OOo_0O_.oo. = new o00000oOoo_0(oo0_0OO00O.b("춝즟\ud8a1솣", a_), this.O._0oO_O0__o.);
		}

		// Token: 0x06004216 RID: 16918 RVA: 0x001E6E15 File Offset: 0x001E5015
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			if (this.OOo_0O_.oo. != null)
			{
				this.oooOOO.o..Add(this.OOo_0O_.oo.);
				this.OOo_0O_.oo. = null;
				((O\u3000\u3002\u3000\u3000\u3000o\u3002\u3002\u3002)base.MdiParent).Oo_.Oo_OO_0__O.().Refresh();
			}
		}

		// Token: 0x04001B0A RID: 6922
		private IContainer <<EMPTY_NAME>>;

		// Token: 0x04001B0B RID: 6923
		internal DataRow <<EMPTY_NAME>>;

		// Token: 0x04001B0C RID: 6924
		private bool <<EMPTY_NAME>>;

		// Token: 0x04001B0D RID: 6925
		private Point <<EMPTY_NAME>>;

		// Token: 0x04001B0E RID: 6926
		private Rectangle <<EMPTY_NAME>>;

		// Token: 0x04001B0F RID: 6927
		private List<o\u3002\u3002\u3002\u3002\u3000\u3002.O__o0O_O0o__o> <<EMPTY_NAME>>;

		// Token: 0x04001B10 RID: 6928
		private Rectangle <<EMPTY_NAME>>;

		// Token: 0x04001B11 RID: 6929
		private int <<EMPTY_NAME>>;

		// Token: 0x04001B12 RID: 6930
		private int <<EMPTY_NAME>>;

		// Token: 0x04001B13 RID: 6931
		internal List<ControlHolder> <<EMPTY_NAME>>;

		// Token: 0x04001B14 RID: 6932
		internal Dictionary<string, object> <<EMPTY_NAME>>;

		// Token: 0x04001B15 RID: 6933
		internal Dictionary<string, object> <<EMPTY_NAME>>;

		// Token: 0x04001B16 RID: 6934
		internal Dictionary<string, PropertyBase> <<EMPTY_NAME>>;

		// Token: 0x04001B17 RID: 6935
		internal FormProperty <<EMPTY_NAME>>;

		// Token: 0x04001B18 RID: 6936
		internal List<O0O0_O__0Ooo> <<EMPTY_NAME>>;

		// Token: 0x04001B19 RID: 6937
		internal List<ControlHolder> <<EMPTY_NAME>>;

		// Token: 0x04001B1A RID: 6938
		private o00000oOoo_0 <<EMPTY_NAME>>;

		// Token: 0x04001B1B RID: 6939
		private string <<EMPTY_NAME>>;

		// Token: 0x04001B1C RID: 6940
		private string <<EMPTY_NAME>>;

		// Token: 0x04001B1D RID: 6941
		private OooOOo.O0o0O00 <<EMPTY_NAME>>;

		// Token: 0x04001B1E RID: 6942
		private static bool <<EMPTY_NAME>> = false;

		// Token: 0x04001B1F RID: 6943
		private int <<EMPTY_NAME>>;

		// Token: 0x02000401 RID: 1025
		private struct O__o0O_O0o__o
		{
			// Token: 0x06004217 RID: 16919 RVA: 0x001E6E4C File Offset: 0x001E504C
			internal O__o0O_O0o__o(int A_0, int A_1, int A_2)
			{
				this = default(o\u3002\u3002\u3002\u3002\u3000\u3002.O__o0O_O0o__o);
				this.oooOOO.o. = A_0;
				this.OO00oO_.__0oO. = A_1;
				this.O00oo.00. = A_2;
			}

			// Token: 0x04001B20 RID: 6944
			internal int <<EMPTY_NAME>>;

			// Token: 0x04001B21 RID: 6945
			internal int <<EMPTY_NAME>>;

			// Token: 0x04001B22 RID: 6946
			internal int <<EMPTY_NAME>>;
		}
	}
}
