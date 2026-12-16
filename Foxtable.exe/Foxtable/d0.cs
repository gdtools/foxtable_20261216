using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using C1.Win.C1FlexGrid;
using C1.Win.C1FlexGrid.Util.BaseControls;
using C1.Win.C1Input;
using Foxtable.My.Resources;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x020002EC RID: 748
	[DesignerGenerated]
	internal partial class d0 : Form
	{
		// Token: 0x060028F2 RID: 10482 RVA: 0x00126CB8 File Offset: 0x00124EB8
		[DebuggerNonUserCode]
		protected virtual void <<EMPTY_NAME>>(bool A_0)
		{
			try
			{
				if (A_0 && this.O.0o0oOoO. != null)
				{
					this.O.0o0oOoO..Dispose();
				}
			}
			finally
			{
				base.Dispose(A_0);
			}
		}

		// Token: 0x060028F3 RID: 10483 RVA: 0x00126CF8 File Offset: 0x00124EF8
		[DebuggerStepThrough]
		private void <<EMPTY_NAME>>()
		{
			ComponentResourceManager componentResourceManager = new ComponentResourceManager(typeof(d0));
			this.O.oO__oOo_Oo.(new C1Button());
			this.OO_oO._oO.(new C1FlexGrid());
			this.OO_oO._oO.(new C1Button());
			this.OO_oO._oO.(new C1TextBox());
			this.OO_oO._oO.(new Label());
			this.OO_oO._oO.(new C1ComboBox());
			((ISupportInitialize)this.OO_.o0o.()).BeginInit();
			base.SuspendLayout();
			this.O.oO__oOo_Oo.().Location = new Point(475, 468);
			this.O.oO__oOo_Oo.().Name = "btnCancel";
			this.O.oO__oOo_Oo.().Size = new Size(75, 23);
			this.O.oO__oOo_Oo.().TabIndex = 12;
			this.O.oO__oOo_Oo.().Text = "取消";
			this.O.oO__oOo_Oo.().UseVisualStyleBackColor = true;
			this.OO_.o0o.().AllowDragging = AllowDraggingEnum.None;
			this.OO_.o0o.().AllowEditing = false;
			this.OO_.o0o.().BorderStyle = C1.Win.C1FlexGrid.Util.BaseControls.BorderStyleEnum.XpThemes;
			this.OO_.o0o.().ColumnInfo = componentResourceManager.GetString("C1FlexGrid1.ColumnInfo");
			this.OO_.o0o.().ExtendLastCol = true;
			this.OO_.o0o.().FocusRect = FocusRectEnum.None;
			this.OO_.o0o.().Location = new Point(11, 37);
			this.OO_.o0o.().Name = "C1FlexGrid1";
			this.OO_.o0o.().Rows.Count = 2;
			this.OO_.o0o.().Rows.DefaultSize = 19;
			this.OO_.o0o.().SelectionMode = SelectionModeEnum.ListBox;
			this.OO_.o0o.().Size = new Size(538, 328);
			this.OO_.o0o.().StyleInfo = componentResourceManager.GetString("C1FlexGrid1.StyleInfo");
			this.OO_.o0o.().TabIndex = 7;
			this.OO_.o0o.().VisualStyle = C1.Win.C1FlexGrid.VisualStyle.System;
			this.OO_.o0o.().Location = new Point(394, 468);
			this.OO_.o0o.().Name = "btnOK";
			this.OO_.o0o.().Size = new Size(75, 23);
			this.OO_.o0o.().TabIndex = 13;
			this.OO_.o0o.().Text = "确定";
			this.OO_.o0o.().UseVisualStyleBackColor = true;
			this.OO_.o0o.().ForeColor = Color.Blue;
			this.OO_.o0o.().Location = new Point(12, 371);
			this.OO_.o0o.().Multiline = true;
			this.OO_.o0o.().Name = "TextBox1";
			this.OO_.o0o.().ScrollBars = ScrollBars.Vertical;
			this.OO_.o0o.().Size = new Size(538, 86);
			this.OO_.o0o.().TabIndex = 14;
			this.OO_.o0o.().AutoSize = true;
			this.OO_.o0o.().Location = new Point(9, 13);
			this.OO_.o0o.().Name = "Label1";
			this.OO_.o0o.().Size = new Size(53, 12);
			this.OO_.o0o.().TabIndex = 15;
			this.OO_.o0o.().Text = "FTP路径:";
			this.OO_.o0o.().Location = new Point(72, 10);
			this.OO_.o0o.().Name = "cmbFTPPath";
			this.OO_.o0o.().Size = new Size(477, 20);
			this.OO_.o0o.().TabIndex = 20;
			base.AutoScaleDimensions = new SizeF(6f, 12f);
			base.AutoScaleMode = AutoScaleMode.Font;
			base.ClientSize = new Size(561, 502);
			base.Controls.Add(this.OO_.o0o.());
			base.Controls.Add(this.OO_.o0o.());
			base.Controls.Add(this.OO_.o0o.());
			base.Controls.Add(this.OO_.o0o.());
			base.Controls.Add(this.O.oO__oOo_Oo.());
			base.Controls.Add(this.OO_.o0o.());
			base.FormBorderStyle = FormBorderStyle.FixedDialog;
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = "o..o.0..";
			base.ShowIcon = false;
			base.ShowInTaskbar = false;
			base.StartPosition = FormStartPosition.CenterScreen;
			this.Text = "选择目录";
			((ISupportInitialize)this.OO_.o0o.()).EndInit();
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		// Token: 0x060028F4 RID: 10484 RVA: 0x0012712E File Offset: 0x0012532E
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.OO_oO._oO.;
		}

		// Token: 0x060028F5 RID: 10485 RVA: 0x00127138 File Offset: 0x00125338
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.o.o__Oo.);
			C1Button oo_oO._oO. = this.OO_oO._oO.;
			if (oo_oO._oO. != null)
			{
				oo_oO._oO..Click -= value;
			}
			this.OO_oO._oO. = A_0;
			oo_oO._oO. = this.OO_oO._oO.;
			if (oo_oO._oO. != null)
			{
				oo_oO._oO..Click += value;
			}
		}

		// Token: 0x060028F6 RID: 10486 RVA: 0x0012717B File Offset: 0x0012537B
		[CompilerGenerated]
		internal virtual C1FlexGrid <<EMPTY_NAME>>()
		{
			return this.OO_oO._oO.;
		}

		// Token: 0x060028F7 RID: 10487 RVA: 0x00127184 File Offset: 0x00125384
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1FlexGrid A_0)
		{
			SortColEventHandler value = new SortColEventHandler(this.OOOo.___Oo.);
			EventHandler value2 = new EventHandler(this.o.__O__.);
			OwnerDrawCellEventHandler value3 = new OwnerDrawCellEventHandler(this.OOOo.___Oo.);
			C1FlexGrid oo_oO._oO. = this.OO_oO._oO.;
			if (oo_oO._oO. != null)
			{
				oo_oO._oO..AfterSort -= value;
				oo_oO._oO..DoubleClick -= value2;
				oo_oO._oO..OwnerDrawCell -= value3;
			}
			this.OO_oO._oO. = A_0;
			oo_oO._oO. = this.OO_oO._oO.;
			if (oo_oO._oO. != null)
			{
				oo_oO._oO..AfterSort += value;
				oo_oO._oO..DoubleClick += value2;
				oo_oO._oO..OwnerDrawCell += value3;
			}
		}

		// Token: 0x060028F8 RID: 10488 RVA: 0x001271FD File Offset: 0x001253FD
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.O_oOO.o00.;
		}

		// Token: 0x060028F9 RID: 10489 RVA: 0x00127208 File Offset: 0x00125408
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.o.ooO0O.);
			C1Button o_oOO.o00. = this.O_oOO.o00.;
			if (o_oOO.o00. != null)
			{
				o_oOO.o00..Click -= value;
			}
			this.O_oOO.o00. = A_0;
			o_oOO.o00. = this.O_oOO.o00.;
			if (o_oOO.o00. != null)
			{
				o_oOO.o00..Click += value;
			}
		}

		// Token: 0x060028FA RID: 10490 RVA: 0x0012724B File Offset: 0x0012544B
		[CompilerGenerated]
		internal virtual C1TextBox <<EMPTY_NAME>>()
		{
			return this.O.0o0oOoO.;
		}

		// Token: 0x060028FB RID: 10491 RVA: 0x00127253 File Offset: 0x00125453
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1TextBox A_0)
		{
			this.O.0o0oOoO. = A_0;
		}

		// Token: 0x060028FC RID: 10492 RVA: 0x0012725C File Offset: 0x0012545C
		[CompilerGenerated]
		internal virtual Label <<EMPTY_NAME>>()
		{
			return this.O.0o0oOoO.;
		}

		// Token: 0x060028FD RID: 10493 RVA: 0x00127264 File Offset: 0x00125464
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(Label A_0)
		{
			this.O.0o0oOoO. = A_0;
		}

		// Token: 0x060028FE RID: 10494 RVA: 0x0012726D File Offset: 0x0012546D
		[CompilerGenerated]
		internal virtual C1ComboBox <<EMPTY_NAME>>()
		{
			return this.OO_oO._oO.;
		}

		// Token: 0x060028FF RID: 10495 RVA: 0x00127278 File Offset: 0x00125478
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1ComboBox A_0)
		{
			KeyEventHandler value = new KeyEventHandler(this.O.O0_OO0oo.);
			KeyPressEventHandler value2 = new KeyPressEventHandler(this.O.O0_OO0oo.);
			EventHandler value3 = new EventHandler(this.oO.0O__0_.);
			EventHandler value4 = new EventHandler(this.OOOo.___Oo.);
			C1ComboBox oo_oO._oO. = this.OO_oO._oO.;
			if (oo_oO._oO. != null)
			{
				oo_oO._oO..KeyDown -= value;
				oo_oO._oO..KeyPress -= value2;
				oo_oO._oO..SelectedIndexChanged -= value3;
				oo_oO._oO..Enter -= value4;
			}
			this.OO_oO._oO. = A_0;
			oo_oO._oO. = this.OO_oO._oO.;
			if (oo_oO._oO. != null)
			{
				oo_oO._oO..KeyDown += value;
				oo_oO._oO..KeyPress += value2;
				oo_oO._oO..SelectedIndexChanged += value3;
				oo_oO._oO..Enter += value4;
			}
		}

		// Token: 0x06002900 RID: 10496 RVA: 0x00127318 File Offset: 0x00125518
		[CompilerGenerated]
		private virtual FTPClient <<EMPTY_NAME>>()
		{
			return this.O.0o0oOoO.;
		}

		// Token: 0x06002901 RID: 10497 RVA: 0x00127320 File Offset: 0x00125520
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		private virtual void <<EMPTY_NAME>>(FTPClient A_0)
		{
			FTPClient.oo00_0Oo0o0 a_ = new FTPClient.oo00_0Oo0o0(this.O.O0_OO0oo.);
			FTPClient.OO_ a_2 = new FTPClient.OO_(this.O.O0_OO0oo.);
			FTPClient.Oooo_000O a_3 = new FTPClient.Oooo_000O(this.O.O0_OO0oo.);
			FTPClient o.0o0oOoO. = this.O.0o0oOoO.;
			if (o.0o0oOoO. != null)
			{
				o.0o0oOoO..ServerConnected -= a_;
				o.0o0oOoO..ShowError -= a_2;
				o.0o0oOoO..ShowMessage -= a_3;
			}
			this.O.0o0oOoO. = A_0;
			o.0o0oOoO. = this.O.0o0oOoO.;
			if (o.0o0oOoO. != null)
			{
				o.0o0oOoO..ServerConnected += a_;
				o.0o0oOoO..ShowError += a_2;
				o.0o0oOoO..ShowMessage += a_3;
			}
		}

		// Token: 0x06002902 RID: 10498 RVA: 0x0012739C File Offset: 0x0012559C
		public d0(FTPClient A_0, string A_1 = "")
		{
			base.Activated += this.oo0OO0o_.ooO.;
			base.FormClosed += this.O.O0_OO0oo.;
			base.Load += this.OO.O0O.;
			this.O.0o0oOoO. = true;
			this.oOoo00O.0.();
			Main.O0.oOO00..O_00_ooO_o_.O.(base.Controls, "(default)");
			this.OO_oO._oO.(A_0);
			if (Operators.CompareString(A_1, "", true) > 0)
			{
				this.OO_.o0o.().ChangeDir(A_1);
			}
			this.OO_.o0o.().Styles.Focus.MergeWith(this.OO_.o0o.().Styles.Highlight);
			this.OO_.o0o.().Styles.EmptyArea.Border.Style = C1.Win.C1FlexGrid.BorderStyleEnum.None;
			this.OO_.o0o.().Styles.EmptyArea.BackColor = this.OO_.o0o.().Styles.Normal.BackColor;
			this.OO_.o0o.().DrawMode = DrawModeEnum.OwnerDraw;
			this.OO_.o0o.().Cols[1].Format = "yyyy-MM-dd HH:mm";
			this.OO_.o0o.().Value = this.OO_.o0o.().CurrentDir;
		}

		// Token: 0x06002903 RID: 10499 RVA: 0x001274D0 File Offset: 0x001256D0
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			if (!this.O.0o0oOoO.)
			{
				this.OO_.o0o.().SelectionMode = SelectionModeEnum.Row;
			}
		}

		// Token: 0x06002904 RID: 10500 RVA: 0x001274E6 File Offset: 0x001256E6
		private void <<EMPTY_NAME>>(object A_0, FormClosedEventArgs A_1)
		{
			this.OO_oO._oO.(null);
			Main.O0.oOO00..O.O_____00.(base.Controls);
		}

		// Token: 0x06002905 RID: 10501 RVA: 0x001274FF File Offset: 0x001256FF
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			this.O.oO__oOo_Oo.();
		}

		// Token: 0x06002906 RID: 10502 RVA: 0x00127508 File Offset: 0x00125708
		private void <<EMPTY_NAME>>()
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
				if (!this.OO_.o0o.().OO.oo_O_OO..ContainsKey(this.OO_.o0o.().CurrentDir))
				{
					goto IL_46;
				}
				IL_26:
				num2 = 3;
				List<string> a_ = this.OO_.o0o.().OO.oo_O_OO.[this.OO_.o0o.().CurrentDir];
				goto IL_59;
				IL_46:
				num2 = 5;
				a_ = this.OO_.o0o.().GetDetailList("");
				IL_59:
				num2 = 6;
				FTPBeforeListDetailsEventArgs ftpbeforeListDetailsEventArgs = new FTPBeforeListDetailsEventArgs(this.OO_.o0o.().CurrentDir, a_, this.OO_.o0o.().FTPName);
				IL_79:
				num2 = 7;
				O00O0_oo_.OOoo0_00.O0o_O.(O00O0_oo_.O___.O_0OoO., "BeforeListDetails", new object[]
				{
					ftpbeforeListDetailsEventArgs
				}, true, "FTP", false);
				IL_9D:
				num2 = 8;
				string[] array = ftpbeforeListDetailsEventArgs.RemovedItems;
				IL_A8:
				num2 = 9;
				this.OO_.o0o.().Rows.Count = 1;
				IL_BC:
				num2 = 10;
				this.OO_.o0o.().BeginUpdate();
				IL_CA:
				num2 = 11;
				List<string[]>.Enumerator enumerator = ftpbeforeListDetailsEventArgs.Infos.GetEnumerator();
				while (enumerator.MoveNext())
				{
					string[] array2 = enumerator.Current;
					IL_E9:
					num2 = 12;
					if (Operators.CompareString(array2[2], "D", true) == 0)
					{
						IL_FD:
						num2 = 14;
						if (Array.BinarySearch<string>(array, array2[0]) < 0)
						{
							IL_10E:
							num2 = 16;
							this.OO_.o0o.().AddItem(string.Concat(new string[]
							{
								array2[0],
								"\t",
								array2[1],
								"\t \t",
								Conversions.ToString(1)
							}));
							IL_14F:
							num2 = 17;
							this.OO_.o0o.().SetCellImage(this.OO_.o0o.().Rows.Count - 1, 0, a.ooO_O_._.().ToBitmap());
						}
					}
					IL_17A:
					num2 = 18;
				}
				IL_189:
				num2 = 19;
				((IDisposable)enumerator).Dispose();
				IL_199:
				num2 = 20;
				if (Operators.CompareString(this.OO_.o0o.().CurrentDir, "/", true) == 0)
				{
					goto IL_22C;
				}
				IL_1B4:
				num2 = 21;
				this.OO_.o0o.().AddItem("..", 1);
				IL_1C9:
				num2 = 22;
				this.OO_.o0o.().SetData(1, 3, 0);
				IL_1E0:
				num2 = 23;
				this.OO_.o0o.().SetCellImage(1, 0, a.o_O_O.O.().ToBitmap());
				IL_1FA:
				num2 = 24;
				if (this.OO_.o0o.().Rows.Count <= 2)
				{
					goto IL_25C;
				}
				IL_210:
				num2 = 25;
				this.OO_.o0o.().Rows[2].Selected = true;
				goto IL_25C;
				IL_22C:
				num2 = 27;
				if (this.OO_.o0o.().Rows.Count <= 1)
				{
					goto IL_25C;
				}
				IL_242:
				num2 = 28;
				this.OO_.o0o.().Rows[1].Selected = true;
				IL_25C:
				num2 = 29;
				this.OO_.o0o.().EndUpdate();
				IL_26A:
				goto IL_334;
				IL_26F:
				int num3 = num4 + 1;
				num4 = 0;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num3);
				IL_2F5:
				goto IL_329;
				IL_2F7:
				num4 = num2;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num);
				IL_307:;
			}
			catch when (endfilter(obj is Exception & num != 0 & num4 == 0))
			{
				Exception ex = (Exception)obj2;
				goto IL_2F7;
			}
			IL_329:
			throw ProjectData.CreateProjectError(-2146828237);
			IL_334:
			if (num4 != 0)
			{
				ProjectData.ClearProjectError();
			}
		}

		// Token: 0x06002907 RID: 10503 RVA: 0x00127870 File Offset: 0x00125A70
		private void <<EMPTY_NAME>>(object A_0, SortColEventArgs A_1)
		{
			if (this.OO_.o0o.().Row > 0)
			{
				this.OO_.o0o.().Sort(SortFlags.Ascending, 3);
				this.OO_.o0o.().ShowCell(this.OO_.o0o.().Row, this.OO_.o0o.().Col);
			}
		}

		// Token: 0x06002908 RID: 10504 RVA: 0x001278B0 File Offset: 0x00125AB0
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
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
				if (this.OO_.o0o.().Row <= 0)
				{
					goto IL_1FB;
				}
				IL_1A:
				num2 = 3;
				if (Operators.CompareString(this.OO_.o0o.()[this.OO_.o0o.().Row, 3].ToString(), "1", true) != 0)
				{
					goto IL_CE;
				}
				IL_48:
				num2 = 4;
				string text = this.OO_.o0o.()[this.OO_.o0o.().Row, 0].ToString();
				IL_67:
				num2 = 5;
				if (!this.OOOo.___Oo.(this.OO_.o0o.().CurrentDir.TrimEnd(new char[]
				{
					'/'
				}) + "/" + text))
				{
					goto IL_1FB;
				}
				IL_9A:
				num2 = 7;
				this.OO_.o0o.().ChangeDir(text);
				IL_A8:
				num2 = 8;
				this.O.oO__oOo_Oo.();
				IL_B0:
				num2 = 9;
				this.OO_.o0o.().Value = this.OO_.o0o.().CurrentDir;
				goto IL_1FB;
				IL_CE:
				num2 = 11;
				if (Operators.CompareString(this.OO_.o0o.()[this.OO_.o0o.().Row, 3].ToString(), "0", true) != 0)
				{
					goto IL_1FB;
				}
				IL_FD:
				num2 = 12;
				string text2 = this.OO_.o0o.().CurrentDir;
				IL_10D:
				num2 = 13;
				string[] array = text2.Split(new char[]
				{
					'/'
				}, StringSplitOptions.RemoveEmptyEntries);
				IL_125:
				num2 = 14;
				if (array.Length <= 0)
				{
					goto IL_1D9;
				}
				IL_132:
				num2 = 15;
				text2 = text2.Substring(0, text2.LastIndexOf("/") + 1);
				IL_14D:
				num2 = 16;
				if (Operators.CompareString(this.OO_.o0o.().RootDir, "", true) <= 0)
				{
					goto IL_1B1;
				}
				IL_169:
				num2 = 17;
				if (text2.Length >= this.OO_.o0o.().RootDir.Length || !this.OO_.o0o.().RootDir.StartsWith(text2))
				{
					goto IL_1B1;
				}
				IL_199:
				num2 = 18;
				MessageBox.Show("您无权访问上级目录！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
				goto IL_1FB;
				IL_1B1:
				num2 = 20;
				if (!this.OOOo.___Oo.(text2))
				{
					goto IL_1FB;
				}
				IL_1BE:
				num2 = 22;
				this.OO_.o0o.().ChangeDir(text2);
				IL_1CE:
				num2 = 23;
				this.O.oO__oOo_Oo.();
				goto IL_1E2;
				IL_1D9:
				num2 = 25;
				this.O.oO__oOo_Oo.();
				IL_1E2:
				num2 = 26;
				this.OO_.o0o.().Value = this.OO_.o0o.().CurrentDir;
				IL_1FB:
				goto IL_2B9;
				IL_200:
				int num3 = num4 + 1;
				num4 = 0;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num3);
				IL_27A:
				goto IL_2AE;
				IL_27C:
				num4 = num2;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num);
				IL_28C:;
			}
			catch when (endfilter(obj is Exception & num != 0 & num4 == 0))
			{
				Exception ex = (Exception)obj2;
				goto IL_27C;
			}
			IL_2AE:
			throw ProjectData.CreateProjectError(-2146828237);
			IL_2B9:
			if (num4 != 0)
			{
				ProjectData.ClearProjectError();
			}
		}

		// Token: 0x06002909 RID: 10505 RVA: 0x00127B9C File Offset: 0x00125D9C
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			this.O.0o0oOoO. = this.OO_.o0o.().Text;
			base.DialogResult = DialogResult.OK;
		}

		// Token: 0x0600290A RID: 10506 RVA: 0x00127BB6 File Offset: 0x00125DB6
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			base.DialogResult = DialogResult.Cancel;
		}

		// Token: 0x0600290B RID: 10507 RVA: 0x00127BBF File Offset: 0x00125DBF
		private void <<EMPTY_NAME>>()
		{
			this.O.oO__oOo_Oo.();
		}

		// Token: 0x0600290C RID: 10508 RVA: 0x00127BC8 File Offset: 0x00125DC8
		private void <<EMPTY_NAME>>(string A_0, string A_1)
		{
			this.OO_.o0o.().AppendText(string.Concat(new string[]
			{
				"[",
				Strings.Format(DateTime.Now, "HH:mm:ss"),
				"] ",
				A_0,
				",服务器返回信息:",
				A_1
			}));
			this.OO_.o0o.().AppendText("\r\n");
		}

		// Token: 0x0600290D RID: 10509 RVA: 0x00127C34 File Offset: 0x00125E34
		private void <<EMPTY_NAME>>(string A_0)
		{
			if (base.Visible)
			{
				this.OO_.o0o.().AppendText("[" + Strings.Format(DateTime.Now, "HH:mm:ss") + "] " + A_0);
				this.OO_.o0o.().AppendText("\r\n");
			}
		}

		// Token: 0x0600290E RID: 10510 RVA: 0x00127C88 File Offset: 0x00125E88
		private void <<EMPTY_NAME>>(object A_0, OwnerDrawCellEventArgs A_1)
		{
			if (A_1.Row > 0 && A_1.Col == 2)
			{
				string text = A_1.Text;
				if (Operators.CompareString(text, "", true) > 0 && Versioned.IsNumeric(text))
				{
					long num = Conversions.ToLong(text);
					if (num == 0L)
					{
						A_1.Text = "0 KB";
						return;
					}
					if (num <= 1024L)
					{
						A_1.Text = "1 KB";
						return;
					}
					A_1.Text = Strings.Format((int)Math.Round((double)num / 1024.0), "#,##0") + " KB";
				}
			}
		}

		// Token: 0x0600290F RID: 10511 RVA: 0x00127D24 File Offset: 0x00125F24
		private void <<EMPTY_NAME>>(object A_0, KeyEventArgs A_1)
		{
			A_1.Handled = true;
		}

		// Token: 0x06002910 RID: 10512 RVA: 0x00127D2D File Offset: 0x00125F2D
		private void <<EMPTY_NAME>>(object A_0, KeyPressEventArgs A_1)
		{
			A_1.Handled = true;
		}

		// Token: 0x06002911 RID: 10513 RVA: 0x00127D38 File Offset: 0x00125F38
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			this.OO_.o0o.().Focus();
			string text = this.OO_.o0o.().SelectedItem.ToString();
			if (Operators.CompareString(this.OO_.o0o.().CurrentDir.Trim(new char[]
			{
				'/'
			}), text.Trim(new char[]
			{
				'/'
			}), true) != 0)
			{
				if (Operators.CompareString(this.OO_.o0o.().RootDir, "", true) > 0 && text.Length < this.OO_.o0o.().RootDir.Length && this.OO_.o0o.().RootDir.StartsWith(text))
				{
					this.OO_.o0o.().SelectedItem = this.OO_.o0o.().CurrentDir + "/";
					MessageBox.Show("您无权访问此目录！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
					return;
				}
				if (this.OOOo.___Oo.(text))
				{
					this.OO_.o0o.().ChangeDir(text);
					this.O.oO__oOo_Oo.();
				}
			}
		}

		// Token: 0x06002912 RID: 10514 RVA: 0x00127E2C File Offset: 0x0012602C
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			string[] array = this.OO_.o0o.().Text.Split(new char[]
			{
				'/'
			}, StringSplitOptions.RemoveEmptyEntries);
			this.OO_.o0o.().Items.Clear();
			this.OO_.o0o.().Items.Add("/");
			string text = "/";
			foreach (string str in array)
			{
				text = text + str + "/";
				this.OO_.o0o.().Items.Add(text);
			}
		}

		// Token: 0x06002913 RID: 10515 RVA: 0x00127EB4 File Offset: 0x001260B4
		private bool <<EMPTY_NAME>>(string A_0)
		{
			FTPFolderEventArgs ftpfolderEventArgs = new FTPFolderEventArgs(A_0, this.OO_.o0o.().FTPName);
			O00O0_oo_.OOoo0_00.O0o_O.(O00O0_oo_.O___.O_0OoO., "BeforeEnterFolder", new object[]
			{
				ftpfolderEventArgs
			}, true, "FTP", false);
			return !ftpfolderEventArgs.Cancel;
		}

		// Token: 0x040010ED RID: 4333
		private IContainer <<EMPTY_NAME>>;

		// Token: 0x040010EE RID: 4334
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x040010EF RID: 4335
		[CompilerGenerated]
		private C1FlexGrid <<EMPTY_NAME>>;

		// Token: 0x040010F0 RID: 4336
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x040010F1 RID: 4337
		[CompilerGenerated]
		private C1TextBox <<EMPTY_NAME>>;

		// Token: 0x040010F2 RID: 4338
		[CompilerGenerated]
		private Label <<EMPTY_NAME>>;

		// Token: 0x040010F3 RID: 4339
		[CompilerGenerated]
		private C1ComboBox <<EMPTY_NAME>>;

		// Token: 0x040010F4 RID: 4340
		[CompilerGenerated]
		private FTPClient <<EMPTY_NAME>>;

		// Token: 0x040010F5 RID: 4341
		internal string <<EMPTY_NAME>>;

		// Token: 0x040010F6 RID: 4342
		internal bool <<EMPTY_NAME>>;
	}
}
