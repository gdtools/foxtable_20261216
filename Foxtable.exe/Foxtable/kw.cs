using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.OleDb;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using C1.Win.C1FlexGrid;
using C1.Win.C1FlexGrid.Util.BaseControls;
using C1.Win.C1Input;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x020002B6 RID: 694
	[DesignerGenerated]
	[EditorBrowsable(EditorBrowsableState.Never)]
	internal partial class kw : Form
	{
		// Token: 0x06002601 RID: 9729 RVA: 0x00118850 File Offset: 0x00116A50
		[DebuggerNonUserCode]
		protected virtual void <<EMPTY_NAME>>(bool A_0)
		{
			try
			{
				if (A_0 && this.ooO0.0O. != null)
				{
					this.ooO0.0O..Dispose();
				}
			}
			finally
			{
				base.Dispose(A_0);
			}
		}

		// Token: 0x06002602 RID: 9730 RVA: 0x00118890 File Offset: 0x00116A90
		[DebuggerStepThrough]
		private void <<EMPTY_NAME>>()
		{
			ComponentResourceManager componentResourceManager = new ComponentResourceManager(typeof(kw));
			this.O0_.o_o_0oOo__.(new C1FlexGrid());
			this.O0_.o_o_0oOo__.(new C1Button());
			this.O_O_o0_o__o.o.(new C1Button());
			this.oo0.O0o_O_.(new Label());
			this.O_O.OO0OO.(new C1TextBox());
			this.O0_.o_o_0oOo__.(new Label());
			this.O_O.OO0OO.(new C1NumericEdit());
			this.O0_.o_o_0oOo__.(new C1CheckBox());
			this.Oo0.o00_000O_O.(new C1CheckBox());
			this.O_O_o0_o__o.o.(new Label());
			this.O0_.o_o_0oOo__.(new ComboBox());
			((ISupportInitialize)this.OO00oo.o_.()).BeginInit();
			((ISupportInitialize)this.OOOoo_0_O.0Oo.()).BeginInit();
			((ISupportInitialize)this.OO00oo.o_.()).BeginInit();
			((ISupportInitialize)this.O0_.o_o_0oOo__.()).BeginInit();
			((ISupportInitialize)this.OO00oo.o_.()).BeginInit();
			((ISupportInitialize)this.OOOoo_0_O.0Oo.()).BeginInit();
			((ISupportInitialize)this.OO00oo.o_.()).BeginInit();
			base.SuspendLayout();
			this.OO00oo.o_.().AllowSorting = AllowSortingEnum.None;
			this.OO00oo.o_.().BorderStyle = C1.Win.C1FlexGrid.Util.BaseControls.BorderStyleEnum.FixedSingle;
			this.OO00oo.o_.().ColumnInfo = componentResourceManager.GetString("C1FlexGrid1.ColumnInfo");
			this.OO00oo.o_.().ExtendLastCol = true;
			this.OO00oo.o_.().FocusRect = FocusRectEnum.None;
			this.OO00oo.o_.().Font = new Font("宋体", 9f);
			this.OO00oo.o_.().Location = new Point(12, 73);
			this.OO00oo.o_.().Name = "C1FlexGrid1";
			this.OO00oo.o_.().Rows.Count = 1;
			this.OO00oo.o_.().Rows.DefaultSize = 21;
			this.OO00oo.o_.().SelectionMode = SelectionModeEnum.Row;
			this.OO00oo.o_.().Size = new Size(494, 290);
			this.OO00oo.o_.().StyleInfo = componentResourceManager.GetString("C1FlexGrid1.StyleInfo");
			this.OO00oo.o_.().TabIndex = 1;
			this.OOOoo_0_O.0Oo.().Location = new Point(181, 447);
			this.OOOoo_0_O.0Oo.().Name = "Button1";
			this.OOOoo_0_O.0Oo.().Size = new Size(75, 23);
			this.OOOoo_0_O.0Oo.().TabIndex = 2;
			this.OOOoo_0_O.0Oo.().Text = "确定";
			this.OOOoo_0_O.0Oo.().UseVisualStyleBackColor = true;
			this.OO00oo.o_.().Location = new Point(262, 447);
			this.OO00oo.o_.().Name = "Button2";
			this.OO00oo.o_.().Size = new Size(75, 23);
			this.OO00oo.o_.().TabIndex = 3;
			this.OO00oo.o_.().Text = "取消";
			this.OO00oo.o_.().UseVisualStyleBackColor = true;
			this.OO00oo.o_.().AutoSize = true;
			this.OO00oo.o_.().Location = new Point(12, 12);
			this.OO00oo.o_.().Name = "Label1";
			this.OO00oo.o_.().Size = new Size(155, 12);
			this.OO00oo.o_.().TabIndex = 8;
			this.OO00oo.o_.().Text = "请选择用于生成加载树的列:";
			this.O0_.o_o_0oOo__.().Location = new Point(12, 33);
			this.O0_.o_o_0oOo__.().Name = "TextBox1";
			this.O0_.o_o_0oOo__.().ReadOnly = true;
			this.O0_.o_o_0oOo__.().Size = new Size(494, 19);
			this.O0_.o_o_0oOo__.().TabIndex = 7;
			this.O0_.o_o_0oOo__.().Tag = null;
			this.OOOoo_0_O.0Oo.().AutoSize = true;
			this.OOOoo_0_O.0Oo.().Location = new Point(12, 378);
			this.OOOoo_0_O.0Oo.().Name = "Label2";
			this.OOOoo_0_O.0Oo.().Size = new Size(83, 12);
			this.OOOoo_0_O.0Oo.().TabIndex = 9;
			this.OOOoo_0_O.0Oo.().Text = "每页加载行数:";
			this.OO00oo.o_.().ImagePadding = new Padding(0);
			this.OO00oo.o_.().Location = new Point(101, 376);
			this.OO00oo.o_.().Name = "NumericUpDown1";
			this.OO00oo.o_.().Size = new Size(84, 19);
			this.OO00oo.o_.().TabIndex = 10;
			this.OO00oo.o_.().Tag = null;
			C1TextBox c1TextBox = this.OO00oo.o_.();
			int[] array = new int[4];
			array[0] = 10000;
			c1TextBox.Value = new decimal(array);
			this.OO00oo.o_.().VisibleButtons = DropDownControlButtonFlags.UpDown;
			this.OOOoo_0_O.0Oo.().AutoSize = true;
			this.OOOoo_0_O.0Oo.().BorderStyle = BorderStyle.None;
			this.OOOoo_0_O.0Oo.().Location = new Point(384, 408);
			this.OOOoo_0_O.0Oo.().Name = "chkAutoOpen";
			this.OOOoo_0_O.0Oo.().Size = new Size(108, 16);
			this.OOOoo_0_O.0Oo.().TabIndex = 11;
			this.OOOoo_0_O.0Oo.().Text = "自动显示加载树";
			this.OOOoo_0_O.0Oo.().UseVisualStyleBackColor = true;
			this.OOOoo_0_O.0Oo.().Value = null;
			this.OO00oo.o_.().AutoSize = true;
			this.OO00oo.o_.().BorderStyle = BorderStyle.None;
			this.OO00oo.o_.().Location = new Point(384, 377);
			this.OO00oo.o_.().Name = "LoadReverse";
			this.OO00oo.o_.().Size = new Size(72, 16);
			this.OO00oo.o_.().TabIndex = 12;
			this.OO00oo.o_.().Text = "降序加载";
			this.OO00oo.o_.().UseVisualStyleBackColor = true;
			this.OO00oo.o_.().Value = null;
			this.o_O.__ooooO0.().AutoSize = true;
			this.o_O.__ooooO0.().Location = new Point(12, 410);
			this.o_O.__ooooO0.().Name = "Label3";
			this.o_O.__ooooO0.().Size = new Size(83, 12);
			this.o_O.__ooooO0.().TabIndex = 13;
			this.o_O.__ooooO0.().Text = "分页加载依据:";
			this.OO00oo.o_.().DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.OO00oo.o_.().FormattingEnabled = true;
			this.OO00oo.o_.().Location = new Point(101, 407);
			this.OO00oo.o_.().Name = "cmbPageOver";
			this.OO00oo.o_.().Size = new Size(196, 20);
			this.OO00oo.o_.().TabIndex = 14;
			base.AutoScaleDimensions = new SizeF(6f, 12f);
			base.AutoScaleMode = AutoScaleMode.Font;
			base.ClientSize = new Size(518, 484);
			base.Controls.Add(this.OO00oo.o_.());
			base.Controls.Add(this.o_O.__ooooO0.());
			base.Controls.Add(this.OO00oo.o_.());
			base.Controls.Add(this.OOOoo_0_O.0Oo.());
			base.Controls.Add(this.OO00oo.o_.());
			base.Controls.Add(this.OOOoo_0_O.0Oo.());
			base.Controls.Add(this.OO00oo.o_.());
			base.Controls.Add(this.O0_.o_o_0oOo__.());
			base.Controls.Add(this.OO00oo.o_.());
			base.Controls.Add(this.OOOoo_0_O.0Oo.());
			base.Controls.Add(this.OO00oo.o_.());
			base.FormBorderStyle = FormBorderStyle.FixedDialog;
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = "oO.....00";
			base.ShowIcon = false;
			base.ShowInTaskbar = false;
			this.Text = "加载树";
			((ISupportInitialize)this.OO00oo.o_.()).EndInit();
			((ISupportInitialize)this.OOOoo_0_O.0Oo.()).EndInit();
			((ISupportInitialize)this.OO00oo.o_.()).EndInit();
			((ISupportInitialize)this.O0_.o_o_0oOo__.()).EndInit();
			((ISupportInitialize)this.OO00oo.o_.()).EndInit();
			((ISupportInitialize)this.OOOoo_0_O.0Oo.()).EndInit();
			((ISupportInitialize)this.OO00oo.o_.()).EndInit();
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		// Token: 0x06002603 RID: 9731 RVA: 0x0011904A File Offset: 0x0011724A
		[CompilerGenerated]
		internal virtual C1FlexGrid <<EMPTY_NAME>>()
		{
			return this.O_O.OO0OO.;
		}

		// Token: 0x06002604 RID: 9732 RVA: 0x00119054 File Offset: 0x00117254
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1FlexGrid A_0)
		{
			RowColEventHandler value = new RowColEventHandler(this.Oo.00o.);
			RowColEventHandler value2 = new RowColEventHandler(this.oo__O.0.);
			C1FlexGrid o_O.OO0OO. = this.O_O.OO0OO.;
			if (o_O.OO0OO. != null)
			{
				o_O.OO0OO..AfterEdit -= value;
				o_O.OO0OO..BeforeEdit -= value2;
			}
			this.O_O.OO0OO. = A_0;
			o_O.OO0OO. = this.O_O.OO0OO.;
			if (o_O.OO0OO. != null)
			{
				o_O.OO0OO..AfterEdit += value;
				o_O.OO0OO..BeforeEdit += value2;
			}
		}

		// Token: 0x06002605 RID: 9733 RVA: 0x001190B2 File Offset: 0x001172B2
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.O_O.OO0OO.;
		}

		// Token: 0x06002606 RID: 9734 RVA: 0x001190BC File Offset: 0x001172BC
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.Oo0o0000.0.);
			C1Button o_O.OO0OO. = this.O_O.OO0OO.;
			if (o_O.OO0OO. != null)
			{
				o_O.OO0OO..Click -= value;
			}
			this.O_O.OO0OO. = A_0;
			o_O.OO0OO. = this.O_O.OO0OO.;
			if (o_O.OO0OO. != null)
			{
				o_O.OO0OO..Click += value;
			}
		}

		// Token: 0x06002607 RID: 9735 RVA: 0x001190FF File Offset: 0x001172FF
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.Oo0.o00_000O_O.;
		}

		// Token: 0x06002608 RID: 9736 RVA: 0x00119108 File Offset: 0x00117308
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.O00o_oooO_._0.);
			C1Button oo0.o00_000O_O. = this.Oo0.o00_000O_O.;
			if (oo0.o00_000O_O. != null)
			{
				oo0.o00_000O_O..Click -= value;
			}
			this.Oo0.o00_000O_O. = A_0;
			oo0.o00_000O_O. = this.Oo0.o00_000O_O.;
			if (oo0.o00_000O_O. != null)
			{
				oo0.o00_000O_O..Click += value;
			}
		}

		// Token: 0x06002609 RID: 9737 RVA: 0x0011914B File Offset: 0x0011734B
		[CompilerGenerated]
		internal virtual Label <<EMPTY_NAME>>()
		{
			return this.O_O.OO0OO.;
		}

		// Token: 0x0600260A RID: 9738 RVA: 0x00119153 File Offset: 0x00117353
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(Label A_0)
		{
			this.O_O.OO0OO. = A_0;
		}

		// Token: 0x0600260B RID: 9739 RVA: 0x0011915C File Offset: 0x0011735C
		[CompilerGenerated]
		internal virtual C1TextBox <<EMPTY_NAME>>()
		{
			return this.ooO0.0O.;
		}

		// Token: 0x0600260C RID: 9740 RVA: 0x00119164 File Offset: 0x00117364
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1TextBox A_0)
		{
			this.ooO0.0O. = A_0;
		}

		// Token: 0x0600260D RID: 9741 RVA: 0x0011916D File Offset: 0x0011736D
		[CompilerGenerated]
		internal virtual Label <<EMPTY_NAME>>()
		{
			return this.Oo0.o00_000O_O.;
		}

		// Token: 0x0600260E RID: 9742 RVA: 0x00119175 File Offset: 0x00117375
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(Label A_0)
		{
			this.Oo0.o00_000O_O. = A_0;
		}

		// Token: 0x0600260F RID: 9743 RVA: 0x0011917E File Offset: 0x0011737E
		[CompilerGenerated]
		internal virtual C1NumericEdit <<EMPTY_NAME>>()
		{
			return this.ooO0.0O.;
		}

		// Token: 0x06002610 RID: 9744 RVA: 0x00119186 File Offset: 0x00117386
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1NumericEdit A_0)
		{
			this.ooO0.0O. = A_0;
		}

		// Token: 0x06002611 RID: 9745 RVA: 0x0011918F File Offset: 0x0011738F
		[CompilerGenerated]
		internal virtual C1CheckBox <<EMPTY_NAME>>()
		{
			return this.O_O.OO0OO.;
		}

		// Token: 0x06002612 RID: 9746 RVA: 0x00119197 File Offset: 0x00117397
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1CheckBox A_0)
		{
			this.O_O.OO0OO. = A_0;
		}

		// Token: 0x06002613 RID: 9747 RVA: 0x001191A0 File Offset: 0x001173A0
		[CompilerGenerated]
		internal virtual C1CheckBox <<EMPTY_NAME>>()
		{
			return this.O.o0O0.;
		}

		// Token: 0x06002614 RID: 9748 RVA: 0x001191A8 File Offset: 0x001173A8
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1CheckBox A_0)
		{
			this.O.o0O0. = A_0;
		}

		// Token: 0x06002615 RID: 9749 RVA: 0x001191B1 File Offset: 0x001173B1
		[CompilerGenerated]
		internal virtual Label <<EMPTY_NAME>>()
		{
			return this.o0o.OO0O0_OoO.;
		}

		// Token: 0x06002616 RID: 9750 RVA: 0x001191B9 File Offset: 0x001173B9
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(Label A_0)
		{
			this.o0o.OO0O0_OoO. = A_0;
		}

		// Token: 0x06002617 RID: 9751 RVA: 0x001191C2 File Offset: 0x001173C2
		[CompilerGenerated]
		internal virtual ComboBox <<EMPTY_NAME>>()
		{
			return this.O_O.OO0OO.;
		}

		// Token: 0x06002618 RID: 9752 RVA: 0x001191CA File Offset: 0x001173CA
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(ComboBox A_0)
		{
			this.O_O.OO0OO. = A_0;
		}

		// Token: 0x06002619 RID: 9753 RVA: 0x001191D4 File Offset: 0x001173D4
		public kw(Table A_0)
		{
			base.Load += this.Oo.00o.;
			base.FormClosed += this.oo__O.0.;
			base.Activated += this.oo__O.0.;
			this.ooO0.0O. = new Dictionary<string, string>();
			int num2;
			int num5;
			object obj;
			try
			{
				IL_47:
				int num = 1;
				this.O0_.o_o_0oOo__.();
				IL_4F:
				num = 2;
				Main.O0.oOO00..O_00_ooO_o_.O.(base.Controls, "(default)");
				IL_66:
				num = 3;
				C1FlexGrid c1FlexGrid = this.OO00oo.o_.();
				IL_6F:
				num = 4;
				c1FlexGrid.Styles.SelectedColumnHeader.Clear();
				IL_81:
				num = 5;
				c1FlexGrid.Styles.Alternate.Clear();
				IL_93:
				num = 6;
				c1FlexGrid.FocusRect = FocusRectEnum.None;
				IL_9C:
				num = 7;
				c1FlexGrid.AllowSorting = AllowSortingEnum.None;
				IL_A5:
				ProjectData.ClearProjectError();
				num2 = 1;
				IL_AC:
				num = 9;
				this.ooO0.0O. = A_0;
				IL_B6:
				num = 10;
				string[] array = new string[0];
				IL_C1:
				num = 11;
				if (Operators.CompareString(A_0.o_oO.0o_O0__., "", true) <= 0)
				{
					goto IL_F3;
				}
				IL_D8:
				num = 12;
				array = A_0.o_oO.0o_O0__..Split(new char[]
				{
					'|'
				});
				IL_F3:
				num = 13;
				string text = "";
				IL_FD:
				num = 14;
				IEnumerator<Col> enumerator = A_0.Cols.GetEnumerator();
				while (enumerator.MoveNext())
				{
					Col col = enumerator.Current;
					IL_11B:
					num = 15;
					if (!col.DataCol.IsTemporary)
					{
						IL_12F:
						num = 17;
						if (!this.ooO0.0O..ContainsKey(col.Caption))
						{
							IL_146:
							num = 18;
							this.ooO0.0O..Add(col.Caption, col.Name);
							IL_162:
							num = 19;
							this.OO00oo.o_.().AddItem(col.Caption);
						}
						else
						{
							IL_17A:
							num = 21;
							if (!this.ooO0.0O..ContainsKey(col.Name))
							{
								IL_191:
								num = 22;
								this.ooO0.0O..Add(col.Name, col.Name);
								IL_1AD:
								num = 23;
								this.OO00oo.o_.().AddItem(col.Name);
							}
						}
						IL_1C3:
						num = 24;
						int row = this.OO00oo.o_.().Rows.Count - 1;
						IL_1DA:
						num = 25;
						this.OO00oo.o_.().SetCellCheck(row, 0, CheckEnum.Unchecked);
						IL_1EC:
						num = 26;
						int num3 = array.Length - 1;
						for (int i = 0; i <= num3; i++)
						{
							IL_1FF:
							num = 27;
							if (Operators.CompareString(array[i], col.Name, true) == 0 || array[i].StartsWith(col.Name + " ", StringComparison.CurrentCultureIgnoreCase))
							{
								IL_237:
								num = 28;
								this.OO00oo.o_.().SetCellCheck(row, 0, CheckEnum.Checked);
								IL_249:
								num = 29;
								if (col.IsDate())
								{
									IL_258:
									num = 30;
									if (array[i].EndsWith("Y", StringComparison.CurrentCultureIgnoreCase))
									{
										IL_26D:
										num = 31;
										this.OO00oo.o_.()[row, 1] = true;
									}
									IL_284:
									num = 32;
									if (array[i].EndsWith("YQ", StringComparison.CurrentCultureIgnoreCase))
									{
										IL_299:
										num = 33;
										this.OO00oo.o_.()[row, 2] = true;
									}
									IL_2B0:
									num = 34;
									if (array[i].EndsWith("YM", StringComparison.CurrentCultureIgnoreCase))
									{
										IL_2C5:
										num = 35;
										this.OO00oo.o_.()[row, 3] = true;
									}
									IL_2DC:
									num = 36;
									if (array[i].EndsWith("YW", StringComparison.CurrentCultureIgnoreCase))
									{
										IL_2F1:
										num = 37;
										this.OO00oo.o_.()[row, 4] = true;
									}
									IL_308:
									num = 38;
									if (array[i].EndsWith("YMD", StringComparison.CurrentCultureIgnoreCase))
									{
										IL_31D:
										num = 39;
										this.OO00oo.o_.()[row, 5] = true;
									}
								}
							}
							IL_334:
							num = 40;
						}
					}
					IL_346:
					num = 41;
				}
				IL_355:
				num = 42;
				if (enumerator != null)
				{
					enumerator.Dispose();
				}
				IL_363:
				num = 43;
				foreach (string text2 in array)
				{
					IL_379:
					num = 44;
					string[] array3 = text2.Split(new char[]
					{
						' '
					});
					IL_390:
					num = 45;
					if (A_0.Cols.Contains(array3[0]))
					{
						IL_3A7:
						num = 46;
						if (!A_0.Cols[array3[0]].DataCol.IsTemporary)
						{
							IL_3C8:
							num = 48;
							Dictionary<string, string>.KeyCollection.Enumerator enumerator2 = this.ooO0.0O..Keys.GetEnumerator();
							while (enumerator2.MoveNext())
							{
								string text3 = enumerator2.Current;
								IL_3E8:
								num = 49;
								if (Operators.CompareString(this.ooO0.0O.[text3], array3[0], true) == 0)
								{
									IL_404:
									num = 50;
									text += text3;
									break;
								}
								IL_414:
								num = 52;
							}
							IL_420:
							num = 53;
							((IDisposable)enumerator2).Dispose();
							IL_430:
							num = 54;
							if (array3.Length == 2)
							{
								IL_43A:
								num = 55;
								text = text + " " + array3[1];
							}
							IL_44F:
							num = 56;
							text += "|";
						}
					}
					IL_460:
					num = 57;
				}
				IL_474:
				num = 58;
				this.O0_.o_o_0oOo__.().Value = text.Trim(new char[]
				{
					'|'
				});
				IL_494:
				num = 59;
				this.OO00oo.o_.().Value = this.ooO0.0O..o._0o_o000.;
				IL_4B2:
				num = 60;
				this.OOOoo_0_O.0Oo.().Checked = this.ooO0.0O..Oo0oO.0O0Oo_o.;
				IL_4CB:
				num = 61;
				this.OO00oo.o_.().Checked = this.ooO0.0O..oo0_OO00_O0_.0.;
				IL_4E4:
				goto IL_62E;
				IL_4E9:
				int num4 = num5 + 1;
				num5 = 0;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num4);
				IL_5EF:
				goto IL_623;
				IL_5F1:
				num5 = num;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num2);
				IL_601:;
			}
			catch when (endfilter(obj is Exception & num2 != 0 & num5 == 0))
			{
				Exception ex = (Exception)obj2;
				goto IL_5F1;
			}
			IL_623:
			throw ProjectData.CreateProjectError(-2146828237);
			IL_62E:
			if (num5 != 0)
			{
				ProjectData.ClearProjectError();
			}
		}

		// Token: 0x0600261A RID: 9754 RVA: 0x00119834 File Offset: 0x00117A34
		private void <<EMPTY_NAME>>(object A_0, RowColEventArgs A_1)
		{
			int num;
			int num8;
			object obj;
			try
			{
				IL_00:
				ProjectData.ClearProjectError();
				num = 1;
				IL_07:
				int num2 = 2;
				if (A_1.Col != 0)
				{
					goto IL_F3;
				}
				IL_14:
				num2 = 3;
				string a_ = this.ooO0.0O.[this.OO00oo.o_.().Rows[A_1.Row][0].ToString()];
				IL_44:
				num2 = 4;
				if (!this.ooO0.0O..Cols[a_].IsDate())
				{
					goto IL_F3;
				}
				IL_62:
				num2 = 5;
				if (this.OO00oo.o_.().GetCellCheck(A_1.Row, 0) != CheckEnum.Unchecked)
				{
					goto IL_A3;
				}
				IL_79:
				num2 = 6;
				int num3 = 1;
				do
				{
					IL_7E:
					num2 = 7;
					this.OO00oo.o_.().SetCellCheck(A_1.Row, num3, CheckEnum.Unchecked);
					IL_94:
					num2 = 8;
					num3++;
				}
				while (num3 <= 5);
				goto IL_F3;
				IL_A3:
				num2 = 10;
				int num4 = 1;
				bool flag;
				do
				{
					IL_A9:
					num2 = 11;
					if (this.OO00oo.o_.().GetCellCheck(A_1.Row, num4) == CheckEnum.Checked)
					{
						IL_C2:
						num2 = 12;
						flag = true;
					}
					IL_C8:
					num2 = 13;
					num4++;
				}
				while (num4 <= 5);
				IL_D6:
				num2 = 14;
				if (flag)
				{
					goto IL_F3;
				}
				IL_DD:
				num2 = 15;
				this.OO00oo.o_.().SetCellCheck(A_1.Row, 3, CheckEnum.Checked);
				IL_F3:
				num2 = 16;
				if (A_1.Col < 1 || A_1.Col > 5)
				{
					goto IL_15D;
				}
				IL_108:
				num2 = 17;
				if (this.OO00oo.o_.().GetCellCheck(A_1.Row, A_1.Col) != CheckEnum.Checked)
				{
					goto IL_15D;
				}
				IL_125:
				num2 = 18;
				int num5 = 1;
				do
				{
					IL_12B:
					num2 = 19;
					if (A_1.Col != num5)
					{
						IL_138:
						num2 = 20;
						this.OO00oo.o_.().SetCellCheck(A_1.Row, num5, CheckEnum.Unchecked);
					}
					IL_14F:
					num2 = 21;
					num5++;
				}
				while (num5 <= 5);
				IL_15D:
				num2 = 22;
				string text = this.OO00oo.o_.().Rows[A_1.Row][0].ToString();
				IL_182:
				num2 = 23;
				List<string> list = new List<string>();
				IL_18C:
				num2 = 24;
				string item = text;
				IL_192:
				num2 = 25;
				if (Operators.CompareString(this.O0_.o_o_0oOo__.().Text, "", true) <= 0)
				{
					goto IL_1D3;
				}
				IL_1AE:
				num2 = 26;
				list.AddRange(this.O0_.o_o_0oOo__.().Text.Split(new char[]
				{
					'|'
				}));
				IL_1D3:
				num2 = 27;
				if (this.OO00oo.o_.().GetCellCheck(A_1.Row, 1) != CheckEnum.Checked)
				{
					goto IL_200;
				}
				IL_1EB:
				num2 = 28;
				item = text + " Y";
				goto IL_2A6;
				IL_200:
				num2 = 30;
				if (this.OO00oo.o_.().GetCellCheck(A_1.Row, 2) != CheckEnum.Checked)
				{
					goto IL_22A;
				}
				IL_218:
				num2 = 31;
				item = text + " YQ";
				goto IL_2A6;
				IL_22A:
				num2 = 33;
				if (this.OO00oo.o_.().GetCellCheck(A_1.Row, 3) != CheckEnum.Checked)
				{
					goto IL_254;
				}
				IL_242:
				num2 = 34;
				item = text + " YM";
				goto IL_2A6;
				IL_254:
				num2 = 36;
				if (this.OO00oo.o_.().GetCellCheck(A_1.Row, 4) != CheckEnum.Checked)
				{
					goto IL_27E;
				}
				IL_26C:
				num2 = 37;
				item = text + " YW";
				goto IL_2A6;
				IL_27E:
				num2 = 39;
				if (this.OO00oo.o_.().GetCellCheck(A_1.Row, 5) != CheckEnum.Checked)
				{
					goto IL_2A6;
				}
				IL_296:
				num2 = 40;
				item = text + " YMD";
				IL_2A6:
				num2 = 41;
				if (A_1.Col != 0)
				{
					goto IL_345;
				}
				IL_2B4:
				num2 = 42;
				List<string>.Enumerator enumerator = list.GetEnumerator();
				while (enumerator.MoveNext())
				{
					string text2 = enumerator.Current;
					IL_2CB:
					num2 = 43;
					if (Operators.CompareString(text2, text, true) == 0 || text2.StartsWith(text + " ", StringComparison.CurrentCultureIgnoreCase))
					{
						IL_2EE:
						num2 = 44;
						list.Remove(text2);
						break;
					}
					IL_2FD:
					num2 = 46;
				}
				IL_309:
				num2 = 47;
				((IDisposable)enumerator).Dispose();
				IL_319:
				num2 = 48;
				if (this.OO00oo.o_.().GetCellCheck(A_1.Row, 0) != CheckEnum.Checked)
				{
					goto IL_3CB;
				}
				IL_334:
				num2 = 49;
				list.Add(item);
				goto IL_3CB;
				IL_345:
				num2 = 51;
				if (this.OO00oo.o_.().GetCellCheck(A_1.Row, 0) != CheckEnum.Checked)
				{
					goto IL_3CB;
				}
				IL_35D:
				num2 = 52;
				int num6 = list.Count - 1;
				for (int i = 0; i <= num6; i++)
				{
					IL_370:
					num2 = 53;
					if (Operators.CompareString(list[i], text, true) == 0 || list[i].StartsWith(text + " "))
					{
						IL_3A0:
						num2 = 54;
						list.RemoveAt(i);
						IL_3AC:
						num2 = 55;
						list.Insert(i, item);
						break;
					}
					IL_3BC:
					num2 = 57;
				}
				IL_3CB:
				num2 = 58;
				this.O0_.o_o_0oOo__.().Value = string.Join("|", list.ToArray());
				IL_3EA:
				goto IL_528;
				IL_3EF:
				int num7 = num8 + 1;
				num8 = 0;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num7);
				IL_4E9:
				goto IL_51D;
				IL_4EB:
				num8 = num2;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num);
				IL_4FB:;
			}
			catch when (endfilter(obj is Exception & num != 0 & num8 == 0))
			{
				Exception ex = (Exception)obj2;
				goto IL_4EB;
			}
			IL_51D:
			throw ProjectData.CreateProjectError(-2146828237);
			IL_528:
			if (num8 != 0)
			{
				ProjectData.ClearProjectError();
			}
		}

		// Token: 0x0600261B RID: 9755 RVA: 0x00119D90 File Offset: 0x00117F90
		private void <<EMPTY_NAME>>(object A_0, RowColEventArgs A_1)
		{
			if (A_1.Col > 0)
			{
				string a_ = this.ooO0.0O.[this.OO00oo.o_.().Rows[A_1.Row][0].ToString()];
				A_1.Cancel = !this.ooO0.0O..Cols[a_].IsDate();
			}
		}

		// Token: 0x0600261C RID: 9756 RVA: 0x00119DF2 File Offset: 0x00117FF2
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			base.Close();
		}

		// Token: 0x0600261D RID: 9757 RVA: 0x00119DFC File Offset: 0x00117FFC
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
				if (Operators.CompareString(this.O0_.o_o_0oOo__.().Text.Trim(), "", true) != 0)
				{
					goto IL_4A;
				}
				IL_26:
				num2 = 3;
				this.ooO0.0O..o_oO.0o_O0__. = "";
				IL_38:
				num2 = 4;
				this.ooO0.0O..CloseLoadTree();
				goto IL_239;
				IL_4A:
				num2 = 6;
				string[] array = this.O0_.o_o_0oOo__.().Text.Trim().Split(new char[]
				{
					'|'
				});
				IL_6D:
				num2 = 7;
				List<string> list = new List<string>();
				IL_76:
				num2 = 8;
				foreach (string text in array)
				{
					IL_8A:
					num2 = 9;
					if (this.ooO0.0O..ContainsKey(text))
					{
						IL_9C:
						num2 = 10;
						list.Add(this.ooO0.0O.[text]);
					}
					else
					{
						IL_B5:
						num2 = 12;
						string[] array3 = text.Split(new char[]
						{
							' '
						});
						IL_CC:
						num2 = 13;
						text = this.ooO0.0O.[array3[0]];
						IL_E0:
						num2 = 14;
						if (array3.Length == 2)
						{
							IL_EA:
							num2 = 15;
							text = text + " " + array3[1];
						}
						IL_FF:
						num2 = 16;
						list.Add(text);
					}
					IL_10B:
					num2 = 17;
				}
				IL_11F:
				num2 = 18;
				this.ooO0.0O..o._0o_o000. = Conversions.ToInteger(this.OO00oo.o_.().Value);
				IL_13D:
				num2 = 19;
				if (list.Count != 0)
				{
					goto IL_15E;
				}
				IL_149:
				num2 = 20;
				this.ooO0.0O..o_oO.0o_O0__. = "";
				goto IL_17D;
				IL_15E:
				num2 = 22;
				this.ooO0.0O..o_oO.0o_O0__. = string.Join("|", list.ToArray());
				IL_17D:
				num2 = 23;
				if (this.OO00oo.o_.().SelectedIndex != 0)
				{
					goto IL_1A2;
				}
				IL_18D:
				num2 = 24;
				this.ooO0.0O..oO0o.O. = "";
				goto IL_1BB;
				IL_1A2:
				num2 = 26;
				this.ooO0.0O..oO0o.O. = this.OO00oo.o_.().Text;
				IL_1BB:
				num2 = 27;
				this.ooO0.0O..oo0_OO00_O0_.0. = this.OO00oo.o_.().Checked;
				IL_1D4:
				num2 = 28;
				if (Operators.CompareString(this.ooO0.0O..o_oO.0o_O0__., "", true) != 0)
				{
					goto IL_1FF;
				}
				IL_1EF:
				num2 = 29;
				this.ooO0.0O..CloseLoadTree();
				goto IL_239;
				IL_1FF:
				num2 = 31;
				this.ooO0.0O..OpenLoadTree(this.ooO0.0O..o_oO.0o_O0__., 0, 0, false, "-");
				IL_220:
				num2 = 32;
				this.ooO0.0O..Oo0oO.0O0Oo_o. = this.OOOoo_0_O.0Oo.().Checked;
				IL_239:
				num2 = 33;
				base.Close();
				IL_242:
				num2 = 34;
				Application.DoEvents();
				IL_24A:
				num2 = 35;
				this.ooO0.0O..NeedSaveSetting = true;
				IL_259:
				num2 = 36;
				this.ooO0.0O..O.O0_00o.(true);
				IL_268:
				num2 = 37;
				OooOOoOOo.OoO_0_OoO_._.(O00O0_oo_.O_._0o_Oo0.().Tables[o0oO0O0_0__.O.__o__oOo.()], true);
				IL_285:
				goto IL_36F;
				IL_28A:
				int num3 = num4 + 1;
				num4 = 0;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num3);
				IL_330:
				goto IL_364;
				IL_332:
				num4 = num2;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num);
				IL_342:;
			}
			catch when (endfilter(obj is Exception & num != 0 & num4 == 0))
			{
				Exception ex = (Exception)obj2;
				goto IL_332;
			}
			IL_364:
			throw ProjectData.CreateProjectError(-2146828237);
			IL_36F:
			if (num4 != 0)
			{
				ProjectData.ClearProjectError();
			}
		}

		// Token: 0x0600261E RID: 9758 RVA: 0x0011A19C File Offset: 0x0011839C
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			int num;
			int num5;
			object obj3;
			try
			{
				IL_00:
				ProjectData.ClearProjectError();
				num = 1;
				IL_07:
				int num2 = 2;
				OleDbConnection oleDbConnection = this.ooO0.0O..DataTable.frd_Connection;
				IL_1A:
				num2 = 3;
				DataTable dataTable = new DataTable();
				IL_23:
				num2 = 4;
				if (Operators.CompareString(this.ooO0.0O..DataTable.DataServer, "", true) <= 0)
				{
					goto IL_5E;
				}
				IL_43:
				num2 = 5;
				string str = OooOOoOOo.O__.o_OO0oOO0O.(this.ooO0.0O..DataTable.HttpSelect);
				goto IL_77;
				IL_5E:
				num2 = 7;
				str = OooOOoOOo.O__.o_OO0oOO0O.(this.ooO0.0O..DataTable.frd_SelectCommandString);
				IL_77:
				num2 = 8;
				string text = ("Select * from " + str) ?? "";
				IL_90:
				num2 = 9;
				text = OooOOoOOo.OoO_0_OoO_._.(oleDbConnection, text, false);
				IL_9E:
				num2 = 10;
				OleDbDataAdapter oleDbDataAdapter = new OleDbDataAdapter(text, oleDbConnection);
				IL_AB:
				num2 = 11;
				if (Operators.CompareString(this.ooO0.0O..DataTable.DataServer, "", true) <= 0)
				{
					goto IL_129;
				}
				IL_CC:
				num2 = 12;
				HttpClient httpClient = O00O0_oo_.oo___O0OO.0.()[this.ooO0.0O..DataTable.ConnectionName].o_.O0O_O0o0.();
				IL_F0:
				num2 = 13;
				httpClient.Select = text;
				IL_FC:
				num2 = 14;
				Dictionary<string, string> dictionary = httpClient.FormData;
				string key = "Action";
				int num3 = 12;
				dictionary[key] = num3.ToString();
				IL_11B:
				num2 = 15;
				dataTable = httpClient.GetBaseDataTable();
				goto IL_137;
				IL_129:
				num2 = 17;
				oleDbDataAdapter.FillSchema(dataTable, SchemaType.Source);
				IL_137:
				num2 = 18;
				this.OO00oo.o_.().Items.Add("默认");
				IL_150:
				num2 = 19;
				this.OO00oo.o_.().SelectedIndex = 0;
				IL_15F:
				num2 = 20;
				if (!O__OO0__O.OO_.0oo00Oo0O_.(oleDbConnection))
				{
					goto IL_1E3;
				}
				IL_16A:
				num2 = 21;
				oleDbDataAdapter.Fill(dataTable);
				IL_177:
				num2 = 22;
				IEnumerator enumerator = dataTable.Rows.GetEnumerator();
				while (enumerator.MoveNext())
				{
					object obj = enumerator.Current;
					DataRow dataRow = (DataRow)obj;
					IL_198:
					num2 = 23;
					this.OO00oo.o_.().Items.Add(dataRow["COLUMN_NAME"].ToString());
					IL_1BD:
					num2 = 24;
				}
				IL_1C9:
				num2 = 25;
				if (enumerator is IDisposable)
				{
					(enumerator as IDisposable).Dispose();
					goto IL_243;
				}
				goto IL_243;
				IL_1E3:
				num2 = 27;
				IEnumerator enumerator2 = dataTable.Columns.GetEnumerator();
				while (enumerator2.MoveNext())
				{
					object obj2 = enumerator2.Current;
					DataColumn dataColumn = (DataColumn)obj2;
					IL_204:
					num2 = 28;
					this.OO00oo.o_.().Items.Add(dataColumn.ColumnName);
					IL_21F:
					num2 = 29;
				}
				IL_22B:
				num2 = 30;
				if (enumerator2 is IDisposable)
				{
					(enumerator2 as IDisposable).Dispose();
				}
				IL_243:
				num2 = 31;
				if (Operators.CompareString(this.ooO0.0O..oO0o.O., "", true) <= 0)
				{
					goto IL_2C9;
				}
				IL_25F:
				num2 = 32;
				num3 = this.OO00oo.o_.().Items.Count - 1;
				for (int i = 1; i <= num3; i++)
				{
					IL_27B:
					num2 = 33;
					if (Operators.CompareString(this.OO00oo.o_.().Items[i].ToString(), this.ooO0.0O..oO0o.O., true) == 0)
					{
						IL_2A8:
						num2 = 34;
						this.OO00oo.o_.().SelectedIndex = i;
						break;
					}
					IL_2BA:
					num2 = 36;
				}
				IL_2C9:
				goto IL_3AF;
				IL_2CE:
				int num4 = num5 + 1;
				num5 = 0;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num4);
				IL_370:
				goto IL_3A4;
				IL_372:
				num5 = num2;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num);
				IL_382:;
			}
			catch when (endfilter(obj3 is Exception & num != 0 & num5 == 0))
			{
				Exception ex = (Exception)obj4;
				goto IL_372;
			}
			IL_3A4:
			throw ProjectData.CreateProjectError(-2146828237);
			IL_3AF:
			if (num5 != 0)
			{
				ProjectData.ClearProjectError();
			}
		}

		// Token: 0x0600261F RID: 9759 RVA: 0x0011A57C File Offset: 0x0011877C
		private void <<EMPTY_NAME>>(object A_0, FormClosedEventArgs A_1)
		{
			Main.O0.oOO00..O.O_____00.(base.Controls);
		}

		// Token: 0x06002620 RID: 9760 RVA: 0x0011A590 File Offset: 0x00118790
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			C1FlexGrid c1FlexGrid = this.OO00oo.o_.();
			if (c1FlexGrid.BottomRow < c1FlexGrid.Rows.Count - 1)
			{
				c1FlexGrid.Cols[0].Width = c1FlexGrid.Cols[0].Width - SystemInformation.VerticalScrollBarWidth;
			}
		}

		// Token: 0x04000FBE RID: 4030
		private IContainer <<EMPTY_NAME>>;

		// Token: 0x04000FBF RID: 4031
		[CompilerGenerated]
		private C1FlexGrid <<EMPTY_NAME>>;

		// Token: 0x04000FC0 RID: 4032
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x04000FC1 RID: 4033
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x04000FC2 RID: 4034
		[CompilerGenerated]
		private Label <<EMPTY_NAME>>;

		// Token: 0x04000FC3 RID: 4035
		[CompilerGenerated]
		private C1TextBox <<EMPTY_NAME>>;

		// Token: 0x04000FC4 RID: 4036
		[CompilerGenerated]
		private Label <<EMPTY_NAME>>;

		// Token: 0x04000FC5 RID: 4037
		[CompilerGenerated]
		private C1NumericEdit <<EMPTY_NAME>>;

		// Token: 0x04000FC6 RID: 4038
		[CompilerGenerated]
		private C1CheckBox <<EMPTY_NAME>>;

		// Token: 0x04000FC7 RID: 4039
		[CompilerGenerated]
		private C1CheckBox <<EMPTY_NAME>>;

		// Token: 0x04000FC8 RID: 4040
		[CompilerGenerated]
		private Label <<EMPTY_NAME>>;

		// Token: 0x04000FC9 RID: 4041
		[CompilerGenerated]
		private ComboBox <<EMPTY_NAME>>;

		// Token: 0x04000FCA RID: 4042
		private Table <<EMPTY_NAME>>;

		// Token: 0x04000FCB RID: 4043
		private Dictionary<string, string> <<EMPTY_NAME>>;
	}
}
