using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using C1.Win.C1FlexGrid;
using C1.Win.C1FlexGrid.Util.BaseControls;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x02000283 RID: 643
	[DesignerGenerated]
	internal class O_Oo : UserControl
	{
		// Token: 0x0600203F RID: 8255 RVA: 0x000DFC73 File Offset: 0x000DDE73
		[DebuggerNonUserCode]
		protected override void Dispose(bool disposing)
		{
			if (disposing && this.Ooo.0_0oOo_. != null)
			{
				this.Ooo.0_0oOo_..Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x06002040 RID: 8256 RVA: 0x000DFC94 File Offset: 0x000DDE94
		[DebuggerStepThrough]
		private void <<EMPTY_NAME>>()
		{
			this.Ooo.0_0oOo_. = new Container();
			this.o00_oo.0.(new ContextMenuStrip(this.Ooo.0_0oOo_.));
			this.O._OO0.(new ToolStripMenuItem());
			this.OooO_.0.(new ToolStripMenuItem());
			this.o00_oo.0.(new ToolStripMenuItem());
			this.OOooo_O_.Oo.(new SplitContainer());
			this.o00_oo.0.(new Label());
			this.o00_oo.0.(new o_0_o());
			this.o0o0.OO.().SuspendLayout();
			this.o0o0.OO.().Panel1.SuspendLayout();
			this.o0o0.OO.().Panel2.SuspendLayout();
			this.o0o0.OO.().SuspendLayout();
			((ISupportInitialize)this.o0o0.OO.()).BeginInit();
			base.SuspendLayout();
			this.o0o0.OO.().Items.AddRange(new ToolStripItem[]
			{
				this.O__O__o.0o0__.(),
				this.oOo0_0o.o_.(),
				this.o0o0.OO.()
			});
			this.o0o0.OO.().Name = "ContextMenuStrip1";
			this.o0o0.OO.().Size = new Size(101, 70);
			this.O__O__o.0o0__.().Name = "DeleteMenuItem";
			this.O__O__o.0o0__.().Size = new Size(100, 22);
			this.O__O__o.0o0__.().Text = "删除";
			this.oOo0_0o.o_.().Name = "MoveUpMenuItem";
			this.oOo0_0o.o_.().Size = new Size(100, 22);
			this.oOo0_0o.o_.().Text = "上移";
			this.o0o0.OO.().Name = "MoveDownMenuItem";
			this.o0o0.OO.().Size = new Size(100, 22);
			this.o0o0.OO.().Text = "下移";
			this.o0o0.OO.().Dock = DockStyle.Fill;
			this.o0o0.OO.().FixedPanel = FixedPanel.Panel2;
			this.o0o0.OO.().Location = new Point(0, 0);
			this.o0o0.OO.().Name = "SplitContainer1";
			this.o0o0.OO.().Orientation = Orientation.Horizontal;
			this.o0o0.OO.().Panel1.Controls.Add(this.o0o0.OO.());
			this.o0o0.OO.().Panel2.Controls.Add(this.o0o0.OO.());
			this.o0o0.OO.().Size = new Size(523, 333);
			this.o0o0.OO.().SplitterDistance = 267;
			this.o0o0.OO.().TabIndex = 7;
			this.o0o0.OO.().BorderStyle = BorderStyle.Fixed3D;
			this.o0o0.OO.().Dock = DockStyle.Fill;
			this.o0o0.OO.().Location = new Point(0, 0);
			this.o0o0.OO.().Name = "Description";
			this.o0o0.OO.().Size = new Size(523, 62);
			this.o0o0.OO.().TabIndex = 0;
			this.o0o0.OO.().Text = "提示:表设计器只能增加数据列，表达式列请执行\"列\"菜单下的\"增加列→表达式列\"命令来增加。列标题是列名更具描述性的表述，通常无需设置。";
			this.o0o0.OO.().AllowAddNew = true;
			this.o0o0.OO.().AllowDelete = true;
			this.o0o0.OO.().AllowSorting = AllowSortingEnum.None;
			this.o0o0.OO.().BorderStyle = C1.Win.C1FlexGrid.Util.BaseControls.BorderStyleEnum.Light3D;
			this.o0o0.OO.().ColumnInfo = "10,1,0,0,0,0,Columns:";
			this.o0o0.OO.().ContextMenuStrip = this.o0o0.OO.();
			this.o0o0.OO.().Dock = DockStyle.Fill;
			this.o0o0.OO.().ExtendLastCol = true;
			this.o0o0.OO.().Location = new Point(0, 0);
			this.o0o0.OO.().Name = "C1FlexGrid1";
			this.o0o0.OO.().Rows.DefaultSize = 21;
			this.o0o0.OO.().SelectionMode = SelectionModeEnum.ListBox;
			this.o0o0.OO.().Size = new Size(523, 267);
			this.o0o0.OO.().TabIndex = 6;
			this.o0o0.OO.().VisualStyle = VisualStyle.Office2010Silver;
			base.AutoScaleDimensions = new SizeF(6f, 12f);
			base.AutoScaleMode = AutoScaleMode.Font;
			base.Controls.Add(this.o0o0.OO.());
			base.Name = "OO.....o";
			base.Size = new Size(523, 333);
			this.o0o0.OO.().ResumeLayout(false);
			this.o0o0.OO.().Panel1.ResumeLayout(false);
			this.o0o0.OO.().Panel2.ResumeLayout(false);
			this.o0o0.OO.().ResumeLayout(false);
			((ISupportInitialize)this.o0o0.OO.()).EndInit();
			base.ResumeLayout(false);
		}

		// Token: 0x06002041 RID: 8257 RVA: 0x000E00CA File Offset: 0x000DE2CA
		[CompilerGenerated]
		internal virtual o_0_o <<EMPTY_NAME>>()
		{
			return this.OOooo_O_.Oo.;
		}

		// Token: 0x06002042 RID: 8258 RVA: 0x000E00D4 File Offset: 0x000DE2D4
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(o_0_o A_0)
		{
			RowColEventHandler value = new RowColEventHandler(this.o.OOoOo0O_0__O.);
			RowColEventHandler value2 = new RowColEventHandler(this.O0.O0oo0OO.);
			RowColEventHandler value3 = new RowColEventHandler(this.O0_0O0_.0.);
			RangeEventHandler value4 = new RangeEventHandler(this.o___0oO.0_.);
			RowColEventHandler value5 = new RowColEventHandler(this.oOOOOOo_.OO_.);
			MouseEventHandler value6 = new MouseEventHandler(this.o___0oO.0_.);
			RowColEventHandler value7 = new RowColEventHandler(this.o___0oO.0_.);
			ValidateEditEventHandler value8 = new ValidateEditEventHandler(this.o___0oO.0_.);
			PreviewKeyDownEventHandler value9 = new PreviewKeyDownEventHandler(this.o___0oO.0_.);
			o_0_o ooooo_O_.Oo. = this.OOooo_O_.Oo.;
			if (ooooo_O_.Oo. != null)
			{
				ooooo_O_.Oo..AfterAddRow -= value;
				ooooo_O_.Oo..AfterDeleteRow -= value2;
				ooooo_O_.Oo..AfterEdit -= value3;
				ooooo_O_.Oo..AfterRowColChange -= value4;
				ooooo_O_.Oo..BeforeEdit -= value5;
				ooooo_O_.Oo..MouseUp -= value6;
				ooooo_O_.Oo..SetupEditor -= value7;
				ooooo_O_.Oo..ValidateEdit -= value8;
				ooooo_O_.Oo..PreviewKeyDown -= value9;
			}
			this.OOooo_O_.Oo. = A_0;
			ooooo_O_.Oo. = this.OOooo_O_.Oo.;
			if (ooooo_O_.Oo. != null)
			{
				ooooo_O_.Oo..AfterAddRow += value;
				ooooo_O_.Oo..AfterDeleteRow += value2;
				ooooo_O_.Oo..AfterEdit += value3;
				ooooo_O_.Oo..AfterRowColChange += value4;
				ooooo_O_.Oo..BeforeEdit += value5;
				ooooo_O_.Oo..MouseUp += value6;
				ooooo_O_.Oo..SetupEditor += value7;
				ooooo_O_.Oo..ValidateEdit += value8;
				ooooo_O_.Oo..PreviewKeyDown += value9;
			}
		}

		// Token: 0x06002043 RID: 8259 RVA: 0x000E0214 File Offset: 0x000DE414
		[CompilerGenerated]
		internal virtual SplitContainer <<EMPTY_NAME>>()
		{
			return this.OOooo_O_.Oo.;
		}

		// Token: 0x06002044 RID: 8260 RVA: 0x000E021C File Offset: 0x000DE41C
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(SplitContainer A_0)
		{
			this.OOooo_O_.Oo. = A_0;
		}

		// Token: 0x06002045 RID: 8261 RVA: 0x000E0225 File Offset: 0x000DE425
		[CompilerGenerated]
		internal virtual Label <<EMPTY_NAME>>()
		{
			return this.OOooo_O_.Oo.;
		}

		// Token: 0x06002046 RID: 8262 RVA: 0x000E022D File Offset: 0x000DE42D
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(Label A_0)
		{
			this.OOooo_O_.Oo. = A_0;
		}

		// Token: 0x06002047 RID: 8263 RVA: 0x000E0236 File Offset: 0x000DE436
		[CompilerGenerated]
		internal virtual ContextMenuStrip <<EMPTY_NAME>>()
		{
			return this.OOooo_O_.Oo.;
		}

		// Token: 0x06002048 RID: 8264 RVA: 0x000E023E File Offset: 0x000DE43E
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(ContextMenuStrip A_0)
		{
			this.OOooo_O_.Oo. = A_0;
		}

		// Token: 0x06002049 RID: 8265 RVA: 0x000E0248 File Offset: 0x000DE448
		[CompilerGenerated]
		internal virtual ToolStripMenuItem <<EMPTY_NAME>>()
		{
			return this.OOooo_O_.Oo.;
		}

		// Token: 0x0600204A RID: 8266 RVA: 0x000E025C File Offset: 0x000DE45C
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(ToolStripMenuItem A_0)
		{
			for (;;)
			{
				EventHandler value = new EventHandler(this.oOOOOOo_.OO_.);
				ToolStripMenuItem ooooo_O_.Oo. = this.OOooo_O_.Oo.;
				int num = 5;
				for (;;)
				{
					switch (num)
					{
					case 0:
						if (ooooo_O_.Oo. != null)
						{
							num = 4;
							continue;
						}
						return;
					case 1:
						ooooo_O_.Oo..Click -= value;
						num = 3;
						continue;
					case 2:
						return;
					case 3:
						goto IL_62;
					case 4:
						ooooo_O_.Oo..Click += value;
						num = 2;
						continue;
					case 5:
						if (true)
						{
						}
						if (ooooo_O_.Oo. != null)
						{
							num = 1;
							continue;
						}
						goto IL_62;
					}
					break;
					IL_62:
					this.OOooo_O_.Oo. = A_0;
					ooooo_O_.Oo. = this.OOooo_O_.Oo.;
					num = 0;
				}
			}
		}

		// Token: 0x0600204B RID: 8267 RVA: 0x000E0308 File Offset: 0x000DE508
		[CompilerGenerated]
		internal virtual ToolStripMenuItem <<EMPTY_NAME>>()
		{
			return this.oOoO00.o__o.;
		}

		// Token: 0x0600204C RID: 8268 RVA: 0x000E031C File Offset: 0x000DE51C
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(ToolStripMenuItem A_0)
		{
			for (;;)
			{
				EventHandler value = new EventHandler(this.ooOO0o0o.o_.);
				ToolStripMenuItem toolStripMenuItem = this.oOoO00.o__o.;
				int num = 4;
				for (;;)
				{
					switch (num)
					{
					case 0:
						if (toolStripMenuItem != null)
						{
							num = 5;
							continue;
						}
						return;
					case 1:
						goto IL_62;
					case 2:
						return;
					case 3:
						toolStripMenuItem.Click -= value;
						num = 1;
						continue;
					case 4:
						if (toolStripMenuItem != null)
						{
							if (true)
							{
							}
							num = 3;
							continue;
						}
						goto IL_62;
					case 5:
						toolStripMenuItem.Click += value;
						num = 2;
						continue;
					}
					break;
					IL_62:
					this.oOoO00.o__o. = A_0;
					toolStripMenuItem = this.oOoO00.o__o.;
					num = 0;
				}
			}
		}

		// Token: 0x0600204D RID: 8269 RVA: 0x000E03C8 File Offset: 0x000DE5C8
		[CompilerGenerated]
		internal virtual ToolStripMenuItem <<EMPTY_NAME>>()
		{
			return this.OooO_.0.;
		}

		// Token: 0x0600204E RID: 8270 RVA: 0x000E03DC File Offset: 0x000DE5DC
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(ToolStripMenuItem A_0)
		{
			for (;;)
			{
				EventHandler value = new EventHandler(this.ooOO_.oO0.);
				ToolStripMenuItem oooO_.0. = this.OooO_.0.;
				int num = 2;
				for (;;)
				{
					switch (num)
					{
					case 0:
						oooO_.0..Click += value;
						num = 4;
						continue;
					case 1:
						if (oooO_.0. != null)
						{
							num = 0;
							continue;
						}
						return;
					case 2:
						if (oooO_.0. != null)
						{
							num = 3;
							continue;
						}
						goto IL_5A;
					case 3:
						if (true)
						{
						}
						oooO_.0..Click -= value;
						num = 5;
						continue;
					case 4:
						return;
					case 5:
						goto IL_5A;
					}
					break;
					IL_5A:
					this.OooO_.0. = A_0;
					oooO_.0. = this.OooO_.0.;
					num = 1;
				}
			}
		}

		// Token: 0x0600204F RID: 8271 RVA: 0x000E0484 File Offset: 0x000DE684
		private void <<EMPTY_NAME>>(object A_0, RowColEventArgs A_1)
		{
			this.o0o0.OO.().Rows[A_1.Row]["类型"] = ColumnDataTypeEnum.String;
			this.o0o0.OO.().Rows[A_1.Row]["长度"] = 16;
			this.o00_oo.0.();
		}

		// Token: 0x06002050 RID: 8272 RVA: 0x000E04E8 File Offset: 0x000DE6E8
		private void <<EMPTY_NAME>>(object A_0, RowColEventArgs A_1)
		{
			this.o00_oo.0.();
		}

		// Token: 0x06002051 RID: 8273 RVA: 0x000E04F0 File Offset: 0x000DE6F0
		private void <<EMPTY_NAME>>(object A_0, RowColEventArgs A_1)
		{
			try
			{
				this.Ooo.0_0oOo_..DefaultView[this.o0o0.OO.().Rows[A_1.Row].DataIndex].EndEdit();
				if (Operators.CompareString(this.o0o0.OO.().Cols[A_1.Col].Name, "类型", true) == 0)
				{
					if (Conversions.ToInteger(this.o0o0.OO.()[A_1.Row, "类型"]) == 202)
					{
						this.o0o0.OO.()[A_1.Row, "长度"] = 16;
					}
					else
					{
						this.o0o0.OO.()[A_1.Row, "长度"] = DBNull.Value;
					}
					this.o00_oo.0.();
				}
				if (A_1.Row == this.o0o0.OO.().Rows.Count - 2)
				{
					this.o0o0.OO.().TopRow = this.o0o0.OO.().Rows.Count - 1;
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message, "提示", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
			}
		}

		// Token: 0x06002052 RID: 8274 RVA: 0x000E0624 File Offset: 0x000DE824
		private void <<EMPTY_NAME>>()
		{
			if (this.o0o0.OO.().Row >= 1)
			{
				o_0_o o_0_o = this.o0o0.OO.();
				if (o_0_o[o_0_o.Row, "类型"] == DBNull.Value)
				{
					this.o0o0.OO.().Text = "";
				}
				else
				{
					this.o0o0.OO.().Text = O0_0_O__.oO.0oO_0O.((ColumnDataTypeEnum)Conversions.ToInteger(o_0_o[o_0_o.Row, "类型"]));
				}
			}
		}

		// Token: 0x06002053 RID: 8275 RVA: 0x000E0698 File Offset: 0x000DE898
		private void <<EMPTY_NAME>>(object A_0, RangeEventArgs A_1)
		{
			if (A_1.NewRange.r1 != A_1.OldRange.r1)
			{
				this.o00_oo.0.();
			}
			if (Operators.CompareString(this.o0o0.OO.().Cols[this.o0o0.OO.().Col].Name, "长度", true) == 0)
			{
				this.o0o0.OO.().ImeMode = ImeMode.Close;
			}
			else
			{
				this.o0o0.OO.().ImeMode = ImeMode.NoControl;
			}
			if (Operators.CompareString(this.o0o0.OO.().Cols[this.o0o0.OO.().Col].Name, "列名", true) == 0 && this.o0o0.OO.().Row > 0)
			{
				MouseButtons mouseButtons = Control.MouseButtons;
			}
		}

		// Token: 0x06002054 RID: 8276 RVA: 0x000E0752 File Offset: 0x000DE952
		public O_Oo()
		{
			base.Load += this.OOooo_O_.Oo.;
			this.Ooo.0_0oOo_. = new DataTable();
			this.oOo0_0o.o_.();
			this.o0o0.OO.().Rows.DefaultSize = 21;
		}

		// Token: 0x06002055 RID: 8277 RVA: 0x000E0790 File Offset: 0x000DE990
		internal void <<EMPTY_NAME>>()
		{
			this.Ooo.0_0oOo_..Columns.Add("ID", typeof(int));
			this.Ooo.0_0oOo_..Columns.Add("列名", typeof(string));
			this.Ooo.0_0oOo_..Columns.Add("类型", typeof(ColumnDataTypeEnum));
			this.Ooo.0_0oOo_..Columns.Add("长度", typeof(byte));
			this.Ooo.0_0oOo_..Columns.Add("标题", typeof(string));
			this.Ooo.0_0oOo_..Columns["列名"].MaxLength = 64;
			this.Ooo.0_0oOo_..Columns["列名"].Unique = true;
			this.Ooo.0_0oOo_..Columns["ID"].AutoIncrement = true;
			this.Ooo.0_0oOo_..DefaultView.Sort = "ID";
			this.o0o0.OO.().DataSource = this.Ooo.0_0oOo_.;
			this.o0o0.OO.().Cols.Remove("ID");
			this.Ooo.0_0oOo_. = (CurrencyManager)this.BindingContext[this.Ooo.0_0oOo_.];
			this.O.oo0_0O.();
			this.o0o0.OO.().Cols["列名"].Width = 120;
			this.o0o0.OO.().Cols["类型"].Width = 80;
			this.o0o0.OO.().Cols["长度"].Width = 40;
			this.o0o0.OO.().Cols["标题"].Width = 10;
			this.o0o0.OO.().ExtendLastCol = true;
		}

		// Token: 0x06002056 RID: 8278 RVA: 0x000E096C File Offset: 0x000DEB6C
		internal void <<EMPTY_NAME>>()
		{
			ListDictionary listDictionary = new ListDictionary();
			listDictionary.Add(ColumnDataTypeEnum.String, "字符");
			listDictionary.Add(ColumnDataTypeEnum.DateTime, "日期时间");
			listDictionary.Add(ColumnDataTypeEnum.Boolean, "逻辑");
			listDictionary.Add(ColumnDataTypeEnum.Integer, "整数");
			if (!this.Ooo.0_0oOo_.)
			{
				listDictionary.Add(ColumnDataTypeEnum.Long, "长整数");
			}
			listDictionary.Add(ColumnDataTypeEnum.Short, "短整数");
			listDictionary.Add(ColumnDataTypeEnum.Byte, "微整数");
			listDictionary.Add(ColumnDataTypeEnum.Double, "双精度小数");
			listDictionary.Add(ColumnDataTypeEnum.Single, "单精度小数");
			listDictionary.Add(ColumnDataTypeEnum.Decimal, "高精度小数");
			listDictionary.Add(ColumnDataTypeEnum.Text, "备注");
			this.o0o0.OO.().Cols["类型"].DataMap = listDictionary;
		}

		// Token: 0x06002057 RID: 8279 RVA: 0x000E0A6C File Offset: 0x000DEC6C
		private void <<EMPTY_NAME>>(object A_0, RowColEventArgs A_1)
		{
			if (A_1.Row != 0 && Operators.CompareString(this.o0o0.OO.().Cols[A_1.Col].Name, "长度", true) == 0 && Conversions.ToInteger(this.o0o0.OO.()[A_1.Row, "类型"]) != 202)
			{
				A_1.Cancel = true;
			}
		}

		// Token: 0x06002058 RID: 8280 RVA: 0x000E0AD4 File Offset: 0x000DECD4
		private void <<EMPTY_NAME>>(object A_0, MouseEventArgs A_1)
		{
			if (Operators.CompareString(this.o0o0.OO.().Cols[this.o0o0.OO.().Col].Name, "列名", true) == 0 && this.o0o0.OO.().Selection.IsSingleCell && this.o0o0.OO.().Row > 0)
			{
				MouseButtons mouseButtons = Control.MouseButtons;
			}
		}

		// Token: 0x06002059 RID: 8281 RVA: 0x000E0B37 File Offset: 0x000DED37
		private void <<EMPTY_NAME>>(object A_0, RowColEventArgs A_1)
		{
			if (this.o0o0.OO.().Editor is ComboBox)
			{
				((ComboBox)this.o0o0.OO.().Editor).MaxDropDownItems = 20;
			}
		}

		// Token: 0x0600205A RID: 8282 RVA: 0x000E0B64 File Offset: 0x000DED64
		private void <<EMPTY_NAME>>(object A_0, ValidateEditEventArgs A_1)
		{
			if (Operators.CompareString(this.o0o0.OO.().Cols[A_1.Col].Name, "列名", true) == 0 && !O__OO0__O.O.__.(this.o0o0.OO.().Editor.Text, "列名", 64, false))
			{
				A_1.Cancel = true;
			}
		}

		// Token: 0x0600205B RID: 8283 RVA: 0x000E0BBF File Offset: 0x000DEDBF
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			this.ooOO0o0o.o_.();
		}

		// Token: 0x0600205C RID: 8284 RVA: 0x000E0BC8 File Offset: 0x000DEDC8
		internal void <<EMPTY_NAME>>()
		{
			if (this.Ooo.0_0oOo_..Position < this.Ooo.0_0oOo_..Count - 1)
			{
				int position = this.Ooo.0_0oOo_..Position;
				DataRow row = this.Ooo.0_0oOo_..DefaultView[this.Ooo.0_0oOo_..Position].Row;
				DataRow row2 = this.Ooo.0_0oOo_..DefaultView[this.Ooo.0_0oOo_..Position + 1].Row;
				int num = Conversions.ToInteger(row["ID"]);
				row["ID"] = RuntimeHelpers.GetObjectValue(row2["ID"]);
				row2["ID"] = num;
				this.Ooo.0_0oOo_..Position = position + 1;
			}
			this.o0o0.OO.().Focus();
		}

		// Token: 0x0600205D RID: 8285 RVA: 0x000E0C97 File Offset: 0x000DEE97
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			this.ooOO_.oO0.();
		}

		// Token: 0x0600205E RID: 8286 RVA: 0x000E0CA0 File Offset: 0x000DEEA0
		internal void <<EMPTY_NAME>>()
		{
			if (this.Ooo.0_0oOo_..Position > 0)
			{
				int position = this.Ooo.0_0oOo_..Position;
				DataRow row = this.Ooo.0_0oOo_..DefaultView[this.Ooo.0_0oOo_..Position].Row;
				DataRow row2 = this.Ooo.0_0oOo_..DefaultView[this.Ooo.0_0oOo_..Position - 1].Row;
				int num = Conversions.ToInteger(row["ID"]);
				row["ID"] = RuntimeHelpers.GetObjectValue(row2["ID"]);
				row2["ID"] = num;
				this.Ooo.0_0oOo_..Position = position - 1;
			}
			this.o0o0.OO.().Focus();
		}

		// Token: 0x0600205F RID: 8287 RVA: 0x000E0D63 File Offset: 0x000DEF63
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			this.o_O00oo___.0O.();
		}

		// Token: 0x06002060 RID: 8288 RVA: 0x000E0D6C File Offset: 0x000DEF6C
		internal void <<EMPTY_NAME>>()
		{
			List<DataRow> list = new List<DataRow>();
			if (this.o0o0.OO.().Selection.TopRow >= this.o0o0.OO.().Rows.Fixed)
			{
				int topRow = this.o0o0.OO.().Selection.TopRow;
				int bottomRow = this.o0o0.OO.().Selection.BottomRow;
				int num = topRow;
				while (num <= bottomRow && num != this.o0o0.OO.().Rows.Count - 1)
				{
					list.Add(this.Ooo.0_0oOo_..DefaultView[num - 1].Row);
					num++;
				}
				try
				{
					foreach (DataRow dataRow in list)
					{
						dataRow.Delete();
					}
				}
				finally
				{
					List<DataRow>.Enumerator enumerator;
					((IDisposable)enumerator).Dispose();
				}
				this.o0o0.OO.().Focus();
			}
		}

		// Token: 0x06002061 RID: 8289 RVA: 0x000E0E58 File Offset: 0x000DF058
		private void <<EMPTY_NAME>>(object A_0, PreviewKeyDownEventArgs A_1)
		{
			if ((this.o0o0.OO.().Row >= this.o0o0.OO.().Rows.Fixed & this.o0o0.OO.().Col >= this.o0o0.OO.().Cols.Fixed) && this.o0o0.OO.().Editor == null && A_1.KeyCode == Keys.ProcessKey && (this.o0o0.OO.().Col == 1 || this.o0o0.OO.().Col == 4))
			{
				object objectValue = RuntimeHelpers.GetObjectValue(this.o0o0.OO.().GetData(this.o0o0.OO.().Row, this.o0o0.OO.().Col));
				string text = "";
				if (objectValue != null)
				{
					text = objectValue.ToString();
				}
				this.o0o0.OO.().StartEditing();
				Application.DoEvents();
				if (Operators.CompareString(this.o0o0.OO.().Editor.Text, text, true) != 0)
				{
					text = this.o0o0.OO.().Editor.Text;
					this.o0o0.OO.().Editor.Text = "";
					SendKeys.Send(text);
				}
			}
		}

		// Token: 0x06002062 RID: 8290 RVA: 0x000E0F78 File Offset: 0x000DF178
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			C1FlexGrid c1FlexGrid = this.o0o0.OO.();
			c1FlexGrid.Styles.SelectedColumnHeader.Clear();
			c1FlexGrid.Styles.Alternate.Clear();
			c1FlexGrid.Styles.Focus.Clear();
			c1FlexGrid.Styles.Focus.MergeWith(c1FlexGrid.Styles.Normal);
			c1FlexGrid.FocusRect = FocusRectEnum.Solid;
			c1FlexGrid.AllowSorting = AllowSortingEnum.None;
			this.o0o0.OO.().BackColor = Color.White;
			this.o0o0.OO.().Padding = new Padding(3, 4, 3, 0);
		}

		// Token: 0x04000D8E RID: 3470
		private IContainer <<EMPTY_NAME>>;

		// Token: 0x04000D8F RID: 3471
		[CompilerGenerated]
		private o_0_o <<EMPTY_NAME>>;

		// Token: 0x04000D90 RID: 3472
		[CompilerGenerated]
		private SplitContainer <<EMPTY_NAME>>;

		// Token: 0x04000D91 RID: 3473
		[CompilerGenerated]
		private Label <<EMPTY_NAME>>;

		// Token: 0x04000D92 RID: 3474
		[CompilerGenerated]
		private ContextMenuStrip <<EMPTY_NAME>>;

		// Token: 0x04000D93 RID: 3475
		[CompilerGenerated]
		private ToolStripMenuItem <<EMPTY_NAME>>;

		// Token: 0x04000D94 RID: 3476
		[CompilerGenerated]
		private ToolStripMenuItem <<EMPTY_NAME>>;

		// Token: 0x04000D95 RID: 3477
		[CompilerGenerated]
		private ToolStripMenuItem <<EMPTY_NAME>>;

		// Token: 0x04000D96 RID: 3478
		internal DataTable <<EMPTY_NAME>>;

		// Token: 0x04000D97 RID: 3479
		internal bool <<EMPTY_NAME>>;

		// Token: 0x04000D98 RID: 3480
		internal string <<EMPTY_NAME>>;

		// Token: 0x04000D99 RID: 3481
		private CurrencyManager <<EMPTY_NAME>>;
	}
}
