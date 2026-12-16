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
	// Token: 0x020002DD RID: 733
	[DesignerGenerated]
	internal partial class d0 : Form
	{
		// Token: 0x060026D3 RID: 9939 RVA: 0x00107814 File Offset: 0x00105A14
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

		// Token: 0x060026D4 RID: 9940 RVA: 0x00107854 File Offset: 0x00105A54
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

		// Token: 0x060026D5 RID: 9941 RVA: 0x00107C8A File Offset: 0x00105E8A
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.OO_oO._oO.;
		}

		// Token: 0x060026D6 RID: 9942 RVA: 0x00107C94 File Offset: 0x00105E94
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

		// Token: 0x060026D7 RID: 9943 RVA: 0x00107CD7 File Offset: 0x00105ED7
		[CompilerGenerated]
		internal virtual C1FlexGrid <<EMPTY_NAME>>()
		{
			return this.OO_oO._oO.;
		}

		// Token: 0x060026D8 RID: 9944 RVA: 0x00107CE0 File Offset: 0x00105EE0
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

		// Token: 0x060026D9 RID: 9945 RVA: 0x00107D59 File Offset: 0x00105F59
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.O_oOO.o00.;
		}

		// Token: 0x060026DA RID: 9946 RVA: 0x00107D64 File Offset: 0x00105F64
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

		// Token: 0x060026DB RID: 9947 RVA: 0x00107DA7 File Offset: 0x00105FA7
		[CompilerGenerated]
		internal virtual C1TextBox <<EMPTY_NAME>>()
		{
			return this.O.0o0oOoO.;
		}

		// Token: 0x060026DC RID: 9948 RVA: 0x00107DAF File Offset: 0x00105FAF
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1TextBox A_0)
		{
			this.O.0o0oOoO. = A_0;
		}

		// Token: 0x060026DD RID: 9949 RVA: 0x00107DB8 File Offset: 0x00105FB8
		[CompilerGenerated]
		internal virtual Label <<EMPTY_NAME>>()
		{
			return this.O.0o0oOoO.;
		}

		// Token: 0x060026DE RID: 9950 RVA: 0x00107DC0 File Offset: 0x00105FC0
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(Label A_0)
		{
			this.O.0o0oOoO. = A_0;
		}

		// Token: 0x060026DF RID: 9951 RVA: 0x00107DC9 File Offset: 0x00105FC9
		[CompilerGenerated]
		internal virtual C1ComboBox <<EMPTY_NAME>>()
		{
			return this.OO_oO._oO.;
		}

		// Token: 0x060026E0 RID: 9952 RVA: 0x00107DD4 File Offset: 0x00105FD4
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

		// Token: 0x060026E1 RID: 9953 RVA: 0x00107E74 File Offset: 0x00106074
		[CompilerGenerated]
		private virtual FTPClient <<EMPTY_NAME>>()
		{
			return this.O.0o0oOoO.;
		}

		// Token: 0x060026E2 RID: 9954 RVA: 0x00107E7C File Offset: 0x0010607C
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

		// Token: 0x060026E3 RID: 9955 RVA: 0x00107EF8 File Offset: 0x001060F8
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

		// Token: 0x060026E4 RID: 9956 RVA: 0x0010802C File Offset: 0x0010622C
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			if (!this.O.0o0oOoO.)
			{
				this.OO_.o0o.().SelectionMode = SelectionModeEnum.Row;
			}
		}

		// Token: 0x060026E5 RID: 9957 RVA: 0x00108042 File Offset: 0x00106242
		private void <<EMPTY_NAME>>(object A_0, FormClosedEventArgs A_1)
		{
			this.OO_oO._oO.(null);
			Main.O0.oOO00..O.O_____00.(base.Controls);
		}

		// Token: 0x060026E6 RID: 9958 RVA: 0x0010805B File Offset: 0x0010625B
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			this.O.oO__oOo_Oo.();
		}

		// Token: 0x060026E7 RID: 9959 RVA: 0x00108064 File Offset: 0x00106264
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

		// Token: 0x060026E8 RID: 9960 RVA: 0x001083CC File Offset: 0x001065CC
		private void <<EMPTY_NAME>>(object A_0, SortColEventArgs A_1)
		{
			if (this.OO_.o0o.().Row > 0)
			{
				this.OO_.o0o.().Sort(SortFlags.Ascending, 3);
				this.OO_.o0o.().ShowCell(this.OO_.o0o.().Row, this.OO_.o0o.().Col);
			}
		}

		// Token: 0x060026E9 RID: 9961 RVA: 0x0010840C File Offset: 0x0010660C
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

		// Token: 0x060026EA RID: 9962 RVA: 0x001086F8 File Offset: 0x001068F8
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			this.O.0o0oOoO. = this.OO_.o0o.().Text;
			base.DialogResult = DialogResult.OK;
		}

		// Token: 0x060026EB RID: 9963 RVA: 0x00108712 File Offset: 0x00106912
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			base.DialogResult = DialogResult.Cancel;
		}

		// Token: 0x060026EC RID: 9964 RVA: 0x0010871B File Offset: 0x0010691B
		private void <<EMPTY_NAME>>()
		{
			this.O.oO__oOo_Oo.();
		}

		// Token: 0x060026ED RID: 9965 RVA: 0x00108724 File Offset: 0x00106924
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

		// Token: 0x060026EE RID: 9966 RVA: 0x00108790 File Offset: 0x00106990
		private void <<EMPTY_NAME>>(string A_0)
		{
			if (base.Visible)
			{
				this.OO_.o0o.().AppendText("[" + Strings.Format(DateTime.Now, "HH:mm:ss") + "] " + A_0);
				this.OO_.o0o.().AppendText("\r\n");
			}
		}

		// Token: 0x060026EF RID: 9967 RVA: 0x001087E4 File Offset: 0x001069E4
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

		// Token: 0x060026F0 RID: 9968 RVA: 0x00108880 File Offset: 0x00106A80
		private void <<EMPTY_NAME>>(object A_0, KeyEventArgs A_1)
		{
			A_1.Handled = true;
		}

		// Token: 0x060026F1 RID: 9969 RVA: 0x00108889 File Offset: 0x00106A89
		private void <<EMPTY_NAME>>(object A_0, KeyPressEventArgs A_1)
		{
			A_1.Handled = true;
		}

		// Token: 0x060026F2 RID: 9970 RVA: 0x00108894 File Offset: 0x00106A94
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

		// Token: 0x060026F3 RID: 9971 RVA: 0x00108988 File Offset: 0x00106B88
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

		// Token: 0x060026F4 RID: 9972 RVA: 0x00108A10 File Offset: 0x00106C10
		private bool <<EMPTY_NAME>>(string A_0)
		{
			FTPFolderEventArgs ftpfolderEventArgs = new FTPFolderEventArgs(A_0, this.OO_.o0o.().FTPName);
			O00O0_oo_.OOoo0_00.O0o_O.(O00O0_oo_.O___.O_0OoO., "BeforeEnterFolder", new object[]
			{
				ftpfolderEventArgs
			}, true, "FTP", false);
			return !ftpfolderEventArgs.Cancel;
		}

		// Token: 0x0400101D RID: 4125
		private IContainer <<EMPTY_NAME>>;

		// Token: 0x0400101E RID: 4126
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x0400101F RID: 4127
		[CompilerGenerated]
		private C1FlexGrid <<EMPTY_NAME>>;

		// Token: 0x04001020 RID: 4128
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x04001021 RID: 4129
		[CompilerGenerated]
		private C1TextBox <<EMPTY_NAME>>;

		// Token: 0x04001022 RID: 4130
		[CompilerGenerated]
		private Label <<EMPTY_NAME>>;

		// Token: 0x04001023 RID: 4131
		[CompilerGenerated]
		private C1ComboBox <<EMPTY_NAME>>;

		// Token: 0x04001024 RID: 4132
		[CompilerGenerated]
		private FTPClient <<EMPTY_NAME>>;

		// Token: 0x04001025 RID: 4133
		internal string <<EMPTY_NAME>>;

		// Token: 0x04001026 RID: 4134
		internal bool <<EMPTY_NAME>>;
	}
}
