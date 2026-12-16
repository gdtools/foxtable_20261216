using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using C1.Win.C1Input;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace Foxtable
{
	// Token: 0x02000381 RID: 897
	[DesignerGenerated]
	internal partial class o\u3002\u3002_\u3000\u3002\u3000\u3002\u3002\u3002\u3000\u3000\u3000 : Form
	{
		// Token: 0x060039F9 RID: 14841 RVA: 0x0019F5A4 File Offset: 0x0019D7A4
		[DebuggerNonUserCode]
		protected virtual void <<EMPTY_NAME>>(bool A_0)
		{
			try
			{
				if (A_0 && this.O_0oO_._0_0_. != null)
				{
					this.O_0oO_._0_0_..Dispose();
				}
			}
			finally
			{
				base.Dispose(A_0);
			}
		}

		// Token: 0x060039FA RID: 14842 RVA: 0x0019F5E4 File Offset: 0x0019D7E4
		[DebuggerStepThrough]
		private void <<EMPTY_NAME>>()
		{
			this.o0oo__0_._O.(new SplitContainer());
			this.o0oo__0_._O.(new ListBox());
			this.o0oo__0_._O.(new PropertyGrid());
			this.O.00O0OO_0__0.(new C1Button());
			this.ooOO0o00.o_OO.(new C1Button());
			this.o00_00.oo_.(new C1Button());
			this.O.O0_O_O.(new C1Button());
			this.o0oo__0_._O.(new C1Button());
			this.oOO___o0o0.0.().Panel1.SuspendLayout();
			this.oOO___o0o0.0.().Panel2.SuspendLayout();
			this.oOO___o0o0.0.().SuspendLayout();
			base.SuspendLayout();
			this.oOO___o0o0.0.().Location = new Point(12, 12);
			this.oOO___o0o0.0.().Name = "SplitContainer1";
			this.oOO___o0o0.0.().Panel1.Controls.Add(this.oOO___o0o0.0.());
			this.oOO___o0o0.0.().Panel2.Controls.Add(this.oOO___o0o0.0.());
			this.oOO___o0o0.0.().Size = new Size(571, 305);
			this.oOO___o0o0.0.().SplitterDistance = 190;
			this.oOO___o0o0.0.().TabIndex = 0;
			this.oOO___o0o0.0.().Dock = DockStyle.Fill;
			this.oOO___o0o0.0.().FormattingEnabled = true;
			this.oOO___o0o0.0.().ItemHeight = 12;
			this.oOO___o0o0.0.().Location = new Point(0, 0);
			this.oOO___o0o0.0.().Name = "ListBox1";
			this.oOO___o0o0.0.().Size = new Size(190, 304);
			this.oOO___o0o0.0.().TabIndex = 0;
			this.oOO___o0o0.0.().Dock = DockStyle.Fill;
			this.oOO___o0o0.0.().Location = new Point(0, 0);
			this.oOO___o0o0.0.().Name = "PropertyGrid1";
			this.oOO___o0o0.0.().Size = new Size(377, 305);
			this.oOO___o0o0.0.().TabIndex = 0;
			this.oOO___o0o0.0.().ToolbarVisible = false;
			this.oOO___o0o0.0.().Location = new Point(93, 336);
			this.oOO___o0o0.0.().Name = "btnDelete";
			this.oOO___o0o0.0.().Size = new Size(75, 23);
			this.oOO___o0o0.0.().TabIndex = 1;
			this.oOO___o0o0.0.().Text = "删除";
			this.oOO___o0o0.0.().UseVisualStyleBackColor = true;
			this.o__.00o0_O.().Location = new Point(12, 336);
			this.o__.00o0_O.().Name = "btnAdd";
			this.o__.00o0_O.().Size = new Size(75, 23);
			this.o__.00o0_O.().TabIndex = 0;
			this.o__.00o0_O.().Text = "增加";
			this.o__.00o0_O.().UseVisualStyleBackColor = true;
			this.oo_o00.O.().Location = new Point(425, 336);
			this.oo_o00.O.().Name = "btnAccept";
			this.oo_o00.O.().Size = new Size(75, 23);
			this.oo_o00.O.().TabIndex = 3;
			this.oo_o00.O.().Text = "确定";
			this.oo_o00.O.().UseVisualStyleBackColor = true;
			this.O.00O_o0o0o0.().AllowDrop = true;
			this.O.00O_o0o0o0.().Location = new Point(506, 336);
			this.O.00O_o0o0o0.().Name = "btnCancel";
			this.O.00O_o0o0o0.().Size = new Size(75, 23);
			this.O.00O_o0o0o0.().TabIndex = 4;
			this.O.00O_o0o0o0.().Text = "取消";
			this.O.00O_o0o0o0.().UseVisualStyleBackColor = true;
			this.OoOo.oo_0O00o_.().Location = new Point(174, 336);
			this.OoOo.oo_0O00o_.().Name = "btnRestore";
			this.OoOo.oo_0O00o_.().Size = new Size(127, 23);
			this.OoOo.oo_0O00o_.().TabIndex = 2;
			this.OoOo.oo_0O00o_.().Text = "还原为默认值";
			this.OoOo.oo_0O00o_.().UseVisualStyleBackColor = true;
			base.AutoScaleDimensions = new SizeF(6f, 12f);
			base.AutoScaleMode = AutoScaleMode.Font;
			base.ClientSize = new Size(595, 371);
			base.Controls.Add(this.OoOo.oo_0O00o_.());
			base.Controls.Add(this.o__.00o0_O.());
			base.Controls.Add(this.oOO___o0o0.0.());
			base.Controls.Add(this.O.00O_o0o0o0.());
			base.Controls.Add(this.oo_o00.O.());
			base.Controls.Add(this.oOO___o0o0.0.());
			base.FormBorderStyle = FormBorderStyle.FixedDialog;
			base.MaximizeBox = false;
			base.MinimizeBox = false;
			base.Name = "Oo.oO0o.";
			base.ShowIcon = false;
			base.ShowInTaskbar = false;
			base.StartPosition = FormStartPosition.CenterScreen;
			this.Text = "自定义单元格样式";
			this.oOO___o0o0.0.().Panel1.ResumeLayout(false);
			this.oOO___o0o0.0.().Panel2.ResumeLayout(false);
			this.oOO___o0o0.0.().ResumeLayout(false);
			base.ResumeLayout(false);
		}

		// Token: 0x060039FB RID: 14843 RVA: 0x0019FAE7 File Offset: 0x0019DCE7
		[CompilerGenerated]
		internal virtual SplitContainer <<EMPTY_NAME>>()
		{
			return this.O_0oO_._0_0_.;
		}

		// Token: 0x060039FC RID: 14844 RVA: 0x0019FAEF File Offset: 0x0019DCEF
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(SplitContainer A_0)
		{
			this.O_0oO_._0_0_. = A_0;
		}

		// Token: 0x060039FD RID: 14845 RVA: 0x0019FAF8 File Offset: 0x0019DCF8
		[CompilerGenerated]
		internal virtual ListBox <<EMPTY_NAME>>()
		{
			return this.O_0oO_._0_0_.;
		}

		// Token: 0x060039FE RID: 14846 RVA: 0x0019FB00 File Offset: 0x0019DD00
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(ListBox A_0)
		{
			this.O_0oO_._0_0_. = A_0;
		}

		// Token: 0x060039FF RID: 14847 RVA: 0x0019FB09 File Offset: 0x0019DD09
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.O_0oO_._0_0_.;
		}

		// Token: 0x06003A00 RID: 14848 RVA: 0x0019FB14 File Offset: 0x0019DD14
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.O_0oO_.0o.);
			C1Button o_0oO_._0_0_. = this.O_0oO_._0_0_.;
			if (o_0oO_._0_0_. != null)
			{
				o_0oO_._0_0_..Click -= value;
			}
			this.O_0oO_._0_0_. = A_0;
			o_0oO_._0_0_. = this.O_0oO_._0_0_.;
			if (o_0oO_._0_0_. != null)
			{
				o_0oO_._0_0_..Click += value;
			}
		}

		// Token: 0x06003A01 RID: 14849 RVA: 0x0019FB57 File Offset: 0x0019DD57
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.OoOo_O._.;
		}

		// Token: 0x06003A02 RID: 14850 RVA: 0x0019FB60 File Offset: 0x0019DD60
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.o.OO_oOoo0.);
			C1Button ooOo_O._. = this.OoOo_O._.;
			if (ooOo_O._. != null)
			{
				ooOo_O._..Click -= value;
			}
			this.OoOo_O._. = A_0;
			ooOo_O._. = this.OoOo_O._.;
			if (ooOo_O._. != null)
			{
				ooOo_O._..Click += value;
			}
		}

		// Token: 0x06003A03 RID: 14851 RVA: 0x0019FBA3 File Offset: 0x0019DDA3
		[CompilerGenerated]
		internal virtual PropertyGrid <<EMPTY_NAME>>()
		{
			return this.O_0oO_._0_0_.;
		}

		// Token: 0x06003A04 RID: 14852 RVA: 0x0019FBAC File Offset: 0x0019DDAC
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(PropertyGrid A_0)
		{
			PropertyValueChangedEventHandler value = new PropertyValueChangedEventHandler(this.oOO___o0o0.0.);
			PropertyGrid o_0oO_._0_0_. = this.O_0oO_._0_0_.;
			if (o_0oO_._0_0_. != null)
			{
				o_0oO_._0_0_..PropertyValueChanged -= value;
			}
			this.O_0oO_._0_0_. = A_0;
			o_0oO_._0_0_. = this.O_0oO_._0_0_.;
			if (o_0oO_._0_0_. != null)
			{
				o_0oO_._0_0_..PropertyValueChanged += value;
			}
		}

		// Token: 0x06003A05 RID: 14853 RVA: 0x0019FBEF File Offset: 0x0019DDEF
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.OoO0o_.Ooo0_.;
		}

		// Token: 0x06003A06 RID: 14854 RVA: 0x0019FBF8 File Offset: 0x0019DDF8
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.oo_o00.O.);
			C1Button ooO0o_.Ooo0_. = this.OoO0o_.Ooo0_.;
			if (ooO0o_.Ooo0_. != null)
			{
				ooO0o_.Ooo0_..Click -= value;
			}
			this.OoO0o_.Ooo0_. = A_0;
			ooO0o_.Ooo0_. = this.OoO0o_.Ooo0_.;
			if (ooO0o_.Ooo0_. != null)
			{
				ooO0o_.Ooo0_..Click += value;
			}
		}

		// Token: 0x06003A07 RID: 14855 RVA: 0x0019FC3B File Offset: 0x0019DE3B
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.Oo0o_.ooOO_.;
		}

		// Token: 0x06003A08 RID: 14856 RVA: 0x0019FC44 File Offset: 0x0019DE44
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.O0Oo0O_.oO__0.);
			C1Button oo0o_.ooOO_. = this.Oo0o_.ooOO_.;
			if (oo0o_.ooOO_. != null)
			{
				oo0o_.ooOO_..Click -= value;
			}
			this.Oo0o_.ooOO_. = A_0;
			oo0o_.ooOO_. = this.Oo0o_.ooOO_.;
			if (oo0o_.ooOO_. != null)
			{
				oo0o_.ooOO_..Click += value;
			}
		}

		// Token: 0x06003A09 RID: 14857 RVA: 0x0019FC87 File Offset: 0x0019DE87
		[CompilerGenerated]
		internal virtual C1Button <<EMPTY_NAME>>()
		{
			return this.O0o_o0.00OOo00.;
		}

		// Token: 0x06003A0A RID: 14858 RVA: 0x0019FC90 File Offset: 0x0019DE90
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		internal virtual void <<EMPTY_NAME>>(C1Button A_0)
		{
			EventHandler value = new EventHandler(this.OO__oO.0Oo.);
			C1Button o0o_o0.00OOo00. = this.O0o_o0.00OOo00.;
			if (o0o_o0.00OOo00. != null)
			{
				o0o_o0.00OOo00..Click -= value;
			}
			this.O0o_o0.00OOo00. = A_0;
			o0o_o0.00OOo00. = this.O0o_o0.00OOo00.;
			if (o0o_o0.00OOo00. != null)
			{
				o0o_o0.00OOo00..Click += value;
			}
		}

		// Token: 0x06003A0B RID: 14859 RVA: 0x0019FCD3 File Offset: 0x0019DED3
		[CompilerGenerated]
		private virtual CurrencyManager <<EMPTY_NAME>>()
		{
			return this.O_0oO_._0_0_.;
		}

		// Token: 0x06003A0C RID: 14860 RVA: 0x0019FCDC File Offset: 0x0019DEDC
		[CompilerGenerated]
		[MethodImpl(MethodImplOptions.Synchronized)]
		private virtual void <<EMPTY_NAME>>(CurrencyManager A_0)
		{
			EventHandler value = new EventHandler(this.oOo.O0oooo0O0.);
			CurrencyManager o_0oO_._0_0_. = this.O_0oO_._0_0_.;
			if (o_0oO_._0_0_. != null)
			{
				o_0oO_._0_0_..CurrentChanged -= value;
			}
			this.O_0oO_._0_0_. = A_0;
			o_0oO_._0_0_. = this.O_0oO_._0_0_.;
			if (o_0oO_._0_0_. != null)
			{
				o_0oO_._0_0_..CurrentChanged += value;
			}
		}

		// Token: 0x06003A0D RID: 14861 RVA: 0x0019FD20 File Offset: 0x0019DF20
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			this.o0oo__0_._O.((CurrencyManager)this.BindingContext[this.O0OooOoOO_O.o.]);
			this.oOO___o0o0.0.().DisplayMember = "Name";
			this.oOO___o0o0.0.().DataSource = this.O0OooOoOO_O.o.;
			this.oOO___o0o0.0.().ValueMember = "Name";
			if (this.oOO___o0o0.0.().Count > 0)
			{
				this.oOO___o0o0.0.().Position = 0;
				this.o0oo__0_._O.();
			}
		}

		// Token: 0x06003A0E RID: 14862 RVA: 0x0019FD9C File Offset: 0x0019DF9C
		public o\u3002\u3002_\u3000\u3002\u3000\u3002\u3002\u3002\u3000\u3000\u3000(DataTable A_0)
		{
			base.Load += this.o.0OOo_0o_.;
			base.FormClosed += this.OO__oO.0Oo.;
			this.o__.00o0_O.();
			Main.O0.oOO00..O_00_ooO_o_.O.(base.Controls, "(default)");
			this.O0OooOoOO_O.o. = A_0;
			DataTable dataTable = new DataTable();
			dataTable.Columns.Add("Name", typeof(string));
			dataTable.Columns.Add("Config", typeof(string));
			dataTable.PrimaryKey = new DataColumn[]
			{
				dataTable.Columns["Name"]
			};
			if (Operators.CompareString(A_0.frd_LookAndFeel.UserStyle, "", true) > 0)
			{
				foreach (string text in A_0.frd_LookAndFeel.UserStyle.Split(new char[]
				{
					'\r'
				}))
				{
					CellStyleProperty cellStyleProperty = new CellStyleProperty();
					O__OO0__O.oO_OO0.OOoOO.(cellStyleProperty, text, '\n');
					DataRow dataRow = dataTable.NewRow();
					dataRow["Name"] = RuntimeHelpers.GetObjectValue(Interaction.IIf(Operators.CompareString(cellStyleProperty.Name, "", true) == 0, "", cellStyleProperty.Name));
					dataRow["Config"] = text;
					dataTable.Rows.Add(dataRow);
				}
			}
			dataTable.AcceptChanges();
			this.O0OooOoOO_O.o. = new DataView(dataTable);
		}

		// Token: 0x06003A0F RID: 14863 RVA: 0x0019FF18 File Offset: 0x0019E118
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			CellStyleProperty cellStyleProperty = new CellStyleProperty();
			DataRow dataRow = this.O0OooOoOO_O.o..Table.NewRow();
			cellStyleProperty.Name = O__OO0__O.o_o__0._Oo.(this.O0OooOoOO_O.o..Table, this.O0OooOoOO_O.o..Table.Columns["Name"], "样式");
			dataRow["Name"] = cellStyleProperty.Name;
			dataRow["Config"] = O__OO0__O.O.__.(cellStyleProperty, false, '\n', false);
			this.O0OooOoOO_O.o..Table.Rows.Add(dataRow);
			if (this.oOO___o0o0.0.().Count > 0)
			{
				this.oOO___o0o0.0.().Position = this.oOO___o0o0.0.().Count - 1;
			}
		}

		// Token: 0x06003A10 RID: 14864 RVA: 0x0019FFD3 File Offset: 0x0019E1D3
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			if (this.oOO___o0o0.0.().SelectedItem != null)
			{
				((DataRowView)this.oOO___o0o0.0.().SelectedItem).Delete();
			}
		}

		// Token: 0x06003A11 RID: 14865 RVA: 0x0019FFF8 File Offset: 0x0019E1F8
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			string text = "";
			try
			{
				foreach (object obj in this.O0OooOoOO_O.o.)
				{
					DataRowView dataRowView = (DataRowView)obj;
					if (Operators.CompareString(text, "", true) > 0)
					{
						text += "\r";
					}
					text += dataRowView["Config"].ToString();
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
			this.O0OooOoOO_O.o..frd_LookAndFeel.UserStyle = text;
			try
			{
				foreach (Table table in OO_00oOO.Tables)
				{
					if (Operators.CompareString(table.View.oo_Oo_Oo._oo.().TableName, this.O0OooOoOO_O.o..Name, true) == 0)
					{
						table.foxGrid.O__oo__.OO.();
						table.foxGrid.Invalidate();
					}
				}
			}
			finally
			{
				IEnumerator<Table> enumerator2;
				if (enumerator2 != null)
				{
					enumerator2.Dispose();
				}
			}
			this.O0OooOoOO_O.o..o0O_oO0._.(false);
			base.Close();
		}

		// Token: 0x06003A12 RID: 14866 RVA: 0x001A011C File Offset: 0x0019E31C
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			base.Close();
		}

		// Token: 0x06003A13 RID: 14867 RVA: 0x001A0124 File Offset: 0x0019E324
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			this.o0oo__0_._O.();
		}

		// Token: 0x06003A14 RID: 14868 RVA: 0x001A012C File Offset: 0x0019E32C
		private void <<EMPTY_NAME>>()
		{
			if (this.oOO___o0o0.0.().Position < 0)
			{
				this.oOO___o0o0.0.().SelectedObject = null;
				return;
			}
			DataRow row = ((DataRowView)this.oOO___o0o0.0.().Current).Row;
			CellStyleProperty cellStyleProperty = new CellStyleProperty();
			if (!row.IsNull("Config"))
			{
				O__OO0__O.oO_OO0.OOoOO.(cellStyleProperty, Conversions.ToString(row["Config"]), '\n');
			}
			this.oOO___o0o0.0.().SelectedObject = cellStyleProperty;
		}

		// Token: 0x06003A15 RID: 14869 RVA: 0x001A01A4 File Offset: 0x0019E3A4
		private void <<EMPTY_NAME>>(object A_0, EventArgs A_1)
		{
			if (this.oOO___o0o0.0.().SelectedObject != null)
			{
				CellStyleProperty cellStyleProperty = new CellStyleProperty();
				cellStyleProperty.Name = ((CellStyleProperty)this.oOO___o0o0.0.().SelectedObject).Name;
				this.oOO___o0o0.0.().SelectedObject = cellStyleProperty;
				((DataRowView)this.oOO___o0o0.0.().Current)["Config"] = O__OO0__O.O.__.(cellStyleProperty, false, '\n', false);
			}
		}

		// Token: 0x06003A16 RID: 14870 RVA: 0x001A0210 File Offset: 0x0019E410
		private void <<EMPTY_NAME>>(object A_0, PropertyValueChangedEventArgs A_1)
		{
			if (Operators.CompareString(A_1.ChangedItem.PropertyDescriptor.Name, "Name", true) == 0)
			{
				if (Operators.CompareString(Conversions.ToString(A_1.ChangedItem.Value), Conversions.ToString(A_1.OldValue), true) != 0 && this.O0OooOoOO_O.o..Table.Rows.Find(new object[]
				{
					A_1.ChangedItem.Value
				}) != null)
				{
					MessageBox.Show("重命名无效，相同名称的样式已经存在！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
					((CellStyleProperty)this.oOO___o0o0.0.().SelectedObject).Name = Conversions.ToString(A_1.OldValue);
					return;
				}
				CellStyleProperty cellStyleProperty = (CellStyleProperty)this.oOO___o0o0.0.().SelectedObject;
				cellStyleProperty.Name = cellStyleProperty.Name.Replace("\r", "");
				((DataRowView)this.oOO___o0o0.0.().Current)["Name"] = RuntimeHelpers.GetObjectValue(A_1.ChangedItem.Value);
			}
			((DataRowView)this.oOO___o0o0.0.().Current)["Config"] = O__OO0__O.O.__.(RuntimeHelpers.GetObjectValue(this.oOO___o0o0.0.().SelectedObject), false, '\n', false);
			this.oOO___o0o0.0.().EndCurrentEdit();
		}

		// Token: 0x06003A17 RID: 14871 RVA: 0x001A0353 File Offset: 0x0019E553
		private void <<EMPTY_NAME>>(object A_0, FormClosedEventArgs A_1)
		{
			Main.O0.oOO00..O.O_____00.(base.Controls);
		}

		// Token: 0x040017C2 RID: 6082
		private IContainer <<EMPTY_NAME>>;

		// Token: 0x040017C3 RID: 6083
		[CompilerGenerated]
		private SplitContainer <<EMPTY_NAME>>;

		// Token: 0x040017C4 RID: 6084
		[CompilerGenerated]
		private ListBox <<EMPTY_NAME>>;

		// Token: 0x040017C5 RID: 6085
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x040017C6 RID: 6086
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x040017C7 RID: 6087
		[CompilerGenerated]
		private PropertyGrid <<EMPTY_NAME>>;

		// Token: 0x040017C8 RID: 6088
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x040017C9 RID: 6089
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x040017CA RID: 6090
		[CompilerGenerated]
		private C1Button <<EMPTY_NAME>>;

		// Token: 0x040017CB RID: 6091
		private DataTable <<EMPTY_NAME>>;

		// Token: 0x040017CC RID: 6092
		private DataView <<EMPTY_NAME>>;

		// Token: 0x040017CD RID: 6093
		[CompilerGenerated]
		private CurrencyManager <<EMPTY_NAME>>;
	}
}
