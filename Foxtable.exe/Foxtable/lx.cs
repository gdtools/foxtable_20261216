using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.IO;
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
	// Token: 0x0200045C RID: 1116
	[DesignerGenerated]
	internal partial class lx : Form
	{
		// Token: 0x06004B28 RID: 19240 RVA: 0x0021F7FC File Offset: 0x0021D9FC
		[DebuggerNonUserCode]
		protected virtual void <<EMPTY_NAME>>(bool A_0)
		{
			try
			{
				if (A_0 && this.o0O__o._oO_O0. != null)
				{
					this.o0O__o._oO_O0..Dispose();
				}
			}
			finally
			{
				base.Dispose(A_0);
			}
		}

		// Token: 0x06004B29 RID: 19241 RVA: 0x0021F83C File Offset: 0x0021DA3C
		[DebuggerStepThrough]
		private void <<EMPTY_NAME>>()
		{
			ComponentResourceManager componentResourceManager = new ComponentResourceManager(typeof(lx));
			this.o_0O.oo_0.(new C1Button());
			this.OOO0oOo_.000.(new C1FlexGrid());
			this.OOO0oOo_.000.(new C1Button());
			this.OOO0oOo_.000.(new C1TextBox());
			this.OOO0oOo_.000.(new Label());
			this.OOO0oOo_.000.(new C1ComboBox());
			this.O_oO0__0_o0.0.(new C1Button());
			this.o_oooO0o.0.(new C1Button());
			this.o.__o.(new C1Button());
			((ISupportInitialize)this.oOoO0_O_o_O.O.()).BeginInit();
			base.SuspendLayout();
			this.O.0Oo.().Location = new Point(475, 468);
			this.O.0Oo.().Name = "btnCancel";
			this.O.0Oo.().Size = new Size(75, 23);
			this.O.0Oo.().TabIndex = 4;
			this.O.0Oo.().Text = "取消";
			this.O.0Oo.().UseVisualStyleBackColor = true;
			this.oOoO0_O_o_O.O.().AllowDragging = AllowDraggingEnum.None;
			this.oOoO0_O_o_O.O.().AllowEditing = false;
			this.oOoO0_O_o_O.O.().BorderStyle = C1.Win.C1FlexGrid.Util.BaseControls.BorderStyleEnum.XpThemes;
			this.oOoO0_O_o_O.O.().ColumnInfo = componentResourceManager.GetString("C1FlexGrid1.ColumnInfo");
			this.oOoO0_O_o_O.O.().ExtendLastCol = true;
			this.oOoO0_O_o_O.O.().FocusRect = FocusRectEnum.None;
			this.oOoO0_O_o_O.O.().Location = new Point(11, 37);
			this.oOoO0_O_o_O.O.().Name = "C1FlexGrid1";
			this.oOoO0_O_o_O.O.().Rows.Count = 2;
			this.oOoO0_O_o_O.O.().Rows.DefaultSize = 20;
			this.oOoO0_O_o_O.O.().SelectionMode = SelectionModeEnum.ListBox;
			this.oOoO0_O_o_O.O.().Size = new Size(538, 328);
			this.oOoO0_O_o_O.O.().StyleInfo = componentResourceManager.GetString("C1FlexGrid1.StyleInfo");
			this.oOoO0_O_o_O.O.().TabIndex = 0;
			this.oOoO0_O_o_O.O.().VisualStyle = C1.Win.C1FlexGrid.VisualStyle.System;
			this.o0o_._0.().Location = new Point(394, 468);
			this.o0o_._0.().Name = "btnOK";
			this.o0o_._0.().Size = new Size(75, 23);
			this.o0o_._0.().TabIndex = 3;
			this.o0o_._0.().Text = "确定";
			this.o0o_._0.().UseVisualStyleBackColor = true;
			this.oOoO0_O_o_O.O.().ForeColor = Color.Blue;
			this.oOoO0_O_o_O.O.().Location = new Point(12, 371);
			this.oOoO0_O_o_O.O.().Multiline = true;
			this.oOoO0_O_o_O.O.().Name = "TextBox1";
			this.oOoO0_O_o_O.O.().ScrollBars = ScrollBars.Vertical;
			this.oOoO0_O_o_O.O.().Size = new Size(538, 86);
			this.oOoO0_O_o_O.O.().TabIndex = 2;
			this.oOoO0_O_o_O.O.().AutoSize = true;
			this.oOoO0_O_o_O.O.().Location = new Point(9, 13);
			this.oOoO0_O_o_O.O.().Name = "Label1";
			this.oOoO0_O_o_O.O.().Size = new Size(53, 12);
			this.oOoO0_O_o_O.O.().TabIndex = 15;
			this.oOoO0_O_o_O.O.().Text = "FTP路径:";
			this.oOoO0_O_o_O.O.().Location = new Point(72, 10);
			this.oOoO0_O_o_O.O.().Name = "cmbFTPPath";
			this.oOoO0_O_o_O.O.().Size = new Size(477, 20);
			this.oOoO0_O_o_O.O.().TabIndex = 0;
			this.O_OO0_.0Oo00_O.().Location = new Point(13, 467);
			this.O_OO0_.0Oo00_O.().Name = "Button1";
			this.O_OO0_.0Oo00_O.().Size = new Size(75, 23);
			this.O_OO0_.0Oo00_O.().TabIndex = 1;
			this.O_OO0_.0Oo00_O.().Text = "刷新";
			this.O_OO0_.0Oo00_O.().UseVisualStyleBackColor = true;
			this.o_0O.oo_0.().Location = new Point(94, 467);
			this.o_0O.oo_0.().Name = "Button2";
			this.o_0O.oo_0.().Size = new Size(75, 23);
			this.o_0O.oo_0.().TabIndex = 2;
			this.o_0O.oo_0.().Text = "上传文件";
			this.o_0O.oo_0.().UseVisualStyleBackColor = true;
			this.OOo.o_0Oo0o.().Location = new Point(175, 467);
			this.OOo.o_0Oo0o.().Name = "Button3";
			this.OOo.o_0Oo0o.().Size = new Size(75, 23);
			this.OOo.o_0Oo0o.().TabIndex = 16;
			this.OOo.o_0Oo0o.().Text = "新建目录";
			this.OOo.o_0Oo0o.().UseVisualStyleBackColor = true;
			base.AutoScaleDimensions = new SizeF(6f, 12f);
			base.AutoScaleMode = AutoScaleMode.Font;
			base.ClientSize = new Size(561, 502);
			base.Controls.Add(this.OOo.o_0Oo0o.());
			base.Controls.Add(this.o_0O.oo_0.());
			base.Controls.Add(this.O_OO0_.0Oo00_O.());
			base.Controls.Add(this.oOoO0_O_o_O.O.());
			base.Controls.Add(this.oOoO0_O_o_O.O.());
			base.Controls.Add(this.oOoO0_O_o_O.O.());
			base.Controls.Add(this.o0o_._0.());
			base.Controls.Add(this.O.0Oo.());
			base.Controls.Add(this.oOoO0_O_o_O.O.());
			base.FormBorderStyle = FormBorderStyle.FixedDialog;
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = "oo0..O..";
			base.ShowIcon = false;
			base.ShowInTaskbar = false;
			base.StartPosition = FormStartPosition.CenterScreen;
			this.Text = "选择文件";
			((ISupportInitialize)this.oOoO0_O_o_O.O.()).EndInit();
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		// Token: 0x06004B2A RID: 19242 RVA: 0x0021FDEF File Offset: 0x0021DFEF
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.OOO0oOo_.000.;
		}

		// Token: 0x06004B2B RID: 19243 RVA: 0x0021FDF8 File Offset: 0x0021DFF8
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.O_o_OO0O.o0oO.);
			C1Button ooo0oOo_.000. = this.OOO0oOo_.000.;
			if (ooo0oOo_.000. != null)
			{
				ooo0oOo_.000..Click -= value;
			}
			this.OOO0oOo_.000. = A_0;
			ooo0oOo_.000. = this.OOO0oOo_.000.;
			if (ooo0oOo_.000. != null)
			{
				ooo0oOo_.000..Click += value;
			}
		}

		// Token: 0x06004B2C RID: 19244 RVA: 0x0021FE3B File Offset: 0x0021E03B
		[CompilerGenerated]
		internal virtual C1FlexGrid <<EMPTY_NAME>>()
		{
			return this.o0O__o._oO_O0.;
		}

		// Token: 0x06004B2D RID: 19245 RVA: 0x0021FE44 File Offset: 0x0021E044
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1FlexGrid A_0)
		{
			SortColEventHandler value = new SortColEventHandler(this.o._OO0__O.);
			EventHandler value2 = new EventHandler(this.OO_o.o.);
			KeyEventHandler value3 = new KeyEventHandler(this.oo000o0.O.);
			OwnerDrawCellEventHandler value4 = new OwnerDrawCellEventHandler(this.o._OO0__O.);
			C1FlexGrid c1FlexGrid = this.o0O__o._oO_O0.;
			if (c1FlexGrid != null)
			{
				c1FlexGrid.AfterSort -= value;
				c1FlexGrid.DoubleClick -= value2;
				c1FlexGrid.KeyDown -= value3;
				c1FlexGrid.OwnerDrawCell -= value4;
			}
			this.o0O__o._oO_O0. = A_0;
			c1FlexGrid = this.o0O__o._oO_O0.;
			if (c1FlexGrid != null)
			{
				c1FlexGrid.AfterSort += value;
				c1FlexGrid.DoubleClick += value2;
				c1FlexGrid.KeyDown += value3;
				c1FlexGrid.OwnerDrawCell += value4;
			}
		}

		// Token: 0x06004B2E RID: 19246 RVA: 0x0021FEE4 File Offset: 0x0021E0E4
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.o.o00.;
		}

		// Token: 0x06004B2F RID: 19247 RVA: 0x0021FEEC File Offset: 0x0021E0EC
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.ooO_o._0_0_OO.);
			C1Button c1Button = this.o.o00.;
			if (c1Button != null)
			{
				c1Button.Click -= value;
			}
			this.o.o00. = A_0;
			c1Button = this.o.o00.;
			if (c1Button != null)
			{
				c1Button.Click += value;
			}
		}

		// Token: 0x06004B30 RID: 19248 RVA: 0x0021FF2F File Offset: 0x0021E12F
		[CompilerGenerated]
		internal virtual C1TextBox <<EMPTY_NAME>>()
		{
			return this.o0O__o._oO_O0.;
		}

		// Token: 0x06004B31 RID: 19249 RVA: 0x0021FF37 File Offset: 0x0021E137
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1TextBox A_0)
		{
			this.o0O__o._oO_O0. = A_0;
		}

		// Token: 0x06004B32 RID: 19250 RVA: 0x0021FF40 File Offset: 0x0021E140
		[CompilerGenerated]
		internal virtual Label <<EMPTY_NAME>>()
		{
			return this.o0O__o._oO_O0.;
		}

		// Token: 0x06004B33 RID: 19251 RVA: 0x0021FF48 File Offset: 0x0021E148
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(Label A_0)
		{
			this.o0O__o._oO_O0. = A_0;
		}

		// Token: 0x06004B34 RID: 19252 RVA: 0x0021FF51 File Offset: 0x0021E151
		[CompilerGenerated]
		internal virtual C1ComboBox <<EMPTY_NAME>>()
		{
			return this.o0O__o._oO_O0.;
		}

		// Token: 0x06004B35 RID: 19253 RVA: 0x0021FF5C File Offset: 0x0021E15C
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1ComboBox A_0)
		{
			KeyEventHandler value = new KeyEventHandler(this.o._OO0__O.);
			KeyPressEventHandler value2 = new KeyPressEventHandler(this.o._OO0__O.);
			EventHandler value3 = new EventHandler(this.OO.O0OoOO_.);
			EventHandler value4 = new EventHandler(this.OOOooo_.0oOO.);
			C1ComboBox c1ComboBox = this.o0O__o._oO_O0.;
			if (c1ComboBox != null)
			{
				c1ComboBox.KeyDown -= value;
				c1ComboBox.KeyPress -= value2;
				c1ComboBox.SelectedIndexChanged -= value3;
				c1ComboBox.Enter -= value4;
			}
			this.o0O__o._oO_O0. = A_0;
			c1ComboBox = this.o0O__o._oO_O0.;
			if (c1ComboBox != null)
			{
				c1ComboBox.KeyDown += value;
				c1ComboBox.KeyPress += value2;
				c1ComboBox.SelectedIndexChanged += value3;
				c1ComboBox.Enter += value4;
			}
		}

		// Token: 0x06004B36 RID: 19254 RVA: 0x0021FFFC File Offset: 0x0021E1FC
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.oO0O_Oo.__0oO_.;
		}

		// Token: 0x06004B37 RID: 19255 RVA: 0x00220004 File Offset: 0x0021E204
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.O_O0o.o___.);
			C1Button c1Button = this.oO0O_Oo.__0oO_.;
			if (c1Button != null)
			{
				c1Button.Click -= value;
			}
			this.oO0O_Oo.__0oO_. = A_0;
			c1Button = this.oO0O_Oo.__0oO_.;
			if (c1Button != null)
			{
				c1Button.Click += value;
			}
		}

		// Token: 0x06004B38 RID: 19256 RVA: 0x00220047 File Offset: 0x0021E247
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.o_O.oOo000O0.;
		}

		// Token: 0x06004B39 RID: 19257 RVA: 0x00220050 File Offset: 0x0021E250
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.oo000o0.O.);
			C1Button c1Button = this.o_O.oOo000O0.;
			if (c1Button != null)
			{
				c1Button.Click -= value;
			}
			this.o_O.oOo000O0. = A_0;
			c1Button = this.o_O.oOo000O0.;
			if (c1Button != null)
			{
				c1Button.Click += value;
			}
		}

		// Token: 0x06004B3A RID: 19258 RVA: 0x00220093 File Offset: 0x0021E293
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.OO._O_.;
		}

		// Token: 0x06004B3B RID: 19259 RVA: 0x0022009C File Offset: 0x0021E29C
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.o._OO0__O.);
			C1Button oo._O_. = this.OO._O_.;
			if (oo._O_. != null)
			{
				oo._O_..Click -= value;
			}
			this.OO._O_. = A_0;
			oo._O_. = this.OO._O_.;
			if (oo._O_. != null)
			{
				oo._O_..Click += value;
			}
		}

		// Token: 0x06004B3C RID: 19260 RVA: 0x002200DF File Offset: 0x0021E2DF
		[CompilerGenerated]
		private virtual FTPClient <<EMPTY_NAME>>()
		{
			return this.o0O__o._oO_O0.;
		}

		// Token: 0x06004B3D RID: 19261 RVA: 0x002200E8 File Offset: 0x0021E2E8
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		private virtual void <<EMPTY_NAME>>(FTPClient A_0)
		{
			FTPClient.oo00_0Oo0o0 a_ = new FTPClient.oo00_0Oo0o0(this.o0o_._0.);
			FTPClient.OO_ a_2 = new FTPClient.OO_(this.o0o_._0.);
			FTPClient.Oooo_000O a_3 = new FTPClient.Oooo_000O(this.o0o_._0.);
			FTPClient ftpclient = this.o0O__o._oO_O0.;
			if (ftpclient != null)
			{
				ftpclient.ServerConnected -= a_;
				ftpclient.ShowError -= a_2;
				ftpclient.ShowMessage -= a_3;
			}
			this.o0O__o._oO_O0. = A_0;
			ftpclient = this.o0O__o._oO_O0.;
			if (ftpclient != null)
			{
				ftpclient.ServerConnected += a_;
				ftpclient.ShowError += a_2;
				ftpclient.ShowMessage += a_3;
			}
		}

		// Token: 0x06004B3E RID: 19262 RVA: 0x00220164 File Offset: 0x0021E364
		public lx(FTPClient A_0, string A_1 = "")
		{
			base.Activated += this.O._0O_O.;
			base.FormClosed += this.o0o_._0.;
			base.Load += this.O_o.00OOO0.;
			this.OOOo.___Oo. = true;
			this.OOo.o_0Oo0o.();
			Main.O0.oOO00..O_00_ooO_o_.O.(base.Controls, "(default)");
			this.OOO0oOo_.000.(A_0);
			if (Operators.CompareString(A_1, "", true) > 0)
			{
				this.oOoO0_O_o_O.O.().ChangeDir(A_1);
			}
			this.oOoO0_O_o_O.O.().Styles.Focus.MergeWith(this.oOoO0_O_o_O.O.().Styles.Highlight);
			this.oOoO0_O_o_O.O.().Styles.EmptyArea.Border.Style = C1.Win.C1FlexGrid.BorderStyleEnum.None;
			this.oOoO0_O_o_O.O.().Styles.EmptyArea.BackColor = this.oOoO0_O_o_O.O.().Styles.Normal.BackColor;
			this.oOoO0_O_o_O.O.().DrawMode = DrawModeEnum.OwnerDraw;
			this.oOoO0_O_o_O.O.().Cols[1].Format = "yyyy-MM-dd HH:mm";
			this.OOOo.___Oo. = new List<string>();
			this.oOoO0_O_o_O.O.().Value = this.oOoO0_O_o_O.O.().CurrentDir;
		}

		// Token: 0x06004B3F RID: 19263 RVA: 0x002202A3 File Offset: 0x0021E4A3
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			if (!this.OOOo.___Oo.)
			{
				this.oOoO0_O_o_O.O.().SelectionMode = SelectionModeEnum.Row;
			}
		}

		// Token: 0x06004B40 RID: 19264 RVA: 0x002202B9 File Offset: 0x0021E4B9
		private void <<EMPTY_NAME>>(object A_0, FormClosedEventArgs A_1)
		{
			this.OOO0oOo_.000.(null);
			Main.O0.oOO00..O.O_____00.(base.Controls);
		}

		// Token: 0x06004B41 RID: 19265 RVA: 0x002202D2 File Offset: 0x0021E4D2
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			this.oOoO0_O_o_O.O.(false, ".");
		}

		// Token: 0x06004B42 RID: 19266 RVA: 0x002202E0 File Offset: 0x0021E4E0
		private void <<EMPTY_NAME>>(bool A_0 = false, string A_1 = ".")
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
				if (!this.oOoO0_O_o_O.O.().OO.oo_O_OO..ContainsKey(this.oOoO0_O_o_O.O.().CurrentDir) || A_0)
				{
					goto IL_49;
				}
				IL_29:
				num2 = 3;
				List<string> a_ = this.oOoO0_O_o_O.O.().OO.oo_O_OO.[this.oOoO0_O_o_O.O.().CurrentDir];
				goto IL_5C;
				IL_49:
				num2 = 5;
				a_ = this.oOoO0_O_o_O.O.().GetDetailList("");
				IL_5C:
				num2 = 6;
				FTPBeforeListDetailsEventArgs ftpbeforeListDetailsEventArgs = new FTPBeforeListDetailsEventArgs(this.oOoO0_O_o_O.O.().CurrentDir, a_, this.oOoO0_O_o_O.O.().FTPName);
				IL_7C:
				num2 = 7;
				O00O0_oo_.OOoo0_00.O0o_O.(O00O0_oo_.O___.O_0OoO., "BeforeListDetails", new object[]
				{
					ftpbeforeListDetailsEventArgs
				}, true, "FTP", false);
				IL_A0:
				num2 = 8;
				string[] array = ftpbeforeListDetailsEventArgs.RemovedItems;
				IL_AB:
				num2 = 9;
				this.oOoO0_O_o_O.O.().Rows.Count = 1;
				IL_BF:
				num2 = 10;
				this.oOoO0_O_o_O.O.().BeginUpdate();
				IL_CD:
				num2 = 11;
				List<string[]>.Enumerator enumerator = ftpbeforeListDetailsEventArgs.Infos.GetEnumerator();
				while (enumerator.MoveNext())
				{
					string[] array2 = enumerator.Current;
					IL_EC:
					num2 = 12;
					if (Operators.CompareString(array2[2], "D", true) == 0)
					{
						IL_103:
						num2 = 14;
						if (Array.BinarySearch<string>(array, array2[0]) < 0)
						{
							IL_117:
							num2 = 16;
							this.oOoO0_O_o_O.O.().AddItem(string.Concat(new string[]
							{
								array2[0],
								"\t",
								array2[1],
								"\t \t",
								Conversions.ToString(1)
							}));
							IL_158:
							num2 = 17;
							this.oOoO0_O_o_O.O.().SetCellImage(this.oOoO0_O_o_O.O.().Rows.Count - 1, 0, a.ooO_O_._.().ToBitmap());
							IL_183:
							num2 = 18;
							if (Operators.CompareString(this.oOoO0_O_o_O.O.().GetData(this.oOoO0_O_o_O.O.().Rows.Count - 1, 0).ToString(), A_1, true) == 0)
							{
								IL_1B2:
								num2 = 19;
								this.oOoO0_O_o_O.O.().Row = this.oOoO0_O_o_O.O.().Rows.Count - 1;
							}
						}
					}
					IL_1D2:
					num2 = 20;
				}
				IL_1E1:
				num2 = 21;
				((IDisposable)enumerator).Dispose();
				IL_1F1:
				num2 = 22;
				List<string[]>.Enumerator enumerator2 = ftpbeforeListDetailsEventArgs.Infos.GetEnumerator();
				while (enumerator2.MoveNext())
				{
					string[] array3 = enumerator2.Current;
					IL_210:
					num2 = 23;
					if (Operators.CompareString(array3[2], "D", true) != 0)
					{
						IL_227:
						num2 = 25;
						if (Array.BinarySearch<string>(array, array3[0]) < 0)
						{
							IL_23B:
							num2 = 27;
							this.oOoO0_O_o_O.O.().AddItem(string.Concat(new string[]
							{
								array3[0],
								"\t",
								array3[1],
								"\t",
								array3[2],
								"\t",
								Conversions.ToString(2)
							}));
							IL_28B:
							num2 = 28;
							string text = array3[0];
							IL_294:
							num2 = 29;
							Bitmap bitmap = O00O0_oo_.o_Oo00o.o_O.;
							IL_29E:
							num2 = 30;
							if (text.LastIndexOf(".") > 0)
							{
								IL_2B0:
								num2 = 31;
								text = text.Substring(text.LastIndexOf(".")).ToLower();
								IL_2CD:
								num2 = 32;
								if (O00O0_oo_.O__o00o0.Ooo..ContainsKey(text))
								{
									IL_2DE:
									num2 = 33;
									bitmap = O00O0_oo_.O__o00o0.Ooo.[text];
								}
								else
								{
									IL_2F1:
									num2 = 35;
									bitmap = O0_0_O__.o0OOo__._o.(text);
									IL_2FD:
									num2 = 36;
									if (bitmap == null)
									{
										IL_304:
										num2 = 37;
										bitmap = O00O0_oo_.o_Oo00o.o_O.;
									}
									IL_30E:
									num2 = 38;
									O00O0_oo_.O__o00o0.Ooo..Add(text, bitmap);
								}
							}
							IL_31F:
							num2 = 39;
							this.oOoO0_O_o_O.O.().SetCellImage(this.oOoO0_O_o_O.O.().Rows.Count - 1, 0, bitmap);
							IL_342:
							num2 = 40;
							if (Operators.CompareString(this.oOoO0_O_o_O.O.().GetData(this.oOoO0_O_o_O.O.().Rows.Count - 1, 0).ToString(), A_1, true) == 0)
							{
								IL_371:
								num2 = 41;
								this.oOoO0_O_o_O.O.().Row = this.oOoO0_O_o_O.O.().Rows.Count - 1;
							}
						}
					}
					IL_391:
					num2 = 42;
				}
				IL_3A0:
				num2 = 43;
				((IDisposable)enumerator2).Dispose();
				IL_3B0:
				num2 = 44;
				if (Operators.CompareString(this.oOoO0_O_o_O.O.().CurrentDir, "/", true) == 0)
				{
					goto IL_45D;
				}
				IL_3CE:
				num2 = 45;
				this.oOoO0_O_o_O.O.().AddItem("..", 1);
				IL_3E3:
				num2 = 46;
				this.oOoO0_O_o_O.O.().SetData(1, 3, 0);
				IL_3FA:
				num2 = 47;
				this.oOoO0_O_o_O.O.().SetCellImage(1, 0, a.o_O_O.O.().ToBitmap());
				IL_414:
				num2 = 48;
				if (this.oOoO0_O_o_O.O.().Rows.Count <= 2 || this.oOoO0_O_o_O.O.().Rows.Selected.Count != 0)
				{
					goto IL_4A4;
				}
				IL_441:
				num2 = 49;
				this.oOoO0_O_o_O.O.().Rows[2].Selected = true;
				goto IL_4A4;
				IL_45D:
				num2 = 51;
				if (this.oOoO0_O_o_O.O.().Rows.Count <= 1 || this.oOoO0_O_o_O.O.().Rows.Selected.Count != 0)
				{
					goto IL_4A4;
				}
				IL_48A:
				num2 = 52;
				this.oOoO0_O_o_O.O.().Rows[1].Selected = true;
				IL_4A4:
				num2 = 53;
				this.oOoO0_O_o_O.O.().EndUpdate();
				IL_4B2:
				goto IL_5DC;
				IL_4B7:
				int num3 = num4 + 1;
				num4 = 0;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num3);
				IL_59D:
				goto IL_5D1;
				IL_59F:
				num4 = num2;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num);
				IL_5AF:;
			}
			catch when (endfilter(obj is Exception & num != 0 & num4 == 0))
			{
				Exception ex = (Exception)obj2;
				goto IL_59F;
			}
			IL_5D1:
			throw ProjectData.CreateProjectError(-2146828237);
			IL_5DC:
			if (num4 != 0)
			{
				ProjectData.ClearProjectError();
			}
		}

		// Token: 0x06004B43 RID: 19267 RVA: 0x002208F0 File Offset: 0x0021EAF0
		private void <<EMPTY_NAME>>(object A_0, SortColEventArgs A_1)
		{
			if (this.oOoO0_O_o_O.O.().Row > 0)
			{
				this.oOoO0_O_o_O.O.().Sort(SortFlags.Ascending, 3);
				this.oOoO0_O_o_O.O.().ShowCell(this.oOoO0_O_o_O.O.().Row, this.oOoO0_O_o_O.O.().Col);
			}
		}

		// Token: 0x06004B44 RID: 19268 RVA: 0x0022092E File Offset: 0x0021EB2E
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			this.o0o_._0.().PerformClick();
		}

		// Token: 0x06004B45 RID: 19269 RVA: 0x0022093C File Offset: 0x0021EB3C
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			int num;
			int num5;
			object obj;
			try
			{
				IL_00:
				ProjectData.ClearProjectError();
				num = 1;
				IL_07:
				int num2 = 2;
				if (this.oOoO0_O_o_O.O.().Row <= 0)
				{
					goto IL_378;
				}
				IL_1A:
				num2 = 3;
				if (Operators.CompareString(this.oOoO0_O_o_O.O.()[this.oOoO0_O_o_O.O.().Row, 3].ToString(), "2", true) != 0)
				{
					goto IL_17D;
				}
				IL_48:
				num2 = 4;
				if (!this.OOOo.___Oo.)
				{
					goto IL_10B;
				}
				IL_55:
				num2 = 5;
				int num3 = this.oOoO0_O_o_O.O.().Rows.Count - 1;
				for (int i = 1; i <= num3; i++)
				{
					IL_72:
					num2 = 6;
					if (this.oOoO0_O_o_O.O.().Rows[i].Selected)
					{
						IL_8D:
						num2 = 7;
						if (Operators.CompareString(this.oOoO0_O_o_O.O.()[i, 3].ToString(), "2", true) != 0)
						{
							goto IL_378;
						}
						IL_B2:
						num2 = 10;
						this.OOOo.___Oo..Add(this.oOoO0_O_o_O.O.().CurrentDir.TrimEnd(new char[]
						{
							'/'
						}) + "/" + this.oOoO0_O_o_O.O.()[i, 0].ToString());
					}
					IL_F8:
					num2 = 11;
				}
				goto IL_15A;
				IL_10B:
				num2 = 13;
				this.OOOo.___Oo..Add(this.oOoO0_O_o_O.O.().CurrentDir.TrimEnd(new char[]
				{
					'/'
				}) + "/" + this.oOoO0_O_o_O.O.()[this.oOoO0_O_o_O.O.().Row, 0].ToString());
				IL_15A:
				num2 = 14;
				if (this.OOOo.___Oo..Count <= 0)
				{
					goto IL_378;
				}
				IL_16E:
				num2 = 15;
				base.DialogResult = DialogResult.OK;
				goto IL_378;
				IL_17D:
				num2 = 17;
				if (Operators.CompareString(this.oOoO0_O_o_O.O.()[this.oOoO0_O_o_O.O.().Row, 3].ToString(), "1", true) != 0)
				{
					goto IL_23F;
				}
				IL_1AC:
				num2 = 18;
				string text = this.oOoO0_O_o_O.O.()[this.oOoO0_O_o_O.O.().Row, 0].ToString();
				IL_1CD:
				num2 = 19;
				if (!this.O00Oo._.(this.oOoO0_O_o_O.O.().CurrentDir.TrimEnd(new char[]
				{
					'/'
				}) + "/" + text))
				{
					goto IL_378;
				}
				IL_202:
				num2 = 21;
				this.oOoO0_O_o_O.O.().ChangeDir(text);
				IL_212:
				num2 = 22;
				this.oOoO0_O_o_O.O.(false, ".");
				IL_221:
				num2 = 23;
				this.oOoO0_O_o_O.O.().Value = this.oOoO0_O_o_O.O.().CurrentDir;
				goto IL_378;
				IL_23F:
				num2 = 25;
				if (Operators.CompareString(this.oOoO0_O_o_O.O.()[this.oOoO0_O_o_O.O.().Row, 3].ToString(), "0", true) != 0)
				{
					goto IL_378;
				}
				IL_26E:
				num2 = 26;
				string text2 = this.oOoO0_O_o_O.O.().CurrentDir;
				IL_27E:
				num2 = 27;
				string[] array = text2.Split(new char[]
				{
					'/'
				}, StringSplitOptions.RemoveEmptyEntries);
				IL_296:
				num2 = 28;
				if (array.Length <= 0)
				{
					goto IL_350;
				}
				IL_2A3:
				num2 = 29;
				text2 = text2.Substring(0, text2.LastIndexOf("/") + 1);
				IL_2BE:
				num2 = 30;
				if (Operators.CompareString(this.oOoO0_O_o_O.O.().RootDir, "", true) <= 0)
				{
					goto IL_322;
				}
				IL_2DA:
				num2 = 31;
				if (text2.Length >= this.oOoO0_O_o_O.O.().RootDir.Length || !this.oOoO0_O_o_O.O.().RootDir.StartsWith(text2))
				{
					goto IL_322;
				}
				IL_30A:
				num2 = 32;
				MessageBox.Show("您无权访问上级目录！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
				goto IL_378;
				IL_322:
				num2 = 34;
				if (!this.O00Oo._.(text2))
				{
					goto IL_378;
				}
				IL_32F:
				num2 = 36;
				this.oOoO0_O_o_O.O.().ChangeDir(text2);
				IL_33F:
				num2 = 37;
				this.oOoO0_O_o_O.O.(false, ".");
				goto IL_35F;
				IL_350:
				num2 = 39;
				this.oOoO0_O_o_O.O.(false, ".");
				IL_35F:
				num2 = 40;
				this.oOoO0_O_o_O.O.().Value = this.oOoO0_O_o_O.O.().CurrentDir;
				IL_378:
				goto IL_46E;
				IL_37D:
				int num4 = num5 + 1;
				num5 = 0;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num4);
				IL_42F:
				goto IL_463;
				IL_431:
				num5 = num2;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num);
				IL_441:;
			}
			catch when (endfilter(obj is Exception & num != 0 & num5 == 0))
			{
				Exception ex = (Exception)obj2;
				goto IL_431;
			}
			IL_463:
			throw ProjectData.CreateProjectError(-2146828237);
			IL_46E:
			if (num5 != 0)
			{
				ProjectData.ClearProjectError();
			}
		}

		// Token: 0x06004B46 RID: 19270 RVA: 0x00220DDC File Offset: 0x0021EFDC
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			base.DialogResult = DialogResult.Cancel;
		}

		// Token: 0x06004B47 RID: 19271 RVA: 0x00220DE5 File Offset: 0x0021EFE5
		private void <<EMPTY_NAME>>()
		{
			this.oOoO0_O_o_O.O.(false, ".");
		}

		// Token: 0x06004B48 RID: 19272 RVA: 0x00220DF4 File Offset: 0x0021EFF4
		private void <<EMPTY_NAME>>(string A_0, string A_1)
		{
			if (!this.OO0o.o0.)
			{
				this.oOoO0_O_o_O.O.().AppendText(string.Concat(new string[]
				{
					"[",
					Strings.Format(DateTime.Now, "HH:mm:ss"),
					"] ",
					A_0,
					",服务器返回信息:",
					A_1
				}));
				this.oOoO0_O_o_O.O.().AppendText("\r\n");
			}
		}

		// Token: 0x06004B49 RID: 19273 RVA: 0x00220E68 File Offset: 0x0021F068
		private void <<EMPTY_NAME>>(string A_0)
		{
			if (!this.OO0o.o0. && base.Visible)
			{
				this.oOoO0_O_o_O.O.().AppendText("[" + Strings.Format(DateTime.Now, "HH:mm:ss") + "] " + A_0);
				this.oOoO0_O_o_O.O.().AppendText("\r\n");
			}
		}

		// Token: 0x06004B4A RID: 19274 RVA: 0x00220EC4 File Offset: 0x0021F0C4
		private void <<EMPTY_NAME>>(object A_0, KeyEventArgs A_1)
		{
			int num;
			int num7;
			object obj;
			try
			{
				IL_00:
				ProjectData.ClearProjectError();
				num = 1;
				IL_07:
				int num2 = 2;
				if (A_1.KeyCode != Keys.Delete)
				{
					goto IL_197;
				}
				IL_16:
				num2 = 3;
				C1FlexGrid c1FlexGrid = this.oOoO0_O_o_O.O.();
				IL_1F:
				num2 = 4;
				int num3 = c1FlexGrid.Rows.Count - 1;
				int num4;
				for (int i = 1; i <= num3; i++)
				{
					IL_35:
					num2 = 5;
					if (c1FlexGrid.Rows[i].Selected)
					{
						IL_4B:
						num2 = 6;
						string left = c1FlexGrid.GetData(i, 3).ToString();
						IL_5D:
						num2 = 7;
						if (Operators.CompareString(left, "1", true) == 0 || Operators.CompareString(left, "2", true) == 0)
						{
							IL_7D:
							num2 = 8;
							num4++;
						}
					}
					IL_85:
					num2 = 9;
				}
				IL_94:
				num2 = 10;
				if (num4 == 0)
				{
					goto IL_197;
				}
				IL_9E:
				num2 = 13;
				if (MessageBox.Show("确定要删除选定项目吗？", "提示", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
				{
					goto IL_197;
				}
				IL_B9:
				num2 = 15;
				int num5 = c1FlexGrid.Rows.Count - 1;
				for (int j = 1; j <= num5; j++)
				{
					IL_D3:
					num2 = 16;
					if (c1FlexGrid.Rows[j].Selected)
					{
						IL_ED:
						num2 = 17;
						if (Operators.CompareString(c1FlexGrid.GetData(j, 3).ToString(), "1", true) == 0)
						{
							IL_10B:
							num2 = 18;
							string dirName = c1FlexGrid.GetData(j, 0).ToString();
							IL_11E:
							num2 = 19;
							this.oOoO0_O_o_O.O.().DeleteDir(dirName, true);
						}
						else
						{
							IL_132:
							num2 = 21;
							if (Operators.CompareString(c1FlexGrid.GetData(j, 3).ToString(), "2", true) == 0)
							{
								IL_150:
								num2 = 22;
								string fileName = c1FlexGrid.GetData(j, 0).ToString();
								IL_163:
								num2 = 23;
								this.oOoO0_O_o_O.O.().DeleteFile(fileName);
							}
						}
					}
					IL_174:
					num2 = 24;
				}
				IL_186:
				num2 = 25;
				this.oOoO0_O_o_O.O.(true, ".");
				IL_195:
				c1FlexGrid = null;
				IL_197:
				goto IL_255;
				IL_19C:
				int num6 = num7 + 1;
				num7 = 0;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num6);
				IL_216:
				goto IL_24A;
				IL_218:
				num7 = num2;
				@switch(ICSharpCode.Decompiler.ILAst.ILLabel[], num);
				IL_228:;
			}
			catch when (endfilter(obj is Exception & num != 0 & num7 == 0))
			{
				Exception ex = (Exception)obj2;
				goto IL_218;
			}
			IL_24A:
			throw ProjectData.CreateProjectError(-2146828237);
			IL_255:
			if (num7 != 0)
			{
				ProjectData.ClearProjectError();
			}
		}

		// Token: 0x06004B4B RID: 19275 RVA: 0x0022114C File Offset: 0x0021F34C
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

		// Token: 0x06004B4C RID: 19276 RVA: 0x002211E8 File Offset: 0x0021F3E8
		private void <<EMPTY_NAME>>(object A_0, KeyEventArgs A_1)
		{
			A_1.Handled = true;
		}

		// Token: 0x06004B4D RID: 19277 RVA: 0x002211F1 File Offset: 0x0021F3F1
		private void <<EMPTY_NAME>>(object A_0, KeyPressEventArgs A_1)
		{
			A_1.Handled = true;
		}

		// Token: 0x06004B4E RID: 19278 RVA: 0x002211FC File Offset: 0x0021F3FC
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			this.oOoO0_O_o_O.O.().Focus();
			string text = this.oOoO0_O_o_O.O.().SelectedItem.ToString();
			if (Operators.CompareString(this.oOoO0_O_o_O.O.().CurrentDir.Trim(new char[]
			{
				'/'
			}), text.Trim(new char[]
			{
				'/'
			}), true) != 0)
			{
				if (Operators.CompareString(this.oOoO0_O_o_O.O.().RootDir, "", true) > 0 && text.Length < this.oOoO0_O_o_O.O.().RootDir.Length && this.oOoO0_O_o_O.O.().RootDir.StartsWith(text))
				{
					this.oOoO0_O_o_O.O.().SelectedItem = this.oOoO0_O_o_O.O.().CurrentDir + "/";
					MessageBox.Show("您无权访问此目录！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
					return;
				}
				if (this.O00Oo._.(text))
				{
					this.oOoO0_O_o_O.O.().ChangeDir(text);
					this.oOoO0_O_o_O.O.(false, ".");
				}
			}
		}

		// Token: 0x06004B4F RID: 19279 RVA: 0x002212F8 File Offset: 0x0021F4F8
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			string[] array = this.oOoO0_O_o_O.O.().Text.Split(new char[]
			{
				'/'
			}, StringSplitOptions.RemoveEmptyEntries);
			this.oOoO0_O_o_O.O.().Items.Clear();
			this.oOoO0_O_o_O.O.().Items.Add("/");
			string text = "/";
			foreach (string str in array)
			{
				text = text + str + "/";
				this.oOoO0_O_o_O.O.().Items.Add(text);
			}
		}

		// Token: 0x06004B50 RID: 19280 RVA: 0x0022137F File Offset: 0x0021F57F
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			this.oOoO0_O_o_O.O.(true, ".");
		}

		// Token: 0x06004B51 RID: 19281 RVA: 0x00221390 File Offset: 0x0021F590
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			OpenFileDialog openFileDialog = new OpenFileDialog();
			if (openFileDialog.ShowDialog() == DialogResult.OK)
			{
				string fileName = openFileDialog.FileName;
				FTPUploadEventArgs ftpuploadEventArgs = new FTPUploadEventArgs(fileName, this.oOoO0_O_o_O.O.().CurrentDir, this.oOoO0_O_o_O.O.().FTPName);
				O00O0_oo_.OOoo0_00.O0o_O.(O00O0_oo_.O___.O_0OoO., "BeforeUpload", new object[]
				{
					ftpuploadEventArgs
				}, true, "FTP", false);
				if (!ftpuploadEventArgs.CancelAll && !ftpuploadEventArgs.Cancel)
				{
					string name = OO_00oOO.FileSys.GetName(openFileDialog.FileName);
					int num = this.oOoO0_O_o_O.O.().Rows.Count - 1;
					for (int i = 1; i <= num; i++)
					{
						if (Operators.CompareString(this.oOoO0_O_o_O.O.().GetData(i, 0).ToString(), name, true) == 0 && MessageBox.Show("文件\"" + name + "\"已经存在，是否覆盖?", "提示", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
						{
							return;
						}
					}
					string text = "/" + this.oOoO0_O_o_O.O.().CurrentDir.Trim(new char[]
					{
						'/'
					}) + "/" + OO_00oOO.FileSys.GetName(fileName);
					new FileInfo(fileName);
					if (text.StartsWith("//"))
					{
						text = text.Substring(1);
					}
					this.OO0o.o0. = true;
					if (this.oOoO0_O_o_O.O.().Upload(fileName, text, true))
					{
						this.oOoO0_O_o_O.O.(true, OO_00oOO.FileSys.GetName(fileName));
						O00O0_oo_.OOoo0_00.O0o_O.(O00O0_oo_.O___.O_0OoO., "AfterUpload", new object[]
						{
							ftpuploadEventArgs
						}, true, "FTP", false);
					}
					this.OO0o.o0. = false;
				}
			}
		}

		// Token: 0x06004B52 RID: 19282 RVA: 0x00221528 File Offset: 0x0021F728
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			O\u3000\u3000\u3000\u3002\u3000\u3002 o_u3000_u3000_u3000_u3002_u3000_u = new O\u3000\u3000\u3000\u3002\u3000\u3002("新建目录", "输入目录名称:", "");
			if (o_u3000_u3000_u3000_u3002_u3000_u.ShowDialog() == DialogResult.OK && Operators.CompareString(o_u3000_u3000_u3000_u3002_u3000_u.Value, "", true) > 0)
			{
				string a_ = this.oOoO0_O_o_O.O.().CurrentDir.TrimEnd(new char[]
				{
					'/'
				}) + "/" + o_u3000_u3000_u3000_u3002_u3000_u.Value;
				FTPFolderEventArgs ftpfolderEventArgs = new FTPFolderEventArgs(a_, this.oOoO0_O_o_O.O.().FTPName);
				O00O0_oo_.OOoo0_00.O0o_O.(O00O0_oo_.O___.O_0OoO., "BeforeCreateFolder", new object[]
				{
					ftpfolderEventArgs
				}, true, "FTP", false);
				if (!ftpfolderEventArgs.Cancel && this.oOoO0_O_o_O.O.().MakeDir(o_u3000_u3000_u3000_u3002_u3000_u.Value))
				{
					this.oOoO0_O_o_O.O.(true, o_u3000_u3000_u3000_u3002_u3000_u.Value);
					O00O0_oo_.OOoo0_00.O0o_O.(O00O0_oo_.O___.O_0OoO., "AfterCreateFolder", new object[]
					{
						ftpfolderEventArgs
					}, true, "FTP", false);
				}
			}
		}

		// Token: 0x06004B53 RID: 19283 RVA: 0x00221618 File Offset: 0x0021F818
		private bool <<EMPTY_NAME>>(string A_0)
		{
			FTPFolderEventArgs ftpfolderEventArgs = new FTPFolderEventArgs(A_0, this.oOoO0_O_o_O.O.().FTPName);
			O00O0_oo_.OOoo0_00.O0o_O.(O00O0_oo_.O___.O_0OoO., "BeforeEnterFolder", new object[]
			{
				ftpfolderEventArgs
			}, true, "FTP", false);
			return !ftpfolderEventArgs.Cancel;
		}

		// Token: 0x04001E85 RID: 7813
		private IContainer <<EMPTY_NAME>>;

		// Token: 0x04001E86 RID: 7814
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x04001E87 RID: 7815
		[CompilerGenerated]
		private C1FlexGrid <<EMPTY_NAME>>;

		// Token: 0x04001E88 RID: 7816
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x04001E89 RID: 7817
		[CompilerGenerated]
		private C1TextBox <<EMPTY_NAME>>;

		// Token: 0x04001E8A RID: 7818
		[CompilerGenerated]
		private Label <<EMPTY_NAME>>;

		// Token: 0x04001E8B RID: 7819
		[CompilerGenerated]
		private C1ComboBox <<EMPTY_NAME>>;

		// Token: 0x04001E8C RID: 7820
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x04001E8D RID: 7821
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x04001E8E RID: 7822
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x04001E8F RID: 7823
		[CompilerGenerated]
		private FTPClient <<EMPTY_NAME>>;

		// Token: 0x04001E90 RID: 7824
		internal List<string> <<EMPTY_NAME>>;

		// Token: 0x04001E91 RID: 7825
		internal bool <<EMPTY_NAME>>;

		// Token: 0x04001E92 RID: 7826
		private bool <<EMPTY_NAME>>;
	}
}
